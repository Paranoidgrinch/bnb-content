# Wê, the Slain God — build plan

Design canon: `source-data/design/we_master.md` (v1). Core rules approved in chat 2026-12-05; the 80 cards, 18 relics
and the progression are the draft awaiting the user's review. Steps, as with the Bureaucrat:
1. this plan and the design doc; 2. the engine's bats; 3. the cards, relics, Aspects and progression;
4. the Godot bats, blood pool and Take Wing; 5. the audit test, bot runs and golden runs.

## 0. Decisions

| # | Decision | Source |
|---|---|---|
| W1 | Id `we`, display name "Wê". Card ids `we_*`, relics `we_relic_*`, Aspect relics `we_aspect_*`. Folder `Converter/We/`. | mine |
| W2 | Bats are an engine feature, not several bodies: one HP pool split into **segments** by a status (`we_bats`, stacks = number of bats). | user (HP spread), mine (how) |
| W3 | The bat limit sits in `DealDamageEffectHandler` after the defensive pools and before HP: a new pipeline `PassiveModifierPipeline.HealthLoss` read from the target, `ClampMax` with a live magnitude (the front segment's HP). Every HP loss already runs through `DealDamage` (HP loss = `IgnoresBlock`), so one place covers hits, ticks and fight effects. | mine |
| W4 | Self-costs ("Lose N HP" on his cards, Rites, relics) carry a new `DamageKind.Cost`; the limit and Take Wing skip that kind. Source equality is not used, because status ticks on the hero name the hero as source. | canon §9.2 |
| W5 | Draw = living bats (min 2) via `TurnStartDraw` `AddFlat` with a live magnitude (living − 5, floored so the result is at least 2). | canon §2.3 |
| W6 | Surplus is a **hero combatant counter** (`we_surplus`), so it crosses into the run through `CombatResolvedRunEvent.Counters`. Feed = add max(0, N − missing HP) to the counter (capped), then heal N. | mine |
| W7 | Reclaimed Blood is a **run counter** of drops (`we_blood_drops`, 10 = 1). His run program hears `CombatResolved`, adds the fight's Surplus, then grants the next Aspect relic when a threshold is passed. | mine |
| W8 | Aspects are hidden relics (`we_aspect_quickened`, `_godblood`, `_we_ila`): +1 bat and max HP, or Feed +1. A run counter keeps the reached Aspect so a resume or event can't grant one twice. | mine |
| W9 | Take Wing is an action card (`IsAction`, like Into the Pot): cost 0 Energy, play condition Surplus ≥ price, program pays and applies **On the Wing** (a `HealthLoss` `ClampMax 0` for non-Cost kinds, gone at his next turn start). The price rises by a fight counter. | user (earned), mine (how) |
| W10 | Bat death and return are Core events (`SegmentsChanged` with lost/restored counts) raised where HP changes, so Shades, Night Perch, Restless Dead, Ram's-Horn Drum and Heartbeat hear one thing. | mine |
| W11 | Death-Mask uses the existing down prevention (`SurvivingHealth`) when Surplus can pay. | mine |
| W12 | Unlock: after beating the Act IV boss as the Bureaucrat (default; the user may change it). | mine, open |

## 1. Core (RogueDeck-Core): bats

**1a. Segments.** `HealthSegments` helper (bounds, living, missing, front HP) from max HP, HP and the segment count
read from a status the content names (`CombatRules.SegmentStatus` or a status flag `SegmentsHealth`). Pure,
deterministic, unit-tested on non-divisible max HP.

**1b. The limit.** `PassiveModifierPipeline.HealthLoss` applied to `remainingDamage` after the pools; magnitudes
`FrontSegmentHealthMagnitude` (Second Heart: two segments) and `0` (On the Wing). Skipped for `DamageKind.Cost`.
Trace step for the log ("bat limit: 45 → 14").

**1c. Draw.** `LivingSegmentsDrawMagnitude` for `TurnStartDraw` (living − base, floor at 2 drawn).

**1d. Events and reads.** `SegmentsChangedCombatEvent` (lost, restored, living after) from damage, heal and max-HP
changes; `TriggerEvent.SegmentLost` / `SegmentRestored`; expression `segments` with fields Living, Missing, Count,
FrontHealth; `HealthLostThisTurn` / `HealthLostThisFight` if not already there.

**1e. Tests** (`tests/RogueDeck.Core.Tests/Combat/HealthSegmentsTests.cs`): bounds, the limit after Block and Ward
Wax, Cost skipping it, On the Wing, two-segment limit, draw count and its floor, events on loss/return, max-HP change
re-splitting, snapshot/hash unchanged for fights without segments.

## 2. Content (bnb-content)

**2a. `Converter/We/`.** `WeCharacter` (70 HP, 5 bats, starter deck), `WeKeywords` (bats status, Feed helper,
Surplus counter, Shades, On the Wing, the Take Wing action, Cost helper `LoseHp`), `WeCards` (+ `.Uncommon`,
`.Rare`), `WeRules` (rite statuses), `WeRelics` (18), `WeAspects` (3 hidden relics + the run program),
`Progression.We`.

**2b. Pools.** His reward pool = his cards + the general pool; shops; relic pools (`Eligibility.We`); unlock chain;
character select.

**2c. Presentation.** Card texts, compendium entries (Bats, Feed, Surplus, Take Wing, Reclaimed Blood, Aspects,
Shades), tutorial steps (bats and the limit, draw, Feed, Surplus, Take Wing), ART_SLOTS section.

**2d. Tests** (`Tests/WeTests.cs`): every card and relic does what its text says; Surplus → Reclaimed Blood → Aspect
across fights in a run; the starter fight plays.

## 3. Godot (bnb-godot)

Bats bar (replaces his HP bar), blood pool with Take Wing button and price, Shades counter, On the Wing look, run HUD
Aspect line and notice, character select entry, placeholder portraits, `--smoke-bats` probe.

## 4. Verification

`Tests/CharacterCardAudit.cs` gains Wê (every card in 3 setups, every relic, scripted combinations with general cards
and relics). Bot immortal runs (`--character we`), then golden re-record. Bots only look for errors and stalls;
balance is judged in hand play.

## 5. Build notes (2026-12-05)

- **Step 2 done** (RogueDeck-Core fc7e517): `HealthSegments` (Combat/Segments/), `PassiveModifierPipeline.HealthLoss`,
  `DamageKind.Cost`, `ClampMin`, `SegmentLimitMagnitude` / `SegmentDrawMagnitude` / `SegmentMissingMagnitude`,
  `SegmentMomentCombatEvent` + `TriggerEvent.SegmentLost/SegmentRestored`, `segmentsValue`. A segment status is any
  status tagged `health_segments`; their stacks add up. Cost damage counts as neither damage dealt nor a hit.
- **W2/W3 as built:** the one-bat limit lives on its own status (`we_bat_limit`), apart from the bats, so Second Heart
  swaps it for `we_bat_limit_two` and Clay Mask removes it. Extra bats are statuses of their own tagged
  `health_segments` (Nighthive, the Quickened and Wê-ila Aspects, Hollow Bones, Clay Mask).
- **Turn one:** relic rules arrive after the first draw, so the bats status tops the opening hand up to the living
  bats on round 1 (the hand is all he holds then).
- **W8 as built:** Aspects are Event-pool relics with Eligibility.We, granted by the run program of his starting
  relic Reclaimed Blood; a bat's max HP comes as `ChangeMaxHealthRunEffect` + `HealRunEffect` (14).
- **Step 3 (content) built:** `Converter/We/` (WeKeywords, WeRites, WeRelics, WeCards ×3, WeCharacter), pools
  (rewards, shops, the two market events, transforms), Eligibility.We, blueprint registration, archive sections,
  unlock (Act IV boss as the Bureaucrat), progression, compendium, ART_SLOTS. `Tests/WeTests.cs` (10 fight tests).

- **Step 4 (Godot) built:** character select fits five; the HP bar draws a line between bats and says "living/count
  bats"; the Take Wing button shows Surplus, its cap and the price (counters `we_surplus_cap` / `we_wing_price` the
  content keeps current, so the button never repeats the arithmetic); the run HUD shows Reclaimed Blood and the next
  Aspect's threshold (run counter `we_next_aspect`); a new Aspect is announced. Placeholder plates for his cards,
  relics and portrait from the existing generators.
- **Glossary hygiene:** terms Feed, Surplus, front bat, missing bat, Aspect (`we_term_*`). Internal markers renamed
  or hidden so they do not tint other texts: "Your turn" became a counter (`we_my_turn`), "Next turn" became "Hang
  Together", the Aspect "Remembered" became Recalled ("remembered" appears in three Act texts), then all four Aspects were renamed (user: too dull): Etemmu → Quickened → Godblood → Wê-ila; Ammit's "feed
  her" became "give her".
- **Step 5 audit (2026-12-05, `CharacterCardAudit.We_*`):** every card in three setups, every relic, 37 combinations,
  every general card and relic. Fixed: (1) DamageTaken triggers read the event's SOURCE, which for an enemy's blow is
  the enemy — HP lost to enemies was never counted (Clay Memory dealt 0) and Fired Clay/Heart Drum would have
  served an enemy; now `WeKeywords.Hurt` (the event target). (2) "If it dies" (Gorge, Burial Gift) asked `downed`
  on a dead target, which never resolves; now "not alive". (3) Nighthive at partial HP raised the maximum, then
  healed, and the re-split in between read as a bat dying (a free Shade): Core `raiseMaxHealth` (ModifyMaxHealth
  RaiseCurrent) does it in one step, and a moved maximum raises no segment moment. (4) Blood-Price Token and
  Blood-Stamped Bond (general relics) pay their HP as `DamageKind.Cost`, so his limit does not cut the price.
- **Bots:** immortal runs as Wê die in Act III by design of the test body: at 9999 HP a bat is ~2000 HP, so every
  Shedding (front bat dies) pays ~2000. No errors; the Act I boss stall on seed 3 is the one the others show too.

## 6. Open (for the user)

- Card and relic draft (§4–§5 of the doc).
- Unlock condition (W12).
- Aspect thresholds 8/20/35 and the pool cap 20 are drafts until hand play.
