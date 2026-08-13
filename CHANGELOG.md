# Changelog

Notable changes. Format loosely follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/). The authoritative version is in
`SubModule.xml`.

In this project a feature is only "shipped" once its counter has moved in a real battle; entries
below say which.

## [Unreleased]

### Added
- Standardised project documentation: `PROJECT.md`, `ARCHITECTURE.md`, `AI_CONTEXT.md`,
  `TASKS.md` and this changelog. `CLAUDE.md`, `COMO-TRABAJAR.md` and `README.md` are unchanged —
  `AI_CONTEXT.md` points at `CLAUDE.md` as the authority rather than restating it. — 2026-08-13

### Documented (no code change)
- **`README.md`'s status header is stale**: it says v2.4.1 with 24 features and 15 proven, while
  its own table lists 26, `SubModule.xml` says v3.0.0, and `CLAUDE.md` records 1–25 as observed.
- `src/TacticalWarfareAI/SubModule.cs` carries uncommitted changes (+33/−12).

## v3.0.0 — 2026-08-02

### Added — `61b2c8e`
- **Feature 26: formations decide for themselves** — press, hold, go round a busy flank, close up,
  or give ground. Defaulted **off** in `b460c5e`, because it is an experiment and has never run in
  a real battle.

### Removed — `61b2c8e`
- **Feature 16 (elbow room) withdrawn.** Measured over one battle: 20,688 crowded, 19,974 pushes,
  3,876 duels — 96.5% of men examined were judged crowded, five shoves per fight. It was never a
  relief valve; it was a continuous sideways force on almost the whole army, and the report from
  the battlefield was "they stay apart, they do not fight". Two earlier fixes aimed at the wrong
  thing (push direction, then push distance). The real faults: five allies within 4 m is ordinary
  formation density, not crowding; normalising a vector after stripping its backwards component
  turns a noise-sized remainder into a full-sized shove in an arbitrary direction; and
  `SetTargetPosition` competes with the engine's own walk toward the enemy. **That third fault is
  why feature 26 exists.**

## 2026-08-01

### Added — `2d0691f`
- **Feature 25: composure.** A man beaten off balance fights cautiously and the men around him turn
  on him. Runs on **seconds**, deliberately independent of fatigue, which runs on minutes.
  Observed at `postureEvents` 2,875 — alive, and undertuned at ~1% of men crossing the threshold.
- Three defects the first live battle exposed, fixed in the same commit.

### Verified
- **Features 1–25 observed moving their counters** across two 1,300-agent custom field battles,
  zero errors in either. Features 19–24 had each been declared "probably dead" at some point on
  the strength of a handful of heartbeats, before a whole-battle sum showed them firing.

## 2026-07-29 — `7fb357c`

- RBM compatibility notes, and module data updated.

## 2026-07-28

### Added — `0310099`
- **`CLAUDE.md`**: the seven traps that had already cost working features, the architectural rules
  that prevent them, the ten-step feature checklist, and the verified-status table. Written because
  every one of those traps compiled cleanly, logged nothing, and made a feature do nothing at all.

### Changed — `b13dc9e`
- **Settings are immutable at runtime; the MCM page became a read-only display.** Live toggles had
  produced three separate critical defects of identical shape — turning a feature off mid-battle
  stranded borrowed engine state, because every restore path only ran while that feature was
  enabled. Freezing for the session deletes the transition rather than papering over it.
- The review round fixed.

## 2026-07-27

- **Features 14–15** (`33fffc1`): the melee stops being a ball; cavalry rides around its own line.
- **Features 11–13** (`8bb01b8`): morale, the cavalry charge cycle, spear versus horse.
- README brought up to date with the first ten features (`dbea6e4`).

## v1.0.0 — 2026-07-27 — `2bb3f97`

Initial release: combat AI overhaul for Bannerlord 1.4.7, features 1–10 — formation reactions,
skill-driven blocking, deliberate targeting, room to swing, fatigue, high ground and shelter, fire
discipline, weapon switching, hesitation, and reading the opponent. Two Harmony targets, postfix
only, patched across every loaded subclass.
