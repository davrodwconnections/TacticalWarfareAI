# Tasks

Priorities: **P1** wrong or misleading now, **P2** unverified or costs time, **P3** tidiness.

## In progress

- **[P2] `src/TacticalWarfareAI/SubModule.cs` has uncommitted changes** (+33/−12) in the working
  tree. Not committed, and no note records what they are for.

## Open — verification debt (the important kind here)

- **[P1] Feature 26 has never run in a real battle.** It is defined, wired, reviewed and
  **off by default** for exactly that reason. `mindsetDecisions` and `weightsScaled` have never
  moved. In this codebase compiling and passing review is not evidence — traps 1, 2 and 4 in
  `CLAUDE.md` are the proof. Verify it in a 1,300-agent field battle and read the totals block.
- **[P1] Sieges are untested entirely.** Until v1.5.0 four `if (!mission.IsFieldBattle) return;`
  guards switched features 6, 7, 12 and 15 off. The cavalry ones are correct — there is no cavalry
  in a siege — but fire discipline and feature 4's formation-spacing half now run there and
  nothing has been observed. `EnableSiegeFireDiscipline` is the only thing ever asked to run in one.
- **[P2] Feature 25 (composure) is alive and undertuned.** `postureEvents` reached 2,875, but only
  ~1% of men ever crossed the threshold. It works and barely matters at current values.

## Open — documentation

- **[P1] `README.md`'s status header is stale.** It reads "v2.4.1, 24 features, 15 of them proven
  in battle" and says features 16–23 have never run — while its own table lists 26 features,
  `SubModule.xml` says **v3.0.0**, and `CLAUDE.md` records **features 1–25 observed** with only 26
  outstanding. Anyone reading only the README gets both the version and the verification status
  wrong. Left unedited here; it is the owner's player-facing file.
- **[P3] Version lives in two places** — `SubModule.xml` (`v3.0.0`) and the README's header. They
  have already drifted.
- **[P3] `docs/` notes are dated but unindexed** (`2026-07-28-build-and-review-round`,
  `2026-07-29-rbm-compatibility`, `2026-08-01-noche`). Fine at three; a short index would help at ten.

## Known limits (by design)

- **The MCM page is read-only.** Live toggles produced three critical defects of identical shape;
  freezing settings for the session removes the transition rather than handling it.
- **Settings are read once at load** and cannot change mid-session.
- **Feature 16 is withdrawn and off by default.** Its counter moved more than almost any other,
  which is precisely what was wrong with it: five shoves per duel fought. Read the class comment
  before ever re-enabling it.
- **`EnableAttackOnDecide` and `EnableDifficultyScaling` are off** after failing in real battles.
- **Postfix-only, no replacements** — removing the module restores vanilla exactly. That rules out
  any feature needing to suppress base-game behaviour outright.
- **CPU cost is constant regardless of battle size** — bigger battles revisit each man less often
  rather than costing more. Any feature needing to touch every agent every tick does not fit.

## Technical debt

- **No automated tests, and none are possible.** Everything requires the live game. Verification is
  build → install → fight → read `---- battle totals ----`.
- **Four Harmony targets across foreign subclasses.** Other mods patching the same methods are
  reported in the `compat:` startup lines; a foreign transpiler or a bool-prefix that skips the
  original would be a real problem, and nothing detects that automatically.
- **Config and parser must be kept in step by hand** — a setting without a parser case is silently
  ignored. `CLAUDE.md` has a one-line cross-check; nothing runs it automatically.
- **`referencia/` holds 167 files of other mods' source** (RBM, CCC) for comparison. Useful, and it
  is most of the repository by file count.
- **`registros/` keeps battle logs as evidence.** Deliberate — they are the only regression record —
  but nothing curates them.

## Completed

- **v3.0.0** (`61b2c8e`): formations get a vote (feature 26), feature 16 withdrawn.
- **Feature 26 defaulted off** (`b460c5e`) — an experiment, not a shipped feature.
- **Feature 25 (composure) plus three defects the first live battle exposed** (`2d0691f`).
- **RBM compatibility notes** (`7fb357c`).
- **`CLAUDE.md` written** (`0310099`) — the seven traps, the architecture rules, the feature
  checklist and the verified-status table.
- **Settings made immutable at runtime** (`b13dc9e`), after live toggles caused three critical
  defects of the same shape.
- **Features 14–15**, 11–13, and the original 1–10 (`33fffc1`, `8bb01b8`, `2bb3f97`).
- **Battle-totals block since v2.4.0** — the mod now sums its own counters across a battle and
  names the ones that never moved, which is what stopped features being declared dead from a
  log sample.
- **Features 1–25 observed in real battle**, across two 1,300-agent custom field battles on
  1 August 2026, zero errors.
- Standardised project documentation (2026-08-13).
