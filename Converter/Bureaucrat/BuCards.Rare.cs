using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Cards.CardAuthoring;

namespace BnbContent.Converter.Bureaucrat;

// The 25 Rares (bureaucrat_master.md §5): five on each axis, 6/8/7/4 over Acts I–IV.
public static partial class BuCards
{
    private static BnbCard Rare(string id, string name, string type, int cost, string text, CombatNodeModel program,
        int act, bool queued = false, IReadOnlyList<string>? tags = null) =>
        Card(id, name, type, cost, text, program, rarity: "rare", act: act, queued: queued, tags: tags);

    private static readonly string[] Exhausts = [ExhaustTag];

    public static IReadOnlyList<BnbCard> Rares()
    {
        // ── Paperwork ──
        var spotCheck = Rare("bu_spot_check", "Spot Check", WorkingTag, 3, "Its Paperwork hits now. Exhaust.",
            PaperworkHits(), act: 1, tags: Exhausts);
        var endlessSuit = Rite("bu_endless_suit", "Endless Suit", 2,
            "When a form is Approved, every enemy gains 1 Paperwork.", BuRites.EndlessSuit, "rare", 2);
        var finalDemand = Rare("bu_final_demand", "Final Demand", DeedTag, 2,
            "Deal 12 damage, doubled if it has 10+ Paperwork.",
            If(HasStacks(Cards.Keywords.Paperwork, 10), Damage(24), Damage(12)), act: 2);
        var blanketApproval = Rare("bu_blanket_approval", "Blanket Approval", WorkingTag, 2,
            "Today's form is Approved. You can't play more cards this turn.",
            Seq(Desk(FormMove.ApproveToday), Apply(StandardCombatIds.StunStatus.value, 1, You), Apply(BuKeywords.OfficeClosed, 1, You)),
            act: 3);
        var grandLedger = Rite("bu_grand_ledger", "Grand Ledger", 3,
            "When a form is Approved, Paperwork hits twice.", BuRites.GrandLedger, "rare", 4);

        // ── Doubt ──
        var doorkeeper = Rite("bu_the_doorkeeper", "The Doorkeeper", 2,
            "Once each enemy turn, an attack from an enemy with 3+ Doubt deals 0. It loses 3 Doubt.", BuRites.Doorkeeper, "rare", 1);
        var burdenOfProof = Rare("bu_burden_of_proof", "Burden of Proof", DeedTag, 2,
            "Deal 14 damage, +5 for each Doubt on it. Remove its Doubt.",
            Seq(Damage(PlusPer(14, Cards.Keywords.Doubt, 5)), new CombatNodeModel("removeStatus", Target, StatusId: Cards.Keywords.Doubt)),
            act: 2);
        var contempt = Rare("bu_contempt", "Contempt", WorkingTag, 1, "Double the Doubt on ALL enemies. Exhaust.",
            ForEachEnemy(Apply(Cards.Keywords.Doubt, Stacks(Cards.Keywords.Doubt, It), It)), act: 3, tags: Exhausts);
        var dissentingOpinion = Rite("bu_dissenting_opinion", "Dissenting Opinion", 2,
            "Whenever an attack uses up Doubt, that enemy gains 1 Seal.", BuRites.DissentingOpinion, "rare", 3);
        var grandInquest = Rare("bu_grand_inquest", "Grand Inquest", DeedTag, 3,
            "Deal 8 damage to ALL enemies, +4 for each Doubt each one has.",
            ForEachEnemy(Damage(PlusPer(8, Cards.Keywords.Doubt, 4, It), It)), act: 4);

        // ── Seal and Ratify ──
        var privySeal = Rare("bu_privy_seal", "Privy Seal", WorkingTag, 1, "Ratify it. Exhaust.", RatifyIt(), act: 1, tags: Exhausts);
        CombatNodeModel Assent() => ForEachEnemy(If(HasStacks(Cards.Keywords.Seal, 1, It),
            Seq(new CombatNodeModel("removeStatus", It, StatusId: Cards.Keywords.Seal), RatifyIt(It))));
        var royalAssent = Rare("bu_royal_assent", "Royal Assent", WorkingTag, 2,
            "Ratify every enemy that has Seal; they lose their Seal.", Assent(), act: 2);
        var freshWax = Rite("bu_fresh_wax", "Fresh Wax", 2,
            "Whenever one of your Deeds hits a Ratified enemy, it gains 1 Seal.", BuRites.FreshWax, "rare", 2);
        var sealOfOffice = Rare("bu_seal_of_office", "Seal of Office", DeedTag, 2,
            "Deal 10 damage twice. If it is Ratified, it gains 1 Ratified.",
            Seq(Damage(10), Damage(10), If(HasStacks(Cards.Keywords.Ratified), Apply(Cards.Keywords.Ratified, 1))), act: 3);
        var proclamation = Rare("bu_proclamation", "Proclamation", DeedTag, 3,
            "Deal 10 damage to ALL enemies. Ratify each of them.",
            Seq(Damage(10, AllEnemies), ForEachEnemy(RatifyIt(It))), act: 4);

        // ── Queue ──
        var paperweight = Rite("bu_paperweight", "Paperweight", 2,
            "Unfinished forms keep their stamps when shuffled back.", BuRites.Paperweight, "rare", 1);
        var overdueDispatch = Rare("bu_overdue_dispatch", "Overdue Dispatch", DeedTag, 3, "Queue: deal 30 damage.",
            Damage(30), act: 2, queued: true);
        var waitingBench = Rare("bu_waiting_bench", "Waiting Bench", WorkingTag, 1,
            "Queue up to 3 cards from your hand. They cost 0. Exhaust.", QueueUpTo(3, asking: 1), act: 3, tags: Exhausts);
        var carryForward = Rite("bu_carry_forward", "Carry Forward", 2,
            "At the end of your turn, Queue a card from your hand for free.", BuRites.CarryForward, "rare", 3);
        const string cleared = "bu_cleared";
        CombatNodeModel Clear() => Seq(
            SetCounter(cleared, CardsInZone(CardZone.QueuePile)),
            ResolveQueued(10),
            new CombatNodeModel("drawCards", You, Counter(cleared)));
        var clearance = Rare("bu_clearance", "Clearance", WorkingTag, 2,
            "Resolve all your Queued cards now. Draw 1 for each.", Clear(), act: 4);

        // ── Archive and Junk ──
        var registerOfTheDead = Rare("bu_register_of_the_dead", "Register of the Dead", DeedTag, 2,
            "Deal 5 damage for each card Archived this fight (max 8).", ForEachOf("bu_registered", AtMost(ArchivedCount, 8), n => Damage(Times(n, 5))), act: 1);
        const string burned = "bu_burned";
        CombatNodeModel Burn(int perCard) => Seq(
            SetCounter(burned, Add(JunkIn(CardZone.Hand), JunkIn(CardZone.DiscardPile))),
            CombatNodeModel.ForEachCard(You, CardZone.Hand, ArchiveCard(new CombatCardSpec("iterated")), tag: JunkTag),
            CombatNodeModel.ForEachCard(You, CardZone.DiscardPile, ArchiveCard(new CombatCardSpec("iterated")), tag: JunkTag),
            ForEachOf(burned, Counter(burned), n => Damage(Times(n, perCard), AllEnemies)));
        var incinerator = Rare("bu_incinerator", "Incinerator", DeedTag, 2,
            "Archive all Junk in your hand and discard pile. Deal 6 damage to ALL enemies for each.", Burn(6), act: 1);
        var munimentRoom = Rite("bu_muniment_room", "Muniment Room", 2,
            "The first card you Archive each turn comes back next turn as a free copy that Exhausts.",
            BuRites.MunimentRoom, "rare", 2);
        var paperMill = Rite("bu_paper_mill", "Paper Mill", 1,
            "At the start of your turn, add a Duplicate Copy to your hand.", BuRites.PaperMill, "rare", 2);
        const string desk = "bu_cleared_desk";
        CombatNodeModel CleanDesk(int extra) => Seq(
            // The rest of the hand: itself left out — floored, since a replay of it (Last Ember) is not in the hand.
            SetCounter(desk, CombatAmountSpec.Binary("max", CombatAmountSpec.Binary("sub", CardsInZone(CardZone.Hand), C(1)), C(0))),
            CombatNodeModel.ForEachCard(You, CardZone.Hand, ArchiveCard(new CombatCardSpec("iterated")), skipPlaying: true),
            new CombatNodeModel("drawCards", You, Add(Counter(desk), C(extra))));
        var cleanDesk = Rare("bu_clean_desk", "Clean Desk", WorkingTag, 1,
            "Archive your hand. Draw that many cards. Exhaust.", CleanDesk(0), act: 3, tags: Exhausts);

        return
        [
            spotCheck, spotCheck.Upgraded("Its Paperwork hits now. Exhaust.", cost: 2),
            endlessSuit, endlessSuit.Upgraded("When a form is Approved, every enemy gains 2 Paperwork.", InstallRite(BuRites.EndlessSuit + "+")),
            finalDemand, finalDemand.Upgraded("Deal 16 damage, doubled if it has 10+ Paperwork.",
                If(HasStacks(Cards.Keywords.Paperwork, 10), Damage(32), Damage(16))),
            blanketApproval, blanketApproval.Upgraded("Retain. Today's form is Approved. You can't play more cards this turn.",
                retainInHand: true),
            grandLedger, grandLedger.Upgraded("When a form is Approved, Paperwork hits twice. When played, stamp the next box.",
                Seq(InstallRite(BuRites.GrandLedger + "+"), StampNext)),

            doorkeeper, doorkeeper.Upgraded("Once each enemy turn, an attack from an enemy with 2+ Doubt deals 0. It loses 2 Doubt.",
                InstallRite(BuRites.Doorkeeper + "+")),
            burdenOfProof, burdenOfProof.Upgraded("Deal 20 damage, +5 for each Doubt on it. Remove its Doubt.",
                Seq(Damage(PlusPer(20, Cards.Keywords.Doubt, 5)), new CombatNodeModel("removeStatus", Target, StatusId: Cards.Keywords.Doubt))),
            contempt, contempt.Upgraded("Double the Doubt on ALL enemies.", tags: []),
            dissentingOpinion, dissentingOpinion.Upgraded("Whenever an attack uses up Doubt, that enemy gains 1 Seal and you gain 2 Block next turn.",
                InstallRite(BuRites.DissentingOpinion + "+")),
            grandInquest, grandInquest.Upgraded("Deal 12 damage to ALL enemies, +5 for each Doubt each one has.",
                ForEachEnemy(Damage(PlusPer(12, Cards.Keywords.Doubt, 5, It), It))),

            privySeal, privySeal.Upgraded("Retain. Ratify it. Exhaust.", retainInHand: true),
            royalAssent, royalAssent.Upgraded("Ratify every enemy that has Seal; they lose their Seal. Gain 5 Block.",
                Seq(Assent(), Block(5))),
            freshWax, freshWax.Upgraded("Whenever one of your Deeds hits a Ratified enemy, it gains 1 Seal. When played, apply 2 Seal to ALL enemies.",
                Seq(InstallRite(BuRites.FreshWax + "+"), ForEachEnemy(Seal(2, It)))),
            sealOfOffice, sealOfOffice.Upgraded("Deal 14 damage twice. If it is Ratified, it gains 1 Ratified.",
                Seq(Damage(14), Damage(14), If(HasStacks(Cards.Keywords.Ratified), Apply(Cards.Keywords.Ratified, 1)))),
            proclamation, proclamation.Upgraded("Deal 15 damage to ALL enemies. Ratify each of them.",
                Seq(Damage(15, AllEnemies), ForEachEnemy(RatifyIt(It)))),

            paperweight, paperweight.Upgraded("Unfinished forms keep their stamps when shuffled back. When played, stamp the next box.",
                Seq(InstallRite(BuRites.Paperweight + "+"), StampNext)),
            overdueDispatch, overdueDispatch.Upgraded("Queue: deal 40 damage.", Damage(40)),
            waitingBench, waitingBench.Upgraded("Queue up to 4 cards from your hand. They cost 0. Exhaust.", QueueUpTo(4, asking: 1)),
            carryForward, carryForward.Upgraded("At the end of your turn, Queue up to 2 cards from your hand for free.",
                InstallRite(BuRites.CarryForward + "+")),
            clearance, clearance.Upgraded("Retain. Resolve all your Queued cards now. Draw 1 for each.", retainInHand: true),

            registerOfTheDead, registerOfTheDead.Upgraded("Deal 7 damage for each card Archived this fight (max 8).",
                ForEachOf("bu_registered", AtMost(ArchivedCount, 8), n => Damage(Times(n, 7)))),
            incinerator, incinerator.Upgraded("Archive all Junk in your hand and discard pile. Deal 8 damage to ALL enemies for each.", Burn(8)),
            munimentRoom, munimentRoom.Upgraded("The first two cards you Archive each turn come back next turn as free copies that Exhaust.",
                InstallRite(BuRites.MunimentRoom + "+")),
            paperMill, paperMill.Upgraded("At the start of your turn, add two Duplicate Copies to your hand.", InstallRite(BuRites.PaperMill + "+")),
            cleanDesk, cleanDesk.Upgraded("Archive your hand. Draw that many cards, +1. Exhaust.", CleanDesk(1)),
        ];
    }
}
