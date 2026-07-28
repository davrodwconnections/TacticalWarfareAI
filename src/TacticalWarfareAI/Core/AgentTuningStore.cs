using System;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Core
{
    /// <summary>
    /// Per-agent dynamic modifiers produced by the mission-tick controllers and consumed by
    /// the <see cref="Patches.AgentStatCalculateModelPatch"/> postfix.
    ///
    /// Why a side-channel instead of writing AgentDrivenProperties directly from the tick?
    /// Because <c>Agent.UpdateAgentProperties()</c> re-runs the whole stat model and would
    /// immediately overwrite anything written by hand. The only place a value can be set and
    /// still survive into the engine is AFTER the model has run — i.e. our postfix. So the tick
    /// writes an intent here and asks the agent to refresh; the postfix applies it.
    /// </summary>
    internal struct AgentTuning
    {
        // ---- spacing group (FEATURE 4, owner: SpacingController) ----
        /// <summary>Multiplier on AiMoveEnemySideTimeValue. &gt;1 = circles/flanks more.</summary>
        public float SideStepBias;

        /// <summary>Multiplier on AiMinimumDistanceToContinueFactor. &gt;1 = holds more distance.</summary>
        public float StandoffBias;

        // ---- weapon group (FEATURE 8, owner: WeaponChoiceController) ----
        /// <summary>Multiplier on AiWeaponFavorMultiplierPolearm. &lt;1 = drops the spear sooner.</summary>
        public float PolearmFavor;

        /// <summary>Multiplier on AiWeaponFavorMultiplierMelee. &gt;1 = reaches for the sidearm.</summary>
        public float MeleeFavor;

        // ---- intent group (FEATURES 9 + 10, owner: MeleeIntentController) ----
        /// <summary>Multiplier on AiMovementDelayFactor. &gt;1 = hangs back before committing.</summary>
        public float HesitationBias;

        /// <summary>Multiplier on AIDecideOnAttackChance. &lt;1 = hovers instead of swinging.</summary>
        public float AggressionBias;

        /// <summary>Multiplier on the block/parry abilities. &gt;1 = covers up against this opponent.</summary>
        public float GuardBias;

        /// <summary>Multiplier on chamber/riposte chances. &gt;1 = looks for the counter.</summary>
        public float CounterBias;

        /// <summary>
        /// FEATURE 10 only: multiplier on AiMoveEnemySideTimeValue for working around a shield.
        /// Deliberately separate from the spacing group's SideStepBias, which features 4 and 14
        /// suppress once a man settles into a duel so the melee stops swirling. This one is
        /// aimed at one particular shield rather than at crowding, so it has to survive that
        /// suppression — without it, dropping the aggression against a shielded man was just
        /// passivity with no way through.
        /// </summary>
        public float IntentSideStepBias;

        /// <summary>True when any group has a non-default intent for this agent.</summary>
        public bool Assigned;

        public static AgentTuning Neutral
        {
            get
            {
                AgentTuning t;
                t.SideStepBias = 1f;
                t.StandoffBias = 1f;
                t.PolearmFavor = 1f;
                t.MeleeFavor = 1f;
                t.HesitationBias = 1f;
                t.AggressionBias = 1f;
                t.GuardBias = 1f;
                t.CounterBias = 1f;
                t.IntentSideStepBias = 1f;
                t.Assigned = false;
                return t;
            }
        }
    }

    /// <summary>
    /// Flat arrays keyed by <see cref="Agent.Index"/>.
    ///
    /// Arrays rather than a Dictionary because this is read inside the stat-model postfix,
    /// which fires for every agent on every equipment or state change; a hash lookup there is
    /// measurable in a 1000-unit battle.
    ///
    /// GROUP OWNERSHIP — the rule that keeps three controllers out of each other's way.
    /// The values are split into groups (spacing / weapon / intent) and each group has exactly
    /// ONE owning controller with its own Set/Clear pair. A controller must never write another
    /// group's fields. This is not stylistic: the store originally exposed a single whole-struct
    /// Set(), and the moment a second controller started using it, every write silently reset
    /// the other controller's values to neutral. Per-group flags also mean an unset group reads
    /// back as 1.0 — a no-op multiplier — so the postfix needs no special-casing.
    ///
    /// THREADING: writes only ever happen on the main thread (mission tick). Reads can happen
    /// on an engine worker thread, because Bannerlord refreshes some agent stats off the main
    /// thread. Storing the fields as SEPARATE float/bool arrays keeps every individual read
    /// atomic under the CLR memory model, so a concurrent write can at worst pair a new
    /// SideStepBias with an old StandoffBias for one refresh — never a torn or garbage value.
    /// Swapping the array reference on growth is likewise an atomic reference assignment.
    /// </summary>
    internal static class AgentTuningStore
    {
        private const int InitialCapacity = 512;

        private static float[] _sideStep = NewFilled(InitialCapacity, 1f);
        private static float[] _standoff = NewFilled(InitialCapacity, 1f);
        private static float[] _polearmFavor = NewFilled(InitialCapacity, 1f);
        private static float[] _meleeFavor = NewFilled(InitialCapacity, 1f);
        private static float[] _hesitation = NewFilled(InitialCapacity, 1f);
        private static float[] _aggression = NewFilled(InitialCapacity, 1f);
        private static float[] _guard = NewFilled(InitialCapacity, 1f);
        private static float[] _counter = NewFilled(InitialCapacity, 1f);
        private static float[] _intentSideStep = NewFilled(InitialCapacity, 1f);

        private static bool[] _spacingSet = new bool[InitialCapacity];
        private static bool[] _weaponSet = new bool[InitialCapacity];
        private static bool[] _intentSet = new bool[InitialCapacity];

        public static AgentTuning Get(int agentIndex)
        {
            bool[] spacing = _spacingSet;
            if (agentIndex < 0 || agentIndex >= spacing.Length) return AgentTuning.Neutral;

            AgentTuning t = AgentTuning.Neutral;

            if (spacing[agentIndex])
            {
                t.SideStepBias = _sideStep[agentIndex];
                t.StandoffBias = _standoff[agentIndex];
                t.Assigned = true;
            }

            if (_weaponSet[agentIndex])
            {
                t.PolearmFavor = _polearmFavor[agentIndex];
                t.MeleeFavor = _meleeFavor[agentIndex];
                t.Assigned = true;
            }

            if (_intentSet[agentIndex])
            {
                t.HesitationBias = _hesitation[agentIndex];
                t.AggressionBias = _aggression[agentIndex];
                t.GuardBias = _guard[agentIndex];
                t.CounterBias = _counter[agentIndex];
                t.IntentSideStepBias = _intentSideStep[agentIndex];
                t.Assigned = true;
            }

            return t;
        }

        // ------------------------------------------------------------ spacing (FEATURE 4)
        public static bool IsSpacingSet(int agentIndex)
        {
            bool[] flags = _spacingSet;
            return agentIndex >= 0 && agentIndex < flags.Length && flags[agentIndex];
        }

        public static bool SpacingMatches(int agentIndex, float sideStepBias, float standoffBias)
        {
            if (!IsSpacingSet(agentIndex)) return false;
            return Math.Abs(_sideStep[agentIndex] - sideStepBias) < 0.02f
                && Math.Abs(_standoff[agentIndex] - standoffBias) < 0.02f;
        }

        public static void SetSpacing(int agentIndex, float sideStepBias, float standoffBias)
        {
            if (agentIndex < 0) return;
            EnsureCapacity(agentIndex);

            _sideStep[agentIndex] = sideStepBias;
            _standoff[agentIndex] = standoffBias;
            // Written last so a concurrent reader never sees "set" before the values are in.
            _spacingSet[agentIndex] = true;
        }

        public static void ClearSpacing(int agentIndex)
        {
            bool[] flags = _spacingSet;
            if (agentIndex < 0 || agentIndex >= flags.Length) return;

            flags[agentIndex] = false;
            _sideStep[agentIndex] = 1f;
            _standoff[agentIndex] = 1f;
        }

        // ------------------------------------------------------------- weapon (FEATURE 8)
        public static bool IsWeaponSet(int agentIndex)
        {
            bool[] flags = _weaponSet;
            return agentIndex >= 0 && agentIndex < flags.Length && flags[agentIndex];
        }

        public static bool WeaponMatches(int agentIndex, float polearmFavor, float meleeFavor)
        {
            if (!IsWeaponSet(agentIndex)) return false;
            return Math.Abs(_polearmFavor[agentIndex] - polearmFavor) < 0.02f
                && Math.Abs(_meleeFavor[agentIndex] - meleeFavor) < 0.02f;
        }

        public static void SetWeapon(int agentIndex, float polearmFavor, float meleeFavor)
        {
            if (agentIndex < 0) return;
            EnsureCapacity(agentIndex);

            _polearmFavor[agentIndex] = polearmFavor;
            _meleeFavor[agentIndex] = meleeFavor;
            _weaponSet[agentIndex] = true;
        }

        public static void ClearWeapon(int agentIndex)
        {
            bool[] flags = _weaponSet;
            if (agentIndex < 0 || agentIndex >= flags.Length) return;

            flags[agentIndex] = false;
            _polearmFavor[agentIndex] = 1f;
            _meleeFavor[agentIndex] = 1f;
        }

        // ------------------------------------------------------- intent (FEATURES 9 + 10)
        public static bool IsIntentSet(int agentIndex)
        {
            bool[] flags = _intentSet;
            return agentIndex >= 0 && agentIndex < flags.Length && flags[agentIndex];
        }

        public static bool IntentMatches(int agentIndex, float hesitation, float aggression,
                                         float guard, float counter, float sideStep)
        {
            if (!IsIntentSet(agentIndex)) return false;
            return Math.Abs(_hesitation[agentIndex] - hesitation) < 0.02f
                && Math.Abs(_aggression[agentIndex] - aggression) < 0.02f
                && Math.Abs(_guard[agentIndex] - guard) < 0.02f
                && Math.Abs(_counter[agentIndex] - counter) < 0.02f
                && Math.Abs(_intentSideStep[agentIndex] - sideStep) < 0.02f;
        }

        public static void SetIntent(int agentIndex, float hesitation, float aggression,
                                     float guard, float counter, float sideStep)
        {
            if (agentIndex < 0) return;
            EnsureCapacity(agentIndex);

            _hesitation[agentIndex] = hesitation;
            _aggression[agentIndex] = aggression;
            _guard[agentIndex] = guard;
            _counter[agentIndex] = counter;
            _intentSideStep[agentIndex] = sideStep;
            _intentSet[agentIndex] = true;
        }

        public static void ClearIntent(int agentIndex)
        {
            bool[] flags = _intentSet;
            if (agentIndex < 0 || agentIndex >= flags.Length) return;

            flags[agentIndex] = false;
            _hesitation[agentIndex] = 1f;
            _aggression[agentIndex] = 1f;
            _guard[agentIndex] = 1f;
            _counter[agentIndex] = 1f;
            _intentSideStep[agentIndex] = 1f;
        }

        // ------------------------------------------------------------------ lifecycle
        /// <summary>Drops every group for one agent. For agent removal, not for controllers.</summary>
        public static void Clear(int agentIndex)
        {
            ClearSpacing(agentIndex);
            ClearWeapon(agentIndex);
            ClearIntent(agentIndex);
        }

        public static void Reset()
        {
            Array.Clear(_spacingSet, 0, _spacingSet.Length);
            Array.Clear(_weaponSet, 0, _weaponSet.Length);
            Array.Clear(_intentSet, 0, _intentSet.Length);

            Fill(_sideStep, 1f);
            Fill(_standoff, 1f);
            Fill(_polearmFavor, 1f);
            Fill(_meleeFavor, 1f);
            Fill(_hesitation, 1f);
            Fill(_aggression, 1f);
            Fill(_guard, 1f);
            Fill(_counter, 1f);
            Fill(_intentSideStep, 1f);
        }

        private static void EnsureCapacity(int index)
        {
            if (index < _spacingSet.Length) return;

            int newSize = _spacingSet.Length;
            while (newSize <= index) newSize *= 2;

            var side = NewFilled(newSize, 1f);
            var stand = NewFilled(newSize, 1f);
            var polearm = NewFilled(newSize, 1f);
            var melee = NewFilled(newSize, 1f);
            var hesitation = NewFilled(newSize, 1f);
            var aggression = NewFilled(newSize, 1f);
            var guard = NewFilled(newSize, 1f);
            var counter = NewFilled(newSize, 1f);
            var intentSideStep = NewFilled(newSize, 1f);

            var spacingFlags = new bool[newSize];
            var weaponFlags = new bool[newSize];
            var intentFlags = new bool[newSize];

            Array.Copy(_sideStep, side, _sideStep.Length);
            Array.Copy(_standoff, stand, _standoff.Length);
            Array.Copy(_polearmFavor, polearm, _polearmFavor.Length);
            Array.Copy(_meleeFavor, melee, _meleeFavor.Length);
            Array.Copy(_hesitation, hesitation, _hesitation.Length);
            Array.Copy(_aggression, aggression, _aggression.Length);
            Array.Copy(_guard, guard, _guard.Length);
            Array.Copy(_counter, counter, _counter.Length);
            Array.Copy(_intentSideStep, intentSideStep, _intentSideStep.Length);

            Array.Copy(_spacingSet, spacingFlags, _spacingSet.Length);
            Array.Copy(_weaponSet, weaponFlags, _weaponSet.Length);
            Array.Copy(_intentSet, intentFlags, _intentSet.Length);

            _sideStep = side;
            _standoff = stand;
            _polearmFavor = polearm;
            _meleeFavor = melee;
            _hesitation = hesitation;
            _aggression = aggression;
            _guard = guard;
            _counter = counter;
            _intentSideStep = intentSideStep;

            _spacingSet = spacingFlags;
            _weaponSet = weaponFlags;
            _intentSet = intentFlags;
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
