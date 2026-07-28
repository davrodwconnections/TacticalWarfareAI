# Working on Tactical Warfare AI

A Harmony combat-AI mod for Mount & Blade II: Bannerlord **1.4.7**, targeting `net472`.

This file is the accumulated hard-won knowledge about this codebase. Most of it exists because
something silently broke first. Read it before changing anything.

---

## The three traps that have already cost working features

These are not hypothetical. Each one compiled cleanly, raised nothing in the log, and made a
feature do nothing at all — which is the worst failure mode this project has, because a
battle test cannot distinguish it from "the feature ran and had no visible effect".

### 1. `GetRealWeaponLength()` returns METRES, not centimetres

Its actual body is:

```csharp
return (float)WeaponLength * 0.01f + Vec3.DotProduct(Frame.rotation.u, Frame.origin);
```

`WeaponLength` is the item XML's centimetre value (10–200+); the method has already divided it.
Multiplying by `0.01f` again turns a 1.1 m sword into 0.011.

**What it cost:** features 8 and 13 never executed once — a guard rejected every weapon in the
game. Feature 4's spacing was worse than inert: `1.1 / 110` clamped to `MinSpacingFactor`, so
every soldier was told to close to the tightest allowed distance, the exact opposite of the
intent for polearms.

**Rule:** weapon reach is in metres, everywhere in this mod. `ReferenceWeaponReach` is `1.10`.
Never "convert" the return of `GetRealWeaponLength()`.

### 2. Re-entry counters decrement in a FINALIZER, never in a postfix

Harmony **does not run a postfix when the original method throws.** With the decrement in the
postfix, one exception anywhere — ours, the base game's, or an unrelated mod's override of the
same virtual method — leaked the counter by one, permanently. It then sat at 1, every later call
concluded "I am a nested call" and returned early, and the patch never applied anything again.

**What it cost:** seven features (2, 4a, 5, 8, 9, 10, 13) died together for the rest of the
session, with nothing in the log but the one original exception.

The `_depth > 8` guard that was supposed to catch this never fired, because a stuck counter
oscillates between 1 and 2 — it does not grow.

**Rule:** prefix increments, postfix tests `_depth != 1` and does NOT decrement, finalizer
decrements. `HarmonyTargets.PatchAllImplementations` takes a finalizer parameter for this.

### 3. Features that are individually correct can combine into a dead feature

Two examples, both real:

* **6b + 7c.** Feature 6b parks sheltering archers `ShelterDepth` (22 m) behind their own
  infantry. Feature 7c refuses to shoot through a friendly formation. By construction, taking
  shelter meant never firing again for the rest of the battle.
* **14 + 13.** Feature 14 pairs foot soldiers off against each other. Feature 13 read "is there
  cavalry?" off whoever the man was currently fighting — so a spearman paired with a footman
  reported no cavalry and dropped his spear exactly as a charge arrived.

**Rule:** when adding a feature, walk it against every other feature that touches the same
agent, the same formation, or the same engine property. Ask specifically: *can the other
feature put this one into a state where its trigger can never fire?*

---

## Architecture, and the rules that hold it together

### Two patched methods, and only two

| Method | Patch shape | Drives |
|---|---|---|
| `AgentStatCalculateModel.UpdateAgentStats` | Prefix (counter) + Postfix + Finalizer | Features 2, 4a, 5, 8, 9, 10, 13 |
| `TacticComponent.TickOccasionally` | Prefix (counter) + Postfix + Finalizer | Features 1, 4b, 6, 7, 11, 12, 15 |

Everything else is public API or a `MissionBehavior` override. Postfixes only — nothing is ever
skipped or replaced, so removing the module restores vanilla behaviour exactly.

Both are patched across **every loaded subclass** (see `HarmonyTargets`), because Harmony
rewrites one concrete body and virtual dispatch can land on any override, including another
mod's.

### Feature gating: one source of truth

`TwaSettings` exposes `AnyFeatureEnabled`, `AnyAgentPassFeature` and `AnyTacticBeatFeature`.
Every entry point tests one of those and nothing else.

This exists because there used to be three hand-maintained lists of flags, and **twice** a new
feature was missing from one of them and was silently dead whenever it was the only one enabled.

**Rule:** adding a feature means adding its flag to one of those three properties. No gate
anywhere else may test individual flags to decide whether to run at all.

### How a per-agent decision reaches the engine

You cannot write `AgentDrivenProperties` from a mission tick — `UpdateAgentProperties()` re-runs
the stat model and overwrites it. So:

1. A controller writes an *intent* into `AgentTuningStore`.
2. It calls `agent.UpdateAgentProperties()`.
3. The stat-model postfix reads the intent and applies it after the model has run.

`AgentTuningStore` is split into **groups**, each with exactly one owning controller:

| Group | Owner | Fields |
|---|---|---|
| spacing | `SpacingController` | `SideStepBias`, `StandoffBias` |
| weapon | `WeaponChoiceController` | `PolearmFavor`, `MeleeFavor` |
| intent | `MeleeIntentController` | `HesitationBias`, `AggressionBias`, `GuardBias`, `CounterBias`, `IntentSideStepBias` |

**Rule:** a controller writes only its own group. If two features need the same engine property
for different reasons, they get separate fields that compose multiplicatively — see
`IntentSideStepBias`, which exists precisely because features 4 and 14 suppress the spacing
group's side-step in settled duels, which is the exact state feature 10's anti-shield play
fires in.

### Anything borrowed from the engine must be returned on EVERY exit path

Three things are borrowed per battle:

* `SetAutomaticTargetSelection(false)` — the engine then stops picking a replacement when the
  target dies, so a managed agent must be swept **every pass**, not on the round-robin cursor.
* `SetDetachableFromFormation(false)` — a man left like this never leaves his slot again.
* `SetFiringOrder(HoldYourFire)` — sticky; a formation left holding is silent for the battle.

Exit paths that must all restore: the agent chose otherwise, the agent died, the mission ended,
**and the patch disarmed itself after repeated failures**. That last one was missed originally.

The fifth path — the player toggling the feature off mid-battle — was deleted rather than
handled: see below.

### The MCM page is read-only, deliberately

`McmSettings` renders a display, not a form. Every property has a setter named `Discard`.

Live toggles produced **three separate critical defects of identical shape**: turning a feature
off mid-battle stranded the borrowed state above, because every restore path only ran while that
feature was enabled. Freezing settings for the session deletes the transition instead of
papering over it.

Tuning lives in `ModuleData/tactical_warfare_ai.txt`, read once at load.

### The performance contract

CPU cost is **constant, independent of battle size**. A pass examines at most `AgentsPerPass`
eligible men and spends at most `StatRefreshesPerPass` calls to `UpdateAgentProperties()` (the
expensive one). Bigger battles revisit each man less often; they do not cost more.

**Rules:**
* Never scan `Mission.Agents` linearly per agent. Use the engine's broad-phase queries
  (`GetNearbyEnemyAgents`, `GetNearbyAllyAgents`, `GetNearbyAllyAgentsCount`) with a field-held
  `MBList<Agent>` scratch buffer.
* No allocation in the hot path. No LINQ. A lambda that captures a local allocates a
  display-class object on every call — use a static field plus a cached `Action<Agent>` (see
  `CavalryCycleController.AccumulateSpeed`).
* Ineligible agents (horses, the player, dead slots) cost a *scan*, not a slot of the real
  budget. Horses are roughly a third of the agent list in a cavalry battle.
* Cheap early-outs go before expensive queries. Check "is this man already settled?" before
  running a spatial query whose result you would throw away.

### Throttles are per-team

Every formation-beat controller keys its next-pass timestamp by `Team.TeamIndex`. A single
shared timestamp means the two armies race for one slot: whichever ticks first consumes it, and
the other is starved. This happened in `MoraleController` and was invisible in the counters,
because they sum across teams.

### Never touch the player

* `Formation.IsAIControlled` is false for a formation the player commands — check it first.
* `Agent.IsPlayerControlled` — never modify that agent's stats, targeting or morale.

---

## Adding a feature: the checklist

1. **Controller** in the right folder (`Tactics/`, `Combat/`, `Weapons/`, `Targeting/`,
   `Spacing/`, `Terrain/`), with `Reset()` and read-and-reset counters.
2. **Verify the game API by reflection before writing code against it.** Do not assume a method
   exists or what units it returns. Load the DLL from
   `D:\SteamLibrary\steamapps\common\Mount & Blade II Bannerlord\bin\Win64_Shipping_Client`
   and inspect it. Decompile with `ilspycmd -t <Type>` when the semantics matter — that is how
   the metres/centimetres trap was finally settled.
3. **Setting + parser case** in `TwaSettings`, and a line in the `.txt` with a comment saying
   what it means and its default.
4. **Flag** added to one of the three routing properties.
5. **Wire the call** in `TacticComponentPatch` (formation beat) or `RunPass` (agent pass).
6. **`Reset()`** called from `TacticalWarfareMissionLogic.ResetState` *and* `Teardown`.
7. **Counter** in the heartbeat line, so the log can prove it ran.
8. **Read-only row** in `McmSettings` describing the feature.
9. **Walk it against the other features** — see trap 3 above.
10. **Build.** `dotnet build -c Release` — 0 warnings is the standard.

### Verifying the config file is complete

A setting without a parser case is silently ignored. Cross-check both directions:

```bash
node -e 'const fs=require("fs");const t=fs.readFileSync("ModuleData/tactical_warfare_ai.txt","utf8"),c=fs.readFileSync("src/TacticalWarfareAI/Core/TwaSettings.cs","utf8");const k=[...t.matchAll(/^([A-Za-z][A-Za-z0-9]*)\s*=/gm)].map(m=>m[1]);console.log(k.filter(x=>!c.includes(`case "${x}"`)).join(", ")||"all keys have a parser")'
```

---

## Build and install

Builds **stage into the project**, they do not touch the game:

```bash
dotnet build -c Release            # -> Modulo-listo\TacticalWarfareAI\
```

```bash
powershell -File "Instalar-en-el-juego.ps1"
```

The installer preserves the player's config across reinstalls — **except** when
`ConfigSchema` in the file differs from the shipped one. Bump `ConfigSchema` whenever a
setting's **units or meaning** change. This exists because preserving the old config after the
centimetres→metres fix reintroduced the bug on the very next launch.

To push straight into the game: `dotnet build -c Release -p:DeployToGame=true`.

---

## Reading a battle log

`Documents\Mount and Blade II Bannerlord\Logs\TacticalWarfareAI.log`

* `pass stats:` — one counter per feature. A counter stuck at zero for a whole battle means
  that feature did not run. That is the primary smoke test.
* `compat:` lines at startup — which *other* mods patch the same methods we do. Our blend-on-top
  postfixes coexist with foreign prefixes and postfixes; a foreign transpiler, or a bool-prefix
  that skips the original, is worth knowing about.
* `VerboseLogging = true` for per-decision detail.

---

## Status

**Features 1–5** have been observed working in a real battle. **Features 6–15 have never run in
one.** Compiling and passing review is not evidence that a feature works — traps 1 and 2 above
are the proof of that.
