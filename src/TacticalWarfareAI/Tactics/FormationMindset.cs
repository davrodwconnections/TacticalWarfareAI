using System.Collections.Generic;
using TacticalWarfareAI.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Tactics
{
    /// <summary>What a formation has decided to do about the enemy in front of it.</summary>
    internal enum Mindset
    {
        /// <summary>No opinion. Every weight is left exactly as the engine computed it.</summary>
        None = 0,

        /// <summary>Press the attack.</summary>
        Engage,

        /// <summary>Stand where we are and let them come to us.</summary>
        Hold,

        /// <summary>Give ground on purpose, in order, while still facing them.</summary>
        FallBack,

        /// <summary>Go round their left.</summary>
        FlankLeft,

        /// <summary>Go round their right.</summary>
        FlankRight,

        /// <summary>Too weak alone — close up on the nearest friendly formation.</summary>
        Rally,
    }

    /// <summary>
    /// FEATURE 26 — the formation decides for itself.
    ///
    /// THIS IS THE ARCHITECTURAL CHANGE, not another behaviour bolted on the side, so it is worth
    /// stating plainly what was wrong before.
    ///
    /// Up to v2.5 every tactical feature in this mod reached into a formation and took something:
    /// feature 19 borrowed its MovementOrder to halt it, feature 24 borrowed it again to hold it
    /// at throwing distance, feature 6 issued movement orders for high ground, feature 12 claimed
    /// its movement for the cavalry cycle, feature 16 wrote SetTargetPosition on its men. Each one
    /// then had to give the borrowed state back on every exit path, and the features had to agree
    /// among themselves who was allowed to touch what — HoldsPosition(), OwnsMovement(), and a
    /// comment warning that the next feature to hold a formation still must be remembered in two
    /// places.
    ///
    /// That is the shape of a mod fighting the engine for the steering wheel, and it produced a
    /// specific, repeated class of failure. Feature 16 shoved men sideways while the engine was
    /// walking them at the enemy, and the men did neither: "they stay apart, they do not fight",
    /// twice. The 1.1 m push was never the bug. Competing for the same control was.
    ///
    /// WHAT THIS DOES INSTEAD. The engine already has an arbiter. Every formation holds a set of
    /// BehaviorComponents, each returns a score from GetAiWeight(), and FormationAI.FindBestBehavior
    /// picks the winner. That is the decision layer, and it is extensible by design.
    ///
    /// So this mod stops taking the wheel and starts voting. This class decides what the formation
    /// SHOULD be doing; BehaviorWeightPatch turns that into weight on the engine's own scale; and
    /// FindBestBehavior still makes the final call.
    ///
    /// THREE THINGS FALL OUT OF THAT, and they are the reason this is worth the rewrite:
    ///
    ///   * There is no borrowed state, so there is nothing to restore. The entire family of "the
    ///     mod left a formation stuck because an exit path forgot to hand something back" cannot
    ///     occur — that failure needs something to have been taken, and nothing is taken.
    ///
    ///   * Ownership stops being a negotiation between features. There is one decision per
    ///     formation, in one place, and everything else reads it. No feature needs to ask another
    ///     feature's permission to move a formation.
    ///
    ///   * Another mod that patches the same behaviours still composes with us. A scaled weight
    ///     is just a number on a scale the engine defined; a hijacked MovementOrder is not.
    ///
    /// WHAT IT IS NOT. It does not replace the native behaviours with reimplementations the way
    /// RBM does. Those are thousands of lines of movement code, and rewriting BehaviorCharge to
    /// own the charge is a great deal of risk to buy control this mod can get by weighting it.
    /// The behaviours the engine has no equivalent for — the wedge, the deliberate withdrawal —
    /// get added as new BehaviorComponents competing on the same scale, which is the supported
    /// path and does not put a single native behaviour at risk.
    ///
    /// HYSTERESIS IS NOT OPTIONAL. A formation that re-decides every beat oscillates, and an
    /// oscillating formation walks in place — the exact symptom feature 16 produced by nudging
    /// men every 2.5 s in a fresh arbitrary direction. A decision is held for MindsetCommitSeconds
    /// whatever happens, and only re-examined after that.
    /// </summary>
    internal static class FormationMindset
    {
        private struct Decision
        {
            public Mindset What;
            public float Until;
        }

        private static readonly Dictionary<Formation, Decision> Decisions =
            new Dictionary<Formation, Decision>();

        /// <summary>Per-team, keyed by TeamIndex. A single shared timestamp starves one army.</summary>
        private static readonly Dictionary<int, float> NextPassByTeam = new Dictionary<int, float>();

        private static int _decisions;
        private static int _aggressive;
        private static int _defensive;

        public static void Reset()
        {
            Decisions.Clear();
            NextPassByTeam.Clear();
            _decisions = 0;
            _aggressive = 0;
            _defensive = 0;
        }

        /// <summary>Read-and-reset for the heartbeat.</summary>
        public static void TakeCounters(out int decisions, out int aggressive, out int defensive)
        {
            decisions = _decisions;
            aggressive = _aggressive;
            defensive = _defensive;
            _decisions = 0;
            _aggressive = 0;
            _defensive = 0;
        }

        /// <summary>
        /// What this formation has decided. <see cref="Mindset.None"/> when the feature is off, the
        /// formation has never been evaluated, or its decision has expired — and None means every
        /// behaviour weight is passed through untouched.
        ///
        /// SAFE TO CALL FROM THE WEIGHT PATCH: it only reads, never evaluates. GetAiWeight is called
        /// by the engine at a frequency this mod does not control, and doing the tactical assessment
        /// inside it would put an unbounded amount of work on a path the performance contract does
        /// not cover. The assessment happens on the throttled formation beat; this is a lookup.
        /// </summary>
        public static Mindset Of(Formation f)
        {
            if (f == null || !TwaSettings.EnableFormationMindset) return Mindset.None;

            Decision d;
            if (!Decisions.TryGetValue(f, out d)) return Mindset.None;

            Mission mission = Mission.Current;
            if (mission == null) return Mindset.None;

            return mission.CurrentTime < d.Until ? d.What : Mindset.None;
        }

        /// <summary>Driven from the tactic postfix, once per team per FormationPassInterval.</summary>
        public static void OnTacticTicked(TacticComponent tactic)
        {
            if (!TwaSettings.EnableFormationMindset) return;

            Mission mission = Mission.Current;
            if (mission == null || mission.IsMissionEnding || mission.MissionEnded) return;
            if (mission.CombatType != Mission.MissionCombatType.Combat) return;

            Team team = tactic.Team;
            if (team == null || !team.IsValid) return;

            float now = mission.CurrentTime;
            float next;
            if (NextPassByTeam.TryGetValue(team.TeamIndex, out next) && now < next) return;
            NextPassByTeam[team.TeamIndex] = now + TwaSettings.FormationPassInterval;

            MBList<Formation> own = team.FormationsIncludingEmpty;
            for (int i = 0; i < own.Count; i++)
            {
                Formation f = own[i];
                if (f == null || f.CountOfUnits <= 0) continue;
                if (!f.IsAIControlled) continue;   // never decide for the player's formations

                Decision held;
                if (Decisions.TryGetValue(f, out held) && now < held.Until) continue;   // committed

                Mindset chosen = Decide(f);
                if (chosen == Mindset.None)
                {
                    Decisions.Remove(f);
                    continue;
                }

                Decisions[f] = new Decision
                {
                    What = chosen,
                    Until = now + TwaSettings.MindsetCommitSeconds,
                };

                _decisions++;
                if (chosen == Mindset.Engage || chosen == Mindset.FlankLeft || chosen == Mindset.FlankRight)
                {
                    _aggressive++;
                }
                else
                {
                    _defensive++;
                }

                if (TwaSettings.VerboseLogging)
                {
                    TwaLog.Debug("Mindset " + f.PhysicalClass + " -> " + chosen);
                }
            }
        }

        /// <summary>
        /// The assessment itself, in priority order. Every input comes from the engine's own
        /// FormationQuerySystem, which is computed once per frame for the native AI and is free
        /// for us to read — no queries, no allocation, no agent walks.
        /// </summary>
        private static Mindset Decide(Formation f)
        {
            FormationQuerySystem q = f.QuerySystem;
            if (q == null) return Mindset.None;

            // 1. HORSES COMING AT THE FRONT. Nothing else matters while that is true, and the one
            //    thing that must not happen is walking into it. This is the engine's own reading,
            //    so it agrees with whatever the cavalry is actually doing.
            if (q.IsUnderCavalryChargeFromFront) return Mindset.Hold;

            float odds = q.LocalPowerRatio;      // > 1 means we are stronger where we stand
            float spent = q.CasualtyRatio;       // 0..1, how much of this formation is already gone

            // 2. BEATEN. Not "losing" — beaten: outnumbered locally AND already chewed up. Falling
            //    back in order is what saves a formation at this point; standing is what turns it
            //    into a rout, and a rout takes the formations either side of it with it.
            if (odds < TwaSettings.MindsetBrokenOdds && spent > TwaSettings.MindsetSpentFraction)
            {
                return Mindset.FallBack;
            }

            // 3. OUTMATCHED BUT INTACT. Alone against something bigger, with the men still there.
            //    Closing up on the nearest friendly formation is the answer — two formations
            //    together are worth more than the sum of them fighting separately, which is the
            //    whole reason lines existed.
            if (odds < TwaSettings.MindsetWeakOdds) return Mindset.Rally;

            // 4. WINNING, AND THEY ARE BUSY. Going round the end of a line that is already fighting
            //    someone else is the single most decisive thing infantry can do, and the native AI
            //    almost never does it: it walks at whatever is nearest. This is the case worth
            //    spending a formation on.
            if (odds > TwaSettings.MindsetStrongOdds)
            {
                FormationQuerySystem enemy = q.ClosestSignificantlyLargeEnemyFormationReadOnly;
                if (enemy != null && enemy.MakingRangedAttackRatioReadOnly < 0.5f)
                {
                    return SideToGoRound(f, enemy);
                }
                return Mindset.Engage;
            }

            // 5. EVEN. Hold if we can still hurt them from here, otherwise close.
            //    A formation with javelins left, or one already shooting, has a reason to stand;
            //    one with nothing to throw is only losing time by waiting.
            if (q.HasThrowingUnitRatioReadOnly > 0.4f || q.MakingRangedAttackRatioReadOnly > 0.2f)
            {
                return Mindset.Hold;
            }

            return Mindset.Engage;
        }

        /// <summary>
        /// Which end of the enemy formation to go round: whichever we are already nearer to.
        ///
        /// Marching a formation across the whole enemy front to flank the far side is how a
        /// flanking move turns into a massacre of the flankers, so the cheap answer is the right
        /// one — the side we are already on.
        /// </summary>
        private static Mindset SideToGoRound(Formation f, FormationQuerySystem enemy)
        {
            Vec2 toUs = f.CachedAveragePosition - enemy.MainFormationReadOnly.CachedAveragePosition;
            if (toUs.LengthSquared < 0.0001f) return Mindset.Engage;

            Vec2 enemyFacing = enemy.EstimatedDirectionReadOnly;
            if (enemyFacing.LengthSquared < 0.0001f) return Mindset.Engage;

            // Positive cross product puts us on their left.
            float side = (enemyFacing.x * toUs.y) - (enemyFacing.y * toUs.x);
            return side > 0f ? Mindset.FlankLeft : Mindset.FlankRight;
        }

        public static void OnFormationRemoved(Formation f)
        {
            if (f != null) Decisions.Remove(f);
        }
    }
}
