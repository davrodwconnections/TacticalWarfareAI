using System.Collections.Generic;
using TacticalWarfareAI.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Tactics
{
    /// <summary>
    /// FEATURE 1 — the AI commander reacts to what the enemy is actually doing.
    ///
    ///   * Infantry taking missile fire     -> ArrangementOrderShieldWall
    ///   * Cavalry charge incoming          -> ArrangementOrderSquare
    ///   * Threatened from 3+ bearings      -> ArrangementOrderCircle
    ///   * Own cavalry                      -> routed around the enemy flank/rear (pincer),
    ///                                         preferring enemy archers and avoiding a frontal
    ///                                         charge into a braced shield wall
    ///
    /// SCOPE: field battles get the whole feature set. In sieges only the shield-wall reaction
    /// runs — the native siege tactics script ladder/gate/machine behaviour tightly, and
    /// overriding their movement orders there does more harm than good.
    ///
    /// COST: this runs on the tactic's own occasional beat, further throttled to one pass per
    /// team every <see cref="TwaSettings.FormationPassInterval"/> seconds. A pass is O(own
    /// formations x enemy formations) — single digits x single digits, not per-agent.
    /// </summary>
    internal static class FormationReactionController
    {
        private struct PincerState
        {
            public Vec2 Waypoint;
            public bool Committed;
        }

        private static readonly Dictionary<int, float> NextPassByTeam = new Dictionary<int, float>();
        private static readonly Dictionary<int, PincerState> PincerByFormation = new Dictionary<int, PincerState>();
        private static readonly List<Formation> EnemyFormations = new List<Formation>(16);

        public static void Reset()
        {
            NextPassByTeam.Clear();
            PincerByFormation.Clear();
            EnemyFormations.Clear();
        }

        public static void OnTacticTicked(TacticComponent tactic)
        {
            Mission mission = Mission.Current;
            if (mission == null || mission.IsMissionEnding || mission.MissionEnded) return;
            if (mission.CombatType != Mission.MissionCombatType.Combat) return;

            Team team = tactic.Team;
            if (team == null || !team.IsValid) return;

            // One pass per team per interval, no matter how many tactics tick in between.
            float now = mission.CurrentTime;
            float next;
            if (NextPassByTeam.TryGetValue(team.TeamIndex, out next) && now < next) return;
            NextPassByTeam[team.TeamIndex] = now + TwaSettings.FormationPassInterval;

            CollectEnemyFormations(mission, team);
            if (EnemyFormations.Count == 0) return;

            bool fieldBattle = mission.IsFieldBattle;

            MBList<Formation> own = team.FormationsIncludingEmpty;
            for (int i = 0; i < own.Count; i++)
            {
                Formation f = own[i];
                if (f == null || f.CountOfUnits <= 0) continue;

                // IsAIControlled is false for a formation the human player is commanding.
                // Overriding a player's order would be the single most infuriating bug
                // this mod could ship, so it is the very first thing we check.
                if (!f.IsAIControlled) continue;

                FormationQuerySystem q = f.QuerySystem;
                if (q == null) continue;

                if (q.IsCavalryFormation && !q.IsRangedCavalryFormation)
                {
                    // Cavalry manoeuvre is purely feature 1.
                    if (fieldBattle && TwaSettings.EnableFormationIntelligence) UpdateCavalryManoeuvre(f, q);
                }
                else if (q.IsInfantryFormation || q.IsMeleeFormation)
                {
                    UpdateInfantryArrangement(f, q, team, fieldBattle);
                }
            }
        }

        // ------------------------------------------------------------------ infantry
        private static void UpdateInfantryArrangement(Formation f, FormationQuerySystem q, Team team, bool fieldBattle)
        {
            float contact = TwaSettings.MeleeContactDistance;
            bool inContact = f.CachedClosestEnemyFormationDistanceSquared <= contact * contact;

            // --- FEATURE 4, formation half: give men room to swing once blades are crossed.
            // Native packs everyone shoulder-to-shoulder, which is what produces the "blob".
            if (fieldBattle && TwaSettings.EnableSpacingControl)
            {
                int desiredSpacing = inContact
                    ? 2
                    : ArrangementOrder.GetUnitSpacingOf(f.ArrangementOrder.OrderEnum);
                if (f.UnitSpacing != desiredSpacing)
                {
                    f.SetPositioning(null, null, desiredSpacing);
                }
            }

            // Everything from here down is FEATURE 1. The unit-spacing widening above belongs to
            // FEATURE 4 and used to be unreachable whenever feature 1 was off, because this
            // whole controller was gated on feature 1 alone — a feature silently depending on
            // an unrelated one, which is the same defect the three routing properties in
            // TwaSettings exist to prevent.
            if (!TwaSettings.EnableFormationIntelligence) return;

            // Once the lines have met, arrangement changes just make men run in circles
            // instead of fighting. Leave the melee to the native charge behaviour.
            if (inContact) return;

            bool hasShields = q.HasShieldUnitRatio >= TwaSettings.ShieldWallMinShieldRatio;
            bool underFire = q.UnderRangedAttackRatio >= TwaSettings.ShieldWallUnderFireRatio || q.IsUnderRangedAttack;

            ArrangementOrder.ArrangementOrderEnum desired;

            if (fieldBattle && IsCavalryThreatened(f, q, team))
            {
                // Square presents spears on every face; circle is the last resort when the
                // formation is being worked from three or more bearings at once.
                desired = CountThreatBearings(f) >= 3
                    ? ArrangementOrder.ArrangementOrderEnum.Circle
                    : ArrangementOrder.ArrangementOrderEnum.Square;
            }
            else if (underFire && hasShields)
            {
                desired = ArrangementOrder.ArrangementOrderEnum.ShieldWall;
            }
            else
            {
                return; // nothing to react to; let the native tactic own the arrangement
            }

            if (f.ArrangementOrder.OrderEnum == desired) return;

            f.SetArrangementOrder(Resolve(desired));

            if (TwaSettings.VerboseLogging)
            {
                TwaLog.Debug("Formation " + f.Index + " (team " + team.TeamIndex + ") -> " + desired);
            }
        }

        private static bool IsCavalryThreatened(Formation f, FormationQuerySystem q, Team team)
        {
            if (q.IsUnderCavalryChargeFromFront) return true;

            TeamQuerySystem tq = team.QuerySystem;
            if (tq != null && tq.EnemyCavalryRatio < TwaSettings.CavalryThreatRatio) return false;

            float threat = TwaSettings.CavalryThreatDistance;
            float threatSq = threat * threat;
            Vec2 self = f.CachedAveragePosition;

            for (int i = 0; i < EnemyFormations.Count; i++)
            {
                Formation ef = EnemyFormations[i];
                FormationQuerySystem eq = ef.QuerySystem;
                if (eq == null || !eq.IsCavalryFormation) continue;
                if (self.DistanceSquared(ef.CachedAveragePosition) <= threatSq) return true;
            }

            return false;
        }

        /// <summary>
        /// How many distinct 90-degree bearings (front / left / right / rear, relative to the
        /// formation's own facing) currently have a live enemy formation in them.
        /// </summary>
        private static int CountThreatBearings(Formation f)
        {
            Vec2 facing = f.Direction;
            if (facing.LengthSquared < 0.0001f) return 1;
            facing = facing.Normalized();

            Vec2 self = f.CachedAveragePosition;
            const float BearingRange = 90f;
            const float BearingRangeSq = BearingRange * BearingRange;

            int mask = 0;
            for (int i = 0; i < EnemyFormations.Count; i++)
            {
                Formation ef = EnemyFormations[i];
                Vec2 delta = ef.CachedAveragePosition - self;
                if (delta.LengthSquared > BearingRangeSq || delta.LengthSquared < 0.0001f) continue;

                Vec2 dir = delta.Normalized();
                float forward = Vec2.DotProduct(dir, facing);
                float lateral = facing.x * dir.y - facing.y * dir.x; // 2D cross product

                int bearing;
                if (forward >= 0.5f) bearing = 0;        // front
                else if (forward <= -0.5f) bearing = 1;  // rear
                else bearing = lateral >= 0f ? 2 : 3;    // left / right

                mask |= 1 << bearing;
            }

            int count = 0;
            for (int b = 0; b < 4; b++) if ((mask & (1 << b)) != 0) count++;
            return count;
        }

        // ------------------------------------------------------------------ cavalry
        /// <summary>
        /// FEATURE 1 (pincer) + the cavalry clause of FEATURE 3.
        ///
        /// Rather than letting the native tactic run the horse straight down the throat of a
        /// braced formation, we pick a target worth killing (archers first), compute a
        /// waypoint off its flank and slightly behind it, and only convert to a charge once
        /// the formation has actually got there.
        /// </summary>
        private static void UpdateCavalryManoeuvre(Formation f, FormationQuerySystem q)
        {
            if (!TwaSettings.EnablePincer) return;

            // FEATURE 12 owns this squadron's movement while it is riding clear or re-forming.
            // Aiming a pincer at a formation that is mid-withdrawal would have two controllers
            // issuing contradictory move orders on the same beat.
            if (CavalryCycleController.OwnsMovement(f)) return;

            Formation target = ChooseCavalryTarget(f);
            if (target == null)
            {
                PincerByFormation.Remove(FormationKey(f));
                return;
            }

            Vec2 selfPos = f.CachedAveragePosition;
            Vec2 enemyPos = target.CachedAveragePosition;

            Vec2 enemyDir = target.QuerySystem != null ? target.QuerySystem.EstimatedDirection : target.Direction;
            if (enemyDir.LengthSquared < 0.0001f) enemyDir = target.Direction;
            if (enemyDir.LengthSquared < 0.0001f) return;
            enemyDir = enemyDir.Normalized();

            // Approach from whichever flank this formation is already nearer to, so that two
            // cavalry formations naturally take opposite wings and the pincer closes.
            Vec2 leftVec = enemyDir.LeftVec();
            bool useLeft = Vec2.DotProduct(selfPos - enemyPos, leftVec) >= 0f;
            Vec2 flankDir = useLeft ? leftVec : enemyDir.RightVec();

            float lateral = TwaSettings.PincerLateralOffset + target.Width * 0.5f;
            Vec2 waypoint = enemyPos + flankDir * lateral - enemyDir * TwaSettings.PincerRearOffset;

            int key = FormationKey(f);
            PincerState state;
            bool hasState = PincerByFormation.TryGetValue(key, out state);

            float commit = TwaSettings.PincerCommitDistance;
            if (selfPos.DistanceSquared(waypoint) <= commit * commit)
            {
                if (!hasState || !state.Committed)
                {
                    f.SetMovementOrder(MovementOrder.MovementOrderChargeToTarget(target));
                    state.Waypoint = waypoint;
                    state.Committed = true;
                    PincerByFormation[key] = state;

                    if (TwaSettings.VerboseLogging)
                    {
                        TwaLog.Debug("Cavalry formation " + f.Index + " committed to charge on formation " + target.Index);
                    }
                }
                return;
            }

            // FEATURE 15: the flanking waypoint is computed from geometry alone, so it happily
            // routes the squadron straight through our own shield wall. Bend it round first.
            waypoint = CavalryRouting.ClearRoute(f, waypoint);

            // Re-issuing an identical move order every pass makes horses stutter. Only send a
            // new one when the flank point has actually drifted.
            if (hasState && !state.Committed && state.Waypoint.DistanceSquared(waypoint) < 25f) return;

            WorldPosition wp = target.CachedMedianPosition;
            wp.SetVec2(waypoint);
            if (!wp.IsValid) return;

            // A detour computed in flat 2D can land on the far side of a ravine.
            WorldPosition here = f.CachedMedianPosition;
            if (!CavalryRouting.IsReachable(f, here, wp)) return;

            f.SetMovementOrder(MovementOrder.MovementOrderMove(wp));
            f.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);

            state.Waypoint = waypoint;
            state.Committed = false;
            PincerByFormation[key] = state;
        }

        /// <summary>
        /// Scores enemy formations for a cavalry charge. Archers are worth the ride; a square
        /// or shield wall is not. A formation already pinned by our own infantry scores higher
        /// because its flank is genuinely exposed.
        /// </summary>
        private static Formation ChooseCavalryTarget(Formation f)
        {
            Vec2 selfPos = f.CachedAveragePosition;
            Formation best = null;
            float bestScore = float.MinValue;

            for (int i = 0; i < EnemyFormations.Count; i++)
            {
                Formation ef = EnemyFormations[i];
                FormationQuerySystem eq = ef.QuerySystem;
                if (eq == null) continue;

                float score = 0f;

                if (eq.IsRangedFormation) score += 120f;
                if (eq.IsRangedCavalryFormation) score += 50f;
                if (eq.IsInfantryFormation) score -= 25f;

                ArrangementOrder.ArrangementOrderEnum arr = ef.ArrangementOrder.OrderEnum;
                if (arr == ArrangementOrder.ArrangementOrderEnum.Square ||
                    arr == ArrangementOrder.ArrangementOrderEnum.ShieldWall ||
                    arr == ArrangementOrder.ArrangementOrderEnum.Circle)
                {
                    score -= 70f;
                }

                // Already fighting somebody else -> its flank and rear are open.
                if (eq.LocalEnemyPower > eq.LocalAllyPower * 0.8f) score += 40f;

                score -= selfPos.Distance(ef.CachedAveragePosition) * 0.8f;

                if (score > bestScore)
                {
                    bestScore = score;
                    best = ef;
                }
            }

            return best;
        }

        // ------------------------------------------------------------------ helpers
        private static void CollectEnemyFormations(Mission mission, Team team)
        {
            EnemyFormations.Clear();

            foreach (Team other in mission.Teams)
            {
                if (other == null || !other.IsValid || !team.IsEnemyOf(other)) continue;

                MBList<Formation> formations = other.FormationsIncludingEmpty;
                for (int i = 0; i < formations.Count; i++)
                {
                    Formation ef = formations[i];
                    if (ef != null && ef.CountOfUnits > 0) EnemyFormations.Add(ef);
                }
            }
        }

        /// <summary>Formation.Index is only unique inside a team, so fold the team index in.</summary>
        private static int FormationKey(Formation f)
        {
            int teamIndex = f.Team != null ? f.Team.TeamIndex : 0;
            return (teamIndex << 8) | (f.Index & 0xFF);
        }

        private static ArrangementOrder Resolve(ArrangementOrder.ArrangementOrderEnum e)
        {
            switch (e)
            {
                case ArrangementOrder.ArrangementOrderEnum.Circle:     return ArrangementOrder.ArrangementOrderCircle;
                case ArrangementOrder.ArrangementOrderEnum.Column:     return ArrangementOrder.ArrangementOrderColumn;
                case ArrangementOrder.ArrangementOrderEnum.Loose:      return ArrangementOrder.ArrangementOrderLoose;
                case ArrangementOrder.ArrangementOrderEnum.Scatter:    return ArrangementOrder.ArrangementOrderScatter;
                case ArrangementOrder.ArrangementOrderEnum.ShieldWall: return ArrangementOrder.ArrangementOrderShieldWall;
                case ArrangementOrder.ArrangementOrderEnum.Skein:      return ArrangementOrder.ArrangementOrderSkein;
                case ArrangementOrder.ArrangementOrderEnum.Square:     return ArrangementOrder.ArrangementOrderSquare;
                default:                                               return ArrangementOrder.ArrangementOrderLine;
            }
        }
    }
}
