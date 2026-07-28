using System;

namespace TacticalWarfareAI.Core
{
    /// <summary>
    /// FEATURE 5 (combat fatigue): per-agent stamina, keyed by <c>Agent.Index</c>.
    ///
    /// Stamina is a 0..100 resource. Swinging, blocking and taking damage drain it
    /// (see TacticalWarfareMissionLogic.OnMeleeHit); resting regenerates it. Below
    /// <see cref="TwaSettings.FatigueThreshold"/> the agent's effective melee skill factor is
    /// scaled down, so an exhausted elite starts fighting like a recruit.
    ///
    /// REGENERATION IS LAZY. Nothing ticks stamina up; instead the current value is computed
    /// on read from (stored value, time of last drain, now). That keeps the cost of 1000 idle
    /// agents at exactly zero and — just as important — makes reads PURE, so the stat-model
    /// postfix can call <see cref="GetStamina"/> from an engine worker thread without this
    /// class ever writing outside the main thread.
    ///
    /// THREADING: same contract as <see cref="AgentTuningStore"/>. Writes (drains) happen only
    /// on the main thread; reads can happen on worker threads. Separate primitive arrays keep
    /// each read atomic; a torn pair (new stamina with old timestamp) is off by one regen
    /// window for one refresh, never garbage. <see cref="_appliedStamina"/> is main-thread only.
    /// </summary>
    internal static class FatigueStore
    {
        public const float FullStamina = 100f;

        private const int InitialCapacity = 512;

        private static float[] _stamina = NewFilled(InitialCapacity, FullStamina);
        private static float[] _lastDrainTime = new float[InitialCapacity];
        private static float[] _appliedStamina = NewFilled(InitialCapacity, FullStamina);
        private static bool[] _assigned = new bool[InitialCapacity];

        /// <summary>
        /// Mission clock, written once per tick by the mission logic (main thread) and read
        /// from anywhere. A static float write is atomic under the CLR memory model, and the
        /// postfix has no other safe way to know the mission time from a worker thread.
        /// </summary>
        public static float Now;

        /// <summary>Current stamina (0..100) including lazy regen. Pure — never writes.</summary>
        public static float GetStamina(int agentIndex, float now)
        {
            bool[] assigned = _assigned;
            if (agentIndex < 0 || agentIndex >= assigned.Length || !assigned[agentIndex])
            {
                return FullStamina;
            }
            return Regenned(_stamina[agentIndex], _lastDrainTime[agentIndex], now);
        }

        /// <summary>
        /// Skill multiplier for a given stamina value. 1.0 at or above the threshold, then a
        /// straight ramp down to <see cref="TwaSettings.FatigueSkillFloor"/> at zero stamina.
        /// </summary>
        public static float MultiplierFor(float stamina)
        {
            float threshold = TwaSettings.FatigueThreshold;
            if (threshold <= 0f || stamina >= threshold) return 1f;

            float floor = TwaSettings.FatigueSkillFloor;
            if (floor < 0f) floor = 0f;
            if (floor > 1f) floor = 1f;

            return floor + (1f - floor) * (stamina / threshold);
        }

        /// <summary>Main thread only. Settles pending regen, then subtracts.</summary>
        public static void Drain(int agentIndex, float amount, float now)
        {
            if (agentIndex < 0 || amount <= 0f) return;
            EnsureCapacity(agentIndex);

            float current = _assigned[agentIndex]
                ? Regenned(_stamina[agentIndex], _lastDrainTime[agentIndex], now)
                : FullStamina;

            float v = current - amount;
            if (v < 0f) v = 0f;

            _stamina[agentIndex] = v;
            _lastDrainTime[agentIndex] = now;
            // Written last so a concurrent reader never sees "assigned" before the values are in.
            _assigned[agentIndex] = true;
        }

        /// <summary>
        /// Main thread only. True when stamina has moved far enough from the value the stat
        /// model last saw to be worth an Agent.UpdateAgentProperties() call (the expensive one).
        /// </summary>
        public static bool NeedsRefresh(int agentIndex, float now)
        {
            bool[] assigned = _assigned;
            if (agentIndex < 0 || agentIndex >= assigned.Length || !assigned[agentIndex])
            {
                return false;
            }

            float current = Regenned(_stamina[agentIndex], _lastDrainTime[agentIndex], now);
            return Math.Abs(current - _appliedStamina[agentIndex]) >= TwaSettings.FatigueRefreshDelta;
        }

        /// <summary>Main thread only. Records the stamina value the stat model has just applied.</summary>
        public static void MarkApplied(int agentIndex, float now)
        {
            bool[] assigned = _assigned;
            if (agentIndex < 0 || agentIndex >= assigned.Length || !assigned[agentIndex]) return;

            _appliedStamina[agentIndex] = Regenned(_stamina[agentIndex], _lastDrainTime[agentIndex], now);
        }

        public static void Clear(int agentIndex)
        {
            bool[] assigned = _assigned;
            if (agentIndex < 0 || agentIndex >= assigned.Length) return;

            assigned[agentIndex] = false;
            _stamina[agentIndex] = FullStamina;
            _lastDrainTime[agentIndex] = 0f;
            _appliedStamina[agentIndex] = FullStamina;
        }

        public static void Reset()
        {
            Array.Clear(_assigned, 0, _assigned.Length);
            Fill(_stamina, FullStamina);
            Array.Clear(_lastDrainTime, 0, _lastDrainTime.Length);
            Fill(_appliedStamina, FullStamina);
        }

        private static float Regenned(float stored, float lastDrain, float now)
        {
            float regenStart = lastDrain + TwaSettings.StaminaRegenDelay;
            if (now <= regenStart) return stored;

            float v = stored + (now - regenStart) * TwaSettings.StaminaRegenPerSecond;
            return v > FullStamina ? FullStamina : v;
        }

        private static void EnsureCapacity(int index)
        {
            if (index < _assigned.Length) return;

            int newSize = _assigned.Length;
            while (newSize <= index) newSize *= 2;

            var stamina = NewFilled(newSize, FullStamina);
            var drain = new float[newSize];
            var applied = NewFilled(newSize, FullStamina);
            var flags = new bool[newSize];

            Array.Copy(_stamina, stamina, _stamina.Length);
            Array.Copy(_lastDrainTime, drain, _lastDrainTime.Length);
            Array.Copy(_appliedStamina, applied, _appliedStamina.Length);
            Array.Copy(_assigned, flags, _assigned.Length);

            _stamina = stamina;
            _lastDrainTime = drain;
            _appliedStamina = applied;
            _assigned = flags;
        }

        private static float[] NewFilled(int size, float value)
        {
            var a = new float[size];
            Fill(a, value);
            return a;
        }

        private static void Fill(float[] a, float value)
        {
            for (int i = 0; i < a.Length; i++) a[i] = value;
        }
    }
}
