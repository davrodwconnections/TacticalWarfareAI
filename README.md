# Tactical Warfare AI

A combat-AI overhaul for **Mount & Blade II: Bannerlord v1.4.7**, built with HarmonyLib.

Verified against the actual assemblies in
`D:\SteamLibrary\steamapps\common\Mount & Blade II Bannerlord\bin\Win64_Shipping_Client`
(Native v1.4.7, .NET Framework, Harmony 2.4.2.248). Builds with 0 warnings / 0 errors.

The design goal is a melee that behaves the way pre-modern combat actually did: men who tire,
who are afraid, who carry a sidearm for a reason, and who use the ground.

---

## Status — v2.4.1, 24 features, 15 of them proven in battle

* **Features 1–15 have all moved their counters in a real battle** — a 1,300-agent custom field
  battle with cavalry and archers on both sides, zero errors in the log.
* **Features 16–23 have never run in one.** They compile, they have been walked against every
  feature they could collide with, and that is all that is known about them. This project's own
  history is the reason that distinction is stated so plainly.
* Every feature has its own switch in `ModuleData/tactical_warfare_ai.txt`, its own row on the
  read-only MCM page, and its own counter in the log heartbeat, so a misbehaving one can be
  isolated and switched off without touching the rest.

### The features

| # | What a player sees |
|---|---|
| 1 | Formations react: square and circle against cavalry, shield wall under fire, a cavalry pincer |
| 2 | Skill decides how well a man blocks, parries, feints and reads a swing |
| 3 | Targets are chosen, not stumbled into — archers avoid facing shields, cavalry hunts archers |
| 4 | Men are given room to swing once blades are crossed, by reach and by formation spacing |
| 5 | Fatigue: swinging, blocking and being hit all cost stamina, and an exhausted elite fights like a recruit |
| 6 | Archers take nearby high ground, and fall back behind their own infantry when melee closes |
| 7 | Fire discipline: hold beyond effective range, do not shoot through your own men, concentrate the volley |
| 8 | The right weapon for the moment — the spear comes out for the horse, the sword for the press |
| 9 | Hesitation: lines close and stop, and the fighting happens in short violent surges by a minority |
| 10 | Reading the opponent: cover against a spear, work the angle against a shield |
| 11 | Morale and breaking lines, corrected for tier, local odds and fatigue |
| 12 | Cavalry withdraws when a charge is spent and comes back round for another |
| 13 | The spear stays in hand while horsemen are near, whoever the man is currently fighting |
| 14 | Each man claims an opponent; nobody piles six-on-one while others stand idle |
| 15 | Cavalry routes around its own infantry instead of through it |
| ~~16~~ | ~~Elbow room~~ — **withdrawn, off by default.** It failed twice in real battles with the same report both times: "they stay apart, they do not fight". See below |
| 17 | Tiredness in the body, not only the judgement: slower swings, heavier handling |
| 18 | A levy and a royal huntsman no longer shoot alike |
| 19 | Infantry halts to receive a charge instead of walking into it |
| 20 | The arrangement follows the weapon: two-handers stand in open order |
| 21 | The line is aimed: infantry picks which enemy formation to go for |
| 22 | Shield posture by rank, and shields overhead under fire |
| 23 | The defensive tactic refuses ground with its back to the map edge |
| 24 | Skirmishers empty their javelins at throwing distance before closing |
| 25 | Composure: a man beaten off balance fights cautiously, and the men around him turn on him |
| 26 | Formations decide for themselves: press, hold, go round a busy flank, close up, or give ground |

### Feature 16 was withdrawn, and why that is written down

It shoved men sideways to make room to swing. Measured across one battle:

```
crowded  20688      elbowRoom  19974      duels  3876
```

96.5% of the men it examined were judged crowded and pushed — **five pushes for every duel fought**.
It was never a relief valve for a packed man; it was a steady sideways force on almost the whole
army, continuously.

Two fixes were attempted first, and both were aimed at the wrong thing: the push direction, then
the push distance. The real faults were that five allies inside a 4 m radius is ordinary formation
density rather than crowding, that normalising a vector after stripping its backwards component
turns a noise-sized remainder into a full-sized shove in an arbitrary direction, and that
`SetTargetPosition` competes with the engine's own walk toward the enemy.

That third one is why feature 26 exists.
Two settings are **off by default** after failing in a real battle and should not be enabled
without re-testing: `EnableAttackOnDecide` and `EnableDifficultyScaling`. The reason is written
beside each one.

### A word on reading those counters

They are **rare events, not rates**, and they reset on every heartbeat. Reading only the tail of
a log — or a handful of heartbeats — makes a perfectly healthy feature look dead. Feature 7 was
twice declared broken on that basis before a full sweep of the log showed it firing in
heartbeats 2, 15, 17 and 19. Sum across the whole battle before concluding anything.

### What v1.4.0 through v2.4.1 changed

Nine new features and seven defects, over one night. Everything from feature 19 on was informed
by reading Realistic Battle Mod's AI module and ChaosBattle's — and, as often as not, by finding
that their documented behaviour was not what their code did. See
`docs/2026-08-01-noche.md` for the full account, including the two changes that had to be backed
out after a real battle.

Beginning with the defects:

* **Archers stopped shooting and milled about.** Target overrides turned off the engine's
  automatic target selection and only handed it back when the target *died* — never when it was
  merely unhittable. The scorer preferred distance, so a rider 100 m away outscored a shielded
  man at 15 m, and an archer locked onto something it could not hit stayed locked forever. Now
  the engine is asked via `Agent.GetLastTargetVisibilityState()`, which already tracks
  `FriendInWay` and `CantShootInThatDir` for free, and a vetoed man is returned to the native
  aim solver with a short cooldown.
* **Every archer formation shared one shelter point.** The fall-back position was computed from
  the infantry's position alone and did not depend on which formation asked, so twenty
  formations were sent to identical coordinates. Each now falls back through its own lane,
  keeping the lateral offset it already had — which is also what missile troops actually did.
* **Cavalry now asks its riders, not the map**, whether a charge is spent: the fraction of the
  squadron trading blows within the last few seconds, rather than formation-centre distance
  against a 12 m ring. Measurement showed the old ring tripping once in an entire battle,
  because two formations locked in a melee still have their centres 20–30 m apart. The separate
  pursuit test was removed with it — the melee fraction already separates running an enemy down
  (few riders swinging, high speed) from being bogged down (many swinging, no speed).
* **Archers stand loose and wide**, instead of the packed block the native commander gives them.
* **Archers step forward when they have gone quiet**, repeating until they start loosing again.
  It never works out *why* the shot is blocked, only that no arrows are leaving.

### What the review round changed

A full adversarial review raised 50 findings against v1.2; the ones that survived verification
were fixed. Three are worth stating outright, because all three were the kind of defect that
compiles cleanly, raises nothing in the log, and simply makes a feature do nothing:

* **`GetRealWeaponLength()` already returns metres** — its body is the item XML's centimetre
  value divided by 100. The code multiplied by 0.01 a second time, which turned a 1.1 m sword
  into 0.011. Features 8 and 13 had therefore never executed at all, and feature 4's spacing
  was not merely inert but inverted: every weapon in the game clamped to the minimum, telling
  every soldier to close to the tightest allowed distance.
* **A re-entry counter decremented in a postfix** — see *Why there is also a Finalizer*. One
  exception killed seven features for the session.
* **Feature 6b parks sheltering archers behind their own infantry, and feature 7c refuses to
  shoot through friendly formations.** Together they guaranteed permanent silence: taking
  shelter meant never firing again. Archers now arc over allies beyond `FriendlyLaneFlatRange`,
  which is also what they did historically.

The remaining known-open items are two bounded performance concerns, deliberately left until
there is a real battle to measure rather than optimised blind. See *Honest caveats*.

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
| 11 | **Morale, and the moment a line breaks** — deaths nearby, a fallen captain and enemies on the flank drain morale; a living captain steadies. Battles end when a side runs, not when it dies | **no** | `Combat/MoraleController.cs` |
| 12 | **Cavalry that does not stand and die** — charge, ride clear once the momentum is gone, re-form, charge again. A pursuit is never interrupted | **no** | `Tactics/CavalryCycleController.cs` |
| 13 | **The spear against the horse** — against a rider the spear stays out at every distance and the man plants himself, which is what the engine needs before it will brace him | **no** | `Combat/MeleeIntentController.cs`, `Weapons/WeaponChoiceController.cs` |
| 14 | **The melee stops being a ball** — each man claims one opponent and keeps him, an enemy takes at most a couple of attackers, and men with nobody free hold their place instead of shouldering in. Ten fights spread over the ground, not a scrum | **no** | `Combat/EngagementController.cs` |
| 15 | **Cavalry goes around its own infantry** — the straight line to a destination is tested against friendly formations and slid past the nearer edge; squadrons re-form on the wing rather than behind the friendly centre | **no** | `Tactics/CavalryRouting.cs` |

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

Features 2, 4 (weapon reach), 8, 9, 10 and 13 all land here.

### 2. `TaleWorlds.MountAndBlade.TacticComponent.TickOccasionally()`

`TeamAIComponent.Tick()` forwards to the current tactic's `TickOccasionally()`. That is the
native "commander re-thinks" beat, so the postfix runs *after* the native tactic has issued its
orders for the beat — our orders land on top without suppressing the base decision. Applied to
the base body **and** every loaded override (16 on a plain install: `TacticCharge`,
`TacticFullScaleAttack`, `TacticDefensiveLine`, the siege tactics, and so on).

Features 1, 6, 7, 11 (its flank/captain half), 12 and 15 all land here.

Order matters inside the postfix: **feature 12 runs first**, because it decides whether a
squadron is riding clear this beat, and feature 1's pincer then asks it (`OwnsMovement`) before
issuing a movement order of its own. Two controllers aiming the same cavalry on the same beat
is how you get squadrons that jitter in place.

Feature 15 is not a controller of its own but a helper both cavalry controllers call before
issuing any movement order, so no destination is ever sent without first being cleared of our
own infantry.

### 3. No third patch: the casualty hook is an override, not a patch

Feature 11's death shock rides on `MissionBehavior.OnAgentRemoved`, which the mission logic
already overrides. It runs *before* the per-agent cleanup, while the fallen agent still has a
position, a team and a formation to locate the shock with.

### Why there is also a Prefix, and a Finalizer

Every implementation in a hierarchy is patched, because virtual dispatch could land on any of
them. But a derived method that calls `base.Xxx(...)` would then fire our postfix **twice** for
one logical call — and the spacing term is multiplicative, so it would be applied squared. The
prefix does nothing but increment a `[ThreadStatic]` re-entry counter; only the outermost
postfix does work. (`[ThreadStatic]` because Bannerlord refreshes some agent stats on engine
worker threads.)

**The decrement lives in a Finalizer, and this is not a stylistic choice.** Harmony does not run
a postfix when the original method throws. With the decrement in the postfix, a single exception
anywhere in any implementation — ours, the base game's, or a completely unrelated mod's override
— leaked the counter by one, permanently. It then sat at 1, every later call concluded "I am a
nested call" and returned, and the postfix never applied anything again for the rest of the
session. Seven features died together, silently, with the log showing nothing but the one
original exception. A finalizer runs on both the normal and the exceptional path, so that is
where the decrement belongs.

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
| intent | `MeleeIntentController` (9, 10, 13) | hesitation, aggression, guard, counter |

**A controller must never write another group's fields.** This is not stylistic: the store
originally exposed a single whole-struct `Set()`, and the moment a second controller started
using it, every write silently reset the other controller's values to neutral.

Feature 14 needs nothing from the store — it works through target selection and the detach
flag, not through `AgentDrivenProperties`. Where it does interact with feature 4, it does so by
being **asked**: `SpacingController` calls `IsInSettledDuel` and suppresses its side-stepping
bias for a man already paired off, because circling your opponent is itself part of what makes
a melee look like a whirlpool. A read across the boundary, never a write.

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

* **Features 16–23 have never been in a battle.** Compiling and passing review is not evidence
  that they do anything. Treat their described behaviour as intent, not as fact. Features 1–15
  have earned the description: every one of them moved a counter in a 1,300-agent field battle.
* **Two of tonight's ideas failed in that battle and are switched off**, which is the clearest
  illustration of the point above. `AIAttackOnDecideChance` copied from Realistic Battle Mod
  turned the melee into two ranks watching each other, because RBM has no hesitation feature and
  this mod does. And the first version of feature 16 pushed men away from the centre of their own
  crowd — which in a melee is *behind* them — so the two sides drifted apart and stopped
  engaging. Both compiled. Both passed review. Both were wrong.
* **Bracing a spear cannot be commanded, and feature 13 does not claim to.** `CanPerformBrace()`
  is read-only, the flag behind it is engine-private, `PreferBracerUnitsOnFront` is a private
  predicate the engine already applies itself, and the schiltron arrangements exist as classes
  but are not reachable through `ArrangementOrder` (the enum has eight entries and none of them
  is a schiltron). So bracing stays the engine's decision. What feature 13 does is stop this mod
  from *preventing* one — feature 8 as first written had a spearman drop his spear for a sword
  when a rider closed inside the point, which is backwards against cavalry and guaranteed the
  engine would never brace him — and hold the man in the posture that allows one.
* **Feature 11 never calls `Panic()` or `Retreat()`.** It moves the engine's own morale value
  and lets the engine's thresholds decide who breaks and when. A rout produced this way is
  therefore indistinguishable from a vanilla rout, and any other mod reading morale still sees
  a coherent number. The flip side is that its effect is indirect: if the engine's thresholds
  are generous, a lot of morale drain may produce no visible break at all.
* **Feature 12 judges a charge by speed, not by a timer.** In contact and below
  `SpentChargeSpeed` means the momentum is gone. A timer would pull a charge out while it was
  still cutting through. A pursuit — local enemy power far below ally power — is never
  interrupted, because riding down a broken enemy is what cavalry is for.
* **Feature 14 takes two things from the engine and must give them back.**
  `SetAutomaticTargetSelection(false)` means the engine stops picking a replacement when a
  target dies, and `SetDetachableFromFormation(false)` means a man will not leave his slot. A
  man left in the second state would never move again for the rest of the battle. Both are
  restored along all five exit paths (new choice, opponent died, he died, the pass gave up,
  mission ended). The `paired` counter is the check: if it climbs and never falls, something
  is not being released.
* **Feature 15's detour is emergent, not a planned route.** Orders are re-issued every
  formation beat and re-cleared from wherever the squadron now stands, so the path bends around
  an obstacle without anybody storing a route. That is deliberate — there is no waypoint state
  to keep in sync or leak between battles — but it also means the mod never guarantees a clear
  path, only that each individual order is better than a straight line through friendly ranks.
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

**`ModuleData\tactical_warfare_ai.txt`** — plain `key = value`, read once at game start. It is
the only way to change anything. 127 keys; every one is verified to have a matching parser case,
because a setting without one is silently ignored.

**The in-game MCM page is READ ONLY** (*Options → Mod Options → Tactical Warfare AI*). It lists
the fifteen features with what each does and whether it is on, plus the performance model. Every
property there has a setter that deliberately discards what it is given.

That is a deliberate design decision, not a missing feature. Several features borrow engine state
for the duration of a battle — automatic target selection switched off on an agent, a formation
put on hold-your-fire, a man pinned to his slot in the line — and each is handed back along a
path that only runs *while that feature is enabled*. Live toggles therefore stranded that state
permanently: archers that never fired again, men swinging at a corpse, soldiers frozen in place.
Three separate critical defects, all the same shape. Freezing the settings for the session does
not paper over them; it deletes the transition that caused them.

Changes take effect the next time the game starts.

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
| `intentRefreshes` | 9, 10 and 13 combined |
| `moraleShocks`, `captainLosses`, `flanked`, `steadied` | 11 — morale |
| `cavWithdrawals`, `cavRecharges` | 12 — cavalry cycle |
| `spearsHeld`, `bracing` | 13 — spear vs horse |
| `duels`, `heldInLine`, `pileOnBlocked`, `paired` | 14 — engagement pairing |
| `cavDetours`, `cavUnreachable` | 15 — cavalry routing |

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
