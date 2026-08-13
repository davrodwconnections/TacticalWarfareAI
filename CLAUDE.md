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

### 4. A counter reads as dead when you sample it wrong

These counters are **rare events, not rates**, and `TakeCounters` resets them at every heartbeat.
Reading the tail of a log — or any handful of heartbeats — makes a healthy feature look dead.

**What it cost, twice in one night:** feature 7 was declared broken because `holdFire` read 0; it
had actually fired in heartbeats 2, 15, 17 and 19 and the sample had missed all four. Feature 12
was declared broken after 12 heartbeats at zero; it fired on the 13th. Both diagnoses were
reported to the user as fact before being retracted.

**Rule:** before calling a feature dead, sum its counter across **every** heartbeat of the
battle, and wait for the battle to mature. `holdFire` in particular counts state CHANGES — a
formation that is told to hold and stays holding scores 1 and then zeros forever.

**Since v2.4.0 the mod does that summing itself.** At the end of every battle it prints
`---- battle totals ----`: every counter totalled across the whole battle, then an explicit list
of the ones that never moved once. Read that block first and the per-heartbeat lines second. A
zero there is worth investigating; a zero in four sampled heartbeats means nothing at all.

### 5. Do not copy a number from another mod without checking what you already have

Realistic Battle Mod sets `AIAttackOnDecideChance` to 0.10–0.15 and its melee is admired for
being patient. Copying that at a supposedly safer 0.15–0.35 collapsed combat into two ranks
standing and watching each other — reported from the battlefield as "a children's game".

The reason: **RBM has no hesitation feature and this mod does** (feature 9). RBM can afford those
numbers because nothing else in RBM is also making men wait. Here they stacked.

**Rule:** a value from another mod is evidence about *that* mod's whole system, not about a
single field. Before porting one, list what in THIS mod already pushes the same behaviour.

### 6. "Away from my own crowd" is "backwards" in a melee

Feature 16 pushes a crushed man clear so he can swing. The first version pushed him away from the
centroid of nearby allies — and in a fight, the centre of your own crowd is *behind* you. Every
nudge walked him a little further out of the battle, until the two sides stood apart and stopped
engaging entirely.

This mod had already identified and criticised exactly this flaw in ChaosBattle's
`ApplyExpansionPush` hours earlier, and then shipped it.

**Rule:** any per-agent positional push must have its away-from-the-enemy component removed. He
steps aside, never back.

### 7. A feature that reacts to an absence must exclude the cases where the absence is correct

Feature 6d nudges archers forward when they have gone quiet. At the start of a battle nobody has
fired yet, so every archer read as silent, so the formation was ordered forward — and **a
formation under a movement order does not shoot**, so it stayed silent, so it was ordered forward
again. The archers walked the entire field instead of stopping to loose.

The counter showed 2–4 nudges in every single heartbeat of the approach, and that was read as
proof the feature worked.

**Rule:** before acting on "X is not happening", establish that X *should* be happening. 6d now
requires the enemy to be inside missile range before silence means anything.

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

Feature 25's composure is **not** a fourth owner. `PostureStore` holds no intent — it is read
inside `MeleeIntentController`, which stays the single writer of the intent group. A new feature
that wants to modify aggression or guard does the same thing: it feeds that controller's
calculation. It does not get its own write.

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

**Features 1–25 have all been observed moving their counters in a real battle**, across two
1,300-agent custom field battles on 1 August 2026, with zero errors in either.

**Feature 26 has never run in one.** Compiling and passing review is not evidence that a feature
works; traps 1, 2 and 4 above are the proof of that.

Two things in that table are worth reading rather than skimming. Feature 16 is the only feature
ever withdrawn — its counter moved *more* than almost any other, which is exactly what was wrong
with it. And features 19–24 were each declared "probably dead" at some point on the strength of a
handful of heartbeats, before a whole-battle sum showed them firing.

| # | Feature | Observed |
|---|---|---|
| 1–15 | the original set | yes, 1-Aug-2026 |
| ~~16~~ | ~~elbow room~~ | **withdrawn.** 19,974 pushes against 3,876 duels in one battle — five shoves per fight. Off by default; see the class comment before ever re-enabling |
| 17 | tiredness in the body | yes (`tiredBodies` 414) |
| 18 | marksmanship by skill | yes (`rangedTuned` 22,794) |
| 19 | stand and receive a charge | yes (`bracedHalts` 8) |
| 20 | arrangement follows the weapon | yes (`shockLoosened` 34) |
| 21 | the line is aimed | yes (`directedCharges` 28) |
| 22 | shield posture by rank | yes (`shieldStance` 102,989) |
| 23 | refuse ground at the map edge | yes (`edgeRejects` 10) — dead on the first attempt: the Harmony postfix named its parameter `position` and the engine calls it `tacticalPosition`, so nothing was patched at all |
| 24 | throw first, then close | yes (`skirmishHolds` 4) — rare, and that is correct: it needs skirmishers not yet in contact |
| 25 | composure | yes (`postureEvents` 2,875) — but only ~1% of men ever crossed the threshold, so it is **alive and undertuned** |
| 26 | formations decide for themselves | **no** (`mindsetDecisions` / `weightsScaled`) |

**Sieges remain untested entirely.** Features 6, 12 and the whole positioning layer switch
themselves off outside a field battle, and `EnableSiegeFireDiscipline` is the only thing that has
ever been asked to run in one.

### Fatigue and composure are two clocks, and confusing them will produce nonsense

`FatigueStore` (feature 5) runs on **minutes**: it is a man's endurance across a whole battle,
and it barely comes back. `PostureStore` (feature 25) runs on **seconds**: it is his balance
inside one exchange, and it comes back fast — much faster once nothing is hitting him, which is
the whole point of the feature and the one place it departs from RBM.

They are deliberately independent. A fresh man can be knocked off balance; a spent man can be
perfectly composed and still too tired to use it. **Do not fold one into the other**, and do not
add a third term that dampens aggression without checking these two first: `EnableAttackOnDecide`
and feature 16's first direction both made combat visibly passive, and each was a single extra
term of caution stacked on top of what was already there.

### Two features now hold a formation still, so there is one place to ask

`FormationReactionController.HoldsPosition(f)` is true while feature 19 is receiving a charge or
feature 24 is emptying its javelins. Feature 21 and `PositioningController` both consult it before
issuing any movement order.

**Any new feature that keeps a formation stationary must be added there.** Two separate checks
would mean the next one gets remembered in one place and forgotten in the other — which is exactly
how feature 19 and feature 6 collided on the night they were written.

Features 22 and 23 are **new Harmony targets** beyond the two this file describes below —
`ArrangementOrder.GetShieldDirectionOfUnit` and `TacticComponent.IsTacticalPositionEligible`.
Both are postfix-only and each is wrapped in its own try/catch so a failure cannot take down the
two patches features 1–21 depend on. The startup line reports all four counts; a zero in the
third or fourth position means that feature is inert and the log says why.

Two things are switched **off** by default after failing in a real battle, and should not be
switched on without re-testing: `EnableAttackOnDecide` and `EnableDifficultyScaling`. Both have
their reasons written where the setting is defined.

### Sieges

Until v1.5.0 the mod did essentially nothing in a siege — four `if (!mission.IsFieldBattle)
return;` guards switched features 6, 7, 12 and 15 off entirely. The cavalry ones are correct
(there is no cavalry in a siege). Fire discipline and feature 4's formation-spacing half now run
in sieges as well, which is untested and is the obvious next thing to verify.

Antes de trabajar, lee AI_CONTEXT.md.
Lee PROJECT.md, ARCHITECTURE.md y TASKS.md solo cuando sean relevantes para la tarea.
Lee CHANGELOG.md solo cuando necesites contexto sobre cambios recientes.
No inventes contexto ni dupliques documentación. Mantén la documentación sincronizada con el código:

* Si cambia la arquitectura, actualiza `ARCHITECTURE.md`.
* Si cambia el objetivo o alcance, actualiza `PROJECT.md`.
* Si cambia el estado de una tarea, actualiza `TASKS.md`.
* Si aparece una regla, convención o decisión importante, actualiza `AI_CONTEXT.md`.
* Registra cambios relevantes en `CHANGELOG.md`.

Prioriza siempre el código y la documentación existente como fuente de verdad.
