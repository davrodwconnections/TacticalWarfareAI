using TacticalWarfareAI.Core;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Weapons
{
    /// <summary>
    /// FEATURE 8 — the right weapon for the moment.
    ///
    /// Soldiers carried a sidearm for one reason: a spear is the best weapon on the field right
    /// up until the enemy is inside the point, at which moment it is a stick. Vanilla bots pick
    /// a weapon largely on spawn and then keep swinging it, so spearmen get walked down and
    /// killed holding a weapon they cannot use. This restores the historical answer — drop the
    /// shaft, draw the sword — and its converse: while there is still distance, and especially
    /// while standing in a braced line, the point stays out.
    ///
    /// TWO MECHANISMS, deliberately layered:
    ///   * THE NUDGE (always on) — writes AiWeaponFavorMultiplier* biases into
    ///     <see cref="AgentTuningStore"/>, which the stat postfix applies. This is the engine's
    ///     own weapon-preference input, so the AI still makes the final call and nothing
    ///     interrupts an animation. Its weakness is that we cannot prove from the outside how
    ///     hard the engine weighs it.
    ///   * THE ORDER (opt-in, <see cref="TwaSettings.AssertiveWeaponSwitch"/>) — calls
    ///     Agent.TryToWieldWeaponInSlot directly, which is what the game itself uses, so the
    ///     switch definitely happens. Off by default because forcing a wield mid-swing is
    ///     exactly the kind of thing that looks wrong on screen; per-agent cooldown either way.
    ///
    /// COST: one distance check and at most one equipment scan (4 slots) per evaluated agent,
    /// inside the existing per-pass agent budget. The equipment scan only runs when the agent
    /// is actually in the wrong weapon for its situation.
    /// </summary>
    internal sealed class WeaponChoiceController
    {
        /// <summary>Per-agent time (mission seconds) before another assertive switch is allowed.</summary>
        private float[] _nextSwitchAllowed = new float[512];

        /// <summary>Reused by the broad-phase enemy query so a pass allocates nothing.</summary>
        private readonly MBList<Agent> _scratch = new MBList<Agent>();

        private int _switches;
        private int _spearsHeld;

        public void Reset()
        {
            for (int i = 0; i < _nextSwitchAllowed.Length; i++) _nextSwitchAllowed[i] = 0f;
            _switches = 0;
            _spearsHeld = 0;
        }

        /// <summary>Read-and-reset counters for the heartbeat.</summary>
        public void TakeCounters(out int switches, out int spearsHeld)
        {
            switches = _switches;
            spearsHeld = _spearsHeld;
            _switches = 0;
            _spearsHeld = 0;
        }

        /// <returns>true when this agent's weapon bias changed, i.e. a stat refresh is worth spending.</returns>
        public bool Evaluate(Mission mission, Agent agent)
        {
            // Every early exit CLEARS the bias rather than just returning. A man who sheathed
            // his spear for a bow, or who walked out of the fight, would otherwise keep the
            // weapon-preference multipliers he was given while fighting — applied for the rest
            // of the battle by the stat postfix, with nothing left running that would revisit
            // them. Abandoning a bias in place is the same class of bug as abandoning a
            // borrowed engine flag.
            MissionWeapon wielded = agent.WieldedWeapon;
            if (wielded.IsEmpty) return ClearWeaponBiasIfNeeded(agent);

            WeaponComponentData usage = wielded.CurrentUsageItem;
            if (usage == null || !usage.IsMeleeWeapon) return ClearWeaponBiasIfNeeded(agent);

            Agent enemy = NearestEnemy(mission, agent);
            if (enemy == null) return ClearWeaponBiasIfNeeded(agent);

            float distance = agent.Position.AsVec2.Distance(enemy.Position.AsVec2);

            // GetRealWeaponLength() ALREADY returns metres — its body is
            //   (float)WeaponLength * 0.01f + <grip offset>
            // where WeaponLength is the centimetre value from the item XML. This used to
            // multiply by 0.01 a second time, which turned a 1.1 m sword into 0.011 and made
            // the guard below reject every weapon in the game: features 8 and 13 never ran
            // once. Do not "convert" this value.
            float reach = usage.GetRealWeaponLength();
            if (reach < 0.2f) return false;

            bool holdingPolearm = usage.IsPolearm;

            // Only the WEAPON group is touched here; the spacing and intent groups belong to
            // other controllers and must survive this write untouched.
            float polearmFavor = 1f;
            float meleeFavor = 1f;

            bool wantSidearm = false;

            // FEATURE 13. A horse is the one case where "he is inside my point" is the WRONG
            // conclusion. Against a rider the spear is the answer at every distance: it is
            // what kills the horse, and dropping it also guarantees the engine will never
            // brace this man, since bracing requires the polearm in hand. Without this check
            // the mod would actively disarm its own spearmen in front of a charge.
            //
            // The threat is looked for INDEPENDENTLY rather than read off whoever this man is
            // currently fighting. Feature 14 pairs foot soldiers off against each other, so a
            // spearman locked onto an infantryman would have reported "no cavalry here" and
            // dropped his spear at the exact moment a charge arrived — the two features would
            // have combined into the precise failure feature 13 exists to prevent.
            bool facingCavalry = TwaSettings.EnableAntiCavalrySpear &&
                                 (enemy.HasMount || IsCavalryClosing(mission, agent));

            if (holdingPolearm && facingCavalry)
            {
                float keepSpear = TwaSettings.AntiCavalryPolearmFavor;
                float refuseSword = TwaSettings.AntiCavalrySidearmFavor;

                bool needsWrite = !AgentTuningStore.WeaponMatches(agent.Index, keepSpear, refuseSword);
                if (needsWrite)
                {
                    AgentTuningStore.SetWeapon(agent.Index, keepSpear, refuseSword);
                    _spearsHeld++;

                    if (TwaSettings.VerboseLogging)
                    {
                        TwaLog.Debug("Agent " + agent.Index + " keeps the spear: cavalry at "
                                     + (int)distance + "m.");
                    }
                }

                return needsWrite;
            }

            // Past this point everything belongs to FEATURE 8. The caller now also lets us in
            // when only feature 13 is enabled, so its switch has to be honoured here rather
            // than at the call site — otherwise turning feature 8 off would leave its weapon
            // biases still being written.
            if (!TwaSettings.EnableWeaponChoice) return ClearWeaponBiasIfNeeded(agent);

            if (holdingPolearm)
            {
                // Inside this radius the head of the spear is behind the enemy: every thrust
                // misses short and there is no room to bring it back. The multiplier on reach
                // is what "inside the point" means, and it is the one number worth tuning here.
                float insideThePoint = reach * TwaSettings.PolearmMinUsefulFraction;

                if (distance <= insideThePoint)
                {
                    wantSidearm = true;
                    polearmFavor = TwaSettings.CrowdedPolearmFavor;
                    meleeFavor = TwaSettings.CrowdedSidearmFavor;
                }
                else if (IsInBracedLine(agent))
                {
                    // A braced line is the one place a spear is worth more than a sword, so
                    // lean the other way and keep the point out.
                    polearmFavor = TwaSettings.BracedPolearmFavor;
                }
            }
            else if (usage.IsTwoHanded && distance <= TwaSettings.TwoHandedCrushDistance && IsInBracedLine(agent))
            {
                // A two-hander in a shoulder-to-shoulder press cannot be swung without hitting
                // your own file. Same historical answer as the spear: go to the short weapon.
                wantSidearm = true;
                meleeFavor = TwaSettings.CrowdedSidearmFavor;
            }

            bool changed = !AgentTuningStore.WeaponMatches(agent.Index, polearmFavor, meleeFavor);
            if (changed) AgentTuningStore.SetWeapon(agent.Index, polearmFavor, meleeFavor);

            if (wantSidearm && TwaSettings.AssertiveWeaponSwitch)
            {
                TrySwitchToSidearm(agent, reach);
            }

            return changed;
        }

        /// <summary>
        /// True when a mounted enemy is close enough that this man's spear is what matters,
        /// regardless of who he happens to be duelling. Uses the engine's broad-phase query and
        /// only runs for men actually holding a polearm, so it costs nothing for the rest.
        /// </summary>
        private bool IsCavalryClosing(Mission mission, Agent agent)
        {
            Team team = agent.Team;
            if (team == null) return false;

            _scratch.Clear();
            mission.GetNearbyEnemyAgents(agent.Position.AsVec2,
                                         TwaSettings.AntiCavalryWatchRadius,
                                         team,
                                         _scratch);

            for (int i = 0; i < _scratch.Count; i++)
            {
                Agent other = _scratch[i];
                if (other != null && other.IsActive() && other.HasMount) return true;
            }

            return false;
        }

        /// <summary>
        /// Returns this man's weapon bias to neutral. Used when feature 8 is off but we were
        /// let in by feature 13: a bias written on an earlier pass must not simply be
        /// abandoned in place, or the agent keeps fighting under a rule nobody is applying.
        /// </summary>
        private static bool ClearWeaponBiasIfNeeded(Agent agent)
        {
            if (AgentTuningStore.WeaponMatches(agent.Index, 1f, 1f)) return false;

            AgentTuningStore.SetWeapon(agent.Index, 1f, 1f);
            return true;
        }

        // ------------------------------------------------------------------ the order
        /// <summary>
        /// Forces the wield when the nudge is not trusted to be enough. Only ever swaps to a
        /// SHORTER melee weapon that the agent already carries, never to a ranged weapon or a
        /// shield, and never while the agent is mid-attack.
        /// </summary>
        private void TrySwitchToSidearm(Agent agent, float currentReach)
        {
            int index = agent.Index;
            if (index < 0) return;

            EnsureCooldownCapacity(index);

            float now = FatigueStore.Now; // the mission clock the rest of the mod already shares
            if (now < _nextSwitchAllowed[index]) return;

            // Interrupting a swing in progress is the ugliest possible way for this to show up
            // on screen, so wait for the agent to be between actions.
            if (agent.AttackDirection != Agent.UsageDirection.None) return;

            EquipmentIndex best = EquipmentIndex.None;
            float bestReach = 0f;

            MissionEquipment equipment = agent.Equipment;
            for (EquipmentIndex slot = EquipmentIndex.WeaponItemBeginSlot;
                 slot < EquipmentIndex.NumPrimaryWeaponSlots;
                 slot++)
            {
                MissionWeapon candidate = equipment[slot];
                if (candidate.IsEmpty) continue;

                WeaponComponentData usage = candidate.CurrentUsageItem;
                if (usage == null || !usage.IsMeleeWeapon || usage.IsPolearm) continue;

                float reach = usage.GetRealWeaponLength();   // already metres; see Evaluate
                if (reach >= currentReach) continue;  // not actually shorter: pointless swap

                // Among the sidearms, the longest still-shorter one is the best compromise.
                if (reach > bestReach)
                {
                    bestReach = reach;
                    best = slot;
                }
            }

            if (best == EquipmentIndex.None) return; // carries no sidearm; nothing to do but fight on

            agent.TryToWieldWeaponInSlot(best, Agent.WeaponWieldActionType.WithAnimation, false);
            _nextSwitchAllowed[index] = now + TwaSettings.WeaponSwitchCooldown;
            _switches++;

            if (TwaSettings.VerboseLogging)
            {
                TwaLog.Debug("Agent " + index + " drew a sidearm (had " + (int)(currentReach * 100f) + "cm).");
            }
        }

        // ------------------------------------------------------------------ helpers
        /// <summary>
        /// True when the agent is standing in a formation that is holding a close order —
        /// shield wall, square, circle or line. Those are the arrangements where the man beside
        /// you is close enough that weapon length starts to matter more than weapon damage.
        /// </summary>
        private static bool IsInBracedLine(Agent agent)
        {
            Formation f = agent.Formation;
            if (f == null) return false;

            ArrangementOrder.ArrangementOrderEnum arr = f.ArrangementOrder.OrderEnum;
            return arr == ArrangementOrder.ArrangementOrderEnum.ShieldWall
                || arr == ArrangementOrder.ArrangementOrderEnum.Square
                || arr == ArrangementOrder.ArrangementOrderEnum.Circle
                || arr == ArrangementOrder.ArrangementOrderEnum.Line;
        }

        /// <summary>
        /// The enemy that decides which weapon this man needs. Prefers whoever he is actually
        /// fighting; falls back to the nearest body, because the threat that kills a spearman
        /// is usually the one he has not turned to face yet.
        ///
        /// The fallback goes through the engine's own broad-phase query rather than scanning
        /// Mission.Agents: at 64 agents per pass a linear scan would be 64 x N distance checks
        /// per pass, which is exactly the cost-scales-with-battle-size trap this mod exists to
        /// avoid. The scratch list is a field, so the query allocates nothing per call.
        /// </summary>
        private Agent NearestEnemy(Mission mission, Agent agent)
        {
            Agent target = agent.GetTargetAgent();
            if (target != null && target.IsActive() && target.IsHuman) return target;

            Vec2 from = agent.Position.AsVec2;

            _scratch.Clear();
            mission.GetNearbyEnemyAgents(from, TwaSettings.WeaponChoiceScanRadius, agent.Team, _scratch);

            Agent nearest = null;
            float bestSq = float.MaxValue;

            for (int i = 0; i < _scratch.Count; i++)
            {
                Agent other = _scratch[i];
                if (other == null || !other.IsActive() || !other.IsHuman) continue;

                float d = from.DistanceSquared(other.Position.AsVec2);
                if (d >= bestSq) continue;

                bestSq = d;
                nearest = other;
            }

            return nearest;
        }

        private void EnsureCooldownCapacity(int index)
        {
            if (index < _nextSwitchAllowed.Length) return;

            int newSize = _nextSwitchAllowed.Length;
            while (newSize <= index) newSize *= 2;

            var grown = new float[newSize];
            System.Array.Copy(_nextSwitchAllowed, grown, _nextSwitchAllowed.Length);
            _nextSwitchAllowed = grown;
        }
    }
}
