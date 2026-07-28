# Tactical Warfare AI

A combat-AI overhaul for **Mount & Blade II: Bannerlord v1.4.7**, built with HarmonyLib.

Verified against the actual assemblies in
`D:\SteamLibrary\steamapps\common\Mount & Blade II Bannerlord\bin\Win64_Shipping_Client`
(Native v1.4.7, .NET Framework, Harmony 2.4.2.248). Builds with 0 warnings / 0 errors.

---

## Status — v1.0.0, NO BUGS CHECKED

This is a snapshot for safekeeping, not a tested release.

* Features 1 through 5 have been confirmed alive in a real battle (the log's `pass stats`
  counters moved and no errors were raised).
* **Features 6 through 10 have never run in a battle.** They compile and they survived a
  code review, and that is all that is known about them.
* Every feature has its own switch in `ModuleData/tactical_warfare_ai.txt` and its own
  counter in the log heartbeat, so a misbehaving one can be isolated and turned off
  without rebuilding.

---

## What it does

| # | Feature | Where it lives |
|---|---------|----------------|
| 1 | **Tactical formation intelligence** — shield wall under missile fire, square vs. cavalry, circle when threatened from 3+ bearings, cavalry pincer/flank routing | `Tactics/FormationReactionController.cs`, hooked from `Patches/TacticComponentPatch.cs` |
| 2 | **Individual melee mechanics by troop tier** — chamber blocks, correct-side parries, ripostes, guard-breaking kicks, feint-like hold-and-continue | `Patches/AgentStatCalculateModelPatch.cs` |
| 3 | **Target prioritisation** — cavalry rides down archers instead of spear walls; archers stop feeding arrows to shields | `Targeting/TargetPriorityController.cs` |
| 4 | **Spatial awareness / anti-blob** — engagement distance from actual weapon reach, side-stepping instead of shoving, surrounding isolated men | `Spacing/SpacingController.cs` + weapon-reach term in the stat postfix |

---

## Which TaleWorlds methods are hooked

Only **two** methods are patched, both **Postfix + a no-op Prefix**. Nothing is ever skipped
or replaced, so removing the module restores bit-for-bit vanilla behaviour.

### 1. `TaleWorlds.MountAndBlade.AgentStatCalculateModel.UpdateAgentStats(Agent, AgentDrivenProperties)`

`Agent.UpdateAgentProperties()` calls the stat model and then pushes the resulting
`AgentDrivenProperties` into the native engine. A **postfix** is the only window in which a
value can be changed and still reach the engine — a prefix would be overwritten by the model,
and writing the properties from a mission tick would be overwritten by the next refresh.

The base declaration is abstract, so the patch is applied to every **loaded concrete
implementation**. On this install that resolves to:

```
TaleWorlds.MountAndBlade.CustomBattleAgentStatCalculateModel
TaleWorlds.MountAndBlade.MultiplayerAgentStatCalculateModel
SandBox.GameComponents.SandboxAgentStatCalculateModel     <- the campaign one
```

…plus any third-party model (RBM's, for instance). See `Core/HarmonyTargets.cs`.

### 2. `TaleWorlds.MountAndBlade.TacticComponent.TickOccasionally()`

`TeamAIComponent.Tick()` forwards to the current tactic's `TickOccasionally()`. That is the
native "commander re-thinks" beat, so the postfix runs *after* the native tactic has issued its
orders for the beat — our arrangement and pincer orders land on top without suppressing the
base decision. Applied to the base body **and** all 16 loaded overrides:

```
TacticCharge, TacticFullScaleAttack, TacticDefensiveLine, TacticDefensiveRing,
TacticDefensiveEngagement, TacticFrontalCavalryCharge, TacticRangedHarrassmentOffensive,
TacticCoordinatedRetreat, TacticStop, TacticHoldChokePoint, TacticPerimeterDefense,
TacticBreachWalls, TacticDefendCastle, TacticSallyOutDefense, TacticSallyOutHitAndRun,
TacticSergeantMPBotTactic
```

### Why there is also a Prefix

Every implementation in a hierarchy is patched, because virtual dispatch could land on any of
them. But a derived method that calls `base.Xxx(...)` would then fire our postfix **twice** for
one logical call — and the spacing term is multiplicative, so it would be applied squared. The
prefix does nothing but increment a `[ThreadStatic]` re-entry counter; only the outermost
postfix does work. (`[ThreadStatic]` because Bannerlord refreshes some agent stats on engine
worker threads.)

### Not patched on purpose

`Agent.ActionSet` / `HumanAIComponent` are **not** patched. Everything requirement 2 asks for
(chamber, parry, kick, riposte timing) is exposed as `AgentDrivenProperties` AI fields that the
stat model already computes — patching there is both supported and far cheaper than intercepting
per-agent AI ticks. `TeamAIComponent` is not patched either: `TacticComponent.TickOccasionally`
is downstream of it and is the correct granularity.

---

## Performance: the 1000+ unit contract

Agent-level work runs from a `MissionLogic` (`Missions/TacticalWarfareMissionLogic.cs`), not from
a patch, precisely so that *how often* it happens is under our control:

* a pass runs at most every **0.10 s**;
* a pass looks at at most **64 agents**, walking the agent list with a persistent round-robin cursor;
* a pass issues at most **12** `Agent.UpdateAgentProperties()` calls (by far the costliest operation);
* the formation pass runs at most every **0.75 s per team** and is O(own formations × enemy formations) — single digits × single digits, never per-agent;
* nothing allocates in the hot path: scratch lists are fields, no LINQ, `AgentTuningStore` is flat arrays indexed by `Agent.Index`.

**Consequence: CPU cost is constant and independent of battle size.** A 2000-man battle costs the
same as a 200-man one; each agent is simply revisited less often. That is the correct trade for
frame stability. Raise `AgentsPerPass` / lower `AgentPassInterval` in the config if you have CPU
headroom and want snappier reactions.

Two knobs are **deliberately left alone**: `AiCheckDecideSimpleBehaviorInterval` and
`AiCheckDoSimpleBehaviorInterval` (and their movement equivalents). They control how often the
native AI re-thinks; halving them makes bots look sharper and doubles AI CPU cost for every one
of the 1000+ agents. Not worth the frame time.

---

## Honest caveats

* **"Feints" are emergent, not a hidden flag.** Bannerlord has no explicit feint action for bots.
  What reads as a feint is `AIHoldingReadyMaxDuration` (winding up and holding), the
  `AiDecideOnAttackContinue*` pair (aborting into a follow-up) and a near-zero
  `AiRandomizedDefendDirectionChance`. Those are the levers used; nothing is being unlocked.
* **Archers shooting horses is off by default.** `AllowHorseTargets = false`. The engine's aim
  solver is not documented to accept a mount as a target agent and I could not verify it works.
  With it off, *mounted riders* get a large priority bonus instead — which is the reliable way to
  make archers shoot at a charge. Flip it to `true` at your own risk.
* **Sieges get feature 1 only in part.** Squares, circles, pincers and formation spacing are
  field-battle only; the native siege tactics script ladder/gate/machine behaviour tightly and
  overriding their movement orders does more harm than good. The shield-wall-under-fire reaction
  still runs everywhere.
* **Player-commanded formations are never touched** (`Formation.IsAIControlled` is the first check),
  and the player's own agent is excluded from every per-agent pass.
* **Hard target lock has a 0.1 s worst case.** Forcing a target requires
  `SetAutomaticTargetSelection(false)`, which means the engine will *not* pick a replacement when
  that target dies. Every hand-steered agent is therefore swept on **every** pass (not on the
  round-robin cursor), capped at 220 agents, so the longest an agent can sit on a dead target is
  one pass interval.
* **Feature 1 is confirmed in a live battle; features 3 and 4 are not yet.** A custom battle on
  2026-07-26 produced shield walls, squares and a committed cavalry pincer on both teams with zero
  errors (see *Test log* below). The targeting and spacing controllers ran without throwing, but
  they emit no visible behaviour of their own, so there was no evidence they did anything. The
  heartbeat line added afterwards exists to settle that on the next run.
* **`OnBehaviorInitialize` is not reliable for behaviours added from
  `SubModule.OnMissionBehaviorInitialize`.** On 1.4.7 it never fired, although the behaviour did
  receive ticks and `OnRemoveBehavior`. The per-mission state reset therefore also runs lazily on
  the first tick; the reset is idempotent, so whichever path fires first wins.
* **Slight arrangement churn during deployment.** The native tactic reverts our shield wall while
  the army is still forming up, so we re-apply it — three times, one second apart, before it
  settles. Harmless and self-limiting, but visible in a verbose log.

---

## Build

```bash
dotnet build "D:\Bannelord mods\TacticalWarfareAI\src\TacticalWarfareAI\TacticalWarfareAI.csproj" -c Release
```

That builds **and auto-deploys** into `…\Modules\TacticalWarfareAI`. To build without deploying,
add `-p:SkipDeploy=true`. Different install path:

```bash
dotnet build src\TacticalWarfareAI\TacticalWarfareAI.csproj -c Release -p:BannerlordGameDir="X:\path\to\Mount & Blade II Bannerlord"
```

In Visual Studio: open `TacticalWarfareAI.sln`, build `Release | x64`. The project pins its own
references to the game DLLs and to `Modules\Bannerlord.Harmony\bin\Win64_Shipping_Client\0Harmony.dll`,
all with `Private=false` so no TaleWorlds assembly is ever copied into the module.

---

## Load order

Enable **after** `Harmony`, `Native`, `SandBoxCore`, `SandBox`, `StoryMode`, and after any other
combat-AI mod. `SubModule.xml` already declares those dependencies and asks to load after
`RBMCombat` / `RBMAI` / `Realistic Combat Adjustments` if present, so that our postfix runs last.

> **You already run `Realistic Combat Adjustments`.** Both mods write the same AI driven
> properties. This one applies last and wins for the fields it touches. If you want to keep RCA's
> duelling feel and use only the tactical layer, set `MeleeSkillScaling = false` — or dial
> `MeleeSkillStrength` down (it blends our curve against whatever the previous model produced,
> `0` = fully vanilla/RCA, `1` = fully ours).

---

## Configuration

`Modules\TacticalWarfareAI\ModuleData\tactical_warfare_ai.txt` — plain `key = value`, reloaded at
game start. Every feature has its own on/off switch. The file is not overwritten by a rebuild
unless it actually changed in source.

---

## Smoke test

1. Enable the module in the launcher (it does nothing until you tick it).
2. Start a **Custom Battle**: ~400 vs ~400, mixed infantry / archers / cavalry, no siege.
3. Check `Documents\Mount and Blade II Bannerlord\Logs\TacticalWarfareAI.log`. You want to see:
   `Harmony ready: 3 stat-model implementation(s), 17 tactic implementation(s) patched.`
   A count of `0` for either means that feature is inert — the log will say why.
4. Set `VerboseLogging = true` to get one line per arrangement change and per cavalry commitment.
5. Watch for: infantry locking shields when arrows start landing, squares forming as cavalry
   closes, horsemen swinging wide instead of charging the front of a spear line.
6. Every 10 s the log emits a heartbeat proving the agent pass is alive:
   `pass stats: agents=812 examined=640 targetOverrides=37 handSteered=94 spacingRefreshes=118`.
   `examined=0` means the scheduler is not running; `targetOverrides=0` with a healthy `examined`
   means feature 3 is running but never disagreeing with the engine.
7. If anything misbehaves, each patch **disarms itself after 10 exceptions** and logs the reason
   rather than spamming a broken game. Check the log first.

### Test log — 2026-07-26, custom battle, v1.4.7.117484

Minimal module set (`Harmony, Native, SandBoxCore, SandBox, CustomBattle, StoryMode, TacticalWarfareAI`),
launched via `Bannerlord.exe /singleplayer _MODULES_*…*_MODULES_` so nothing else could be blamed.

```
Harmony ready: 3 stat-model implementation(s), 17 tactic implementation(s) patched.
03:04:46  Formation 0 (team 0) -> ShieldWall     <- infantry locks shields under fire
03:05:23  Formation 0 (team 1) -> Square         <- anti-cavalry
03:05:37  Formation 0 (team 0) -> ShieldWall
03:05:37  Formation 0 (team 1) -> ShieldWall     <- both AI commanders reacting independently
03:06:50  Formation 0 (team 0) -> Square
03:07:16  Cavalry formation 2 committed to charge on formation 1   <- pincer completed
03:07:17  Mission logic detached.
03:07:18  Harmony patches removed.
```

0 ERROR lines across the whole session. No patch disarmed itself. Harmony unpatched cleanly on exit.
