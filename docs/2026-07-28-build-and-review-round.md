# Build and review round — 2026-07-27/28

A record of what was built, what broke, and why. Written because three of the defects found here
were invisible: they compiled cleanly, logged nothing, and simply made a feature do nothing.
Knowing *how* they hid is worth more than knowing that they existed.

---

## What was built

Features 6 through 15, taking the mod from five features to fifteen. The stated goal throughout
was **combat that resembles how melee actually worked**, not how games usually depict it.

| # | Feature | The historical idea behind it |
|---|---|---|
| 6 | Positioning and terrain | Archers want height and a line to stand behind |
| 7 | Fire discipline | Volleys at effective range, concentrated, not through your own men |
| 8 | The right weapon for the moment | Sidearms existed because a spear is a stick at close quarters |
| 9 | Fear, and the gap between lines | Lines closed to weapon distance and stopped; fighting came in surges |
| 10 | Reading the opponent | You fight a spear differently from a shield |
| 11 | Morale and breaking lines | Battles ended when a side ran, not when it died |
| 12 | Cavalry that does not stand and die | Charge, ride clear, re-form, charge again |
| 13 | The spear against the horse | The one case where "he's inside my point" is the wrong conclusion |
| 14 | The melee stops being a ball | Ten men fighting pair off; they do not form a scrum |
| 15 | Cavalry routes around its own men | Armies deployed cavalry on the wings for a reason |

Two things were investigated and honestly reported as **not possible** rather than faked:

* **Forcing a spear brace.** `CanPerformBrace()` is read-only; the field behind it is private and
  the engine owns the decision. `PreferBracerUnitsOnFront` is a private predicate the engine
  already uses, not a switch. Schiltron formations exist as classes but are unreachable — the
  arrangement enum has eight entries and none is a schiltron. Feature 13 was rebuilt around what
  *is* controllable: keep the spear in hand, stand still, face the rider. Those are the
  conditions the engine needs before it will brace on its own — and the mod had been actively
  preventing all three.
* **Reading AIInfluence's implementation.** Its assembly is obfuscated (`Illegal tables in
  compressed metadata stream`). Rather than guess at compatibility, a runtime probe was added
  that asks Harmony who else patched each method we patch, and logs it as `compat:` lines.

---

## The review round

An adversarial review raised 50 findings against v1.2. Roughly half were rejected on
verification. The rest were fixed. Three deserve recording in full.

### The metres/centimetres trap — features 8 and 13 had never run, and feature 4 was inverted

`WeaponComponentData.GetRealWeaponLength()` looks like it returns the item XML's weapon length.
It does not; its body already divides by 100:

```csharp
return (float)WeaponLength * 0.01f + Vec3.DotProduct(Frame.rotation.u, Frame.origin);
```

The code multiplied by `0.01f` a second time. A 1.1 m sword became 0.011.

* In `WeaponChoiceController`, the guard `if (reach < 0.2f) return false;` on the next line
  therefore rejected **every weapon in the game**. Features 8 and 13 had never executed once.
* In the stat postfix, `reach / ReferenceWeaponReach` was `1.1 / 110` = 0.01, which clamped to
  `MinSpacingFactor`. Feature 4 was not inert — it was *inverted*, telling every soldier in the
  game to close to the tightest allowed distance, the exact opposite of its purpose for
  polearms.

Settled by decompiling the method rather than reasoning about it. The whole mod now works in
metres, and `ReferenceWeaponReach` moved from `110` to `1.10`.

**This is the reason the "verify the API by reflection, decompile when semantics matter" rule
exists.** Both usages were internally consistent and plausible; only the actual body was
decisive.

### A postfix that Harmony skips — seven features died on one exception

Re-entry was counted by incrementing in a prefix and decrementing in the postfix. Harmony does
not run a postfix when the original throws.

Trace:

* Normal: prefix `0→1`, postfix `1→0`, applies. Correct.
* Exception in the original: prefix leaves the counter at 1; the postfix is skipped.
* Next call: prefix `1→2`, postfix `2→1`, and `1 > 0` means "I am nested" — returns without
  applying. Forever.

The defensive guard (`if (_depth > 8) _depth = 0;`) never fired, because a stuck counter
oscillates between 1 and 2 rather than growing. One exception anywhere — including from an
unrelated mod's override of the same virtual method — killed features 2, 4a, 5, 8, 9, 10 and 13
for the rest of the session, with nothing in the log but the original exception.

The decrement now lives in a **finalizer**, which runs on both the normal and exceptional paths.

### Two correct features combining into a dead one

* **6b + 7c.** Feature 6b parks sheltering archers 22 m behind their own infantry. Feature 7c
  refuses to shoot through a friendly formation. Geometrically, taking shelter guaranteed
  permanent silence. Also historically wrong — archers arced volleys over their own line as a
  matter of course. Fixed by only treating allies within `FriendlyLaneFlatRange` as blocking.
* **14 + 13.** Feature 14 pairs foot soldiers off. Feature 13 asked "is there cavalry?" by
  looking at whoever the man was fighting — so a spearman paired with a footman reported no
  cavalry and dropped his spear exactly as a charge arrived. Feature 13 now watches for mounted
  enemies independently.

---

## The design decision that deleted three critical defects

Three of the review's critical findings were the same shape: **turning a feature off mid-battle
stranded engine state permanently.**

Several features borrow state for the duration of a battle — automatic target selection switched
off on an agent, a formation put on hold-your-fire, a man pinned to his slot in the line — and
each is handed back along a path that only runs *while that feature is enabled*. The results
were archers that never fired again, men swinging at a corpse, and soldiers frozen in place.

The MCM page was made **read-only**. Settings are read once from the text file at load and are
constant for the session. This does not paper over the three defects; it removes the transition
that caused them. The page now lists the fifteen features and what each does.

---

## Other fixes worth remembering

* **Three hand-maintained lists of feature flags** gated the mod's entry points. Twice a new
  feature was missing from one and was silently dead when enabled alone. Replaced with three
  routing properties living next to the flags themselves.
* **Morale used one throttle for both teams.** Whichever army's tactic ticked first each interval
  consumed the slot and starved the other. Invisible in the counters, which sum across teams.
* **The agent budget was spent on horses.** `AgentsPerPass` means "men examined", but every agent
  the cursor landed on cost a slot — including mounts, roughly a third of the list in a cavalry
  battle. A mounted army received a third less AI than a foot army from the same budget.
* **Disarm paths abandoned borrowed state:** firing orders never released, squadrons frozen
  mid-withdrawal, tuning biases left applied with nothing running to revisit them.
* **Feature 10's anti-shield play was dead code.** It lowered aggression against a facing shield
  and relied on a side-step that features 4 and 14 deliberately suppress in settled duels — the
  exact state it fires in. So it produced passivity with no way through. It has its own channel
  in the tuning store now.
* **Spearmen hesitated permanently.** "Committed to the fight" was a fixed 2.6 m, but feature 4
  makes a spearman stand *further out* by design, so he never crossed the threshold. Now measured
  against his own weapon's reach.
* **The installer nearly reintroduced the metres bug.** It preserves the player's config across
  reinstalls, which is right — except when a setting's units change. It kept
  `ReferenceWeaponReach = 110` and the freshly fixed bug came straight back on the next launch.
  Caught during install verification. The config now carries a `ConfigSchema` line the installer
  checks.

---

## Status at the end of this round

* **Features 1–5**: observed working in a real battle.
* **Features 6–15**: compile, reviewed, **never run in a battle.**

Two performance findings were left open on purpose — a scoring loop that scales with the number
of enemies in missile range, and a cost spike when many men die in one frame. Both are bounded,
and optimising them without a single measurement from a real battle would be guessing.

The lesson this round paid for: **compiling and passing review is not evidence that a feature
runs.** Three features in this mod were dead the entire time they were considered finished. The
`pass stats:` heartbeat counters exist so that question has an answer.
