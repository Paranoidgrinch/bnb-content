# The Sorcerer's Apprentice, rebuilt (Zauberlehrling) — build plan, steps 1 and 2

Design canon: `source-data/design/zauberlehrling_master.md` (v0.3). Its rules, names and interactions are canon; its
numbers are balance drafts. This plan covers the user's build order steps 1 and 2 (2026-12-02): the Core broom line,
then the rules, the four starters, the 20 Commons, the statuses and the tutorial. Step 3 (playtest and bench against
the Lieutenant) follows; step 4 (35 Uncommons, 25 Rares, 18 relics) gets its own plan after that.

## 0. Decisions

| # | Decision | Source |
|---|---|---|
| Z1 | Id `sorcerers_apprentice`, menu name "The Sorcerer's Apprentice". The shelved one stays behind `Archived.Apprentice`; the new one lives in `Converter/Zauberlehrling/`. Card ids `zl_*`. | user |
| Z2 | Brooms are real figures to the player. In the engine they are a **broom line attached to the hero** (like the wand), not summoned combatants; his Block stays one ordinary pool and the buckets are its split (canon §7). | user (figures), mine (how) |
| Z3 | The general pool is never restricted: every Block, Ward Wax and Block-reading card works unchanged (canon §2.5). | user |
| Z4 | "Broom" on a card means every figure, buckets included ("for each broom", "every broom strikes", "every broom gains Momentum"). Only the end-of-turn sweep skips buckets. | mine, keeps the text short |
| Z5 | A card's strike hits the card's target; a sweep hits the front enemy (the first living enemy in the row). | mine (canon §2.2 updated) |
| Z6 | Puddles and the Overflow are part of the broom line in Core, not a status: the engine adds them on every sweep and must resolve the Overflow at the moment the tenth Puddle lands. Doused is a content status whose id the broom rules name; the Overflow reads it. | mine |
| Z7 | Sweepings is a content status (a debuff, listed in `CardAuthoring.NegativeStatuses`). Restless and Soaked are fields on a figure, shown as statuses. | mine |
| Z8 | Steps 1–2 ship without his relics: his relic pool is empty and general relics fill it. | user (build order) |
| Z9 | He goes back to his old place in the unlock chain (Lieutenant, then him after any Act I boss, Witch after Act II as him, Bureaucrat after Act III as the Witch). | canon §7 |

## 1. Core (RogueDeck-Core)

New folder `src/RogueDeck.Core/Combat/Brooms/`, after the wand's pattern (`Combat/Wand/`).

**1a. `BroomRules`** (record, carried by `RunBlueprint.Brooms`, null in a game without brooms):
Bearer status; OldBroomMomentum 3; NewBroomMomentum 2; MaxBrooms 5; SweepMomentum 1; SweepPuddles 1; OverflowAt 10;
OverflowDamage 10; OldBroomReturnMomentum 1; Doused status id.

**1b. `BroomLineState`** in `CombatState` (by bearer), with snapshot, restore and hash lines written only when a line
exists, so every other fight hashes as before. A figure: id, Momentum, IsBucket, Water, Restless, Soaked, IsOld. The
line: figures in order, Puddles, the Old Broom's return flag, and per-action values a card text reads right after
(Puddles removed, water tipped out).

**1c. Hooks** (each a no-op without a broom line):
- fight start: the bearer gets the line with the Old Broom;
- `GainBlockEffectHandler`: a gain on the bearer goes into the front bucket; with none, the front broom turns into a
  bucket and its Momentum is gained as Block too;
- `DamageEffects` absorb step: the absorbed hit drains buckets front to back; a bucket the hit overflows breaks (the
  broom is lost; the Old Broom is marked to return);
- any other Block decrease drains front to back without breaking; the start-of-turn Block clear tips every bucket out
  (a retain-Block status keeps them);
- bearer turn end: every broom that is not a bucket sweeps (strike the front enemy, +Puddles, +Momentum);
- bearer turn start, after the Block clear: the Old Broom returns if marked, Restless brooms sweep;
- Puddles reaching OverflowAt: Overflow damage to every living enemy (double on Doused, which it removes) and to the
  bearer, not an attack, past Block; then Puddles reset and the rest of the sweep goes on.

**1d. Program vocabulary:** one node `node.broom` with an operation and its parameters, and one expression
`expr.broom` with a quantity, as the wand has `node.wand`. Operations for steps 1–2: Strike (front or every broom,
times, bonus, target: card target / all enemies), Animate (count, Momentum bonus), GainMomentum (front / every /
every other, amount), Soak (front), Puddles (add n, remove n, remove all), TipOutFront. Quantities: Brooms, Puddles,
FrontMomentum, PuddlesRemoved, WaterTipped. Strikes are damage from the bearer, so attack modifiers apply; Soaked
doubles one strike and goes.

**1e. Events** for later rites and relics: BroomSwept, BucketBroken, BroomAnimated, OverflowResolved. Raised now,
listened to in step 4.

**1f.** `CombatJson` registration, the Scenario authoring model (`CombatNodeModel` factories), the run blueprint
field, the registry carrying the rules.

**1g. Tests:** every rule in canon §2.1 and every hook in 1c, snapshot round trip and hash stability, a fight
without brooms unchanged.

## 2. Content (bnb-content)

- `Converter/Zauberlehrling/`: character (72 HP, bearer status, starting deck), rules (`BroomRules` from the canon
  numbers), keywords (glossary for Momentum, Strike, Sweep, Animate, Bucket, Tip out, Puddles, Overflow, Old Broom),
  statuses (Sweepings, Doused, plus display entries for Restless and Soaked), cards (4 starters, 20 Commons, each with
  its upgrade).
- Sweepings: a debuff that sweeps its bearer out when its HP is at or below its stacks, checked when it loses HP and
  when Sweepings are applied.
- `BlueprintAssembler`: his roster entry, cards, statuses, `Brooms` rules; `ConversionPools`: his 20 Commons gated to
  Act I, empty relic pool; `CharacterUnlocks`: the old chain with him back in it; presentation, compendium, ART_SLOTS
  section, tutorial (canon §6, three rooms), README.
- The shelf stays: `Archived.Apprentice` still keeps the old cards and relics out; nothing of it is deleted.
- Tests: his rules through `FightProbe` (starter turn one from canon §2.6, a bucket breaking, the Old Broom's return,
  an Overflow, Sweepings, Ward Wax and Standing Stones with buckets), card texts short, pools, unlock chain.

## 3. Godot (bnb-godot)

- The broom line in the arena between hero and enemies: one figure per broom, its Momentum, bucket form with its
  water, Restless and Soaked marks, the Old Broom distinguishable; the Puddles gauge of ten; a visible Overflow and a
  visible break. Tooltips from the glossary.
- `tools/golden.sh` and `tools/bench.sh` get his seeds and his place in the default roster again; golden re-recorded,
  every other character's run unchanged.

## 4. Order and checks

1. Core 1a–1g, its tests green, committed.
2. Content, regenerate, `dotnet test Tests -c Release` green, committed.
3. Bot on immortal seeds (`roguedeck-bot --game content/game.roguedeck.json --character sorcerers_apprentice
   --immortal --replay`), then Godot, golden re-recorded, committed.
4. Report to the user with the bench numbers next to the Lieutenant's; nothing is pushed until the user says so.

## 5. Step 4, built 2026-12-03 (user: "setz den sorcerers apprentice komplett um wie du ihn oben beschrieben hast")

The full pool as approved in chat, written into the canon as v0.4 (§3.2–§4, §9), built ahead of step 3's playtest
at the user's word. Nothing pushed.

- **Core:** `BroomRules.Bends` (status-carried rule bends, read live; the opening bends laid once the first turn
  start settles); one event `BroomMomentCombatEvent` with eight TriggerEvents (BroomSwept, BucketBroken,
  BroomAnimated, BroomStruck, Overflow, SweptOut, PuddlesAdded, PuddlesRemoved) and its trigger context; new moves
  SplitHalf, SplitFull, SoakEvery, MoveStrongestFront, StrikeMultiplied, GiveFront, BucketFront, AnimateFill,
  TipOutEvery, StrikeChain, DustStorm, SweepOut, DamageBySweepings; a `broomValue` condition; Iron-Bound buckets stop
  the rest of a hit (DamageEffects). Tests in BroomTests (23).
- **Content:** ZlCards (80 + 4 starters), ZlKeywords (Rite statuses and their bends/triggers, new terms), ZlRelics
  (18, each a hidden status), FinalRelics, roster Exclusive, `Progression.Apprentice` (30 cards + 10 relics, twelve
  boosters). Tests in ZauberlehrlingTests and ProgressionTests.
- **Godot:** reads the progression generically (Safe Deposit Box drawers per character); nothing new to draw.
- **Still open:** step 3 (playtest, bench against the Lieutenant, tuning).
