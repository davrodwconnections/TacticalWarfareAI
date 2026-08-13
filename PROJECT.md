# Tactical Warfare AI

A combat-AI overhaul for **Mount & Blade II: Bannerlord v1.4.7**, built with HarmonyLib.

The design goal is a melee that behaves the way pre-modern combat actually did: men who tire, who
are afraid, who carry a sidearm for a reason, and who use the ground.

## Status

| | |
|---|---|
| **Version** | **v3.0.0** (`SubModule.xml`) |
| **Features** | 26 defined; **1–25 observed moving their counters in real battle**, 26 never has |
| **Withdrawn** | Feature 16 (elbow room) — off by default, see below |
| **Off by default after failing in battle** | `EnableAttackOnDecide`, `EnableDifficultyScaling`, feature 26 |
| **Sieges** | **Untested entirely** |
| **Build standard** | `dotnet build -c Release`, 0 warnings |
| **Uncommitted** | `src/TacticalWarfareAI/SubModule.cs` (+33/−12) |

> **`README.md`'s status header is stale.** It says "v2.4.1, 24 features, 15 of them proven in
> battle" while listing 26 in its own table; `SubModule.xml` says v3.0.0 and `CLAUDE.md` records
> features 1–25 as observed. **`CLAUDE.md` is the current record.** Left unedited — see `TASKS.md`.

## Evidence, not assertion

This project distinguishes sharply between *a feature compiles* and *a feature ran*. That is not
pedantry: its three signature failures each compiled cleanly, logged nothing, and did nothing.

Every feature therefore has its own switch, its own read-only MCM row, and **its own counter in the
log heartbeat**. Since v2.4.0 the mod prints `---- battle totals ----` at the end of each battle:
every counter summed across the whole battle, plus an explicit list of the ones that never moved.

Features 1–25 were observed across two 1,300-agent custom field battles on 1 August 2026, with zero
errors in either.

## Requirements

- Mount & Blade II: Bannerlord **v1.4.7**
- `Bannerlord.Harmony`
- `Bannerlord.MBOptionScreen` (MCM) `v5.12.2` — declared so it loads first; the code treats it as
  optional and falls back to the text config
- .NET Framework 4.7.2 (`net472`), x64, and the .NET SDK for `dotnet build`

## Build and install

Builds **stage into the project**; they do not touch the game.

```bash
dotnet build -c Release
```

That produces `Modulo-listo\TacticalWarfareAI\`. To install it:

```bash
powershell -File "Instalar-en-el-juego.ps1"
```

To go straight into the game, skipping the look-before-you-replace step:

```bash
dotnet build -c Release -p:DeployToGame=true
```

The installer **preserves the player's config across reinstalls** — except when `ConfigSchema` in
the file differs from the shipped one. Bump `ConfigSchema` whenever a setting's units or meaning
change; this exists because preserving an old config after the centimetres→metres fix reintroduced
the bug on the next launch.

## Configuration

`ModuleData/tactical_warfare_ai.txt`, read **once at load**. The MCM page is a read-only display —
every property has a setter named `Discard`, deliberately (see `AI_CONTEXT.md`).

A setting without a parser case in `TwaSettings` is silently ignored; `CLAUDE.md` carries a
one-liner that cross-checks both directions.

## Verifying a battle

`Documents\Mount and Blade II Bannerlord\Logs\TacticalWarfareAI.log`

1. **Read `---- battle totals ----` first.** A zero there is worth investigating.
2. Then `pass stats:` per-heartbeat lines. **A zero in a handful of heartbeats means nothing** —
   these are rare events, not rates, and the counters reset every heartbeat.
3. `compat:` lines at startup list which other mods patch the same methods.
4. `VerboseLogging = true` for per-decision detail.

## Technologies

C# / .NET Framework 4.7.2 · HarmonyLib 2.4.2.248 · TaleWorlds Mission, Agent and Formation APIs ·
MCM (optional) · PowerShell installer · plain-text configuration.

## Structure

```
TacticalWarfareAI/
├─ CLAUDE.md                    THE technical authority — read it before changing anything
├─ COMO-TRABAJAR.md             The work cycle, in Spanish, for the owner
├─ README.md                    Player-facing feature list (status header is stale)
├─ SubModule.xml                Manifest: id, v3.0.0, dependencies
├─ Instalar-en-el-juego.ps1     Copies Modulo-listo into the game, preserving config
├─ ModuleData/…txt              All tuning, read once at load
├─ docs/                        Dated working notes (build rounds, RBM compatibility)
├─ registros/                   Battle logs kept as evidence
├─ referencia/                  Read-only copies of RBM and CCC for comparison
└─ src/TacticalWarfareAI/
   ├─ Core/          Settings, stores (tuning, fatigue, posture), Harmony targets, log
   ├─ Patches/       The four patched engine methods
   ├─ Combat/        Melee intent, engagement, morale, crowd relief
   ├─ Tactics/       Formations, cavalry cycle, fire discipline, positioning, mindset
   ├─ Spacing/       Formation and duel spacing
   ├─ Targeting/     Target priority
   ├─ Terrain/       Terrain sampling
   ├─ Weapons/       Weapon choice
   └─ Missions/      Mission logic, reset and teardown
```

## Roadmap

Two things are named as next, both in `CLAUDE.md`:

1. **Verify feature 26 in a real battle** — it has never run in one, and this project's history is
   the argument for why that matters.
2. **Verify siege behaviour.** Fire discipline and feature 4's formation-spacing half now run in
   sieges; nothing has been observed there.

Feature 25 (composure) is **alive and undertuned** — only ~1% of men ever crossed its threshold.

## Documentation

- [`CLAUDE.md`](CLAUDE.md) — **the authority.** Traps, architecture, feature checklist, status
- [`COMO-TRABAJAR.md`](COMO-TRABAJAR.md) — the build/install/verify cycle in plain Spanish
- [`ARCHITECTURE.md`](ARCHITECTURE.md) — an orientation map; `CLAUDE.md` has the detail
- [`AI_CONTEXT.md`](AI_CONTEXT.md) — points at `CLAUDE.md` and adds what it does not cover
- [`TASKS.md`](TASKS.md) — open work, verification debt, known-stale documentation
- [`CHANGELOG.md`](CHANGELOG.md) — version history
- [`docs/`](docs/) — dated working notes
