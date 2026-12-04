using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Cards.CardAuthoring;

namespace BnbContent.Converter.Bureaucrat;

// The 35 Uncommons (bureaucrat_master.md §5): seven on each axis, 28 from Act I and 7 from Act II.
public static partial class BuCards
{
    private static BnbCard Uncommon(string id, string name, string type, int cost, string text, CombatNodeModel program,
        int act = 1, bool queued = false, bool retain = false, IReadOnlyList<string>? tags = null) =>
        Card(id, name, type, cost, text, program, rarity: "uncommon", act: act, queued: queued, retain: retain, tags: tags);

    private static CombatAmountSpec DoubtOnAllEnemies =>
        new("sumOverTargets", ReadSelector: new CombatSelectorSpec(AllEnemies), Left: Stacks(Cards.Keywords.Doubt, It));

    public static IReadOnlyList<BnbCard> Uncommons()
    {
        // ── Paperwork ──
        var itemisedBill = Uncommon("bu_itemised_bill", "Itemised Bill", DeedTag, 1,
            "Deal 6 damage, +1 for each Paperwork on it (max +10).",
            Damage(Add(C(6), AtMost(Stacks(Cards.Keywords.Paperwork), 10))));
        var dossier = Uncommon("bu_dossier", "Dossier", WorkingTag, 1,
            "Gain 4 Block, +1 for each Paperwork on it (max +10).",
            Block(Add(C(4), AtMost(Stacks(Cards.Keywords.Paperwork), 10))));
        var supplement = Uncommon("bu_supplement", "Supplement", WorkingTag, 1,
            "Apply 3 Paperwork. Stamp: apply it to ALL enemies instead.",
            IfStamped(ForEachEnemy(Paperwork(3, It)), Paperwork(3)));
        var arrears = Uncommon("bu_arrears", "Arrears", WorkingTag, 1,
            "Apply 2 Paperwork for each box stamped this turn.",
            Paperwork(Times(FormValue(FormField.StampedThisTurn), 2)));
        var redInk = Uncommon("bu_red_ink", "Red Ink", WorkingTag, 1,
            "Double its Paperwork (at most +8).",
            Paperwork(AtMost(Stacks(Cards.Keywords.Paperwork), 8)));
        var crossReference = Uncommon("bu_cross_reference", "Cross-Reference", WorkingTag, 1,
            "Every other enemy gains half its Paperwork.",
            CombatNodeModel.ForEach("otherEnemies", Paperwork(Half(Stacks(Cards.Keywords.Paperwork)), It)), act: 2);
        var carbonCopy = Uncommon("bu_carbon_copy", "Carbon Copy", WorkingTag, 0,
            "Apply 2 Paperwork. Add a Duplicate Copy to your hand.",
            Seq(Paperwork(2), AddCard(DuplicateCopy, CardZone.Hand)), act: 2);

        // ── Doubt ──
        var rebuttal = Uncommon("bu_rebuttal", "Rebuttal", DeedTag, 1,
            "Deal 6 damage. Gain 3 Block for each Doubt on it.",
            Seq(Damage(6), Block(Times(Stacks(Cards.Keywords.Doubt), 3))));
        var crossExamination = Uncommon("bu_cross_examination", "Cross-Examination", DeedTag, 2,
            "Deal 8 damage, +4 for each Doubt on it.", Damage(PlusPer(8, Cards.Keywords.Doubt, 4)));
        var pointOfOrder = Uncommon("bu_point_of_order", "Point of Order", WorkingTag, 1,
            "Apply 3 Doubt. Stamp: gain 6 Block.", Seq(Doubt(3), IfStamped(Block(6))));
        var demurrer = Rite("bu_demurrer", "Demurrer", 1, "Whenever an attack uses up Doubt, gain 3 Block next turn.",
            BuRites.Demurrer, "uncommon", 1);
        var disclaimer = Uncommon("bu_disclaimer", "Disclaimer", WorkingTag, 1,
            "Gain 4 Block. Apply 2 Doubt to each enemy that intends to attack.",
            Seq(Block(4), ForEachEnemy(If(IntendsAttack(It), Doubt(2, It)))));
        var plea = Uncommon("bu_plea", "Plea", WorkingTag, 1,
            "Gain 4 Block for each Doubt on ALL enemies (max 20).",
            Block(AtMost(Times(DoubtOnAllEnemies, 4), 20)));
        var reasonableDoubt = Rite("bu_reasonable_doubt", "Reasonable Doubt", 1,
            "Enemies with 3+ Doubt deal 50% less instead of 25%.", BuRites.ReasonableDoubt, "uncommon", 2);

        // ── Seal and Ratify ──
        var secondSignature = Uncommon("bu_second_signature", "Second Signature", DeedTag, 1,
            "Deal 7 damage. If it is Ratified, stamp the next box.",
            Seq(Damage(7), If(HasStacks(Cards.Keywords.Ratified), StampNext)));
        var endorsement = Uncommon("bu_endorsement", "Endorsement", WorkingTag, 1,
            "Apply 1 Seal to ALL enemies.", ForEachEnemy(Seal(1, It)));
        var embossing = Uncommon("bu_embossing", "Embossing", DeedTag, 2,
            "Deal 5 damage 3 times. Each hit applies 1 Seal.", Repeat(3, Seq(Damage(5), Seal(1))));
        var notarise = Uncommon("bu_notarise", "Notarise", WorkingTag, 1,
            "If it has 2+ Seal, remove them and Ratify it. Draw 1.",
            Seq(If(HasStacks(Cards.Keywords.Seal, 2),
                Seq(new CombatNodeModel("removeStatus", Target, StatusId: Cards.Keywords.Seal), RatifyIt())), Draw(1)));
        var sealingClerk = Rite("bu_sealing_clerk", "Sealing Clerk", 1, "Whenever you Ratify an enemy, gain 4 Block.",
            BuRites.SealingClerk, "uncommon", 1);
        var waxWafer = Uncommon("bu_wax_wafer", "Wax Wafer", WorkingTag, 1, "Retain. Apply 2 Seal.", Seal(2), retain: true);
        var impress = Uncommon("bu_impress", "Impress", DeedTag, 1,
            "Deal 6 damage, +6 for each Ratified it has.", Damage(PlusPer(6, Cards.Keywords.Ratified, 6)), act: 2);

        // ── Queue ──
        var caseLoad = Uncommon("bu_case_load", "Case Load", DeedTag, 1,
            "Deal 6 damage, +4 for each Queued card.", Damage(Add(C(6), Times(CardsInZone(CardZone.QueuePile), 4))));
        var outTray = Rite("bu_out_tray", "Out-Tray", 1, "Whenever a Queued card resolves, deal 4 damage to a random enemy.",
            BuRites.OutTray, "uncommon", 1);
        var pigeonhole = Uncommon("bu_pigeonhole", "Pigeonhole", WorkingTag, 0,
            "Queue a card from your hand. It costs 1 less.", QueueForLess(1));
        var nightSession = Uncommon("bu_night_session", "Night Session", WorkingTag, 0,
            "Resolve your oldest Queued card now.", ResolveQueued(1));
        var diaryEntry = Uncommon("bu_diary_entry", "Diary Entry", WorkingTag, 1,
            "Queue: gain 5 Block. Stamp the next box.", Seq(Block(5), StampNext), queued: true);
        var waitingList = Uncommon("bu_waiting_list", "Waiting List", DeedTag, 2,
            "Queue: deal 8 damage to ALL enemies.", Damage(8, AllEnemies), queued: true);
        var lateSitting = Rite("bu_late_sitting", "Late Sitting", 1,
            "Once a turn, when you Queue a card, gain 1 Energy.", BuRites.LateSitting, "uncommon", 2);

        // ── Archive and Junk ──
        var recordsRoom = Rite("bu_records_room", "Records Room", 1, "Whenever you Archive a card, gain 3 Block.",
            BuRites.RecordsRoom, "uncommon", 1);
        const string disposed = "bu_disposed";
        CombatNodeModel Dispose(bool energy) => Seq(
            SetCounter(disposed, JunkIn(CardZone.Hand)),
            CombatNodeModel.ForEachCard(You, CardZone.Hand, ArchiveCard(new CombatCardSpec("iterated")), tag: JunkTag),
            new CombatNodeModel("drawCards", You, Counter(disposed)),
            energy
                ? If(new CombatConditionSpec("compare", You, ValueKind: "counter", Op: ComparisonOperator.GreaterOrEqual, Right: 1,
                    Id: disposed), Energy_(1))
                : Seq());
        var disposalOrder = Uncommon("bu_disposal_order", "Disposal Order", WorkingTag, 0,
            "Archive all Junk in your hand. Draw 1 for each.", Dispose(energy: false));
        CombatNodeModel Retain(int top) => Seq(
            ArchiveCard(new CombatCardSpec("chosen", CardZone.DrawPile, Purpose: "choose a card to Archive", Top: top)), Draw(1));
        var retentionSchedule = Uncommon("bu_retention_schedule", "Retention Schedule", WorkingTag, 1,
            "Archive one of the top 3 cards of your draw pile. Draw 1.", Retain(3));
        // "16 if it was Junk": the Junk in hand counted before and after the Archive.
        const string pulped = "bu_pulped";
        CombatNodeModel PulpStrike(int damage, int junkBonus) => Seq(
            SetCounter(pulped, JunkIn(CardZone.Hand)),
            ArchiveFromHand(),
            SetCounter(pulped, CombatAmountSpec.Binary("sub", Counter(pulped), JunkIn(CardZone.Hand))),
            Damage(Add(C(damage), Times(Counter(pulped), junkBonus))));
        var pulp = Uncommon("bu_pulp", "Pulp", DeedTag, 1,
            "Archive a card from your hand. Deal 10 damage, or 16 if it was Junk.", PulpStrike(10, 6));
        CombatNodeModel FileBox() => Seq(ArchiveFromHand(),
            new CombatNodeModel("moveCardToZone", You,
                Card: new CombatCardSpec("chosen", CardZone.DiscardPile, Purpose: "choose a card to take back"), ToZone: CardZone.Hand));
        var boxFile = Uncommon("bu_box_file", "Box File", WorkingTag, 1,
            "Archive a card from your hand. Put a card from your discard pile into your hand.", FileBox());
        var deadLetterOffice = Uncommon("bu_dead_letter_office", "Dead Letter Office", DeedTag, 1,
            "Deal 3 damage to ALL enemies for each Junk in your Exhaust pile (max 8).",
            ForEachOf("bu_dead_letters", AtMost(JunkIn(CardZone.ExhaustPile), 8), n => Damage(Times(n, 3), AllEnemies)), act: 2);
        var strongroom = Rite("bu_strongroom", "Strongroom", 1, "Once a turn, when you Archive a Junk card, gain 1 Energy.",
            BuRites.Strongroom, "uncommon", 2);

        return
        [
            itemisedBill, itemisedBill.Upgraded("Deal 9 damage, +1 for each Paperwork on it (max +10).",
                Damage(Add(C(9), AtMost(Stacks(Cards.Keywords.Paperwork), 10)))),
            dossier, dossier.Upgraded("Gain 7 Block, +1 for each Paperwork on it (max +10).",
                Block(Add(C(7), AtMost(Stacks(Cards.Keywords.Paperwork), 10)))),
            supplement, supplement.Upgraded("Apply 5 Paperwork. Stamp: apply it to ALL enemies instead.",
                IfStamped(ForEachEnemy(Paperwork(5, It)), Paperwork(5))),
            arrears, arrears.Upgraded("Apply 3 Paperwork for each box stamped this turn.",
                Paperwork(Times(FormValue(FormField.StampedThisTurn), 3))),
            redInk, redInk.Upgraded("Double its Paperwork (at most +12).", Paperwork(AtMost(Stacks(Cards.Keywords.Paperwork), 12))),
            crossReference, crossReference.Upgraded("Every other enemy gains half its Paperwork. Draw 1.",
                Seq(CombatNodeModel.ForEach("otherEnemies", Paperwork(Half(Stacks(Cards.Keywords.Paperwork)), It)), Draw(1))),
            carbonCopy, carbonCopy.Upgraded("Apply 4 Paperwork. Add a Duplicate Copy to your hand.",
                Seq(Paperwork(4), AddCard(DuplicateCopy, CardZone.Hand))),

            rebuttal, rebuttal.Upgraded("Deal 9 damage. Gain 4 Block for each Doubt on it.",
                Seq(Damage(9), Block(Times(Stacks(Cards.Keywords.Doubt), 4)))),
            crossExamination, crossExamination.Upgraded("Deal 12 damage, +5 for each Doubt on it.",
                Damage(PlusPer(12, Cards.Keywords.Doubt, 5))),
            pointOfOrder, pointOfOrder.Upgraded("Apply 4 Doubt. Stamp: gain 8 Block.", Seq(Doubt(4), IfStamped(Block(8)))),
            demurrer, demurrer.Upgraded("Whenever an attack uses up Doubt, gain 5 Block next turn.", InstallRite(BuRites.Demurrer + "+")),
            disclaimer, disclaimer.Upgraded("Gain 7 Block. Apply 3 Doubt to each enemy that intends to attack.",
                Seq(Block(7), ForEachEnemy(If(IntendsAttack(It), Doubt(3, It))))),
            plea, plea.Upgraded("Gain 5 Block for each Doubt on ALL enemies (max 25).",
                Block(AtMost(Times(DoubtOnAllEnemies, 5), 25))),
            reasonableDoubt, reasonableDoubt.Upgraded("Enemies with 2+ Doubt deal 50% less instead of 25%.",
                InstallRite(BuRites.ReasonableDoubt + "+")),

            secondSignature, secondSignature.Upgraded("Deal 10 damage. If it is Ratified, stamp the next box.",
                Seq(Damage(10), If(HasStacks(Cards.Keywords.Ratified), StampNext))),
            endorsement, endorsement.Upgraded("Apply 1 Seal to ALL enemies. Gain 5 Block.", Seq(ForEachEnemy(Seal(1, It)), Block(5))),
            embossing, embossing.Upgraded("Deal 7 damage 3 times. Each hit applies 1 Seal.", Repeat(3, Seq(Damage(7), Seal(1)))),
            notarise, notarise.Upgraded("If it has any Seal, remove them and Ratify it. Draw 1.",
                Seq(If(HasStacks(Cards.Keywords.Seal, 1),
                    Seq(new CombatNodeModel("removeStatus", Target, StatusId: Cards.Keywords.Seal), RatifyIt())), Draw(1))),
            sealingClerk, sealingClerk.Upgraded("Whenever you Ratify an enemy, gain 6 Block.", InstallRite(BuRites.SealingClerk + "+")),
            waxWafer, waxWafer.Upgraded("Retain. Apply 2 Seal. Gain 4 Block.", Seq(Seal(2), Block(4))),
            impress, impress.Upgraded("Deal 9 damage, +8 for each Ratified it has.", Damage(PlusPer(9, Cards.Keywords.Ratified, 8))),

            caseLoad, caseLoad.Upgraded("Deal 9 damage, +5 for each Queued card.",
                Damage(Add(C(9), Times(CardsInZone(CardZone.QueuePile), 5)))),
            outTray, outTray.Upgraded("Whenever a Queued card resolves, deal 6 damage to a random enemy.",
                InstallRite(BuRites.OutTray + "+")),
            pigeonhole, pigeonhole.Upgraded("Queue a card from your hand. It costs 2 less.", QueueForLess(2)),
            nightSession, nightSession.Upgraded("Resolve your oldest Queued card now. Draw 1.", Seq(ResolveQueued(1), Draw(1))),
            diaryEntry, diaryEntry.Upgraded("Queue: gain 8 Block. Stamp the next box.", Seq(Block(8), StampNext)),
            waitingList, waitingList.Upgraded("Queue: deal 12 damage to ALL enemies.", Damage(12, AllEnemies)),
            lateSitting, lateSitting.Upgraded("Once a turn, when you Queue a card, gain 1 Energy and draw 1.",
                InstallRite(BuRites.LateSitting + "+")),

            recordsRoom, recordsRoom.Upgraded("Whenever you Archive a card, gain 4 Block.", InstallRite(BuRites.RecordsRoom + "+")),
            disposalOrder, disposalOrder.Upgraded("Archive all Junk in your hand. Draw 1 for each. If any, gain 1 Energy.",
                Dispose(energy: true)),
            retentionSchedule, retentionSchedule.Upgraded("Archive one of the top 5 cards of your draw pile. Draw 1.", Retain(5)),
            pulp, pulp.Upgraded("Archive a card from your hand. Deal 13 damage, or 21 if it was Junk.", PulpStrike(13, 8)),
            boxFile, boxFile.Upgraded("Archive a card from your hand. Put a card from your discard pile into your hand. Gain 4 Block.",
                Seq(FileBox(), Block(4))),
            deadLetterOffice, deadLetterOffice.Upgraded("Deal 4 damage to ALL enemies for each Junk in your Exhaust pile (max 8).",
                ForEachOf("bu_dead_letters", AtMost(JunkIn(CardZone.ExhaustPile), 8), n => Damage(Times(n, 4), AllEnemies))),
            strongroom, strongroom.Upgraded("Once a turn, when you Archive a Junk card, gain 1 Energy and draw 1.",
                InstallRite(BuRites.Strongroom + "+")),
        ];
    }
}
