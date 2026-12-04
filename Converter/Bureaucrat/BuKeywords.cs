using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Lieutenant.Statuses;
using CM = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.CardMovedToZoneTriggeredEffectContext>;
using FM = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.FormMomentTriggeredEffectContext>;
using SA = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.StatusAppliedTriggeredEffectContext>;
using SM = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.StatusMergedTriggeredEffectContext>;
using SC = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.StatusStacksChangedTriggeredEffectContext>;
using SR = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.StatusRemovedTriggeredEffectContext>;
using SE = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.StatusExpiredTriggeredEffectContext>;
using TE = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.TurnEndedTriggeredEffectContext>;

namespace BnbContent.Converter.Bureaucrat;

// The Bureaucrat's own words (bureaucrat_master.md §2): the desk he keeps, and what his desk does when it moves. The
// form pile, today's and tomorrow's form, the boxes and the Approval are the engine's (RogueDeck.Core FormRules);
// what is written here is who keeps a desk, how his rites and relics bend it (FormRules.Bends), and the rules his desk
// status carries: the Paperwork hit on every Approval, Seal turning into Ratified, the Archive tally, and the count of
// Queued cards resolved. Numbers are the canon's BALANCE DRAFT.
public static class BuKeywords
{
    // His standing status, worn every fight: whoever wears it keeps a desk.
    public const string Desk = "bu_desk";

    // Running counts on him, for the rules that listen: one stack per Ratify, per Junk card Archived.
    public const string RatifyPulse = "bu_ratify";
    public const string ArchivedJunk = "bu_archived_junk";

    public const int SealThreshold = 3;

    // Blanket Approval's "you can't play more cards this turn": the engine's Stun, lifted again at this turn's end.
    public const string OfficeClosed = "bu_office_closed";

    // Doubt at 50% instead of 25% (Reasonable Doubt, Witness Box): a second softening on an enemy, kept in step with
    // its Doubt by his desk (passives cannot ask a condition). Doubt's own 75% then this 67% make a half.
    public const string DeepDoubt = "bu_deep_doubt";

    // The boxes his forms ask for (§2.2).
    public static FormBox DeedBox => new(FormBoxKind.Played, Tag: new TagId(Cards.CardAuthoring.DeedTag));
    public static FormBox WorkingBox => new(FormBoxKind.Played, Tag: new TagId(Cards.CardAuthoring.WorkingTag));
    public static FormBox ArchiveBox => new(FormBoxKind.Exhausted);
    public static FormBox SealBox => new(FormBoxKind.OpponentStatus, Status: new StatusDefinitionId(Cards.Keywords.Ratified));
    public static FormBox AnyBox => new(FormBoxKind.Any);

    public static FormBend Bend(string status, FormBendKind kind, int perStack = 1) =>
        new(new StatusDefinitionId(status), kind, perStack);

    public static FormRules Rules => new()
    {
        Keeper = new StatusDefinitionId(Desk),
        FirstDraw = 2,
        Bends = [.. BuRites.Bends, .. BuRelics.Bends],
    };

    // ── who is who, from any seat ────────────────────────────────────────────────────────────────────────────

    // The keeper, found by his desk: a rule run from an enemy's seat (its Doubt being spent) cannot say "you".
    public static ICombatantTargetSelector Keeper =>
        CombatantTargetSelectors.WithStatus(CombatantTargetSelectors.AllCombatants, new StatusDefinitionId(Desk));

    // Everyone on the other side of the keeper.
    private static ICombatantTargetSelector Opponents =>
        CombatantTargetSelectors.WithoutStatus(CombatantTargetSelectors.AllAliveCombatants,
            new StatusDefinitionId(Cards.Keywords.ApplicantMarker));

    public static ICombatExpression<T, bool> KeeperWears<T>(string status) where T : class =>
        new ComparisonExpression<T>(
            new CountTargetsExpression<T>(CombatantTargetSelectors.WithStatus(Keeper, new StatusDefinitionId(status))),
            ComparisonOperator.Greater, new ConstantExpression<T>(0));

    public static ICombatExpression<T, int> KeeperStacks<T>(string status) where T : class =>
        new SumOverTargetsExpression<T>(Keeper,
            new CombatantStatusStacksExpression<T>(CombatantTargetSelectors.IterationTarget, new StatusDefinitionId(status)));

    // ── Seal becomes Ratified (§2.7) ─────────────────────────────────────────────────────────────────────────

    // "Ratify it": it gains 1 Ratified (2 under Lead Seal) and today's next box is stamped (not under Lead Seal); the
    // Ratify is counted on the keeper.
    public static IEffectNode<T> RatifyIt<T>(ICombatantTargetSelector it) where T : class
    {
        // The Ratify's own stamp comes first: a Seal box it lands on is stamped by the Ratify, not again by the
        // Ratified that follows.
        var n = new ConstantExpression<T>(1);
        return new CausalSequenceEffectNode<T>(
        [
            new ConditionalEffectNode<T>(KeeperWears<T>(BuRelics.LeadSeal),
                new ApplyStatusNode<T>(it, new StatusDefinitionId(Cards.Keywords.Ratified), n),
                @else: new FormNode<T>(FormMove.StampNext, Keeper)),
            new ApplyStatusNode<T>(it, new StatusDefinitionId(Cards.Keywords.Ratified), n),
            new ApplyStatusNode<T>(Keeper, new StatusDefinitionId(RatifyPulse), n),
        ]);
    }

    // At 3 Seal (2 under Seal Press) the Seals are spent and it is Ratified; twice, if a grant reached that far.
    public static IEffectNode<T> ConvertSeals<T>(ICombatantTargetSelector it) where T : class =>
        new ConditionalEffectNode<T>(NotThePlayer<T>(it), ConvertEnemySeals<T>(it));

    // His desk rules his opponents: Seal, Ratified and Deep Doubt are never worked on the player (who can carry
    // Doubt from many enemies, and Seal from nowhere it should be turned into Ratified).
    private static ICombatExpression<T, bool> NotThePlayer<T>(ICombatantTargetSelector it) where T : class =>
        new NotExpression<T>(new TargetHasStatusExpression<T>(it, new StatusDefinitionId(Cards.Keywords.ApplicantMarker)));

    private static IEffectNode<T> ConvertEnemySeals<T>(ICombatantTargetSelector it) where T : class
    {
        IEffectNode<T> Once() =>
            new ConditionalEffectNode<T>(
                AtLeastSeal<T>(it, SealThreshold),
                new CausalSequenceEffectNode<T>([SpendSeal<T>(it, SealThreshold), RatifyIt<T>(it)]),
                @else: new ConditionalEffectNode<T>(
                    new AndExpression<T>(KeeperWears<T>(BuRelics.SealPress), AtLeastSeal<T>(it, 2)),
                    new CausalSequenceEffectNode<T>([SpendSeal<T>(it, 2), RatifyIt<T>(it)])));
        return new CausalSequenceEffectNode<T>([Once(), Once()]);
    }

    private static ICombatExpression<T, bool> AtLeastSeal<T>(ICombatantTargetSelector it, int n) where T : class =>
        new ComparisonExpression<T>(
            new CombatantStatusStacksExpression<T>(it, new StatusDefinitionId(Cards.Keywords.Seal)),
            ComparisonOperator.GreaterOrEqual, new ConstantExpression<T>(n));

    private static IEffectNode<T> SpendSeal<T>(ICombatantTargetSelector it, int n) where T : class =>
        new ModifyStatusStacksNode<T>(it, new StatusDefinitionId(Cards.Keywords.Seal), new ConstantExpression<T>(-n));

    // ── the desk status ──────────────────────────────────────────────────────────────────────────────────────

    // The Paperwork hits: every enemy loses HP equal to its Paperwork, past Block, not an attack.
    private static IEffectNode<FormMomentTriggeredEffectContext> PaperworkHits() =>
        FM.Each(CombatantTargetSelectors.AllEnemiesOfSource,
            new DealDamageNode<FormMomentTriggeredEffectContext>(CombatantTargetSelectors.IterationTarget,
                FM.Stacks(CombatantTargetSelectors.IterationTarget, Cards.Keywords.Paperwork),
                ignoresBlock: true, kind: DamageKind.DamageOverTime));

    // On every Approval (§2.3), before the form's own reward: once, once more per Grand Ledger stack, once more for a
    // long form under Double Entry; never under Express Lane.
    // Then Endless Suit's Paperwork, after every hit.
    private static IEffectNode<FormMomentTriggeredEffectContext> OnApproved()
    {
        var suit = FM.Plus(FM.Stacks(FM.Self, BuRites.EndlessSuit), FM.Times(FM.Stacks(FM.Self, BuRites.EndlessSuit + "+"), 2));
        return FM.Seq(
            FM.If(FM.Not(FM.Wears(FM.Self, BuRelics.ExpressLane)),
                FM.Seq(
                    new RepeatEffectNode<FormMomentTriggeredEffectContext>(
                        FM.Plus(FM.C(1), FM.Plus(FM.Stacks(FM.Self, BuRites.GrandLedger), FM.Stacks(FM.Self, BuRites.GrandLedger + "+"))),
                        PaperworkHits()),
                    FM.If(FM.And(FM.Wears(FM.Self, BuRelics.DoubleEntry), FM.AtLeast(FM.Amount, 4)), PaperworkHits()))),
            FM.If(FM.AtLeast(suit, 1), FM.Apply(CombatantTargetSelectors.AllEnemiesOfSource, Cards.Keywords.Paperwork, suit)));
    }

    // An Archive: a card sent to the Exhaust pile by an effect (not by its own play), and not already there.
    internal static ICombatExpression<CardMovedToZoneTriggeredEffectContext, bool> IsArchive()
    {
        var toExhaust = new TriggerEventCardZoneExpression<CardMovedToZoneTriggeredEffectContext>(CardZone.ExhaustPile);
        var fromExhaust = new TriggerEventCardZoneExpression<CardMovedToZoneTriggeredEffectContext>(CardZone.ExhaustPile, from: true);
        var asPlayed = new TriggerEventCardMovedAsPlayedExpression<CardMovedToZoneTriggeredEffectContext>();
        return CM.And(CM.And(toExhaust, CM.Not(fromExhaust)), CM.Not(asPlayed));
    }

    // A card of his left for the Exhaust pile by an effect: Archived (§2.10). A Queued one left the Queue as it
    // resolved: counted.
    private static IEffectNode<CardMovedToZoneTriggeredEffectContext> OnMoved()
    {
        var fromQueue = new TriggerEventCardZoneExpression<CardMovedToZoneTriggeredEffectContext>(CardZone.QueuePile, from: true);
        var asPlayed = new TriggerEventCardMovedAsPlayedExpression<CardMovedToZoneTriggeredEffectContext>();
        var junk = new CardInstanceHasTagExpression<CardMovedToZoneTriggeredEffectContext>(
            new TriggerEventCardInstanceExpression<CardMovedToZoneTriggeredEffectContext>(),
            new TagId(Cards.CardAuthoring.JunkTag));
        return CM.FirstOf(
        [
            (IsArchive(),
                CM.Seq(CM.Apply(CM.Self, Cards.Keywords.Archived, 1), CM.If(junk, CM.Apply(CM.Self, ArchivedJunk, 1)))),
            (CM.And(fromQueue, asPlayed), CM.Apply(CM.Self, Cards.Keywords.QueueResolved, 1)),
        ]);
    }

    // How much Doubt makes an enemy's Doubt deep: 1 under Witness Box, 2 under Reasonable Doubt+, 3 under Reasonable
    // Doubt; never without them.
    private static IEffectNode<T> KeepDoubtInStep<T>(ICombatantTargetSelector it) where T : class
    {
        ICombatExpression<T, bool> AtLeast(int n) => new ComparisonExpression<T>(
            new CombatantStatusStacksExpression<T>(it, new StatusDefinitionId(Cards.Keywords.Doubt)),
            ComparisonOperator.GreaterOrEqual, new ConstantExpression<T>(n));
        ICombatExpression<T, bool> deep = new OrExpression<T>(
            new AndExpression<T>(KeeperWears<T>(BuRelics.WitnessBox), AtLeast(1)),
            new OrExpression<T>(
                new AndExpression<T>(KeeperWears<T>(BuRites.ReasonableDoubt + "+"), AtLeast(2)),
                new AndExpression<T>(KeeperWears<T>(BuRites.ReasonableDoubt), AtLeast(3))));
        var has = new TargetHasStatusExpression<T>(it, new StatusDefinitionId(DeepDoubt));
        deep = new AndExpression<T>(NotThePlayer<T>(it), deep);
        return new ConditionalEffectNode<T>(deep,
            new ConditionalEffectNode<T>(new NotExpression<T>(has),
                new ApplyStatusNode<T>(it, new StatusDefinitionId(DeepDoubt), new ConstantExpression<T>(1))),
            @else: new ConditionalEffectNode<T>(has, new RemoveStatusNode<T>(it, new StatusDefinitionId(DeepDoubt))));
    }

    private static StatusData DeskStatus() => Status(
        Desk, "The Desk", StatusPolarity.Neutral,
        "Your forms come to the desk: today's and tomorrow's. Play cards in the order today's boxes ask. When the last "
        + "box is stamped the form is Approved: every enemy's Paperwork hits, then you get its reward.",
        triggers:
        [
            On(TriggerEvent.FormApproved, OnApproved()),
            On(TriggerEvent.CardMovedToZone, OnMoved()),
            // Seal on anybody: at 3 it becomes Ratified (the status cannot hear its own first application). Doubt on
            // anybody: its depth kept in step.
            On(TriggerEvent.StatusApplied, SA.FirstOf(
            [
                (SA.StatusIs(Cards.Keywords.Seal), ConvertSeals<StatusAppliedTriggeredEffectContext>(SA.Event)),
                (SA.StatusIs(Cards.Keywords.Doubt), KeepDoubtInStep<StatusAppliedTriggeredEffectContext>(SA.Event)),
                // Reasonable Doubt played mid-fight: every enemy's Doubt is looked at again.
                (SA.Or(SA.StatusIs(BuRites.ReasonableDoubt), SA.StatusIs(BuRites.ReasonableDoubt + "+")),
                    SA.Each(Opponents, KeepDoubtInStep<StatusAppliedTriggeredEffectContext>(SA.It))),
            ]), StatusTriggerScope.Anywhere),
            On(TriggerEvent.StatusMerged, SM.FirstOf(
            [
                (SM.StatusIs(Cards.Keywords.Seal), ConvertSeals<StatusMergedTriggeredEffectContext>(SM.Event)),
                (SM.StatusIs(Cards.Keywords.Doubt), KeepDoubtInStep<StatusMergedTriggeredEffectContext>(SM.Event)),
            ]), StatusTriggerScope.Anywhere),
            On(TriggerEvent.StatusStacksChanged, SC.If(SC.StatusIs(Cards.Keywords.Doubt), KeepDoubtInStep<StatusStacksChangedTriggeredEffectContext>(SC.Event)),
                StatusTriggerScope.Anywhere),
            On(TriggerEvent.StatusRemoved, SR.If(SR.StatusIs(Cards.Keywords.Doubt), KeepDoubtInStep<StatusRemovedTriggeredEffectContext>(SR.Event)),
                StatusTriggerScope.Anywhere),
            // An attack spending the last Doubt depletes it: that is an expiry, not a removal.
            On(TriggerEvent.StatusExpired, SE.If(SE.StatusIs(Cards.Keywords.Doubt), KeepDoubtInStep<StatusExpiredTriggeredEffectContext>(SE.Event)),
                StatusTriggerScope.Anywhere),
        ]);

    public static IReadOnlyList<StatusData> All() =>
    [
        DeskStatus(),
        Status(OfficeClosed, "Office Closed", StatusPolarity.Neutral, "You can't play more cards this turn.",
            triggers: [On(TriggerEvent.TurnEnded, TE.Seq(TE.Remove(TE.Self, StandardCombatIds.StunStatus.value), TE.Remove(TE.Self, OfficeClosed)))]),
        Status(DeepDoubt, "Deep Doubt", StatusPolarity.Debuff, "Its Doubt makes its attacks deal 50% less instead of 25%.",
            passives: [new PassiveModifierData(PassiveModifierPipeline.DamageDealt, PassiveModifierOperation.ScalePercent, 67,
                Priority: Cards.Keywords.DoubtPriority + 1, RestrictDamageKind: DamageKind.Direct)]),
        Status(RatifyPulse, "Ratified (count)", StatusPolarity.Neutral, "How many times you have Ratified an enemy this fight."),
        Status(ArchivedJunk, "Junk Archived", StatusPolarity.Neutral, "How many Junk cards you have Archived this fight."),
        .. Terms.Select(t => Status(t.Id, t.Name, StatusPolarity.Neutral, t.Text)),
    ];

    // The words his cards use, explained where the pointer is on them. Never worn by anybody.
    public static readonly IReadOnlyList<(string Id, string Name, string Text)> Terms =
    [
        ("bu_term_form", "Form",
            "A card in your form deck. Today's form asks for boxes in order; stamp them all and it is Approved."),
        ("bu_term_box", "Box",
            "What a form asks for next: a Deed, a Working, an Archive, a Seal (an enemy with Ratified) or Any card."),
        ("bu_term_approved", "Approved",
            "Every enemy loses HP equal to its Paperwork, then you get the form's reward. The form is filed for the fight."),
        ("bu_term_stamp", "Stamp",
            "Stamp: what follows happens only if this card stamped a box."),
        ("bu_term_archive", "Archive",
            "An effect sends a card to your Exhaust pile. Playing a card that Exhausts is not Archiving it."),
        ("bu_term_queue", "Queue",
            "Paid now, played at the start of your next turn, before you draw. It stamps a box then."),
        ("bu_term_ratify", "Ratify",
            "It gains 1 Ratified and today's next box is stamped, whatever it asks."),
        ("bu_term_tomorrow", "Tomorrow's form",
            "The form that becomes today's at the start of your next turn."),
    ];
}
