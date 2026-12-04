# The Bureaucrat, rebuilt — build plan

Design canon: `source-data/design/bureaucrat_master.md` (v2, approved in chat 2026-12-04). Its rules, names and
interactions are canon; its numbers are balance drafts. The user asked for all five steps in order (2026-12-04):
1. this plan and the design doc; 2. the engine's form deck; 3. the 80 cards, 16 forms, 18 relics and the progression;
4. the Godot desk and the Queue row; 5. the audit test, bot runs and golden runs.

## 0. Decisions

| # | Decision | Source |
|---|---|---|
| B1 | Id stays `bureaucrat` (every older save reads as him). The old pool goes on the shelf behind `Archived.Bureaucrat`; the new one lives in `Converter/Bureaucrat/`. Card ids `bu_*`, forms `bu_form_*`, relics `bu_relic_*`. | user (new ids), mine (prefix) |
| B2 | Forms are real cards in the run deck, routed at fight start into a separate **form pile** (the card carries a `Form` sheet). Rewards, shops, upgrades and removal need nothing new. | user (cards), mine (how) |
| B3 | The desk is engine state on the hero (like the broom line): today's and tomorrow's form, the stamps, the per-turn flags. Filed forms go to their own zone, not the Exhaust pile, so no Exhaust or Archive payoff ever sees them and nothing can copy a form into the hand. | mine |
| B4 | Box kinds are generic in the engine: *a played card with tag T*, *any card*, *a card exhausted by an effect*, *an opponent with status S*. Content names them Deed, Working, Any, Archive, Seal. | mine |
| B5 | Paperwork keeps its id and splits by side: on a player character it ticks at the end of its turn as before (enemies, curses and events that put it on you keep working); on an enemy it never ticks and hits when a form is Approved. The one event that gives every enemy Paperwork (Act III "complain") gives Liable instead, so it does something for every character. | mine (canon §2.5) |
| B6 | Doubt is unchanged (shared with the general pool). Seal and Ratified are his alone and change freely. | mine |
| B7 | Ratified: a passive on the status doubles direct damage taken while it has stacks; the first turn a Deed hits it, it loses 1 at the end of that turn. | canon §2.8 |
| B8 | Approval waits for the action that stamped the last box to finish; outside an action it happens at once. Order: the Paperwork hit (content, on the FormApproved moment), then the form's own program (its reward), then the form is filed. | canon §2.3 |
| B9 | A card is marked `form_stamped` when it stamps a box (cleared on its next play), so a "Stamp:" rider is an ordinary condition on the played card's mark. | mine |
| B10 | Queueing a card stamps nothing; resolving it stamps by its type, as a play. | canon §2.9 |
| B11 | "Archive" = a card moved to the Exhaust pile by an effect: `MoveCardToZoneEffectRequest` gains `AsPlayed`, set by every path that routes a played or resolved card; `CardMovedToZoneCombatEvent` carries it. The Archived tally is applied by his rule from that event, not by each card. | canon §2.10 |
| B12 | Forms appear in his card rewards through his reward pool, at most one per screen; shops offer them like cards. | canon §4 |

## 1. Core (RogueDeck-Core): the form deck

New folder `src/RogueDeck.Core/Combat/Forms/`, after the brooms' pattern.

**1a. Data.** `FormSheet` on `CardDefinition`/`CardData`/`CardBlueprint` (`Boxes`, `Returns`). `FormBox(Kind, Tag?,
Status?)`, `FormBoxKind { Played, Any, Exhausted, OpponentStatus }`. Absent from the wire when null.

**1b. Zones.** `CardZone.FormPile`, `CardZone.Desk`, `CardZone.FiledForms`, appended; snapshot, restore, hash and the
Studio vocabulary know them. Fight setup deals every card with a sheet into the form pile and shuffles it with the
fight's seed.

**1c. `FormRules`** (registry + run blueprint, null in a game without forms): `Keeper` status (whoever wears it keeps
a desk), `Bends` (status-carried, like `BroomBend`): `FirstCardStampsAny`, `CarryFirstStamp`, `FewerBoxes`,
`KeepStamps`, `HideTomorrow`.

**1d. `DeskState`** by keeper: `TodayId`, `TomorrowId`, `Stamps`, `StampedThisTurn`, `AnyStampUsed`, `CarryStamp`,
`PendingApproval`, `Opened`. Snapshot, restore and hash lines only when a desk exists.

**1e. The engine (`FormEngine`).**
- Keeper turn start (registered before the Queue window): tomorrow → today, draw a new tomorrow (turn 1: draw two);
  Carbon Paper's carried stamp; settle Seal boxes.
- Keeper turn end: today's unfinished form back into the form pile at a random place (stamps kept on the card under
  `KeepStamps`), stamps and per-turn flags reset.
- Stamping: a played card (in `EnqueueCardPlayEffects`, after the action opens, not for a Queue card); a resolving
  Queued card (in `QueueResolution`); a card exhausted by an effect (`CardMovedToZone`, `AsPlayed` false); an
  opponent status box whenever it is next and some living opponent has the status (checked after each stamp, when
  today's form changes, and when that status is applied/merged/changed). Rubber Stamp's bend stamps the first card of
  each turn whatever the box asks.
- Approval: at the end of the stamping action (CloseAction / the queue's terminal), or at once outside one: raise
  `FormMoment.Approved` (amount = boxes), then run the form's program with the keeper as source, then file it (or
  shuffle it back if `Returns`).
- `FormMoment` events: `BoxStamped`, `Approved`, with a trigger context like the brooms'; `TriggerEvent.FormBoxStamped`
  and `TriggerEvent.FormApproved`.

**1f. Vocabulary.** `node.form` with `FormMove { StampNext, ApproveToday, SwapForms, AdvanceNow }`; `expr.form`
(`formValue`) with `FormField { StampedThisTurn, BoxesLeft, Boxes, FormsLeft, FormsFiled }`. CombatJson registration
and the Scenario authoring model.

**1g. `DeskView`** (public reads for Godot): today's/tomorrow's instance and definition, effective boxes, stamps,
hidden tomorrow, form pile and filed counts.

**1h. Tests** (`tests/RogueDeck.Sandbox.Tests/FormTests.cs`): dealing and shuffling, turn-1 two forms, advance, the
four box kinds, Queue resolution stamping, effect-exhaust vs played-exhaust, Seal box settling, approval order and
waiting for the action, filing, `Returns`, reshuffle of an unfinished form, every bend, every node, snapshot/restore
round trip and hash stability for fights without a desk.

## 2. Content (bnb-content)

**2a. Shelf.** `Archived.Bureaucrat => true`, `WithBureaucrat`/`WithNewBureaucrat` gates in `FinalCards`,
`FinalRelics`, `ConversionPools`, `BlueprintAssembler` (exclusive list, statuses), `Tutorial`, `Compendium`,
`ArtSlots`. The old starters and Junk stay where events and enemies still name them. Old tests move to
`Tests/Archived/Bureaucrat/`.

**2b. `Converter/Bureaucrat/`.** `BuCharacter` (start, 70 HP, starter deck + 4 forms), `BuKeywords` (the keeper status
with his rules: Paperwork hit on Approval, Seal → Ratify, Ratified bookkeeping, the Archived tally from effect
exhausts; glossary statuses), `BuForms` (16 forms + upgrades), `BuCards` (+ `.Uncommon`, `.Rare`), `BuRules` (rite
statuses), `BuRelics` (18, hidden status per relic like the Apprentice's), `Progression.Bureaucrat`.
Shared `Keywords.cs`: Paperwork's split rule, Seal and Ratified's new rules.

**2c. Pools.** His reward pool = his cards + his forms + the general pool; one-form-per-screen cap; shops; relic
pools (`Eligibility.Bureaucrat`); the unlock chain unchanged (after Act III as the Witch).

**2d. Presentation.** Card texts (≤25 words per part), rarity, form box line, compendium entries (Paperwork, Seal,
Ratified, Stamp, Box, Form), tutorial steps (desk, boxes, Approved, Paperwork, Queue), ART_SLOTS section.

**2e. Tests** (`Tests/BureaucratTests.cs`, `BureaucratFormTests.cs`): every card, form and relic does what its text
says; the starter fight plays; shelf tests updated.

## 3. Godot (bnb-godot)

`SessionDesk.cs` (today's form large with stamps, tomorrow's small, hover enlarges, form deck and filed counters, the
Queue row), `CardFace` for forms (box row), glow for cards fitting the next box, Ratified display, tutorial moments,
golden/bench seeds for him, `--smoke-desk` probe.

## 4. Verification

`Tests/CharacterCardAudit.cs` gains the Bureaucrat (every card in 3 setups, every form, every relic, scripted
combinations, with the general cards and general relics). Bot immortal runs (`--character bureaucrat`), then golden
re-record. Bot runs only look for errors and stalls; balance is judged in hand play.
