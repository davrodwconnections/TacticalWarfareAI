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
        private enum Mode : byte { None = 0, HighGround = 1, Shelter = 2, Anchor = 3, Unblock = 4 }

        private struct PosState
        {
            public Vec2 Target;
            public float CommitUntil;
            public Mode Mode;

            /// <summary>Set once the formation has been put in the loose/wide archer arrangement.</summary>
            public bool Spread;

            /// <summary>What the native commander had it in, so ReleaseAll can hand it back.</summary>
            public ArrangementOrder OriginalArrangement;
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

        /// <summary>Nudges given to formations that had gone quiet (6d), for the heartbeat.</summary>
        private static int _nudges;

        /// <summary>Formations currently held in the loose/wide archer arrangement (6c).</summary>
        private static int _spreadCount;

        public static void Reset()
        {
            StateByFormation.Clear();
            NextPassByTeam.Clear();
            EnemyFormations.Clear();
            _ordersIssued = 0;
            _nudges = 0;
            _spreadCount = 0;
        }

        /// <summary>Read-and-reset for the mission-logic heartbeat line.</summary>
        public static int TakeOrdersIssued()
        {
            int n = _ordersIssued;
            _ordersIssued = 0;
            return n;
        }

        /// <summary>
        /// Read-and-reset for the heartbeat: 6d nudges, and 6c formations held spread.
        ///
        /// BOTH accumulate until the heartbeat collects them, like every other counter in this
        /// mod. The first version reset _spreadCount at the top of each team's pass instead, so
        /// the heartbeat only ever saw the LAST team's snapshot — it printed 1 while twenty
        /// archer formations were on the field, which reads as "the feature barely works" when
        /// it says nothing of the kind. A counter that is not comparable with the ones printed
        /// beside it is worse than no counter.
        /// </summary>
        public static void TakeArcherCounters(out int nudges, out int spread)
        {
            nudges = _nudges;
            spread = _spreadCount;
            _nudges = 0;
            _spreadCount = 0;
        }

        /// <summary>
        /// Hands every formation we widened back to the arrangement the native commander had it
        /// in. Arrangement is borrowed engine state, and the native AI does not always overwrite
        /// it — leaving archers permanently loose after the mod stops running would be the same
        /// class of defect as archers left permanently holding fire.
        /// </summary>
        public static void ReleaseAll()
        {
            Mission mission = Mission.Current;
            if (mission == null) { StateByFormation.Clear(); return; }

            foreach (Team team in mission.Teams)
            {
                if (team == null || !team.IsValid) continue;

                MBList<Formation> own = team.FormationsIncludingEmpty;
                for (int i = 0; i < own.Count; i++)
                {
                    Formation f = own[i];
                    if (f == null || f.CountOfUnits <= 0) continue;

                    PosState state;
                    if (!StateByFormation.TryGetValue(FormationKey(f), out state)) continue;
                    if (!state.Spread) continue;

                    f.SetArrangementOrder(state.OriginalArrangement);
                }
            }

            StateByFormation.Clear();
            _spreadCount = 0;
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

            _spreadCount = 0; // a level, recomputed every pass

            MBList<Formation> own = team.FormationsIncludingEmpty;
            for (int i = 0; i < own.Count; i++)
            {
                Formation f = own[i];
                if (f == null || f.CountOfUnits <= 0) continue;
                if (!f.IsAIControlled) continue; // never touch the player's formations

                FormationQuerySystem q = f.QuerySystem;
                if (q == null) continue;

                // FEATURE 19 owns a formation's movement while it is halted to receive a charge.
                // Ordering it onto high ground with horses bearing down would undo the brace and
                // catch the men mid-stride, which is the exact death this mod added feature 19
                // to prevent. Checked before ANY archer or anchor work, not just the movement,
                // because arrangement changes mid-brace are just as disruptive.
                if (FormationReactionController.HoldsPosition(f)) continue;

                if (q.IsRangedFormation && !q.IsRangedCavalryFormation)
                {
                    SpreadArchers(f);
                    UpdateArchers(scene, f, mainInfantry, now);
                }
                else if (defensiveTactic && ReferenceEquals(f, mainInfantry))
                {
                    UpdateInfantryAnchor(scene, f, now);
                }
            }
        }

        // ------------------------------------------------------------------ archers (6a + 6b)
        // ------------------------------------------------------------------ 6c: loose and wide
        /// <summary>
        /// FEATURE 6c. Puts an archer formation in the arrangement real missile troops used: men
        /// spread out, line wide. The native commander packs them shoulder to shoulder like
        /// infantry, which is both historically wrong and the reason a formation reads as a blob
        /// even after the formations have been separated from each other.
        ///
        /// Applied ONCE per formation and remembered, not re-issued every beat: SetArrangementOrder
        /// is not free and re-sending it makes the men shuffle continuously — the exact fault this
        /// is meant to cure.
        /// </summary>
        private static void SpreadArchers(Formation f)
        {
            if (!TwaSettings.EnableArcherSpread) return;

            int key = FormationKey(f);
            PosState state;
            bool hasState = StateByFormation.TryGetValue(key, out state);

            if (hasState && state.Spread) { _spreadCount++; return; }

            state.OriginalArrangement = f.ArrangementOrder;
            state.Spread = true;
            StateByFormation[key] = state;

            f.SetArrangementOrder(ArrangementOrder.ArrangementOrderLoose);
            f.SetFormOrder(FormOrder.FormOrderWide);
            _spreadCount++;
        }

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

                // EVERY ARCHER FORMATION KEEPS ITS OWN LANE. The shelter point used to be
                // computed from the infantry's position alone, so it did not depend on WHICH
                // formation was asking — twenty archer formations were handed one identical set
                // of coordinates and all marched onto the same square metre. Reported from a
                // battle as "they shoot, but they move a lot and bunch up", which is one bug
                // wearing two faces: the pile-up, and the shoving that never settles because a
                // point tracking two moving formations keeps drifting under them.
                //
                // The fix is also the historical behaviour: archers fall back THROUGH the line
                // they are standing behind, straight backwards, rather than sidestepping to a
                // common rally point. Each formation keeps the left-right offset it already
                // had, so a line that was spread stays spread.
                Vec2 back = away.Normalized();
                Vec2 lateral = back.LeftVec();

                float side = Vec2.DotProduct(selfPos - infPos, lateral);

                // Clamped so a straggler far out on a wing is not sent off the edge of the
                // army; it is pulled in to the flank of the line instead of abandoned there.
                float halfSpan = mainInfantry.Width * 0.5f + TwaSettings.ShelterDepth;
                if (side > halfSpan) side = halfSpan;
                else if (side < -halfSpan) side = -halfSpan;

                Vec2 target = infPos + back * TwaSettings.ShelterDepth + lateral * side;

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
                    // Clear the MODE, not the whole entry. Removing the entry outright also
                    // threw away the 6c "already spread" mark, so the loose/wide arrangement was
                    // re-issued on the next pass — and re-issuing it is exactly what makes the
                    // men shuffle in place, the fault 6c exists to cure.
                    state.Mode = Mode.None;
                    state.CommitUntil = 0f;
                    StateByFormation[key] = state;
                }
                return;
            }

            // --- 6d: in range but silent -> walk forward until they start loosing -------
            // Deliberately placed AFTER the shelter branches: getting a shot off matters less
            // than not being ridden down, so an emergency always wins. And deliberately BEFORE
            // the hill search, because a hill is a nice-to-have and shooting is the job.
            if (TwaSettings.EnableArcherUnblock && IsInMissileRange(f, selfPos) && ArchersAreSilent(f, now))
            {
                if (hasState && state.Mode == Mode.Unblock && now < state.CommitUntil) return;

                Formation nearestEnemy = NearestEnemyFormation(selfPos);
                if (nearestEnemy != null)
                {
                    Vec2 forward = nearestEnemy.CachedAveragePosition - selfPos;
                    if (forward.LengthSquared > 0.0001f)
                    {
                        Vec2 step = selfPos + forward.Normalized() * TwaSettings.ArcherNudgeDistance;
                        if (IssueMove(f, step))
                        {
                            state.Target = step;
                            state.Mode = Mode.Unblock;
                            state.CommitUntil = now + TwaSettings.ArcherNudgeCommitSeconds;
                            StateByFormation[key] = state;
                            _nudges++;

                            if (TwaSettings.VerboseLogging)
                            {
                                TwaLog.Debug("Archers " + f.Index + " (team " + TeamIndexOf(f)
                                             + ") silent too long; stepping forward.");
                            }
                        }
                        return;
                    }
                }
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
        // ------------------------------------------------------------------ 6d helpers
        // Accumulators for ArchersAreSilent. Static fields and a cached delegate rather than a
        // closure: a lambda capturing locals allocates on every call, and this runs per archer
        // formation per beat for a whole battle.
        private static int _silentCount;
        private static int _shooterCount;
        private static float _silenceNow;
        private static readonly System.Action<Agent> CountSilence = CountSilenceOf;

        private static void CountSilenceOf(Agent a)
        {
            if (a == null || !a.IsActive() || !a.IsHuman) return;

            _shooterCount++;
            if (_silenceNow - a.LastRangedAttackTime > TwaSettings.ArcherIdleFireSeconds)
            {
                _silentCount++;
            }
        }

        /// <summary>
        /// True when the nearest enemy is close enough that this formation OUGHT to be shooting.
        ///
        /// THIS GUARD IS THE WHOLE DIFFERENCE BETWEEN 6d WORKING AND 6d RUINING THE BATTLE.
        /// Without it the feature ate itself: at the start of a battle nobody has ever fired, so
        /// every archer reads as silent, so the formation is nudged forward — and a formation
        /// under a movement order does not shoot, so it stays silent, so it is nudged again. The
        /// archers walked the whole field instead of standing and loosing, which is exactly what
        /// was reported ("they move when they should be standing still shooting"). The counter
        /// showed 2-4 nudges every single heartbeat of the approach and I read that as health.
        ///
        /// Silence only means "blocked" when they are near enough to have a shot. Beyond that,
        /// silence is simply correct and the native advance is already handling it.
        /// </summary>
        private static bool IsInMissileRange(Formation f, Vec2 selfPos)
        {
            Formation nearest = NearestEnemyFormation(selfPos);
            if (nearest == null) return false;

            FormationQuerySystem q = f.QuerySystem;
            if (q == null) return false;

            float range = q.MissileRangeAdjusted;
            if (range < 5f) range = q.MaximumMissileRange;
            if (range < 5f) return false; // no usable reading; do not invent a reason to march

            float dist = selfPos.Distance(nearest.CachedAveragePosition);
            return dist <= range;
        }

        /// <summary>
        /// True when most of this formation has not loosed for a while.
        ///
        /// It never asks WHY they are not shooting — a hill in the way, their own front rank, a
        /// bad angle. Diagnosing that is expensive and gets it wrong; noticing the silence is
        /// cheap and is always right. Realistic Battle Mod reaches the same conclusion by the
        /// same route, and it is why their archers never stand around uselessly.
        /// </summary>
        private static bool ArchersAreSilent(Formation f, float now)
        {
            _silentCount = 0;
            _shooterCount = 0;
            _silenceNow = now;

            f.ApplyActionOnEachUnit(CountSilence, null);

            if (_shooterCount == 0) return false;
            return (float)_silentCount / _shooterCount >= TwaSettings.ArcherSilentRatio;
        }

        /// <summary>Closest enemy formation of any kind — the direction "forward" means.</summary>
        private static Formation NearestEnemyFormation(Vec2 from)
        {
            Formation best = null;
            float bestSq = float.MaxValue;

            for (int i = 0; i < EnemyFormations.Count; i++)
            {
                Formation e = EnemyFormations[i];
                if (e == null || e.CountOfUnits <= 0) continue;

                float d = from.DistanceSquared(e.CachedAveragePosition);
                if (d >= bestSq) continue;

                bestSq = d;
                best = e;
            }

            return best;
        }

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
