using System;
using TacticalWarfareAI.Core;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Patches
{
    /// <summary>
    /// FEATURE 2 (individual melee skill by troop tier) and the per-weapon half of
    /// FEATURE 4 (weapon-reach spacing).
    ///
    /// HOOKED METHOD
    ///   TaleWorlds.MountAndBlade.AgentStatCalculateModel.UpdateAgentStats(Agent, AgentDrivenProperties)
    ///   ...and every loaded override of it (SandboxAgentStatCalculateModel,
    ///   CustomBattleAgentStatCalculateModel, MultiplayerAgentStatCalculateModel, plus any
    ///   third-party model such as RBM's). See <see cref="HarmonyTargets"/> for why.
    ///
    /// WHY THIS HOOK
    ///   Agent.UpdateAgentProperties() calls the stat model and then pushes the resulting
    ///   AgentDrivenProperties down into the native engine. A POSTFIX therefore lands in the
    ///   only window where a value can be changed and still reach the engine. A prefix would
    ///   be overwritten; writing the properties from a mission tick would be overwritten too.
    ///
    /// SAFETY
    ///   Postfix only — the original method runs untouched and its return path is unchanged.
    ///   Everything is wrapped; after <see cref="MaxFailures"/> exceptions the patch disarms
    ///   itself rather than spamming a broken game for the rest of the session.
    /// </summary>
    internal static class AgentStatCalculateModelPatch
    {
        private const int MaxFailures = 10;
        private static int _failures;
        private static bool _disarmed;

        /// <summary>
        /// Re-entry depth for the current thread. Stat updates can run on an engine worker
        /// thread, hence [ThreadStatic].
        /// </summary>
        [System.ThreadStatic] private static int _depth;

        /// <summary>
        /// Harmony PREFIX. It changes nothing about the original call (a void prefix with no
        /// bool return can never skip it); it exists purely to count re-entry.
        ///
        /// Every implementation of UpdateAgentStats in the hierarchy is patched, because
        /// virtual dispatch could land on any of them. But a derived model that calls
        /// base.UpdateAgentStats(...) would then fire our postfix TWICE for one logical update,
        /// and the spacing term is multiplicative — it would be applied squared. Only the
        /// outermost postfix is allowed to do work.
        /// </summary>
        public static void UpdateAgentStatsPrefix()
        {
            // Defensive: if the original ever throws, Harmony skips the postfix and the counter
            // leaks. Anything this deep is a leak, not real nesting, so start over.
            if (_depth < 0 || _depth > 8) _depth = 0;
            _depth++;
        }

        /// <summary>
        /// Harmony postfix.
        ///
        /// Parameters are injected POSITIONALLY (__0/__1) rather than by name on purpose:
        /// Harmony matches named parameters against the patched method's own parameter names,
        /// and a third-party override is free to call them something else. Positional binding
        /// works against every override.
        /// </summary>
        public static void UpdateAgentStatsPostfix(Agent __0, AgentDrivenProperties __1)
        {
            _depth--;
            if (_depth > 0) return;  // inner base.UpdateAgentStats call; the outer one will apply
            if (_depth < 0) _depth = 0;

            if (_disarmed) return;

            Agent agent = __0;
            AgentDrivenProperties props = __1;

            if (agent == null || props == null) return;
            if (!agent.IsHuman) return;              // mounts get their stats from the same model
            if (agent.IsPlayerControlled) return;    // never touch the human player's own agent

            try
            {
                float skill = TroopTier.SkillFactorOf(agent);
                AgentTuning tuning = AgentTuningStore.Get(agent.Index);

                // FEATURE 5: fatigue lowers the effective skill the melee knobs are computed
                // from, so exhaustion degrades exactly the behaviours that skill improves —
                // blocking, parry timing, feints — instead of some parallel set of numbers.
                if (TwaSettings.EnableCombatFatigue)
                {
                    float stamina = FatigueStore.GetStamina(agent.Index, FatigueStore.Now);
                    skill *= FatigueStore.MultiplierFor(stamina);
                }

                if (TwaSettings.EnableMeleeSkillScaling)
                {
                    ApplyMeleeCompetence(props, skill);
                }

                if (TwaSettings.EnableSpacingControl)
                {
                    ApplyWeaponReachSpacing(agent, props, tuning);
                }

                if (TwaSettings.EnableWeaponChoice)
                {
                    ApplyWeaponPreference(props, tuning);
                }

                // FEATURES 9 + 10 last, deliberately: they lean on the melee knobs that
                // ApplyMeleeCompetence just wrote, so this is "this man, right now, against
                // this opponent" applied on top of "what this man is generally capable of".
                if (TwaSettings.EnableCombatHesitation || TwaSettings.EnableOpponentReading)
                {
                    ApplyMeleeIntent(props, tuning);
                }
            }
            catch (Exception e)
            {
                _failures++;
                TwaLog.Error("UpdateAgentStats postfix failed (" + _failures + "/" + MaxFailures + ")", e);
                if (_failures >= MaxFailures)
                {
                    _disarmed = true;
                    TwaLog.Error("Disarming AgentStatCalculateModelPatch for the rest of this session.");
                }
            }
        }

        // ------------------------------------------------------------------ feature 2
        /// <summary>
        /// Rewrites the AI duelling knobs so that a Recruit flails and an Elite Cataphract
        /// actually fights: chamber blocks, correct-side parries, ripostes, guard-breaking kicks.
        ///
        /// Bannerlord has no explicit "feint" action for bots. What reads as a feint on screen
        /// is the combination of AIHoldingReadyMaxDuration (winding up and holding), the
        /// AiDecideOnAttackContinue* pair (aborting into a follow-up), and a low
        /// AiRandomizedDefendDirectionChance (no more random guessing on defence). Those are
        /// the levers used below; there is no hidden feint flag being unlocked here.
        /// </summary>
        private static void ApplyMeleeCompetence(AgentDrivenProperties p, float skill)
        {
            float strength = Clamp(TwaSettings.MeleeSkillStrength, 0f, 1f);
            if (strength <= 0f) return;

            // Chamber blocks and kicks are elite-only: squaring the factor keeps low tiers at ~0.
            float eliteOnly = skill * skill;
            float veteran = skill * skill * skill;

            // --- defence -----------------------------------------------------------------
            p.AIBlockOnDecideAbility                        = Blend(p.AIBlockOnDecideAbility,                        Lerp(0.20f, 0.98f, skill),      strength);
            p.AIParryOnDecideAbility                        = Blend(p.AIParryOnDecideAbility,                        Lerp(0.10f, 0.95f, skill),      strength);
            p.AIParryOnAttackAbility                        = Blend(p.AIParryOnAttackAbility,                        Lerp(0.05f, 0.90f, skill),      strength);
            p.AIParryOnAttackingContinueAbility             = Blend(p.AIParryOnAttackingContinueAbility,             Lerp(0.05f, 0.85f, skill),      strength);
            p.AiParryDecisionChangeValue                    = Blend(p.AiParryDecisionChangeValue,                    Lerp(0.30f, 0.95f, skill),      strength);
            p.AiDefendWithShieldDecisionChanceValue         = Blend(p.AiDefendWithShieldDecisionChanceValue,         Lerp(0.30f, 0.98f, skill),      strength);
            p.AiUseShieldAgainstEnemyMissileProbability     = Blend(p.AiUseShieldAgainstEnemyMissileProbability,     Lerp(0.40f, 1.00f, skill),      strength);
            p.AiRaiseShieldDelayTimeBase                    = Blend(p.AiRaiseShieldDelayTimeBase,                    Lerp(0.70f, 0.05f, skill),      strength); // lower = faster
            p.AiRandomizedDefendDirectionChance             = Blend(p.AiRandomizedDefendDirectionChance,             Lerp(0.85f, 0.03f, skill),      strength); // lower = reads the real attack direction

            // --- reading the opponent ----------------------------------------------------
            p.AIRealizeBlockingFromIncorrectSideAbility     = Blend(p.AIRealizeBlockingFromIncorrectSideAbility,     Lerp(0.05f, 0.95f, skill),      strength);
            p.AIDecideOnRealizeEnemyBlockingAttackAbility   = Blend(p.AIDecideOnRealizeEnemyBlockingAttackAbility,   Lerp(0.05f, 0.90f, skill),      strength);
            p.AIEstimateStunDurationPrecision               = Blend(p.AIEstimateStunDurationPrecision,               Lerp(0.10f, 0.95f, skill),      strength);
            p.AISetNoAttackTimerAfterBeingHitAbility        = Blend(p.AISetNoAttackTimerAfterBeingHitAbility,        Lerp(0.05f, 0.90f, skill),      strength);
            p.AISetNoAttackTimerAfterBeingParriedAbility    = Blend(p.AISetNoAttackTimerAfterBeingParriedAbility,    Lerp(0.05f, 0.90f, skill),      strength);
            p.AISetNoDefendTimerAfterHittingAbility         = Blend(p.AISetNoDefendTimerAfterHittingAbility,         Lerp(0.05f, 0.90f, skill),      strength);
            p.AISetNoDefendTimerAfterParryingAbility        = Blend(p.AISetNoDefendTimerAfterParryingAbility,        Lerp(0.05f, 0.90f, skill),      strength);

            // --- offence, including the feint-like behaviour -----------------------------
            p.AIDecideOnAttackChance                        = Blend(p.AIDecideOnAttackChance,                        Lerp(0.10f, 0.90f, skill),      strength);
            p.AIAttackOnParryChance                         = Blend(p.AIAttackOnParryChance,                         Lerp(0.05f, 0.65f, skill),      strength); // riposte
            p.AiAttackOnParryTiming                         = Blend(p.AiAttackOnParryTiming,                         Lerp(-0.30f, 0.40f, skill),     strength);
            p.AiAttackCalculationMaxTimeFactor              = Blend(p.AiAttackCalculationMaxTimeFactor,              Lerp(0.35f, 1.00f, skill),      strength);
            p.AiDecideOnAttackContinueAction                = Blend(p.AiDecideOnAttackContinueAction,                Lerp(0.05f, 0.80f, skill),      strength);
            p.AiDecideOnAttackingContinue                   = Blend(p.AiDecideOnAttackingContinue,                   Lerp(0.05f, 0.75f, skill),      strength);
            p.AiDecideOnAttackWhenReceiveHitTiming          = Blend(p.AiDecideOnAttackWhenReceiveHitTiming,          Lerp(-0.20f, 0.35f, skill),     strength);
            p.AIHoldingReadyMaxDuration                     = Blend(p.AIHoldingReadyMaxDuration,                     Lerp(0.00f, 0.70f, skill),      strength);
            p.AIHoldingReadyVariationPercentage             = Blend(p.AIHoldingReadyVariationPercentage,             Lerp(0.00f, 0.80f, skill),      strength);
            p.AiAttackingShieldDefenseChance                = Blend(p.AiAttackingShieldDefenseChance,                Lerp(0.10f, 0.85f, skill),      strength);
            p.AiAttackingShieldDefenseTimer                 = Blend(p.AiAttackingShieldDefenseTimer,                 Lerp(0.10f, 0.80f, skill),      strength);

            // --- techniques reserved for elites ------------------------------------------
            p.AiTryChamberAttackOnDecide                    = Blend(p.AiTryChamberAttackOnDecide,                    Lerp(0.00f, 0.45f, eliteOnly),  strength);
            p.AiKick                                        = Blend(p.AiKick,                                        Lerp(0.00f, 0.65f, veteran),    strength);

            // NOTE deliberately NOT touched:
            //   AiCheckDecideSimpleBehaviorInterval / AiCheckDoSimpleBehaviorInterval /
            //   AiCheckApplyMovementInterval / AiCheckCalculateMovementInterval
            // Those are how OFTEN the native AI re-thinks. Lowering them makes bots look
            // sharper but multiplies AI CPU cost by the same factor for every one of the
            // 1000+ agents on the field. Not worth the frame time.
        }

        // ------------------------------------------------------------------ feature 4a
        /// <summary>
        /// Ties preferred engagement distance to the reach of the weapon actually in hand, so
        /// a pikeman holds the point out and a sword-and-board man steps inside.
        ///
        /// AiMinimumDistanceToContinueFactor is the native knob for "how close before I stop
        /// closing". We MULTIPLY the model's own output instead of overwriting it, so the
        /// result still respects whatever the base game (or another combat mod) computed.
        /// </summary>
        private static void ApplyWeaponReachSpacing(Agent agent, AgentDrivenProperties p, AgentTuning tuning)
        {
            float reachFactor = 1f;

            MissionWeapon wielded = agent.WieldedWeapon;
            if (!wielded.IsEmpty)
            {
                WeaponComponentData usage = wielded.CurrentUsageItem;
                if (usage != null && usage.IsMeleeWeapon)
                {
                    float reach = usage.GetRealWeaponLength();
                    if (reach > 1f)
                    {
                        float reference = TwaSettings.ReferenceWeaponReach;
                        if (reference < 1f) reference = 1f;
                        reachFactor = Clamp(reach / reference,
                                            TwaSettings.MinSpacingFactor,
                                            TwaSettings.MaxSpacingFactor);
                    }
                }
            }

            float standoff = reachFactor * (tuning.StandoffBias <= 0f ? 1f : tuning.StandoffBias);

            float current = p.AiMinimumDistanceToContinueFactor;
            p.AiMinimumDistanceToContinueFactor = current > 0.01f ? current * standoff : standoff;

            // Side-stepping is how the engine expresses "work around him" rather than
            // "push straight into his shield". The mission tick raises this for agents that
            // are blobbed up or that have a local numbers advantage worth exploiting.
            if (tuning.SideStepBias > 0f)
            {
                float side = p.AiMoveEnemySideTimeValue;
                p.AiMoveEnemySideTimeValue = side > 0.01f ? side * tuning.SideStepBias : tuning.SideStepBias;
            }
        }

        // ------------------------------------------------------------------ feature 8
        /// <summary>
        /// Applies the weapon-preference bias the mission pass computed for this agent — the
        /// spearman whose enemy is inside the point wants his sword, the one holding a braced
        /// line wants his spear.
        ///
        /// MULTIPLIES rather than assigns, for the same reason as the spacing term: the base
        /// model (or another combat mod) may have its own opinion about weapon preference, and
        /// this is a lean on that opinion, not a replacement for it.
        /// </summary>
        private static void ApplyWeaponPreference(AgentDrivenProperties p, AgentTuning tuning)
        {
            if (!tuning.Assigned) return;

            if (tuning.PolearmFavor > 0f && Math.Abs(tuning.PolearmFavor - 1f) > 0.001f)
            {
                float current = p.AiWeaponFavorMultiplierPolearm;
                p.AiWeaponFavorMultiplierPolearm = current > 0.01f
                    ? current * tuning.PolearmFavor
                    : tuning.PolearmFavor;
            }

            if (tuning.MeleeFavor > 0f && Math.Abs(tuning.MeleeFavor - 1f) > 0.001f)
            {
                float current = p.AiWeaponFavorMultiplierMelee;
                p.AiWeaponFavorMultiplierMelee = current > 0.01f
                    ? current * tuning.MeleeFavor
                    : tuning.MeleeFavor;
            }
        }

        // ------------------------------------------------------------- features 9 + 10
        /// <summary>
        /// Applies the per-man, per-opponent disposition computed by the mission pass: how
        /// willing he is to close (fear), and how he holds himself against the specific weapon
        /// in front of him.
        ///
        /// All four terms MULTIPLY what is already there, and the probability-shaped ones are
        /// clamped to 1 afterwards — several of these knobs are chances, and an "ability" above
        /// 1.0 is not a documented input, so a stacked bias must not push one past it.
        /// </summary>
        private static void ApplyMeleeIntent(AgentDrivenProperties p, AgentTuning tuning)
        {
            if (Math.Abs(tuning.HesitationBias - 1f) > 0.001f)
            {
                // The gap between the lines: a longer movement delay is the engine's own way of
                // expressing "he is not walking in yet".
                float delay = p.AiMovementDelayFactor;
                p.AiMovementDelayFactor = delay > 0.01f
                    ? delay * tuning.HesitationBias
                    : tuning.HesitationBias;
            }

            if (Math.Abs(tuning.AggressionBias - 1f) > 0.001f)
            {
                p.AIDecideOnAttackChance = Clamp(p.AIDecideOnAttackChance * tuning.AggressionBias, 0f, 1f);
                p.AiDecideOnAttackContinueAction =
                    Clamp(p.AiDecideOnAttackContinueAction * tuning.AggressionBias, 0f, 1f);
            }

            if (Math.Abs(tuning.GuardBias - 1f) > 0.001f)
            {
                p.AIBlockOnDecideAbility = Clamp(p.AIBlockOnDecideAbility * tuning.GuardBias, 0f, 1f);
                p.AIParryOnDecideAbility = Clamp(p.AIParryOnDecideAbility * tuning.GuardBias, 0f, 1f);
                p.AiDefendWithShieldDecisionChanceValue =
                    Clamp(p.AiDefendWithShieldDecisionChanceValue * tuning.GuardBias, 0f, 1f);
            }

            if (Math.Abs(tuning.CounterBias - 1f) > 0.001f)
            {
                p.AiTryChamberAttackOnDecide = Clamp(p.AiTryChamberAttackOnDecide * tuning.CounterBias, 0f, 1f);
                p.AIAttackOnParryChance = Clamp(p.AIAttackOnParryChance * tuning.CounterBias, 0f, 1f);
                p.AIParryOnAttackAbility = Clamp(p.AIParryOnAttackAbility * tuning.CounterBias, 0f, 1f);
            }
        }

        // ------------------------------------------------------------------ tiny math
        private static float Lerp(float a, float b, float t)
        {
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;
            return a + (b - a) * t;
        }

        /// <summary>Blends the model's own value towards ours, so MeleeSkillStrength=0 is pure vanilla.</summary>
        private static float Blend(float vanilla, float desired, float strength)
        {
            return vanilla + (desired - vanilla) * strength;
        }

        private static float Clamp(float v, float min, float max)
        {
            return v < min ? min : (v > max ? max : v);
        }

        internal static void ResetSession()
        {
            _failures = 0;
            _disarmed = false;
            _depth = 0;
        }
    }
}
