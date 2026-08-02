using TacticalWarfareAI.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Combat
{
    /// <summary>
    /// FEATURE 16 — elbow room. **OFF BY DEFAULT SINCE 1 AUGUST 2026. IT FAILED TWICE.**
    ///
    /// Both times the report from the battlefield was the same sentence: "they stay apart, they
    /// do not fight". The first failure was blamed on the push direction and fixed; the second
    /// was blamed on the push distance and 1.8 m was cut to 1.1 m. Neither was the cause, and
    /// measuring the whole battle instead of guessing is what finally showed why:
    ///
    ///     crowded  20688      elbowRoom  19974      duels  3876
    ///
    /// 96.5% of the men it examined were judged crowded and shoved — FIVE PUSHES FOR EVERY DUEL
    /// in the battle. This was never a relief valve for a genuinely packed man. It was a steady
    /// sideways force applied to almost the whole army, continuously.
    ///
    /// THREE DEFECTS, and the distance was not one of them:
    ///
    ///   1. THE TRIGGER DOES NOT MEAN "CROWDED". Five allies inside a 4 m radius is roughly
    ///      50 square metres of ground — an ordinary infantry line puts fifteen or twenty men in
    ///      that circle. So the condition was true for every man on foot with an opponent, all
    ///      the time. `crowded` was not measuring crowding; it was counting the infantry.
    ///
    ///   2. NORMALISING AFTER STRIPPING THE BACKWARDS PART TURNS NOISE INTO A FULL-SIZED SHOVE.
    ///      In a line your comrades' centroid is almost directly BEHIND you, so `away` points
    ///      almost straight back. Removing the backwards component leaves a tiny lateral
    ///      remainder whose direction is essentially whatever asymmetry happened to exist that
    ///      frame — and then it is normalised back to full length. A man got a confident 1.1 m
    ///      push in an arbitrary direction. Next interval, a different arbitrary direction.
    ///
    ///   3. SetTargetPosition COMPETES WITH CLOSING ON THE ENEMY. It is where the man wants to
    ///      stand, so while he is walking to it he is not walking at his opponent. Refreshed
    ///      every 2.5 s across nearly the whole army, nobody ever finishes closing. That is the
    ///      churn, and it is exactly the fault this class's own comments accuse ChaosBattle of.
    ///
    /// ANY REVIVAL MUST FIX 1 AND 2 FIRST. A tighter radius with a much higher neighbour count
    /// (genuine packing, not formation density), and a lateral direction taken from something
    /// real — the formation's own file axis, say — rather than from the leftovers of a
    /// subtraction. Turning it back on as it stands will reproduce the same battle.
    ///
    /// A man packed shoulder to shoulder cannot use his weapon. Real lines were not solid walls
    /// of bodies: men in the fighting rank needed a stride of space to swing, step and recover,
    /// and they made that space by shouldering their own neighbours aside. The native engine
    /// packs them tight and leaves them there, which is what produces the "blob" — a churning
    /// mass where most of the men are spectators pinned by their own side.
    ///
    /// HOOKED API (public engine entry points; no Harmony patch needed here)
    ///   Mission.GetNearbyAllyAgents(...)  - native broad-phase spatial query
    ///   Agent.SetTargetPosition(Vec2)     - where this man wants to stand
    ///
    /// WHY ALLIES ONLY, AND NOT THE WAY CHAOSBATTLE DOES IT
    ///   The idea is borrowed from ChaosBattle's ApplyExpansionPush, but that one averages the
    ///   positions of allies AND enemies within 7 m and shoves the man 6.5 m away from the lot.
    ///   Pushing a soldier away from the enemy is not making room — it is retreating, and it is
    ///   a large part of why that mod looks cinematic rather than real. Crowding is something
    ///   your own side does to you. So the centroid here is allies only, and the shove is 1.8 m
    ///   rather than 6.5: an elbow, not a leap.
    ///
    /// WHY IT DOES NOT FIGHT THE FORMATION
    ///   SetTargetPosition moves where the man wants to stand; the formation keeps assigning him
    ///   a slot, and pulls him back towards it. That tension is the point — it produces the
    ///   jostle of a real line instead of a rigid grid. It only becomes stutter if it is applied
    ///   every pass, so each man is nudged at most once every ReliefIntervalSeconds.
    ///
    /// PERFORMANCE: one broad-phase query per crowded agent per interval, on a budget shared
    /// with the rest of the agent pass. The scratch buffer is field-held; nothing allocates.
    /// </summary>
    internal sealed class CrowdReliefController
    {
        private readonly MBList<Agent> _scratch = new MBList<Agent>();

        /// <summary>Mission time each agent may next be nudged, keyed by Agent.Index.</summary>
        private float[] _nextNudge = new float[512];

        private int _pushes;
        private int _crowded;

        public void Reset()
        {
            _scratch.Clear();
            for (int i = 0; i < _nextNudge.Length; i++) _nextNudge[i] = 0f;
            _pushes = 0;
            _crowded = 0;
        }

        /// <summary>Read-and-reset for the mission-logic heartbeat.</summary>
        public void TakeCounters(out int crowded, out int pushes)
        {
            crowded = _crowded;
            pushes = _pushes;
            _crowded = 0;
            _pushes = 0;
        }

        /// <returns>true when this man was actually given room this pass.</returns>
        public bool Evaluate(Mission mission, Agent agent, float now)
        {
            // Riders are not the ones being crushed, and a mount already owns a lot of space.
            if (agent.HasMount) return false;

            // Only men actually in the fight. Crowding on the approach march is the formation
            // doing its job, and prising it apart there would just break the advance.
            Agent enemy = agent.ImmediateEnemy;
            if (enemy == null || !enemy.IsActive()) return false;

            int index = agent.Index;
            if (index < 0) return false;
            EnsureCapacity(index);
            if (now < _nextNudge[index]) return false;

            _scratch.Clear();
            mission.GetNearbyAllyAgents(agent.Position.AsVec2, TwaSettings.CrowdReliefRadius,
                                        agent.Team, _scratch);

            // The man himself comes back in that query, so the threshold counts him too.
            if (_scratch.Count < TwaSettings.CrowdReliefMinNeighbours) return false;
            _crowded++;

            // THE COOLDOWN IS SET HERE, NOT WHERE THE PUSH HAPPENS. Everything below this line
            // can decline to move him — no usable neighbours, a degenerate centroid, or nowhere
            // sideways to go because he is directly behind his own men. Setting it only on the
            // successful path meant a man in any of those states paid for the broad-phase query
            // on EVERY pass, for the rest of the battle, and in a dense melee that is a great
            // many men. The cooldown means "do not re-examine him for a while", which is exactly
            // as true when the answer was no.
            _nextNudge[index] = now + TwaSettings.CrowdReliefIntervalSeconds;

            Vec2 self = agent.Position.AsVec2;
            Vec2 sum = Vec2.Zero;
            int counted = 0;

            for (int i = 0; i < _scratch.Count; i++)
            {
                Agent a = _scratch[i];
                if (a == null || !a.IsActive() || ReferenceEquals(a, agent)) continue;
                if (a.HasMount) continue;   // a horse crowding you is not a shoulder to shove

                sum += a.Position.AsVec2;
                counted++;
            }

            if (counted == 0) return false;

            Vec2 centre = sum / counted;
            Vec2 away = self - centre;

            // Standing exactly on the centroid gives no direction to push in. Rare, and there is
            // nothing sensible to do about it — leave him and try again next interval.
            if (away.LengthSquared < 0.0001f) return false;
            away = away.Normalized();

            // HE STEPS ASIDE, NEVER BACK. The first version pushed straight out from the centre
            // of his own crowd, and in a melee the centre of your own crowd is behind you — so
            // every nudge walked the man a little further out of the fight. Reported from the
            // battlefield as "they stay apart the whole time without joining in", which is
            // precisely the fault this mod called out in ChaosBattle and then committed itself.
            //
            // Removing the component that points away from his opponent leaves only the sideways
            // part: he shoulders along the line to find room, and stays in contact while doing
            // it. If that leaves nothing to move along — he is directly behind his own men,
            // facing his enemy through them — there is no room to make and he waits instead.
            Vec2 toEnemy = enemy.Position.AsVec2 - self;
            if (toEnemy.LengthSquared > 0.0001f)
            {
                toEnemy = toEnemy.Normalized();

                float backwards = Vec2.DotProduct(away, toEnemy);
                if (backwards < 0f) away -= toEnemy * backwards;   // strip the retreating part

                if (away.LengthSquared < 0.01f) return false;      // nowhere sideways to go
                away = away.Normalized();
            }

            agent.SetTargetPosition(self + away * TwaSettings.CrowdReliefPush);
            _pushes++;
            return true;
        }

        public void OnAgentRemoved(Agent agent)
        {
            if (agent == null) return;

            int index = agent.Index;
            if (index >= 0 && index < _nextNudge.Length) _nextNudge[index] = 0f;
        }

        private void EnsureCapacity(int index)
        {
            if (index < _nextNudge.Length) return;

            int size = _nextNudge.Length;
            while (size <= index) size *= 2;

            var grown = new float[size];
            System.Array.Copy(_nextNudge, grown, _nextNudge.Length);
            _nextNudge = grown;
        }
    }
}
