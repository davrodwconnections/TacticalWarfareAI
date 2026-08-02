using TacticalWarfareAI.Core;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Combat
{
    /// <summary>
    /// FEATURES 9 and 10 — how this particular man fights, right now, against the man in front
    /// of him. Both live in one controller because they answer the same question from the same
    /// data (his morale, his opponent, his surroundings) and both want to move his aggression:
    /// two controllers would scan the same neighbourhood twice and fight over the same value.
    /// They still have separate switches, so either can be turned off on its own.
    ///
    /// FEATURE 9 — FEAR, AND THE GAP BETWEEN THE LINES.
    ///   The best-documented thing about pre-modern melee, and the thing games get most wrong:
    ///   lines did not simply collide and grind. They closed to weapon distance and STOPPED,
    ///   and the fighting happened in short violent surges by a minority while the rest hung
    ///   back. Ardant du Picq's central observation. Vanilla bots have no such instinct — every
    ///   man walks in at the same pace with the same willingness and dies at the same rate.
    ///
    ///   Modelled from the game's OWN morale value (Agent.CommonAIComponent.Morale), not from
    ///   something invented here, so a mod or a battle event that moves morale moves this too.
    ///   Steadiness comes from morale, troop tier and local numbers; exhaustion eats into it.
    ///
    ///   THE SURGE is what stops this becoming "everyone is passive". At any moment a rotating
    ///   minority of each formation is committed and fights normally; the rest hover. The
    ///   rotation is a deterministic hash of agent index and a time bucket — no randomness, so
    ///   the same battle replays the same way, and no per-agent state to keep.
    ///
    /// FEATURE 10 — READING THE MAN IN FRONT OF YOU.
    ///   Adjusts guard and counter-readiness to the opponent's ARMAMENT and posture: cover up
    ///   and look for the counter against a spear, work the angle against a shield, press a
    ///   two-hander who has no room.
    ///
    ///   HONEST SCOPE — this does NOT react to individual swings. This pass runs every
    ///   AgentPassInterval (0.1 s) and a swing resolves faster than that, so anything claiming
    ///   per-swing reaction here would be a lie. What it does is set the DISPOSITION; the
    ///   engine then does the per-frame timing itself using the chamber and parry knobs that
    ///   feature 2 already tunes. Setting the disposition is the part the engine cannot do.
    /// </summary>
    internal sealed class MeleeIntentController
    {
        /// <summary>Radius (m) used to weigh up the local odds around this man.</summary>
        private const float LocalOddsRadius = 7f;

        /// <summary>Seconds a surge lasts before the committed minority rotates.</summary>
        private const float SurgePeriod = 4f;

        private readonly MBList<Agent> _scratch = new MBList<Agent>();

        private int _hesitating;
        private int _surging;
        private int _reading;
        private int _bracing;

        public void Reset()
        {
            _hesitating = 0;
            _surging = 0;
            _reading = 0;
            _bracing = 0;
        }

        /// <summary>Read-and-reset counters for the heartbeat.</summary>
        public void TakeCounters(out int hesitating, out int surging, out int reading, out int bracing)
        {
            hesitating = _hesitating;
            surging = _surging;
            reading = _reading;
            bracing = _bracing;
            _hesitating = 0;
            _surging = 0;
            _reading = 0;
            _bracing = 0;
        }

        /// <returns>true if an (expensive) stat refresh was issued for this agent.</returns>
        public bool Evaluate(Mission mission, Agent agent)
        {
            // Mounted men are not standing in a line hesitating; a charge is committed or it is
            // nothing, and the pincer logic owns that decision.
            if (agent.HasMount) return ClearIfNeeded(agent);

            Team team = agent.Team;
            if (team == null) return ClearIfNeeded(agent);

            Agent opponent = agent.ImmediateEnemy;
            if (opponent == null || !opponent.IsActive()) opponent = agent.GetTargetAgent();

            bool hasOpponent = opponent != null && opponent.IsActive() && opponent.IsHuman;

            float hesitation = 1f;
            float aggression = 1f;
            float guard = 1f;
            float counter = 1f;
            float sideStep = 1f;

            if (TwaSettings.EnableCombatHesitation)
            {
                ApplyHesitation(mission, agent, team, hasOpponent ? opponent : null,
                                ref hesitation, ref aggression);
            }

            if (TwaSettings.EnableOpponentReading && hasOpponent)
            {
                ApplyOpponentReading(agent, opponent, ref aggression, ref guard, ref counter, ref sideStep);
            }

            // FEATURE 25: composure. A man who has been knocked about presses less and covers
            // more — not because he is afraid, which is what feature 9 above models, but because
            // he is off balance and knows it.
            //
            // Applied HERE, inside the one controller that owns the intent group, rather than as
            // a second writer. Two controllers writing the same tuning group is the defect this
            // mod's architecture rules exist to prevent, and posture is a modifier on an existing
            // disposition rather than a disposition of its own.
            if (TwaSettings.EnableComposure)
            {
                ApplyComposure(agent, ref aggression, ref guard);
            }

            // FEATURE 13 comes last so it can override the fear terms above: a spearman who
            // walks backwards away from a charge dies, and a spearman who walks FORWARD into
            // one dies too. The answer is to plant himself, which is also the state the engine
            // requires before it will brace him.
            if (TwaSettings.EnableAntiCavalrySpear && hasOpponent)
            {
                ApplyAntiCavalryStance(agent, opponent, ref hesitation, ref aggression, ref guard);
            }

            bool wantsNeutral = Near(hesitation, 1f) && Near(aggression, 1f)
                             && Near(guard, 1f) && Near(counter, 1f) && Near(sideStep, 1f);
            if (wantsNeutral) return ClearIfNeeded(agent);

            if (AgentTuningStore.IntentMatches(agent.Index, hesitation, aggression, guard, counter, sideStep))
            {
                return false;
            }

            AgentTuningStore.SetIntent(agent.Index, hesitation, aggression, guard, counter, sideStep);
            agent.UpdateAgentProperties(); // stat model runs, then our postfix applies the bias
            return true;
        }

        /// <summary>
        /// The distance at which THIS man counts as committed: whichever is greater of the
        /// configured baseline and his own weapon's reach plus a small margin. A spearman
        /// fighting at the length of his spear is as committed as a swordsman nose to nose.
        /// </summary>
        private static float CommittedRangeOf(Agent agent)
        {
            float baseline = TwaSettings.CommittedContactDistance;

            MissionWeapon wielded = agent.WieldedWeapon;
            if (wielded.IsEmpty) return baseline;

            WeaponComponentData usage = wielded.CurrentUsageItem;
            if (usage == null || !usage.IsMeleeWeapon) return baseline;

            // GetRealWeaponLength() is in METRES already — see the note in WeaponChoiceController.
            float reach = usage.GetRealWeaponLength() + TwaSettings.CommittedReachMargin;
            return reach > baseline ? reach : baseline;
        }

        // ------------------------------------------------------------------ feature 9
        private void ApplyHesitation(Mission mission, Agent agent, Team team, Agent opponent,
                                     ref float hesitation, ref float aggression)
        {
            // Already locked in a fight at arm's length? Then the decision to close was made
            // and hesitating now just means dying with your guard up. Fear applies at the EDGE.
            //
            // "Arm's length" has to be measured in HIS arm, not a fixed 2.6 m. Feature 4 keeps a
            // spearman deliberately standing further out than a swordsman — that is the whole
            // point of it — so a fixed threshold meant pikemen and spearmen never counted as
            // committed and hesitated permanently, exactly the troops whose job is to stand.
            if (opponent != null)
            {
                float gap = agent.Position.AsVec2.Distance(opponent.Position.AsVec2);
                if (gap <= CommittedRangeOf(agent)) return;
            }

            // 0 = this man is about to break, 1 = steady.
            float steadiness = Steadiness(mission, agent, team);

            // The surging minority fights as if unafraid. Everyone else hovers. This is what
            // produces a line that ripples instead of one that either charges or freezes.
            if (IsSurging(agent, mission.CurrentTime, steadiness))
            {
                _surging++;
                return;
            }

            float fear = 1f - steadiness;
            if (fear <= 0.02f) return;

            hesitation *= Lerp(1f, TwaSettings.MaxHesitationFactor, fear);
            aggression *= Lerp(1f, TwaSettings.MinAggressionFactor, fear);
            _hesitating++;
        }

        /// <summary>
        /// FEATURE 25 — a man off balance presses less and covers more.
        ///
        /// Deliberately gentle, and the floor is deliberately high. This mod has twice made
        /// combat too passive in a single night, both times by stacking one caution term on top
        /// of another without noticing; composure is a third such term and it is applied on top
        /// of feature 9's fear and feature 10's opponent reading. A man off balance is cautious,
        /// not paralysed.
        ///
        /// Nothing happens above the threshold, so a fresh line fights exactly as it did before
        /// this feature existed — which also makes the feature easy to attribute when something
        /// looks wrong.
        /// </summary>
        private static void ApplyComposure(Agent agent, ref float aggression, ref float guard)
        {
            float threshold = TwaSettings.ComposureThreshold;
            if (threshold <= 0f) return;

            float posture = PostureStore.FractionOf(agent.Index, PostureStore.Now);
            if (posture >= threshold) return;

            // 0 at the threshold, 1 at no composure left.
            float shaken = 1f - (posture / threshold);

            aggression *= Lerp(1f, TwaSettings.ComposureAggressionFloor, shaken);
            guard      *= Lerp(1f, TwaSettings.ComposureGuardCeiling, shaken);
        }

        /// <summary>
        /// How willing this man is to walk into reach, 0..1. Morale is the trunk of it; tier,
        /// local odds and exhaustion bend it.
        /// </summary>
        private float Steadiness(Mission mission, Agent agent, Team team)
        {
            float steadiness = 0.5f;

            // The engine's own morale, normalised against this agent's own starting morale so
            // the scale is right whatever the difficulty settings or other mods have done.
            CommonAIComponent ai = agent.CommonAIComponent;
            if (ai != null)
            {
                float reference = ai.InitialMorale > 1f ? ai.InitialMorale : 100f;
                steadiness = Clamp(ai.Morale / reference, 0f, 1f);

                // A man already running is not hesitating; he has made his decision.
                if (ai.IsPanicked || ai.IsRetreating) return 1f;
            }

            // Veterans have been here before. This is the single biggest divider historically:
            // trained men closed, levies stood off and threw things.
            float tier = TroopTier.SkillFactorOf(agent);
            steadiness = steadiness * 0.65f + tier * 0.35f;

            // Local odds. Being outnumbered where you actually stand is far more frightening
            // than a bad ratio somewhere across the field.
            Vec2 pos = agent.Position.AsVec2;
            int allies = mission.GetNearbyAllyAgentsCount(pos, LocalOddsRadius, team) - 1;

            _scratch.Clear();
            mission.GetNearbyEnemyAgents(pos, LocalOddsRadius, team, _scratch);
            int enemies = CountLiveHumans(_scratch);

            if (enemies > 0)
            {
                float odds = (allies + 1f) / (enemies + 1f);
                steadiness *= Clamp(0.55f + odds * 0.30f, 0.55f, 1.25f);
            }

            // Exhausted men hang back. Feature 5 already tracks this.
            if (TwaSettings.EnableCombatFatigue)
            {
                float stamina = FatigueStore.GetStamina(agent.Index, FatigueStore.Now);
                steadiness *= Clamp(0.60f + (stamina / 100f) * 0.40f, 0.60f, 1f);
            }

            return Clamp(steadiness, 0f, 1f);
        }

        /// <summary>
        /// True when this man is in the currently-committed minority.
        ///
        /// Deterministic on purpose: a hash of the agent index mixed with a time bucket, so the
        /// committed set rotates every <see cref="SurgePeriod"/> seconds without any stored
        /// state, without allocating, and without making the battle unreproducible. Steadier
        /// men surge more often, which is what makes veteran units look aggressive and levies
        /// look reluctant with the same code path.
        /// </summary>
        private static bool IsSurging(Agent agent, float missionTime, float steadiness)
        {
            float share = Clamp(TwaSettings.SurgeShare * (0.5f + steadiness), 0f, 1f);
            if (share <= 0f) return false;
            if (share >= 1f) return true;

            int bucket = (int)(missionTime / SurgePeriod);

            // Cheap integer avalanche (Knuth's multiplicative hash on a mixed key). The point is
            // only that neighbouring agent indices land in unrelated buckets, so the surging men
            // are scattered along the line instead of arriving as one contiguous block.
            unchecked
            {
                uint h = (uint)(agent.Index * 73856093) ^ (uint)(bucket * 19349663);
                h ^= h >> 13;
                h *= 2654435761u;
                h ^= h >> 16;

                return (h & 0xFFFF) < (uint)(share * 65535f);
            }
        }

        // ------------------------------------------------------------------ feature 10
        private void ApplyOpponentReading(Agent agent, Agent opponent,
                                          ref float aggression, ref float guard, ref float counter,
                                          ref float sideStep)
        {
            MissionWeapon theirs = opponent.WieldedWeapon;
            if (theirs.IsEmpty) return;

            WeaponComponentData usage = theirs.CurrentUsageItem;
            if (usage == null || !usage.IsMeleeWeapon) return;

            bool touched = false;

            if (usage.IsPolearm)
            {
                // Against a point you do not trade — you cover, let the thrust come, and go in
                // behind it. Raising the counter readiness is what makes the engine's chamber
                // and riposte logic actually fire against spearmen.
                guard *= TwaSettings.VersusSpearGuard;
                counter *= TwaSettings.VersusSpearCounter;
                touched = true;
            }

            if (opponent.HasShieldCached && IsFacing(opponent, agent.Position.AsVec2))
            {
                // Hitting a shield that is pointed at you accomplishes nothing. Stop swinging
                // into it and work round the edge instead.
                //
                // The side-step has to be raised HERE rather than left to the spacing
                // controller. Features 4 and 14 deliberately suppress the anti-blob side-step
                // once a man is settled in a duel (circling is what makes a melee look like a
                // whirlpool), which is precisely the state this branch fires in — so the "walk
                // around the shield" half of this play never happened at all. This is a
                // different intent from anti-blob circling: it is aimed at one specific shield,
                // and it is the only reason lowering the aggression is not simply passivity.
                aggression *= TwaSettings.VersusShieldAggression;
                sideStep *= TwaSettings.VersusShieldSideStep;
                touched = true;
            }
            else if (usage.IsTwoHanded && !opponent.HasShieldCached)
            {
                // A two-hander with no shield is dangerous but wide open between swings.
                aggression *= TwaSettings.VersusTwoHanderAggression;
                counter *= TwaSettings.VersusTwoHanderCounter;
                touched = true;
            }

            if (touched) _reading++;
        }

        // ------------------------------------------------------------------ feature 13
        /// <summary>
        /// A man with a polearm facing a horse. Everything here serves one end: leave him
        /// standing still with the point out, because that is both the historically correct
        /// answer to a charge and the state the engine requires before it will brace him.
        ///
        /// HONEST LIMIT: the brace itself cannot be commanded. `Agent.CanPerformBrace()` is
        /// read-only and the flag behind it is engine-private; there is no `Brace()` to call.
        /// What this does is stop the mod from PREVENTING a brace (see also the spear-keeping
        /// rule in WeaponChoiceController) and hold the man in the posture that allows one.
        /// Whether the engine then braces him is the engine's business.
        /// </summary>
        private void ApplyAntiCavalryStance(Agent agent, Agent opponent,
                                            ref float hesitation, ref float aggression, ref float guard)
        {
            if (!opponent.HasMount) return;
            if (!agent.HasSpearCached) return;
            if (agent.HasMount) return;   // rider against rider is a different problem entirely

            MissionWeapon wielded = agent.WieldedWeapon;
            if (wielded.IsEmpty) return;

            WeaponComponentData usage = wielded.CurrentUsageItem;
            if (usage == null || !usage.IsPolearm) return; // spear in the pack does not help him

            // Planted. This is an ASSIGNMENT, not a multiply: whatever fear said a moment ago,
            // the man with the spear against the horse stands still. Standing still is the
            // whole technique.
            hesitation = TwaSettings.BraceStandFirmFactor;

            // Do not chase the rider with swings; hold the point and let him come onto it.
            aggression *= TwaSettings.BraceAggressionFactor;
            guard *= TwaSettings.BraceGuardFactor;

            _bracing++;
        }

        // ------------------------------------------------------------------ helpers
        private static bool ClearIfNeeded(Agent agent)
        {
            if (!AgentTuningStore.IsIntentSet(agent.Index)) return false;

            AgentTuningStore.ClearIntent(agent.Index);
            if (agent.IsActive()) agent.UpdateAgentProperties();
            return true;
        }

        /// <summary>True when <paramref name="candidate"/> is looking roughly towards a point.</summary>
        private static bool IsFacing(Agent candidate, Vec2 towards)
        {
            Vec2 delta = towards - candidate.Position.AsVec2;
            if (delta.LengthSquared < 0.01f) return true;

            Vec2 look = candidate.LookFrame.rotation.f.AsVec2;
            if (look.LengthSquared < 0.0001f) return false;

            return Vec2.DotProduct(look.Normalized(), delta.Normalized()) > 0.2f;
        }

        private static int CountLiveHumans(MBList<Agent> agents)
        {
            int n = 0;
            for (int i = 0; i < agents.Count; i++)
            {
                Agent a = agents[i];
                if (a != null && a.IsHuman && a.IsActive()) n++;
            }
            return n;
        }

        private static bool Near(float a, float b)
        {
            float d = a - b;
            return d < 0.02f && d > -0.02f;
        }

        private static float Lerp(float a, float b, float t)
        {
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;
            return a + (b - a) * t;
        }

        private static float Clamp(float v, float min, float max)
        {
            return v < min ? min : (v > max ? max : v);
        }
    }
}
