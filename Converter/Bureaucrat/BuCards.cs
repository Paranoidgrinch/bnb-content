using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Cards.CardAuthoring;

namespace BnbContent.Converter.Bureaucrat;

// The Bureaucrat's own cards (bureaucrat_master.md §3–§5, v2): the four starters and his four starting forms, the 12
// reward forms, and 20 Common, 35 Uncommon and 25 Rare on five axes (Paperwork, Doubt, Seal and Ratify, Queue, Archive
// and Junk). The canon's names and rules; its numbers are BALANCE DRAFTS. Card ids are bu_*, forms bu_form_*, so the
// shelved pool (Cards/Bureaucrat*.cs) stays restorable.
public static partial class BuCards
{
    // The Junk his cards make: the shelved pool's own, still in the game for the events that name them.
    public const string RedTape = "red_tape";
    public const string DuplicateCopy = "duplicate_copy";
    public const string MisfiledPaper = "misfiled_paper";

    private static BnbCard Card(
        string id, string name, string type, int cost, string text, CombatNodeModel program,
        string rarity = "starter", int act = 1, IReadOnlyList<string>? tags = null, bool retain = false,
        bool queued = false) =>
        new(id, name, type, cost, text, program, Rarity: rarity, Act: act, Tags: tags, RetainInHand: retain,
            Queued: queued, QueuePulse: false);

    // ── the desk in a card's program ───────────────────────────────────────────────────────────────────────

    private static CombatNodeModel Desk(FormMove move) => new("form", You, FormMove: move.ToString());

    private static CombatNodeModel StampNext => Desk(FormMove.StampNext);

    private static CombatAmountSpec FormValue(FormField field) => new("formValue", ReadId: field.ToString());

    // "Stamp: …" — this card stamped a box (the engine notes it on him as the card is played).
    private static CombatConditionSpec Stamped =>
        new("compare", You, ValueKind: "counter", Op: ComparisonOperator.GreaterOrEqual, Right: 1,
            Id: DeskView.PlayStampedCounter.value);

    // "For each X": counted first, and no blow at all when there are none — a 0-damage hit would still open a
    // Ratified enemy (and cost it its Ratified at the turn's end).
    internal static CombatNodeModel ForEachOf(string counter, CombatAmountSpec count, Func<CombatAmountSpec, CombatNodeModel> body) =>
        Seq(SetCounter(counter, count),
            If(new CombatConditionSpec("compare", You, ValueKind: "counter", Op: ComparisonOperator.GreaterOrEqual, Right: 1, Id: counter),
                body(Counter(counter))));

    private static CombatNodeModel IfStamped(CombatNodeModel then, CombatNodeModel? otherwise = null) =>
        If(Stamped, then, otherwise);

    private static CombatConditionSpec YouWear(string status) => new("hasStatus", You, Id: status);

    private static CombatConditionSpec IntendsAttack(string who = Target) => new("intends", who, Id: nameof(IntentKind.Attack));

    private const string It = "iterationTarget";

    private static CombatNodeModel ForEachEnemy(CombatNodeModel body) => CombatNodeModel.ForEach(AllEnemies, body);

    // "Ratify it": it gains 1 Ratified (2 under Lead Seal) and today's next box is stamped (not under Lead Seal).
    // The stamp first, so a Seal box it lands on is not stamped a second time by the Ratified that follows.
    private static CombatNodeModel RatifyIt(string to = Target) =>
        Seq(If(YouWear(BuRelics.LeadSeal), Apply(Cards.Keywords.Ratified, 1, to), StampNext),
            Apply(Cards.Keywords.Ratified, 1, to),
            Apply(BuKeywords.RatifyPulse, 1, You));

    // Seal is converted by his desk at 3 (BuKeywords), whoever applied it.
    private static CombatNodeModel Seal(int n, string to = Target) => Apply(Cards.Keywords.Seal, n, to);

    private static CombatNodeModel Paperwork(int n, string to = Target) => Apply(Cards.Keywords.Paperwork, n, to);

    private static CombatNodeModel Paperwork(CombatAmountSpec n, string to = Target) => Apply(Cards.Keywords.Paperwork, n, to);

    private static CombatNodeModel Doubt(int n, string to = Target) => Apply(Cards.Keywords.Doubt, n, to);

    private static CombatAmountSpec C(int n) => CombatAmountSpec.FromConst(n);

    private static CombatAmountSpec Add(CombatAmountSpec a, CombatAmountSpec b) => CombatAmountSpec.Binary("add", a, b);

    private static CombatAmountSpec Half(CombatAmountSpec a) => CombatAmountSpec.Binary("div", a, C(2));

    // "+N for each <status> on it", "N for each <status> on it".
    private static CombatAmountSpec PlusPer(int flat, string status, int per, string on = Target) =>
        Add(C(flat), Times(Stacks(status, on), per));

    private static CombatAmountSpec Counter(string id) => new("counter", SelectorKey: You, CounterId: id);

    private static CombatNodeModel SetCounter(string id, CombatAmountSpec value) =>
        new("setCombatantCounter", You, value, CounterId: id, Relative: false);

    // "Its Paperwork hits now": the same hit an Approval brings, on one enemy.
    private static CombatNodeModel PaperworkHits(string on = Target) =>
        new("dealDamage", on, Stacks(Cards.Keywords.Paperwork, on), IgnoresBlock: true, DamageKind: DamageKind.DamageOverTime);

    // ── Archive: an effect sends the card to the Exhaust pile; his desk counts it (BuKeywords) ─────────────────

    private static CombatNodeModel ArchiveCard(CombatCardSpec card) =>
        new("moveCardToZone", You, Card: card, ToZone: CardZone.ExhaustPile);

    private static CombatNodeModel ArchiveFromHand(string purpose = "choose a card to Archive") =>
        ArchiveCard(new CombatCardSpec("chosen", CardZone.Hand, Purpose: purpose));

    private static CombatAmountSpec JunkIn(CardZone zone) => CardsTagged(JunkTag, zone);

    // ── the Queue ──────────────────────────────────────────────────────────────────────────────────────────

    private static CombatNodeModel ResolveQueued(int count) => new("resolveQueuedCards", You, C(count));

    // "Queue a card from your hand, paying N less": queueing is free (the node pays nothing), so the card charges
    // what the chosen card costs, less the discount, floored.
    private const string QueuePrice = "bu_queue_price";

    // A Queued card is played when it resolves, so an Unplayable one is never offered (Red Tape would stamp a box).
    // The pick is asked ONCE and marked: a "chosen" spec is a question each time it is read, so reading the price off
    // one and queueing another asked the player twice — and a different second answer queued a card the first one
    // had been priced by (audit 2026-12-08).
    private const string Queueing = "bu_queueing";

    private static CombatNodeModel QueueForLess(int discount)
    {
        var chosen = new CombatCardSpec("chosen", CardZone.Hand, Purpose: "choose a card to Queue", ExcludeTag: UnplayableTag);
        var card = new CombatCardSpec("iterated");
        return Seq(
            new CombatNodeModel("markCardInstance", You, Card: chosen, ToTag: Queueing),
            CombatNodeModel.ForEachCard(You, CardZone.Hand, Seq(
                    new CombatNodeModel("markCardInstance", You, Card: card, ToTag: Queueing, Relative: true),
                    SetCounter(QueuePrice, CombatAmountSpec.Binary("max",
                        CombatAmountSpec.Binary("sub", new CombatAmountSpec("cardCost", ReadId: Energy.value, ReadCard: card), C(discount)),
                        C(0))),
                    new CombatNodeModel("loseResource", You, Counter(QueuePrice), Energy.value),
                    new CombatNodeModel("queueCard", You, Card: card, HasCardTarget: true, ToSelectorKey: Target)),
                mark: Queueing));
    }

    private static CombatNodeModel QueueFree(string purpose = "choose a card to Queue") =>
        new("queueCard", You, Card: new CombatCardSpec("chosen", CardZone.Hand, Purpose: purpose, ExcludeTag: UnplayableTag),
            HasCardTarget: true, ToSelectorKey: Target);

    // "Queue up to N cards": a card prompt cannot be answered with fewer cards than it asks for, so it forced all N
    // (audit 2026-12-08). The first is asked for at once; each further one only after "Queue another card / Stop",
    // as Bone Meal asks, and only while the hand still holds a card the Queue takes. `asking` is 1 for a card, which is
    // still in the hand while it resolves (it is never offered), and 0 for a form.
    public const string QueueAnother = "Queue another card";

    private static CombatNodeModel QueueUpTo(int cards, int asking) => Seq(QueueFree(), MoreToQueue(cards - 1, asking));

    private static CombatNodeModel MoreToQueue(int left, int asking) =>
        left <= 0
            ? Seq()
            : Seq(
                Cards.GeneralPoolShapes.SetScratch(Cards.GeneralPoolShapes.Minus(
                    Cards.GeneralPoolShapes.Minus(CardsInZone(CardZone.Hand), CardsTagged(UnplayableTag)), C(asking))),
                Cards.GeneralPoolShapes.IfScratch(ComparisonOperator.GreaterOrEqual, 1, CombatNodeModel.ChooseOptions(1, [QueueAnother, "Stop"],
                    [Seq(QueueFree(), MoreToQueue(left - 1, asking)), Seq()], "Queue")));

    // ── Rites ──────────────────────────────────────────────────────────────────────────────────────────────

    private static BnbCard Rite(string id, string name, int cost, string text, string status, string rarity, int act) =>
        Card(id, name, RiteTag, cost, text, InstallRite(status), rarity, act);

    // ── forms ──────────────────────────────────────────────────────────────────────────────────────────────

    public const string FormType = "form";

    private static string BoxName(FormBox box) => box.Kind switch
    {
        FormBoxKind.Played when box.Tag?.value == DeedTag => "Deed",
        FormBoxKind.Played => "Working",
        FormBoxKind.Exhausted => "Archive",
        FormBoxKind.OpponentStatus => "Seal",
        _ => "Any",
    };

    private static string FormText(FormBox[] boxes, string reward) =>
        $"{string.Join(", ", boxes.Select(BoxName))}. Approved: {reward}";

    private static BnbCard Form(string id, string name, FormBox[] boxes, string reward, CombatNodeModel program,
        string rarity = "starter", int act = 1, bool returns = false) =>
        new(id, name, FormType, 0, FormText(boxes, reward), program, Rarity: rarity, Act: act,
            Form: new FormSheet { Boxes = boxes, Returns = returns });

    private static BnbCard UpgradedForm(this BnbCard form, FormBox[] boxes, string reward, CombatNodeModel? program = null) =>
        form.Upgraded(FormText(boxes, reward), program, form: new FormSheet { Boxes = boxes, Returns = form.Form!.Returns });

    private static FormBox D => BuKeywords.DeedBox;
    private static FormBox W => BuKeywords.WorkingBox;
    private static FormBox A => BuKeywords.ArchiveBox;
    private static FormBox S => BuKeywords.SealBox;
    private static FormBox Y => BuKeywords.AnyBox;

    // ── starter (§3) ───────────────────────────────────────────────────────────────────────────────────────

    private static readonly BnbCard PaperCut = Card("bu_paper_cut", "Paper Cut", DeedTag, 1, "Deal 6 damage.", Damage(6));
    private static readonly BnbCard UnderTheDesk = Card("bu_under_the_desk", "Under the Desk", WorkingTag, 1, "Gain 5 Block.", Block(5));
    private static readonly BnbCard StrongBinder = Card("bu_strong_binder", "Strong Binder", WorkingTag, 2,
        "Gain 7 Block. Apply 1 Doubt.", Seq(Block(7), Doubt(1)));
    private static readonly BnbCard PermitA38 = Card("bu_permit_a38", "Permit A38", WorkingTag, 1,
        "Apply 4 Paperwork. Stamp: apply 2 more.", Seq(Paperwork(4), IfStamped(Paperwork(2))));

    private static readonly BnbCard Chit = Form("bu_form_chit", "Chit", [W, D, D], "gain 1 Energy.", Energy_(1));
    private static readonly BnbCard Voucher = Form("bu_form_voucher", "Voucher", [D, W, W], "draw 2.", Draw(2));
    private static readonly BnbCard DaySheet = Form("bu_form_day_sheet", "Day Sheet", [D, D], "gain 6 Block.", Block(6));
    private static readonly BnbCard Application = Form("bu_form_application", "Application", [W, W, D],
        "every enemy gains 1 Seal.", ForEachEnemy(Seal(1, It)));

    public static IReadOnlyList<BnbCard> Starter() =>
    [
        PaperCut, PaperCut.Upgraded("Deal 9 damage.", Damage(9)),
        UnderTheDesk, UnderTheDesk.Upgraded("Gain 8 Block.", Block(8)),
        StrongBinder, StrongBinder.Upgraded("Gain 10 Block. Apply 2 Doubt.", Seq(Block(10), Doubt(2))),
        PermitA38, PermitA38.Upgraded("Apply 6 Paperwork. Stamp: apply 3 more.", Seq(Paperwork(6), IfStamped(Paperwork(3)))),
        Chit, Chit.UpgradedForm([W, D], "gain 1 Energy."),
        Voucher, Voucher.UpgradedForm([D, W], "draw 2."),
        DaySheet, DaySheet.UpgradedForm([D, D, D], "gain 10 Block. Apply 1 Doubt to ALL enemies.",
            Seq(Block(10), ForEachEnemy(Doubt(1, It)))),
        Application, Application.UpgradedForm([W, W, D, D], "every enemy gains 2 Seal.", ForEachEnemy(Seal(2, It))),
    ];

    public static IReadOnlyList<string> StarterDeck =>
    [
        PaperCut.Id, PaperCut.Id, PaperCut.Id, PaperCut.Id,
        UnderTheDesk.Id, UnderTheDesk.Id, UnderTheDesk.Id, UnderTheDesk.Id,
        StrongBinder.Id, PermitA38.Id,
        Chit.Id, Voucher.Id, DaySheet.Id, Application.Id,
    ];

    // ── reward forms (§4) ──────────────────────────────────────────────────────────────────────────────────

    public static IReadOnlyList<BnbCard> Forms()
    {
        var affidavit = Form("bu_form_affidavit", "Affidavit", [W, A, D], "draw 2. Gain 1 Energy.",
            Seq(Draw(2), Energy_(1)), "common");
        var declaration = Form("bu_form_declaration", "Declaration", [D, W, D, W],
            "apply 2 Doubt to ALL enemies. Gain 8 Block.", Seq(ForEachEnemy(Doubt(2, It)), Block(8)), "common");
        var licence = Form("bu_form_licence", "Licence", [A, A], "gain 2 Energy.", Energy_(2), "common");
        var memorandum = Form("bu_form_memorandum", "Memorandum", [Y, Y, Y, Y], "draw 2.", Draw(2), "common");
        var chargeSheet = Form("bu_form_charge_sheet", "Charge Sheet", [S, D], "gain 2 Energy.", Energy_(2), "uncommon");
        var deposition = Form("bu_form_deposition", "Deposition", [D, A, D], "Queue a card from your hand for free.",
            QueueFree(), "uncommon");
        var testimonial = Form("bu_form_testimonial", "Testimonial", [W, W, W, W],
            "gain 14 Block. Apply 2 Doubt to ALL enemies.", Seq(Block(14), ForEachEnemy(Doubt(2, It))), "uncommon");
        var circular = Form("bu_form_circular", "Circular", [D, D, D], "every enemy gains 2 Seal.",
            ForEachEnemy(Seal(2, It)), "uncommon");
        var mandate = Form("bu_form_mandate", "Mandate", [W, S, D, D], "draw 3. Gain 1 Energy.",
            Seq(Draw(3), Energy_(1)), "uncommon", act: 2);
        var lettersPatent = Form("bu_form_letters_patent", "Letters Patent", [S, Y, S], "Paperwork hits once more.",
            ForEachEnemy(PaperworkHits(It)), "rare", act: 2);
        var indenture = Form("bu_form_indenture", "Indenture", [W, A, S, D], "tomorrow's form becomes today's form now.",
            Desk(FormMove.AdvanceNow), "rare", act: 3);
        var annualReturn = Form("bu_form_annual_return", "Annual Return", [D, W, D, W, D],
            "gain 1 Energy. It goes back into the form deck, not filed.", Energy_(1), "rare", act: 3, returns: true);
        return
        [
            affidavit, affidavit.UpgradedForm([A, D], "draw 2. Gain 1 Energy."),
            declaration, declaration.UpgradedForm([D, W, D], "apply 2 Doubt to ALL enemies. Gain 8 Block."),
            licence, licence.UpgradedForm([A, A, A], "gain 3 Energy. Draw 2.", Seq(Energy_(3), Draw(2))),
            memorandum, memorandum.UpgradedForm([Y, Y, Y], "draw 2."),
            chargeSheet, chargeSheet.UpgradedForm([S], "gain 2 Energy."),
            deposition, deposition.UpgradedForm([D, A, D, Y], "Queue up to 2 cards from your hand for free.",
                QueueUpTo(2, asking: 0)),
            testimonial, testimonial.UpgradedForm([W, W, W], "gain 14 Block. Apply 2 Doubt to ALL enemies."),
            circular, circular.UpgradedForm([D, D], "every enemy gains 2 Seal."),
            mandate, mandate.UpgradedForm([W, S, D], "draw 3. Gain 1 Energy."),
            lettersPatent, lettersPatent.UpgradedForm([S, S], "Paperwork hits once more."),
            indenture, indenture.UpgradedForm([W, A, S], "tomorrow's form becomes today's form now."),
            annualReturn, annualReturn.UpgradedForm([D, W, D, W], "gain 1 Energy. It goes back into the form deck, not filed."),
        ];
    }

    // ── Commons (§5), four on each axis ─────────────────────────────────────────────────────────────────────

    private static BnbCard Common(string id, string name, string type, int cost, string text, CombatNodeModel program,
        bool queued = false) =>
        Card(id, name, type, cost, text, program, rarity: "common", queued: queued);

    public static IReadOnlyList<BnbCard> Commons()
    {
        // Paperwork
        var smallPrint = Common("bu_small_print", "Small Print", DeedTag, 1, "Deal 5 damage. Apply 2 Paperwork.",
            Seq(Damage(5), Paperwork(2)));
        var foolscap = Common("bu_foolscap", "Foolscap", WorkingTag, 1, "Apply 4 Paperwork. Stamp: draw 1.",
            Seq(Paperwork(4), IfStamped(Draw(1))));
        var ream = Common("bu_ream", "Ream", WorkingTag, 2, "Apply 3 Paperwork to ALL enemies.",
            ForEachEnemy(Paperwork(3, It)));
        var postscript = Common("bu_postscript", "Postscript", WorkingTag, 0, "Apply 2 Paperwork.", Paperwork(2));

        // Doubt
        var objection = Common("bu_objection", "Objection", WorkingTag, 1, "Gain 5 Block. If it intends to attack, apply 2 Doubt.",
            Seq(Block(5), If(IntendsAttack(), Doubt(2))));
        var hearsay = Common("bu_hearsay", "Hearsay", WorkingTag, 0, "Apply 1 Doubt. Draw 1.", Seq(Doubt(1), Draw(1)));
        var leadingQuestion = Common("bu_leading_question", "Leading Question", DeedTag, 1, "Deal 7 damage. Stamp: apply 2 Doubt.",
            Seq(Damage(7), IfStamped(Doubt(2))));
        var caveat = Common("bu_caveat", "Caveat", WorkingTag, 1, "Gain 6 Block. Apply 1 Doubt to ALL enemies.",
            Seq(Block(6), ForEachEnemy(Doubt(1, It))));

        // Seal and Ratify
        var sealingWax = Common("bu_sealing_wax", "Sealing Wax", WorkingTag, 1, "Apply 2 Seal. Gain 4 Block.",
            Seq(Seal(2), Block(4)));
        var waxJack = Common("bu_wax_jack", "Wax Jack", DeedTag, 1, "Deal 6 damage. Apply 1 Seal. Stamp: apply 1 more.",
            Seq(Damage(6), Seal(1), IfStamped(Seal(1))));
        var initials = Common("bu_initials", "Initials", DeedTag, 0, "Deal 3 damage. Apply 1 Seal.", Seq(Damage(3), Seal(1)));
        var attestation = Common("bu_attestation", "Attestation", WorkingTag, 0, "Apply 1 Seal. Stamp: draw 1.",
            Seq(Seal(1), IfStamped(Draw(1))));

        // Queue
        var adjournment = Common("bu_adjournment", "Adjournment", WorkingTag, 1, "Queue: gain 11 Block.", Block(11), queued: true);
        var deferredPayment = Common("bu_deferred_payment", "Deferred Payment", DeedTag, 1, "Queue: deal 13 damage.",
            Damage(13), queued: true);
        var agenda = Common("bu_agenda", "Agenda", WorkingTag, 0, "Queue: draw 2.", Draw(2), queued: true);
        var reschedule = Common("bu_reschedule", "Reschedule", WorkingTag, 0, "Swap today's form and tomorrow's. Draw 1.",
            Seq(Desk(FormMove.Swap), Draw(1)));

        // Archive and Junk
        var paperSpike = Common("bu_paper_spike", "Paper Spike", WorkingTag, 1, "Archive a card from your hand. Gain 7 Block.",
            Seq(ArchiveFromHand(), Block(7)));
        var weeding = Common("bu_weeding", "Weeding", WorkingTag, 0, "Archive a card from your hand. Draw 1.",
            Seq(ArchiveFromHand(), Draw(1)));
        var wastePaperBasket = Common("bu_waste_paper_basket", "Waste-Paper Basket", DeedTag, 1,
            "Deal 9 damage. Add a Duplicate Copy to your discard pile.", Seq(Damage(9), AddCard(DuplicateCopy, CardZone.DiscardPile)));
        // 1, not 0: for nothing it drew one card more than it cost, and with Disposal Order a turn never ended.
        var misfiling = Common("bu_misfiling", "Misfiling", WorkingTag, 1, "Draw 2. Add a Misfiled Paper to your discard pile.",
            Seq(Draw(2), AddCard(MisfiledPaper, CardZone.DiscardPile)));

        return
        [
            smallPrint, smallPrint.Upgraded("Deal 7 damage. Apply 3 Paperwork.", Seq(Damage(7), Paperwork(3))),
            foolscap, foolscap.Upgraded("Apply 6 Paperwork. Stamp: draw 1.", Seq(Paperwork(6), IfStamped(Draw(1)))),
            ream, ream.Upgraded("Apply 5 Paperwork to ALL enemies.", ForEachEnemy(Paperwork(5, It))),
            postscript, postscript.Upgraded("Apply 3 Paperwork.", Paperwork(3)),
            objection, objection.Upgraded("Gain 8 Block. If it intends to attack, apply 3 Doubt.",
                Seq(Block(8), If(IntendsAttack(), Doubt(3)))),
            hearsay, hearsay.Upgraded("Apply 2 Doubt. Draw 1.", Seq(Doubt(2), Draw(1))),
            leadingQuestion, leadingQuestion.Upgraded("Deal 10 damage. Stamp: apply 2 Doubt.", Seq(Damage(10), IfStamped(Doubt(2)))),
            caveat, caveat.Upgraded("Gain 9 Block. Apply 1 Doubt to ALL enemies.", Seq(Block(9), ForEachEnemy(Doubt(1, It)))),
            sealingWax, sealingWax.Upgraded("Apply 2 Seal. Gain 7 Block.", Seq(Seal(2), Block(7))),
            waxJack, waxJack.Upgraded("Deal 9 damage. Apply 1 Seal. Stamp: apply 1 more.", Seq(Damage(9), Seal(1), IfStamped(Seal(1)))),
            initials, initials.Upgraded("Deal 5 damage. Apply 1 Seal.", Seq(Damage(5), Seal(1))),
            attestation, attestation.Upgraded("Apply 1 Seal. Draw 1.", Seq(Seal(1), Draw(1))),
            adjournment, adjournment.Upgraded("Queue: gain 15 Block.", Block(15)),
            deferredPayment, deferredPayment.Upgraded("Queue: deal 18 damage.", Damage(18)),
            agenda, agenda.Upgraded("Queue: draw 3.", Draw(3)),
            // Not "Draw 2": a 0-cost card that draws more than itself loops a turn for ever (the audit's walk did).
            reschedule, reschedule.Upgraded("Retain. Swap today's form and tomorrow's. Draw 1.", Seq(Desk(FormMove.Swap), Draw(1)),
                retainInHand: true),
            paperSpike, paperSpike.Upgraded("Archive a card from your hand. Gain 10 Block.", Seq(ArchiveFromHand(), Block(10))),
            weeding, weeding.Upgraded("Archive a card from your hand. Draw 2.", Seq(ArchiveFromHand(), Draw(2))),
            wastePaperBasket, wastePaperBasket.Upgraded("Deal 13 damage. Add a Duplicate Copy to your discard pile.",
                Seq(Damage(13), AddCard(DuplicateCopy, CardZone.DiscardPile))),
            misfiling, misfiling.Upgraded("Draw 3. Add a Misfiled Paper to your discard pile.",
                Seq(Draw(3), AddCard(MisfiledPaper, CardZone.DiscardPile))),
        ];
    }

    // ── the whole pool ─────────────────────────────────────────────────────────────────────────────────────

    public static IReadOnlyList<BnbCard> All() =>
        [.. Starter(), .. Forms(), .. Commons(), .. Uncommons(), .. Rares()];

    public static IReadOnlyList<BnbCard> RewardPool(int act) =>
        Cards.FinalCards.Offerable([.. Forms(), .. Commons(), .. Uncommons(), .. Rares()], act);

    public static IReadOnlyList<CardData> Compile() => [.. All().Select(c => c.Compile())];
}
