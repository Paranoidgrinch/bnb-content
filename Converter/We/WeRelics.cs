using RogueDeck.Core.Combat;
using RogueDeck.Run;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Lieutenant.Statuses;
using static BnbContent.Converter.Relics.RelicAuthoring;
using CD = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.CardsDrawnTriggeredEffectContext>;
using SL = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.SegmentMomentTriggeredEffectContext>;

namespace BnbContent.Converter.We;

// Wê's relics (we_master.md §5): three Common, five Uncommon and four Rare in his own pool, six from the shop, every
// shop relic a rule with a price; the three Aspects his Reclaimed Blood brings (§2.8); and the relic he starts with,
// Reclaimed Blood itself, whose run program counts the blood after every fight and grants the Aspects. Each relic's
// rule is a hidden status with the relic's own id, handed out when a fight opens; rules other code reads (Cracked
// Bowl, Owl Feather, Potter's Wheel, Great Wings, Iron Teeth, Funeral Bell, Glutton's Bowl, Blood Ledger, the Winged
// God) are read by their stacks there. Numbers are the canon's BALANCE DRAFT.
public static class WeRelics
{
    public const string NightPerch = "we_relic_night_perch";
    public const string CopperFang = "we_relic_copper_fang";
    public const string BoneWhistle = "we_relic_bone_whistle";
    public const string CrackedBowl = "we_relic_cracked_bowl";
    public const string MourningVeil = "we_relic_mourning_veil";
    public const string RamsHornDrum = "we_relic_rams_horn_drum";
    public const string OwlFeather = "we_relic_owl_feather";
    public const string PottersWheel = "we_relic_potters_wheel";
    public const string HollowBones = "we_relic_hollow_bones";
    public const string GreatWings = "we_relic_great_wings";
    public const string IronTeeth = "we_relic_iron_teeth";
    public const string DeathMask = "we_relic_death_mask";
    public const string BloodLedger = "we_relic_blood_ledger";
    public const string SecondHeart = "we_relic_second_heart";
    public const string ClayMask = "we_relic_clay_mask";
    public const string FuneralBell = "we_relic_funeral_bell";
    public const string GluttonsBowl = "we_relic_gluttons_bowl";
    public const string TabletShard = "we_relic_tablet_shard";

    // The Aspects (§2.8) and the relic that grants them.
    public const string AspectRecalled = "we_aspect_recalled";
    public const string AspectWingedGod = "we_aspect_winged_god";
    public const string AspectWrittenBackIn = "we_aspect_written_back_in";
    public const string ReclaimedBlood = "we_relic_reclaimed_blood";

    // The run's side: Surplus banked as drops (10 = 1 Reclaimed Blood), the Aspect reached, Tablet Shard owned.
    public static readonly RunCounterId BloodDrops = new("we_blood_drops");
    public static readonly RunCounterId AspectReached = new("we_aspect");
    public static readonly RunCounterId ShardsOwned = new("we_tablet_shards");
    // For the run HUD: the drops the next Aspect needs (0 once all three are reached), kept current on every node.
    public static readonly RunCounterId NextAspectAt = new("we_next_aspect");

    public const int DropsPerBlood = 10;
    public static readonly int[] AspectThresholds = [8, 20, 35];
    public const int ShardDiscount = 5;
    public const int BatSize = 14;

    // The starter attacks Copper Fang strengthens.
    public const string StarterAttackTag = "we_starter_attack";

    private static ICombatantTargetSelector Self => CombatantTargetSelectors.Source;
    private static ICombatantTargetSelector It => CombatantTargetSelectors.IterationTarget;
    private static ICombatantTargetSelector Enemies => CombatantTargetSelectors.AllEnemiesOfSource;

    private static BnbRelic Own(string id, string name, Rarity rarity, string text, StatusData rule,
        IReadOnlyList<IRunEffectRequest>? pickup = null) =>
        Normal(id, name, rarity, text, eligibility: Eligibility.We, pickup: pickup, combatRule: rule);

    private static BnbRelic Shelf(string id, string name, string text, StatusData rule,
        IReadOnlyList<IRunEffectRequest>? pickup = null, IReadOnlyList<ITriggeredRunEffectDefinition>? runPrograms = null) =>
        Shop(id, name, text, eligibility: Eligibility.We, pickup: pickup, runPrograms: runPrograms, combatRule: rule);

    private static StatusData Plain(string id, string name, string text, IReadOnlyList<PassiveModifierData>? passives = null,
        IReadOnlyList<string>? tags = null) =>
        Rule(id, name, text, [], passives, tags);

    private static StatusData Rules(string id, string name, string text, params StatusTriggerData[] triggers) =>
        Rule(id, name, text, triggers);

    // "Whenever a bat dies": once for every bat that died.
    private static StatusTriggerData OnBatDies(Func<IEffectNode<SegmentMomentTriggeredEffectContext>> perBat) =>
        On(TriggerEvent.SegmentLost, new RepeatEffectNode<SegmentMomentTriggeredEffectContext>(SL.Amount, perBat()));

    // On the first turn's opening hand (a relic's rule arrives after the first turn has started).
    private static StatusTriggerData AtFightStart(IEffectNode<CardsDrawnTriggeredEffectContext> body) =>
        Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(CD.If(CD.Is(CD.Round, 1), body)), nameof(TriggerEvent.CardsDrawn));

    // Death-Mask: an enemy's blow leaves him one bat — he Takes Wing at once if the pool can pay.
    private static IEffectNode<SegmentMomentTriggeredEffectContext> TakeWingIfYouCan()
    {
        var price = WeKeywords.WingPriceOf<SegmentMomentTriggeredEffectContext>();
        var surplus = SL.Counter(Self, WeKeywords.Surplus);
        return SL.If(
            SL.And(SL.And(SL.Not(SL.AtLeast(SL.Counter(Self, WeKeywords.MyTurn), 1)), SL.Not(SL.Wears(Self, WeKeywords.OnTheWing))),
                SL.And(SL.Is(new SegmentsValueExpression<SegmentMomentTriggeredEffectContext>(SegmentField.Living), 1),
                    SL.Cmp(surplus, ComparisonOperator.GreaterOrEqual, price))),
            SL.Seq(
                SL.Set(Self, WeKeywords.Surplus, SL.Minus(surplus, price)),
                SL.Add(Self, WeKeywords.WingsTaken, SL.C(1)),
                SL.Apply(Self, WeKeywords.OnTheWing, 1),
                SL.Set(Self, WeKeywords.WingPriceShown, WeKeywords.WingPriceOf<SegmentMomentTriggeredEffectContext>())));
    }

    // Second Heart and Clay Mask change the one-bat limit when the fight opens.
    private static IEffectNode<CardsDrawnTriggeredEffectContext> SwapLimit(string? to) => CD.Seq(
        CD.Remove(Self, WeKeywords.BatLimit),
        to is null ? CD.Nothing : CD.Apply(Self, to, 1));

    public static IReadOnlyList<BnbRelic> All() =>
    [
        // ── Common ──
        Own(NightPerch, "Night Perch", Rarity.Common, "Whenever a bat dies, gain 5 Block.",
            Rules(NightPerch, "Night Perch", "Whenever a bat dies, gain 5 Block.",
                OnBatDies(() => SL.Block(Self, 5)))),
        Own(CopperFang, "Copper Fang", Rarity.Common, "Bite and Swarm Out deal 3 more damage.",
            Plain(CopperFang, "Copper Fang", "Bite and Swarm Out deal 3 more damage.",
            [
                new PassiveModifierData(PassiveModifierPipeline.DamageDealt, PassiveModifierOperation.AddFlat, 3,
                    RestrictSourceCardTag: StarterAttackTag, OncePerAction: true),
            ])),
        Own(BoneWhistle, "Bone Whistle", Rarity.Common, "At the start of your turn, if no bat is missing, gain 3 Block.",
            Rules(BoneWhistle, "Bone Whistle", "At the start of your turn, if no bat is missing, gain 3 Block.",
                Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(CD.If(
                        CD.Is(new SegmentsValueExpression<CardsDrawnTriggeredEffectContext>(SegmentField.Missing), 0),
                        CD.Block(Self, 3))),
                    nameof(TriggerEvent.CardsDrawn)))),

        // ── Uncommon ──
        Own(CrackedBowl, "Cracked Bowl", Rarity.Uncommon, "Surplus holds 30 instead of 20.",
            Plain(CrackedBowl, "Cracked Bowl", "Surplus holds 30 instead of 20.")),
        Own(MourningVeil, "Mourning Veil", Rarity.Uncommon, "Whenever a bat dies, gain 1 more Shade.",
            Rules(MourningVeil, "Mourning Veil", "Whenever a bat dies, gain 1 more Shade.",
                OnBatDies(() => SL.Apply(Self, WeKeywords.Shades, 1)))),
        Own(RamsHornDrum, "Ram's-Horn Drum", Rarity.Uncommon, "Whenever a bat comes back, draw 1 card.",
            Rules(RamsHornDrum, "Ram's-Horn Drum", "Whenever a bat comes back, draw 1 card.",
                On(TriggerEvent.SegmentRestored, new RepeatEffectNode<SegmentMomentTriggeredEffectContext>(SL.Amount,
                    SL.Draw(Self, 1))))),
        Own(OwlFeather, "Owl Feather", Rarity.Uncommon, "Taking Wing costs 5 less.",
            Plain(OwlFeather, "Owl Feather", "Taking Wing costs 5 less.")),
        Own(PottersWheel, "Potter's Wheel", Rarity.Uncommon, "Cards that make you lose HP make you lose 1 less.",
            Plain(PottersWheel, "Potter's Wheel", "Cards that make you lose HP make you lose 1 less.")),

        // ── Rare: each bends a core rule ──
        Own(HollowBones, "Hollow Bones", Rarity.Rare,
            "You have 1 more bat. Your max HP doesn't change, so every bat is smaller.",
            Plain(HollowBones, "Hollow Bones", "You have 1 more bat. Your max HP doesn't change, so every bat is smaller.",
                tags: [StandardCombatIds.HealthSegmentsTag.value])),
        Own(GreatWings, "Great Wings", Rarity.Rare, "Taking Wing always costs 10.",
            Plain(GreatWings, "Great Wings", "Taking Wing always costs 10.")),
        Own(IronTeeth, "Iron Teeth", Rarity.Rare, "Your Feed works even when the attack is blocked.",
            Plain(IronTeeth, "Iron Teeth", "Your Feed works even when the attack is blocked.")),
        Own(DeathMask, "Death-Mask", Rarity.Rare,
            "When an enemy leaves you with one bat, you Take Wing at once if you can pay.",
            Rules(DeathMask, "Death-Mask", "When an enemy leaves you with one bat, you Take Wing at once if you can pay.",
                On(TriggerEvent.SegmentLost, TakeWingIfYouCan()))),

        // ── Shop: rules with a price ──
        Shelf(BloodLedger, "Blood Ledger",
            "When you win a fight with no HP lost, gain 1 Reclaimed Blood. Taking Wing costs 5 more.",
            Plain(BloodLedger, "Blood Ledger", "Taking Wing costs 5 more."),
            runPrograms:
            [
                RunPrograms.When<CombatResolvedRunEvent>(
                    RunExpr.And(new EventBoolValueExpression(RunEventFields.CombatVictory),
                        RunExpr.Equal(new EventIntValueExpression(RunEventFields.CombatDamageTaken), RunExpr.Const(0))),
                    RunEffectTemplates.Literal(new IncrementCounterRunEffect(BloodDrops, DropsPerBlood))),
            ]),
        Shelf(SecondHeart, "Second Heart", "You draw 1 more card each turn. A hit can kill two bats.",
            Rule(SecondHeart, "Second Heart", "You draw 1 more card each turn. A hit can kill two bats.",
                [AtFightStart(SwapLimit(WeKeywords.BatLimitTwo))],
                [new PassiveModifierData(PassiveModifierPipeline.TurnStartDraw, PassiveModifierOperation.AddFlat, 1,
                    RestrictDamageKind: null)])),
        Shelf(ClayMask, "Clay Mask", "You have 1 more bat. Hits can kill any number of bats.",
            Rule(ClayMask, "Clay Mask", "You have 1 more bat. Hits can kill any number of bats.",
                [AtFightStart(SwapLimit(null))], tags: [StandardCombatIds.HealthSegmentsTag.value]),
            pickup: [new ChangeMaxHealthRunEffect(BatSize), new HealRunEffect(BatSize)]),
        Shelf(FuneralBell, "Funeral Bell", "Whenever a bat dies, deal 6 damage to ALL enemies. Your Feed heals 1 less.",
            Rules(FuneralBell, "Funeral Bell", "Whenever a bat dies, deal 6 damage to ALL enemies. Your Feed heals 1 less.",
                OnBatDies(() => SL.Each(Enemies, SL.Hit(It, SL.C(6)))))),
        Shelf(GluttonsBowl, "Glutton's Bowl", "Your Feed heals 2 more. Taking Wing costs 10 more.",
            Plain(GluttonsBowl, "Glutton's Bowl", "Your Feed heals 2 more. Taking Wing costs 10 more.")),
        Shelf(TabletShard, "Tablet Shard",
            "Each Aspect needs 5 less Reclaimed Blood. Each fight starts with your front bat dead.",
            Rules(TabletShard, "Tablet Shard", "Each fight starts with your front bat dead.",
                AtFightStart(CD.If(CD.AtLeast(new SegmentsValueExpression<CardsDrawnTriggeredEffectContext>(SegmentField.Living), 2),
                    new DealDamageNode<CardsDrawnTriggeredEffectContext>(Self,
                        new SegmentsValueExpression<CardsDrawnTriggeredEffectContext>(SegmentField.FrontHealth),
                        ignoresBlock: true, kind: DamageKind.Cost)))),
            pickup: [new IncrementCounterRunEffect(ShardsOwned, 1)]),

        .. Aspects(),
    ];

    // ── the Aspects and the blood that brings them (§2.7–§2.8) ───────────────────────────────────────────────

    private static BnbRelic Aspect(string id, string name, string text, StatusData rule) =>
        new(id, name, text, Pool.Event, Rarity.Event, Eligibility.We, CombatRule: rule, Source: "Reclaimed Blood");

    private static IEnumerable<BnbRelic> Aspects() =>
    [
        Aspect(AspectRecalled, "Recalled", "Aspect. You have 1 more bat.",
            Plain(AspectRecalled, "Recalled", "Aspect. You have 1 more bat.",
                tags: [StandardCombatIds.HealthSegmentsTag.value])),
        Aspect(AspectWingedGod, "Winged God", "Aspect. Your Feed heals 1 more.",
            Plain(AspectWingedGod, "Winged God", "Aspect. Your Feed heals 1 more.")),
        Aspect(AspectWrittenBackIn, "Written Back In", "Aspect. You have 1 more bat.",
            Plain(AspectWrittenBackIn, "Written Back In", "Aspect. You have 1 more bat.",
                tags: [StandardCombatIds.HealthSegmentsTag.value])),
        new(ReclaimedBlood, "Reclaimed Blood",
            "Surplus left at the end of a fight becomes Reclaimed Blood (10 Surplus each). At 8, 20 and 35 you take a new Aspect.",
            Pool.Event, Rarity.Event, Eligibility.We, RunPrograms: [BloodProgram(), NextAspectProgram()], Source: "Wê"),
    ];

    // After every fight: the Surplus left is banked; each Aspect whose threshold is passed comes, in order. A new bat
    // arrives full: one bat's worth of max HP, healed.
    private static IRunExpression<int> Threshold(int blood) =>
        RunExpr.Multiply(RunExpr.Const(DropsPerBlood),
            RunExpr.Max(RunExpr.Const(0), RunExpr.Subtract(RunExpr.Const(blood),
                RunExpr.Multiply(RunExpr.Counter(ShardsOwned), RunExpr.Const(ShardDiscount)))));

    // The next Aspect's threshold in drops: 1 for the Aspect reached k, 0 otherwise (max(0, 1 − |reached − k|)),
    // times that threshold, summed. Written as a change so the counter lands on the value, and computed when it
    // drains (after the fight's drops and Aspects), not when the event is heard.
    private static IRunEffectTemplate SetNextAspectAt()
    {
        IRunExpression<int> Stage(int k) => RunExpr.Multiply(
            RunExpr.Max(RunExpr.Const(0), RunExpr.Subtract(RunExpr.Const(1),
                RunExpr.Abs(RunExpr.Subtract(RunExpr.Counter(AspectReached), RunExpr.Const(k))))),
            Threshold(AspectThresholds[k]));
        return RunEffectTemplates.Literal(new ComputedCounterRunEffect(NextAspectAt,
            RunExpr.Subtract(RunExpr.Add(Stage(0), RunExpr.Add(Stage(1), Stage(2))), RunExpr.Counter(NextAspectAt))));
    }

    private static ITriggeredRunEffectDefinition NextAspectProgram() =>
        RunPrograms.On<NodeEnteredRunEvent>(SetNextAspectAt());

    private static ITriggeredRunEffectDefinition BloodProgram()
    {
        IRunEffectTemplate Step(int reached, int blood, string aspect, bool bat) =>
            RunEffectTemplates.Literal(new ConditionalRunEffect(
                RunExpr.And(RunExpr.Equal(RunExpr.Counter(AspectReached), RunExpr.Const(reached)),
                    RunExpr.GreaterOrEqual(RunExpr.Counter(BloodDrops), Threshold(blood))),
                [
                    new AddRelicByIdRunEffect(new RelicId(aspect)),
                    .. (IRunEffectRequest[])(bat ? [new ChangeMaxHealthRunEffect(BatSize), new HealRunEffect(BatSize)] : []),
                    new SetCounterRunEffect(AspectReached, reached + 1),
                ],
                []));

        return RunPrograms.On<CombatResolvedRunEvent>(
            RunEffectTemplates.ChangeCounter(BloodDrops, RunEventValues.CombatCounter(WeKeywords.Surplus)),
            Step(0, AspectThresholds[0], AspectRecalled, bat: true),
            Step(1, AspectThresholds[1], AspectWingedGod, bat: false),
            Step(2, AspectThresholds[2], AspectWrittenBackIn, bat: true),
            SetNextAspectAt());
    }

    public static IReadOnlyList<StatusData> Statuses() => [.. All().Where(r => r.CombatRule is not null).Select(r => r.CombatRule!)];
}
