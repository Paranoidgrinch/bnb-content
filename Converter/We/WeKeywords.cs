using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Cards.CardAuthoring;
using static BnbContent.Converter.Lieutenant.Statuses;
using CD = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.CardsDrawnTriggeredEffectContext>;
using DR = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.DamageReceivedTriggeredEffectContext>;
using SL = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.SegmentMomentTriggeredEffectContext>;
using TE = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.TurnEndedTriggeredEffectContext>;
using CP = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.CardPlayContext>;
using BnbContent.Converter.Lieutenant;

namespace BnbContent.Converter.We;

// Wê's own words (we_master.md §2): the bats his HP is split into, Feed and Surplus, Take Wing, the Shades his dead
// bats leave. The splitting, the one-bat limit and the draw are the engine's (RogueDeck.Core HealthSegments); what is
// written here is the statuses that switch them on, the bookkeeping his cards read (HP lost this turn and this fight,
// a bat dead since his last turn, whose turn it is), and the card-side helpers. Numbers are the canon's BALANCE DRAFT.
public static class WeKeywords
{
    // ── statuses ─────────────────────────────────────────────────────────────────────────────────────────────

    // His bats: the stacks are how many (tagged health_segments). His draw follows the living ones, never fewer than
    // two. Worn every fight; Aspects, Hive of Night and some relics add bats as statuses of their own, tagged alike.
    public const string Bats = "we_bats";

    // The one-bat limit, apart from the bats so a relic can change it without touching them: Second Heart's two bats a
    // hit, Clay Mask's none.
    public const string BatLimit = "we_bat_limit";
    public const string BatLimitTwo = "we_bat_limit_two";

    // Hive of Night's bat for this fight.
    public const string HiveBat = "we_hive_bat";

    // Shades: one for every bat that dies (§2.9).
    public const string Shades = "we_shades";

    // On the Wing: Take Wing's protection until his next turn (§2.6).
    public const string OnTheWing = "we_on_the_wing";

    // Whose turn it is: his, from his turn's opening hand to its end (a counter, 1 or 0, so no badge shows).
    public const string MyTurn = "we_my_turn";

    // "This turn, your Feed heals 1 more" (Thirst), gone at his turn's end.
    public const string Thirst = "we_thirst_this_turn";

    // "Your next attack this turn Feeds 2 more" (Taste First) and "deals double damage" (Mixed with Blood): spent when
    // the next Deed resolves.
    public const string TasteFirst = "we_taste_first_next";
    public const string MixedWithBlood = "we_mixed_next";

    // "Your next 2 cards this turn cost 1 less" (Dig the Canals).
    public const string DigTheCanals = "we_canal_discount";

    // "Next turn, draw 1 card" (Hang Together).
    public const string NextTurnDraw = "we_next_turn_draw";

    // One Cloud: until his next turn, the first bat that dies gives him the wing for nothing.
    public const string OneCloudWaiting = "we_one_cloud_waiting";

    // ── counters on him ──────────────────────────────────────────────────────────────────────────────────────

    // Surplus (§2.5): crosses into the run when the fight ends (CombatResolvedRunEvent.Counters).
    public const string Surplus = "we_surplus";

    // How many times he has Taken Wing this fight (the price rises).
    public const string WingsTaken = "we_wings_taken";
    // For the Take Wing button: the price and the pool's cap as they stand, kept current by his turn start and every
    // Take Wing (the rules themselves read WingPrice / the cap directly).
    public const string WingPriceShown = "we_wing_price";
    public const string SurplusCapShown = "we_surplus_cap";

    // HP lost during his own turn (reset at its end), during the fight, and during his last turn (for Lent to the Clay).
    public const string LostThisTurn = "we_lost_this_turn";
    public const string LostThisFight = "we_lost_this_fight";
    public const string LostLastTurn = "we_lost_last_turn";

    // Bats dead since the end of his last turn.
    public const string DiedSince = "we_died_since";

    // Scratch counters for card programs.
    public const string Mark = "we_mark";
    public const string Scratch = "we_scratch";
    public const string FeedAmount = "we_feed";

    // ── numbers ──────────────────────────────────────────────────────────────────────────────────────────────

    public const int StartingBats = 5;
    public const int BaseDraw = 5;
    public const int MinimumDraw = 2;
    public const int SurplusCap = 20;
    public const int WingPrice = 10;

    // The tag on every card that makes him lose HP (Strike Against the Gods prices them, Potter's Wheel shrinks them).
    public const string BloodPriceTag = "we_blood_price";

    // ── the card side (CombatNodeModel) ──────────────────────────────────────────────────────────────────────

    internal static CombatAmountSpec C(int n) => CombatAmountSpec.FromConst(n);
    internal static CombatAmountSpec Minus(CombatAmountSpec a, CombatAmountSpec b) => CombatAmountSpec.Binary("sub", a, b);
    internal static CombatAmountSpec Mul(CombatAmountSpec a, int k) => CombatAmountSpec.Binary("mul", a, C(k));
    internal static CombatAmountSpec Div(CombatAmountSpec a, int k) => CombatAmountSpec.Binary("div", a, C(k));
    internal static CombatAmountSpec MaxOf(CombatAmountSpec a, CombatAmountSpec b) => CombatAmountSpec.Binary("max", a, b);
    internal static CombatAmountSpec MinOf(CombatAmountSpec a, CombatAmountSpec b) => CombatAmountSpec.Binary("min", a, b);
    internal static CombatAmountSpec Counter(string id) => new("counter", SelectorKey: You, CounterId: id);
    internal static CombatAmountSpec Own(string status) => Stacks(status, You);

    internal static CombatNodeModel SetCounter(string id, CombatAmountSpec value) =>
        new("setCombatantCounter", You, value, CounterId: id, Relative: false);

    internal static CombatConditionSpec CounterAtLeast(string id, int n) =>
        new("compare", You, ValueKind: "counter", Op: ComparisonOperator.GreaterOrEqual, Right: n, Id: id);

    internal static CombatConditionSpec CounterIs(string id, int n) =>
        new("compare", You, ValueKind: "counter", Op: ComparisonOperator.Equal, Right: n, Id: id);

    internal static CombatConditionSpec YouWear(string status) => new("hasStatus", You, Id: status);

    internal static CombatConditionSpec FullHp =>
        new("compare", You, ValueKind: "missingHealth", Op: ComparisonOperator.Equal, Right: 0);

    // His bats as the cards count them: living, missing, and "cards that count your bats count 2 more" (Thousand Wings).
    internal static CombatAmountSpec Living => new("segmentsValue", ReadId: nameof(SegmentField.Living));
    internal static CombatAmountSpec Missing => new("segmentsValue", ReadId: nameof(SegmentField.Missing));
    internal static CombatAmountSpec BatsCounted =>
        Plus(Living, Plus(Mul(Own(WeRites.ThousandWings), 2), Mul(Own(WeRites.ThousandWingsPlus), 3)));

    // "If no bat is missing": counted first, then compared (a condition cannot read the segments directly).
    internal static CombatNodeModel IfNoBatMissing(CombatNodeModel then, CombatNodeModel? otherwise = null) =>
        Seq(SetCounter(Scratch, Missing), If(CounterIs(Scratch, 0), then, otherwise));

    internal static CombatConditionSpec BatDiedSinceLastTurn => CounterAtLeast(DiedSince, 1);
    internal static CombatConditionSpec LostHpThisTurn => CounterAtLeast(LostThisTurn, 1);

    // The Surplus the pool holds: 20, 30 with Cracked Bowl.
    internal static CombatAmountSpec Cap => Plus(C(SurplusCap), Mul(Own(WeRelics.CrackedBowl), 10));

    // How much a "Feed N" heals: N, more under Insatiable, the Winged God and Glutton's Bowl, Thirst this turn and Taste
    // First for the next attack, one less under Funeral Bell; never below zero.
    internal static CombatAmountSpec FeedOf(int n, bool attack) =>
        MaxOf(C(0), Plus(C(n), Plus(
            Plus(Own(WeRites.Insatiable), Plus(Own(WeRelics.AspectWingedGod), Mul(Own(WeRelics.GluttonsBowl), 2))),
            Minus(Plus(Own(Thirst), attack ? Own(TasteFirst) : C(0)), Own(WeRelics.FuneralBell)))));

    // Feed: heal, and what goes past max HP fills the pool (§2.4–§2.5). The overflow is counted before the heal lands.
    // Full Belly answers a Feed at full HP with Block; Vein of the World answers every Feed with as much damage.
    internal static CombatNodeModel FeedNow(CombatAmountSpec amount) =>
        Seq(SetCounter(FeedAmount, amount),
            If(FullHp, Block(Plus(Mul(Own(WeRites.FullBelly), 2), Mul(Own(WeRites.FullBellyPlus), 3)))),
            SetCounter(Surplus, MinOf(Cap, Plus(Counter(Surplus),
                MaxOf(C(0), Minus(Counter(FeedAmount), new CombatAmountSpec("missingHealth", SelectorKey: You)))))),
            new CombatNodeModel("heal", You, Counter(FeedAmount)),
            If(HasStacks(WeRites.VeinOfTheWorld, 1, You), Repeat(Own(WeRites.VeinOfTheWorld),
                CombatNodeModel.RandomTargets(AllEnemies, C(1), Damage(Counter(FeedAmount), It)))),
            If(HasStacks(WeRites.VeinOfTheWorldPlus, 1, You), Repeat(Own(WeRites.VeinOfTheWorldPlus),
                CombatNodeModel.ForEach(AllEnemies, Damage(Counter(FeedAmount), It)))));

    internal const string It = "iterationTarget";

    internal static CombatNodeModel Repeat(CombatAmountSpec times, CombatNodeModel body) => CombatNodeModel.Repeat(times, body);

    // The same Feed from a rule (a Rite or relic hearing an event): `who` is Wê, found by the rule's own status when
    // the event's source is someone else.
    internal static IEffectNode<T> FeedRule<T>(ICombatantTargetSelector who, ICombatExpression<T, int> n) where T : class
    {
        ICombatExpression<T, int> Own<TT>(string status) => new CombatantStatusStacksExpression<T>(who, new StatusDefinitionId(status));
        ICombatExpression<T, int> K(int v) => new ConstantExpression<T>(v);
        ICombatExpression<T, int> Add(ICombatExpression<T, int> a, ICombatExpression<T, int> b) => new AddExpression<T>(a, b);
        ICombatExpression<T, int> Sub(ICombatExpression<T, int> a, ICombatExpression<T, int> b) => new SubtractExpression<T>(a, b);
        ICombatExpression<T, int> Mul2(ICombatExpression<T, int> a, int k) => new MultiplyExpression<T>(a, K(k));
        var amount = new MaxExpression<T>(K(0), Add(n, Sub(
            Add(Own<T>(WeRites.Insatiable), Add(Own<T>(WeRelics.AspectWingedGod), Add(Mul2(Own<T>(WeRelics.GluttonsBowl), 2), Own<T>(Thirst)))),
            Own<T>(WeRelics.FuneralBell))));
        var counter = new CombatantCounterExpression<T>(who, new CounterId(FeedAmount));
        var surplus = new CombatantCounterExpression<T>(who, new CounterId(Surplus));
        var cap = Add(K(SurplusCap), Mul2(Own<T>(WeRelics.CrackedBowl), 10));
        var full = new ComparisonExpression<T>(new CombatantMissingHealthExpression<T>(who), ComparisonOperator.Equal, K(0));
        return new CausalSequenceEffectNode<T>(
        [
            new SetCombatantCounterNode<T>(who, new CounterId(FeedAmount), amount, relative: false),
            new ConditionalEffectNode<T>(full, new GainBlockNode<T>(who,
                Add(Mul2(Own<T>(WeRites.FullBelly), 2), Mul2(Own<T>(WeRites.FullBellyPlus), 3)))),
            new SetCombatantCounterNode<T>(who, new CounterId(Surplus), new MinExpression<T>(cap, Add(surplus,
                new MaxExpression<T>(K(0), Sub(counter, new CombatantMissingHealthExpression<T>(who))))), relative: false),
            new HealNode<T>(who, counter),
            new RepeatEffectNode<T>(Own<T>(WeRites.VeinOfTheWorld),
                new RandomTargetSelectionNode<T>(Opponents, K(1),
                    new DealDamageNode<T>(CombatantTargetSelectors.IterationTarget, counter))),
            new RepeatEffectNode<T>(Own<T>(WeRites.VeinOfTheWorldPlus),
                new ForEachTargetEffectNode<T>(Opponents,
                    new DealDamageNode<T>(CombatantTargetSelectors.IterationTarget, counter))),
        ]);
    }

    internal static CombatNodeModel Feed(int n) => FeedNow(FeedOf(n, attack: false));

    // An attack's Feed: it happens only if an enemy lost HP to the attack (Iron Teeth: if the attack happened at all).
    internal static CombatNodeModel Fed(CombatNodeModel attack, int n) =>
        Seq(SetCounter(Mark, new CombatAmountSpec("damageDealtThisTurn", SelectorKey: You)),
            attack,
            If(YouWear(WeRelics.IronTeeth), FeedNow(FeedOf(n, attack: true)),
                Seq(SetCounter(Scratch, Minus(new CombatAmountSpec("damageDealtThisTurn", SelectorKey: You), Counter(Mark))),
                    If(CounterAtLeast(Scratch, 1), FeedNow(FeedOf(n, attack: true))))));

    // A Deed's damage under Mixed with Blood: doubled while it waits for the next attack.
    internal static CombatAmountSpec Hit(int n) => Plus(C(n), Mul(Own(MixedWithBlood), n));

    internal static CombatAmountSpec Hit(CombatAmountSpec n) => Plus(n, CombatAmountSpec.Binary("mul", Own(MixedWithBlood), n));

    // "Deal N damage": the target, shaped by Mixed with Blood.
    internal static CombatNodeModel Strike(int n, string to = Target) => Damage(Hit(n), to);

    internal static CombatNodeModel Strike(CombatAmountSpec n, string to = Target) => Damage(Hit(n), to);

    // "Lose N HP": a price, not a blow (DamageKind.Cost); one less per Potter's Wheel.
    internal static CombatNodeModel LoseHp(int n) =>
        new("dealDamage", You, MaxOf(C(0), Minus(C(n), Own(WeRelics.PottersWheel))), IgnoresBlock: true,
            DamageKind: DamageKind.Cost);

    internal static CombatNodeModel LoseHp(CombatAmountSpec n) =>
        new("dealDamage", You, n, IgnoresBlock: true, DamageKind: DamageKind.Cost);

    // "Your front bat dies (not your last)": its HP is paid, and only while another bat is left.
    internal static CombatNodeModel FrontBatDies =>
        Seq(SetCounter(Scratch, Living),
            If(CounterAtLeast(Scratch, 2), LoseHp(new CombatAmountSpec("segmentsValue", ReadId: nameof(SegmentField.FrontHealth)))));

    internal static CombatNodeModel GainShades(int n) => Apply(Shades, n, You);

    // "Spend N Shades: …": only with N to spend.
    internal static CombatNodeModel SpendShades(int n, CombatNodeModel then) =>
        If(HasStacks(Shades, n, You), Seq(new CombatNodeModel("modifyStatusStacks", You, C(-n), StatusId: Shades), then));

    // "Spend N Surplus: …"
    internal static CombatNodeModel SpendSurplus(int n, CombatNodeModel then) =>
        If(CounterAtLeast(Surplus, n), Seq(SetCounter(Surplus, Minus(Counter(Surplus), C(n))), then));

    // ── his standing statuses ────────────────────────────────────────────────────────────────────────────────

    private static ICombatantTargetSelector Self => CombatantTargetSelectors.Source;

    // In a DamageTaken trigger the event's SOURCE is whoever dealt the damage (an enemy's blow names the enemy); the
    // one who lost the HP — him, the bearer — is the event's target.
    internal static ICombatantTargetSelector Hurt => CombatantTargetSelectors.EventTarget;

    // Wê, found by his bats from any seat (a rule heard where the event's source is someone else).
    public static ICombatantTargetSelector Him => CombatantTargetSelectors.FirstTarget(
        CombatantTargetSelectors.WithStatus(CombatantTargetSelectors.AllCombatants, new StatusDefinitionId(Bats)));

    // Everyone on the other side of him: the living who are not the player.
    public static ICombatantTargetSelector Opponents =>
        CombatantTargetSelectors.WithoutStatus(CombatantTargetSelectors.AllAliveCombatants,
            new StatusDefinitionId(Cards.Keywords.ApplicantMarker));

    private static PassiveModifierData SegmentLimit(int perHit) =>
        new(PassiveModifierPipeline.HealthLoss, PassiveModifierOperation.ClampMax, perHit,
            RestrictDamageKind: null, SegmentMagnitude: SegmentMagnitude.SegmentLimit);

    // The bats: the draw and the bookkeeping. Turn-start work hangs on his opening hand (a rule present from the
    // fight's start hears it; TheOpeningHand keeps a CardsDrawn trigger to the turn's first draw).
    private static StatusData BatsStatus() => Status(Bats, "Bats", StatusPolarity.Buff,
        "Your HP is split into this many bats. A hit kills at most one bat. You draw one card per living bat, " +
        "never fewer than 2.",
        triggers:
        [
            // His turn begins: it is his; on the first turn, bats that arrived with relics after the draw are drawn for
            // (the opening hand is all he holds then).
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(CD.Seq(
                CD.Set(Self, MyTurn, 1),
                CD.Set(Self, WingPriceShown, WingPriceOf<CardsDrawnTriggeredEffectContext>()),
                CD.Set(Self, SurplusCapShown, SurplusCapOf<CardsDrawnTriggeredEffectContext>()),
                CD.If(CD.Is(CD.Round, 1), new DrawCardsNode<CardsDrawnTriggeredEffectContext>(Self,
                    CD.Max(CD.C(0), CD.Minus(
                        CD.Max(CD.C(MinimumDraw), new SegmentsValueExpression<CardsDrawnTriggeredEffectContext>(SegmentField.Living)),
                        new CombatantZoneCardCountExpression<CardsDrawnTriggeredEffectContext>(Self, CardZone.Hand))))))),
                nameof(TriggerEvent.CardsDrawn)),
            // HP lost: counted for the fight, and for his turn when it is his.
            On(TriggerEvent.DamageTaken, DR.Seq(
                DR.Add(Hurt, LostThisFight, DR.Amount),
                DR.If(DR.AtLeast(DR.Counter(Hurt, MyTurn), 1), DR.Add(Hurt, LostThisTurn, DR.Amount)))),
            // A bat died: Shades, and the count since his last turn.
            On(TriggerEvent.SegmentLost, SL.Seq(
                SL.Apply(Self, Shades, SL.Amount),
                SL.Add(Self, DiedSince, SL.Amount))),
            // His turn ends: what he lost this turn becomes last turn's, the turn's counts start again.
            On(TriggerEvent.TurnEnded, TE.Seq(
                TE.Set(Self, LostLastTurn, TE.Counter(Self, LostThisTurn)),
                TE.Set(Self, LostThisTurn, 0),
                TE.Set(Self, DiedSince, 0),
                TE.Set(Self, MyTurn, 0),
                TE.Remove(Self, Thirst),
                TE.Remove(Self, TasteFirst),
                TE.Remove(Self, MixedWithBlood),
                TE.Remove(Self, DigTheCanals))),
        ],
        passives:
        [
            new PassiveModifierData(PassiveModifierPipeline.TurnStartDraw, PassiveModifierOperation.AddFlat, BaseDraw,
                Priority: 0, RestrictDamageKind: null, SegmentMagnitude: SegmentMagnitude.SegmentDraw),
            new PassiveModifierData(PassiveModifierPipeline.TurnStartDraw, PassiveModifierOperation.ClampMin, MinimumDraw,
                Priority: 1, RestrictDamageKind: null),
        ],
        tags: [StandardCombatIds.HealthSegmentsTag.value]);

    private static StatusData Limit(string id, int perHit) => Status(id, "Bat limit", StatusPolarity.Buff,
        perHit == 1 ? "A hit kills at most one of your bats." : $"A hit kills at most {perHit} of your bats.",
        passives: [SegmentLimit(perHit)]);

    private static StatusData ExtraBat(string id, string name, string text) =>
        Status(id, name, StatusPolarity.Buff, text, tags: [StandardCombatIds.HealthSegmentsTag.value]);

    // Take Wing's protection: every blow and tick held to nothing until his next turn's opening hand.
    private static StatusData OnTheWingStatus() => Status(OnTheWing, "On the Wing", StatusPolarity.Buff,
        "Until your next turn, enemies can't make you lose HP.",
        triggers:
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(CD.Remove(Self, OnTheWing)),
                nameof(TriggerEvent.CardsDrawn)),
        ],
        passives:
        [
            new PassiveModifierData(PassiveModifierPipeline.HealthLoss, PassiveModifierOperation.ClampMax, 0,
                RestrictDamageKind: null),
        ]);

    private static StatusData Marker(string id, string name, string text, StatusPolarity polarity = StatusPolarity.Buff) =>
        Status(id, name, polarity, text);

    // The words his cards use, explained where the pointer is on them (Godot's Glossary reads every status's name and
    // description). Never worn by anybody.
    public static readonly IReadOnlyList<(string Id, string Name, string Text)> Terms =
    [
        ("we_term_feed", "Feed",
            "Heal that much. On an attack, only if an enemy lost HP to it. Healing past your max HP becomes Surplus."),
        ("we_term_surplus", "Surplus",
            "Feed past your max HP, kept for the fight (at most 20). It pays for Take Wing; what is left when the fight " +
            "ends becomes Reclaimed Blood."),
        ("we_term_front_bat", "front bat",
            "Your hurt bat: hits take from it first, healing fills it first."),
        ("we_term_missing_bat", "missing bat",
            "A dead bat. Healing brings it back."),
        ("we_term_aspect", "Aspect",
            "A lasting change: at 8, 20 and 35 Reclaimed Blood you take the next one, right after the fight."),
    ];

    public static IReadOnlyList<StatusData> All() =>
    [
        BatsStatus(),
        Limit(BatLimit, 1),
        Limit(BatLimitTwo, 2),
        ExtraBat(HiveBat, "Hive of Night", "One more bat for this fight."),
        .. Terms.Select(t => Status(t.Id, t.Name, StatusPolarity.Neutral, t.Text)),
        Marker(Shades, "Shades", "One for each bat of yours that died this fight. Some cards count or spend them."),
        OnTheWingStatus(),
        Marker(Thirst, "Thirst", "This turn, your Feed heals 1 more for each."),
        .. WithUntilNextDeed(Marker(TasteFirst, "Taste First", "Your next attack this turn Feeds 1 more for each."), TasteFirst),
        .. WithUntilNextDeed(Marker(MixedWithBlood, "Mixed with Blood", "Your next attack this turn deals double damage."),
            MixedWithBlood),
        DigTheCanalsStatus(),
        NextTurnDrawStatus(),
        OneCloudStatus(),
    ];

    private static StatusData OneCloudStatus() => Status(OneCloudWaiting, "One Cloud", StatusPolarity.Buff,
        "Until your next turn, the first time a bat dies, you Take Wing for free.",
        triggers:
        [
            On(TriggerEvent.SegmentLost, SL.If(SL.Not(SL.AtLeast(SL.Counter(Self, MyTurn), 1)), SL.Seq(
                SL.Apply(Self, OnTheWing, 1),
                SL.Remove(Self, OneCloudWaiting)))),
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(CD.Remove(Self, OneCloudWaiting)),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // Each card costs 1 less while it stands; every card played spends a stack.
    private static StatusData DigTheCanalsStatus() => Status(DigTheCanals, "Dig the Canals", StatusPolarity.Buff,
        "Your next cards this turn cost 1 less, one card for each.",
        triggers: [On(TriggerEvent.CardPlayed, N<CardPlayedTriggeredEffectContext>.Adjust(Self, DigTheCanals,
            N<CardPlayedTriggeredEffectContext>.C(-1)))],
        passives:
        [
            new PassiveModifierData(PassiveModifierPipeline.CardCost, PassiveModifierOperation.AddFlat, -1, RestrictDamageKind: null),
        ]);

    // At his next turn's opening hand, the cards are drawn and the status goes.
    private static StatusData NextTurnDrawStatus() => Status(NextTurnDraw, "Hang Together", StatusPolarity.Buff,
        "Next turn, draw 1 card for each.",
        triggers:
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(CD.Seq(
                new DrawCardsNode<CardsDrawnTriggeredEffectContext>(Self, CD.Stacks(Self, NextTurnDraw)),
                CD.Remove(Self, NextTurnDraw))),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // Taste First and Mixed with Blood wait for the next Deed and are spent when it has resolved.
    private static IEnumerable<StatusData> WithUntilNextDeed(StatusData status, string id) =>
        [status with { Triggers = [.. status.Triggers, .. UntilNextDeedResolves(id)] }];

    // ── Take Wing (§2.6): an action beside the hand ──────────────────────────────────────────────────────────

    public const string TakeWingId = "we_take_wing";

    // The price: 10, 10 more for every time already this fight (Great Wings: always 10); Owl Feather 5 less, Blood
    // Ledger 5 more, Glutton's Bowl 10 more; never below 0. Read from his own seat (the card's or rule's source).
    internal static ICombatExpression<T, int> WingPriceOf<T>() where T : class
    {
        ICombatExpression<T, int> K(int v) => new ConstantExpression<T>(v);
        ICombatExpression<T, int> S(string status) => new CombatantStatusStacksExpression<T>(Self, new StatusDefinitionId(status));
        var rising = new MultiplyExpression<T>(
            new MultiplyExpression<T>(new CombatantCounterExpression<T>(Self, new CounterId(WingsTaken)), K(WingPrice)),
            new SubtractExpression<T>(K(1), new MinExpression<T>(K(1), S(WeRelics.GreatWings))));
        return new MaxExpression<T>(K(0), new AddExpression<T>(new AddExpression<T>(K(WingPrice), rising),
            new AddExpression<T>(
                new SubtractExpression<T>(new MultiplyExpression<T>(S(WeRelics.BloodLedger), K(5)),
                    new MultiplyExpression<T>(S(WeRelics.OwlFeather), K(5))),
                new MultiplyExpression<T>(S(WeRelics.GluttonsBowl), K(10)))));
    }

    // The pool's cap from his own seat: 20, Cracked Bowl 10 more.
    internal static ICombatExpression<T, int> SurplusCapOf<T>() where T : class =>
        new AddExpression<T>(new ConstantExpression<T>(SurplusCap), new MultiplyExpression<T>(
            new CombatantStatusStacksExpression<T>(Self, new StatusDefinitionId(WeRelics.CrackedBowl)), new ConstantExpression<T>(10)));

    public static CardData TakeWing() => new()
    {
        Id = TakeWingId,
        NameKey = "Take Wing",
        DescriptionKey = "Pay 10 Surplus (10 more each further time this fight): until your next turn, enemies can't " +
            "make you lose HP.",
        IsAction = true,
        Costs = [],
        PlayCondition = CP.And(
            CP.Not(CP.Wears(Self, OnTheWing)),
            CP.Cmp(CP.Counter(Self, Surplus), ComparisonOperator.GreaterOrEqual, WingPriceOf<CardPlayContext>())),
        Program = new EffectProgram<CardPlayContext>(CP.Seq(
            CP.Set(Self, Surplus, CP.Minus(CP.Counter(Self, Surplus), WingPriceOf<CardPlayContext>())),
            CP.Add(Self, WingsTaken, CP.C(1)),
            CP.Apply(Self, OnTheWing, 1),
            CP.Set(Self, WingPriceShown, WingPriceOf<CardPlayContext>()))),
    };
}
