using System.Collections.Generic;
using TacticalWarfareAI.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Tactics
{
    /// <summary>
    /// FEATURE 12 — cavalry that does not stand and die.
    ///
    /// A horseman's weapon is the horse's momentum. Real cavalry charged, broke through or
    /// bounced, rode clear, wheeled, re-formed and came again — that cycle is what cavalry
    /// WAS. What it never did was pull up in a press of infantry and start trading blows,
    /// because a stationary horse is a large, slow target that cannot use the one advantage
    /// it has. Bannerlord's cavalry does exactly that: it charges once, bogs down, and gets
    /// dragged off its horses.
    ///
    /// THE CYCLE
    ///   Charging  -> the charge is live and doing damage; leave it alone.
    ///   Spent     -> it has bogged down (speed collapsed while in contact). Ride clear.
    ///   Rallying  -> moving to a rally point behind our own line, out of contact.
    ///   Reformed  -> back up to speed and re-aimed; charge again.
    ///
    /// A charge is judged SPENT by the horses' own speed, not by a timer: if the formation is
    /// in contact and its average speed has collapsed, the momentum is gone and everything
    /// that made it cavalry is gone with it. That is measurable and it is the actual thing
    /// that matters, which is why it is the trigger.
    ///
    /// SCOPE, like features 1, 6 and 7: field battles, AI-controlled formations only. It also
    /// stands down when the enemy is broken — chasing down a rout is what cavalry is FOR, and
    /// pulling them out of a pursuit to re-form would be the opposite of realistic.
    ///
    /// INTERACTION WITH THE PINCER (feature 1). The pincer decides WHERE the charge goes; this
    /// decides WHEN it is over and when the next one starts. To keep them from issuing
    /// contradictory orders on the same beat, this controller owns the formation while the
    /// cycle is in its withdraw/rally phases and tells the pincer to keep its hands off.
    /// </summary>
    internal static class CavalryCycleController
    {
        private enum Phase : byte { Charging = 0, Withdrawing = 1, Rallying = 2 }

        private struct CycleState
        {
            public Phase Phase;
            public Vec2 RallyPoint;
            public float PhaseSince;
            /// <summary>Mission time before which the charge is never judged spent.</summary>
            public float GraceUntil;
        }

        private static readonly Dictionary<int, CycleState> StateByFormation = new Dictionary<int, CycleState>();
        private static readonly Dictionary<int, float> NextPassByTeam = new Dictionary<int, float>();

        private static int _withdrawals;
        private static int _recharges;

        public static void Reset()
        {
            StateByFormation.Clear();
            NextPassByTeam.Clear();
            _withdrawals = 0;
            _recharges = 0;
        }

        /// <summary>
        /// Gives every squadron back to the native commander. A formation abandoned mid-cycle
        /// is worse than one we never touched: it is sitting on a Move order towards a rally
        /// point, and the state machine that was going to turn that back into a charge has
        /// stopped running. Anything not already charging is put back on the attack.
        /// </summary>
        public static void ReleaseAll()
        {
            Mission mission = Mission.Current;
            if (mission == null) { StateByFormation.Clear(); NextPassByTeam.Clear(); return; }

            foreach (Team team in mission.Teams)
            {
                if (team == null || !team.IsValid) continue;

                MBList<Formation> own = team.FormationsIncludingEmpty;
                for (int i = 0; i < own.Count; i++)
                {
                    Formation f = own[i];
                    if (f == null || f.CountOfUnits <= 0 || !f.IsAIControlled) continue;

                    CycleState state;
                    if (!StateByFormation.TryGetValue(FormationKey(f), out state)) continue;
                    if (state.Phase == Phase.Charging) continue;

                    f.SetMovementOrder(MovementOrder.MovementOrderCharge);
                }
            }

            StateByFormation.Clear();
            NextPassByTeam.Clear();
        }

        public static void TakeCounters(out int withdrawals, out int recharges)
        {
            withdrawals = _withdrawals;
            recharges = _recharges;
            _withdrawals = 0;
            _recharges = 0;
        }

        /// <summary>
        /// FEATURE 1 asks this before running its pincer logic. While a formation is riding
        /// clear or re-forming, its movement belongs to this controller alone — two sources of
        /// movement orders on the same beat is how you get cavalry that jitters in place.
        /// </summary>
        public static bool OwnsMovement(Formation f)
        {
            if (!TwaSettings.EnableCavalryCycle || f == null) return false;

            CycleState state;
            if (!StateByFormation.TryGetValue(FormationKey(f), out state)) return false;

            return state.Phase != Phase.Charging;
        }

        public static void OnTacticTicked(TacticComponent tactic)
        {
            Mission mission = Mission.Current;
            if (mission == null || mission.IsMissionEnding || mission.MissionEnded) return;
            if (mission.CombatType != Mission.MissionCombatType.Combat) return;
            if (!mission.IsFieldBattle) return;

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
                if (!f.IsAIControlled) continue;

                FormationQuerySystem q = f.QuerySystem;
                if (q == null || !q.IsCavalryFormation) continue;

                // Horse archers already have a native skirmish loop that does the same job
                // better; overriding it would only fight with it.
                if (q.IsRangedCavalryFormation) continue;

                UpdateCycle(mission, f, q, now);
            }
        }

        private static void UpdateCycle(Mission mission, Formation f, FormationQuerySystem q, float now)
        {
            int key = FormationKey(f);
            CycleState state;
            if (!StateByFormation.TryGetValue(key, out state))
            {
                state.Phase = Phase.Charging;
                state.RallyPoint = f.CachedAveragePosition;
                state.PhaseSince = now;
                state.GraceUntil = now + TwaSettings.ChargeGracePeriod;
                StateByFormation[key] = state;
                return;
            }

            switch (state.Phase)
            {
                case Phase.Charging:
                    if (now < state.GraceUntil) return;              // give the charge time to land
                    if (!IsChargeSpent(f, q)) return;
                    BeginWithdrawal(f, ref state, now);
                    break;

                case Phase.Withdrawing:
                    // Out of contact and at the rally point? Then re-form.
                    if (ReachedRally(f, state) || TimedOut(state, now, TwaSettings.MaxWithdrawSeconds))
                    {
                        state.Phase = Phase.Rallying;
                        state.PhaseSince = now;
                    }
                    break;

                case Phase.Rallying:
                    if (now - state.PhaseSince < TwaSettings.RallySeconds) return;
                    BeginCharge(f, ref state, now);
                    break;
            }

            StateByFormation[key] = state;
        }

        // ------------------------------------------------------------------ phase changes
        private static void BeginWithdrawal(Formation f, ref CycleState state, float now)
        {
            Vec2 rally = CavalryRouting.ClearRoute(f, ChooseRallyPoint(f));

            WorldPosition wp = f.CachedMedianPosition;
            WorldPosition here = wp;
            wp.SetVec2(rally);
            if (!wp.IsValid) return;

            // Riding clear is pointless if the clear ground is across a ravine.
            if (!CavalryRouting.IsReachable(f, here, wp)) return;

            f.SetMovementOrder(MovementOrder.MovementOrderMove(wp));
            f.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);

            state.Phase = Phase.Withdrawing;
            state.RallyPoint = rally;
            state.PhaseSince = now;
            _withdrawals++;

            if (TwaSettings.VerboseLogging)
            {
                TwaLog.Debug("Cavalry " + f.Index + " (team " + TeamIndexOf(f) +
                             ") charge spent; riding clear to re-form.");
            }
        }

        private static void BeginCharge(Formation f, ref CycleState state, float now)
        {
            f.SetMovementOrder(MovementOrder.MovementOrderCharge);

            state.Phase = Phase.Charging;
            state.PhaseSince = now;
            state.GraceUntil = now + TwaSettings.ChargeGracePeriod;
            _recharges++;

            if (TwaSettings.VerboseLogging)
            {
                TwaLog.Debug("Cavalry " + f.Index + " (team " + TeamIndexOf(f) + ") re-formed; charging again.");
            }
        }

        // ------------------------------------------------------------------ judgement
        /// <summary>
        /// A charge is spent when the horses have stopped being horses: in contact with the
        /// enemy and no longer moving at charging speed. Speed is the honest measure — a timer
        /// would pull a charge out while it was still cutting through, and a casualty count
        /// would not notice a charge that simply stalled.
        /// </summary>
        private static bool IsChargeSpent(Formation f, FormationQuerySystem q)
        {
            float contact = TwaSettings.CavalryContactDistance;
            bool inContact = f.CachedClosestEnemyFormationDistanceSquared <= contact * contact;
            if (!inContact) return false;

            // Riding down a broken enemy is the whole point of cavalry. Never interrupt that.
            if (q.LocalEnemyPower <= q.LocalAllyPower * TwaSettings.PursuitPowerRatio) return false;

            return AverageSpeed(f) < TwaSettings.SpentChargeSpeed;
        }

        // Accumulators for AverageSpeed. Static fields rather than captured locals because a
        // lambda that closes over locals allocates a display-class object on EVERY call, and
        // this runs per cavalry formation per beat for the whole battle. The delegate below is
        // allocated once and reused. Main thread only, like the rest of this controller.
        private static float _speedSum;
        private static int _speedCount;
        private static readonly System.Action<Agent> AccumulateSpeed = AccumulateSpeedOf;

        private static void AccumulateSpeedOf(Agent a)
        {
            if (a == null || !a.IsActive() || !a.HasMount) return;
            _speedSum += a.MovementVelocity.Length;
            _speedCount++;
        }

        /// <summary>Mean ground speed of the formation's mounted men, in m/s.</summary>
        private static float AverageSpeed(Formation f)
        {
            _speedSum = 0f;
            _speedCount = 0;

            f.ApplyActionOnEachUnit(AccumulateSpeed, null);

            return _speedCount > 0 ? _speedSum / _speedCount : float.MaxValue; // no riders: never "spent"
        }

        private static bool ReachedRally(Formation f, CycleState state)
        {
            float tolerance = TwaSettings.RallyArrivalTolerance;
            return f.CachedAveragePosition.DistanceSquared(state.RallyPoint) <= tolerance * tolerance;
        }

        private static bool TimedOut(CycleState state, float now, float limit)
        {
            return now - state.PhaseSince >= limit;
        }

        /// <summary>
        /// Where to ride to. Straight back from the enemy, and biased towards our own infantry
        /// so the re-forming squadron is covered instead of sitting alone in the open — which
        /// is how a withdrawal turns into a rout.
        /// </summary>
        private static Vec2 ChooseRallyPoint(Formation f)
        {
            Vec2 self = f.CachedAveragePosition;

            // CachedClosestEnemyFormation is a FormationQuerySystem, not a Formation — the
            // formation itself hangs off its .Formation property.
            FormationQuerySystem closest = f.CachedClosestEnemyFormation;
            Vec2 enemy = closest != null && closest.Formation != null
                ? closest.Formation.CachedAveragePosition
                : self - f.Direction;

            Vec2 away = self - enemy;
            if (away.LengthSquared < 0.0001f) away = -f.Direction;
            if (away.LengthSquared < 0.0001f) return self;

            Vec2 rally = self + away.Normalized() * TwaSettings.WithdrawDistance;

            // FEATURE 15. This used to pull a third of the way towards our own infantry, which
            // parked the squadron squarely BEHIND its own line — so the next charge had to ride
            // straight back through it. Cavalry re-forms on the WING instead, which is where it
            // was historically deployed and for exactly this reason.
            Formation friend = FindFriendlyInfantry(f);
            if (friend != null)
            {
                rally = CavalryRouting.WingOf(f, friend, rally);
            }

            return rally;
        }

        private static Formation FindFriendlyInfantry(Formation cavalry)
        {
            Team team = cavalry.Team;
            if (team == null) return null;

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

        // ------------------------------------------------------------------ helpers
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
