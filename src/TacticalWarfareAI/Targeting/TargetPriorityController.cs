using System.Collections.Generic;
using TacticalWarfareAI.Core;
using TacticalWarfareAI.Tactics;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Targeting
{
    /// <summary>
    /// FEATURE 3 — target prioritisation.
    ///
    /// HOOKED API (no Harmony patch needed here; these are public engine entry points)
    ///   Agent.SetAutomaticTargetSelection(bool)  - hands target choice from the engine to us
    ///   Agent.SetTargetAgent(Agent)              - forces the choice
    ///   Agent.GetTargetAgent()                   - reads what the engine currently wants
    ///   Mission.GetNearbyEnemyAgents(...)        - native broad-phase spatial query
    ///
    /// Rules:
    ///   Cavalry  - ride down archers, refuse to impale themselves on braced spears or on a
    ///              formation that is currently in shield wall / square / circle.
    ///   Archers  - stop feeding arrows to a shield facing them; prefer unshielded infantry,
    ///              enemy skirmishers, and riders coming at the line.
    ///
    /// SAFETY: turning automatic target selection off is what makes the override stick, but it
    /// also means the engine will NOT pick a replacement when the target dies. Every managed
    /// agent is therefore swept on EVERY pass (not on the round-robin cursor), so the longest
    /// an agent can sit on a dead target is one <see cref="TwaSettings.AgentPassInterval"/>.
    /// The managed set is also capped, so worst-case sweep cost is bounded.
    /// </summary>
    internal sealed class TargetPriorityController
    {
        /// <summary>Hard cap on simultaneously hand-steered agents (bounds the per-pass sweep).</summary>
        private const int MaxManagedAgents = 220;

        /// <summary>A new candidate must beat the current target by this much before we switch.</summary>
        private const float SwitchHysteresis = 25f;

        private readonly List<Agent> _managed = new List<Agent>(MaxManagedAgents);
        private readonly HashSet<int> _managedIndices = new HashSet<int>();
        private readonly MBList<Agent> _scratch = new MBList<Agent>();

        public int ManagedCount { get { return _managed.Count; } }

        // ------------------------------------------------------------------ per-pass sweep
        /// <summary>
        /// Runs once per pass over every hand-steered agent and hands control back to the
        /// engine the moment the agent, or its target, stops being valid.
        /// </summary>
        public void SweepManaged()
        {
            float now = FatigueStore.Now;

            for (int i = _managed.Count - 1; i >= 0; i--)
            {
                Agent a = _managed[i];
                bool alive = a != null && a.IsActive();
                Agent target = alive ? a.GetTargetAgent() : null;

                if (alive && target != null && target.IsActive())
                {
                    // A LIVE TARGET IS NOT THE SAME AS A SHOOTABLE ONE. This used to release only
                    // on death, and that left archers frozen: the scorer happily picks a rider
                    // 100 m away over a shielded man at 15 m, automatic target selection goes
                    // off, and if that rider cannot actually be hit the archer never fires and
                    // never re-picks — he just shuffles looking for an angle he will never get.
                    // Reported from a real battle as "the archers don't shoot, they walk around
                    // like they've gone mad", and the engine had the answer all along: it
                    // already tracks FriendInWay and CantShootInThatDir for us, for free.
                    //
                    // So we propose, the engine vetoes, and we hand the man back. The cooldown
                    // is what stops the next pass immediately re-forcing the same bad target and
                    // turning this into a flip-flop.
                    if (!IsWieldingRanged(a) || Shootable(a)) continue;

                    _blockedUntil[a.Index] = now + VetoCooldownSeconds;
                }

                if (alive) a.SetAutomaticTargetSelection(true);
                if (a != null) _managedIndices.Remove(a.Index);
                SwapRemove(i);
            }
        }

        /// <summary>How long a vetoed archer is left to the engine before we may steer him again.</summary>
        private const float VetoCooldownSeconds = 4f;

        private readonly Dictionary<int, float> _blockedUntil = new Dictionary<int, float>();

        /// <summary>
        /// The engine's own verdict on whether this agent can hit what it is aiming at. It is
        /// computed by the agent AI anyway, so reading it costs nothing; raycasting ourselves
        /// would cost a great deal and be less accurate.
        ///
        /// NotChecked counts as shootable on purpose: it means the AI has not looked yet, and
        /// treating "unknown" as "cannot shoot" would release every archer the instant we
        /// steered him, which is the opposite failure.
        /// </summary>
        private static bool Shootable(Agent a)
        {
            AITargetVisibilityState v = a.GetLastTargetVisibilityState();
            return v == AITargetVisibilityState.TargetIsClear
                || v == AITargetVisibilityState.NotChecked;
        }

        /// <summary>Hands every agent back to the engine. Call on mission end / behaviour removal.</summary>
        public void ReleaseAll()
        {
            for (int i = 0; i < _managed.Count; i++)
            {
                Agent a = _managed[i];
                if (a != null && a.IsActive()) a.SetAutomaticTargetSelection(true);
            }
            _managed.Clear();
            _managedIndices.Clear();
        }

        public void OnAgentRemoved(Agent agent)
        {
            if (agent == null) return;
            if (!_managedIndices.Remove(agent.Index)) return;
            for (int i = 0; i < _managed.Count; i++)
            {
                if (!ReferenceEquals(_managed[i], agent)) continue;
                SwapRemove(i);
                return;
            }
        }

        // ------------------------------------------------------------------ per-agent work
        /// <returns>true if this call actually overrode the engine's chosen target.</returns>
        public bool Evaluate(Mission mission, Agent agent)
        {
            bool mountedMelee = agent.HasMount && !IsWieldingRanged(agent);
            bool ranged = IsWieldingRanged(agent);

            // Recently vetoed by the engine (see SweepManaged): leave this archer to the native
            // aim solver for a few seconds. Without this the next pass re-forces the same
            // unshootable target and the man flips between the two every beat, which is worse
            // than either behaviour on its own.
            if (ranged)
            {
                float until;
                if (_blockedUntil.TryGetValue(agent.Index, out until))
                {
                    if (FatigueStore.Now < until) return false;
                    _blockedUntil.Remove(agent.Index);
                }
            }

            // Foot melee belongs to the engagement controller (feature 14), not here: forcing a
            // target on a man already in a shield wall just makes him leave the line.
            if (!mountedMelee && !ranged)
            {
                Release(agent);
                return false;
            }

            // A squadron riding clear to re-form (feature 12) must not have its riders handed
            // individual targets to chase: the man turns back towards the enemy while his
            // formation is ordered away, and the withdrawal dissolves into the very grinding
            // melee the cycle exists to escape. Feature 1's pincer already defers the same way.
            if (mountedMelee && CavalryCycleController.OwnsMovement(agent.Formation))
            {
                Release(agent);
                return false;
            }

            Vec2 from = agent.Position.AsVec2;

            float radius = TwaSettings.TargetScanRadius;
            if (ranged)
            {
                float missile = agent.MissileRangeAdjusted;
                if (missile > 5f) radius = missile;
                if (radius > 120f) radius = 120f;
            }

            _scratch.Clear();
            mission.GetNearbyEnemyAgents(from, radius, agent.Team, _scratch);
            if (_scratch.Count == 0)
            {
                Release(agent);
                return false;
            }

            Agent current = agent.GetTargetAgent();
            if (current != null && !current.IsActive()) current = null;

            // FEATURE 7b: the team's concentrated-fire target, published by the fire-discipline
            // controller. Archers get a bonus for shooting into it so a team's volleys land on
            // one formation instead of being spread thin. Melee cavalry ignore it — they are
            // busy running down whatever the pincer pointed them at.
            Formation focus = (ranged && TwaSettings.EnableFireDiscipline && TwaSettings.EnableFocusFire)
                ? Tactics.FireDisciplineController.GetFocusFormation(agent.Team)
                : null;

            Agent best = null;
            float bestScore = float.MinValue;

            for (int i = 0; i < _scratch.Count; i++)
            {
                Agent candidate = _scratch[i];
                float score = Score(candidate, from, ranged, focus);
                if (score <= bestScore) continue;
                bestScore = score;
                best = candidate;
            }

            if (best == null)
            {
                Release(agent);
                return false;
            }

            if (ReferenceEquals(best, current)) return false; // engine already agrees with us

            float currentScore = current != null ? Score(current, from, ranged, focus) : float.MinValue;
            if (bestScore <= currentScore + SwitchHysteresis) return false;

            if (!_managedIndices.Contains(agent.Index))
            {
                if (_managed.Count >= MaxManagedAgents) return false; // budget spent this frame
                _managed.Add(agent);
                _managedIndices.Add(agent.Index);
            }

            agent.SetAutomaticTargetSelection(false);
            agent.SetTargetAgent(best);
            return true;
        }

        // ------------------------------------------------------------------ scoring
        private static float Score(Agent candidate, Vec2 from, bool ranged, Formation focus)
        {
            if (candidate == null || !candidate.IsActive()) return float.MinValue;

            if (candidate.IsMount)
            {
                // Targeting the horse directly is not something the engine's aim solver is
                // documented to handle, so it is opt-in and off by default. The reliable way
                // to "shoot the cavalry" is the mounted-rider bonus further down.
                if (!ranged || !TwaSettings.AllowHorseTargets) return float.MinValue;
                float mountScore = 125f;
                Agent rider = candidate.RiderAgent;
                if (rider != null && rider.IsActive() && rider.HasShieldCached) mountScore += 30f;
                return mountScore - from.Distance(candidate.Position.AsVec2) * 0.5f;
            }

            if (!candidate.IsHuman) return float.MinValue;

            float dist = from.Distance(candidate.Position.AsVec2);
            float score = 100f;

            // FEATURE 25: press the man who is off balance.
            //
            // This is the mod's own addition and Realistic Battle Mod has no equivalent — its
            // posture system never reaches target selection at all. It is also the half of the
            // idea that makes a melee look like a fight rather than a queue: real fights end when
            // somebody is caught out of position and everyone nearby notices at once.
            if (TwaSettings.EnableComposure && TwaSettings.BrokenPostureTargetBonus > 0f)
            {
                float threshold = TwaSettings.ComposureThreshold;
                if (threshold > 0f)
                {
                    float posture = PostureStore.FractionOf(candidate.Index, PostureStore.Now);
                    if (posture < threshold)
                    {
                        score += TwaSettings.BrokenPostureTargetBonus * (1f - posture / threshold);
                    }
                }
            }

            if (ranged)
            {
                // An arrow into a shield that is pointed at you is an arrow thrown away.
                if (candidate.HasShieldCached && IsFacing(candidate, from)) score -= TwaSettings.ShieldedTargetPenalty;
                else if (!candidate.HasShieldCached) score += 30f;

                if (candidate.HasMount) score += 40f;        // break the charge before it lands
                if (candidate.IsRangedCached) score += 20f;  // counter-battery

                // FEATURE 7b: a bonus, not a command. A man in the focus formation is preferred,
                // but a rider about to trample this archer still outscores it — the concentration
                // must not override self-preservation.
                if (focus != null && ReferenceEquals(candidate.Formation, focus)) score += TwaSettings.FocusFireBonus;

                score -= dist * 0.5f;
            }
            else
            {
                // Mounted melee.
                if (candidate.IsRangedCached) score += 60f;  // this is what cavalry is for
                if (candidate.HasSpearCached) score -= 80f;  // do not ride onto the point
                if (candidate.HasShieldCached) score -= 15f;

                Formation cf = candidate.Formation;
                if (cf != null)
                {
                    ArrangementOrder.ArrangementOrderEnum arr = cf.ArrangementOrder.OrderEnum;
                    if (arr == ArrangementOrder.ArrangementOrderEnum.ShieldWall ||
                        arr == ArrangementOrder.ArrangementOrderEnum.Square ||
                        arr == ArrangementOrder.ArrangementOrderEnum.Circle)
                    {
                        score -= 50f;
                    }
                }

                score -= dist * 0.6f;
            }

            return score;
        }

        /// <summary>True when <paramref name="candidate"/> is looking roughly towards <paramref name="from"/>.</summary>
        private static bool IsFacing(Agent candidate, Vec2 from)
        {
            Vec2 toObserver = from - candidate.Position.AsVec2;
            if (toObserver.LengthSquared < 0.01f) return true;

            Vec2 look = candidate.LookFrame.rotation.f.AsVec2;
            if (look.LengthSquared < 0.0001f) return false;

            return Vec2.DotProduct(look.Normalized(), toObserver.Normalized()) > 0.2f;
        }

        private static bool IsWieldingRanged(Agent agent)
        {
            MissionWeapon w = agent.WieldedWeapon;
            if (w.IsEmpty) return false;
            var usage = w.CurrentUsageItem;
            return usage != null && usage.IsRangedWeapon;
        }

        // ------------------------------------------------------------------ bookkeeping
        private void Release(Agent agent)
        {
            if (!_managedIndices.Remove(agent.Index)) return;

            if (agent.IsActive()) agent.SetAutomaticTargetSelection(true);

            for (int i = 0; i < _managed.Count; i++)
            {
                if (!ReferenceEquals(_managed[i], agent)) continue;
                SwapRemove(i);
                return;
            }
        }

        private void SwapRemove(int index)
        {
            int last = _managed.Count - 1;
            _managed[index] = _managed[last];
            _managed.RemoveAt(last);
        }
    }
}
