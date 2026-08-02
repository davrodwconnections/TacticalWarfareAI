using System.Collections.Generic;
using TacticalWarfareAI.Core;
using TacticalWarfareAI.Terrain;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Tactics
{
    /// <summary>
    /// FEATURE 7 — fire discipline for missile formations.
    ///
    ///   7a. HOLD until it counts. Native archers open up the moment anything is technically
    ///       in range, so half the quiver is gone before the enemy is close enough to hit
    ///       reliably. We hold fire beyond a fraction of the formation's real missile range
    ///       and release inside it, with hysteresis so the order does not flap on the boundary.
    ///   7b. VOLLEY TOGETHER. Every ranged formation on a team is pointed at the same enemy
    ///       formation, so a hundred arrows break one unit instead of scratching four. This is
    ///       published here and consumed by <see cref="Targeting.TargetPriorityController"/>
    ///       as a scoring bonus — this controller never touches individual agents.
    ///   7c. DO NOT SHOOT YOUR OWN MEN IN THE BACK. If a friendly melee formation sits in the
    ///       firing lane, hold fire — UNLESS the archers are shooting from enough height to
    ///       clear them, which is exactly what feature 6 spends its time arranging.
    ///
    /// SCOPE, as with features 1 and 6: field battles, AI-controlled formations, and the
    /// firing order is HANDED BACK to the native tactic the moment none of our rules apply,
    /// so a formation is never left mute by us.
    ///
    /// COST: one pass per team per <see cref="TwaSettings.FormationPassInterval"/>, O(ranged
    /// formations x other formations) — single digits squared, plus at most one height lookup
    /// per ranged formation.
    /// </summary>
    internal static class FireDisciplineController
    {
        private struct FireState
        {
            public bool Holding;
            /// <summary>Why we are holding, for the log and for release logic.</summary>
            public byte Reason; // 1 = out of range, 2 = friendly in the lane
        }

        private const byte ReasonRange = 1;
        private const byte ReasonBlocked = 2;

        private static readonly Dictionary<int, FireState> StateByFormation = new Dictionary<int, FireState>();
        private static readonly Dictionary<int, float> NextPassByTeam = new Dictionary<int, float>();

        /// <summary>Team index -> the enemy formation every archer on that team should concentrate on.</summary>
        private static readonly Dictionary<int, Formation> FocusByTeam = new Dictionary<int, Formation>();

        private static readonly List<Formation> EnemyFormations = new List<Formation>(16);
        private static readonly List<Formation> FriendlyMelee = new List<Formation>(16);

        private static int _holdOrders;
        private static int _focusSwitches;

        /// <summary>
        /// DIAGNOSTIC PAIR. holdFire sat at exactly zero for a whole 1300-man battle, and the
        /// two possible reasons are indistinguishable from the outside: either no formation ever
        /// passed the IsRangedFormation test (so this feature had nothing to work on), or they
        /// did and were simply never beyond effective range. Reasoning could not separate them,
        /// so the mod reports it instead of me guessing.
        ///
        /// archerFormations == 0            -> the feature never sees an archer formation
        /// archerFormations > 0, inRange == archerFormations -> it sees them, they are just close
        /// </summary>
        private static int _rangedSeen;
        private static int _inRange;

        public static void Reset()
        {
            StateByFormation.Clear();
            NextPassByTeam.Clear();
            FocusByTeam.Clear();
            EnemyFormations.Clear();
            FriendlyMelee.Clear();
            _holdOrders = 0;
            _focusSwitches = 0;
            _rangedSeen = 0;
            _inRange = 0;
        }

        /// <summary>
        /// Hands every formation we silenced back to the native commander.
        ///
        /// This matters more than the other controllers' resets: hold-your-fire is a STICKY
        /// order. Clearing our bookkeeping without clearing the order would leave archers who
        /// happened to be holding at that moment silent for the rest of the battle, with
        /// nothing left running that could ever release them.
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

                    FireState state;
                    if (!StateByFormation.TryGetValue(FormationKey(f), out state)) continue;
                    if (!state.Holding) continue;

                    f.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
                }
            }

            StateByFormation.Clear();
        }

        /// <summary>Read-and-reset counters for the mission-logic heartbeat.</summary>
        public static void TakeCounters(out int holdOrders, out int focusSwitches,
                                        out int rangedSeen, out int inRange)
        {
            holdOrders = _holdOrders;
            focusSwitches = _focusSwitches;
            rangedSeen = _rangedSeen;
            inRange = _inRange;
            _holdOrders = 0;
            _focusSwitches = 0;
            _rangedSeen = 0;
            _inRange = 0;
        }

        /// <summary>
        /// FEATURE 7b consumer hook: the formation this team is concentrating fire on, or null.
        /// Called from the agent scorer, so it must stay allocation-free and O(1).
        /// </summary>
        public static Formation GetFocusFormation(Team team)
        {
            if (team == null) return null;

            Formation f;
            if (!FocusByTeam.TryGetValue(team.TeamIndex, out f)) return null;

            // The focus can die between passes; never hand out a corpse.
            if (f == null || f.CountOfUnits <= 0)
            {
                FocusByTeam.Remove(team.TeamIndex);
                return null;
            }

            return f;
        }

        public static void OnTacticTicked(TacticComponent tactic)
        {
            Mission mission = Mission.Current;
            if (mission == null || mission.IsMissionEnding || mission.MissionEnded) return;
            if (mission.CombatType != Mission.MissionCombatType.Combat) return;

            // SIEGES ARE ALLOWED IN, and that is a deliberate reversal. The old guard was
            // `if (!mission.IsFieldBattle) return;`, which switched this feature off entirely
            // the moment a siege started — and a siege is where fire discipline matters MOST:
            // archers on a wall shooting into their own men at the breach, wasting arrows on a
            // formation still crossing the field, spreading fire across four targets instead of
            // breaking one. Nothing in the logic below assumes open ground; it works in ranges
            // and formation positions, both of which a siege has.
            //
            // The one thing that genuinely does not apply is the terrain-height half of the
            // friendly-lane test, so that is skipped in a siege rather than the whole feature.
            bool fieldBattle = mission.IsFieldBattle;
            if (!fieldBattle && !TwaSettings.EnableSiegeFireDiscipline) return;

            Team team = tactic.Team;
            if (team == null || !team.IsValid) return;

            float now = mission.CurrentTime;
            float next;
            if (NextPassByTeam.TryGetValue(team.TeamIndex, out next) && now < next) return;
            NextPassByTeam[team.TeamIndex] = now + TwaSettings.FormationPassInterval;

            CollectFormations(mission, team);
            if (EnemyFormations.Count == 0) return;

            if (TwaSettings.EnableFocusFire) UpdateFocus(team);

            Scene scene = mission.Scene;
            bool canSampleTerrain = scene != null && scene.HasTerrainHeightmap;

            MBList<Formation> own = team.FormationsIncludingEmpty;
            for (int i = 0; i < own.Count; i++)
            {
                Formation f = own[i];
                if (f == null || f.CountOfUnits <= 0) continue;
                if (!f.IsAIControlled) continue; // never gag the player's own archers

                FormationQuerySystem q = f.QuerySystem;
                if (q == null || !q.IsRangedFormation) continue;

                _rangedSeen++;
                UpdateFiringOrder(scene, canSampleTerrain, f, q, team);
            }
        }

        // ------------------------------------------------------------------ 7a + 7c
        private static void UpdateFiringOrder(Scene scene, bool canSampleTerrain,
                                              Formation f, FormationQuerySystem q, Team team)
        {
            Vec2 selfPos = f.CachedAveragePosition;

            Formation nearest = NearestEnemy(selfPos);
            if (nearest == null) return;

            float dist = selfPos.Distance(nearest.CachedAveragePosition);

            // MissileRangeAdjusted already accounts for the height difference the formation is
            // shooting across, which is why feature 6's hill actually buys extra reach here.
            float range = q.MissileRangeAdjusted;
            if (range < 5f) range = q.MaximumMissileRange;
            if (range < 5f) return; // no usable range reading; leave the native order alone

            int key = FormationKey(f);
            FireState state;
            bool hasState = StateByFormation.TryGetValue(key, out state);

            // --- 7c: is one of our own melee formations standing in the lane? --------------
            bool blocked = TwaSettings.EnableFriendlyLaneCheck &&
                           IsLaneBlocked(scene, canSampleTerrain, f, selfPos, nearest);

            // --- 7a: range gate, with separate open/close thresholds ----------------------
            // Hysteresis matters here: a formation drifting around the threshold would
            // otherwise be ordered to hold and fire on alternating passes, and each order
            // interrupts whatever shot was being lined up.
            float openAt = range * TwaSettings.EffectiveRangeFraction;
            float holdAt = range * TwaSettings.HoldFireRangeFraction;

            bool outOfRange;
            if (hasState && state.Holding && state.Reason == ReasonRange)
            {
                outOfRange = dist > openAt;   // already holding: need to come inside the tighter ring
            }
            else
            {
                outOfRange = dist > holdAt;   // currently firing: only stop once clearly too far
            }

            bool shouldHold = TwaSettings.EnableRangeDiscipline && outOfRange;
            byte reason = shouldHold ? ReasonRange : (byte)0;

            if (!shouldHold && blocked)
            {
                shouldHold = true;
                reason = ReasonBlocked;
            }

            // Counted BEFORE the no-change early-out below, so this reflects every evaluation
            // rather than only the passes where something changed. Otherwise a formation that
            // correctly fires all battle long would be invisible here, which is the exact blind
            // spot this pair exists to remove.
            if (!shouldHold) _inRange++;

            if (hasState && state.Holding == shouldHold && state.Reason == reason) return; // nothing changed

            if (shouldHold)
            {
                f.SetFiringOrder(FiringOrder.FiringOrderHoldYourFire);
                _holdOrders++;

                if (TwaSettings.VerboseLogging)
                {
                    TwaLog.Debug("Archers " + f.Index + " (team " + team.TeamIndex + ") hold fire ("
                                 + (reason == ReasonBlocked ? "own men in the lane" : "beyond effective range")
                                 + ", " + (int)dist + "m / " + (int)range + "m).");
                }
            }
            else
            {
                f.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);

                if (TwaSettings.VerboseLogging)
                {
                    TwaLog.Debug("Archers " + f.Index + " (team " + team.TeamIndex + ") open fire at "
                                 + (int)dist + "m.");
                }
            }

            state.Holding = shouldHold;
            state.Reason = reason;
            StateByFormation[key] = state;
        }

        /// <summary>
        /// True when a friendly melee formation sits inside the firing corridor between the
        /// archers and their target, and the archers are not high enough to shoot over it.
        /// </summary>
        private static bool IsLaneBlocked(Scene scene, bool canSampleTerrain,
                                          Formation archers, Vec2 from, Formation target)
        {
            Vec2 to = target.CachedAveragePosition;
            Vec2 lane = to - from;
            float laneLength = lane.Length;
            if (laneLength < 1f) return false;

            Vec2 laneDir = lane * (1f / laneLength);

            for (int i = 0; i < FriendlyMelee.Count; i++)
            {
                Formation ally = FriendlyMelee[i];
                if (ReferenceEquals(ally, archers)) continue;

                Vec2 delta = ally.CachedAveragePosition - from;

                // Only what is genuinely BETWEEN us and the target can be hit by our arrows.
                float along = Vec2.DotProduct(delta, laneDir);
                if (along <= 0f || along >= laneLength) continue;

                // Archers shot OVER their own line as a matter of course — a volley leaves at
                // an angle and comes down beyond the friendly ranks. Only men close enough to
                // be on the flat part of the trajectory are actually in danger.
                //
                // This is not a nicety. Feature 6b parks sheltering archers ShelterDepth (22 m)
                // behind their own infantry, which puts that infantry in the lane BY
                // CONSTRUCTION. Without this range test every archer who took shelter was then
                // ordered to hold fire for the rest of the battle, so 6b silently converted a
                // formation that was shooting into one that was only hiding.
                if (along > TwaSettings.FriendlyLaneFlatRange) continue;

                float lateral = MathF.Abs(laneDir.x * delta.y - laneDir.y * delta.x);
                float halfCorridor = TwaSettings.FriendlyLaneHalfWidth + ally.Width * 0.5f;
                if (lateral > halfCorridor) continue;

                // Standing above them means the arrows clear their heads — the whole point of
                // putting archers on a hill. Without a heightmap we cannot tell, so we assume
                // level ground and hold, which is the safe direction to be wrong in.
                if (canSampleTerrain)
                {
                    float mine = TerrainSampler.HeightAt(scene, from);
                    float theirs = TerrainSampler.HeightAt(scene, ally.CachedAveragePosition);
                    if (mine - theirs >= TwaSettings.ShootOverHeightMargin) continue;
                }

                return true;
            }

            return false;
        }

        // ------------------------------------------------------------------ 7b
        /// <summary>
        /// Picks one enemy formation for the whole team's missile weight. Prefers targets that
        /// are worth breaking and cheap to hurt: enemy archers first, then whatever is already
        /// committed against our line, discounted by distance and by how well it is armoured
        /// against arrows (a shield wall eats volleys).
        /// </summary>
        private static void UpdateFocus(Team team)
        {
            Vec2 anchor = TeamRangedCentre(team);

            Formation best = null;
            float bestScore = float.MinValue;

            for (int i = 0; i < EnemyFormations.Count; i++)
            {
                Formation ef = EnemyFormations[i];
                float score = ScoreFocus(ef, anchor);
                if (score <= bestScore) continue;

                bestScore = score;
                best = ef;
            }

            if (best == null) return;

            Formation previous;
            bool had = FocusByTeam.TryGetValue(team.TeamIndex, out previous);

            // Switching focus throws away the volley already in the air, so a new candidate has
            // to be clearly better, not merely better.
            if (had && previous != null && previous.CountOfUnits > 0 && !ReferenceEquals(previous, best))
            {
                float previousScore = ScoreFocus(previous, anchor);
                if (bestScore <= previousScore + TwaSettings.FocusSwitchHysteresis) return;
            }

            if (!had || !ReferenceEquals(previous, best))
            {
                _focusSwitches++;

                if (TwaSettings.VerboseLogging)
                {
                    TwaLog.Debug("Team " + team.TeamIndex + " concentrating fire on formation " + best.Index + ".");
                }
            }

            FocusByTeam[team.TeamIndex] = best;
        }

        /// <summary>
        /// Worth of an enemy formation as the team's single concentrated target. ONE function,
        /// used both to pick the challenger and to re-score the incumbent — two copies of this
        /// would eventually drift apart and make the hysteresis comparison meaningless.
        /// </summary>
        private static float ScoreFocus(Formation ef, Vec2 anchor)
        {
            FormationQuerySystem eq = ef.QuerySystem;
            if (eq == null) return float.MinValue;

            float score = 0f;

            if (eq.IsRangedFormation) score += 110f;   // counter-battery wins battles
            if (eq.IsCavalryFormation) score += 70f;   // stop it before it arrives
            if (eq.IsInfantryFormation) score += 20f;

            ArrangementOrder.ArrangementOrderEnum arr = ef.ArrangementOrder.OrderEnum;
            if (arr == ArrangementOrder.ArrangementOrderEnum.ShieldWall ||
                arr == ArrangementOrder.ArrangementOrderEnum.Square ||
                arr == ArrangementOrder.ArrangementOrderEnum.Circle)
            {
                score -= 60f; // volleys are wasted on locked shields
            }

            // A thin formation is closer to breaking, so the same volley buys more. Scaled
            // against a nominal 60-man unit and clamped, since formation sizes vary wildly.
            float thinness = 1f - (ef.CountOfUnits / 60f);
            if (thinness < 0f) thinness = 0f;
            score += thinness * 40f;

            score -= anchor.Distance(ef.CachedAveragePosition) * 0.4f;
            return score;
        }

        /// <summary>Average position of the team's ranged formations — the volley's origin.</summary>
        private static Vec2 TeamRangedCentre(Team team)
        {
            Vec2 sum = Vec2.Zero;
            int count = 0;

            MBList<Formation> own = team.FormationsIncludingEmpty;
            for (int i = 0; i < own.Count; i++)
            {
                Formation f = own[i];
                if (f == null || f.CountOfUnits <= 0) continue;

                FormationQuerySystem q = f.QuerySystem;
                if (q == null || !q.IsRangedFormation) continue;

                sum += f.CachedAveragePosition;
                count++;
            }

            return count > 0 ? sum * (1f / count) : team.QuerySystem.AverageEnemyPosition;
        }

        // ------------------------------------------------------------------ helpers
        private static Formation NearestEnemy(Vec2 from)
        {
            Formation nearest = null;
            float best = float.MaxValue;

            for (int i = 0; i < EnemyFormations.Count; i++)
            {
                Formation ef = EnemyFormations[i];
                float d = from.DistanceSquared(ef.CachedAveragePosition);
                if (d < best)
                {
                    best = d;
                    nearest = ef;
                }
            }

            return nearest;
        }

        private static void CollectFormations(Mission mission, Team team)
        {
            EnemyFormations.Clear();
            FriendlyMelee.Clear();

            foreach (Team other in mission.Teams)
            {
                if (other == null || !other.IsValid) continue;

                bool enemy = team.IsEnemyOf(other);
                bool friendly = ReferenceEquals(other, team) || other.IsFriendOf(team);
                if (!enemy && !friendly) continue;

                MBList<Formation> formations = other.FormationsIncludingEmpty;
                for (int i = 0; i < formations.Count; i++)
                {
                    Formation f = formations[i];
                    if (f == null || f.CountOfUnits <= 0) continue;

                    if (enemy)
                    {
                        EnemyFormations.Add(f);
                        continue;
                    }

                    // Only bodies that stand and fight block a firing lane; friendly archers
                    // are behind the line themselves and cavalry does not hold still.
                    FormationQuerySystem q = f.QuerySystem;
                    if (q != null && (q.IsInfantryFormation || q.IsMeleeFormation)) FriendlyMelee.Add(f);
                }
            }
        }

        /// <summary>Formation.Index is only unique inside a team, so fold the team index in.</summary>
        private static int FormationKey(Formation f)
        {
            int teamIndex = f.Team != null ? f.Team.TeamIndex : 0;
            return (teamIndex << 8) | (f.Index & 0xFF);
        }
    }
}
