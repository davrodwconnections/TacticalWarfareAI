using System.Collections.Generic;
using TacticalWarfareAI.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Combat
{
    /// <summary>
    /// FEATURE 14 — the melee stops being a ball.
    ///
    /// THE PROBLEM. When the native tactic issues a charge it releases every man from his slot
    /// in the formation. From that moment each one runs at whatever enemy is nearest, both
    /// lines collapse towards the middle, and what should be a fight becomes a rugby scrum with
    /// eight men crowding one and nobody able to swing.
    ///
    /// THE MODEL. Ten men fighting do not form a ball. Each one picks somebody and squares up,
    /// and what you get is ten separate fights spread across the ground — occasionally two on
    /// one where somebody is losing. Chaotic, but with coherent distance between the pairs.
    /// That is what this reproduces:
    ///
    ///   * Every man in contact CLAIMS one opponent and keeps him. He does not re-shop for a
    ///     better target every tenth of a second, which is half of what produces the swirl.
    ///   * An enemy can only be claimed by <see cref="TwaSettings.MaxClaimantsPerEnemy"/> men.
    ///     The third man to arrive does not pile on.
    ///   * He prefers whoever is in FRONT of him. Running twelve metres sideways past two
    ///     other fights to reach a "better" target is the other half of the swirl.
    ///   * A man who finds nobody free HOLDS HIS PLACE in the formation instead of pushing
    ///     into someone else's fight. This is the part that actually stops the ball forming:
    ///     the men without an opponent stay in the line and wait for a gap.
    ///
    /// STATE WE SET ON THE ENGINE, AND MUST GIVE BACK. Two things, both of which leak into
    /// other systems if left set:
    ///   * SetAutomaticTargetSelection(false) — the engine then stops picking a replacement
    ///     when the target dies, so every claimant is swept EVERY pass, not on the round-robin.
    ///   * SetDetachableFromFormation(false) — a man left like this would never leave his slot
    ///     again for the rest of the mission.
    /// Both are restored in <see cref="Release"/>, in <see cref="SweepManaged"/> and in
    /// <see cref="ReleaseAll"/>. That triple is not redundancy; it is the three ways an agent
    /// can leave our control (chosen, died, mission ended).
    ///
    /// DIVISION OF LABOUR. <see cref="Targeting.TargetPriorityController"/> (feature 3) steers
    /// ranged and mounted melee and explicitly releases foot infantry. This one takes only foot
    /// melee. Neither ever manages an agent the other holds.
    /// </summary>
    internal sealed class EngagementController
    {
        /// <summary>Hard cap on simultaneously managed men, bounding the per-pass sweep.</summary>
        private const int MaxManagedAgents = 260;

        /// <summary>Claim counts by enemy Agent.Index. Rebuilt as claims come and go.</summary>
        private readonly Dictionary<int, int> _claims = new Dictionary<int, int>(256);

        /// <summary>Who each managed man is fighting, by his own Agent.Index.</summary>
        private readonly Dictionary<int, Agent> _opponentOf = new Dictionary<int, Agent>(256);

        /// <summary>Men whose engine state we have altered and must give back.</summary>
        private readonly List<Agent> _managed = new List<Agent>(MaxManagedAgents);
        private readonly HashSet<int> _managedIndices = new HashSet<int>();

        /// <summary>Men currently held in the line for want of a free opponent.</summary>
        private readonly HashSet<int> _waiting = new HashSet<int>();

        private readonly MBList<Agent> _scratch = new MBList<Agent>();

        private int _duels;
        private int _held;
        private int _piledOnBlocked;

        public int ManagedCount { get { return _managed.Count; } }

        public void Reset()
        {
            _claims.Clear();
            _opponentOf.Clear();
            _managed.Clear();
            _managedIndices.Clear();
            _waiting.Clear();
            _scratch.Clear();
            _duels = 0;
            _held = 0;
            _piledOnBlocked = 0;
        }

        public void TakeCounters(out int duels, out int held, out int blocked)
        {
            duels = _duels;
            held = _held;
            blocked = _piledOnBlocked;
            _duels = 0;
            _held = 0;
            _piledOnBlocked = 0;
        }

        /// <summary>
        /// FEATURE 4 asks this before boosting a man's side-stepping. A man settled into a duel
        /// should face his opponent, not circle him: circling is a large part of what makes a
        /// melee look like a whirlpool, and the anti-blob bias was feeding it.
        /// </summary>
        public bool IsInSettledDuel(int agentIndex)
        {
            return _opponentOf.ContainsKey(agentIndex);
        }

        // ------------------------------------------------------------------ per-pass sweep
        /// <summary>
        /// Runs once per pass over every managed man and hands him back the moment he, or his
        /// opponent, stops being valid. Not on the round-robin cursor: with automatic target
        /// selection off, a man whose opponent died would otherwise stand there swinging at a
        /// corpse until his turn came round again.
        /// </summary>
        public void SweepManaged()
        {
            for (int i = _managed.Count - 1; i >= 0; i--)
            {
                Agent a = _managed[i];

                if (a == null || !a.IsActive())
                {
                    DropAt(i, a, false);
                    continue;
                }

                Agent opponent;
                if (!_opponentOf.TryGetValue(a.Index, out opponent))
                {
                    // Waiting in the line rather than duelling: keep him only while he is still
                    // in a fight at all, otherwise give him back to the engine.
                    if (!_waiting.Contains(a.Index)) DropAt(i, a, true);
                    continue;
                }

                if (opponent == null || !opponent.IsActive())
                {
                    DropAt(i, a, true);
                    continue;
                }

                // Drifted apart — the fight moved. Let him re-choose next time he is examined.
                float apart = a.Position.AsVec2.Distance(opponent.Position.AsVec2);
                if (apart > TwaSettings.DuelBreakDistance) DropAt(i, a, true);
            }
        }

        /// <summary>Hands every man back to the engine. Mission end / behaviour removal.</summary>
        public void ReleaseAll()
        {
            for (int i = 0; i < _managed.Count; i++)
            {
                Restore(_managed[i]);
            }

            _managed.Clear();
            _managedIndices.Clear();
            _opponentOf.Clear();
            _claims.Clear();
            _waiting.Clear();
        }

        public void OnAgentRemoved(Agent agent)
        {
            if (agent == null) return;

            ReleaseClaimOf(agent.Index);
            _waiting.Remove(agent.Index);

            if (!_managedIndices.Remove(agent.Index)) return;

            for (int i = 0; i < _managed.Count; i++)
            {
                if (!ReferenceEquals(_managed[i], agent)) continue;
                SwapRemove(i);
                return;
            }
        }

        // ------------------------------------------------------------------ per-agent work
        /// <returns>true when this pass changed what the man is doing.</returns>
        public bool Evaluate(Mission mission, Agent agent)
        {
            // Foot melee only. Riders belong to the cavalry cycle, archers to fire discipline,
            // and feature 3 already steers both of those.
            if (agent.HasMount) return ReleaseIfNeeded(agent);
            if (IsWieldingRanged(agent)) return ReleaseIfNeeded(agent);

            Team team = agent.Team;
            if (team == null) return ReleaseIfNeeded(agent);

            // Not in a fight yet: this is about how a melee resolves, not about the approach.
            Agent immediate = agent.ImmediateEnemy;
            bool inContact = immediate != null && immediate.IsActive();

            Vec2 pos = agent.Position.AsVec2;

            // The settled-duel check comes FIRST, before the broad-phase query. Most men in a
            // melee are already paired off and this returns immediately for all of them, so
            // running the native spatial query above it meant paying for a search whose result
            // was thrown away — on the majority of agents, every pass.
            // Stability IS the feature: a man who re-picks every pass is a man who circles.
            Agent current;
            if (_opponentOf.TryGetValue(agent.Index, out current))
            {
                if (current != null && current.IsActive() &&
                    pos.Distance(current.Position.AsVec2) <= TwaSettings.DuelBreakDistance)
                {
                    return false;
                }

                ReleaseClaimOf(agent.Index);
            }

            _scratch.Clear();
            mission.GetNearbyEnemyAgents(pos, TwaSettings.EngagementRadius, team, _scratch);
            if (_scratch.Count == 0) return ReleaseIfNeeded(agent);

            if (!inContact && !HasAnyoneClose(pos)) return ReleaseIfNeeded(agent);

            Agent chosen = ChooseOpponent(agent, pos);

            if (chosen != null)
            {
                Claim(agent, chosen);
                return true;
            }

            // Everyone in reach already has as many men on them as a fight can hold. Hold the
            // line and wait for a gap instead of making it a ball.
            return HoldInLine(agent);
        }

        // ------------------------------------------------------------------ choosing
        /// <summary>
        /// Picks the best FREE opponent. "Best" is mostly "in front of me and close": the
        /// point is to stop men crossing the field past other people's fights.
        /// </summary>
        private Agent ChooseOpponent(Agent agent, Vec2 pos)
        {
            Vec2 look = agent.LookFrame.rotation.f.AsVec2;
            bool hasFacing = look.LengthSquared > 0.0001f;
            if (hasFacing) look = look.Normalized();

            Agent best = null;
            float bestScore = float.MinValue;
            bool anyWereFull = false;

            for (int i = 0; i < _scratch.Count; i++)
            {
                Agent candidate = _scratch[i];
                if (candidate == null || !candidate.IsActive() || !candidate.IsHuman) continue;

                int claimed;
                _claims.TryGetValue(candidate.Index, out claimed);
                if (claimed >= TwaSettings.MaxClaimantsPerEnemy)
                {
                    anyWereFull = true;
                    continue;
                }

                Vec2 delta = candidate.Position.AsVec2 - pos;
                float distance = delta.Length;
                if (distance < 0.01f) continue;

                float score = -distance * TwaSettings.EngagementDistanceWeight;

                if (hasFacing)
                {
                    // Straight ahead scores best; behind him scores worst. This is what keeps
                    // a man fighting his own frontage instead of wandering down the line.
                    float ahead = Vec2.DotProduct(look, delta * (1f / distance));
                    score += ahead * TwaSettings.EngagementFrontalWeight;
                }

                // A man nobody is on yet is worth more than one who already has company: it
                // spreads the fight out into pairs instead of clumping it into knots.
                if (claimed == 0) score += TwaSettings.UnclaimedBonus;

                if (score > bestScore)
                {
                    bestScore = score;
                    best = candidate;
                }
            }

            if (best == null && anyWereFull) _piledOnBlocked++;
            return best;
        }

        private bool HasAnyoneClose(Vec2 pos)
        {
            float contact = TwaSettings.EngagementContactDistance;
            float contactSq = contact * contact;

            for (int i = 0; i < _scratch.Count; i++)
            {
                Agent a = _scratch[i];
                if (a == null || !a.IsActive()) continue;
                if (pos.DistanceSquared(a.Position.AsVec2) <= contactSq) return true;
            }

            return false;
        }

        // ------------------------------------------------------------------ claiming
        private void Claim(Agent agent, Agent opponent)
        {
            if (!Manage(agent)) return;

            _waiting.Remove(agent.Index);
            agent.SetDetachableFromFormation(true);   // he has a fight; let him go to it

            _opponentOf[agent.Index] = opponent;

            int count;
            _claims.TryGetValue(opponent.Index, out count);
            _claims[opponent.Index] = count + 1;

            agent.SetAutomaticTargetSelection(false);
            agent.SetTargetAgent(opponent);
            _duels++;
        }

        /// <summary>
        /// No free opponent. Pin him to his slot so he stops shouldering into a fight that is
        /// already full — this is the single behaviour that prevents the ball.
        /// </summary>
        private bool HoldInLine(Agent agent)
        {
            if (!TwaSettings.HoldLineWhenUnmatched) return ReleaseIfNeeded(agent);
            if (agent.Formation == null) return ReleaseIfNeeded(agent);
            if (_waiting.Contains(agent.Index)) return false;   // already holding

            if (!Manage(agent)) return false;

            _waiting.Add(agent.Index);

            // A man arriving here may have been DUELLING a moment ago, in which case automatic
            // target selection is still switched off and pointing at an opponent he has just
            // given up. Left like that he would stand in the line locked onto someone else's
            // fight, and — because the engine no longer re-targets him — never pick anybody
            // again. Waiting is the engine's business; only the detach pin is ours.
            agent.SetAutomaticTargetSelection(true);

            agent.SetDetachableFromFormation(false);
            _held++;
            return true;
        }

        private bool Manage(Agent agent)
        {
            if (_managedIndices.Contains(agent.Index)) return true;
            if (_managed.Count >= MaxManagedAgents) return false;   // budget spent

            _managed.Add(agent);
            _managedIndices.Add(agent.Index);
            return true;
        }

        // ------------------------------------------------------------------ releasing
        private bool ReleaseIfNeeded(Agent agent)
        {
            if (!_managedIndices.Contains(agent.Index)) return false;

            Release(agent);
            return true;
        }

        private void Release(Agent agent)
        {
            ReleaseClaimOf(agent.Index);
            _waiting.Remove(agent.Index);
            _managedIndices.Remove(agent.Index);

            Restore(agent);

            for (int i = 0; i < _managed.Count; i++)
            {
                if (!ReferenceEquals(_managed[i], agent)) continue;
                SwapRemove(i);
                return;
            }
        }

        /// <summary>Gives the engine back both things we took. Safe on a dead agent.</summary>
        private static void Restore(Agent agent)
        {
            if (agent == null || !agent.IsActive()) return;

            agent.SetAutomaticTargetSelection(true);
            agent.SetDetachableFromFormation(true);
        }

        private void DropAt(int index, Agent agent, bool restore)
        {
            if (agent != null)
            {
                ReleaseClaimOf(agent.Index);
                _waiting.Remove(agent.Index);
                _managedIndices.Remove(agent.Index);
                if (restore) Restore(agent);
            }

            SwapRemove(index);
        }

        /// <summary>Drops this man's hold on his opponent, so somebody else may take the slot.</summary>
        private void ReleaseClaimOf(int agentIndex)
        {
            Agent opponent;
            if (!_opponentOf.TryGetValue(agentIndex, out opponent)) return;

            _opponentOf.Remove(agentIndex);
            if (opponent == null) return;

            int count;
            if (!_claims.TryGetValue(opponent.Index, out count)) return;

            if (count <= 1) _claims.Remove(opponent.Index);
            else _claims[opponent.Index] = count - 1;
        }

        private void SwapRemove(int index)
        {
            int last = _managed.Count - 1;
            _managed[index] = _managed[last];
            _managed.RemoveAt(last);
        }

        private static bool IsWieldingRanged(Agent agent)
        {
            MissionWeapon w = agent.WieldedWeapon;
            if (w.IsEmpty) return false;

            var usage = w.CurrentUsageItem;
            return usage != null && usage.IsRangedWeapon;
        }
    }
}
