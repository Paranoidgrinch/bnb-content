using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Lieutenant.Statuses;
using BM = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.BroomMomentTriggeredEffectContext>;
using TE = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.TurnEndedTriggeredEffectContext>;
using TS = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.TurnStartedTriggeredEffectContext>;

namespace BnbContent.Converter.Zauberlehrling;

// The Sorcerer's Apprentice's own words (zauberlehrling_master.md §2): the line of brooms he fights with, the two
// enemy statuses that belong to it, and the statuses his Rites leave on him. The brooms, their buckets, the Puddles and
// the Overflow are the engine's (RogueDeck.Core BroomRules); what is written here is who carries a line, every number
// it works with, how his Rites and relics bend it (BroomRules.Bends), and what they do when the line moves. Numbers are
// the canon's BALANCE DRAFT.
public static class ZlKeywords
{
    // His standing status, worn every fight: whoever wears it fights with a line of brooms.
    public const string Brooms = "zl_brooms";
    public const string Sweepings = "zl_sweepings";
    public const string Doused = "zl_doused";

    // ── the statuses his Rites leave on him (zauberlehrling_master.md §3.3–3.4) ─────────────────────────────

    public const string FreshBristles = "zl_fresh_bristles";
    public const string FasterAndFaster = "zl_faster_and_faster";
    public const string HoopsAndStaves = "zl_hoops_and_staves";
    public const string HoopsAndStavesPlus = "zl_hoops_and_staves_plus";
    public const string LetItRise = "zl_let_it_rise";
    public const string DrySocks = "zl_dry_socks";
    public const string DustpanAndBrush = "zl_dustpan_and_brush";
    public const string TheyKeepComing = "zl_they_keep_coming";
    public const string TheyKeepComingPlus = "zl_they_keep_coming_plus";
    public const string MarchingInStep = "zl_marching_in_step";
    public const string MarchingInStepPlus = "zl_marching_in_step_plus";
    public const string SleeplessBrooms = "zl_sleepless_brooms";
    public const string WaterButt = "zl_water_butt";
    public const string BroomsAndBuckets = "zl_brooms_and_buckets";
    public const string CopperBottoms = "zl_copper_bottoms";
    public const string Deluge = "zl_deluge";
    public const string RisingDamp = "zl_rising_damp";
    public const string RisingDampPlus = "zl_rising_damp_plus";
    public const string WetterAndWetter = "zl_wetter_and_wetter";
    public const string WetterAndWetterPlus = "zl_wetter_and_wetter_plus";
    public const string SpringCleaning = "zl_spring_cleaning";
    public const string HeapUponHeap = "zl_heap_upon_heap";

    // How his Rites bend the line's rules (the relics' bends are ZlRelics.Bends). A bend counts its status's stacks.
    private static IEnumerable<BroomBend> RiteBends =>
    [
        Bend(FreshBristles, BroomBendKind.AnimateMomentum),
        Bend(FreshBristles, BroomBendKind.SplitMomentum),
        Bend(FasterAndFaster, BroomBendKind.SweepMomentum),
        Bend(HoopsAndStaves, BroomBendKind.BucketsEmpty),
        Bend(HoopsAndStavesPlus, BroomBendKind.BucketsEmpty),
        Bend(HoopsAndStavesPlus, BroomBendKind.BucketWater, 2),
        Bend(SleeplessBrooms, BroomBendKind.AllRestless),
        Bend(BroomsAndBuckets, BroomBendKind.BucketsSweep),
        Bend(CopperBottoms, BroomBendKind.BlockIntoEveryBucket),
        Bend(Deluge, BroomBendKind.OverflowEnemyFactor),
        Bend(HeapUponHeap, BroomBendKind.SweepOutFactor),
    ];

    public static BroomBend Bend(string status, BroomBendKind kind, int perStack = 1) =>
        new(new StatusDefinitionId(status), kind, perStack);

    public static BroomRules Rules => new()
    {
        Bearer = new StatusDefinitionId(Brooms),
        OldBroomMomentum = 3,
        NewBroomMomentum = 2,
        MaxBrooms = 5,
        SweepMomentum = 1,
        SweepPuddles = 1,
        OverflowAt = 10,
        OverflowDamage = 10,
        OldBroomReturnMomentum = 1,
        Doused = new StatusDefinitionId(Doused),
        Sweepings = new StatusDefinitionId(Sweepings),
        Bends = [.. RiteBends, .. ZlRelics.Bends],
    };

    // ── the moves a rule makes, in a trigger's own context ──────────────────────────────────────────────────

    public static IEffectNode<T> Move<T>(BroomMove move, ICombatExpression<T, int>? amount = null, int times = 1)
        where T : class => new BroomNode<T>(move, amount, times);

    private static ICombatExpression<T, int> Own<T>(string status) where T : class =>
        new CombatantStatusStacksExpression<T>(CombatantTargetSelectors.Source, new StatusDefinitionId(status));

    // "Deal that much damage to a random enemy" / "to ALL enemies", heard on a broom moment (its amount).
    public static IEffectNode<BroomMomentTriggeredEffectContext> AmountToRandomEnemy() =>
        new RandomTargetSelectionNode<BroomMomentTriggeredEffectContext>(
            CombatantTargetSelectors.AllEnemiesOfSource, BM.C(1),
            BM.Hit(CombatantTargetSelectors.IterationTarget, BM.Amount));

    private static IEffectNode<BroomMomentTriggeredEffectContext> AmountToAllEnemies() =>
        BM.Hit(CombatantTargetSelectors.AllEnemiesOfSource, BM.Amount);

    // The rite's effect once for each of its stacks (a second copy played adds a stack).
    private static IEffectNode<BroomMomentTriggeredEffectContext> PerStack(string rite, IEffectNode<BroomMomentTriggeredEffectContext> once) =>
        new RepeatEffectNode<BroomMomentTriggeredEffectContext>(Own<BroomMomentTriggeredEffectContext>(rite), once);

    private static StatusData Rite(string id, string name, string description,
        IReadOnlyList<StatusTriggerData>? triggers = null, IReadOnlyList<string>? tags = null) =>
        Status(id, name, StatusPolarity.Buff, description, triggers: triggers, tags: tags);

    private static IReadOnlyList<StatusData> RiteStatuses() =>
    [
        Rite(FreshBristles, "Fresh Bristles", "Brooms you animate or split start with this much more Momentum."),
        Rite(FasterAndFaster, "Faster and Faster", "Your brooms gain this much more Momentum when they sweep."),
        Rite(HoopsAndStaves, "Hoops and Staves", "A bucket that would break empties instead. Its broom stays."),
        Rite(HoopsAndStavesPlus, "Hoops and Staves+",
            "A bucket that would break empties instead. Its broom stays. New buckets hold 2 more."),
        Rite(LetItRise, "Let It Rise", "When the Overflow comes, every broom gains this much Momentum.",
            [On(TriggerEvent.Overflow, Move<BroomMomentTriggeredEffectContext>(BroomMove.MomentumEvery, Own<BroomMomentTriggeredEffectContext>(LetItRise)))]),
        Rite(DrySocks, "Dry Socks", "After each Overflow, heal this much HP.",
            [On(TriggerEvent.Overflow, new HealNode<BroomMomentTriggeredEffectContext>(BM.Self, Own<BroomMomentTriggeredEffectContext>(DrySocks)))]),
        Rite(DustpanAndBrush, "Dustpan and Brush", "Whenever a broom strikes, apply this much Sweepings to the enemy it struck.",
            [On(TriggerEvent.BroomStruck, BM.Apply(BM.Event, Sweepings, Own<BroomMomentTriggeredEffectContext>(DustpanAndBrush)))]),
        Rite(TheyKeepComing, "They Keep Coming", "At the start of your turn, animate a broom for each stack.",
            [On(TriggerEvent.TurnStarted, new RepeatEffectNode<TurnStartedTriggeredEffectContext>(
                Own<TurnStartedTriggeredEffectContext>(TheyKeepComing), Move<TurnStartedTriggeredEffectContext>(BroomMove.Animate)))]),
        Rite(TheyKeepComingPlus, "They Keep Coming+",
            "At the start of your turn, animate a broom with 2 more Momentum for each stack.",
            [On(TriggerEvent.TurnStarted, new RepeatEffectNode<TurnStartedTriggeredEffectContext>(
                Own<TurnStartedTriggeredEffectContext>(TheyKeepComingPlus), Move(BroomMove.Animate, TS.C(2))))]),
        // A rite played twice works twice (audit 2026-12-03): every trigger counts its own stacks.
        Rite(MarchingInStep, "Marching in Step", "Whenever you animate a broom, every broom strikes, once for each stack.",
            [On(TriggerEvent.BroomAnimated, PerStack(MarchingInStep, Move<BroomMomentTriggeredEffectContext>(BroomMove.StrikeEvery)))]),
        Rite(MarchingInStepPlus, "Marching in Step+", "Whenever you animate a broom, every broom strikes +2, once for each stack.",
            [On(TriggerEvent.BroomAnimated, PerStack(MarchingInStepPlus, Move(BroomMove.StrikeEvery, BM.C(2))))]),
        Rite(SleeplessBrooms, "Sleepless Brooms", "Every broom is Restless."),
        Rite(WaterButt, "Water Butt", "Your buckets don't tip out at the start of your turn.",
            tags: [StandardCombatIds.RetainBlockTag.value]),
        Rite(BroomsAndBuckets, "Brooms and Buckets", "Buckets sweep too."),
        Rite(CopperBottoms, "Copper Bottoms", "Block you gain goes into every bucket, not just the front one."),
        Rite(Deluge, "Deluge", "The Overflow deals double damage to enemies."),
        Rite(RisingDamp, "Rising Damp", "At the start of your turn, gain 1 Energy and add 2 Puddles.",
            [On(TriggerEvent.TurnStarted, TS.Seq(HeldEnergy.Hold<TurnStartedTriggeredEffectContext>(Own<TurnStartedTriggeredEffectContext>(RisingDamp)),
                Move(BroomMove.Puddles, TS.Times(Own<TurnStartedTriggeredEffectContext>(RisingDamp), 2))))]),
        Rite(RisingDampPlus, "Rising Damp+", "At the start of your turn, gain 1 Energy and add 1 Puddle.",
            [On(TriggerEvent.TurnStarted, TS.Seq(HeldEnergy.Hold<TurnStartedTriggeredEffectContext>(Own<TurnStartedTriggeredEffectContext>(RisingDampPlus)),
                Move(BroomMove.Puddles, Own<TurnStartedTriggeredEffectContext>(RisingDampPlus))))]),
        Rite(WetterAndWetter, "Wetter and Wetter",
            "Whenever you add Puddles, deal that much damage to a random enemy, once for each stack.",
            [On(TriggerEvent.PuddlesAdded, PerStack(WetterAndWetter, AmountToRandomEnemy()))]),
        Rite(WetterAndWetterPlus, "Wetter and Wetter+",
            "Whenever you add Puddles, deal that much damage to ALL enemies, once for each stack.",
            [On(TriggerEvent.PuddlesAdded, PerStack(WetterAndWetterPlus, AmountToAllEnemies()))]),
        Rite(SpringCleaning, "Spring Cleaning", "At the end of your turn, ALL enemies gain 1 Sweepings per broom, for each stack.",
            [On(TriggerEvent.TurnEnded, TE.Apply(CombatantTargetSelectors.AllEnemiesOfSource, Sweepings,
                new MultiplyExpression<TurnEndedTriggeredEffectContext>(
                    new BroomValueExpression<TurnEndedTriggeredEffectContext>(BroomField.Brooms),
                    Own<TurnEndedTriggeredEffectContext>(SpringCleaning))))]),
        Rite(HeapUponHeap, "Heap Upon Heap", "Enemies are swept out at twice their Sweepings."),
    ];

    public static IReadOnlyList<StatusData> All() =>
    [
        Status(Brooms, "Brooms", StatusPolarity.Neutral,
            "Your brooms do the work. At the end of your turn every broom sweeps: it strikes the front enemy for its " +
            "Momentum, adds 1 Puddle and gains 1 Momentum. Block you gain goes into buckets in front of you; at 10 " +
            "Puddles the Overflow deals 10 damage to everyone, you included."),
        Status(Sweepings, "Sweepings", StatusPolarity.Debuff,
            "When this enemy's HP is at or below its Sweepings, it is swept out. Never decays."),
        Status(Doused, "Doused", StatusPolarity.Debuff,
            "The next Overflow deals this enemy double damage."),
        .. RiteStatuses(),
        // The words his cards use, explained where the pointer is on them (Godot's Glossary reads every status's
        // name and description). Never worn by anybody: the brooms keep these numbers themselves.
        .. Terms.Select(t => Status(t.Id, t.Name, StatusPolarity.Neutral, t.Text)),
    ];

    public static readonly IReadOnlyList<(string Id, string Name, string Text)> Terms =
    [
        ("zl_term_momentum", "Momentum",
            "The number on a broom: what it strikes for, and what it brings as water when it becomes a bucket."),
        ("zl_term_strike", "Strike",
            "Your front broom hits for its Momentum. Strike +3 hits for 3 more."),
        ("zl_term_front_broom", "Front broom",
            "The first broom in your line, bucket or not."),
        ("zl_term_animate", "Animate",
            "A new broom joins the back of your line with 2 Momentum. You can have 5."),
        ("zl_term_strongest_broom", "Strongest broom",
            "Your broom with the most Momentum (the first of equals)."),
        ("zl_term_split", "Split",
            "Your front broom becomes two; the new one stands right behind it, with its statuses. Not with 5 brooms."),
        ("zl_term_sweep", "Sweep",
            "What every broom does at the end of your turn: strike the front enemy, add 1 Puddle, gain 1 Momentum."),
        ("zl_term_bucket", "Bucket",
            "A broom standing still. It holds your Block as water, does not sweep, and breaks when hit for more than " +
            "it holds. Buckets tip out at the start of your turn."),
        ("zl_term_tip_out", "Tip out",
            "A bucket empties its water and stands up as a broom again."),
        ("zl_term_puddles", "Puddles",
            "Every sweep adds 1. At 10 the Overflow comes."),
        ("zl_term_overflow", "Overflow",
            "10 damage to every enemy and to you, past Block. Then the Puddles go back to 0."),
        ("zl_term_swept_out", "Swept out",
            "An enemy whose HP is at or below its Sweepings is gone at once."),
        ("zl_term_soaked", "Soaked",
            "This broom's next strike deals double."),
        ("zl_term_restless", "Restless",
            "This broom also sweeps at the start of your turn."),
    ];
}
