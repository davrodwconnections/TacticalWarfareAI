using System;
using TacticalWarfareAI.Core;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Patches
{
    /// <summary>
    /// FEATURE 22 — the shield goes where the danger is.
    ///
    /// PATCHED: <c>ArrangementOrder.GetShieldDirectionOfUnit(Formation, Agent, ArrangementOrderEnum)</c>
    /// Postfix only. It reads the engine's answer and adjusts it; it never skips the original,
    /// so a formation this feature declines to touch behaves exactly as vanilla.
    ///
    /// WHAT IT FIXES
    ///   The engine hands every man in a shield wall the same shield posture, which is why a
    ///   Bannerlord shield wall never looks like one. A real wall is not uniform: the front rank
    ///   covers forward, the men on the ends of the line cover the open flank because nobody
    ///   else can, and the ranks behind — who have no one in front of them to fight — lift their
    ///   shields over their heads when arrows are falling. That last one is the testudo, and it
    ///   is the single most recognisable thing a disciplined formation did.
    ///
    /// WHY IT ONLY ACTS IN A SHIELD WALL
    ///   Outside one, the engine's own choice is usually right and the men need their shields for
    ///   individual fights. Forcing a posture on a loose formation would take the shield away
    ///   from the direction each man actually needs it.
    ///
    /// COST
    ///   Called by the engine, once per unit, only while a shield wall exists. Three integer
    ///   comparisons and at most two neighbour lookups; no allocation, no queries.
    /// </summary>
    internal static class ShieldStancePatch
    {
        private static int _adjusted;
        private static bool _disarmed;
        private static int _failures;
        private const int MaxFailures = 10;

        /// <summary>Read-and-reset for the heartbeat.</summary>
        public static int TakeAdjusted()
        {
            int n = _adjusted;
            _adjusted = 0;
            return n;
        }

        public static void Reset()
        {
            _adjusted = 0;
            _failures = 0;
            _disarmed = false;
        }

        public static void GetShieldDirectionOfUnitPostfix(
            Formation formation, Agent unit,
            ArrangementOrder.ArrangementOrderEnum orderEnum,
            ref Agent.UsageDirection __result)
        {
            if (_disarmed) return;
            if (!TwaSettings.EnableShieldStance) return;

            // Only a shield wall. See the class comment.
            if (orderEnum != ArrangementOrder.ArrangementOrderEnum.ShieldWall) return;

            if (formation == null || unit == null || !unit.IsActive()) return;

            // Never the player's own man, and never a formation the player is commanding: the
            // shield is the most immediate thing a soldier does and taking it over would be felt.
            if (unit.IsPlayerControlled) return;
            if (!formation.IsAIControlled) return;

            // A man who has broken out of his slot is not part of the wall any more.
            if (unit.IsDetachedFromFormation) return;

            try
            {
                var slot = unit as IFormationUnit;
                if (slot == null) return;

                // FRONT RANK: cover forward. These are the only men who will actually be struck
                // by what the formation is facing.
                if (slot.FormationRankIndex <= 0)
                {
                    __result = Agent.UsageDirection.DefendDown;
                    _adjusted++;
                    return;
                }

                var arrangement = formation.Arrangement;
                if (arrangement == null) return;

                // THE ENDS OF THE LINE: whoever has nobody beside him covers that side, because
                // nobody else can. This is what stops a wall being rolled up from the flank.
                //
                // ONLY MEN NEAR A FLANK ARE ASKED. The neighbour lookup is not cheap — decompiled,
                // it does a Contains over the unpositioned units and then walks column by column
                // until it finds somebody — and this method is called by the engine per unit. Two
                // of those for every man in a two-hundred-strong wall, every time the engine asks
                // about shields, is precisely the unbounded per-agent cost this mod's performance
                // contract forbids.
                //
                // A man several files in from either end is not the edge of the line. Casualties
                // can open a gap that makes an interior man the leftmost survivor, which is why
                // the margin is a few files rather than exactly one — and if that approximation
                // is ever wrong, the cost is one soldier holding his shield in a slightly less
                // useful direction for a moment. That is a fair price for a bounded cost.
                if (!NearAFlank(arrangement, slot)) return;

                bool openLeft = arrangement.GetNeighborUnitOfLeftSide(slot) == null;
                bool openRight = arrangement.GetNeighborUnitOfRightSide(slot) == null;

                if (openLeft != openRight)   // exactly one side open; both open means he is alone
                {
                    __result = openLeft ? Agent.UsageDirection.DefendLeft
                                        : Agent.UsageDirection.DefendRight;
                    _adjusted++;
                    return;
                }

                // INTERIOR RANKS UNDER FIRE: shields overhead. They have no one in front of them
                // to fight, and arrows come down. This is the testudo, and it is the reason a
                // formation like this existed at all.
                if (TwaSettings.EnableOverheadShields && IsUnderFire(formation))
                {
                    __result = Agent.UsageDirection.DefendUp;
                    _adjusted++;
                }
            }
            catch (Exception e)
            {
                _failures++;
                TwaLog.Error("GetShieldDirectionOfUnit postfix failed (" + _failures + "/" + MaxFailures + ")", e);
                if (_failures >= MaxFailures)
                {
                    _disarmed = true;
                    TwaLog.Error("Disarming ShieldStancePatch for the rest of this session.");
                }
            }
        }

        /// <summary>
        /// Cheap test for "this man could plausibly be on the open end of the line", used to
        /// avoid the expensive neighbour walk for the great majority who cannot be.
        ///
        /// The arrangement interface does not expose a file count — that lives on the concrete
        /// LineFormation — so it is derived from the two numbers the interface does give. An
        /// approximate file count is fine here: it is only deciding whether to ask a more
        /// precise question.
        /// </summary>
        private static bool NearAFlank(IFormationArrangement arrangement, IFormationUnit slot)
        {
            int ranks = arrangement.RankCount;
            if (ranks <= 0) return true;   // cannot tell; ask properly

            int files = (arrangement.UnitCount + ranks - 1) / ranks;
            if (files <= 0) return true;

            int margin = TwaSettings.ShieldEdgeFiles;
            int file = slot.FormationFileIndex;

            return file <= margin || file >= files - 1 - margin;
        }

        private static bool IsUnderFire(Formation f)
        {
            FormationQuerySystem q = f.QuerySystem;
            if (q == null) return false;

            return q.UnderRangedAttackRatio >= TwaSettings.OverheadShieldFireRatio || q.IsUnderRangedAttack;
        }
    }
}
