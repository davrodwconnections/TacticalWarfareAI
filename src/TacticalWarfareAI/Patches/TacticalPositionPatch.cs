using System;
using TacticalWarfareAI.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Patches
{
    /// <summary>
    /// FEATURE 23 — do not put the line with its back to the wall.
    ///
    /// PATCHED: <c>TacticDefensiveLine.IsTacticalPositionEligible(TacticalPosition)</c>
    /// Postfix only, and it can only ever say NO to a position the engine was going to accept —
    /// it never promotes one the engine rejected. Worst case it narrows the choice; it can never
    /// send the army somewhere the game would not have sent it anyway.
    ///
    /// WHAT IT FIXES
    ///   The defensive tactic scores ground on slope, width and cover, and is entirely blind to
    ///   how close that ground is to the edge of the battlefield. It will happily anchor a line
    ///   a few metres from the boundary, and once there the formation has nowhere to fall back
    ///   to, no room to re-form after a charge goes through it, and no way to refuse a flank —
    ///   its own wing is pinned against an invisible wall. Cavalry that gets round the end of
    ///   such a line has a free run at the rear.
    ///
    ///   Choosing ground with your back to an obstacle is a real tactic, but only when the
    ///   obstacle protects you. The battlefield boundary protects nobody: the enemy can stand on
    ///   it, and it only stops YOUR men from using the space.
    ///
    /// WHY THIS IS SAFE WITH NO POSITION LEFT
    ///   If every candidate is near the edge the tactic simply finds none eligible and falls back
    ///   to whatever it does when it has no tactical position, which is the same path as a map
    ///   with no tactical positions authored at all. That is a supported state, not a crash.
    /// </summary>
    internal static class TacticalPositionPatch
    {
        private static int _rejected;
        private static bool _disarmed;
        private static int _failures;
        private const int MaxFailures = 10;

        /// <summary>Read-and-reset for the heartbeat.</summary>
        public static int TakeRejected()
        {
            int n = _rejected;
            _rejected = 0;
            return n;
        }

        /// <summary>
        /// The position we most recently turned down, and when.
        ///
        /// THIS IS A SAFETY VALVE, NOT AN OPTIMISATION, and the mod is dangerous without it.
        /// Decompiling TacticDefensiveLine shows GetTacticWeight doing:
        ///
        ///     if (... || !IsTacticalPositionEligible(_mainDefensiveLineObject))
        ///         DetermineMainDefensiveLine();
        ///
        /// and DetermineMainDefensiveLine runs two LINQ queries with a ToList() over every
        /// tactical position and every region on the map — then, if nothing qualifies, leaves
        /// `_mainDefensiveLineObject` exactly as it was.
        ///
        /// So on a map where every position is near the boundary, rejecting the current one puts
        /// the engine in a loop: reject, full re-search with allocations, same answer, reject
        /// again, every single tick for the rest of the battle. This mod forbids that pattern in
        /// its own code; causing it inside the engine would be worse.
        ///
        /// The valve: turn a position down ONCE. If the engine comes back with the same one, it
        /// had nothing better, and the answer is yes. The line ends up where it was going anyway,
        /// and the search runs twice instead of forever.
        /// </summary>
        private static TacticalPosition _lastRejected;
        private static float _lastRejectedAt;

        public static void Reset()
        {
            _rejected = 0;
            _failures = 0;
            _disarmed = false;
            _lastRejected = null;
            _lastRejectedAt = 0f;
        }

        /// <summary>
        /// The argument is taken POSITIONALLY as <c>__0</c>, not by name.
        ///
        /// It was declared as <c>TacticalPosition position</c> and Harmony refused every single
        /// implementation with "Parameter \"position\" not found" — the engine calls it
        /// <c>tacticalPosition</c>. Harmony binds postfix parameters by NAME, so one wrong
        /// identifier silenced the whole feature, and the only reason we know is that
        /// <c>Harmony ready:</c> prints the patch count. It reported 0 while the mod otherwise
        /// started perfectly.
        ///
        /// <c>__0</c> is also the right long-term choice here: this is patched across every
        /// subclass of TacticComponent, and nothing stops one of them — ours or another mod's —
        /// from naming the argument something else again.
        /// </summary>
        public static void IsTacticalPositionEligiblePostfix(TacticalPosition __0, ref bool __result)
        {
            TacticalPosition position = __0;

            if (_disarmed) return;
            if (!__result) return;                       // already rejected; nothing to add
            if (!TwaSettings.EnableBoundaryAwarePositions) return;
            if (position == null) return;

            try
            {
                Mission mission = Mission.Current;
                if (mission == null) return;

                // Asked about the same position we just turned down? Then the engine searched and
                // came back with it, which means there was nothing better. See _lastRejected.
                if (ReferenceEquals(position, _lastRejected) &&
                    mission.CurrentTime - _lastRejectedAt < TwaSettings.BoundaryRetryWindow)
                {
                    return;
                }

                Vec2 here = position.Position.AsVec2;

                // A position already outside the play area is worthless regardless of distance.
                if (!mission.IsPositionInsideBoundaries(here))
                {
                    TurnDown(position, mission, ref __result);
                    return;
                }

                Vec2 edge = mission.GetClosestBoundaryPosition(here);

                // Room needed scales with the frontage that will stand there: a wide line pinned
                // by its own width is the case this exists to prevent, and a narrow one genuinely
                // needs less.
                float needed = TwaSettings.BoundaryClearance + position.Width * 0.5f;

                if (here.DistanceSquared(edge) >= needed * needed) return;

                TurnDown(position, mission, ref __result);

                if (TwaSettings.VerboseLogging)
                {
                    TwaLog.Debug("Rejected a tactical position " + (int)here.Distance(edge)
                                 + " m from the battlefield edge (needed " + (int)needed + " m).");
                }
            }
            catch (Exception e)
            {
                _failures++;
                TwaLog.Error("IsTacticalPositionEligible postfix failed (" + _failures + "/" + MaxFailures + ")", e);
                if (_failures >= MaxFailures)
                {
                    _disarmed = true;
                    TwaLog.Error("Disarming TacticalPositionPatch for the rest of this session.");
                }
            }
        }

        /// <summary>
        /// Says no, and remembers which position and when, so the same one is let through if the
        /// engine comes straight back with it. See <see cref="_lastRejected"/> for why that
        /// matters far more than it looks.
        /// </summary>
        private static void TurnDown(TacticalPosition position, Mission mission, ref bool result)
        {
            result = false;
            _rejected++;
            _lastRejected = position;
            _lastRejectedAt = mission.CurrentTime;
        }
    }
}
