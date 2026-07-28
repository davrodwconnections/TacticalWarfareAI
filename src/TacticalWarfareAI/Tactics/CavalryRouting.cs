using System.Collections.Generic;
using TacticalWarfareAI.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Tactics
{
    /// <summary>
    /// FEATURE 15 — cavalry that goes AROUND its own infantry instead of through it.
    ///
    /// THE PROBLEM. Every movement order in this mod, and in the base game, points in a
    /// straight line at where the formation should end up. Nothing checks what is standing in
    /// between. When the answer is "our own shield wall", the horses pile into the backs of
    /// their own men, lose all their speed, and the charge is over before it reached anybody.
    /// Features 1 and 12 made this WORSE, not better, because they issue more waypoints.
    ///
    /// THE HISTORICAL ANSWER, which is also the cheap one: cavalry was deployed on the WINGS.
    /// Not because of tradition, but precisely so it never had to ride through its own line.
    /// Armies left lanes. So this does three things, each with its own switch:
    ///
    ///   * <see cref="ClearRoute"/> — before an order is issued, test whether the straight line
    ///     crosses a friendly melee formation, and if so slide the destination sideways past
    ///     the nearer edge of it.
    ///   * The curve is EMERGENT, not planned. Orders are re-issued every formation beat, and
    ///     each one is re-cleared from wherever the squadron now stands, so the path bends
    ///     around the obstacle without anybody storing a route or a list of waypoints. This is
    ///     the whole reason there is no waypoint state to keep in sync or leak between battles.
    ///   * <see cref="IsReachable"/> — a navmesh check, because sliding a destination sideways
    ///     can just as easily slide it across a ravine.
    ///
    /// COST: one loop over friendly melee formations (single digits) per order issued, and
    /// orders are already throttled to the formation beat. The navmesh query is the only real
    /// expense and it runs at most once per order.
    /// </summary>
    internal static class CavalryRouting
    {
        private static int _detours;
        private static int _unreachable;

        public static void Reset()
        {
            _detours = 0;
            _unreachable = 0;
        }

        public static void TakeCounters(out int detours, out int unreachable)
        {
            detours = _detours;
            unreachable = _unreachable;
            _detours = 0;
            _unreachable = 0;
        }

        /// <summary>
        /// Returns a destination that does not require riding through our own infantry.
        /// Falls back to the original target whenever it cannot do better — this must never
        /// be the reason a squadron gets no order at all.
        /// </summary>
        public static Vec2 ClearRoute(Formation cavalry, Vec2 target)
        {
            if (!TwaSettings.EnableCavalryRouting || cavalry == null) return target;

            Team team = cavalry.Team;
            if (team == null) return target;

            Vec2 from = cavalry.CachedAveragePosition;
            Vec2 lane = target - from;
            float laneLength = lane.Length;
            if (laneLength < 2f) return target;

            Vec2 laneDir = lane * (1f / laneLength);

            Formation blocker = FindBlocker(team, cavalry, from, laneDir, laneLength);
            if (blocker == null) return target;

            Vec2 detour = SlidePast(blocker, from, laneDir, laneLength, target);
            _detours++;

            if (TwaSettings.VerboseLogging)
            {
                TwaLog.Debug("Cavalry " + cavalry.Index + " routing around friendly formation "
                             + blocker.Index + ".");
            }

            return detour;
        }

        /// <summary>
        /// The friendly melee formation standing in the lane, or null. Returns the FIRST one
        /// along the path rather than the worst: clearing the nearest obstacle is what changes
        /// where the squadron goes next beat, and the next beat re-runs this anyway.
        /// </summary>
        private static Formation FindBlocker(Team team, Formation cavalry, Vec2 from,
                                             Vec2 laneDir, float laneLength)
        {
            Formation nearest = null;
            float nearestAlong = float.MaxValue;

            MBList<Formation> own = team.FormationsIncludingEmpty;
            for (int i = 0; i < own.Count; i++)
            {
                Formation f = own[i];
                if (f == null || f.CountOfUnits <= 0) continue;
                if (ReferenceEquals(f, cavalry)) continue;

                FormationQuerySystem q = f.QuerySystem;
                if (q == null) continue;

                // Only bodies that stand still block a lane. Other cavalry is moving too, and
                // treating it as an obstacle would have two squadrons dodging each other for
                // the rest of the battle.
                if (!q.IsInfantryFormation && !q.IsMeleeFormation) continue;

                Vec2 delta = f.CachedAveragePosition - from;

                float along = Vec2.DotProduct(delta, laneDir);
                if (along <= 0f || along >= laneLength) continue;   // not between us and the target

                float lateral = MathF.Abs(laneDir.x * delta.y - laneDir.y * delta.x);
                float halfCorridor = f.Width * 0.5f + TwaSettings.CavalryLaneClearance;
                if (lateral > halfCorridor) continue;               // we already pass beside it

                if (along < nearestAlong)
                {
                    nearestAlong = along;
                    nearest = f;
                }
            }

            return nearest;
        }

        /// <summary>
        /// Slides the destination sideways far enough to clear the blocker, going round
        /// whichever side is already nearer. Going round the near side matters: routing a
        /// squadron across the whole face of its own army to reach the far edge is the same
        /// mistake in a different direction.
        /// </summary>
        private static Vec2 SlidePast(Formation blocker, Vec2 from, Vec2 laneDir,
                                      float laneLength, Vec2 target)
        {
            Vec2 delta = blocker.CachedAveragePosition - from;

            // Signed lateral offset: which side of our lane the blocker sits on.
            float side = laneDir.x * delta.y - laneDir.y * delta.x;

            // Push away from the blocker, i.e. the opposite side to where it is.
            Vec2 pushDir = side >= 0f ? laneDir.RightVec() : laneDir.LeftVec();

            float clearance = blocker.Width * 0.5f + TwaSettings.CavalryLaneClearance
                            + TwaSettings.CavalryDetourMargin;

            // Applying the offset to the DESTINATION rather than inserting a waypoint is what
            // makes the path curve: next beat the squadron is further along and off to one
            // side, so the recomputed clearance is smaller, and the destination walks back
            // towards the true target as the obstacle falls behind.
            return target + pushDir * clearance;
        }

        /// <summary>
        /// True when a formation can actually walk from here to there. A detour computed in
        /// flat 2D happily puts a destination on the far side of a ravine; the navmesh knows
        /// better. Compares real path length against straight-line distance and rejects the
        /// point when the detour is absurd.
        /// </summary>
        public static bool IsReachable(Formation formation, WorldPosition from, WorldPosition to)
        {
            if (!TwaSettings.EnableCavalryReachabilityCheck) return true;

            Mission mission = Mission.Current;
            Scene scene = mission != null ? mission.Scene : null;
            if (scene == null) return true;   // cannot tell; do not block the order

            float straight = from.AsVec2.Distance(to.AsVec2);
            if (straight < 5f) return true;

            float pathLength;
            if (!scene.GetPathDistanceBetweenPositions(ref from, ref to,
                                                       TwaSettings.CavalryPathAgentRadius,
                                                       out pathLength))
            {
                _unreachable++;
                return false;   // no path at all
            }

            if (pathLength > straight * TwaSettings.CavalryMaxDetourRatio)
            {
                _unreachable++;
                return false;   // reachable, but only the long way round a cliff
            }

            return true;
        }

        /// <summary>
        /// Where a squadron should wait or re-form: off the WING of the friendly line, not
        /// behind its centre. This is the historical deployment and it is prevention rather
        /// than cure — cavalry parked on the flank never has to cross its own army at all.
        /// </summary>
        public static Vec2 WingOf(Formation cavalry, Formation friendlyLine, Vec2 fallback)
        {
            if (!TwaSettings.EnableCavalryWingStaging || friendlyLine == null) return fallback;

            Vec2 lineCentre = friendlyLine.CachedAveragePosition;

            Vec2 facing = friendlyLine.Direction;
            if (facing.LengthSquared < 0.0001f) return fallback;
            facing = facing.Normalized();

            // Take whichever wing this squadron is already closer to, so two cavalry formations
            // naturally settle on opposite flanks instead of both crowding the same one.
            Vec2 leftVec = facing.LeftVec();
            bool useLeft = Vec2.DotProduct(cavalry.CachedAveragePosition - lineCentre, leftVec) >= 0f;
            Vec2 wingDir = useLeft ? leftVec : facing.RightVec();

            float out_ = friendlyLine.Width * 0.5f + TwaSettings.CavalryWingOffset;

            // Slightly behind the line as well, so they are covered while they re-form rather
            // than standing alone out in front of the army's flank.
            return lineCentre + wingDir * out_ - facing * TwaSettings.CavalryWingSetback;
        }
    }
}
