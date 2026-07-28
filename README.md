# Tactical Warfare AI

A combat-AI overhaul for **Mount & Blade II: Bannerlord v1.4.7**, built with HarmonyLib.

Verified against the actual assemblies in
`D:\SteamLibrary\steamapps\common\Mount & Blade II Bannerlord\bin\Win64_Shipping_Client`
(Native v1.4.7, .NET Framework, Harmony 2.4.2.248). Builds with 0 warnings / 0 errors.

The design goal is a melee that behaves the way pre-modern combat actually did: men who tire,
who are afraid, who carry a sidearm for a reason, and who use the ground.

---

## Status — v1.0.0, NO BUGS CHECKED

This is a snapshot for safekeeping, not a tested release.

* **Features 1–5 have been confirmed alive in a real battle** — the log's `pass stats`
  counters moved and no errors were raised. See *Test logs* at the bottom.
* **Features 6–10 have never run in a battle.** They compile and they survived a code
  review, and that is all that is known about them.
* Every feature has its own switch in `ModuleData/tactical_warfare_ai.txt` (and in the
  in-game menu) plus its own counter in the log heartbeat, so a misbehaving one can be
  isolated and switched off without rebuilding.

---

## What it does

| # | Feature | Confirmed in battle | Where it lives |
|---|---------|:---:|----------------|
| 1 | **Formation reactions** — shield wall under missile fire, square vs. cavalry, circle when threatened from 3+ bearings, cavalry pincer/flank routing | yes | `Tactics/FormationReactionController.cs` |
| 2 | **Melee competence by troop tier** — chamber blocks, correct-side parries, ripostes, guard-breaking kicks, feint-like hold-and-continue | yes | `Patches/AgentStatCalculateModelPatch.cs` |
| 3 | **Target prioritisation** — cavalry rides down archers instead of spear walls; archers stop feeding arrows to shields | yes | `Targeting/TargetPriorityController.cs` |
| 4 | **Spatial awareness / anti-blob** — engagement distance from actual weapon reach, side-stepping instead of shoving, surrounding isolated men | yes | `Spacing/SpacingController.cs` + weapon-reach term in the stat postfix |
| 5 | **Combat fatigue** — 0–100 stamina drained by swinging, blocking and taking hits; below a threshold it scales down the feature-2 skill factor, so an exhausted elite fights like a tired recruit | yes | `Core/FatigueStore.cs` |
| 6 | **Positioning and terrain** — foot archers take nearby high ground, shelter behind their own infantry when melee closes, defending infantry anchors on elevation | **no** | `Tactics/PositioningController.cs`, `Terrain/TerrainSampler.cs` |
| 7 | **Fire discipline** — hold fire beyond effective range, concentrate the whole team's volleys on one formation, do not shoot through your own line unless shooting from height | **no** | `Tactics/FireDisciplineController.cs` |
| 8 | **Weapon choice** — a spear is the best weapon on the field until the enemy is inside the point, and then it is a stick: draw the sidearm. Keep the point out while holding a braced line | **no** | `Weapons/WeaponChoiceController.cs` |
| 9 | **Fear, and the gap between the lines** — lines close to weapon distance and hover; the fighting happens in short surges by a rotating committed minority. Driven by the game's own morale value plus tier, local odds and exhaustion | **no** | `Combat/MeleeIntentController.cs` |
| 10 | **Reading the opponent** — guard and counter-readiness adapt to the weapon in front of you: cover against a spear, work the angle against a shield, press an unshielded two-hander | **no** | `Combat/MeleeIntentController.cs` |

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
implementation** — on a plain install that is the custom-battle, multiplayer and sandbox
models, plus any third-party model such as RBM's. See `Core/HarmonyTargets.cs`.

Features 2, 4 (weapon reach), 8, 9 and 10 all land here.

### 2. `TaleWorlds.MountAndBlade.TacticComponent.TickOccasionally()`

`TeamAIComponent.Tick()` forwards to the current tactic's `TickOccasionally()`. That is the
native "commander re-thinks" beat, so the postfix runs *after* the native tactic has issued its
orders for the beat — our orders land on top without suppressing the base decision. Applied to
the base body **and** every loaded override (16 on a plain install: `TacticCharge`,
`TacticFullScaleAttack`, `TacticDefensiveLine`, the siege tactics, and so on).

Features 1, 6 and 7 all land here.

### Why there is also a Prefix

Every implementation in a hierarchy is patched, because virtual dispatch could land on any of
them. But a derived method that calls `base.Xxx(...)` would then fire our postfix **twice** for
one logical call — and the spacing term is multiplicative, so it would be applied squared. The
prefix does nothing but increment a `[ThreadStatic]` re-entry counter; only the outermost
postfix does work. (`[ThreadStatic]` because Bannerlord refreshes some agent stats on engine
worker threads.)

### Not patched on purpose

`Agent.ActionSet` / `HumanAIComponent` are **not** patched. Everything the melee features need
(chamber, parry, kick, riposte timing) is exposed as `AgentDrivenProperties` AI fields that the
stat model already computes — patching there is both supported and far cheaper than intercepting
per-agent AI ticks. `TeamAIComponent` is not patched either: `TacticComponent.TickOccasionally`
is downstream of it and is the correct granularity.

### Compatibility probe

At startup the module asks Harmony who *else* patched the same methods and logs it:

```
compat: AgentStatCalculateModel.UpdateAgentStats is also patched by <mod id> (postfix)
```

Our postfixes blend on top of whatever they find, so other postfixes coexist. A foreign
**transpiler**, or a prefix that skips the original, is the case worth knowing about — hence
the probe. It is informational only.

---

## How a per-agent decision reaches the engine

The controllers cannot write `AgentDrivenProperties` directly: `UpdateAgentProperties()` re-runs
the whole stat model and would clobber it. So a controller writes an *intent* into
`Core/AgentTuningStore.cs` and asks the agent to refresh; the stat postfix reads that intent and
applies it once the model has finished.

The store is split into three **groups**, each with exactly one owning controller and its own
`Set`/`Clear` pair:

| Group | Owner | Fields |
|---|---|---|
| spacing | `SpacingController` (4) | side-step bias, standoff bias |
| weapon | `WeaponChoiceController` (8) | polearm favour, melee favour |
| intent | `MeleeIntentController` (9, 10) | hesitation, aggression, guard, counter |

**A controller must never write another group's fields.** This is not stylistic: the store
originally exposed a single whole-struct `Set()`, and the moment a second controller started
using it, every write silently reset the other controller's values to neutral.

---

## Performance: the 1000+ unit contract

Agent-level work runs from a `MissionLogic` (`Missions/TacticalWarfareMissionLogic.cs`), not from
a patch, precisely so that *how often* it happens is under our control:

* a pass runs at most every **0.10 s**;
* a pass looks at at most **64 agents**, walking the agent list with a persistent round-robin cursor;
* a pass issues at most **12** `Agent.UpdateAgentProperties()` calls — by far the costliest
  operation, and a single shared budget across spacing, fatigue, weapon choice and intent;
* the formation pass runs at most every **0.75 s per team** and is O(own formations × enemy
  formations) — single digits × single digits, never per-agent;
* neighbour searches go through the engine's broad-phase queries (`GetNearbyEnemyAgents`,
  `GetNearbyAllyAgentsCount`), never a linear scan of `Mission.Agents`;
* nothing allocates in the hot path: scratch lists are fields, no LINQ, `AgentTuningStore` is
  flat arrays indexed by `Agent.Index`.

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

* **Features 6–10 have never been in a battle.** Compiling and passing review is not evidence
  that they do anything. Treat their described behaviour as intent, not as fact.
* **"Feints" are emergent, not a hidden flag.** Bannerlord has no explicit feint action for bots.
  What reads as a feint is `AIHoldingReadyMaxDuration` (winding up and holding), the
  `AiDecideOnAttackContinue*` pair (aborting into a follow-up) and a near-zero
  `AiRandomizedDefendDirectionChance`. Those are the levers used; nothing is being unlocked.
* **Feature 10 does not react to individual swings.** The agent pass runs every 0.1 s and a
  thrust resolves faster than that, so anything claiming per-swing reaction would be false. What
  it sets is the *disposition*; the per-swing timing stays the engine's, using the feature-2 knobs.
* **Feature 8's nudge is unproven.** It biases `AiWeaponFavorMultiplier*`, which is the engine's
  own weapon-preference input — but how heavily the engine weighs it cannot be established from
  outside. If a battle shows `weaponBias` rising while no spearman ever draws a sword, switch on
  `AssertiveWeaponSwitch`: that calls the game's own wield method, so the change is certain, at
  the cost of possibly looking abrupt.
* **Feature 5 has no stamina bar.** Fatigue is an internal resource; it shows up as behaviour
  (an exhausted man blocking worse), not as UI. Note also that the heartbeat's `avgStamina`
  averages *every* agent, so it barely moves even when the men in contact are exhausted.
* **Archers shooting horses is off by default.** `AllowHorseTargets = false`. The engine's aim
  solver is not documented to accept a mount as a target agent and this could not be verified.
  With it off, *mounted riders* get a large priority bonus instead — the reliable way to make
  archers shoot at a charge. Flip it to `true` at your own risk.
* **Sieges get feature 1 only in part, and nothing of 6 or 7.** Squares, circles, pincers,
  terrain positioning and fire discipline are field-battle only; the native siege tactics script
  ladder/gate/machine behaviour tightly and overriding their movement orders does more harm than
  good. The shield-wall-under-fire reaction still runs everywhere.
* **Player-commanded formations are never touched** (`Formation.IsAIControlled` is the first check),
  and the player's own agent is excluded from every per-agent pass.
* **Hard target lock has a 0.1 s worst case.** Forcing a target requires
  `SetAutomaticTargetSelection(false)`, which means the engine will *not* pick a replacement when
  that target dies. Every hand-steered agent is therefore swept on **every** pass (not on the
  round-robin cursor), capped at 220 agents, so the longest an agent can sit on a dead target is
  one pass interval.
* **`OnBehaviorInitialize` is not reliable for behaviours added from
  `SubModule.OnMissionBehaviorInitialize`.** On 1.4.7 it never fired, although the behaviour did
  receive ticks and `OnRemoveBehavior`. The per-mission state reset therefore also runs lazily on
  the first tick; the reset is idempotent, so whichever path fires first wins.
* **Slight arrangement churn during deployment.** The native tactic reverts our shield wall while
  the army is still forming up, so we re-apply it — a few times, one second apart, before it
  settles. Harmless and self-limiting, but visible in a verbose log.

---

## Build

```bash
dotnet build -c Release
```

This does **not** touch the game. It assembles a ready-to-copy module folder at
`Modulo-listo\TacticalWarfareAI\`, byte-for-byte what Bannerlord expects under `Modules\`, so the
installed version only changes when you decide to replace it.

To install it for testing:

```bash
powershell -File "Instalar-en-el-juego.ps1"
```

That script refuses to run while Bannerlord is open (the DLL is locked) and preserves an existing
`tactical_warfare_ai.txt`, leaving the new one alongside as `.nuevo` so added settings can be
compared.

To build straight into the game in one step:

```bash
dotnet build -c Release -p:DeployToGame=true
```

Different install path:

```bash
dotnet build -c Release -p:BannerlordGameDir="X:\path\to\Mount & Blade II Bannerlord"
```

In Visual Studio: open `TacticalWarfareAI.sln`, build `Release | x64`. The project pins its own
references to the game DLLs, to `0Harmony.dll` and to `MCMv5.dll`, all with `Private=false` so no
foreign assembly is ever copied into the module.

---

## Load order and dependencies

Required: **Harmony**, plus the vanilla `Native` / `SandBoxCore` / `Sandbox` / `StoryMode`.
Optional: **Mod Configuration Menu v5** (`Bannerlord.MBOptionScreen`) for the in-game settings page.

> **The vanilla module's Id is `Sandbox`, not `SandBox`.** A required dependency on the
> misspelled id reads as a missing module and the launcher silently refuses to enable this mod.

`SubModule.xml` deliberately declares **no `ModulesToLoadAfterThis`**. Listing module ids that may
not be installed (RBM and friends) is the other way to make the launcher refuse to enable the mod.
Load order does not matter for correctness anyway: patches are applied at
`OnBeforeInitialModuleScreenSetAsRoot`, after every module's `OnSubModuleLoad` has run, via a
subclass scan that sees every loaded mod regardless of order — and a Harmony postfix always runs
after the original.

> **Running alongside another combat mod** (Realistic Combat Adjustments, RBM): both write the
> same AI driven properties. This one blends on top for the fields it touches. To keep the other
> mod's duelling feel and use only the tactical layer, set `EnableMeleeSkillScaling = false` — or
> dial `MeleeSkillStrength` down; it blends our curve against whatever the previous model
> produced (`0` = fully theirs, `1` = fully ours).

---

## Configuration

Two interchangeable ways, same values:

* **`ModuleData\tactical_warfare_ai.txt`** — plain `key = value`, read at game start.
* **In-game:** *Options → Mod Options → Tactical Warfare AI*, when MCM is installed. Eleven
  groups, one per feature plus performance and debug, every setting with a tooltip.

The menu properties are proxies straight onto the same variables the text file writes — there is
no second copy to keep in sync. Precedence: the text file loads first, then MCM pushes whatever
was last saved in the menu over it. Without MCM the text file is simply authoritative.

---

## Smoke test

1. Enable the module in the launcher (it does nothing until you tick it).
2. Start a **Custom Battle**: ~400 vs ~400, mixed infantry / archers / cavalry, no siege. For
   features 6 and 7, pick a map with hills and give both sides archers.
3. Check `Documents\Mount and Blade II Bannerlord\Logs\TacticalWarfareAI.log`. You want
   `Harmony ready: N stat-model implementation(s), M tactic implementation(s) patched.`
   A count of `0` for either means that feature is inert — the log will say why.
4. Set `VerboseLogging = true` for one line per decision.
5. Every 10 s the log emits a heartbeat. Each counter is the proof-of-life of one feature; a
   counter stuck at `0` for a whole battle means that feature never fired:

| Counter | Feature |
|---|---|
| `examined` | the scheduler itself — `0` means nothing is running |
| `targetOverrides`, `handSteered` | 3 — targeting |
| `spacingRefreshes` | 4 — spacing |
| `fatigueEvents`, `fatigueRefreshes`, `avgStamina` | 5 — fatigue |
| `posOrders` | 6 — terrain positioning |
| `holdFire`, `focusSwitches` | 7 — fire discipline |
| `weaponBias`, `weaponSwitches` | 8 — weapon choice |
| `hesitating`, `surging` | 9 — fear |
| `reading` | 10 — opponent reading |
| `intentRefreshes` | 9 + 10 combined |

6. If anything misbehaves, each patch **disarms itself after 10 consecutive exceptions** and logs
   the reason rather than spamming a broken game. Check the log first.

### Test log — 2026-07-26, custom battle (features 1 and 2)

```
Harmony ready: 3 stat-model implementation(s), 17 tactic implementation(s) patched.
03:04:46  Formation 0 (team 0) -> ShieldWall     <- infantry locks shields under fire
03:05:23  Formation 0 (team 1) -> Square         <- anti-cavalry
03:05:37  Formation 0 (team 0) -> ShieldWall
03:05:37  Formation 0 (team 1) -> ShieldWall     <- both AI commanders reacting independently
03:06:50  Formation 0 (team 0) -> Square
03:07:16  Cavalry formation 2 committed to charge on formation 1   <- pincer completed
```

### Test log — 2026-07-27, custom battle (features 3, 4 and 5)

```
MCM detected: settings registered in the Mod Options menu.
Harmony ready: 7 stat-model implementation(s), 20 tactic implementation(s) patched.
pass stats: agents=297 examined=4629 targetOverrides=51 handSteered=45
            spacingRefreshes=196 fatigueEvents=24 fatigueRefreshes=2  avgStamina=99
pass stats: agents=283 examined=4458 targetOverrides=67 handSteered=16
            spacingRefreshes=297 fatigueEvents=48 fatigueRefreshes=14 avgStamina=99
```

Targeting, spacing and fatigue all confirmed live, with `fatigueEvents` climbing as the fight
heated up. 0 ERROR lines across either session. No patch disarmed itself. Harmony unpatched
cleanly on exit.
