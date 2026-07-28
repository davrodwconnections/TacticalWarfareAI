using System.Collections.Generic;
using TacticalWarfareAI.Core;
using TacticalWarfareAI.Terrain;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Tactics
{
    /// <summary>
    /// FEATURE 6 — the AI commander uses the ground.
    ///
    ///   6a. Foot archers relocate to nearby high ground while the enemy is still far,
    ///       without straying too far from their own infantry.
    ///   6b. When enemy melee closes in, foot archers run BEHIND their own infantry line.
    ///   6c. Under a defensive tactic with the enemy still distant, the main infantry line
    ///       anchors itself on the best local elevation.
    ///
    /// SCOPE mirrors FEATURE 1: field battles only (siege scripts own their positioning),
    /// AI-controlled formations only, everything stops the moment melee is joined. Horse
    /// archers are left to their native skirmish loops, and cavalry belongs to the pincer.
    ///
    /// ORDER DISCIPLINE (the part that keeps this from fighting the native commander):
    /// our postfix runs right after each native tactic beat, so an order we issue stands
    /// until the next beat re-issues it. Every decision here carries hysteresis — a
    /// formation commits to a spot for PositionCommitSeconds and is not re-ordered unless
    /// its target drifts or its situation changes mode. Without that, two order sources at
    /// the same cadence produce visible formation stutter.
    /// </summary>
    internal static class PositioningController
    {
        private enum Mode : byte { None = 0, HighGround = 1, Shelter = 2, Anchor = 3 }

        private struct PosState
        {
            public Vec2 Target;
            public float CommitUntil;
            public Mode Mode;
        }

        /// <summary>Reissue when the desired spot moves more than this from the committed one.</summary>
        private const float TargetDriftSq = 36f; // 6 m

        /// <summary>Hysteresis margin: shelter releases only when the threat leaves 1.5x the trigger distance.</summary>
        private const float ShelterReleaseFactor = 1.5f;

        private static readonly Dictionary<int, PosState> StateByFormation = new Dictionary<int, PosState>();
        private static readonly Dictionary<int, float> NextPassByTeam = new Dictionary<int, float>();
        private static readonly List<Formation> EnemyFormations = new List<Formation>(16);

        /// <summary>Movement orders issued since the heartbeat last collected. Main thread only.</summary>
        private static int _ordersIssued;

        public static void Reset()
        {
            StateByFormation.Clear();
            NextPassByTeam.Clear();
            EnemyFormations.Clear();
            _ordersIssued = 0;
        }

        /// <summary>Read-and-reset for the mission-logic heartbeat line.</summary>
        public static int TakeOrdersIssued()
        {
            int n = _ordersIssued;
            _ordersIssued = 0;
            return n;
        }

        public static void OnTacticTicked(TacticComponent tactic)
        {
            Mission mission = Mission.Current;
            if (mission == null || mission.IsMissionEnding || mission.MissionEnded) return;
            if (mission.CombatType != Mission.MissionCombatType.Combat) return;
            if (!mission.IsFieldBattle) return;

            Scene scene = mission.Scene;
            if (scene == null || !scene.HasTerrainHeightmap) return; // nothing to sample on mesh-only scenes

            Team team = tactic.Team;
            if (team == null || !team.IsValid) return;

            float now = mission.CurrentTime;
            float next;
            if (NextPassByTeam.TryGetValue(team.TeamIndex, out next) && now < next) return;
            NextPassByTeam[team.TeamIndex] = now + TwaSettings.FormationPassInterval;

            CollectEnemyFormations(mission, team);
            if (EnemyFormations.Count == 0) return;

            bool defensiveTactic = IsDefensiveTactic(tactic);

            Formation mainInfantry = FindMainInfantry(team);

            MBList<Formation> own = team.FormationsIncludingEmpty;
            for (int i = 0; i < own.Count; i++)
            {
                Formation f = own[i];
                if (f == null || f.CountOfUnits <= 0) continue;
                if (!f.IsAIControlled) continue; // never touch the player's formations

                FormationQuerySystem q = f.QuerySystem;
                if (q == null) continue;

                if (q.IsRangedFormation && !q.IsRangedCavalryFormation)
                {
                    UpdateArchers(scene, f, mainInfantry, now);
                }
                else if (defensiveTactic && ReferenceEquals(f, mainInfantry))
                {
                    UpdateInfantryAnchor(scene, f, now);
                }
            }
        }

        // ------------------------------------------------------------------ archers (6a + 6b)
        private static void UpdateArchers(Scene scene, Formation f, Formation mainInfantry, float now)
        {
            Vec2 selfPos = f.CachedAveragePosition;

            Formation nearestMelee;
            float meleeDistSq = NearestEnemyMeleeDistanceSq(selfPos, out nearestMelee);

            float threat = TwaSettings.ArcherThreatDistance;

            int key = FormationKey(f);
            PosState state;
            bool hasState = StateByFormation.TryGetValue(key, out state);

            // --- 6b: enemy melee close -> get behind our infantry -----------------------
            if (nearestMelee != null && meleeDistSq <= threat * threat)
            {
                if (mainInfantry == null) return; // nothing to hide behind; native kiting is better than nothing

                Vec2 infPos = mainInfantry.CachedAveragePosition;
                Vec2 away = infPos - nearestMelee.CachedAveragePosition;
                if (away.LengthSquared < 0.0001f) return;

                Vec2 target = infPos + away.Normalized() * TwaSettings.ShelterDepth;

                // Entering shelter from any other mode is immediate — cavalry bearing down is
                // exactly when a formation must not be told to wait out a commit. But once
                // sheltering, hold the spot like every other mode, or the shelter point (which
                // tracks two moving formations) re-issues an order almost every pass.
                if (hasState && state.Mode == Mode.Shelter &&
                    (now < state.CommitUntil ||
                     state.Target.DistanceSquared(target) < TargetDriftSq)) return;

                if (IssueMove(f, target))
                {
                    state.Target = target;
                    state.Mode = Mode.Shelter;
                    state.CommitUntil = now + TwaSettings.PositionCommitSeconds;
                    StateByFormation[key] = state;

                    if (TwaSettings.VerboseLogging)
                    {
                        TwaLog.Debug("Archers " + f.Index + " (team " + TeamIndexOf(f) + ") shelter behind infantry.");
                    }
                }
                return;
            }

            // Sheltering archers stay put until the threat has clearly passed, then release.
            if (hasState && state.Mode == Mode.Shelter)
            {
                float release = threat * ShelterReleaseFactor;
                if (nearestMelee == null || meleeDistSq > release * release)
                {
                    StateByFormation.Remove(key); // native tactic takes over next beat
                }
                return;
            }

            // --- 6a: enemy still far -> is there a hill worth having? -------------------
            if (hasState && now < state.CommitUntil) return; // committed; let them march

            float enemyHeight = nearestMelee != null
                ? TerrainSampler.HeightAt(scene, nearestMelee.CachedAveragePosition)
                : float.MinValue;

            Vec2 spot;
            float spotHeight;
            if (!TerrainSampler.TryFindHighGround(scene, selfPos,
                                                  TwaSettings.HighGroundSearchRadius,
                                                  TwaSettings.MinHeightAdvantage,
                                                  enemyHeight, out spot, out spotHeight))
            {
                return; // flat ground — the common case, native behaviour stands
            }

            // Never leave the army behind: high ground is worthless with dead archers on it.
            if (mainInfantry != null &&
                spot.DistanceSquared(mainInfantry.CachedAveragePosition) >
                TwaSettings.MaxDetachDistance * TwaSettings.MaxDetachDistance)
            {
                return;
            }

            // Never take ground that 6b would immediately reject. The search radius (55 m) is
            // wider than the shelter trigger (45 m), so without this a hill on the enemy side
            // gets ordered, trips the shelter branch on arrival, releases, and gets ordered
            // again — archers march back and forth without loosing an arrow. Using the release
            // threshold rather than the trigger keeps the spot outside the hysteresis band too.
            if (nearestMelee != null)
            {
                float keepOut = threat * ShelterReleaseFactor;
                if (spot.DistanceSquared(nearestMelee.CachedAveragePosition) < keepOut * keepOut) return;
            }

            if (hasState && state.Mode == Mode.HighGround &&
                state.Target.DistanceSquared(spot) < TargetDriftSq) return;

            if (IssueMove(f, spot))
            {
                state.Target = spot;
                state.Mode = Mode.HighGround;
                state.CommitUntil = now + TwaSettings.PositionCommitSeconds;
                StateByFormation[key] = state;

                if (TwaSettings.VerboseLogging)
                {
                    TwaLog.Debug("Archers " + f.Index + " (team " + TeamIndexOf(f) + ") taking high ground (+"
                                 + (int)(spotHeight - TerrainSampler.HeightAt(scene, selfPos)) + "m).");
                }
            }
        }

        // ------------------------------------------------------------------ infantry (6c)
        private static void UpdateInfantryAnchor(Scene scene, Formation f, float now)
        {
            Vec2 selfPos = f.CachedAveragePosition;

            Formation nearestMelee;
            float meleeDistSq = NearestEnemyMeleeDistanceSq(selfPos, out nearestMelee);

            // Re-forming the line with the enemy on top of it loses the battle, not wins it.
            float safety = TwaSettings.DefendMinEnemyDistance;
            if (nearestMelee != null && meleeDistSq < safety * safety) return;

            int key = FormationKey(f);
            PosState state;
            bool hasState = StateByFormation.TryGetValue(key, out state);
            if (hasState && now < state.CommitUntil) return;

            float enemyHeight = nearestMelee != null
                ? TerrainSampler.HeightAt(scene, nearestMelee.CachedAveragePosition)
                : float.MinValue;

            Vec2 spot;
            float spotHeight;
            if (!TerrainSampler.TryFindHighGround(scene, selfPos,
                                                  TwaSettings.DefendHighGroundRadius,
                                                  TwaSettings.MinHeightAdvantage,
                                                  enemyHeight, out spot, out spotHeight))
            {
                return;
            }

            if (hasState && state.Mode == Mode.Anchor &&
                state.Target.DistanceSquared(spot) < TargetDriftSq) return;

            if (IssueMove(f, spot))
            {
                state.Target = spot;
                state.Mode = Mode.Anchor;
                state.CommitUntil = now + TwaSettings.PositionCommitSeconds;
                StateByFormation[key] = state;

                if (TwaSettings.VerboseLogging)
                {
                    TwaLog.Debug("Infantry " + f.Index + " (team " + TeamIndexOf(f) + ") anchoring on high ground.");
                }
            }
        }

        // ------------------------------------------------------------------ helpers
        private static bool IssueMove(Formation f, Vec2 target)
        {
            WorldPosition wp = f.CachedMedianPosition;
            wp.SetVec2(target);
            if (!wp.IsValid) return false;

            f.SetMovementOrder(MovementOrder.MovementOrderMove(wp));
            f.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);
            _ordersIssued++;
            return true;
        }

        /// <summary>Distance^2 to the nearest enemy formation that can actually reach us with steel.</summary>
        private static float NearestEnemyMeleeDistanceSq(Vec2 from, out Formation nearest)
        {
            nearest = null;
            float best = float.MaxValue;

            for (int i = 0; i < EnemyFormations.Count; i++)
            {
                Formation ef = EnemyFormations[i];
                FormationQuerySystem eq = ef.QuerySystem;
                if (eq == null) continue;
                if (eq.IsRangedFormation && !eq.IsRangedCavalryFormation) continue; // foot archers are not a melee threat

                float d = from.DistanceSquared(ef.CachedAveragePosition);
                if (d < best)
                {
                    best = d;
                    nearest = ef;
                }
            }

            return best;
        }

        /// <summary>The team's main line: its biggest infantry formation.</summary>
        private static Formation FindMainInfantry(Team team)
        {
            Formation best = null;
            int bestCount = 0;

            MBList<Formation> own = team.FormationsIncludingEmpty;
            for (int i = 0; i < own.Count; i++)
            {
                Formation f = own[i];
                if (f == null || f.CountOfUnits <= bestCount) continue;

                FormationQuerySystem q = f.QuerySystem;
                if (q == null || !(q.IsInfantryFormation || q.IsMeleeFormation)) continue;

                best = f;
                bestCount = f.CountOfUnits;
            }

            return best;
        }

        private static bool IsDefensiveTactic(TacticComponent tactic)
        {
            return tactic is TacticDefensiveLine
                || tactic is TacticDefensiveEngagement
                || tactic is TacticDefensiveRing
                || tactic is TacticPerimeterDefense
                || tactic is TacticHoldChokePoint;
        }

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

        private static int TeamIndexOf(Formation f)
        {
            return f.Team != null ? f.Team.TeamIndex : -1;
        }

        /// <summary>Formation.Index is only unique inside a team, so fold the team index in.</summary>
        private static int FormationKey(Formation f)
        {
            int teamIndex = f.Team != null ? f.Team.TeamIndex : 0;
            return (teamIndex << 8) | (f.Index & 0xFF);
        }
    }
}
