# The Sorcerer's Apprentice (Zauberlehrling) — Character Master

> **Game:** Bureaucrats & Broomsticks (BnB)
> **Revision:** Design v0.4, 3 December 2026 (the full pool as approved by the user in chat that day; built). Replaces the shelved Apprentice (`sorcerers_apprentice_master.md`,
> `sorcerers_apprentice_expansion.md`; code switch `Converter/Archived.cs`).
> **Status:** complete and built (starter, 80 cards, 18 relics, the card progression). The rules, names and
> interactions are canon; every number is **BALANCE DRAFT (BD)**, tuned until he is as strong as the Lieutenant. The
> upgrades follow the game's upgrade rules (+50 %, facets; no Innate keyword exists in BnB).
> **Inventory:** 4 starter definitions (10-card starting deck), 20 Common, 35 Uncommon, 25 Rare; 18 character relics
> (3 Common, 5 Uncommon, 4 Rare, 6 Shop). The character keeps the id `sorcerers_apprentice`; card ids are `zl_` + the
> name in snake case, so the shelved `ap_*` cards stay restorable.
> **Feel target (user, 2026-12-02):** like the Lieutenant: simple and straightforward to play, with a great many
> combinations.

---

## 0. Decisions already taken by the user

| Date | Decision |
|---|---|
| 2026-12-01 | Identity: Goethe's *Der Zauberlehrling*. He cannot attack or defend himself. **All damage and all Block come from his brooms.** |
| 2026-12-02 | A **sweeping broom** attacks and **cannot be hit** by enemies. |
| 2026-12-02 | A broom told to guard **turns into a bucket**. A bucket works as Block and **breaks** when a hit is bigger than what it holds. Hits go through the buckets **front to back**, then to him. |
| 2026-12-02 | Bucket water is **used up like Block**: each hit takes its damage out of the front bucket; a bucket that takes more than it holds breaks and the rest of the hit goes on. |
| 2026-12-02 | The **Overflow always hits him too**. Cards and relics may bend it; nothing may cancel it. |
| 2026-12-02 | Enemy effects must be new and hang on brooms, buckets or water (Drenched, Dust and Tangled were rejected as old effects under new names). |
| 2026-12-02 | Feel like the Lieutenant: few, legible quantities; the depth comes from the cards. |
| 2026-12-02 | The id stays `sorcerers_apprentice`. (Disney's 1940 *Fantasia* segment carries the same title, "The Sorcerer's Apprentice", so there is no other name to take from it.) |
| 2026-12-02 | Brooms are **real figures** on the board. |
| 2026-12-02 | **The general pool is never restricted by a character.** Every general card, Block cards included, must do all it says for him and fit his rules well (§2.5). |
| 2026-12-02 | Build order: the rules, the starter and the 20 Commons first, playtest, then the rest. |
| 2026-12-02 | Numbers are tuned until he is **about as strong as the Lieutenant**. |
| 2026-12-03 | The full pool, relics and act gates of v0.4 approved as presented in chat ("setz den sorcerers apprentice komplett um wie du ihn oben beschrieben hast"). |
| 2026-12-03 | He gets the Lieutenant's card progression: a start set and twelve boosters (§9). |

---

## 1. Character and fiction

The Master has gone to the Ministry to renew his licence, and the house is left to his apprentice. The apprentice
has watched the old man work for years and knows one spell properly: the word that wakes a broom. He does not know
the word that puts it back to sleep.

So he does not fight. He gives orders. His brooms sweep at whatever stands in front of him, fetch water because that
is what brooms were woken for, and get a little faster every round. When he needs cover, he shouts them still and
they stand as buckets in front of him. The brooms are tireless, earnest and entirely literal. The apprentice is
quick, cheeky and out of his depth, and he is learning.

**Core fantasy:** *"Die ich rief, die Geister, werd ich nun nicht los."* The spirits that I called, I cannot now be
rid of. Call the brooms, keep them working, and they grow strong; the stronger they get, the higher the water rises,
and the flood hits him as hard as anyone.

**Look:** a lanky boy in the Master's old house-coat, sleeves rolled three times; ink on his fingers, wet stockings,
a borrowed spellbook with a ribbon at page three. The Old Broom is a tall birch besom with a frayed red string round
the handle. Buckets are wooden pails with iron hoops. Nothing invented after 1900.

**Source, not film:** Goethe's poem (1797) and Dukas's music (1897) are free to use. Disney's *Fantasia* imagery is
not and stays out: no mouse, no tall blue hat with stars and moon, no red robe, no sorcerer named Yen Sid, no
marching brooms with arms in that film's look. Our brooms are plain besoms that move on their own.

**Tone:** the humour comes from diligence gone too far and from rising water, never from making him stupid. He is
clever enough to improvise and young enough to overdo it.

**The poem's words are his spells.** Four signature cards carry the poem's own exclamations in German: *Walle!
Walle!* (the waking word), *Stehe! Stehe!* (stand still), *Wehe! Wehe!* (woe, as the split broom rises twice) and
*In die Ecke, Besen!* (the Master's closing word). Every other name is English.

| Character | Plays with | The question each turn |
|---|---|---|
| Bureaucrat | Paperwork, filing, control | Which procedure wears the enemy down? |
| Hedge Witch | ingredients and brews | Play the card now, or put it in the pot? |
| Lieutenant | Strength, Orders, Authority, Open Guard | Commit and keep the promise, or break ranks? |
| **Apprentice** | brooms, buckets, rising water | Let the brooms sweep, or stand them still as buckets, and how high do I let the water rise? |

---

## 2. The rules

### 2.1 The rules on one card (what the player has to know)

1. **His brooms do everything.** They stand in a line in front of him. Each broom shows one number, its
   **Momentum**.
2. **At the end of his turn every broom sweeps:** it strikes the front enemy for its Momentum, fetches water (+1
   Puddle) and speeds up (+1 Momentum).
3. **His Block goes into buckets.** Block he gains is poured into his front bucket; with no bucket yet, his front
   broom becomes one and brings its Momentum as water. Buckets don't sweep. Enemy hits drain buckets front to back;
   a bucket hit for more than it holds breaks and the broom is lost. At the start of his turn the buckets are tipped
   out and stand up as brooms again.
4. **At 10 Puddles the Overflow comes:** 10 damage to every enemy and to him. Buckets don't help. Then the Puddles
   go back to 0.
5. **The Old Broom** is the broom he starts every fight with (Momentum 3). It is never lost: if its bucket breaks,
   it is back at the start of his next turn with Momentum 1.

Everything else is on the cards.

### 2.2 Terms used on cards

| Term | Meaning |
|---|---|
| **Momentum** | The number on a broom: what it strikes for and what it brings as water when it becomes a bucket. A broom keeps its Momentum as a bucket and back again. |
| **Strike** | His front broom hits for its Momentum: on a card, the card's target; in a sweep, the front enemy. *Strike +3* adds 3. *Strike twice* is two hits. *Every broom strikes* means each broom hits for its own Momentum. A broom that is a bucket can still be told to strike. |
| **Sweep** | What a broom does at the end of his turn: strike, +1 Puddle, +1 Momentum. A card that says *your brooms sweep* gives every broom (not bucket) an extra sweep now. |
| **Animate** | A new broom joins at the back of the line with Momentum 2. He can have **5 brooms** (buckets count). A broom that has no room gives its Momentum to the back broom instead. |
| **Split** | The front broom becomes two; the new one stands right behind it with its statuses. Halves: the front keeps the larger half. Nothing happens with 5 brooms. |
| **Strongest broom** | The broom with the most Momentum (the first of equals). |
| **Bucket** | A broom standing still. It holds water, which is his Block. |
| **Tip out** | A bucket empties and stands up as a broom again. Happens to every bucket at the start of his turn. |
| **Front broom / bucket** | The first broom (or bucket) in the line. Cards never ask the player to pick a broom. |
| **Puddles** | A counter on him, 0 to 10. Only sweeps and cards add Puddles. |
| **Overflow** | At 10 Puddles: 10 damage to every enemy and to him, past the buckets; then Puddles go back to 0. The damage is not an attack. |

### 2.3 Statuses

On brooms (shown on the figure; both are copied when a broom is split):

| Status | Effect |
|---|---|
| **Restless** | At the start of his turn this broom sweeps. |
| **Soaked** | This broom's next strike deals double. |

On enemies, both new to the game and both tied to his rules:

| Status | Effect |
|---|---|
| **Sweepings** | A pile that grows and never decays. When the enemy's HP is at or below its Sweepings, it is **swept out** (dies). Works on every enemy, bosses included. |
| **Doused** | The next Overflow deals it double damage; then Doused is gone. |

Nothing on him except his Puddles. He has no stance to remember: a broom is either sweeping or a bucket, and the
figure shows which.

### 2.4 How a turn plays

1. **Start of his turn:** buckets tip out, Restless brooms sweep, he draws.
2. **His cards:** strike now, animate, raise Momentum, gain Block (which makes buckets), push or drain Puddles.
3. **End of his turn:** every broom that is not a bucket sweeps.
4. **Enemy turn:** hits drain his buckets front to back, then reach him. Brooms are never hit.

The decision every turn is visible on the enemy's intent: **how many brooms keep sweeping, and how many stand still
as buckets?** A sweeping broom deals damage, grows and fetches water. A bucket keeps him alive, stops fetching water
and stops growing.

### 2.5 How the rest of the game meets him

**Principle (user, 2026-12-02):** a general card does everything its text says, for him as for anyone. His rules
only decide *where* it happens (which broom swings, which bucket holds the water), never *whether* or *how much*.

- **Damage from any card** is delivered by his front broom, at the printed number. Strength, Liable and Doubt apply
  as for anyone.
- **Block from any source** is poured into buckets (§2.1 rule 3), at the printed number; Frail and Block bonuses
  work as usual. A general Block card is never weaker for him. It is often stronger, because the broom that becomes a
  bucket brings its Momentum as water; the price is that this broom does not sweep this turn.
- **"Your Block"** in any text means the water in all his buckets together. *Needs 6 Block* checks the total; *lose 6
  Block* drains it from the front bucket backwards; *Block does not expire* (Standing Stones) means his buckets do not
  tip out.
- **Ward Wax works unchanged.** It stays a status on him: at the start of his turn it gives Block, which goes into a
  bucket like any other Block, and it loses a stack after the enemy turn, or two "if any attack got through" (a hit
  that reached his HP). The tip-out comes first, then Ward Wax fills the new bucket. Tallow Reserve, Wax Reliquary and
  Tallow Judgment read and spend it as written.
- **"Nothing gets through"** (Sealed Mantle and the like) means no hit reached his HP.
- **Strikes are attacks**, so the general attack modifiers count for them too. The Overflow is not an attack.
- **Enemy effects** that make him lose HP, apply statuses to him or hit back when attacked reach him directly;
  brooms are never targeted. Effects that strip Block empty his buckets without breaking them.
- **No translation table.** Unlike the shelved Apprentice's wand roles, no general card needs a per-card rule for
  him. The checklist's step "every general card needs a role for the new character" is answered by this section; the
  build checks every general Block and Ward Wax card against it once.

### 2.6 Baseline

**72 HP** (the Lieutenant has 80; he takes the Overflow on purpose, and buckets are his only defence). 3 Energy,
normal draw. Starts every fight with the Old Broom (Momentum 3) and 0 Puddles.

**Starting deck (10):** 4× Shoo!, 4× Hold the Pail, 1× Walle! Walle!, 1× Wring Out.

**Turn one with the starter:** Walle! Walle! (a second broom, Momentum 2), Shoo! (the Old Broom hits for 6), Hold
the Pail (the Old Broom becomes a bucket holding 3 + 5 = 8). At the end of the turn the new broom sweeps for 2.
That is 8 damage and 8 Block, about the Lieutenant's opening, and both numbers grow every round the brooms keep
working.

---

## 3. Cards

Yardstick (general pool): 1 Energy is about 7 to 8 damage or 7 Block. A strike is worth the front broom's Momentum,
which runs from about 3 to 8 over an Act I fight and higher later. Card text stays at about ten words.

The pool is built on five **axes**, 16 cards each (4 Common, 7 Uncommon, 5 Rare). Roughly half of every axis is
plain glue that is good on its own; the rest are the pieces that combine.

1. **Many Brooms:** animate, split, every-broom payoffs.
2. **Momentum:** grow one broom big, hit with it many times.
3. **Buckets:** Block, standing still, turning water into damage.
4. **Rising Water:** Puddles up and down, the Overflow on purpose, Doused.
5. **Sweepings:** pile it up, sweep them out.

### 3.1 Starter (4 definitions, 10 cards)

| # | Name | Type · Cost | Text | Upgrade |
|---|---|---|---|---|
| S1 | **Shoo!** ×4 | Deed · 1 | Strike +3. | Strike +5 |
| S2 | **Hold the Pail** ×4 | Working · 1 | Gain 5 Block. | 8 Block |
| S3 | **Walle! Walle!** ×1 | Working · 1 | Animate a broom. | It has 2 more Momentum |
| S4 | **Wring Out** ×1 | Working · 1 | Remove all Puddles. Deal that much damage to ALL enemies. | Cost 0 |

Each starter teaches one rule: Shoo! the strike and Momentum, Hold the Pail the bucket, Walle! Walle! the line of
brooms, Wring Out the water as a weapon.

### 3.2 Common (20, all Act I)

| # | Name | Axis | Type · Cost | Text | Upgrade |
|---|---|---|---|---|---|
| C01 | **Spare Broom** | Brooms | Working · 1 | Animate a broom. Draw 1 card. | Animate a broom with 2 more Momentum. Draw 1 card. |
| C02 | **Clean Corners** | Brooms | Deed · 1 | Every broom strikes. | Every broom strikes +2. |
| C03 | **Many Hands** | Brooms | Working · 0 | Every broom gains 1 Momentum. | …Your front broom gains 1 more. |
| C04 | **Broom Cupboard** | Brooms | Working · 1 | Gain 3 Block for each broom. | Retain. Gain 4 Block for each broom. |
| C05 | **Swat** | Momentum | Deed · 0 | Deal 3 damage. Your front broom gains 1 Momentum. | Deal 4 damage. Your front broom gains 2 Momentum. |
| C06 | **Beat the Rug** | Momentum | Deed · 1 | Strike twice. | Strike three times. |
| C07 | **Elbow Grease** | Momentum | Working · 1 | Your front broom gains 3 Momentum. | 5 Momentum. |
| C08 | **Soapsuds** | Momentum | Working · 1 | Your front broom is Soaked. Draw 2 cards. | Draw 3 cards. |
| C09 | **Pail and Ladle** | Buckets | Working · 1 | Gain 6 Block. Remove 2 Puddles. | Gain 9 Block. Remove 3 Puddles. |
| C10 | **Wet Mop** | Buckets | Deed · 1 | Strike. Gain 4 Block. | Strike +2. Gain 6 Block. |
| C11 | **Washtub** | Buckets | Working · 2 | Gain 12 Block. Every other broom gains 1 Momentum. | Gain 18 Block. |
| C12 | **Slosh** | Buckets | Deed · 1 | Tip out your front bucket. Deal damage equal to its water. | Cost 0. |
| C13 | **Mop Up** | Water | Working · 0 | Remove 3 Puddles. Draw 1 card. | Remove 5 Puddles. |
| C14 | **Fill the Basin** | Water | Working · 0 | Add 3 Puddles. Every broom gains 1 Momentum. | 2 Momentum. |
| C15 | **Splash** | Water | Deed · 1 | Deal 6 damage. Apply Doused. | Deal 9 damage. |
| C16 | **Dishwater** | Water | Deed · 1 | Deal damage equal to twice your Puddles. | Three times. |
| C17 | **Into the Dustpan** | Sweepings | Deed · 1 | Strike. Apply 4 Sweepings. | Strike +2. Apply 6 Sweepings. |
| C18 | **Dust Up** | Sweepings | Deed · 1 | Your front broom strikes ALL enemies. Apply 2 Sweepings to ALL enemies. | 3 Sweepings. |
| C19 | **Cobwebs** | Sweepings | Working · 0 | Apply 3 Sweepings. Draw 1 card. | Apply 5 Sweepings. |
| C20 | **Brush Off** | Sweepings | Deed · 1 | Deal 7 damage. Apply 2 Sweepings. | Deal 10 damage. Apply 3 Sweepings. |

### 3.3 Uncommon (35)

| # | Name | Axis | Type · Cost | Act | Text | Upgrade |
|---|---|---|---|---|---|---|
| U01 | **The Hatchet** | Brooms | Working · 1 | I | Split your front broom in two, each with half its Momentum. | Cost 0. |
| U02 | **Fresh Bristles** | Brooms | Rite · 1 | I | Brooms you animate or split start with 2 more Momentum. | 3 more. |
| U03 | **More Water!** | Brooms | Working · 1 | I | Animate 2 brooms. Add 3 Puddles. | Animate 3 brooms. |
| U04 | **Top to Bottom** | Brooms | Deed · 2 | II | Every broom strikes twice. | Three times. |
| U05 | **Flying Bristles** | Brooms | Deed · 1 | I | Deal 2 damage to ALL enemies for each broom. | 3 per broom. |
| U06 | **Head Count** | Brooms | Working · 1 | I | Draw 2 cards. With 4 or more brooms, gain 1 Energy. | With 3 or more brooms. |
| U07 | **Line Up** | Brooms | Working · 0 | I | Your strongest broom moves to the front. Draw 1 card. | …and gains 2 Momentum. |
| U08 | **Faster and Faster** | Momentum | Rite · 1 | II | Brooms gain 2 Momentum when they sweep, not 1. | Every broom gains 1 now. |
| U09 | **Heavy Handle** | Momentum | Deed · 2 | I | Strike for double. | Strike for triple. |
| U10 | **Pass the Handle** | Momentum | Working · 0 | I | Every other broom gives 1 Momentum to your front broom. | Gives 2. |
| U11 | **Won't Stand Still** | Momentum | Working · 1 | I | Your front broom becomes Restless. Exhaust. | It also gains 2 Momentum. |
| U12 | **Rap on the Knuckles** | Momentum | Deed · 1 | I | Strike. If the enemy intends to attack, strike again. | Strike +2, both times. |
| U13 | **Runaway Broom** | Momentum | Deed · 1 | I | Strike +8. Your front broom loses 3 Momentum. | Strike +12. |
| U14 | **Wetted Bristles** | Momentum | Working · 1 | II | Every broom is Soaked. Add 2 Puddles. | Cost 0. |
| U15 | **Stehe! Stehe!** | Buckets | Working · 1 | I | Every broom becomes a bucket. | Each holds 3 more. |
| U16 | **Brimful** | Buckets | Working · 1 | I | Double the water in your front bucket. | Cost 0. |
| U17 | **Top Up** | Buckets | Working · 0 | I | If you have a bucket, gain 5 Block. | 7 Block. |
| U18 | **Splash Back** | Buckets | Working · 1 | I | Gain 6 Block. Every enemy that intends to attack is Doused. | Gain 9 Block. |
| U19 | **Ladle Out** | Buckets | Deed · 1 | I | Deal damage equal to half your Block. | Half your Block, +4. |
| U20 | **Hoops and Staves** | Buckets | Rite · 1 | II | A bucket that would break empties instead. Its broom stays. | New buckets hold 2 more. |
| U21 | **Bucket Line** | Buckets | Working · 1 | I | Your two front brooms become buckets. Each holds 4 more. | 6 more. |
| U22 | **Let It Rise** | Water | Rite · 1 | I | When the Overflow comes, every broom gains 3 Momentum. | 5 Momentum. |
| U23 | **Cloudburst** | Water | Working · 1 | I | Apply Doused to ALL enemies. Add 5 Puddles. | Cost 0. |
| U24 | **Dry Socks** | Water | Rite · 1 | I | After each Overflow, heal 4 HP. | Heal 6. |
| U25 | **Brimming Over** | Water | Working · 2 | II | The Overflow comes now. Exhaust. | Cost 1. |
| U26 | **Undertow** | Water | Deed · 1 | I | Deal 8 damage. With 5 or more Puddles, deal it to ALL enemies. | 12 damage. |
| U27 | **Ankle Deep** | Water | Working · 0 | I | Gain Block equal to your Puddles. | Your Puddles, +3. |
| U28 | **Bail Water** | Water | Working · 1 | I | Remove up to 5 Puddles. Gain 2 Block for each. | 3 Block for each. |
| U29 | **Dustpan and Brush** | Sweepings | Rite · 1 | I | Whenever a broom strikes, apply 1 Sweepings. | Apply 3 to ALL enemies now. |
| U30 | **Clean Sweep** | Sweepings | Deed · 1 | I | Strike. If it kills, gain 1 Energy and draw 1 card. | Strike +3. |
| U31 | **Under the Rug** | Sweepings | Working · 1 | II | Double an enemy's Sweepings. | Cost 0. |
| U32 | **Pile It Up** | Sweepings | Deed · 1 | I | Deal damage equal to the enemy's Sweepings. | Retain. |
| U33 | **Dust Sheet** | Sweepings | Working · 1 | I | Gain 6 Block. Apply 2 Sweepings to ALL enemies. | Gain 9 Block. Apply 3. |
| U34 | **Dust Devil** | Sweepings | Deed · 2 | II | Deal 3 damage to ALL enemies three times. Each hit applies 1 Sweepings. | 4 damage. |
| U35 | **Shake the Rug** | Sweepings | Deed · 1 | I | Strike. Apply Sweepings equal to your front broom's Momentum. | Strike +3. |

### 3.4 Rare (25)

| # | Name | Axis | Type · Cost | Act | Text | Upgrade |
|---|---|---|---|---|---|---|
| R01 | **Wehe! Wehe!** | Brooms | Working · 1 | I | Split your front broom. Both halves keep its full Momentum. Exhaust. | Cost 0. |
| R02 | **They Keep Coming** | Brooms | Rite · 2 | II | At the start of your turn, animate a broom. | …with 2 more Momentum. |
| R03 | **The Whole Cupboard** | Brooms | Working · 2 | I | Animate brooms until you have 5. Exhaust. | Cost 1. |
| R04 | **The Spirits I Called** | Brooms | Deed · 0 | III | Spend all your Energy: every broom strikes that many times. | …plus once. |
| R05 | **Marching in Step** | Brooms | Rite · 1 | II | Whenever you animate a broom, every broom strikes. | Strikes +2. |
| R06 | **Sleepless Brooms** | Momentum | Rite · 2 | III | Every broom is Restless. | Every broom gains 2 Momentum now. |
| R07 | **The Master's Broom** | Momentum | Working · 1 | II | Double your front broom's Momentum. Exhaust. | Cost 0. |
| R08 | **Quick as Lightning** | Momentum | Deed · 1 | I | Strike three times. | Four times. |
| R09 | **Sweep Them Out** | Momentum | Deed · 2 | I | Strike. If it kills, strike the next enemy, and so on. | Strike +5. |
| R10 | **Well Struck!** | Momentum | Deed · 1 | II | Strike. If your front broom has 10 or more Momentum, strike twice more. | 8 or more. |
| R11 | **Water Butt** | Buckets | Rite · 2 | II | Your buckets don't tip out at the start of your turn. | Gain 5 Block. |
| R12 | **Pour It All Out** | Buckets | Deed · 2 | II | Tip out every bucket. Deal their water to ALL enemies. | Cost 1. |
| R13 | **Brooms and Buckets** | Buckets | Rite · 2 | III | Buckets sweep too. | Gain 6 Block. |
| R14 | **In die Ecke, Besen!** | Buckets | Working · 2 | I | Every broom strikes, then becomes a bucket. Remove all Puddles. Exhaust. | Cost 1. |
| R15 | **Copper Bottoms** | Buckets | Rite · 2 | IV | Block you gain goes into every bucket, not just the front one. | Gain 4 Block. |
| R16 | **Deluge** | Water | Rite · 2 | III | The Overflow deals double damage to enemies. | Add 3 Puddles. |
| R17 | **Rising Damp** | Water | Rite · 1 | II | At the start of your turn, gain 1 Energy and add 2 Puddles. | Add 1 Puddle. |
| R18 | **Wetter and Wetter** | Water | Rite · 1 | III | Whenever you add Puddles, deal that much damage to a random enemy. | To ALL enemies. |
| R19 | **The Forgotten Word** | Water | Working · 0 | II | Double your Puddles. Every broom gains 3 Momentum. Exhaust. | 5 Momentum. |
| R20 | **Bow Wave** | Water | Deed · 2 | I | Deal damage equal to your Puddles to ALL enemies, twice. | Three times. |
| R21 | **Spring Cleaning** | Sweepings | Rite · 2 | III | At the end of your turn, ALL enemies gain 1 Sweepings per broom. | Now and at each turn's end. |
| R22 | **Out the Door** | Sweepings | Working · 1 | IV | Sweep out an enemy whose HP is at most twice its Sweepings. Exhaust. | Cost 0. |
| R23 | **Dust Storm** | Sweepings | Deed · 2 | III | Every broom strikes ALL enemies. Each strike applies 1 Sweepings. | 2 Sweepings. |
| R24 | **Heap Upon Heap** | Sweepings | Rite · 2 | IV | Enemies are swept out at twice their Sweepings. | ALL enemies gain 5 now. |
| R25 | **Dust to Dust** | Sweepings | Deed · 2 | IV | Deal damage to ALL enemies equal to their own Sweepings. | Cost 1. |

**Shape of the pool:** 84 definitions (starters included): 30 Deeds, 37 Workings, 17 Rites. 11 cards cost 0 (the
other characters have 3 to 8). Median text 9 words, none over 14 (a Rite's "Exhaust." counted). Act gates: Act I
offers 20 Common, 28 Uncommon and 6 Rare; Act II adds 7 Uncommon and 8 Rare; Act III 7 Rare; Act IV 4 Rare.

**Wording changes made while building (same effect as approved):** Cloudburst applies Doused before it adds the
Puddles (so an Overflow it brings finds the enemies Doused); Line Up says "strongest broom" (a glossary term: the
broom with the most Momentum); The Spirits I Called costs 0 and spends all your Energy itself, because the game has
no X cost; a few upgraded Rites were shortened to stay within 14 words.

---

## 4. Relics (18)

Rules for this set: no small once-per-fight effects; character relics bend a core rule; shop relics are rules with a
price; nothing cancels the Overflow.

| # | Name | Pool | Effect | Rule it bends |
|---|---|---|---|---|
| 1 | **Bent Bristles** | Common | Brooms you animate start with 2 more Momentum. | new broom 2 |
| 2 | **Cooper's Hoop** | Common | Every new bucket holds 3 more. | bucket = Momentum |
| 3 | **Floor Cloth** | Common | When the Overflow comes, gain 1 Energy and draw 2 more cards next turn. | Overflow as a boost |
| 4 | **Soggy Grimoire** | Uncommon | After each Overflow, animate a broom. | Overflow as a boost |
| 5 | **Oiled Handles** | Uncommon | Buckets gain 1 Momentum at the end of your turn too. | buckets don't grow |
| 6 | **Bristle Comb** | Uncommon | Your brooms sweep the enemy with the lowest HP, not the front one. | sweeps hit the front |
| 7 | **Rag Bag** | Uncommon | When an enemy is swept out, animate a broom. | |
| 8 | **Drain Grate** | Uncommon | At the end of your turn, if no broom swept, remove 3 Puddles. | buckets only stop new water |
| 9 | **Master's Birch Binding** | Rare | The Old Broom starts each fight Restless, with 2 more Momentum. | Old Broom 3 |
| 10 | **Iron-Bound Pail** | Rare | A bucket that breaks stops the whole hit. | the rest goes on |
| 11 | **Dowsing Rod** | Rare | Whenever you remove Puddles, deal that much damage to a random enemy. | |
| 12 | **Silver Ferrule** | Rare | Your front broom's strikes hit ALL enemies. | strikes hit one |
| 13 | **Rain Barrel** | Shop | The Overflow comes at 15 Puddles and deals 15. | 10 / 10 |
| 14 | **Pump Handle** | Shop | Sweeps give 2 Momentum, and each brings 2 Puddles. | +1 / +1 |
| 15 | **Lead-Lined Pail** | Shop | Buckets can't break. A bucket that would break adds 3 Puddles instead. | broken = lost |
| 16 | **Wash Copper** | Shop | Start each fight with 2 more brooms and 5 Puddles. | 1 broom, 0 Puddles |
| 17 | **Master's Hourglass** | Shop | Gain 1 Energy each turn. Sweeping no longer adds Momentum. | +1 Momentum per sweep |
| 18 | **Leaky Roof** | Shop | Draw 1 more card each turn. Add 1 Puddle at the start of each turn. | |

Floor Cloth pays next turn: most Overflows come from the end-of-turn sweep, when Energy and cards would be wasted.
Drain Grate asks about the end-of-turn sweep only. Turn-start Energy (Rising Damp, Master's Hourglass, Floor Cloth)
is held Energy, as everywhere in the game.

Struck from the v0.1 draft: Oilskin Apron (cancelled the Overflow), The Old Master Returns (character relics are
not boss relics in BnB).

---

## 5. Build families

None of these is a lock; the general pool stays open, and every family works in Act I with commons.

**5.1 Clean Sweep (Many Brooms).** Walle! Walle!, Spare Broom, The Hatchet, Clean Corners, Top to Bottom; later They
Keep Coming, Marching in Step, The Spirits I Called. Five brooms sweep every turn, and every-broom cards multiply.
**Price:** five Puddles a turn, an Overflow every other turn. Pairs naturally with Rising Water.
*Line:* The Hatchet on a Restless Old Broom gives two Restless brooms; Marching in Step makes every animate a free
volley.

**5.2 One Good Broom (Momentum).** Elbow Grease, Beat the Rug, Soapsuds, Heavy Handle, Pass the Handle; later The
Master's Broom, Quick as Lightning. The Lieutenant's Strength-and-multi-hit idea on a single broom.
*Line:* Pass the Handle, Soapsuds, then Quick as Lightning: three hits, the first one doubled.
**Weakness:** the front broom is also where Block goes; turning it into a bucket stops its growth.

**5.3 Stand Still (Buckets).** Hold the Pail, Washtub, Stehe! Stehe!, Brimful, Top Up; later Water Butt, Pour It All
Out, Copper Bottoms. Build a wall that also stops the water, then throw it.
*Line:* Water Butt keeps the buckets; Brimful doubles the front one; Slosh or Pour It All Out turns a week of water
into one blow and stands the brooms back up.
**Weakness:** no sweeps means no growth and no free damage until the water is thrown.

**5.4 High Water (Rising Water).** Fill the Basin, Cloudburst, Splash, Brimming Over, Let It Rise, Dry Socks; later
Deluge, Rising Damp, Wetter and Wetter. The Overflow becomes the weapon.
*Line:* Cloudburst (Doused all), Brimming Over: 20 to every enemy (40 with Deluge), 10 to him; Let It Rise makes
every broom 3 faster for the next turn.
**Price:** he takes every Overflow in full. Healing and Mop Up decide how far he can push it.

**5.5 Out With the Rubbish (Sweepings).** Into the Dustpan, Dust Up, Cobwebs, Dustpan and Brush, Under the Rug;
later Spring Cleaning, Heap Upon Heap, Dust Storm. Many small hits stack a pile; the enemy goes when its HP meets
the pile.
*Line:* five brooms with Dustpan and Brush add five Sweepings each turn without a card; Under the Rug doubles the
pile on a boss; Dust Storm piles it on every enemy at once.

**Crossings that make the axes combine:** swarm floods fast (Brooms + Water); a bucket wall stops new water (Buckets
calm Water); every-broom strikes feed Sweepings; Momentum feeds both strikes and bucket size.

---

## 6. Tutorial (three rooms, like the other characters)

1. **The brooms work.** One enemy, no attacks. Shoo! and the end-of-turn sweep; the Momentum number goes up.
2. **Stand still.** An enemy that hits hard. Hold the Pail turns the Old Broom into a bucket; one hit drains it, a
   second one breaks it, and the Old Broom is back next turn with Momentum 1.
3. **The water rises.** Start with 7 Puddles and two brooms. The Overflow comes, hurts both sides; Wring Out shows
   the water as a weapon.

---

## 7. Engine notes for the plan

- **The line of brooms is a Core feature on the hero**, built like the shelved wand: a broom line attached to whoever
  wears its bearer status, with its own figures (Momentum, bucket or not, water, Restless, Soaked, the Old Broom),
  Puddles and the Overflow; captured in the snapshot, hashed, restored. The figures are real figures to the player
  (drawn, numbered, with their statuses), but they are not combatants in the engine.
- **Why not summoned combatants:** his Block stays an ordinary Block pool on him, and the buckets are how that pool is
  split. So everything the general pool does with Block (reads, spends, Frail, Ward Wax, "Block does not expire",
  Block strip) works without a single exception; enemies need no new targeting rule, because they only ever target
  the hero; turn order, victory and defeat stay as they are.
- **Hooks in Core:** a Block gain on the bearer pours into the front bucket (turning the front broom first, which
  adds its Momentum as Block); a hit that the Block absorbs drains the buckets front to back and breaks each one it
  overflows; any other Block loss drains front to back without breaking; the start-of-turn Block clear tips every
  bucket out (a retain-Block status keeps them, as Standing Stones does for anyone).
- **The sweep** runs at the end of the bearer's turn, the Restless sweeps and the Old Broom's return at its start;
  strikes are attacks by the hero, so Strength, Doubt and Liable apply with no new code.
- **Rule bends (v0.4):** `BroomRules.Bends` lists, per status, which rule it bends and by how much a stack (new and
  split brooms' Momentum, sweep Momentum and Puddles, bucket water, buckets that empty or stop the hit, buckets that
  sweep, Block into every bucket, the Overflow's threshold, damage and multiplier, sweep targets, the front broom
  striking all, every broom Restless, the dry-turn drain, the sweep-out multiplier, the opening line). A Rite's status
  and a relic's hidden status both bend through it. The opening bends are laid on the line once the first turn start
  has settled, because a relic hands out its status as that turn starts.
- **Broom moments (v0.4):** one event, `BroomMomentCombatEvent`, for every moment a rule can hear: a broom swept, a
  bucket broke, a broom was animated, a broom struck (target, amount), the Overflow came, an enemy was swept out,
  Puddles came or went. Status triggers name them as TriggerEvent.BroomSwept, BucketBroken, BroomAnimated,
  BroomStruck, Overflow, SweptOut, PuddlesAdded, PuddlesRemoved.
- Godot draws the line of figures between him and the enemies, each with its number, bucket water and statuses, and
  his Puddles as a gauge of ten.
- **The id is reused.** The shelved character's roster entry stays behind `Archived.Apprentice`; the new one is built
  beside it under the same id. If the shelf ever comes back, one of the two needs a new id then. A run saved with the
  old Apprentice does not resume (already true since the shelving).
- **Unlock chain:** he takes back his old place (Lieutenant, then the Apprentice after any Act I boss), and the shelf's
  temporary chain in `CharacterUnlocks` is undone.

---

## 8. Balance target and build order

**Target (user, 2026-12-02):** about as strong as the Lieutenant. Measured the way she was: the bot bench on the same
seeds and the act bench per act, his win rate and median turns per fight next to hers. The levers, in the order to
turn them: Overflow (Puddles needed, damage), the Old Broom's and new brooms' Momentum, the Momentum gained per sweep,
HP, then single cards.

**Draft numbers:** Overflow at 10 Puddles for 10, Old Broom Momentum 3, new brooms Momentum 2, at most 5 brooms,
72 HP.

**Build order (user, 2026-12-02):**
1. Core: broom figures, untargetable brooms, the damage router through buckets, the sweep and the tip-out.
2. The rules, the four starters, the 20 Commons, Sweepings and Doused, Restless and Soaked; tutorial rooms.
3. Playtest and bench against the Lieutenant; adjust the rules if they need it.
4. Then the 35 Uncommons, 25 Rares and 18 relics. (Built 2026-12-03, at the user's word, ahead of step 3.)

---

## 9. Card progression (user, 2026-12-03)

As the Lieutenant (META_PROGRESSION_PLAN.md §1): he starts with 30 of his 80 cards and 10 of his 18 relics and earns
the rest over twelve levels, one sealed folder (booster) per level from 2 to 13. Variety over power: every axis is
playable from the start with its plain cards; each booster deepens one axis, the second round of boosters brings its
Rites and Rares, and the last two cross the axes. Same XP and level costs as hers.

**Start (30 cards):**
- 12 Common: Spare Broom, Clean Corners, Swat, Beat the Rug, Elbow Grease, Pail and Ladle, Wet Mop, Washtub, Mop Up,
  Splash, Into the Dustpan, Brush Off.
- 12 Uncommon: Flying Bristles, Head Count, Heavy Handle, Rap on the Knuckles, Runaway Broom, Top Up, Splash Back,
  Bucket Line, Undertow, Bail Water, Clean Sweep, Dust Sheet.
- 6 Rare (the Act I ones): Wehe! Wehe!, The Whole Cupboard, Quick as Lightning, Sweep Them Out, In die Ecke, Besen!,
  Bow Wave.

**Start (10 relics):** the 3 Common and 5 Uncommon, Wash Copper and Leaky Roof.

| Level | Booster | Cards | Relic |
|---|---|---|---|
| 2 | Many Brooms I | Many Hands, Broom Cupboard, The Hatchet, More Water! | |
| 3 | Momentum I | Soapsuds, Pass the Handle, Won't Stand Still, Line Up | Pump Handle |
| 4 | Buckets I | Slosh, Stehe! Stehe!, Brimful, Ladle Out | Iron-Bound Pail |
| 5 | Rising Water I | Fill the Basin, Dishwater, Cloudburst, Ankle Deep | Rain Barrel |
| 6 | Sweepings I | Dust Up, Cobwebs, Shake the Rug, Pile It Up | |
| 7 | Many Brooms II | Fresh Bristles, Top to Bottom, They Keep Coming, Marching in Step | Master's Birch Binding |
| 8 | Momentum II | Faster and Faster, Wetted Bristles, The Master's Broom, Well Struck! | Silver Ferrule |
| 9 | Buckets II | Hoops and Staves, Water Butt, Pour It All Out, Brooms and Buckets | Lead-Lined Pail |
| 10 | Rising Water II | Let It Rise, Dry Socks, Brimming Over, Rising Damp, The Forgotten Word | Dowsing Rod |
| 11 | Sweepings II | Dustpan and Brush, Under the Rug, Dust Devil, Spring Cleaning, Dust Storm | |
| 12 | Crossings | The Spirits I Called, Sleepless Brooms, Deluge, Wetter and Wetter | Master's Hourglass |
| 13 | The final folder | Copper Bottoms, Out the Door, Heap Upon Heap, Dust to Dust | |
