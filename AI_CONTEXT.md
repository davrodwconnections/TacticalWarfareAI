# AI context

## Read `CLAUDE.md` — it is the authority, and this file does not replace it

[`CLAUDE.md`](CLAUDE.md) is the accumulated hard-won knowledge of this codebase. **Most of it
exists because something silently broke first.** It holds the seven traps, the architectural
rules, the feature checklist and the verified status table. If this file and `CLAUDE.md` ever
disagree, `CLAUDE.md` wins.

This file adds only what `CLAUDE.md` does not cover: orientation, and how to behave here.

## The single most important fact about this project

**"It compiles" proves nothing, and "it passed review" proves nothing.**

The worst failure mode here is a feature that builds cleanly, logs no error, and does absolutely
nothing — because a battle test cannot distinguish that from "it ran and had no visible effect".
It has happened repeatedly:

- A units mistake (metres vs centimetres) made features 8 and 13 never execute once, and made
  feature 4 do the exact opposite of its intent.
- A counter decremented in a postfix instead of a finalizer leaked on the first exception, and
  **seven features died together** for the rest of the session with nothing in the log.
- Feature 23 was patched onto a parameter name the engine does not use, so nothing was patched at
  all.

**A feature is only real when its counter has moved in a real battle.** That is the standard this
project holds itself to, and it is why the README distinguishes "observed" from "compiles".

## Do not declare a feature dead from a log sample

The counters are **rare events, not rates**, and they reset at every heartbeat. Feature 7 was
declared broken on a sample that missed all four heartbeats it fired in; feature 12 was declared
broken after 12 heartbeats and fired on the 13th. **Both were reported to the user as fact and
then retracted.**

Since v2.4.0 the mod sums them itself — read `---- battle totals ----` first, per-heartbeat lines
second. A zero in the totals is worth investigating; a zero in four sampled heartbeats means
nothing.

## Rules

1. **Verify the game API by reflection before writing code against it.** Do not assume a method
   exists or what units it returns. Decompile with `ilspycmd` when semantics matter — that is how
   the metres/centimetres question was finally settled.
2. **Postfixes only.** Never skip or replace an original. Removing the module must restore vanilla
   exactly.
3. **Re-entry counters decrement in a finalizer**, never a postfix. Harmony does not run a postfix
   when the original throws.
4. **Weapon reach is in metres everywhere.** Never "convert" the return of
   `GetRealWeaponLength()` — it has already divided by 100.
5. **A controller writes only its own `AgentTuningStore` group.** New features that affect
   aggression or guard feed `MeleeIntentController`; they do not get their own write.
6. **Adding a feature means adding its flag to one of the three routing properties** in
   `TwaSettings`. No gate anywhere else may test individual flags to decide whether to run.
7. **Any new feature that holds a formation still goes in `FormationReactionController.HoldsPosition`.**
8. **Walk every new feature against every other feature** touching the same agent, formation or
   engine property. Ask specifically: *can the other feature put this one in a state where its
   trigger can never fire?* Two shipped features have died exactly that way.
9. **Never modify the player's agent or a player-commanded formation.**
10. **No allocation in the hot path, no LINQ, no linear scans of `Mission.Agents`.** The
    performance contract is that cost is constant regardless of battle size.
11. **Do not copy a tuning number from another mod** without listing what in *this* mod already
    pushes the same behaviour. Copying RBM's `AIAttackOnDecideChance` collapsed combat into "a
    children's game", because RBM has no hesitation feature and this mod does.
12. **Build with 0 warnings.** That is the standard, not an aspiration.

## Facts that look like defects but are not

| Thing | Why |
|---|---|
| **The MCM page is read-only**, every setter named `Discard` | Live toggles caused three critical defects of identical shape: turning a feature off mid-battle stranded borrowed engine state, because every restore path only ran while that feature was enabled. Freezing settings for the session deletes the transition rather than papering over it |
| **Feature 16 is off by default despite a huge counter** | Its counter moving *more* than almost any other is exactly what was wrong: 19,974 pushes against 3,876 duels — five shoves per fight, i.e. a steady sideways force on the whole army |
| **`EnableAttackOnDecide` and `EnableDifficultyScaling` default off** | Both failed in real battles. Reasons are written where each setting is defined |
| **Fatigue and composure are separate stores** | Two different clocks — minutes vs seconds. Folding one into the other produces nonsense |
| **Load order is not declared in `SubModule.xml`** | Patches apply via a subclass scan at `OnBeforeInitialModuleScreenSetAsRoot`, which sees every loaded mod regardless of order. Declaring `ModulesToLoadAfterThis` for mods that may not be installed makes the launcher refuse to enable this one |
| **The dependency id is `Sandbox`, not `SandBox`** | A dependency on a misspelled id reads as a missing module and the launcher refuses |
| **`referencia/` contains other mods' source** | Read-only, for comparison (RBM, CCC). Not compiled, not shipped. Do not modify anything in there |

## Critical dependencies

- **Bannerlord v1.4.7 assemblies**, from
  `D:\SteamLibrary\steamapps\common\Mount & Blade II Bannerlord\bin\Win64_Shipping_Client`.
- **HarmonyLib 2.4.2.248** via the `Bannerlord.Harmony` module.
- **MCM `v5.12.2`** — declared so it loads first, but treated as optional in code
  (`McmIntegration`), falling back to the text config.

## Constraints

- **No automated tests, and none are possible** — everything needs the live game. Verification is:
  build → install → fight a battle → read the totals block.
- **Sieges are untested entirely.**
- Settings are read **once at load** and are immutable for the session, by design.
- The `.txt` config and `TwaSettings`' parser must be kept in step; a setting without a parser case
  is silently ignored. `CLAUDE.md` has the cross-check command.

## Instructions for future AI work here

1. **Read `CLAUDE.md` end to end before your first change.** Every rule in it was paid for.
2. **Follow the ten-step feature checklist** in `CLAUDE.md`. Skipping step 4 or step 6 produces a
   feature that is silently dead — which has happened twice.
3. **Never report a feature as working, broken, or verified without the battle-totals evidence.**
   State plainly when something has only been compiled.
4. **When something contradicts the README's status header, trust `CLAUDE.md`** — the README's
   header is stale (see `TASKS.md`).
5. The skill `twa-add-feature` encodes the wiring checklist; use it when adding a feature.
