# The Hedge Witch — Master Canon v2

> **Project:** Bureaucrats & Broomsticks
> **Character:** The Hedge Witch (`hedge_witch`)
> **Revision:** v2 · 3 December 2026 — the full overhaul, approved in chat by the user ("klingt super",
> "ja bau die hedge witch komplett um"). Replaces v1 (2026-10-03; in git history).
> **Status:** mechanics, names and texts are canon; every number is a **BALANCE DRAFT**.
> **Inventory:** 4 starter definitions (10 cards) · 20 Commons · 35 Uncommons · 25 Rares (16 per family) ·
> 18 relics (3 Common, 5 Uncommon, 4 Rare, 6 Shop) · 35 family Brews + 20 Thin Brews · 25 Hidden Recipes ·
> 5 Morsels · card progression (start set + 12 boosters).

---

## 0. Decisions (user, 2026-12-03)

1. The cauldron stays at the centre; identity, cards, relics, effects and statuses are redone.
2. **Brews are cards.** The pot boils by itself when the third ingredient goes in; the Brew action is retired.
3. **No Macbeth.** Card names are folk sayings, superstitions, kitchen things and plants/animals.
4. **Fortune and Misfortune stay**, reworked: Misfortune rolls when the pot boils; a hit Jinxes the enemy, a miss
   stays.
5. **Hidden Recipes stay**, reworked: every Rare hides one (the Rare plus two named families).
6. **Family ("brew") badges** on every card she can hold, the shared general cards included — visible in her runs
   only.
7. **The pot is shown in the fight** with its cards inside as small cards.
8. **Complexity:** the Witch is the *medium* character (Lieutenant easy, Apprentice a bit harder, Witch medium,
   Bureaucrat to be reworked harder, the Beggar extremely hard).
9. 20/35/25 like every character (user asked; confirmed).

Retired from v1: the Brew action, Ready, Sheltering, Hot, Threefold Hex, the "Dregs" term, Pinches, the 20
exact-card Hidden Recipes, the old Fortune cards' stack numbers (Misfortune is now written in %).

---

## 1. Identity

She lives behind the last hedge of the parish, where the lane gives out and the wood begins. The Office of Domestic
Remedies has refused her licence nine times; she stopped applying. The village still comes to her back door after
dark, for a cure or a curse, and pays in eggs. She walks the lanes with a black iron pot strapped to her back, and
that pot has never once been washed.

She is a cook before she is a witch. Anything can go in: nettles, bark, stale bread, a bad hand, and a bit of
whatever is trying to kill her. Dry, unhurried, a little frightening; she talks to the pot more than to people.

- **Fantasy:** *Everything goes in the pot. Even you.*
- **Core question:** *Play it now, or what will it become in the pot?*
- **Tone:** grimmer and darker-funny than v1 (a fairy-tale witch, not a kindly herb-granny), still rural and
  practical. Names: folk sayings, superstitions, household and kitchen things, plants and animals.

| Character | Defining choice |
|---|---|
| Lieutenant | Make a promise, keep it, or break ranks at a cost? |
| Apprentice | Which brooms sweep, which hold water, and when does the flood come? |
| **Hedge Witch** | **Play it now, or what will it become in the pot?** |

Max HP 70 (draft). Energy 3, draw 5 (game defaults).

---

## 2. Her rules

1. **The pot.** Instead of playing a card, put it into the pot (her action *Into the Pot*; not a card play). The
   first each turn is free, every further one costs 1 Energy.
2. **It boils.** When the pot is full (three places), it boils by itself — whatever filled it: Into the Pot, a card
   effect, a Morsel, a relic. You get a **Brew** card in your hand (0 Energy, Retain, Exhaust); the ingredients go
   to your discard pile (Morsels vanish). In the same moment **every Hex bursts** and **every Misfortune rolls**.
3. **Families.** Every card belongs to one of five families; each adds its **gift** to the Brew:

   | Family | Her cards are | Gift |
   |---|---|---|
   | **Fang** | teeth, beaks, thorns; crow, adder, hare, wolf | deal 6 damage |
   | **Hex** | names, hair, knots, nails, the evil eye | apply 3 Hexed |
   | **Husk** | bark, shell, hide, hedge | gain 6 Block |
   | **Hearth** | kettle, broth, remedies, kitchen work | draw 1, Mend 2 |
   | **Fortune** | black cats, salt, magpies, horseshoes | apply 15% Misfortune |

   Any mix gives the sum of its gifts. **Three of one family make a Strong Brew.** **A Rare with its two partner
   families makes its Hidden Recipe** (§9).
4. **Hexed** (enemy): when the pot boils, its Hex **bursts**: it loses HP equal to its Hexed (status HP loss,
   ignores Block). Hexed never fades.
5. **Misfortune** (enemy, in %, at most 60%): when the pot boils, it **rolls**. A hit makes the enemy **Jinxed** —
   its next action fails (shown on its intent) — and the Misfortune is gone. A miss: the Misfortune **stays**.
6. **Pluck:** put a **Morsel** of the target into the pot — an ingredient of the plucking card's family (Fang when
   it has none) that vanishes once boiled. A **Ripe** enemy is plucked by every hit.
7. **Mend:** heal, but not above the HP you began the fight with.

**Pot:** on a card says what it does extra as an ingredient. **Places:** a card fills one place; *fills two
places* (Knotted Cord; Morsels with Blood Pudding) counts double, but only where the pot still has two places
before it boils. A card with no family (Junk) fills a place and gives nothing.

---

## 3. Brews

A Brew is a generated card: 0 Energy, Retain, Exhaust, never copied or recorded (Temporary). Its name comes from its
families; its text is the exact sum. A Brew with an enemy part is played on an enemy.

### 3.1 Strong Brews (three of one family)

| Ingredients | Brew | Effect |
|---|---|---|
| Fang ×3 | **Red Teeth** | Deal 8 damage 3 times. |
| Hex ×3 | **Third Night** | Apply 5 Hexed to ALL enemies. Every Hex bursts. |
| Husk ×3 | **Heartwood** | Gain 14 Block and 5 Ward Wax. |
| Hearth ×3 | **Hearth Physic** | Draw 2. Gain 1 Energy. Mend 5. |
| Fortune ×3 | **Black Cat's Luck** | It is Jinxed. |

### 3.2 Mixed Brews (the sum of the gifts)

| Families | Brew | | Families | Brew |
|---|---|---|---|---|
| Fang Fang Hex | Snake-Curse | | Husk Husk Hearth | Bone Broth |
| Fang Fang Husk | Thornhide | | Husk Husk Fortune | Wishbone Soup |
| Fang Fang Hearth | Hunter's Stew | | Hearth Hearth Fang | Oxtail Soup |
| Fang Fang Fortune | Hare's Luck | | Hearth Hearth Hex | Fever Tea |
| Hex Hex Fang | Witch-Bite | | Hearth Hearth Husk | Thick Stew |
| Hex Hex Husk | Black Bark | | Hearth Hearth Fortune | Wassail |
| Hex Hex Hearth | Bitter Ale | | Fortune Fortune Fang | Cat's Claw |
| Hex Hex Fortune | Crooked Moon | | Fortune Fortune Hex | Ill Star |
| Husk Husk Fang | Hedgehog Broth | | Fortune Fortune Husk | Salt Pork |
| Husk Husk Hex | Bark and Bane | | Fortune Fortune Hearth | Tea Leaves |
| Fang Hex Husk | Briar Hex | | Fang Husk Fortune | Fox's Chance |
| Fang Hex Hearth | Hotchpotch | | Fang Hearth Fortune | Rook Pie |
| Fang Hex Fortune | Snake Oil | | Hex Husk Hearth | Countercharm |
| Fang Husk Hearth | Poacher's Pot | | Hex Husk Fortune | Witch Cake |
| Hex Hearth Fortune | Poppy Tea | | Husk Hearth Fortune | House Blessing |

Renamed from v1 to remove the repeated Lucky/Charm/Broth names: Lucky Hunt → Rook Pie, Lucky Shell → Wishbone Soup,
Lucky Supper → Wassail, Lucky Tea → Tea Leaves, Black Adder → Snake Oil, Bitter Charm → Bitter Ale, Charm Against
Harm → Salt Pork, Crossed Charm → Witch Cake, Fever Dream → Poppy Tea, Red Broth → Oxtail Soup, Hedge Broth →
Hotchpotch, Hunter's Pot → Poacher's Pot; Shell-Wax → Heartwood.

### 3.3 Thin Brews

A pot that boils with fewer than three gifts — Junk in it, or Cracked Cauldron's two places — makes a **Thin Brew**:
the plain sum of the gifts it has. No name of its own. A pot of nothing but Junk makes nothing.

---

## 4. Hexed

- Enemy status, stacks never fade.
- **Burst:** the enemy loses HP equal to its Hexed (status HP loss, ignores Block).
- Every boil bursts every Hex once. Cards and Brews can burst one Hex (Third Knock) or every Hex (Third Night,
  Witching Hour).
- After a burst: Three-Knot Cord adds 1 Hexed to that enemy; Hex in the Rafters gives every other enemy 2 Hexed.
- *Its next burst happens twice* (Thrice Named) is a mark spent by the next burst.

## 5. Misfortune and Jinxed

- **Misfortune** (enemy): written in %. Roll: X% chance (at most 60%) of a hit.
  - **Hit:** the enemy becomes **Jinxed**; its Misfortune is removed (unless Seven Years' Bad Luck marks it).
  - **Miss:** its Misfortune stays (Bad Penny adds 10% more).
- Rolls happen when the pot boils (every enemy with Misfortune) and when a card says so (Many a Slip, Rabbit's Foot).
- **Jinxed** (enemy): its next action fails — still taken, does nothing. Shown on the intent.

## 6. Pluck, Morsel, Ripe

- **Pluck:** a Morsel of the plucking card's family is made straight into the pot (Fang when the plucking source has
  no family: Ripe, Crow's Toe, a Brew).
- **Morsels** (Fang, Hex, Husk, Hearth, Fortune): unplayable, combat-only; after the boil they vanish instead of
  going to the discard pile.
- **Ripe X** (enemy): each of the next X hits on it (attack damage) Plucks a Fang Morsel.

## 7. Mend

Heal, but never above the HP she began the fight with (the v1 combat-heal cap as one word).

---

## 8. Cards

Text conventions: "it" / "its" = the target. Rites add "Exhaust." automatically. Act = from which act a card may be
offered. Upgrade column lists only what changes.

### 8.1 Starter (10 cards)

| Card | Family | Cost | Text | Upgrade |
|---|---|---|---|---|
| Adder's Nip ×4 | Fang | 1 | Deal 6 damage. | 9 |
| Pot-Lid ×4 | Husk | 1 | Gain 5 Block. | 8 |
| Crooked Finger | Hex | 1 | Apply 4 Hexed. | 6 |
| Nettle Tea | Hearth | 0 | Draw 1. Mend 2. | Draw 2 |

### 8.2 Fang — Teeth

| Card | Rarity | Cost | Text | Upgrade |
|---|---|---|---|---|
| Two Teeth | C | 1 | Deal 4 damage twice. | 6 twice |
| Crow's Peck | C | 0 | Deal 3 damage. Pluck. | 5 |
| Bramble Switch | C | 1 | Deal 7 damage, 11 if it is Hexed. | 10 / 15 |
| Early Bird | C | 1 | Deal 8 damage. If it's your first card this turn, Pluck. | 11 |
| Murder of Crows | U I | 1 | Deal 3 damage to random enemies 4 times. | 5 times |
| Ripe for Picking | U I | 1 | Apply 4 Ripe. Draw 1. | 6 Ripe |
| Briar Sweep | U I | 2 | Deal 9 damage to ALL enemies. | 13 |
| Bite the Hand | U I | 1 | Deal 7 damage. If it has a buff, deal 7 more and Pluck. | 10 / 10 |
| Kill Two Birds | U I | 1 | Deal 6 damage to it and to another random enemy. | 9 |
| Strike While It's Hot | U I | 1 | Deal 7 damage. If the pot boiled this turn, deal 7 more. | 10 / 10 |
| Wolf at the Door | U II | 2 | Retain. Deal 18 damage. Costs 1 less for each turn it waits. | 25 |
| Bird in the Hand | R I | 1 | Deal 5 damage twice. Pluck twice. | 7 twice |
| Into the Pot With You | R II | 2 | Deal 10 damage. If it dies, it goes into the pot: Pluck 3 times. | 15 |
| Carrion Flight | R II | 2 | Apply 2 Ripe to ALL enemies. Deal 3 damage to random enemies 6 times. | 8 times |
| Last Drop | R III | 1 | Deal 7 damage for each Brew in your hand. | 10 |
| Wild Hunt | R IV | 3 | Deal 5 damage to ALL enemies 3 times. Every hit Plucks. | 7 |

### 8.3 Hex — Curses

| Card | Rarity | Cost | Text | Upgrade |
|---|---|---|---|---|
| Evil Eye | C | 1 | Deal 4 damage. Apply 3 Hexed. | 6 / 4 |
| Lock of Hair | C | 0 | Apply 2 Hexed. Pluck. | 3 |
| Third Knock | C | 1 | Apply 2 Hexed. Its Hex bursts. | 4 |
| Bad Blood | C | 2 | Apply 9 Hexed. | 13 |
| Muttered Name | U I | 1 | Apply 3 Hexed to ALL enemies. | 5 |
| Thrice Named | U I | 1 | Apply 4 Hexed. Its next burst happens twice. | 7 |
| Nail in the Doorpost | U I | 1, Rite | Whenever you apply Hexed, a random other enemy gains 1 Hexed. | 2 |
| Take Down a Peg | U I | 1 | Remove all its Block. Apply 3 Hexed. | 5 |
| Knotted Cord | U I | 1 | Apply 3 Hexed. Pot: fills two places. | 4, + Draw 1 |
| Speak Ill of the Dead | U I | 1 | Apply 5 Hexed. When it dies, a random enemy gets its Hexed. | 8 |
| Bottle Tree | U II | 1, Rite | Whenever you play a Brew, ALL enemies gain 1 Hexed. | 2 |
| Last-Breath Hex | R I | 1 | Apply 6 Hexed. When it dies, ALL enemies gain its Hexed. | 9 |
| Ill-Wishing | R II | 2, Rite | At the start of your turn, ALL enemies gain 2 Hexed. | 3 |
| Reversed Name | R II | 1 | Double its Hexed. Exhaust. | + Retain |
| Witching Hour | R III | 2 | Every Hex bursts twice. | + Retain |
| Hex in the Rafters | R III | 2, Rite | Whenever a Hex bursts, every other enemy gains 2 Hexed. | 3 |

### 8.4 Husk — Shelter

| Card | Rarity | Cost | Text | Upgrade |
|---|---|---|---|---|
| Birch-Bark Wrap | C | 1 | Gain 8 Block. | 11 |
| Thorn Hedge | C | 1 | Gain 6 Block. The first enemy to attack you this turn takes 5. | 8 / 7 |
| Snail Shell | C | 1 | Gain 6 Block. If nothing gets through this turn, gain 3 Ward Wax. | 8 / 4 |
| Shed Skin | C | 0 | Gain 4 Block. | + Draw 1 |
| Full Pot | U I | 1 | Gain 5 Block, +4 per card in the pot. | 7, +5 |
| Hedgehog Curl | U I | 1 | Gain 6 Block. Enemies that attack you this turn take 3. | 8 / 4 |
| Hard Nut to Crack | U I | 2 | Gain 15 Block. Next turn, up to 6 leftover Block becomes Ward Wax. | 20 / 9 |
| Horn Spoon | U I | 1 | Gain 6 Block. Pot: gain 3 Ward Wax when it boils. | 8 / 5 |
| Once Bitten | U I | 1 | Gain 5 Block, +1 per HP you lost last turn (max +12). | 8, max +20 |
| Witch Bottle | U I | 2, Rite | Whenever you play a Brew, gain 4 Block. | 6 |
| Ironwood | U II | 2, Rite | Whenever the pot boils, gain 5 Block. | 7 |
| Slow and Steady | R I | 1, Rite | Whenever a card goes into the pot, gain 3 Block. | 4 |
| Blackthorn Winter | R II | 2, Rite | Whenever you're attacked, the attacker takes 3 and gains 2 Hexed. | 4 / 3 |
| A Watched Pot | R III | 2, Rite | If the pot holds two cards at turn end, your Block doesn't fade. | + Retain |
| Under the Hedge | R III | 2, Rite | Whenever the pot boils, gain 4 Ward Wax. | 6 |
| Safe as Houses | R IV | 1 | Gain 6 Block, +6 per Brew in your hand. | 9, +8 |

### 8.5 Hearth — Kitchen

| Card | Rarity | Cost | Text | Upgrade |
|---|---|---|---|---|
| Put the Kettle On | C | 1 | Gain 4 Block. Your next 2 ingredients this turn are free. | 7 Block |
| Taste the Broth | C | 0 | Take a card from the pot into your hand. Mend 2. | + Draw 1 |
| Waste Not | C | 0 | Put the top card of your draw pile into the pot. | + Draw 1 |
| Feed a Cold | C | 1 | Draw 2. Mend 2. | Draw 3 |
| Stir the Pot | U I | 0 | Swap a card in your hand with one in the pot. | + Draw 1 |
| Leftovers | U I | 0 | Put a card from your discard pile into the pot. | + Draw 1 |
| For What Ails You | U I | 1 | Choose one: Mend 5; draw 2; your next 2 ingredients are free. | Choose two |
| Honey and Onion | U I | 1 | Mend 3. Remove 2 debuff stacks. Draw 1. | 4 / 3 |
| Pass the Jug | U I | 1 | Draw 2. If you hold a Brew, gain 1 Energy. | Draw 3 |
| Stone Soup | U II | 0 | Put a Junk from your hand into the pot; name its family. Draw 1. | Draw 2 |
| Tell the Bees | U II | 1, Rite | Whenever an enemy dies, Mend 3 and draw 1. | 5 / 2 |
| Too Many Cooks | R I | 0 | Put 2 cards from your hand into the pot for free. Draw 2. | Draw 3 |
| Out of the Frying Pan | R I | 1 | Fill the pot from the top of your draw pile. | + Draw 1 |
| Keep the Pot Boiling | R II | 2, Rite | Each turn, put the top card of your draw pile into the pot. | + Draw 1 |
| Hair of the Dog | R III | 0 | The next Brew you play this turn is played twice. | + Retain |
| Never Wash the Pot | R IV | 2, Rite | After each boil, one ingredient of your choice stays in the pot. | + Draw 1 when it does |

### 8.6 Fortune — Luck

| Card | Rarity | Cost | Text | Upgrade |
|---|---|---|---|---|
| Black Cat | C | 1 | Deal 5 damage. Apply 15% Misfortune. | 7 / 20% |
| Spilled Salt | C | 1 | Gain 5 Block. Apply 15% Misfortune. | 7 / 20% |
| Knock on Wood | C | 0 | Gain 3 Block, 6 if any enemy has Misfortune. | 5 / 9 |
| Many a Slip | C | 1 | Apply 10% Misfortune. Roll its Misfortune now. | 20% |
| One for Sorrow | U I | 1 | Apply 25% Misfortune. | 35% |
| Seven Magpies | U I | 1 | Apply 10% Misfortune to ALL enemies. | 15% |
| Bad Penny | U I | 1 | Apply 15% Misfortune. Whenever it misses, it gains 10% more. | 20% / 15% |
| Under the Ladder | U I | 1 | Deal 8 damage, 16 if it is Jinxed. | 11 / 22 |
| Third Time Lucky | U I | 1 | Apply 10% Misfortune. Its next roll is made three times. | 15% |
| Horseshoe over the Door | U II | 1, Rite | The first time each turn you're attacked, the attacker gains 15% Misfortune. | 25% |
| Broken Mirror | U II | 1 | Apply 40% Misfortune. Shuffle a Mirror Shard into your draw pile. | 50% |
| Rabbit's Foot | R I | 0 | Retain. Every enemy rolls its Misfortune now. | + Draw 1 |
| Finders Keepers | R II | 1, Rite | Whenever an enemy becomes Jinxed, Pluck from it. | + Draw 1 too |
| Double or Nothing | R II | 1 | Double its Misfortune. | + Retain |
| Seven Years' Bad Luck | R III | 2 | Apply 30% Misfortune. It keeps its Misfortune even when it lands. | 45% |
| Fortune Favours the Bold | R IV | 2, Rite | Jinxed enemies take double damage from you. | + Apply 20% Misfortune to ALL enemies |

**Mirror Shard** (Junk): "Unplayable. Pot: counts as Fortune." Soup Stones (Junk, one per family) are what Stone
Soup turns a Junk into.

**Shape:** 4/7/5 per family. Uncommons 28 Act I + 7 Act II. Rares 6/8/7/4 over Acts I–IV. 12 reward 0-costs plus
Nettle Tea; every Brew costs 0.

---

## 9. Hidden Recipes — every Rare hides one

If a Rare is in the pot with its two partner families (the other two places), the pot makes the Rare's Hidden
Recipe instead of the ordinary Brew. Not with Cracked Cauldron's two places or Hag Stone. The Recipe Book shows the
clue in the margin and writes the recipe in once made ("NEW RECIPE DISCOVERED").

| Rare | Partners | Recipe | Effect | Clue in the margin |
|---|---|---|---|---|
| Bird in the Hand | Fortune + Hearth | Blackbird Pie | Deal 6 damage 3 times. Draw 2. | Four and twenty, baked with a little luck. |
| Into the Pot With You | Fang + Hearth | A Fine Kettle of Fish | Deal 20 damage. If it dies, gain 2 Energy. | What went in whole comes out a supper. |
| Carrion Flight | Hex + Fortune | Crow's Feast | Apply 3 Ripe and 3 Hexed to ALL enemies. | The crows know an ill-starred field. |
| Last Drop | Husk + Hearth | Last Orders | Gain 1 Energy and draw 1 for each Brew in your hand. | Drink up — and keep your coat on. |
| Wild Hunt | Hex + Fortune | The Hunt Rides Out | Deal 8 damage to ALL enemies twice. Each gains 20% Misfortune. | Curse the night, and pray your luck holds. |
| Last-Breath Hex | Fang + Hex | Dead Man's Ale | Apply 8 Hexed to ALL enemies. | A dying curse, sharpened, served to all. |
| Ill-Wishing | Hex + Fortune | Bad Moon | ALL enemies gain 4 Hexed and 20% Misfortune. | Wish them ill under a crooked moon. |
| Reversed Name | Hex + Husk | Backwards Brew | Double every enemy's Hexed. | Read the bark backwards. |
| Witching Hour | Hex + Hearth | Midnight Broth | Every Hex bursts twice. Mend 5. | At midnight the kettle sings twice. |
| Hex in the Rafters | Fang + Hex | Smoke in the Rafters | Every Hex bursts. ALL enemies gain 4 Hexed. | Teeth and a curse, hung up to smoke. |
| Slow and Steady | Husk + Hearth | Tortoise Soup | Gain 12 Block. Your Block doesn't fade next turn. | A shell and a slow fire. |
| Blackthorn Winter | Husk + Hex | Sloe Gin | Gain 10 Block. ALL enemies gain 4 Hexed. | Sloes after the cold snap, bitter as spite. |
| A Watched Pot | Husk + Fortune | It Never Boils | Gain 20 Block. Next turn, gain 1 Energy. | Don't stare at it. Knock on wood instead. |
| Under the Hedge | Fang + Husk | Hedge Pudding | Gain 10 Ward Wax. | Thorns and bark, boiled in a cloth. |
| Safe as Houses | Husk + Hearth | Hearth and Home | Gain 8 Block for each Brew in your hand. | Walls, a fire, and full bottles on the shelf. |
| Too Many Cooks | Fang + Hearth | Spoiled Broth | Deal 6 damage to ALL enemies. Draw 3. | Everyone threw something in. |
| Out of the Frying Pan | Fang + Fortune | Into the Fire | Deal 12 damage to ALL enemies. | Leap — and hope. |
| Keep the Pot Boiling | Hex + Hearth | Perpetual Stew | Draw 2. Gain 2 Energy. | Never let it go cold; curse anyone who does. |
| Hair of the Dog | Hearth + Fortune | Morning After | Mend 10. Remove all your debuffs. | A cure that is mostly luck. |
| Never Wash the Pot | Husk + Hearth | Grandmother's Stock | Gain 2 Energy. Draw 3. Mend 6. | Seasoned since before your mother's mother. |
| Rabbit's Foot | Fang + Fortune | Jugged Hare | Deal 15 damage. It gains 30% Misfortune. | Lucky for one of you. |
| Finders Keepers | Hearth + Fortune | Magpie's Hoard | Draw 3. Gain 1 Energy. | Shiny things, kept by the hearth. |
| Double or Nothing | Hex + Fortune | Crooked Sixpence | Double every enemy's Misfortune. | Found on a crooked stile. |
| Seven Years' Bad Luck | Husk + Fortune | Cracked Glass | Every enemy is Jinxed. | A broken mirror, a cracked shell. |
| Fortune Favours the Bold | Fang + Fortune | Fool's Luck | It is Jinxed. Deal 20 damage. | Bite first, and trust the cat. |

---

## 10. Relics

| Relic | Rarity | Text |
|---|---|---|
| Rowan Pin | Common | The first card you put into the pot each turn also gives 3 Block. |
| Three-Knot Cord | Common | Whenever a Hex bursts, that enemy gains 1 Hexed. |
| Stock Bone | Common | Each fight starts with a Hearth Morsel in the pot. |
| Greasy Ladle | Uncommon | Whenever the pot boils, draw 1 card. |
| Crow's Toe | Uncommon | Your first hit each turn Plucks. |
| Found Button | Uncommon | Whenever an enemy's Misfortune misses, gain 4 Block. |
| Iron Trivet | Uncommon | At the end of your turn, gain 3 Block for each Brew in your hand. |
| Bone Strainer | Uncommon | Junk in the pot counts as a family you name when it boils. |
| **False-Bottom Pot** | Rare | The pot holds four. The Brew is made from the first three; the fourth card's gift happens when it boils. |
| **Passing Bell** | Rare | When the pot boils, every Hex bursts twice. |
| **Black Cat's Collar** | Rare | When the pot boils, Misfortune rolls twice; either roll can land. |
| **Grandam's Ember** | Rare | At the start of your turn, if the pot holds two cards, add a Hearth Morsel. |
| **Cracked Cauldron** | Shop | The pot boils at two. Brews give only those two gifts. |
| Yesterday's Jar | Shop | After each boil, the last ingredient stays. Your first ingredient each turn isn't free. |
| Apothecary's Scale | Shop | Ingredients cost no Energy. Brews lose Retain. |
| **Hag Stone** | Shop | Two of one family make a Strong Brew. You can't make Hidden Recipes. |
| Blood Pudding | Shop | Every Morsel fills two places. Whenever you Pluck, lose 1 HP. |
| Mandrake Root | Shop | Whenever the pot boils, gain 1 Energy and lose 2 HP. |

**Bold** = bends the pot's core rule. Every Shop relic is a rule with a price.

---

## 11. Card progression

Same machinery and shape as the Lieutenant and the Apprentice.

- **Start:** 30 cards — 12 Commons, 12 Uncommons, the 6 Act I Rares — and 9 relics: Rowan Pin, Three-Knot Cord,
  Stock Bone, Greasy Ladle, Crow's Toe, Bone Strainer, Cracked Cauldron, Yesterday's Jar, Mandrake Root.
- **Boosters:**

| Level | Booster | Relic |
|---|---|---|
| 2 | Teeth I | – |
| 3 | Curses I | Hag Stone |
| 4 | Shelter I | Iron Trivet |
| 5 | Kitchen I | Apothecary's Scale |
| 6 | Luck I | Found Button |
| 7 | Teeth II | Blood Pudding |
| 8 | Curses II | Passing Bell |
| 9 | Shelter II | – |
| 10 | Kitchen II | False-Bottom Pot |
| 11 | Luck II | Black Cat's Collar |
| 12 | Crossings | Grandam's Ember |
| 13 | The final folder | – |

---

## 12. Presentation (Godot)

- **The pot** on the fight screen: its cards inside as small cards (cost, name, family colour); hover shows the full
  card. Morsels as small tokens. Dragging a card over the pot previews what it would make; an unfound Hidden Recipe
  previews as "something new…".
- **Family badges** on every card face in her runs (her cards and the general pool): the family's word in its
  colour. Other characters never see them. Icons may replace the words later (found icons, picked by the user).
- **Statuses:** Misfortune as % next to the intent; a Jinxed intent is struck through; Hexed shows what it bursts
  for at the next boil.
- **Recipe Book:** Everyday Brewing (the 35 family Brews), Notes in the Margin (the 25 Hidden Recipes, clue until
  found).

## 13. General pool

The 70 general cards keep the families GENERAL_POOL_PLAN.md §4 gave them (Fortune included; WitchFamilies.cs). Only
the display is new. Cards a fight or relic lays in the hand stay uncookable.

## 14. Rulings made while writing the doc from the chat text

1. *Pot: counts as two* (Knotted Cord) is written **Pot: fills two places** — the same rule, said exactly.
2. Horn Spoon's Ward Wax comes **when the pot boils**, not on the Brew card, so every Brew's text stays exact.
3. False-Bottom Pot: the fourth card's gift **happens when it boils** (at a random enemy where it needs one), for
   the same reason.
4. Apothecary's Scale: Brews lose Retain — paid at the end of her turn (the Brews in hand are exhausted).
5. A Watched Pot reads the pot at the end of her turn. Two texts were cut to 14 words while building: Too Many Cooks
   ("Put 2 cards…", it takes fewer when the hand has fewer) and A Watched Pot, whose upgrade is Retain (the chat's
   "+ Gain 8 Block" ran too long).
6. Bone Strainer's family is named **when the pot boils**.
7. Ripe and Crow's Toe pluck **Fang** Morsels; a Brew that plucks would too (none does).
