using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Lieutenant.Statuses;
using static BnbContent.Converter.Relics.RelicAuthoring;
using CM = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.CardMovedToZoneTriggeredEffectContext>;
using FM = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.FormMomentTriggeredEffectContext>;
using SA = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.StatusAppliedTriggeredEffectContext>;
using SM = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.StatusMergedTriggeredEffectContext>;
using TE = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.TurnEndedTriggeredEffectContext>;
using CD = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.CardsDrawnTriggeredEffectContext>;

namespace BnbContent.Converter.Bureaucrat;

// The Bureaucrat's relics (bureaucrat_master.md §6): three Common, five Uncommon and four Rare in his own pool, six from
// the shop, every shop relic a rule with a price. Offered to him alone (Eligibility.Bureaucrat). Each relic's rule is a
// hidden status with the relic's own id, handed out when a fight opens; the desk bends the engine reads off those
// statuses are listed in Bends, and the desk status itself asks for Express Lane, Double Entry, Seal Press and Lead
// Seal. Numbers are the canon's BALANCE DRAFT.
public static class BuRelics
{
    public const string BlottingSand = "bu_relic_blotting_sand";
    public const string Inkstand = "bu_relic_inkstand";
    public const string LetterOpener = "bu_relic_letter_opener";
    public const string RubberStamp = "bu_relic_rubber_stamp";
    public const string CarbonPaper = "bu_relic_carbon_paper";
    public const string SignetRing = "bu_relic_signet_ring";
    public const string PendingTray = "bu_relic_pending_tray";
    public const string EarTrumpet = "bu_relic_ear_trumpet";
    public const string SealPress = "bu_relic_seal_press";
    public const string DoubleEntry = "bu_relic_double_entry";
    public const string NightPorter = "bu_relic_night_porter";
    public const string DeadLetterBox = "bu_relic_dead_letter_box";
    public const string ClerksBonus = "bu_relic_clerks_bonus";
    public const string ExpressLane = "bu_relic_express_lane";
    public const string BurnBag = "bu_relic_burn_bag";
    public const string TicketRoll = "bu_relic_ticket_roll";
    public const string WitnessBox = "bu_relic_witness_box";
    public const string LeadSeal = "bu_relic_lead_seal";

    public static IEnumerable<FormBend> Bends =>
    [
        BuKeywords.Bend(RubberStamp, FormBendKind.FirstCardStampsAny),
        BuKeywords.Bend(CarbonPaper, FormBendKind.CarryFirstStamp),
        BuKeywords.Bend(ExpressLane, FormBendKind.FewerBoxes),
        BuKeywords.Bend(ClerksBonus, FormBendKind.HideTomorrow),
    ];

    private static StatusData Plain(string id, string name, string description) => Rule(id, name, description, []);

    private static StatusData Rules(string id, string name, string description, params StatusTriggerData[] triggers) =>
        Rule(id, name, description, triggers);

    private static BnbRelic Own(string id, string name, Rarity rarity, string text, StatusData rule) =>
        Normal(id, name, rarity, text, eligibility: Eligibility.Bureaucrat, combatRule: rule);

    private static BnbRelic Shelf(string id, string name, string text, StatusData rule) =>
        Shop(id, name, text, eligibility: Eligibility.Bureaucrat, combatRule: rule);

    // "Whenever <a tally on him> grows."
    private static StatusTriggerData[] OnTally(string tally,
        IEffectNode<StatusAppliedTriggeredEffectContext> applied, IEffectNode<StatusMergedTriggeredEffectContext> merged) =>
    [
        On(TriggerEvent.StatusApplied, SA.If(SA.StatusIs(tally), applied)),
        On(TriggerEvent.StatusMerged, SM.If(SM.StatusIs(tally), merged)),
    ];

    private static StatusData Tally(string id, string name, string text, string tally,
        IEffectNode<StatusAppliedTriggeredEffectContext> applied, IEffectNode<StatusMergedTriggeredEffectContext> merged) =>
        Rules(id, name, text, OnTally(tally, applied, merged));

    // Ear Trumpet: the first enemy (in order) that intends to attack. Hung on the turn's opening hand, not on its
    // start: a relic's rule arrives after the first turn has started (TheOpeningHand keeps it to the first draw).
    private static IEffectNode<CardsDrawnTriggeredEffectContext> DoubtTheFirstAttacker() => CD.Seq(
        CD.Set(CD.Self, "ear_trumpet_done", 0),
        CD.Each(CombatantTargetSelectors.AllEnemiesOfSource, CD.If(
            CD.And(CD.IntendsAttack(CD.It), CD.Is(CD.Counter(CD.Self, "ear_trumpet_done"), 0)),
            CD.Seq(CD.Apply(CD.It, Cards.Keywords.Doubt, 1), CD.Set(CD.Self, "ear_trumpet_done", 1)))));

    public static IReadOnlyList<BnbRelic> All() =>
    [
        // ── Common ────────────────────────────────────────────────────────────────────────────────────────
        Own(BlottingSand, "Blotting Sand", Rarity.Common, "Whenever a form is Approved, gain 4 Block.",
            Rules(BlottingSand, "Blotting Sand", "Whenever a form is Approved, gain 4 Block.",
                On(TriggerEvent.FormApproved, FM.Block(FM.Self, 4)))),
        Own(Inkstand, "Inkstand", Rarity.Common, "At the start of each fight, apply 3 Paperwork to ALL enemies.",
            Rules(Inkstand, "Inkstand", "At the start of each fight, apply 3 Paperwork to ALL enemies.",
                // With the first hand, once a fight: the rule is not there yet when the first turn starts.
                On(TriggerEvent.CardsDrawn, CD.If(CD.Is(CD.Counter(CD.Self, "inkstand_done"), 0), CD.Seq(
                    CD.Set(CD.Self, "inkstand_done", 1),
                    CD.Apply(CombatantTargetSelectors.AllEnemiesOfSource, Cards.Keywords.Paperwork, 3)))))),
        Own(LetterOpener, "Letter Opener", Rarity.Common, "Whenever you Archive a Junk card, draw 1.",
            Tally(LetterOpener, "Letter Opener", "Whenever you Archive a Junk card, draw 1.", BuKeywords.ArchivedJunk,
                SA.Draw(SA.Self, 1), SM.Draw(SM.Self, 1))),

        // ── Uncommon ──────────────────────────────────────────────────────────────────────────────────────
        Own(RubberStamp, "Rubber Stamp", Rarity.Uncommon,
            "Your first card each turn stamps the next box, whatever it asks for.",
            Plain(RubberStamp, "Rubber Stamp", "Your first card each turn stamps the next box, whatever it asks for.")),
        Own(CarbonPaper, "Carbon Paper", Rarity.Uncommon,
            "When a form is Approved, the next form starts with its first box stamped.",
            Plain(CarbonPaper, "Carbon Paper", "When a form is Approved, the next form starts with its first box stamped.")),
        Own(SignetRing, "Signet Ring", Rarity.Uncommon, "Whenever you Ratify an enemy, draw 1.",
            Tally(SignetRing, "Signet Ring", "Whenever you Ratify an enemy, draw 1.", BuKeywords.RatifyPulse,
                SA.Draw(SA.Self, 1), SM.Draw(SM.Self, 1))),
        Own(PendingTray, "Pending Tray", Rarity.Uncommon, "Whenever a Queued card resolves, gain 3 Block.",
            Tally(PendingTray, "Pending Tray", "Whenever a Queued card resolves, gain 3 Block.", Cards.Keywords.QueueResolved,
                SA.Block(SA.Self, 3), SM.Block(SM.Self, 3))),
        Own(EarTrumpet, "Ear Trumpet", Rarity.Uncommon,
            "At the start of your turn, apply 1 Doubt to an enemy that intends to attack.",
            Rules(EarTrumpet, "Ear Trumpet", "At the start of your turn, apply 1 Doubt to an enemy that intends to attack.",
                On(TriggerEvent.CardsDrawn, DoubtTheFirstAttacker()))),

        // ── Rare ──────────────────────────────────────────────────────────────────────────────────────────
        Own(SealPress, "Seal Press", Rarity.Rare, "Enemies are Ratified at 2 Seal instead of 3.",
            Plain(SealPress, "Seal Press", "Enemies are Ratified at 2 Seal instead of 3.")),
        Own(DoubleEntry, "Double Entry", Rarity.Rare, "When a form with 4+ boxes is Approved, Paperwork hits twice.",
            Plain(DoubleEntry, "Double Entry", "When a form with 4+ boxes is Approved, Paperwork hits twice.")),
        Own(NightPorter, "Night Porter", Rarity.Rare, "At the end of your turn, your oldest Queued card resolves.",
            Rules(NightPorter, "Night Porter", "At the end of your turn, your oldest Queued card resolves.",
                On(TriggerEvent.TurnEnded, new ResolveQueuedCardsNode<TurnEndedTriggeredEffectContext>(TE.Self, TE.C(1))))),
        Own(DeadLetterBox, "Dead Letter Box", Rarity.Rare, "Whenever you Archive a card, deal 3 damage to ALL enemies.",
            Tally(DeadLetterBox, "Dead Letter Box", "Whenever you Archive a card, deal 3 damage to ALL enemies.",
                Cards.Keywords.Archived,
                SA.Hit(CombatantTargetSelectors.AllEnemiesOfSource, SA.C(3)),
                SM.Hit(CombatantTargetSelectors.AllEnemiesOfSource, SM.C(3)))),

        // ── Shop: rules with a price ──────────────────────────────────────────────────────────────────────
        Shelf(ClerksBonus, "Clerk's Bonus", "When a form is Approved, gain 1 Energy. You can't see tomorrow's form.",
            Rules(ClerksBonus, "Clerk's Bonus", "When a form is Approved, gain 1 Energy. You can't see tomorrow's form.",
                On(TriggerEvent.FormApproved, FM.GainEnergy(FM.Self, 1)))),
        Shelf(ExpressLane, "Express Lane", "Forms have one box fewer. Approved forms don't make Paperwork hit.",
            Plain(ExpressLane, "Express Lane", "Forms have one box fewer. Approved forms don't make Paperwork hit.")),
        Shelf(BurnBag, "Burn Bag",
            "Whenever you Archive a card, draw 1. At the end of your turn, add a Red Tape to your discard pile.",
            Rules(BurnBag, "Burn Bag",
                "Whenever you Archive a card, draw 1. At the end of your turn, add a Red Tape to your discard pile.",
                [
                    .. OnTally(Cards.Keywords.Archived, SA.Draw(SA.Self, 1), SM.Draw(SM.Self, 1)),
                    On(TriggerEvent.TurnEnded, new CreateCardInstanceNode<TurnEndedTriggeredEffectContext>(
                        TE.Self, new CardDefinitionId(BuCards.RedTape), CardZone.DiscardPile, TE.C(1))),
                ])),
        // "Queued cards resolve twice": when one leaves the Queue having resolved, its program runs once more (at the
        // weakest enemy: the lock is gone by then).
        Shelf(TicketRoll, "Ticket Roll", "Queued cards resolve twice. You draw 1 fewer card each turn.",
            Rule(TicketRoll, "Ticket Roll", "Queued cards resolve twice. You draw 1 fewer card each turn.",
                [On(TriggerEvent.CardMovedToZone, CM.If(
                    CM.And(new TriggerEventCardZoneExpression<CardMovedToZoneTriggeredEffectContext>(CardZone.QueuePile, from: true),
                        new TriggerEventCardMovedAsPlayedExpression<CardMovedToZoneTriggeredEffectContext>()),
                    new ReplayCardProgramNode<CardMovedToZoneTriggeredEffectContext>(
                        new TriggerEventCardInstanceExpression<CardMovedToZoneTriggeredEffectContext>(),
                        CombatantTargetSelectors.LowestHealthEnemyOfSource)))],
                passives: [new PassiveModifierData(PassiveModifierPipeline.TurnStartDraw, PassiveModifierOperation.AddFlat, -1)])),
        Shelf(WitnessBox, "Witness Box",
            "Enemies' Doubt makes their attacks deal 50% less instead of 25%. Enemies lose all Doubt at the end of their turn.",
            Rules(WitnessBox, "Witness Box",
                "Enemies' Doubt makes their attacks deal 50% less instead of 25%. Enemies lose all Doubt at the end of their turn.",
                On(TriggerEvent.TurnEnded, TE.If(TE.Not(TE.Wears(TE.Self, Cards.Keywords.ApplicantMarker)),
                    TE.Remove(TE.Self, Cards.Keywords.Doubt)), StatusTriggerScope.Anywhere))),
        Shelf(LeadSeal, "Lead Seal", "Each Ratify gives 2 Ratified, but no longer stamps a box.",
            Plain(LeadSeal, "Lead Seal", "Each Ratify gives 2 Ratified, but no longer stamps a box.")),
    ];
}
