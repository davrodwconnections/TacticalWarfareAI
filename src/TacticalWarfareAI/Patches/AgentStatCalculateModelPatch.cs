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
            if (_depth < 0) _depth = 0;
            _depth++;
        }

        /// <summary>
        /// Harmony FINALIZER — the only place the depth counter is decremented.
        ///
        /// This used to live at the top of the postfix, which was a real and permanent bug:
        /// Harmony does not run a postfix when the original method throws, so one exception in
        /// ANY implementation of UpdateAgentStats (ours, the base game's, or another mod's)
        /// leaked the counter by one. From that point the counter sat at 1, every later call
        /// decremented to 1 again and concluded "I am a nested call", and the postfix never
        /// applied anything again for the rest of the session — silently killing features 2,
        /// 4a, 5, 8, 9, 10 and 13 together.
        ///
        /// A finalizer runs on both the normal and the exceptional path. Returning null (rather
        /// than the exception) would swallow the error, so this returns nothing and lets any
        /// original exception propagate exactly as it would without us.
        /// </summary>
        public static void UpdateAgentStatsFinalizer()
        {
            _depth--;
            if (_depth < 0) _depth = 0;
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
            // Only the OUTERMOST call applies. The counter is decremented by the finalizer, not
            // here, so at this point our own frame is still counted: depth 1 means outermost.
            if (_depth != 1) return;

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

                // The player's own combat-difficulty setting scales every skill-derived knob
                // below. Without this the mod ignored a slider the player deliberately moved:
                // an army fought identically on Easy and on Realistic. Applied to `skill` rather
                // than to each knob so it reaches features 2, 9, 10 and 17 in one place.
                skill *= TwaSettings.DifficultyFactor();

                // FEATURE 5: fatigue lowers the effective skill the melee knobs are computed
                // from, so exhaustion degrades exactly the behaviours that skill improves —
                // blocking, parry timing, feints — instead of some parallel set of numbers.
                float staminaFraction = 1f;
                if (TwaSettings.EnableCombatFatigue)
                {
                    float stamina = FatigueStore.GetStamina(agent.Index, FatigueStore.Now);
                    staminaFraction = stamina / FatigueStore.FullStamina;
                    if (staminaFraction < 0f) staminaFraction = 0f;
                    if (staminaFraction > 1f) staminaFraction = 1f;

                    skill *= FatigueStore.MultiplierFor(stamina);
                }

                if (TwaSettings.EnableMeleeSkillScaling)
                {
                    ApplyMeleeCompetence(props, skill);
                }

                // FEATURE 17: tiredness in the body, not only in the judgement. Feature 5 alone
                // made an exhausted man decide worse while still moving like a fresh one, which
                // reads as unfair rather than as tired. These are the fields the engine uses for
                // how the body actually performs.
                if (TwaSettings.EnableCombatFatigue && TwaSettings.EnablePhysicalFatigue)
                {
                    ApplyPhysicalFatigue(props, staminaFraction);

                    // Only counted when the man is tired enough for it to be visible. Counting
                    // every call would report a number the size of the army whether the feature
                    // was doing anything or not, which is worse than no counter at all.
                    if (staminaFraction < 0.9f) _tiredBodies++;
                }

                // FEATURE 18: a recruit and a veteran should not shoot alike. Nothing in this mod
                // wrote a single ranged property before this — archer accuracy was entirely the
                // engine's, identical for every man on the field.
                if (TwaSettings.EnableRangedSkill && IsWieldingRanged(agent))
                {
                    ApplyRangedCompetence(props, skill);
                    _rangedTuned++;
                }

                if (TwaSettings.EnableSpacingControl)
                {
                    ApplyWeaponReachSpacing(agent, props, tuning);
                }

                // EITHER FLAG, not just feature 8's. Both features write the same weapon-favour
                // group, and this is the only path by which that group reaches the engine.
                //
                // Gated on EnableWeaponChoice alone, feature 13 was silently dead whenever
                // feature 8 was off: WeaponChoiceController still ran its anti-cavalry branch,
                // still wrote the bias, still ticked `spearsHeld` — and the numbers were then
                // dropped on the floor here. A counter that moves while the feature does nothing
                // is worse than a counter stuck at zero, because it reads as proof of life.
                //
                // It never showed in the standalone mod, where both default to on. It surfaces
                // the moment feature 8 is switched off and 13 left on, which is exactly the
                // configuration the RBM patch ships: RBM has its own weapon-favour system and no
                // cavalry contact test at all. The mission logic already gated the pass on both
                // flags; this was the one place that did not agree with it.
                if (TwaSettings.EnableWeaponChoice || TwaSettings.EnableAntiCavalrySpear)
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
        // Counters for features 17 and 18. Without one, there is no way to tell a feature that
        // ran and had no visible effect from one that never executed — and this project has
        // shipped several of the latter believing they were the former.
        private static int _tiredBodies;
        private static int _rangedTuned;

        /// <summary>Read-and-reset for the mission-logic heartbeat.</summary>
        public static void TakeStatCounters(out int tiredBodies, out int rangedTuned)
        {
            tiredBodies = _tiredBodies;
            rangedTuned = _rangedTuned;
            _tiredBodies = 0;
            _rangedTuned = 0;
        }

        /// <summary>Is this man holding a bow, crossbow or thrown weapon right now?</summary>
        private static bool IsWieldingRanged(Agent agent)
        {
            MissionWeapon w = agent.WieldedWeapon;
            if (w.IsEmpty) return false;

            var usage = w.CurrentUsageItem;
            return usage != null && usage.IsRangedWeapon;
        }

        /// <summary>
        /// FEATURE 17 — tiredness in the body.
        ///
        /// Feature 5 already bends the melee JUDGEMENT knobs with stamina, so a spent man blocks
        /// worse and mistimes his parries. What was missing is that he also swings slower, walks
        /// slower and takes longer to steady a bow. Without that half, exhaustion reads as the
        /// game cheating rather than as a man who has been fighting for ten minutes in armour.
        ///
        /// Multiplies rather than assigns, so it composes with whatever the underlying model —
        /// vanilla, ROT, NavalDLC — decided this man's body could do.
        /// </summary>
        private static void ApplyPhysicalFatigue(AgentDrivenProperties p, float stamina)
        {
            float strength = Clamp(TwaSettings.PhysicalFatigueStrength, 0f, 1f);
            if (strength <= 0f) return;

            // Each floor is how much of the stat survives at zero stamina. Movement is punished
            // least: a knackered man still walks, he just cannot fight well. Swing speed is
            // punished carefully — this is the exact stat that was reported as feeling wrong
            // when it was too low, so the floor stays high and the whole effect is scalable.
            p.SwingSpeedMultiplier              *= Blend(1f, Lerp(TwaSettings.FatigueSwingFloor,   1f, stamina), strength);
            p.ThrustOrRangedReadySpeedMultiplier *= Blend(1f, Lerp(TwaSettings.FatigueSwingFloor,  1f, stamina), strength);
            p.HandlingMultiplier                *= Blend(1f, Lerp(TwaSettings.FatigueHandlingFloor, 1f, stamina), strength);
            p.OffhandWeaponDefendSpeedMultiplier *= Blend(1f, Lerp(TwaSettings.FatigueHandlingFloor, 1f, stamina), strength);
            p.MaxSpeedMultiplier                *= Blend(1f, Lerp(TwaSettings.FatigueMoveFloor,    1f, stamina), strength);
            p.ReloadSpeed                       *= Blend(1f, Lerp(TwaSettings.FatigueHandlingFloor, 1f, stamina), strength);

            // Higher is WORSE here: it is how long the man must hold still before his shot is at
            // its best. A tired archer takes longer to steady.
            p.WeaponBestAccuracyWaitTime        *= Blend(1f, Lerp(1.35f, 1f, stamina), strength);
        }

        /// <summary>
        /// FEATURE 18 — a recruit and a veteran do not shoot alike.
        ///
        /// Before this the mod wrote not one ranged property: every archer on the field, levy or
        /// royal huntsman, aimed with exactly the engine's default hand. All the melee work of
        /// features 2, 9 and 10 had no counterpart for the men who do most of the killing at
        /// range.
        ///
        /// Error fields are INVERTED — larger is worse — so they lerp from a big number at zero
        /// skill down to a small one at full.
        /// </summary>
        private static void ApplyRangedCompetence(AgentDrivenProperties p, float skill)
        {
            float strength = Clamp(TwaSettings.RangedSkillStrength, 0f, 1f);
            if (strength <= 0f) return;

            // How often he looses at all. A veteran keeps up a steady rate; a levy dithers.
            p.AiShootFreq            = Blend(p.AiShootFreq,            Lerp(0.15f, 0.90f, skill), strength);

            // Aiming error. Bigger = worse, hence the descending lerp.
            p.AiShooterError         = Blend(p.AiShooterError,         Lerp(0.030f, 0.004f, skill), strength);
            p.AiRangerLeadErrorMin   = Blend(p.AiRangerLeadErrorMin,   Lerp(-0.60f, -0.05f, skill), strength);
            p.AiRangerLeadErrorMax   = Blend(p.AiRangerLeadErrorMax,   Lerp(0.60f,  0.05f, skill), strength);
            p.AiRangerVerticalErrorMultiplier   = Blend(p.AiRangerVerticalErrorMultiplier,   Lerp(0.90f, 0.10f, skill), strength);
            p.AiRangerHorizontalErrorMultiplier = Blend(p.AiRangerHorizontalErrorMultiplier, Lerp(0.90f, 0.10f, skill), strength);

            // How much moving and swaying spoils the shot. A trained man is steadier.
            p.WeaponMaxMovementAccuracyPenalty  = Blend(p.WeaponMaxMovementAccuracyPenalty,  Lerp(0.40f, 0.08f, skill), strength);
            p.WeaponMaxUnsteadyAccuracyPenalty  = Blend(p.WeaponMaxUnsteadyAccuracyPenalty,  Lerp(0.40f, 0.08f, skill), strength);
        }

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
            // The field this mod never wrote, and the reason vanilla melee looks like two rows of
            // machines taking turns. The engine's own description: "chance of attack instead of
            // anything else; at 0 the AI never attacks on its own". AIDecideOnAttackChance is a
            // different question — that one is "having decided to act, do I swing". This one
            // decides whether he acts at all this beat, which is what produces the pauses,
            // circling and feeling-out that a real fight is mostly made of.
            //
            // OFF BY DEFAULT, AND THAT IS A RESULT, NOT AN OVERSIGHT. Realistic Battle Mod runs
            // 0.10-0.15 here and its combat is admired for being patient. Copying it at a
            // supposedly safer 0.15-0.35 was still far too low, because THIS MOD ALREADY HAS A
            // HESITATION FEATURE. Stacking the two produced exactly what feature 9 had just been
            // retuned to eliminate: two ranks standing still, waiting for each other, described
            // from the battlefield as "a children's game". RBM can afford these numbers because
            // it has no feature 9; this mod cannot.
            //
            // Left in, switchable, with the range exposed — it is a real engine lever and worth
            // revisiting deliberately, with feature 9 weakened to make room for it. It is not
            // worth having on by accident.
            if (TwaSettings.EnableAttackOnDecide)
            {
                p.AIAttackOnDecideChance                    = Blend(p.AIAttackOnDecideChance,
                    Lerp(TwaSettings.AttackOnDecideMin, TwaSettings.AttackOnDecideMax, skill),      strength);
            }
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
                    // GetRealWeaponLength() returns METRES: its body is the item XML's
                    // centimetre value divided by 100, plus the grip offset. ReferenceWeaponReach
                    // used to default to 110, i.e. it was written as though this were
                    // centimetres — so every weapon scored 1.1/110 = 0.01 and clamped to
                    // MinSpacingFactor. That was not a subtle error: every soldier in the game
                    // was told to close to the tightest allowed distance, which is the exact
                    // opposite of what this feature exists to do for polearms.
                    float reach = usage.GetRealWeaponLength();
                    if (reach > 0.2f)
                    {
                        float reference = TwaSettings.ReferenceWeaponReach;
                        if (reference < 0.2f) reference = 0.2f;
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

                // Only meaningful when the mod owns this field at all; when it is left to the
                // engine, biasing it here would quietly reintroduce the passivity that switching
                // it off was meant to remove.
                if (TwaSettings.EnableAttackOnDecide)
                {
                    // Must scale with the other two, or feature 9's surge would be half-hearted:
                    // a man chosen to press the attack would still refuse to act on most beats,
                    // because AIAttackOnDecideChance gates whether he does anything at all.
                    p.AIAttackOnDecideChance =
                        Clamp(p.AIAttackOnDecideChance * tuning.AggressionBias, 0f, 1f);
                }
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

            // FEATURE 10's shield play. This multiplies the SAME engine property as the spacing
            // group's side-step, and that is deliberate: the two are independent reasons to work
            // sideways, so they compose. It is applied from the intent group precisely so that
            // features 4 and 14 suppressing anti-blob circling in a settled duel cannot also
            // suppress this — the state where a man is circling one specific shield IS a settled
            // duel, so sharing the spacing channel would have made this branch dead code.
            if (Math.Abs(tuning.IntentSideStepBias - 1f) > 0.001f)
            {
                float side = p.AiMoveEnemySideTimeValue;
                p.AiMoveEnemySideTimeValue = side > 0.01f
                    ? side * tuning.IntentSideStepBias
                    : tuning.IntentSideStepBias;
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
