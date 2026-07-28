using System;
using TacticalWarfareAI.Combat;
using TacticalWarfareAI.Core;
using TacticalWarfareAI.Spacing;
using TacticalWarfareAI.Tactics;
using TacticalWarfareAI.Targeting;
using TacticalWarfareAI.Weapons;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace TacticalWarfareAI.Missions
{
    /// <summary>
    /// The scheduler. Everything agent-level (FEATURE 3 targeting, FEATURE 4 spacing) is driven
    /// from here rather than from a Harmony patch, because a MissionBehavior gives us something
    /// a patch cannot: control over HOW OFTEN the work happens.
    ///
    /// HOOKED METHOD
    ///   TaleWorlds.MountAndBlade.MissionBehavior.OnMissionTick(float) — called once per frame
    ///   for every registered behaviour. We do almost nothing in it.
    ///
    /// THE PERFORMANCE CONTRACT (this is the whole answer to "no lag spikes at 1000+ units")
    ///   * A pass runs at most every TwaSettings.AgentPassInterval seconds (default 0.1s).
    ///   * A pass looks at at most TwaSettings.AgentsPerPass agents (default 64), walking the
    ///     agent list with a persistent round-robin cursor.
    ///   * A pass issues at most TwaSettings.StatRefreshesPerPass calls to
    ///     Agent.UpdateAgentProperties() (default 12) — the only genuinely costly operation.
    ///   * Nothing allocates in the hot path: the scratch lists are fields, and there is no LINQ.
    ///
    ///   The consequence is that CPU cost is CONSTANT and independent of battle size. A 2000-man
    ///   battle does not cost more than a 200-man battle; each agent is simply revisited less
    ///   often. That is the correct trade for frame stability, and it is why the numbers above
    ///   are the ones to change if you want snappier AI on a strong machine.
    /// </summary>
    public sealed class TacticalWarfareMissionLogic : MissionLogic
    {
        private const int MaxConsecutiveFailures = 10;

        private readonly TargetPriorityController _targeting = new TargetPriorityController();
        private readonly EngagementController _engagement = new EngagementController();
        private readonly SpacingController _spacing;
        private readonly WeaponChoiceController _weaponChoice = new WeaponChoiceController();
        private readonly MeleeIntentController _meleeIntent = new MeleeIntentController();

        /// <summary>Seconds between the diagnostic heartbeat lines.</summary>
        private const float StatsIntervalSeconds = 10f;

        private float _passTimer;
        private int _agentCursor;
        private int _failures;
        private bool _disabled;
        private bool _started;

        private float _statsTimer;
        private int _agentsSeen;
        private int _targetOverrides;
        private int _spacingRefreshes;
        private int _fatigueEvents;
        private int _fatigueRefreshes;
        private int _weaponBiasChanges;
        private int _intentRefreshes;
        private int _engagementChanges;
        private float _staminaSum;
        private int _staminaSamples;

        public TacticalWarfareMissionLogic()
        {
            // Spacing needs to ask the engagement controller whether a man is already paired
            // off, so it is handed the reference rather than reaching for a global.
            _spacing = new SpacingController(_engagement);
        }

        public override MissionBehaviorType BehaviorType
        {
            get { return MissionBehaviorType.Logic; }
        }

        public override void OnBehaviorInitialize()
        {
            base.OnBehaviorInitialize();
            ResetState("OnBehaviorInitialize");
        }

        /// <summary>
        /// Observed in a live 1.4.7 custom battle: a behaviour added from
        /// SubModule.OnMissionBehaviorInitialize does NOT reliably receive OnBehaviorInitialize,
        /// even though it does receive ticks and OnRemoveBehavior. So the per-mission reset also
        /// runs lazily on the first tick. <see cref="ResetState"/> is idempotent, so whichever
        /// path fires first wins and the other is a no-op.
        /// </summary>
        private void ResetState(string source)
        {
            if (_started) return;
            _started = true;

            _passTimer = 0f;
            _agentCursor = 0;
            _failures = 0;
            _disabled = false;
            _statsTimer = 0f;
            _agentsSeen = 0;
            _targetOverrides = 0;
            _spacingRefreshes = 0;
            _fatigueEvents = 0;
            _fatigueRefreshes = 0;
            _weaponBiasChanges = 0;
            _intentRefreshes = 0;
            _engagementChanges = 0;
            _staminaSum = 0f;
            _staminaSamples = 0;

            AgentTuningStore.Reset();
            FatigueStore.Reset();
            FormationReactionController.Reset();
            PositioningController.Reset();
            FireDisciplineController.Reset();
            MoraleController.Reset();
            CavalryCycleController.Reset();
            CavalryRouting.Reset();
            _weaponChoice.Reset();
            _meleeIntent.Reset();
            _engagement.Reset();

            TwaLog.Info("Mission logic active via " + source +
                        " (scene: " + (Mission != null ? Mission.SceneName : "?") + ").");
        }

        public override void OnMissionTick(float dt)
        {
            base.OnMissionTick(dt);
            if (_disabled) return;

            Mission mission = Mission;
            if (mission == null || mission.MissionEnded || mission.IsMissionEnding) return;
            if (mission.CombatType != Mission.MissionCombatType.Combat) return;

            // The fatigue clock must advance every tick: OnMeleeHit and the stat postfix both
            // read it, and neither runs inside this method's pass cadence.
            FatigueStore.Now = mission.CurrentTime;

            // ResetState comes BEFORE the agent-feature gate on purpose: it is what clears the
            // formation controllers' per-mission statics, and features 1 and 6 live entirely in
            // the tactic postfix. Gating it behind features 3/4/5 would leave those controllers
            // holding the previous battle's state. It is idempotent (_started guard).
            ResetState("OnMissionTick");

            _statsTimer += dt;

            // The heartbeat is deliberately OUTSIDE the agent-pass gate. It reports on the
            // formation-beat features too (fire discipline, morale, the cavalry cycle), and the
            // README tells you to read those counters to prove a feature ran at all — so with
            // only formation features enabled it printed nothing and the instructions were a
            // dead end. Collecting the counters is a few field reads; it is not worth gating.
            if (_statsTimer >= StatsIntervalSeconds) EmitHeartbeat(mission);

            if (!TwaSettings.AnyAgentPassFeature) return;

            _passTimer += dt;

            if (_passTimer < TwaSettings.AgentPassInterval) return;
            _passTimer = 0f;

            try
            {
                RunPass(mission);
            }
            catch (Exception e)
            {
                _failures++;
                TwaLog.Error("Agent pass failed (" + _failures + "/" + MaxConsecutiveFailures + ")", e);
                if (_failures >= MaxConsecutiveFailures)
                {
                    _disabled = true;
                    // Both controllers hold engine state (automatic target selection, and the
                    // detach flag). Giving up without handing it back would leave men locked
                    // onto dead targets and pinned to their slots for the rest of the battle.
                    _targeting.ReleaseAll();
                    _engagement.ReleaseAll();

                    // The tuning store is the third thing we would be abandoning: its biases are
                    // read by the stat postfix, which keeps running after this pass has stopped.
                    // Leaving them set would freeze every man on whatever spacing, weapon and
                    // disposition bias he happened to hold at the moment we gave up.
                    AgentTuningStore.Reset();

                    TwaLog.Error("Disabling the agent pass for the rest of this mission.");
                }
            }
        }

        /// <summary>
        /// The diagnostic heartbeat: proof, in the log, of which features actually did work.
        ///
        /// It reports on the formation-beat features (fire discipline, morale, the cavalry
        /// cycle) as well as the agent-pass ones, which is why the caller invokes it BEFORE the
        /// agent-pass gate. It used to sit inside that gate, so a configuration with only
        /// formation features enabled printed nothing at all — and the README tells you to read
        /// these counters to tell a working feature from dead code.
        /// </summary>
        private void EmitHeartbeat(Mission mission)
        {
            {
                _statsTimer = 0f;
                string avgStamina = _staminaSamples > 0
                    ? ((int)(_staminaSum / _staminaSamples)).ToString()
                    : "n/a";

                int holdOrders, focusSwitches;
                FireDisciplineController.TakeCounters(out holdOrders, out focusSwitches);
                string fireDiscipline = " holdFire=" + holdOrders + " focusSwitches=" + focusSwitches;

                int hesitating, surging, reading, bracing;
                _meleeIntent.TakeCounters(out hesitating, out surging, out reading, out bracing);
                string intent = " intentRefreshes=" + _intentRefreshes +
                                " hesitating=" + hesitating +
                                " surging=" + surging +
                                " reading=" + reading +
                                " bracing=" + bracing;

                int shocks, captainLosses, flanked, steadied;
                MoraleController.TakeCounters(out shocks, out captainLosses, out flanked, out steadied);
                string morale = " moraleShocks=" + shocks +
                                " captainLosses=" + captainLosses +
                                " flanked=" + flanked +
                                " steadied=" + steadied;

                int withdrawals, recharges;
                CavalryCycleController.TakeCounters(out withdrawals, out recharges);
                int detours, unreachable;
                CavalryRouting.TakeCounters(out detours, out unreachable);
                string cavalry = " cavWithdrawals=" + withdrawals + " cavRecharges=" + recharges +
                                 " cavDetours=" + detours + " cavUnreachable=" + unreachable;

                int switches, spearsHeld;
                _weaponChoice.TakeCounters(out switches, out spearsHeld);

                int duels, heldInLine, pileOnBlocked;
                _engagement.TakeCounters(out duels, out heldInLine, out pileOnBlocked);
                string engagement = " duels=" + duels +
                                    " heldInLine=" + heldInLine +
                                    " pileOnBlocked=" + pileOnBlocked +
                                    " paired=" + _engagement.ManagedCount;
                TwaLog.Info("pass stats: agents=" + mission.Agents.Count +
                            " examined=" + _agentsSeen +
                            " targetOverrides=" + _targetOverrides +
                            " handSteered=" + _targeting.ManagedCount +
                            " spacingRefreshes=" + _spacingRefreshes +
                            " fatigueEvents=" + _fatigueEvents +
                            " fatigueRefreshes=" + _fatigueRefreshes +
                            " avgStamina=" + avgStamina +
                            " posOrders=" + PositioningController.TakeOrdersIssued() +
                            fireDiscipline +
                            " weaponBias=" + _weaponBiasChanges +
                            " weaponSwitches=" + switches +
                            " spearsHeld=" + spearsHeld +
                            intent + morale + cavalry + engagement);
                _agentsSeen = 0;
                _targetOverrides = 0;
                _spacingRefreshes = 0;
                _fatigueEvents = 0;
                _fatigueRefreshes = 0;
                _weaponBiasChanges = 0;
                _intentRefreshes = 0;
                _engagementChanges = 0;
                _staminaSum = 0f;
                _staminaSamples = 0;
            }
        }

        private void RunPass(Mission mission)
        {
            // Always sweep first: this is what stops a hand-steered agent from standing around
            // after its target died. Cost is O(managed agents), which is capped.
            if (TwaSettings.EnableTargetPrioritization) _targeting.SweepManaged();

            // Same reason as the targeting sweep: with automatic target selection off, a man
            // whose opponent just died must be handed back within one pass, not whenever the
            // round-robin cursor next reaches him.
            if (TwaSettings.EnableEngagementPairing) _engagement.SweepManaged();

            var agents = mission.Agents;
            int count = agents.Count;
            if (count == 0)
            {
                _agentCursor = 0;
                return;
            }

            if (_agentCursor >= count) _agentCursor = 0;

            int budget = TwaSettings.AgentsPerPass;
            if (budget > count) budget = count;
            int statBudget = TwaSettings.StatRefreshesPerPass;

            // AgentsPerPass is meant to be "men actually examined", but the loop below used to
            // spend a slot on every agent the cursor landed on — including horses, which are
            // roughly a third of the agent list in a cavalry battle, plus the player and any
            // dead slot. A mounted army therefore got a third less AI than a foot army from the
            // same budget. Ineligible agents are now skipped without costing a slot, bounded by
            // a hard scan cap so a list of nothing but horses still cannot spin.
            int scanned = 0;
            int maxScan = budget * 4;
            if (maxScan > count) maxScan = count;

            for (int visited = 0; visited < budget && scanned < maxScan; )
            {
                // The list can shrink underneath us (an agent dying mid-pass), so re-check the
                // live count rather than trusting the snapshot taken above.
                int live = agents.Count;
                if (live == 0) { _agentCursor = 0; return; }
                if (_agentCursor >= live) _agentCursor = 0;

                Agent agent = agents[_agentCursor];

                _agentCursor++;
                if (_agentCursor >= live) _agentCursor = 0;

                scanned++;
                if (!IsEligible(agent)) continue;   // costs a scan, not a slot of the real budget

                visited++;
                _agentsSeen++;

                if (TwaSettings.EnableTargetPrioritization)
                {
                    if (_targeting.Evaluate(mission, agent)) _targetOverrides++;
                }

                // FEATURE 14 pairs foot melee off. It costs no stat refresh — it works through
                // target selection and the detach flag, not through AgentDrivenProperties — so
                // it deliberately sits outside the statBudget.
                if (TwaSettings.EnableEngagementPairing)
                {
                    if (_engagement.Evaluate(mission, agent)) _engagementChanges++;
                }

                if (TwaSettings.EnableSpacingControl && statBudget > 0)
                {
                    if (_spacing.Evaluate(mission, agent))
                    {
                        statBudget--;
                        _spacingRefreshes++;
                    }
                }

                // FEATURES 8 + 13: changing the weapon bias only reaches the engine when the
                // stat model re-runs, so it draws on the same refresh budget as spacing and
                // fatigue. Feature 13 (keep the spear against a horse) lives inside the same
                // controller, so it has to be able to bring it in on its own — it has its own
                // switch and used to be dead unless feature 8 happened to be on as well.
                if ((TwaSettings.EnableWeaponChoice || TwaSettings.EnableAntiCavalrySpear) && statBudget > 0)
                {
                    if (_weaponChoice.Evaluate(mission, agent))
                    {
                        agent.UpdateAgentProperties();
                        statBudget--;
                        _weaponBiasChanges++;
                    }
                }

                // FEATURES 9 + 10: same story as spacing — the disposition only reaches the
                // engine when the stat model re-runs, so it draws on the shared refresh budget.
                if ((TwaSettings.EnableCombatHesitation || TwaSettings.EnableOpponentReading) &&
                    statBudget > 0)
                {
                    if (_meleeIntent.Evaluate(mission, agent))
                    {
                        statBudget--;
                        _intentRefreshes++;
                    }
                }

                if (TwaSettings.EnableCombatFatigue)
                {
                    float now = FatigueStore.Now;
                    _staminaSum += FatigueStore.GetStamina(agent.Index, now);
                    _staminaSamples++;

                    // A drained (or recovered) agent only starts behaving differently once the
                    // stat model re-runs for it, so fatigue shares the same refresh budget as
                    // spacing — the budget is the whole performance contract.
                    if (statBudget > 0 && FatigueStore.NeedsRefresh(agent.Index, now))
                    {
                        agent.UpdateAgentProperties();
                        FatigueStore.MarkApplied(agent.Index, now);
                        statBudget--;
                        _fatigueRefreshes++;
                    }
                }
            }

            _failures = 0; // a clean pass clears the strike count
        }

        private static bool IsEligible(Agent agent)
        {
            if (agent == null) return false;
            if (!agent.IsHuman) return false;
            if (!agent.IsActive()) return false;
            if (agent.IsPlayerControlled) return false;   // hands off the human player
            if (!agent.IsAIControlled) return false;
            if (agent.State != AgentState.Active) return false;

            Team team = agent.Team;
            return team != null && team.IsValid;
        }

        /// <summary>
        /// FEATURE 5 drains. Fires once per melee collision, so both halves of an exchange are
        /// visible here: the attacker pays for the swing, and when the blow was stopped the
        /// defender pays for the block/parry; when it landed, the victim pays per damage point.
        /// Ranged hits are deliberately out of scope — being shot is a wound, not exertion.
        /// </summary>
        public override void OnMeleeHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
        {
            base.OnMeleeHit(attacker, victim, isCanceled, collisionData);
            if (_disabled || isCanceled || !TwaSettings.EnableCombatFatigue) return;

            float now = FatigueStore.Now;

            if (IsFatigueEligible(attacker))
            {
                FatigueStore.Drain(attacker.Index, TwaSettings.SwingStaminaCost, now);
                _fatigueEvents++;
            }

            if (!IsFatigueEligible(victim)) return;

            CombatCollisionResult result = collisionData.CollisionResult;
            if (result == CombatCollisionResult.Blocked ||
                result == CombatCollisionResult.Parried ||
                result == CombatCollisionResult.ChamberBlocked)
            {
                float cost = collisionData.AttackBlockedWithShield
                    ? TwaSettings.ShieldBlockStaminaCost
                    : TwaSettings.ParryStaminaCost;
                FatigueStore.Drain(victim.Index, cost, now);
                _fatigueEvents++;
            }
            else if (result == CombatCollisionResult.StrikeAgent && collisionData.InflictedDamage > 0)
            {
                FatigueStore.Drain(victim.Index,
                                   collisionData.InflictedDamage * TwaSettings.HitStaminaCostPerDamage,
                                   now);
                _fatigueEvents++;
            }
        }

        /// <summary>
        /// Looser than <see cref="IsEligible"/> on purpose: a player-led companion that the
        /// player takes direct control of later should still have been tiring in the meantime,
        /// but the player's own agent stays untouched — same rule as the stat postfix.
        /// </summary>
        private static bool IsFatigueEligible(Agent agent)
        {
            return agent != null
                && agent.IsHuman
                && !agent.IsPlayerControlled
                && agent.IsActive();
        }

        public override void OnAgentDeleted(Agent affectedAgent)
        {
            base.OnAgentDeleted(affectedAgent);
            if (affectedAgent == null) return;
            _targeting.OnAgentRemoved(affectedAgent);
            _engagement.OnAgentRemoved(affectedAgent);
            AgentTuningStore.Clear(affectedAgent.Index);
            FatigueStore.Clear(affectedAgent.Index);
        }

        public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
        {
            base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
            if (affectedAgent == null) return;

            // FEATURE 11: the men standing around him just watched him go down. This runs
            // BEFORE the cleanup below, while the fallen agent still has its position, team
            // and formation — afterwards there is nothing left to locate the shock with.
            //
            // Killed and knocked-out both count: from the point of view of the man next to
            // him, a comrade who drops is a comrade who drops.
            if (TwaSettings.EnableMoraleShock &&
                (agentState == AgentState.Killed || agentState == AgentState.Unconscious))
            {
                try
                {
                    MoraleController.OnCasualty(Mission, affectedAgent);
                }
                catch (Exception e)
                {
                    TwaLog.Error("Morale shock on casualty failed.", e);
                }
            }

            _targeting.OnAgentRemoved(affectedAgent);
            _engagement.OnAgentRemoved(affectedAgent);
            AgentTuningStore.Clear(affectedAgent.Index);
            FatigueStore.Clear(affectedAgent.Index);
        }

        protected override void OnEndMission()
        {
            Teardown();
            base.OnEndMission();
        }

        public override void OnRemoveBehavior()
        {
            Teardown();
            base.OnRemoveBehavior();
        }

        private void Teardown()
        {
            // Give every agent its automatic target selection back. Leaving the engine's target
            // solver switched off on a live agent would leak our behaviour into anything that
            // reuses these agents.
            try
            {
                _targeting.ReleaseAll();
                _engagement.ReleaseAll();
            }
            catch (Exception e)
            {
                TwaLog.Error("Teardown failed while releasing managed agents.", e);
            }

            AgentTuningStore.Reset();
            FatigueStore.Reset();
            FormationReactionController.Reset();
            PositioningController.Reset();
            FireDisciplineController.Reset();
            MoraleController.Reset();
            CavalryCycleController.Reset();
            CavalryRouting.Reset();
            _started = false; // allow a clean re-init if this instance is ever reused
            TwaLog.Info("Mission logic detached.");
        }
    }
}
