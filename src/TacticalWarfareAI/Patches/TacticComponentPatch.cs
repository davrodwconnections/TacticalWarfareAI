using System;
using TacticalWarfareAI.Combat;
using TacticalWarfareAI.Core;
using TacticalWarfareAI.Tactics;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Patches
{
    /// <summary>
    /// FEATURE 1 entry point (tactical formation intelligence).
    ///
    /// HOOKED METHOD
    ///   TaleWorlds.MountAndBlade.TacticComponent.TickOccasionally()
    ///   ...and every loaded override: TacticCharge, TacticDefensiveLine, TacticFullScaleAttack,
    ///   TacticRangedHarrassmentOffensive, TacticDefensiveEngagement, the siege tactics, and
    ///   any tactic added by another mod. TeamAIComponent.Tick() calls TickOccasionally() on the
    ///   currently selected tactic roughly a few times per second — that is the native
    ///   "commander re-thinks" beat, which is exactly where our reaction logic belongs.
    ///
    /// WHY A POSTFIX AND NOT A PREFIX
    ///   Running AFTER the native tactic means the native tactic has already issued its own
    ///   arrangement and movement orders for this beat. Ours are applied on top, so we win the
    ///   tick without ever suppressing the base game's decision-making. Nothing is skipped and
    ///   no original return value is altered — remove the mod and behaviour is bit-for-bit vanilla.
    /// </summary>
    internal static class TacticComponentPatch
    {
        private const int MaxFailures = 10;
        private static int _failures;
        private static bool _disarmed;

        [System.ThreadStatic] private static int _depth;

        /// <summary>
        /// Harmony PREFIX — re-entry counter only, it never skips the original.
        ///
        /// Same reason as in <see cref="AgentStatCalculateModelPatch"/>: every override in the
        /// TacticComponent hierarchy is patched, so a tactic that calls
        /// base.TickOccasionally() would fire our postfix from the INNER call first. Acting
        /// there would mean issuing our orders before the real tactic had issued its own, and
        /// the tactic would immediately overwrite them. Only the outermost postfix acts.
        /// </summary>
        public static void TickOccasionallyPrefix()
        {
            if (_depth < 0) _depth = 0;
            _depth++;
        }

        /// <summary>
        /// Harmony FINALIZER — the only place the depth counter is decremented. It runs whether
        /// or not the original threw, which the postfix does not. See the identical note in
        /// <see cref="AgentStatCalculateModelPatch.UpdateAgentStatsFinalizer"/>: decrementing in
        /// the postfix meant one exception from any tactic (including another mod's) left the
        /// counter stuck at 1 and silently killed every formation-beat feature for the session.
        /// </summary>
        public static void TickOccasionallyFinalizer()
        {
            _depth--;
            if (_depth < 0) _depth = 0;
        }

        public static void TickOccasionallyPostfix(TacticComponent __instance)
        {
            // Only the OUTERMOST beat acts. The finalizer owns the decrement, so our own frame
            // is still counted here: depth 1 means outermost.
            if (_depth != 1) return;

            if (_disarmed) return;
            if (!TwaSettings.AnyTacticBeatFeature) return;
            if (__instance == null) return;

            try
            {
                // FEATURE 26 RUNS BEFORE EVERYTHING ELSE ON THIS BEAT. It is the only thing here
                // that decides what a formation is TRYING to do; every controller below reacts to
                // a formation that has already made up its mind. Running it last would mean each
                // beat's orders were issued against the previous beat's decision.
                //
                // It takes nothing and holds nothing — the decision is a value the others read —
                // so unlike every other entry in this list its ordering cannot strand engine state.
                if (TwaSettings.EnableFormationMindset) FormationMindset.OnTacticTicked(__instance);

                // The cavalry cycle runs FIRST: it decides whether a squadron is riding clear
                // this beat, and the pincer logic then asks it (OwnsMovement) before issuing a
                // movement order of its own. The other order would let the pincer aim a
                // squadron that is already mid-withdrawal.
                if (TwaSettings.EnableCavalryCycle) CavalryCycleController.OnTacticTicked(__instance);
                // FIVE features share this one controller — 1, 4's formation half, 19, 20 and 21 —
                // so it has to run when ANY of them is enabled, and each branch inside tests its
                // own flag. Listing only some of them here is exactly how a feature ends up
                // silently dead: it happened to feature 4 when this gate named only feature 1.
                if (TwaSettings.EnableFormationIntelligence ||
                    TwaSettings.EnableSpacingControl ||
                    TwaSettings.EnableBraceAgainstCavalry ||
                    TwaSettings.EnableWeaponAwareArrangement ||
                    TwaSettings.EnableDirectedCharge ||
                    TwaSettings.EnableSkirmishHold)
                {
                    FormationReactionController.OnTacticTicked(__instance);
                }
                if (TwaSettings.EnablePositioning) PositioningController.OnTacticTicked(__instance);
                if (TwaSettings.EnableFireDiscipline) FireDisciplineController.OnTacticTicked(__instance);
                if (TwaSettings.EnableMoraleShock)
                {
                    MoraleController.OnFormationBeat(Mission.Current, __instance.Team);
                }

                // A clean beat clears the strike count, so MaxFailures means ten CONSECUTIVE
                // failures. Otherwise a rare transient fault in one controller accumulates over
                // a whole session and eventually disarms the other one along with it.
                _failures = 0;
            }
            catch (Exception e)
            {
                _failures++;
                TwaLog.Error("TacticComponent.TickOccasionally postfix failed (" + _failures + "/" + MaxFailures + ")", e);
                if (_failures >= MaxFailures)
                {
                    _disarmed = true;

                    // Disarming without cleaning up would leave the battle frozen in whatever
                    // half-applied state we had reached: formations on hold-your-fire that
                    // nobody will ever release, squadrons mid-withdrawal whose state machine
                    // has stopped ticking, cavalry facing a rally point they were told to
                    // reach. Give all of it back to the native commander before going quiet.
                    ReleaseBorrowedFormationState();

                    TwaLog.Error("Disarming TacticComponentPatch for the rest of this session.");
                }
            }
        }

        /// <summary>
        /// Hands every formation-level thing we borrowed back to the native commander. Wrapped
        /// separately because this runs on the failure path, where the last thing wanted is a
        /// second exception on the way out.
        /// </summary>
        private static void ReleaseBorrowedFormationState()
        {
            try
            {
                FireDisciplineController.ReleaseAll();
                CavalryCycleController.ReleaseAll();
                // ReleaseAllHolds before Reset: features 19 and 24 leave formations standing on
                // a Move order, and Reset only clears the record of that. Clearing the record
                // without undoing the order is how a formation ends up frozen for the rest of a
                // battle with nothing in the log to explain it.
                FormationReactionController.ReleaseAllHolds();
                FormationReactionController.Reset();
                // ReleaseAll, not Reset: 6c leaves archer formations in a borrowed arrangement,
                // and Reset only clears our bookkeeping. Clearing the record of what we changed
                // without changing it back is how state gets stranded on the engine forever.
                PositioningController.ReleaseAll();
                CavalryRouting.Reset();
            }
            catch (Exception e)
            {
                TwaLog.Error("Failed to release formation state while disarming.", e);
            }
        }

        internal static void ResetSession()
        {
            _failures = 0;
            _disarmed = false;
            _depth = 0;
        }
    }
}
