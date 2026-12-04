# The Bureaucrat — Master Canon v2

> **Character:** The Bureaucrat (`bureaucrat`)
> **Status:** approved in chat 2026-12-04 (three rounds). Mechanics are canon; numbers are drafts until hand play.
> **Replaces:** `bureaucrat_final_cards.md` (v1, kept as the record of the shelved pool).

## 0. Decisions (user, 2026-12-04)

1. **Complexity:** the Bureaucrat is the *harder* character (Lieutenant easy, Apprentice a bit harder, Witch
   medium, Bureaucrat harder, Beggar extremely hard). Straightforward to play, higher skill cap.
2. **The form deck.** Forms are cards in a second deck, shuffled like the normal deck. Turn 1 draws two (today's
   and tomorrow's), every later turn one. A form is completed at most once per fight: a completed form is filed
   away (shown as Archived) until the next fight; an unfinished one is shuffled back into the form deck.
3. **Upgrading a form** gives it more or fewer boxes and makes it stronger, as other upgrades do.
4. **Paperwork** hits for its stacks every time a form is completed, and does not go down. Nothing else makes
   it tick on an enemy.
5. **Queued cards** resolve at turn start and stamp boxes; the Queue is shown.
6. **Seal and Ratify** are tied to the forms: a Ratify stamps today's next box; Ratified stacks and stays across
   turns until the enemy is hit; a Seal box only needs an enemy that has Ratified.
7. **Five axes stay:** Paperwork, Doubt, Seal and Ratify, Queue, Archive and Junk. Paperwork is cut down, the
   others carry their own payoffs.
8. **Plain names** (no literary quotes). New card ids, so the old pool can be shelved like the old Apprentice.
9. Corrections in round 3: Spot Check costs 3 (upgrade 2); Strong Binder costs 2 (7 Block, 1 Doubt; upgrade 10
   and 2); there is no Innate in the game; a Seal box needs no hit.
10. Rulings approved: Ratified loses its stack at the end of the turn it was hit; Archive is any effect that
    exhausts a card; a form that leaves today's place loses its stamps (unless Paperweight).

## 1. Identity

He is the Third Clerk of the Municipal Office of Licences and Permissions. He has never done anything without the
proper form, and he will not start now. He is not strong, he is thorough: things happen to his enemies because
the paperwork says they must.

- **Fantasy:** *Everything in order.*
- **Core question:** *What does today's form ask for, and can you play it in that order?*

| Character | Defining choice |
|---|---|
| Lieutenant | Make a promise, keep it, or break ranks at a cost? |
| Apprentice | Which brooms sweep, which hold water, and when does the flood come? |
| Hedge Witch | Play it now, or what will it become in the pot? |
| **Bureaucrat** | **What does today's form ask for, and can you play it in that order?** |

Max HP 70 (draft). Energy 3, draw 5 (game defaults).

## 2. His rules

1. **The form deck.** A second deck of form cards, shuffled at the start of each fight. Turn 1 draws two forms:
   **today's** and **tomorrow's**. Each later turn, tomorrow's form becomes today's and a new one is drawn as
   tomorrow's. An empty form deck draws nothing.
2. **Boxes.** A form has 1–5 boxes in a fixed order. Only the next box can be stamped:

   | Box | Stamped when… |
   |---|---|
   | Deed | you play a Deed |
   | Working | you play a Working |
   | Archive | you Archive a card |
   | Seal | it is the next box while any enemy has Ratified |
   | Any | you play any card |

3. **Approved.** When the last box is stamped (after the card that stamped it has finished): every enemy loses HP
   equal to its Paperwork (ignores Block; the Paperwork stays); then you get the form's reward; then the form is
   filed away (shown as Archived) for the rest of the fight.
4. **Unfinished forms** are shuffled back into the form deck at the end of your turn and lose their stamps.
5. **Paperwork** never fades. *On an enemy* it does nothing but hit when a form is Approved. *On you* (enemies and
   curses put it there) it is unchanged: at the end of your turn you lose HP equal to your Paperwork.
6. **Doubt** (unchanged, shared with the general pool): the enemy's next attack deals 25% less; each attack uses up
   1 Doubt.
7. **Seal:** at 3 Seal, the 3 are spent and the enemy gains 1 **Ratified**. That Ratify also stamps today's next
   box, whatever it asks for.
8. **Ratified** stacks and stays. While an enemy has Ratified, your Deeds deal double damage to it. The first turn
   one of your Deeds hits it, it loses 1 Ratified at the end of that turn. A Ratified enemy you do not hit keeps it.
9. **Queue:** the card is paid now and resolves at your next turn start — after the forms move up, before your
   draw, oldest first. Queueing a card stamps nothing; a Queued card stamps boxes when it resolves, as if played.
10. **Archive:** any *effect* that exhausts a card Archives it (general-pool exhaust effects included). Playing a
    card that Exhausts does not.
11. **Stamp:** (keyword) an extra effect that happens only if this card stamped a box.

Rulings made while writing this doc:

- Stamps only land on today's form, which exists only during your turn; a Ratify during an enemy's turn stamps
  nothing.
- A filed (Approved) form is not an Archived card: it does not count for Records Room, Register of the Dead or any
  other Archive payoff, and it is never in the Exhaust pile.
- Junk you play (Duplicate Copy) stamps an Any box.

## 3. Starter (10 cards, 4 forms)

| Card | Id | Type | Cost | Text | Upgrade |
|---|---|---|---|---|---|
| Paper Cut ×4 | `bu_paper_cut` | Deed | 1 | Deal 6 damage. | 9 |
| Under the Desk ×4 | `bu_under_the_desk` | Working | 1 | Gain 5 Block. | 8 |
| Strong Binder | `bu_strong_binder` | Working | 2 | Gain 7 Block. Apply 1 Doubt. | 10 Block, 2 Doubt |
| Permit A38 | `bu_permit_a38` | Working | 1 | Apply 4 Paperwork. Stamp: apply 2 more. | 6 / 3 |

| Form | Id | Boxes | Approved | Upgraded |
|---|---|---|---|---|
| Chit | `bu_form_chit` | Working, Deed, Deed | Gain 1 Energy. | Working, Deed |
| Voucher | `bu_form_voucher` | Deed, Working, Working | Draw 2. | Deed, Working |
| Day Sheet | `bu_form_day_sheet` | Deed, Deed | Gain 6 Block. | Deed ×3: gain 10 Block, apply 1 Doubt to ALL enemies |
| Application | `bu_form_application` | Working, Working, Deed | Every enemy gains 1 Seal. | Working ×2, Deed ×2: every enemy gains 2 Seal |

## 4. Reward forms (12)

Rarity column: C/U/R and the first act it may be offered.

| Form | Id | Rarity | Boxes | Approved | Upgraded |
|---|---|---|---|---|---|
| Affidavit | `bu_form_affidavit` | C I | Working, Archive, Deed | Draw 2. Gain 1 Energy. | Archive, Deed |
| Declaration | `bu_form_declaration` | C I | Deed, Working, Deed, Working | Apply 2 Doubt to ALL enemies. Gain 8 Block. | Deed, Working, Deed |
| Licence | `bu_form_licence` | C I | Archive, Archive | Gain 2 Energy. | Archive ×3: gain 3 Energy, draw 2 |
| Memorandum | `bu_form_memorandum` | C I | Any ×4 | Draw 2. | Any ×3 |
| Charge Sheet | `bu_form_charge_sheet` | U I | Seal, Deed | Gain 2 Energy. | Seal |
| Deposition | `bu_form_deposition` | U I | Deed, Archive, Deed | Queue a card from your hand for free. | + Any box: Queue up to 2 |
| Testimonial | `bu_form_testimonial` | U I | Working ×4 | Gain 14 Block. Apply 2 Doubt to ALL enemies. | Working ×3 |
| Circular | `bu_form_circular` | U I | Deed ×3 | Every enemy gains 2 Seal. | Deed ×2 |
| Mandate | `bu_form_mandate` | U II | Working, Seal, Deed, Deed | Draw 3. Gain 1 Energy. | Working, Seal, Deed |
| Letters Patent | `bu_form_letters_patent` | R II | Seal, Any, Seal | Paperwork hits once more. | Seal, Seal |
| Indenture | `bu_form_indenture` | R III | Working, Archive, Seal, Deed | Tomorrow's form becomes today's form now. | Working, Archive, Seal |
| Annual Return | `bu_form_annual_return` | R III | Deed, Working, Deed, Working, Deed | Gain 1 Energy. It is not filed away: it goes back into the form deck. | 4 boxes |

Forms are offered in his card rewards (at most one form per screen, about every third screen) and in shops;
upgrades and removal treat them as cards.

## 5. Cards (80)

Five axes, each 4 Common, 7 Uncommon, 5 Rare. Commons from Act I; Uncommons 28 Act I + 7 Act II; Rares 6/8/7/4 over
Acts I–IV. 24 Deeds, 40 Workings, 16 Rites; 13 cost 0. "It" = the target. Rites Exhaust when played (added
automatically). The Upgrade column lists only what changes. Ids are `bu_` + the name in snake case.

### 5.1 Paperwork

| Card | Rarity | Type, cost | Text | Upgrade |
|---|---|---|---|---|
| Small Print | C | Deed 1 | Deal 5 damage. Apply 2 Paperwork. | 7 / 3 |
| Foolscap | C | Working 1 | Apply 4 Paperwork. Stamp: draw 1. | 6 |
| Ream | C | Working 2 | Apply 3 Paperwork to ALL enemies. | 5 |
| Postscript | C | Working 0 | Apply 2 Paperwork. | 3 |
| Itemised Bill | U I | Deed 1 | Deal 6 damage, +1 for each Paperwork on it (max +10). | 9 |
| Dossier | U I | Working 1 | Gain 4 Block, +1 for each Paperwork on it (max +10). | 7 |
| Supplement | U I | Working 1 | Apply 3 Paperwork. Stamp: apply it to ALL enemies instead. | 5 |
| Arrears | U I | Working 1 | Apply 2 Paperwork for each box stamped this turn. | 3 |
| Red Ink | U I | Working 1 | Double its Paperwork (at most +8). | +12 |
| Cross-Reference | U II | Working 1 | Every other enemy gains half its Paperwork. | + Draw 1 |
| Carbon Copy | U II | Working 0 | Apply 2 Paperwork. Add a Duplicate Copy to your hand. | 4 |
| Spot Check | R I | Working 3 | Its Paperwork hits now. Exhaust. | Costs 2 |
| Endless Suit | R II | Rite 2 | When a form is Approved, every enemy gains 1 Paperwork. | 2 |
| Final Demand | R II | Deed 2 | Deal 12 damage, doubled if it has 10+ Paperwork. | 16 |
| Blanket Approval | R III | Working 2 | Today's form is Approved. You can't play more cards this turn. | Retain |
| Grand Ledger | R IV | Rite 3 | When a form is Approved, Paperwork hits twice. | When played, stamp the next box |

### 5.2 Doubt

| Card | Rarity | Type, cost | Text | Upgrade |
|---|---|---|---|---|
| Objection | C | Working 1 | Gain 5 Block. If it intends to attack, apply 2 Doubt. | 8 / 3 |
| Hearsay | C | Working 0 | Apply 1 Doubt. Draw 1. | 2 Doubt |
| Leading Question | C | Deed 1 | Deal 7 damage. Stamp: apply 2 Doubt. | 10 |
| Caveat | C | Working 1 | Gain 6 Block. Apply 1 Doubt to ALL enemies. | 9 |
| Rebuttal | U I | Deed 1 | Deal 6 damage. Gain 3 Block for each Doubt on it. | 9 / 4 |
| Cross-Examination | U I | Deed 2 | Deal 8 damage, +4 for each Doubt on it. | 12 / +5 |
| Point of Order | U I | Working 1 | Apply 3 Doubt. Stamp: gain 6 Block. | 4 / 8 |
| Demurrer | U I | Rite 1 | Whenever an attack uses up Doubt, gain 3 Block next turn (§10.18). | 5 |
| Disclaimer | U I | Working 1 | Gain 4 Block. Apply 2 Doubt to each enemy that intends to attack. | 7 / 3 |
| Plea | U I | Working 1 | Gain 4 Block for each Doubt on ALL enemies (max 20). | 5 / max 25 |
| Reasonable Doubt | U II | Rite 1 | Enemies with 3+ Doubt deal 50% less instead of 25%. | 2+ |
| The Doorkeeper | R I | Rite 2 | Once each enemy turn, an attack from an enemy with 3+ Doubt deals 0. It loses 3 Doubt. | 2+ / loses 2 |
| Burden of Proof | R II | Deed 2 | Deal 14 damage, +5 for each Doubt on it. Remove its Doubt. | 20 |
| Contempt | R III | Working 1 | Double the Doubt on ALL enemies. Exhaust. | No Exhaust |
| Dissenting Opinion | R III | Rite 2 | Whenever an attack uses up Doubt, that enemy gains 1 Seal. | + Gain 2 Block next turn |
| Grand Inquest | R IV | Deed 3 | Deal 8 damage to ALL enemies, +4 for each Doubt each one has. | 12 / +5 |

### 5.3 Seal and Ratify

| Card | Rarity | Type, cost | Text | Upgrade |
|---|---|---|---|---|
| Sealing Wax | C | Working 1 | Apply 2 Seal. Gain 4 Block. | 7 Block |
| Wax Jack | C | Deed 1 | Deal 6 damage. Apply 1 Seal. Stamp: apply 1 more. | 9 |
| Initials | C | Deed 0 | Deal 3 damage. Apply 1 Seal. | 5 |
| Attestation | C | Working 0 | Apply 1 Seal. Stamp: draw 1. | Always draw 1 |
| Second Signature | U I | Deed 1 | Deal 7 damage. If it is Ratified, stamp the next box. | 10 |
| Endorsement | U I | Working 1 | Apply 1 Seal to ALL enemies. | + Gain 5 Block |
| Embossing | U I | Deed 2 | Deal 5 damage 3 times. Each hit applies 1 Seal. | 7 |
| Notarise | U I | Working 1 | If it has 2+ Seal, remove them and Ratify it. Draw 1. | 1+ Seal |
| Sealing Clerk | U I | Rite 1 | Whenever you Ratify an enemy, gain 4 Block. | 6 |
| Wax Wafer | U I | Working 1 | Retain. Apply 2 Seal. | + Gain 4 Block |
| Impress | U II | Deed 1 | Deal 6 damage, +6 for each Ratified it has. | 9 / +8 |
| Privy Seal | R I | Working 1 | Ratify it. Exhaust. | Retain |
| Royal Assent | R II | Working 2 | Ratify every enemy that has Seal; they lose their Seal. | + Gain 5 Block |
| Fresh Wax | R II | Rite 2 | Whenever one of your Deeds hits a Ratified enemy, it gains 1 Seal. | When played, apply 2 Seal to ALL enemies |
| Seal of Office | R III | Deed 2 | Deal 10 damage twice. If it is Ratified, it gains 1 Ratified. | 14 |
| Proclamation | R IV | Deed 3 | Deal 10 damage to ALL enemies. Ratify each of them. | 15 |

"Ratify it" = it gains 1 Ratified and today's next box is stamped, as at 3 Seal.

### 5.4 Queue

| Card | Rarity | Type, cost | Text | Upgrade |
|---|---|---|---|---|
| Adjournment | C | Working 1 | Queue: gain 11 Block. | 15 |
| Deferred Payment | C | Deed 1 | Queue: deal 13 damage. | 18 |
| Agenda | C | Working 0 | Queue: draw 2. | 3 |
| Reschedule | C | Working 0 | Swap today's form and tomorrow's. Draw 1. | Retain (§10.17) |
| Case Load | U I | Deed 1 | Deal 6 damage, +4 for each Queued card. | 9 / +5 |
| Out-Tray | U I | Rite 1 | Whenever a Queued card resolves, deal 4 damage to a random enemy. | 6 |
| Pigeonhole | U I | Working 0 | Queue a card from your hand. It costs 1 less. | 2 less |
| Night Session | U I | Working 0 | Resolve your oldest Queued card now. | + Draw 1 |
| Diary Entry | U I | Working 1 | Queue: gain 5 Block. Stamp the next box. | 8 |
| Waiting List | U I | Deed 2 | Queue: deal 8 damage to ALL enemies. | 12 |
| Late Sitting | U II | Rite 1 | The first card you Queue each turn costs 0. | + Draw 1 when you do |
| Paperweight | R I | Rite 2 | Unfinished forms keep their stamps when shuffled back. | When played, stamp the next box |
| Overdue Dispatch | R II | Deed 3 | Queue: deal 30 damage. | 40 |
| Waiting Bench | R III | Working 1 | Queue up to 3 cards from your hand. They cost 0. Exhaust. | 4 cards |
| Carry Forward | R III | Rite 2 | At the end of your turn, Queue a card from your hand for free. | Up to 2 cards |
| Clearance | R IV | Working 2 | Resolve all your Queued cards now. Draw 1 for each. | Retain |

### 5.5 Archive and Junk

| Card | Rarity | Type, cost | Text | Upgrade |
|---|---|---|---|---|
| Paper Spike | C | Working 1 | Archive a card from your hand. Gain 7 Block. | 10 |
| Weeding | C | Working 0 | Archive a card from your hand. Draw 1. | Draw 2 |
| Waste-Paper Basket | C | Deed 1 | Deal 9 damage. Add a Duplicate Copy to your discard pile. | 13 |
| Misfiling | C | Working 1 (§10.17) | Draw 2. Add a Misfiled Paper to your discard pile. | 3 |
| Records Room | U I | Rite 1 | Whenever you Archive a card, gain 3 Block. | 4 |
| Disposal Order | U I | Working 0 | Archive all Junk in your hand. Draw 1 for each. | + Gain 1 Energy if any |
| Retention Schedule | U I | Working 1 | Look at the top 3 cards of your draw pile. Archive any of them. Draw 1. | Top 5 |
| Pulp | U I | Deed 1 | Archive a card from your hand. Deal 10 damage, or 16 if it was Junk. | 13 / 21 |
| Box File | U I | Working 1 | Archive a card from your hand. Put a card from your discard pile into your hand. | + Gain 4 Block |
| Dead Letter Office | U II | Deed 1 | Deal 3 damage to ALL enemies for each Junk in your Exhaust pile (max 8). | 4 |
| Strongroom | U II | Rite 1 | Once a turn, when you Archive a Junk card, gain 1 Energy. | + Draw 1 |
| Register of the Dead | R I | Deed 2 | Deal 5 damage for each card Archived this fight (max 8). | 7 |
| Incinerator | R I | Deed 2 | Archive all Junk in your hand and discard pile. Deal 6 damage to ALL enemies for each. | 8 |
| Muniment Room | R II | Rite 2 | The first card you Archive each turn comes back next turn as a free copy that Exhausts. | The first two cards |
| Paper Mill | R II | Rite 1 | At the start of your turn, add a Duplicate Copy to your hand. | Two |
| Clean Desk | R III | Working 1 | Archive your hand. Draw that many cards. Exhaust. | +1 card |

**Junk** (existing ids, not rewards): Red Tape (Unplayable), Duplicate Copy (0, Exhaust), Misfiled Paper (1, Draw 1,
Exhaust).

## 6. Relics (18)

**Bold** = bends one of his core rules. Every shop relic is a rule with a price. Ids are `bu_relic_` + snake case.

| Relic | Rarity | Text |
|---|---|---|
| Blotting Sand | Common | Whenever a form is Approved, gain 4 Block. |
| Inkstand | Common | At the start of each fight, apply 3 Paperwork to ALL enemies. |
| Letter Opener | Common | Whenever you Archive a Junk card, draw 1. |
| **Rubber Stamp** | Uncommon | Your first card each turn stamps the next box, whatever it asks for. |
| **Carbon Paper** | Uncommon | When a form is Approved, the next form starts with its first box stamped. |
| Signet Ring | Uncommon | Whenever you Ratify an enemy, draw 1. |
| Pending Tray | Uncommon | Whenever a Queued card resolves, gain 3 Block. |
| Ear Trumpet | Uncommon | At the start of your turn, apply 1 Doubt to a random enemy that intends to attack. |
| **Seal Press** | Rare | Enemies are Ratified at 2 Seal instead of 3. |
| **Double Entry** | Rare | When a form with 4+ boxes is Approved, Paperwork hits twice. |
| **Night Porter** | Rare | At the end of your turn, your oldest Queued card resolves. |
| Dead Letter Box | Rare | Whenever you Archive a card, deal 3 damage to ALL enemies. |
| Clerk's Bonus | Shop | When a form is Approved, gain 1 Energy. You can't see tomorrow's form. |
| **Express Lane** | Shop | Forms have one box fewer. Approved forms don't make Paperwork hit. |
| Burn Bag | Shop | Whenever you Archive a card, draw 1. At the end of your turn, add a Red Tape to your discard pile. |
| **Ticket Roll** | Shop | Queued cards resolve twice. You draw 1 fewer card each turn. |
| **Witness Box** | Shop | Doubt makes attacks deal 50% less instead of 25%. Enemies lose all Doubt at the end of their turn. |
| **Lead Seal** | Shop | Each Ratify gives 2 Ratified, but no longer stamps a box. |

## 7. Card progression

Same machinery and shape as the other three.

- **Start:** 30 cards (12 of the 20 Commons, 12 Uncommons, the 6 Act I Rares), 8 forms (the 4 starter forms and the
  4 Common forms) and 9 relics: Blotting Sand, Inkstand, Letter Opener, Rubber Stamp, Signet Ring, Pending Tray,
  Clerk's Bonus, Express Lane, Burn Bag.
- **Boosters** (each brings 4–5 cards of its axis, 50 in all):

| Level | Booster | Form | Relic |
|---|---|---|---|
| 2 | Paperwork I | – | – |
| 3 | Doubt I | Testimonial | Witness Box |
| 4 | Seal I | Charge Sheet | Lead Seal |
| 5 | Queue I | Deposition | Ticket Roll |
| 6 | Archive I | – | – |
| 7 | Paperwork II | Letters Patent | Double Entry |
| 8 | Doubt II | – | Ear Trumpet |
| 9 | Seal II | Circular, Mandate | Seal Press |
| 10 | Queue II | – | Night Porter |
| 11 | Archive II | – | Dead Letter Box |
| 12 | Crossings | Indenture | Carbon Paper |
| 13 | The final folder | Annual Return | – |

## 8. Presentation (Godot)

- **The desk** beside him: today's form large, its stamped boxes inked; tomorrow's form smaller (hidden under
  Clerk's Bonus). Hovering a form enlarges it. Counters for the form deck and the filed forms.
- **The Queue** as a row of small cards, oldest first.
- Hand cards that fit the next box glow; so does a card's "Stamp:" line when it would stamp.
- An enemy's Ratified shows its stacks; a mark while it was hit this turn (it loses one at turn end).
- Form cards show their boxes as a row of words in their rules text (icons may come later, found, not drawn).

## 9. General pool

Unchanged. General cards stamp Deed, Working and Any boxes by their type; general effects that exhaust a card
stamp Archive boxes and count as Archiving. Doubt stays the shared debuff. Paperwork put on the player by enemies
and curses keeps its end-of-turn tick.

## 10. Rulings made while building (2026-12-04)

1. **Seal becomes Ratified on his desk status**, whoever applied the Seal (a card, a form, a rite, an enemy's own
   Doubt being spent under Dissenting Opinion): the status hears every Seal application and converts at 3 (2 under
   Seal Press).
2. **Archive tally:** his desk counts every card of his an effect moves to the Exhaust pile one at a time (the Archive
   box, Records Room, Register of the Dead…). A bulk move ("exhaust your hand") stamps Archive boxes but is not
   tallied; none of his own cards moves in bulk (Clean Desk Archives card by card, skipping itself).
3. **Late Sitting** reads "Once a turn, when you Queue a card, gain 1 Energy" (+: and draw 1): a refund of the first
   Queue, which also covers cards Queued by Pigeonhole and Waiting Bench at their reduced price.
4. **Retention Schedule** Archives *one* of the top 3 (5) cards; the engine's chooser takes one card.
5. **Ticket Roll:** the second resolution of a Queued card runs at the enemy with the least HP (its locked target is
   gone by then).
6. **Ear Trumpet** gives the Doubt to the first enemy (in order) that intends to attack, not a random one.
7. **Reasonable Doubt and Witness Box** put a visible *Deep Doubt* status on an enemy while it qualifies (it makes its
   attacks deal 50% less with its Doubt); his desk keeps it in step with the enemy's Doubt.
8. **The Doorkeeper** is the old Guest Right's rule: the HP an attack took is given back at once and the enemy loses
   the Doubt.
9. **Muniment Room** marks the very card(s) it Archives that turn; at the next turn start each marked card comes back
   as a Temporary copy, with one free card play each. (First built as a free choice from the whole Exhaust pile, which
   let it copy played Rites, itself included, every turn; fixed in the audit.)
10. **Blanket Approval** closes the office with the engine's Stun until the end of that turn.
11. **Forms in rewards:** offered on his reward curve like his cards (12 forms among 92 entries); no hard cap of one
    per screen.
12. **No form waiting as tomorrow's:** today's form is drawn straight from the form pile, so an unfinished form shuffled
    back at the turn's end is on the desk again the next turn (not a turn late). Indenture's "now" does the same.
13. **Endless Suit** is paid by the desk after the Approval's Paperwork hits, on every enemy, so no enemy is hit by
    Paperwork the same Approval just gave it.
14. **"For each" damage** (Register of the Dead, Dead Letter Office, Incinerator) deals no hit at all when the count
    is 0: a 0-damage hit would still be the first hit on a Ratified enemy and cost it a stack at the turn's end.
15. **"At the start of each fight / your turn" relics** (Inkstand, Ear Trumpet) act on the turn's opening hand: a
    relic's rule arrives after the first turn has started, so a turn-start trigger would miss turn one.
16. **Deep Doubt** goes when an attack spends the enemy's last Doubt (an expiry, not a removal) as well as when the
    Doubt is removed.
17. **No 0-cost card draws more cards than itself** (the whole-run walk found a turn that never ended: Misfiling and
    Disposal Order feeding each other at 0 Energy). **Misfiling costs 1** (Draw 2 / Draw 3 and a Misfiled Paper);
    **Reschedule+** is "Retain. Swap today's form and tomorrow's. Draw 1." instead of Draw 2.

Audit 2 (2026-12-04, every card, form, relic and Rite, his combinations, the general cards and relics in his hands,
and the run-level overlaps):

18. **Demurrer and Dissenting Opinion+ pay their Block next turn** (Promised Block): the attack that spent the Doubt
    has already landed and his Block is swept at his turn start, so Block gained then guarded nothing.
19. **A Queue choice never offers an Unplayable card** (Pigeonhole, Waiting Bench, Carry Forward, Deposition): a
    Queued card is played when it resolves, and Red Tape used to resolve, stamp a box and count as a resolution.
20. **Doubt on the player is not his desk's business.** Many enemies apply Doubt to him: his own Doubt never turns
    Deep under Witness Box or Reasonable Doubt, his own blow spending it pays no Demurrer or Dissenting Opinion, and
    Seal is never turned into Ratified on him.
21. **Second copies stack:** The Doorkeeper works once each enemy turn per stack, Muniment Room brings back its count
    of cards per stack. Reasonable Doubt and Paperweight are on/off rules; a second copy adds nothing.
22. **An empty application is no application** (engine): "double its Paperwork / Doubt" on an enemy with none, or
    "half its Paperwork" from an enemy with none, leaves no 0-stack status and is not heard by "whenever you apply"
    rules (Bill of Attainder would have turned it into real Doubt).
23. **Forms in run events:** event choosers (markings, inscriptions, remove, duplicate) may pick a form. Remove,
    duplicate, upgrade and transform work on it as on any card; a marking or inscription on a form does nothing,
    since forms are never drawn into the hand or played. Left to the player's choice.

