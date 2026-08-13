# Architecture

An orientation map. **[`CLAUDE.md`](CLAUDE.md) carries the detail and the reasoning** — including
every trap that produced these rules. Read this to find your way around, then read that before
changing anything.

## The shape

```
                    Bannerlord mission
                            │
        ┌───────────────────┴────────────────────┐
        │                                        │
  Harmony patches (4)                  TacticalWarfareMissionLogic
        │                               (lifecycle, Reset, Teardown)
        │
  ┌─────┴──────────────────────────────────────────────┐
  │                                                     │
  AgentStatCalculateModel          TacticComponent.TickOccasionally
   .UpdateAgentStats                        (formation beat)
  (per-agent pass)                                │
        │                                          ├─ Tactics/    formations, cavalry,
        │                                          │              fire discipline,
        │                                          │              positioning, mindset
        │                                          └─ Spacing/    formation spacing
        │
        ├─ reads AgentTuningStore ◀── written by ──┬─ Spacing/    SpacingController
        │                                           ├─ Weapons/    WeaponChoiceController
        └─ applies after the model runs             └─ Combat/     MeleeIntentController

  Plus two narrower postfix-only targets:
    ArrangementOrder.GetShieldDirectionOfUnit      (feature 22)
    TacticComponent.IsTacticalPositionEligible     (feature 23)
```

## Only postfixes, never a replacement

Nothing is skipped or replaced. Remove the module and vanilla behaviour returns exactly. Both
primary methods are patched across **every loaded subclass** (`HarmonyTargets`), because Harmony
rewrites one concrete body while virtual dispatch can land on any override — including another
mod's.

The two later targets are each wrapped in their own try/catch, so a failure there cannot take down
the two patches features 1–21 depend on. The startup line reports all four counts; a zero in the
third or fourth position means that feature is inert.

## How a per-agent decision reaches the engine

`AgentDrivenProperties` cannot be written from a mission tick — `UpdateAgentProperties()` re-runs
the stat model and overwrites it. So the flow is indirect:

1. A controller writes an **intent** into `AgentTuningStore`.
2. It calls `agent.UpdateAgentProperties()`.
3. The **stat-model postfix** reads that intent and applies it *after* the model has run.

`AgentTuningStore` is split into groups with **exactly one owning controller each**:

| Group | Owner | Fields |
|---|---|---|
| spacing | `SpacingController` | `SideStepBias`, `StandoffBias` |
| weapon | `WeaponChoiceController` | `PolearmFavor`, `MeleeFavor` |
| intent | `MeleeIntentController` | `HesitationBias`, `AggressionBias`, `GuardBias`, `CounterBias`, `IntentSideStepBias` |

A new feature that wants to affect aggression or guard **feeds `MeleeIntentController`'s
calculation** — it does not get its own write. Feature 25's `PostureStore` works exactly that way.
When two features need the same engine property for different reasons, they get separate fields
that compose multiplicatively.

## Feature gating: one source of truth

`TwaSettings` exposes `AnyFeatureEnabled`, `AnyAgentPassFeature` and `AnyTacticBeatFeature`. Every
entry point tests one of those and nothing else.

There used to be three hand-maintained flag lists, and **twice** a new feature was missing from one
and was silently dead whenever it was the only one enabled.

## The performance contract

**CPU cost is constant, independent of battle size.** A pass examines at most `AgentsPerPass`
eligible men and spends at most `StatRefreshesPerPass` calls to the expensive
`UpdateAgentProperties()`. Bigger battles revisit each man less often; they do not cost more.

That contract is held by four habits: engine broad-phase queries with a field-held scratch buffer
instead of linear scans of `Mission.Agents`; no allocation in the hot path and no LINQ; ineligible
agents costing a scan rather than a budget slot; and cheap early-outs before expensive queries.

Throttles are keyed **per team** (`Team.TeamIndex`) — a shared timestamp means the two armies race
for one slot and one is starved, which happened in `MoraleController` and was invisible in the
counters because they sum across teams.

## Borrowed engine state must be returned on every exit path

Three things are borrowed per battle, and each is sticky:

- `SetAutomaticTargetSelection(false)` — the engine stops picking a replacement when a target dies,
  so a managed agent must be swept **every pass**, not on the round-robin cursor.
- `SetDetachableFromFormation(false)` — a man left like this never leaves his slot again.
- `SetFiringOrder(HoldYourFire)` — a formation left holding is silent for the whole battle.

Restore paths: the agent chose otherwise, the agent died, the mission ended, **and the patch
disarmed itself after repeated failures** — that last one was missed originally. The fifth path,
the player toggling a feature off mid-battle, was **deleted rather than handled**, which is why the
MCM page is read-only.

## Two clocks that must not be merged

`FatigueStore` (feature 5) runs on **minutes** — endurance across a whole battle, barely recovering.
`PostureStore` (feature 25) runs on **seconds** — balance inside one exchange, recovering fast once
nothing is hitting him.

They are deliberately independent: a fresh man can be knocked off balance, and a spent man can be
composed but too tired to use it.

## One place to ask whether a formation is holding

`FormationReactionController.HoldsPosition(f)` is true while feature 19 receives a charge or
feature 24 empties its javelins. Feature 21 and `PositioningController` both consult it before
issuing movement orders. **Any new feature that keeps a formation stationary must be added there** —
two separate checks is how features 19 and 6 collided on the night they were written.

## Never touch the player

`Formation.IsAIControlled` is false for a player-commanded formation — check it first.
`Agent.IsPlayerControlled` — never modify that agent's stats, targeting or morale.
