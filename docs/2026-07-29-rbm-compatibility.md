# Running alongside Realistic Battle Mod — 2026-07-29

What RBM actually patches, where it collides with this mod, and who wins each collision.

Everything below was established by decompiling **RBM 4.3.0** and the game's own assemblies, not
from documentation or forum posts. Three claims that "everybody knows" about RBM turned out to be
wrong, and they are corrected here.

## How this was established, and how to redo it

```bash
ilspycmd "<rbm>/RBMAI.dll"     -o src/RBMAI     -r "<rbm>" -r "<gameBin>"
ilspycmd "<rbm>/RBMCombat.dll" -o src/RBMCombat -r "<rbm>" -r "<gameBin>"
ilspycmd "<SandBox module bin>/SandBox.dll" -o src/SandBox -r "<gameBin>" -r "<SandBox module bin>"
```

`<gameBin>` is the usual
`D:\SteamLibrary\steamapps\common\Mount & Blade II Bannerlord\bin\Win64_Shipping_Client`.

Line numbers below refer to those decompiled single-file outputs. They are stable for RBM 4.3.0
and will drift on any other version — treat them as "look near here", and re-derive them from the
attributes rather than trusting them blindly.

Reflection over the assemblies via `Assembly.LoadFrom` was tried first and is **not** the way to
do this: the `AssemblyResolve` handler recurses when a TaleWorlds reference resolves to a
different version than the one requested, and the process dies with a `StackOverflowException`
rather than an error. Decompile and read the attributes instead.

## Scale, and the one number that matters

| | RBM 4.3.0 | this mod |
|---|---|---|
| Distinct game types patched | **78** | 2 |
| `[HarmonyPatch(typeof(...))]` sites | 148 | 2 |
| Transpilers | **0** | 0 |
| Prefixes that can skip the original | yes, several | none |

**Zero transpilers.** The README names a foreign transpiler as the case worth worrying about, and
RBM does not contain one. It is prefixes and postfixes throughout, which is the case our
blend-on-top design already handles.

## Corrections to what was previously assumed

1. **RBM does not replace the stat model with its own subclass.** It postfixes
   `AgentStatCalculateModel.SetAiRelatedProperties` (`RBMAI:2300-2308`). `HarmonyTargets`
   therefore does not find "RBM's stat model" as a separate implementation to patch, because
   there isn't one — and it does not need to.
2. **RBM has fatigue.** A posture/stamina system (`AgentStances`, `stamina/maxStamina`, config
   `postureEnabled`) scales handling, swing speed, reload speed *and the melee AI abilities*
   with exhaustion (`RBMAI:2481-2503`). This is the same idea as feature 5.
3. **RBM touches morale**, via a prefix on
   `AgentMoraleInteractionLogic.ApplyMoraleEffectOnAgentIncapacitated` (`RBMAI:9350-9354`).

## Execution order: we write last, by construction

From the game's own code (`SandBox.decompiled.cs`, v1.4.7):

```
SandboxAgentStatCalculateModel.UpdateAgentStats      :38180   <- our postfix attaches here
  └─ UpdateHumanStats                                :38184
       ├─ ...                                        
       ├─ SetAiRelatedProperties                     :38865   <- RBM's postfix attaches here
       └─ ... (the model keeps working)
  return                                              <- our postfix runs HERE
```

`SetAiRelatedProperties` is called *from inside* `UpdateHumanStats`, which is called from inside
`UpdateAgentStats`. RBM's postfix therefore completes well before ours starts.

**Consequence: for every driven property both mods write, ours is the value that reaches the
engine.** This is not luck — it follows from having hooked the outer method — but it does mean
the responsibility for coexisting sits with us, not with RBM. If a field should keep RBM's value,
we have to *not write it*; there is no ordering fix available to the player.

RBMCombat adds two more postfixes in the same call chain, both harmless and both earlier than
ours: `SandboxAgentStatCalculateModel.UpdateHumanStats` (`RBMCombat:3924`, sets one field) and a
second `SetAiRelatedProperties` postfix scoped to the player only (`RBMCombat:4676`).

## Collisions, one by one

### 1. Melee competence — feature 2

RBM assigns, by skill and shield state (`RBMAI:2332-2355`):
`AIBlockOnDecideAbility`, `AIParryOnDecideAbility`, `AIAttackOnDecideChance`,
`AIRealizeBlockingFromIncorrectSideAbility`, `AIDecideOnRealizeEnemyBlockingAttackAbility`,
`AIAttackOnParryChance`, `AIDecideOnAttackChance`, `AiDefendWithShieldDecisionChanceValue`,
`AiAttackCalculationMaxTimeFactor`.

Feature 2 writes the same fields and runs later, so it wins outright.

`MeleeSkillStrength` is exactly the right knob for this and behaves correctly here: it blends our
curve against *whatever the previous model produced*, which under RBM is RBM's curve rather than
vanilla's. `0` keeps RBM's duelling feel entirely; `EnableMeleeSkillScaling = false` does the same
more bluntly.

### 2. Fatigue — feature 5 (**the one to actually decide**)

RBM's posture block (`RBMAI:2481-2503`) multiplies down `HandlingMultiplier`,
`SwingSpeedMultiplier`, `ThrustOrRangedReadySpeedMultiplier`, `ReloadSpeed`, the accuracy
penalties, and then `AIRealizeBlockingFromIncorrectSideAbility`,
`AIDecideOnRealizeEnemyBlockingAttackAbility`, `AIAttackOnParryChance`, `AIDecideOnAttackChance`
and `AiAttackCalculationMaxTimeFactor` — all by a `Lerp` on its own stamina fraction.

Feature 5 then scales the feature-2 skill factor by *our* stamina, on top.

These do not conflict; they **compound**. Two independent exhaustion models, each unaware of the
other, applied multiplicatively to overlapping fields. Nothing breaks, but a tired man is
penalised twice and the curve is nobody's design.

Pick one: `postureEnabled = false` on RBM's side, or `EnableCombatFatigue = false` on ours.

### 3. Weapon choice — feature 8

RBM (`RBMAI:2460-2472`) runs its own 2.5 m `GetNearbyEnemyAgents` query and then assigns an
absolute value to **one** field per branch:

* enemies within 2.5 m → `AiWeaponFavorMultiplierMelee = 55`
* otherwise → `AiWeaponFavorMultiplierPolearm = 35`

That is feature 8's idea, implemented independently, with a hard-coded radius.

Our application is multiplicative over whatever is already there
(`Patches/AgentStatCalculateModelPatch.cs:282-296`), so the two compose rather than clobber. The
catch is the branch: RBM leaves the *other* field at its previous value, so what the engine
compares is `55 × ourMeleeFavor` against an untouched polearm figure, or an untouched melee figure
against `35 × ourPolearmFavor`. Our multiplier lands on a base that swings by a factor of ten
depending on which side of RBM's 2.5 m line the man is standing.

Feature 13 (keep the spear out against cavalry) is the case where this could actively fight us: a
rider closing to contact puts the man inside RBM's 2.5 m radius, RBM slams melee favour to 55, and
our polearm bias has to overcome that. If `spearsHeld` climbs in the log while spearmen still draw
swords against cavalry, this is the reason — and `AssertiveWeaponSwitch` is the answer, because it
wields directly instead of biasing.

### 4. Movement orders — features 1, 6, 12, 15

`Formation.SetMovementOrder` has an RBM **prefix that rewrites the argument** (`RBMAI:4273-4296`):
in a field battle, any `OrderType.Charge` becomes
`MovementOrder.MovementOrderChargeToTarget(closest significant enemy formation)`.

It returns `true`, so the order still happens — but it is not the order we issued. Any plain
charge this mod emits arrives at the engine as a targeted charge. Probably an improvement, but it
is a silent transformation of our output and worth knowing when a formation does something we did
not ask for.

`Formation.SetPositioning` also has a prefix that forces unit spacing under scatter arrangement
(`RBMAI:4255-4271`), which interacts loosely with feature 4's spacing work.

### 5. Fire discipline — feature 7 (**the only place RBM edits our call**)

`Agent.SetFiringOrder` has an RBM prefix (`RBMAI:4182-4221`) that **rewrites the `order`
argument by reference** when the agent's formation is on `ChargeWithTarget` and an enemy cavalry
formation is bearing down: it forces `order` to `0` or `1` depending on `CheckIfCanBrace`.

Feature 7 calls `SetFiringOrder(HoldYourFire)` and expects it to stick. Under RBM, in that
specific situation, the value we pass can be replaced before the original method sees it.

This matters more than it looks, because of the borrow-and-return contract: our restore path
issues a `SetFiringOrder` too, and it can be rewritten the same way. It is bounded — the rewrite
only fires under `ChargeWithTarget` with cavalry incoming — but "a formation left holding is
silent for the battle" is precisely the failure this mod already paid for once.

### 6. Shield handling during a charge

`Agent.UpdateFormationOrders` has an RBM prefix that **returns `false`** (`RBMAI:4223-4253`),
skipping the original entirely whenever the formation is on `ChargeWithTarget`, and taking over
shield enforcement itself. We do not patch this method, so there is no direct conflict — but it
means RBM owns shield direction during charges regardless of what feature 1's arrangement changes
imply.

### 7. Morale — feature 11

RBM prefixes `AgentMoraleInteractionLogic.ApplyMoraleEffectOnAgentIncapacitated`
(`RBMAI:9350-9354`); feature 11 moves the same underlying morale value from
`OnAgentRemoved`. Two hands on one number, from different events. No crash path, but the tuning
of `MoraleShock*` was done against vanilla's drain rate and will read differently under RBM.

## What does *not* collide

**Our tactic hook is clean.** RBM does **not** patch `TacticComponent.TickOccasionally`. Its
`TacticComponent` patches are `SetDefaultBehaviorWeights` (`RBMAI:9831`), `ManageFormationCounts`
(`RBMAI:9856`), `StopUsingAllMachines` (`RBMAI:9376`) and `StopUsingAllRangedSiegeWeapons`
(`RBMAI:9387`). The `TickOccasionally` patches it does have are on `BehaviorComponent` subclasses
(`BehaviorScreenedSkirmish:3206`, `BehaviorVanguard:3916`, `BehaviorRegroup:4344`,
`BehaviorAdvance:4498`) and on siege behaviours — a different method on a different type.

What RBM does instead is rewrite the tactics themselves: `TacticFullScaleAttack.Advance/Attack`
(`RBMAI:12200-12300`), `TacticDefensiveLine.Defend/Engage` (`RBMAI:12109-12199`),
`TacticFrontalCavalryCharge` (`RBMAI:9653`), `TacticRangedHarrassmentOffensive` (`RBMAI:9703`),
`BehaviorCharge.CalculateCurrentOrder` (`RBMAI:12342`). So the beat we ride on is untouched; what
that beat decided before we get to it is very different from vanilla. Our orders still land last.

**No overlap at all** with `RBMCombat`: damage, armour by damage type, projectile ballistics, item
tiers, blow computation (`RBMCombat:687, 858, 3449-3454`), mount stats (`2803`, `2888`). This mod
touches none of it and RBM Combat touches none of our behaviour layer.

**No RBM equivalent** exists for features 9 (surge/hesitation), 10 (reading the opponent's
weapon), 12 (cavalry withdraw–reform–recharge), 14 (one-on-one pairing) or 15 (routing around
friendly formations).

## Recommended configuration

RBM is separable via its own config (`rbmCombatEnabled`, `vanillaCombatAi`, `postureEnabled`).
The cleanest split is **RBM Combat for the physics, this mod for the behaviour**:

| Setting | Where | Value | Why |
|---|---|---|---|
| `vanillaCombatAi` | RBM | on | stops RBM AI competing for the same tactical decisions |
| `postureEnabled` | RBM | off | otherwise two exhaustion models compound |
| `MeleeSkillStrength` | ours | `1` | with `vanillaCombatAi` there is no RBM curve to preserve |

If instead the player wants RBM AI's feel and only our tactical layer, invert it: leave RBM AI on,
set `EnableMeleeSkillScaling = false` and `EnableCombatFatigue = false`, and keep features 1, 6,
11, 12, 14, 15.

## Things to check in a battle with RBM loaded

The `compat:` startup lines will now name RBM. Beyond that, three counters answer the three real
risks:

* `holdFire` climbing while archers keep shooting → RBM's `SetFiringOrder` prefix is rewriting our
  order (collision 5).
* `weaponBias` climbing while spearmen still draw swords against cavalry → RBM's melee-favour
  assignment is winning the comparison (collision 3).
* `paired` climbing and never falling → unrelated to RBM, but that is the counter that proves the
  feature-14 borrow is being returned, and RBM's `UpdateFormationOrders` skip changes the
  surrounding behaviour enough to be worth re-checking.
