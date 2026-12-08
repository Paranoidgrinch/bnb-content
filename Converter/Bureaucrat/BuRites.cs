using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Lieutenant.Statuses;
using CM = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.CardMovedToZoneTriggeredEffectContext>;
using DD = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.DamageDealtTriggeredEffectContext>;
using FM = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.FormMomentTriggeredEffectContext>;
using SA = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.StatusAppliedTriggeredEffectContext>;
using SM = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.StatusMergedTriggeredEffectContext>;
using TE = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.TurnEndedTriggeredEffectContext>;
using TS = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.TurnStartedTriggeredEffectContext>;

namespace BnbContent.Converter.Bureaucrat;

// The statuses his Rites leave on him (bureaucrat_master.md §5). A Rite's card installs its status (the upgrade its
// "+" status); every rule counts its own stacks, so a second copy works twice (audit 2026-12-03). The Doubt rites
// (Demurrer, Dissenting Opinion, The Doorkeeper, Reasonable Doubt) are asked by the shared Doubt status itself, where
// the spending of a Doubt is known (Cards.Keywords).
public static class BuRites
{
    public const string EndlessSuit = "bu_rite_endless_suit";
    public const string GrandLedger = "bu_rite_grand_ledger";
    public const string Demurrer = "bu_rite_demurrer";
    public const string ReasonableDoubt = "bu_rite_reasonable_doubt";
    public const string Doorkeeper = "bu_rite_the_doorkeeper";
    public const string DissentingOpinion = "bu_rite_dissenting_opinion";
    public const string SealingClerk = "bu_rite_sealing_clerk";
    public const string FreshWax = "bu_rite_fresh_wax";
    public const string OutTray = "bu_rite_out_tray";
    public const string LateSitting = "bu_rite_late_sitting";
    public const string Paperweight = "bu_rite_paperweight";
    public const string CarryForward = "bu_rite_carry_forward";
    public const string RecordsRoom = "bu_rite_records_room";
    public const string Strongroom = "bu_rite_strongroom";
    public const string MunimentRoom = "bu_rite_muniment_room";
    public const string PaperMill = "bu_rite_paper_mill";

    public static IEnumerable<FormBend> Bends =>
    [
        BuKeywords.Bend(Paperweight, FormBendKind.KeepStamps),
        BuKeywords.Bend(Paperweight + "+", FormBendKind.KeepStamps),
    ];

    private static ICombatExpression<T, int> Own<T>(string status) where T : class =>
        new CombatantStatusStacksExpression<T>(CombatantTargetSelectors.Source, new StatusDefinitionId(status));

    private static StatusData Rite(string id, string name, string description,
        IReadOnlyList<StatusTriggerData>? triggers = null, IReadOnlyList<PassiveModifierData>? passives = null) =>
        Status(id, name, StatusPolarity.Buff, description, triggers: triggers, passives: passives);

    // "Whenever <a tally on him> grows": the tally's first stack is applied, every later one merged.
    private static IReadOnlyList<StatusTriggerData> OnTally(string tally,
        Func<IEffectNode<StatusAppliedTriggeredEffectContext>> applied, Func<IEffectNode<StatusMergedTriggeredEffectContext>> merged) =>
    [
        On(TriggerEvent.StatusApplied, SA.If(SA.StatusIs(tally), applied())),
        On(TriggerEvent.StatusMerged, SM.If(SM.StatusIs(tally), merged())),
    ];

    private static IReadOnlyList<StatusTriggerData> BlockOnTally(string rite, string tally, int perStack) =>
        OnTally(tally,
            () => SA.Block(SA.Self, SA.Times(Own<StatusAppliedTriggeredEffectContext>(rite), perStack)),
            () => SM.Block(SM.Self, SM.Times(Own<StatusMergedTriggeredEffectContext>(rite), perStack)));

    // ── Paperwork ────────────────────────────────────────────────────────────────────────────────────────────

    // Paid by the desk after the Approval's Paperwork hits (BuKeywords.OnApproved): a trigger of its own would land
    // between the hits on one enemy and the next.
    private static StatusData Suit(string id, string name, int perStack) => Rite(id, name,
        $"When a form is Approved, every enemy gains {perStack} Paperwork for each stack (after it hits).");

    // ── Seal ─────────────────────────────────────────────────────────────────────────────────────────────────

    private static StatusData Wax(string id, string name) => Rite(id, name,
        "Whenever one of your Deeds hits a Ratified enemy, it gains 1 Seal for each stack.",
        [On(TriggerEvent.DamageDealt, DD.If(
            DD.And(DD.CardTagged(Cards.CardAuthoring.DeedTag), DD.Wears(DD.Event, Cards.Keywords.Ratified)),
            DD.Apply(DD.Event, Cards.Keywords.Seal, Own<DamageDealtTriggeredEffectContext>(id))))]);

    // ── Queue ────────────────────────────────────────────────────────────────────────────────────────────────

    private static StatusData Tray(string id, string name, int damage) => Rite(id, name,
        $"Whenever a Queued card resolves, deal {damage} damage to a random enemy, for each stack.",
        OnTally(Cards.Keywords.QueueResolved,
            () => new RepeatEffectNode<StatusAppliedTriggeredEffectContext>(Own<StatusAppliedTriggeredEffectContext>(id),
                new RandomTargetSelectionNode<StatusAppliedTriggeredEffectContext>(CombatantTargetSelectors.AllEnemiesOfSource,
                    SA.C(1), SA.Hit(CombatantTargetSelectors.IterationTarget, SA.C(damage)))),
            () => new RepeatEffectNode<StatusMergedTriggeredEffectContext>(Own<StatusMergedTriggeredEffectContext>(id),
                new RandomTargetSelectionNode<StatusMergedTriggeredEffectContext>(CombatantTargetSelectors.AllEnemiesOfSource,
                    SM.C(1), SM.Hit(CombatantTargetSelectors.IterationTarget, SM.C(damage))))));

    // "Once a turn, when you Queue a card": anything arriving in the Queue, played or queued by an effect.
    private static StatusData Sitting(string id, string name, bool draw) => Rite(id, name,
        draw ? "Once a turn, when you Queue a card, gain 1 Energy and draw 1, for each stack."
            : "Once a turn, when you Queue a card, gain 1 Energy for each stack.",
        [On(TriggerEvent.CardMovedToZone, CM.If(
            CM.And(new TriggerEventCardZoneExpression<CardMovedToZoneTriggeredEffectContext>(CardZone.QueuePile),
                CM.Fresh(CM.Self, id + "_turn")),
            new RepeatEffectNode<CardMovedToZoneTriggeredEffectContext>(Own<CardMovedToZoneTriggeredEffectContext>(id),
                draw ? CM.Seq(CM.GainEnergy(CM.Self, 1), CM.Draw(CM.Self, 1)) : CM.GainEnergy(CM.Self, 1))))]);

    // "Up to 2": the second card only after "Queue another card / Stop" (audit 2026-12-08: a card prompt cannot be
    // answered with fewer cards than it asks for, so both were forced), and only while the hand holds one to take.
    private static StatusData Carry(string id, string name, int cards)
    {
        IEffectNode<TurnEndedTriggeredEffectContext> QueueOne() =>
            new QueueCardNode<TurnEndedTriggeredEffectContext>(CombatantTargetSelectors.Source,
                new ChosenCardInZoneExpression<TurnEndedTriggeredEffectContext>(CardZone.Hand, "choose a card to Queue",
                    excludeTag: StandardCombatIds.UnplayableTag),
                CombatantTargetSelectors.LowestHealthEnemyOfSource);
        var queueable = TE.Minus(
            new CombatantZoneCardCountExpression<TurnEndedTriggeredEffectContext>(CombatantTargetSelectors.Source, CardZone.Hand),
            new CombatantZoneCardCountExpression<TurnEndedTriggeredEffectContext>(CombatantTargetSelectors.Source, CardZone.Hand,
                tag: StandardCombatIds.UnplayableTag));
        IEffectNode<TurnEndedTriggeredEffectContext> More(int left) => left <= 0
            ? TE.Seq()
            : TE.If(TE.AtLeast(queueable, 1), new ChooseOptionsNode<TurnEndedTriggeredEffectContext>(
                [TE.Seq(QueueOne(), More(left - 1)), TE.Seq()], [BuCards.QueueAnother, "Stop"], purpose: name));
        return Rite(id, name,
            cards == 1
                ? "At the end of your turn, Queue a card from your hand for free."
                : $"At the end of your turn, Queue up to {cards} cards from your hand for free.",
            [On(TriggerEvent.TurnEnded, new RepeatEffectNode<TurnEndedTriggeredEffectContext>(
                Own<TurnEndedTriggeredEffectContext>(id),
                TE.Seq(QueueOne(), More(cards - 1))))]);
    }

    // ── Archive ──────────────────────────────────────────────────────────────────────────────────────────────

    private static StatusData Room(string id, string name, int block) => Rite(id, name,
        $"Whenever you Archive a card, gain {block} Block for each stack.",
        BlockOnTally(id, Cards.Keywords.Archived, block));

    private static StatusData Strong(string id, string name, bool draw) => Rite(id, name,
        draw ? "Once a turn, when you Archive a Junk card, gain 1 Energy and draw 1, for each stack."
            : "Once a turn, when you Archive a Junk card, gain 1 Energy for each stack.",
        OnTally(BuKeywords.ArchivedJunk,
            () => SA.If(SA.Fresh(SA.Self, id + "_turn"), new RepeatEffectNode<StatusAppliedTriggeredEffectContext>(
                Own<StatusAppliedTriggeredEffectContext>(id),
                draw ? SA.Seq(SA.GainEnergy(SA.Self, 1), SA.Draw(SA.Self, 1)) : SA.GainEnergy(SA.Self, 1))),
            () => SM.If(SM.Fresh(SM.Self, id + "_turn"), new RepeatEffectNode<StatusMergedTriggeredEffectContext>(
                Own<StatusMergedTriggeredEffectContext>(id),
                draw ? SM.Seq(SM.GainEnergy(SM.Self, 1), SM.Draw(SM.Self, 1)) : SM.GainEnergy(SM.Self, 1)))));

    // Muniment Room: the first card(s) Archived each turn come back at the next turn start, as Temporary copies (they
    // Exhaust when played), free. The Archive itself marks the card (the move names it), so the copy is of that very
    // card — never of a Rite that went to the pile by being played; "free" is a free play.
    private static CounterId Owed(string id) => new(id + "_owed");

    private static StatusData Muniment(string id, string name, int cards)
    {
        var mark = new TagId(id + "_kept");
        return Rite(id, name,
            cards == 1
                ? "The first card you Archive each turn comes back next turn as a free copy that Exhausts (one more card for each further stack)."
                : $"The first {cards} cards you Archive each turn come back next turn as free copies that Exhaust ({cards} more for each further stack).",
            [
                On(TriggerEvent.CardMovedToZone, CM.If(
                    CM.And(BuKeywords.IsArchive(), CM.Above(CM.Times(Own<CardMovedToZoneTriggeredEffectContext>(id), cards),
                        CM.Counter(CM.Self, Owed(id).value))),
                    CM.Seq(
                        new MarkCardInstanceNode<CardMovedToZoneTriggeredEffectContext>(CombatantTargetSelectors.Source,
                            new TriggerEventCardInstanceExpression<CardMovedToZoneTriggeredEffectContext>(), mark),
                        CM.Add(CM.Self, Owed(id).value, CM.C(1))))),
                // Paid out at the turn start: every marked card in the pile comes back once, then the count starts again.
                On(TriggerEvent.TurnStarted, TS.Seq(
                    new ForEachCardInZoneNode<TurnStartedTriggeredEffectContext>(CombatantTargetSelectors.Source, CardZone.ExhaustPile,
                        TS.Seq(
                            new CreateCardCopyNode<TurnStartedTriggeredEffectContext>(CombatantTargetSelectors.Source,
                                new IteratedCardExpression<TurnStartedTriggeredEffectContext>(), CardZone.Hand, TS.C(1), temporary: true),
                            TS.Apply(TS.Self, StandardCombatIds.FreeNextCardStatus.value, 1),
                            new MarkCardInstanceNode<TurnStartedTriggeredEffectContext>(CombatantTargetSelectors.Source,
                                new IteratedCardExpression<TurnStartedTriggeredEffectContext>(), mark, remove: true)),
                        markFilter: mark),
                    TS.Set(TS.Self, Owed(id).value, 0))),
            ]);
    }

    private static StatusData Mill(string id, string name, int copies) => Rite(id, name,
        copies == 1
            ? "At the start of your turn, add a Duplicate Copy to your hand."
            : $"At the start of your turn, add {copies} Duplicate Copies to your hand.",
        [On(TriggerEvent.TurnStarted, new CreateCardInstanceNode<TurnStartedTriggeredEffectContext>(
            CombatantTargetSelectors.Source, new CardDefinitionId(BuCards.DuplicateCopy), CardZone.Hand,
            TS.Times(Own<TurnStartedTriggeredEffectContext>(id), copies)))]);

    public static IReadOnlyList<StatusData> All() =>
    [
        Suit(EndlessSuit, "Endless Suit", 1),
        Suit(EndlessSuit + "+", "Endless Suit+", 2),
        Rite(GrandLedger, "Grand Ledger", "When a form is Approved, Paperwork hits once more for each stack."),
        Rite(GrandLedger + "+", "Grand Ledger+", "When a form is Approved, Paperwork hits once more for each stack."),
        Rite(Demurrer, "Demurrer", "Whenever an attack uses up Doubt, gain 3 Block next turn for each stack."),
        Rite(Demurrer + "+", "Demurrer+", "Whenever an attack uses up Doubt, gain 5 Block next turn for each stack."),
        Rite(ReasonableDoubt, "Reasonable Doubt", "Enemies with 3 or more Doubt deal 50% less instead of 25%."),
        Rite(ReasonableDoubt + "+", "Reasonable Doubt+", "Enemies with 2 or more Doubt deal 50% less instead of 25%."),
        Rite(Doorkeeper, "The Doorkeeper",
            "Once each enemy turn for each stack, an attack from an enemy with 3+ Doubt deals 0. It loses 3 Doubt."),
        Rite(Doorkeeper + "+", "The Doorkeeper+",
            "Once each enemy turn for each stack, an attack from an enemy with 2+ Doubt deals 0. It loses 2 Doubt."),
        Rite(DissentingOpinion, "Dissenting Opinion", "Whenever an attack uses up Doubt, that enemy gains 1 Seal for each stack."),
        Rite(DissentingOpinion + "+", "Dissenting Opinion+",
            "Whenever an attack uses up Doubt, that enemy gains 1 Seal and you gain 2 Block next turn, for each stack."),
        Rite(SealingClerk, "Sealing Clerk", "Whenever you Ratify an enemy, gain 4 Block for each stack.",
            BlockOnTally(SealingClerk, BuKeywords.RatifyPulse, 4)),
        Rite(SealingClerk + "+", "Sealing Clerk+", "Whenever you Ratify an enemy, gain 6 Block for each stack.",
            BlockOnTally(SealingClerk + "+", BuKeywords.RatifyPulse, 6)),
        Wax(FreshWax, "Fresh Wax"),
        Wax(FreshWax + "+", "Fresh Wax+"),
        Tray(OutTray, "Out-Tray", 4),
        Tray(OutTray + "+", "Out-Tray+", 6),
        Sitting(LateSitting, "Late Sitting", draw: false),
        Sitting(LateSitting + "+", "Late Sitting+", draw: true),
        Rite(Paperweight, "Paperweight", "Unfinished forms keep their stamps when shuffled back."),
        Rite(Paperweight + "+", "Paperweight+", "Unfinished forms keep their stamps when shuffled back."),
        Carry(CarryForward, "Carry Forward", 1),
        Carry(CarryForward + "+", "Carry Forward+", 2),
        Room(RecordsRoom, "Records Room", 3),
        Room(RecordsRoom + "+", "Records Room+", 4),
        Strong(Strongroom, "Strongroom", draw: false),
        Strong(Strongroom + "+", "Strongroom+", draw: true),
        Muniment(MunimentRoom, "Muniment Room", 1),
        Muniment(MunimentRoom + "+", "Muniment Room+", 2),
        Mill(PaperMill, "Paper Mill", 1),
        Mill(PaperMill + "+", "Paper Mill+", 2),
    ];
}
