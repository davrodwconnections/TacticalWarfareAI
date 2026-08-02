using System.Collections.Generic;
using TacticalWarfareAI.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Combat
{
    /// <summary>
    /// FEATURE 11 — morale, and the moment a line breaks.
    ///
    /// The single most important fact about pre-modern battle: they were not decided by killing
    /// the enemy, they were decided when one side stopped standing there. Casualties before a
    /// rout were usually light; the slaughter happened afterwards, in the pursuit. A formation
    /// did not fight to the last man, it fought until the men in it decided it was over — and
    /// that decision spread faster than any weapon.
    ///
    /// WHAT THIS ADDS. Bannerlord already has morale, panic and retreat; what it lacks is the
    /// local, contagious, event-driven pressure that produced historical routs. So this feeds
    /// the game's own system rather than replacing it:
    ///
    ///   * A man near a comrade who just died loses heart, and the closer he was, the more.
    ///     This is the contagion: casualties in one spot soften that spot, so lines break
    ///     WHERE they are hurting instead of uniformly.
    ///   * Losing the formation's captain is worth a great deal more than losing a soldier —
    ///     it is felt across the whole formation, not just nearby.
    ///   * Being taken in flank or rear is terrifying out of all proportion to the casualties
    ///     it causes. Historically this, not frontal pressure, is what broke formations.
    ///   * A living captain nearby steadies men, and is why the formation holds at all.
    ///
    /// WHAT IT DOES NOT DO. It never calls Panic() or Retreat() directly. It moves the morale
    /// value and lets the engine's own thresholds decide who breaks and when — so the break
    /// still looks and behaves exactly like a vanilla break, and any other mod that reads
    /// morale still sees a coherent number.
    ///
    /// COST. The expensive part (the flanking check and the captain sweep) runs on the throttled
    /// formation beat, over formations, not agents. The casualty shock runs on the death event
    /// itself, which is naturally rare, and uses the engine's broad-phase ally query.
    /// </summary>
    internal static class MoraleController
    {
        /// <summary>Below this fraction of its own starting morale, an agent is not pushed lower.</summary>
        private const float MoraleFloorFraction = 0.05f;

        private static readonly MBList<Agent> _scratch = new MBList<Agent>();

        private static int _shocks;
        private static int _captainLosses;
        private static int _flanked;
        private static int _steadied;

        /// <summary>
        /// Next allowed beat PER TEAM. This was a single shared timestamp, which meant the two
        /// armies raced for one throttle slot: whichever team's tactic ticked first each
        /// interval consumed it and pushed the timestamp forward, so the other team was starved
        /// and only got a beat when the ordering happened to flip. One side's morale was being
        /// modelled and the other's mostly was not — invisible in the counters, because they
        /// are summed across both teams. Every other throttled controller in this mod is keyed
        /// by team index for exactly this reason; this one was the odd one out.
        /// </summary>
        private static readonly Dictionary<int, float> NextPassByTeam = new Dictionary<int, float>();

        /// <summary>
        /// The man each formation is currently taking its lead from, when the engine has not
        /// named a Captain itself. See <see cref="LeaderOf"/>.
        /// </summary>
        private static readonly Dictionary<Formation, Agent> ActingLeader = new Dictionary<Formation, Agent>();

        public static void Reset()
        {
            _shocks = 0;
            _captainLosses = 0;
            _flanked = 0;
            _steadied = 0;
            NextPassByTeam.Clear();
            ActingLeader.Clear();
            _scratch.Clear();
        }

        public static void TakeCounters(out int shocks, out int captainLosses, out int flanked, out int steadied)
        {
            shocks = _shocks;
            captainLosses = _captainLosses;
            flanked = _flanked;
            steadied = _steadied;
            _shocks = 0;
            _captainLosses = 0;
            _flanked = 0;
            _steadied = 0;
        }

        // ------------------------------------------------------------------ death events
        /// <summary>
        /// Called when an agent dies or is knocked out. Spreads the shock to the men who saw it.
        ///
        /// Driven from the event rather than polled on purpose: a death is exactly the moment
        /// the shock happens, and polling would both miss deaths and cost far more.
        /// </summary>
        public static void OnCasualty(Mission mission, Agent fallen)
        {
            if (mission == null || fallen == null || !fallen.IsHuman) return;

            Team team = fallen.Team;
            if (team == null || !team.IsValid) return;

            Formation formation = fallen.Formation;

            // Losing the man giving the orders is a different order of event: it is felt by the
            // whole formation at once, wherever they are standing.
            if (WasLeading(formation, fallen))
            {
                ApplyToFormation(formation, -TwaSettings.CaptainLossMoraleHit);
                _captainLosses++;
            }

            // Whoever led this formation, the next beat must look again — the man we were
            // steadying them from may be the one who just fell.
            if (formation != null) ActingLeader.Remove(formation);

            float radius = TwaSettings.CasualtyShockRadius;
            if (radius <= 0f || TwaSettings.CasualtyMoraleHit <= 0f) return;

            Vec2 where = fallen.Position.AsVec2;

            _scratch.Clear();
            mission.GetNearbyAllyAgents(where, radius, team, _scratch);

            for (int i = 0; i < _scratch.Count; i++)
            {
                Agent witness = _scratch[i];
                if (!IsEligible(witness) || ReferenceEquals(witness, fallen)) continue;

                // The closer he was standing, the harder it lands. A death across the field is
                // a statistic; a death at your elbow is not.
                float distance = where.Distance(witness.Position.AsVec2);
                float closeness = 1f - (distance / radius);
                if (closeness <= 0f) continue;

                AddMorale(witness, -TwaSettings.CasualtyMoraleHit * closeness);
                _shocks++;
            }
        }

        // ------------------------------------------------------------------ formation beat
        /// <summary>
        /// The slow half: who is being flanked, and who still has a captain in sight. Runs on
        /// the formation cadence because neither fact changes on a per-frame timescale.
        /// </summary>
        public static void OnFormationBeat(Mission mission, Team team)
        {
            if (mission == null || team == null || !team.IsValid) return;

            // Every other formation-beat controller checks this and this one did not, so it was
            // draining morale in arena fights, tournaments and hideout scenes — none of which
            // have flanks or a captain in the sense this feature means.
            if (mission.IsMissionEnding || mission.MissionEnded) return;
            if (mission.CombatType != Mission.MissionCombatType.Combat) return;

            float now = mission.CurrentTime;
            float next;
            if (NextPassByTeam.TryGetValue(team.TeamIndex, out next) && now < next) return;
            NextPassByTeam[team.TeamIndex] = now + TwaSettings.FormationPassInterval;

            MBList<Formation> own = team.FormationsIncludingEmpty;
            for (int i = 0; i < own.Count; i++)
            {
                Formation f = own[i];
                if (f == null || f.CountOfUnits <= 0) continue;

                if (TwaSettings.EnableFlankShock) ApplyFlankShock(f);
                if (TwaSettings.EnableCaptainSteadying) ApplyCaptainSteadying(f);
            }
        }

        /// <summary>
        /// Enemy pressure arriving from the flank or rear. Historically the thing that actually
        /// broke formations: a man who can see the fight has come round behind him concludes the
        /// battle is lost long before the casualty figures say so.
        /// </summary>
        private static void ApplyFlankShock(Formation f)
        {
            FormationQuerySystem q = f.QuerySystem;
            if (q == null) return;

            Vec2 facing = f.Direction;
            if (facing.LengthSquared < 0.0001f) return;
            facing = facing.Normalized();

            Vec2 self = f.CachedAveragePosition;
            float radius = TwaSettings.FlankShockRadius;
            float radiusSq = radius * radius;

            Team team = f.Team;
            if (team == null) return;

            Mission mission = Mission.Current;
            if (mission == null) return;

            bool threatened = false;

            foreach (Team other in mission.Teams)
            {
                if (other == null || !other.IsValid || !team.IsEnemyOf(other)) continue;

                MBList<Formation> theirs = other.FormationsIncludingEmpty;
                for (int i = 0; i < theirs.Count && !threatened; i++)
                {
                    Formation ef = theirs[i];
                    if (ef == null || ef.CountOfUnits <= 0) continue;

                    Vec2 delta = ef.CachedAveragePosition - self;
                    if (delta.LengthSquared > radiusSq || delta.LengthSquared < 0.0001f) continue;

                    // Anything not roughly in front counts as flank or rear.
                    if (Vec2.DotProduct(delta.Normalized(), facing) < TwaSettings.FlankCosineThreshold)
                    {
                        threatened = true;
                    }
                }

                if (threatened) break;
            }

            if (!threatened) return;

            ApplyToFormation(f, -TwaSettings.FlankMoraleDrain * TwaSettings.FormationPassInterval);
            _flanked++;
        }

        /// <summary>
        /// A captain who is still alive and still with his men holds them together. This is the
        /// counterweight that stops the shocks above from routing every formation eventually.
        /// </summary>
        private static void ApplyCaptainSteadying(Formation f)
        {
            Agent captain = LeaderOf(f);
            if (captain == null) return;

            Vec2 where = captain.Position.AsVec2;
            float radius = TwaSettings.CaptainSteadyRadius;

            Team team = f.Team;
            if (team == null) return;

            Mission mission = Mission.Current;
            if (mission == null) return;

            _scratch.Clear();
            mission.GetNearbyAllyAgents(where, radius, team, _scratch);

            float gain = TwaSettings.CaptainSteadyRate * TwaSettings.FormationPassInterval;

            for (int i = 0; i < _scratch.Count; i++)
            {
                Agent a = _scratch[i];
                if (!IsEligible(a)) continue;
                if (!ReferenceEquals(a.Formation, f)) continue; // his own men, not the whole army

                AddMorale(a, gain);
                _steadied++;
            }
        }

        // ------------------------------------------------------------------ who leads
        /// <summary>
        /// The man this formation takes its lead from — <c>Formation.Captain</c> when the engine
        /// has named one, otherwise the best soldier standing in it.
        ///
        /// WHY THE FALLBACK EXISTS. Both halves of the captain mechanic read exactly zero across
        /// two full battles: <c>steadied</c> and <c>captainLosses</c>, while every other counter
        /// in this same feature moved thousands of times. Custom battles do not assign a Captain
        /// unless a hero is leading, so <c>f.Captain</c> was null and both branches were skipped
        /// entirely.
        ///
        /// That left feature 11 running on its drain half alone: 11,097 morale shocks applied in
        /// one battle and not a single point given back. Reported from the battlefield as "the
        /// morale is very strong" — which it was not. It was missing its counterweight.
        ///
        /// It is also the historically right answer. Formations did not dissolve because the
        /// named commander fell; somebody senior took over, and men steadied on whoever was
        /// visibly in charge. A veteran holding the line IS the captain as far as the men beside
        /// him are concerned.
        ///
        /// COST. Cached per formation and only re-scanned when the man we picked is gone, so the
        /// scan is rare — once per formation per battle in the common case, and again after each
        /// leader falls. The dictionary is keyed by Formation, which is stable for a mission and
        /// cleared in Reset.
        /// </summary>
        private static Agent LeaderOf(Formation f)
        {
            if (f == null) return null;

            // The engine's own answer always wins when it has one.
            Agent named = f.Captain;
            if (named != null && named.IsActive() && named.IsHuman) return named;

            Agent acting;
            if (ActingLeader.TryGetValue(f, out acting) &&
                acting != null && acting.IsActive() && acting.IsHuman &&
                ReferenceEquals(acting.Formation, f))
            {
                return acting;
            }

            acting = FindBestSoldier(f);
            ActingLeader[f] = acting;   // stored even when null: an empty formation is not rescanned
            return acting;
        }

        /// <summary>
        /// Was this man the one the formation was taking its lead from?
        ///
        /// THE PLAYER IS DELIBERATELY EXCLUDED FROM THE STAND-IN CASE, and this is a judgement
        /// call worth stating rather than burying. The stand-in leader exists to give back the
        /// steadying half that was missing — not to invent a new penalty. David's report was
        /// that his army broke the moment he died; making his own death newly cost his formation
        /// CaptainLossMoraleHit would land a fresh punishment on the exact symptom he raised,
        /// as a side effect of a fix aimed at something else.
        ///
        /// He can still steady his men by standing with them (LeaderOf accepts him), and if the
        /// engine names him Captain outright the original behaviour applies untouched. To make a
        /// player's death cost the formation as much as any other leader's, delete the
        /// IsPlayerControlled test below — the rest of the mechanism already handles it.
        /// </summary>
        private static bool WasLeading(Formation formation, Agent fallen)
        {
            if (formation == null || fallen == null) return false;

            if (ReferenceEquals(formation.Captain, fallen)) return true;

            if (fallen.IsPlayerControlled) return false;

            Agent acting;
            return ActingLeader.TryGetValue(formation, out acting) && ReferenceEquals(acting, fallen);
        }

        /// <summary>The highest-tier living man in the formation. Ties go to whoever comes first.</summary>
        private static Agent FindBestSoldier(Formation f)
        {
            _bestSoldier = null;
            _bestTier = int.MinValue;
            f.ApplyActionOnEachUnit(ConsiderForLeader, null);
            return _bestSoldier;
        }

        private static Agent _bestSoldier;
        private static int _bestTier;

        /// <summary>Allocated once; a lambda here would allocate on every rescan. Main thread only.</summary>
        private static readonly System.Action<Agent> ConsiderForLeader = ConsiderAgentForLeader;

        private static void ConsiderAgentForLeader(Agent a)
        {
            if (a == null || !a.IsActive() || !a.IsHuman) return;

            int tier = TroopTier.TierOf(a);
            if (tier <= _bestTier) return;

            _bestTier = tier;
            _bestSoldier = a;
        }

        // ------------------------------------------------------------------ helpers
        private static void ApplyToFormation(Formation f, float delta)
        {
            if (f == null) return;

            // The delegate is allocated once and the amount passed through a static, rather than
            // captured. A lambda closing over `delta` allocates a display-class object on every
            // call, and this fires on every casualty in the battle. Main thread only.
            _pendingDelta = delta;
            f.ApplyActionOnEachUnit(ApplyPendingDelta, null);
        }

        /// <summary>Amount for the reusable per-unit delegate. Set immediately before the call.</summary>
        private static float _pendingDelta;

        private static readonly System.Action<Agent> ApplyPendingDelta = ApplyPendingDeltaTo;

        private static void ApplyPendingDeltaTo(Agent a)
        {
            if (IsEligible(a)) AddMorale(a, _pendingDelta);
        }

        /// <summary>
        /// Nudges the engine's own morale value, clamped. We never call Panic() or Retreat():
        /// the engine owns the thresholds, so a break produced this way is indistinguishable
        /// from a vanilla one.
        /// </summary>
        private static void AddMorale(Agent agent, float delta)
        {
            CommonAIComponent ai = agent.CommonAIComponent;
            if (ai == null) return;

            // A man already running cannot be frightened further, and re-steadying him is the
            // rally system's job, not ours.
            if (ai.IsPanicked || ai.IsRetreating) return;

            float reference = ai.InitialMorale > 1f ? ai.InitialMorale : 100f;
            float floor = reference * MoraleFloorFraction;

            float value = ai.Morale + delta;
            if (value < floor) value = floor;
            if (value > reference) value = reference;   // steadying never exceeds his own baseline

            ai.Morale = value;
        }

        private static bool IsEligible(Agent agent)
        {
            return agent != null
                && agent.IsHuman
                && agent.IsActive()
                && !agent.IsPlayerControlled;   // the player's nerve is the player's business
        }
    }
}
