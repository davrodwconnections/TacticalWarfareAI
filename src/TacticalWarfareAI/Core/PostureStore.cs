using System;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Core
{
    /// <summary>
    /// FEATURE 25 (composure): per-agent posture, keyed by <c>Agent.Index</c>.
    ///
    /// WHAT POSTURE IS, AND WHY IT IS NOT STAMINA
    ///   Feature 5's stamina is endurance over a battle: it falls across minutes and an exhausted
    ///   man fights like a recruit. Posture is the other timescale — balance and composure inside
    ///   a single exchange. It falls in seconds when a man is blocking heavy blows, and comes back
    ///   in seconds once he gets a moment. A fresh man can be knocked off balance; a spent one can
    ///   still be perfectly composed while too tired to do anything with it.
    ///
    ///   Both are real and they are not the same number, which is why this is a separate store
    ///   rather than another use of FatigueStore.
    ///
    /// THE MAX IS EARNED, on Realistic Battle Mod's principle rather than its exact formula:
    ///   base + skill + the weight of the armour worn. RBM splits its skill term into athletics
    ///   and weapon skill; this mod already has one honest measure of "how good is this man"
    ///   in <see cref="TroopTier.SkillFactorOf"/>, and inventing a second would only make the two
    ///   disagree.
    ///
    ///   Armour ADDS composure — it is mass, and mass is what keeps a man on his feet when
    ///   something heavy lands on his shield. Skill weighs most: knowing how to receive a blow
    ///   matters more than being strong.
    ///
    /// TWO REGENERATION RATES, WHICH IS THIS MOD'S OWN IDEA
    ///   RBM regenerates posture at one rate, always. That is wrong in an interesting way: a man
    ///   with somebody swinging at him does not get his balance back the way one who has stepped
    ///   out of the line does. Here, posture always recovers — but recovering while disengaged is
    ///   several times faster.
    ///
    ///   That single asymmetry is the point of the whole feature: it makes STEPPING BACK PAY.
    ///   The rhythm it produces — press, give ground, recover, press again — is exactly what
    ///   feature 9's violent-surges model already describes, so the two reinforce each other
    ///   instead of running in parallel.
    ///
    /// THREADING: the same contract as <see cref="FatigueStore"/>. <see cref="Get"/> is pure and
    /// safe from a worker thread; <see cref="Drain"/> and <see cref="Settle"/> are main-thread
    /// only. Separate primitive arrays keep each read atomic — a torn pair is one settle window
    /// stale, never garbage.
    /// </summary>
    internal static class PostureStore
    {
        private const int InitialCapacity = 512;

        private static float[] _posture = new float[InitialCapacity];
        private static float[] _max = NewFilled(InitialCapacity, 100f);
        private static float[] _rate = new float[InitialCapacity];
        private static float[] _lastUpdate = new float[InitialCapacity];
        private static bool[] _assigned = new bool[InitialCapacity];

        /// <summary>Mission clock, written once per tick by the mission logic (main thread).</summary>
        public static float Now;

        /// <summary>
        /// Current posture as a fraction 0..1. Pure — never writes, so the stat postfix can call
        /// it from an engine worker thread.
        ///
        /// An agent this store has never seen reads as fully composed, which is correct: he has
        /// not been hit yet.
        /// </summary>
        public static float FractionOf(int agentIndex, float now)
        {
            bool[] assigned = _assigned;
            if (agentIndex < 0 || agentIndex >= assigned.Length || !assigned[agentIndex]) return 1f;

            float max = _max[agentIndex];
            if (max <= 0f) return 1f;

            float value = _posture[agentIndex] + (now - _lastUpdate[agentIndex]) * _rate[agentIndex];
            if (value <= 0f) return 0f;
            if (value >= max) return 1f;

            return value / max;
        }

        /// <summary>
        /// Main thread only. Brings the stored value up to date and records which recovery rate
        /// applies from here on.
        ///
        /// This is what makes the two rates work with a lazy store: the rate cannot be re-derived
        /// on a pure read, so the agent pass records it whenever it visits a man. A man's rate is
        /// therefore at most one pass interval out of date, which is the same staleness the rest
        /// of this mod already accepts.
        /// </summary>
        public static void Settle(Agent agent, float now, bool engaged)
        {
            if (agent == null) return;

            int index = agent.Index;
            if (index < 0) return;

            EnsureCapacity(index);

            if (!_assigned[index])
            {
                _max[index] = MaxFor(agent);
                _posture[index] = _max[index];
                _assigned[index] = true;
            }
            else
            {
                _posture[index] = Clamp(_posture[index] + (now - _lastUpdate[index]) * _rate[index],
                                        0f, _max[index]);
            }

            _lastUpdate[index] = now;
            _rate[index] = engaged
                ? TwaSettings.PostureRegenEngaged
                : TwaSettings.PostureRegenResting;
        }

        /// <summary>Main thread only. Settles pending recovery, then subtracts.</summary>
        public static void Drain(Agent agent, float amount, float now)
        {
            if (agent == null || amount <= 0f) return;

            int index = agent.Index;
            if (index < 0) return;

            EnsureCapacity(index);

            if (!_assigned[index])
            {
                _max[index] = MaxFor(agent);
                _posture[index] = _max[index];
                _rate[index] = TwaSettings.PostureRegenEngaged;   // he is plainly in a fight
                _assigned[index] = true;
            }
            else
            {
                _posture[index] = Clamp(_posture[index] + (now - _lastUpdate[index]) * _rate[index],
                                        0f, _max[index]);
            }

            _posture[index] = Clamp(_posture[index] - amount, 0f, _max[index]);
            _lastUpdate[index] = now;
        }

        public static void Clear(int agentIndex)
        {
            bool[] assigned = _assigned;
            if (agentIndex < 0 || agentIndex >= assigned.Length) return;

            assigned[agentIndex] = false;
            _posture[agentIndex] = 0f;
            _rate[agentIndex] = 0f;
            _lastUpdate[agentIndex] = 0f;
        }

        public static void Reset()
        {
            Array.Clear(_assigned, 0, _assigned.Length);
            Array.Clear(_posture, 0, _posture.Length);
            Array.Clear(_rate, 0, _rate.Length);
            Array.Clear(_lastUpdate, 0, _lastUpdate.Length);
            Fill(_max, 100f);
        }

        /// <summary>
        /// How much composure this man has to spend. Armour is added rather than subtracted: it is
        /// mass, and mass is what keeps a man upright when something heavy lands on his shield.
        /// </summary>
        private static float MaxFor(Agent agent)
        {
            float value = TwaSettings.PostureBase;

            // TroopTier gives 0..1 for this man's melee competence, which is the mod's existing
            // way of asking "how good is he", already corrected for the troop's tier.
            float skill = TroopTier.SkillFactorOf(agent);
            value += TwaSettings.PostureFromSkill * skill;

            try
            {
                float armour = agent.SpawnEquipment.GetTotalWeightOfArmor(true);
                if (armour > 0f) value += armour * TwaSettings.PostureFromArmour;
            }
            catch
            {
                // A malformed equipment set is not worth losing the feature over.
            }

            return value > 1f ? value : 1f;
        }

        private static float Clamp(float v, float lo, float hi)
        {
            if (v < lo) return lo;
            return v > hi ? hi : v;
        }

        private static void EnsureCapacity(int index)
        {
            if (index < _assigned.Length) return;

            int size = _assigned.Length;
            while (size <= index) size *= 2;

            var posture = new float[size];
            var max = NewFilled(size, 100f);
            var rate = new float[size];
            var last = new float[size];
            var flags = new bool[size];

            Array.Copy(_posture, posture, _posture.Length);
            Array.Copy(_max, max, _max.Length);
            Array.Copy(_rate, rate, _rate.Length);
            Array.Copy(_lastUpdate, last, _lastUpdate.Length);
            Array.Copy(_assigned, flags, _assigned.Length);

            _posture = posture;
            _max = max;
            _rate = rate;
            _lastUpdate = last;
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
