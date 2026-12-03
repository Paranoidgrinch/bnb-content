using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Lieutenant.Statuses;
using static BnbContent.Converter.Relics.RelicAuthoring;
using BM = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.BroomMomentTriggeredEffectContext>;
using CD = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.CardsDrawnTriggeredEffectContext>;

namespace BnbContent.Converter.Zauberlehrling;

// The Sorcerer's Apprentice's relics (zauberlehrling_master.md §4): three Common, five Uncommon and four Rare in his
// own pool, six from the shop. Every one bends a rule of the line of brooms; nothing cancels the Overflow (user,
// 2026-12-02). Offered to him alone (Eligibility.Apprentice: he holds the shelved Apprentice's id, and his roster's
// Exclusive). Each relic's rule is a hidden status with the relic's own id, handed out when a fight opens; the bends
// the engine reads off those statuses are listed in Bends. Numbers are the canon's BALANCE DRAFT.
public static class ZlRelics
{
    public const string BentBristles = "zl_relic_bent_bristles";
    public const string CoopersHoop = "zl_relic_coopers_hoop";
    public const string FloorCloth = "zl_relic_floor_cloth";
    public const string SoggyGrimoire = "zl_relic_soggy_grimoire";
    public const string OiledHandles = "zl_relic_oiled_handles";
    public const string BristleComb = "zl_relic_bristle_comb";
    public const string RagBag = "zl_relic_rag_bag";
    public const string DrainGrate = "zl_relic_drain_grate";
    public const string BirchBinding = "zl_relic_masters_birch_binding";
    public const string IronBoundPail = "zl_relic_iron_bound_pail";
    public const string DowsingRod = "zl_relic_dowsing_rod";
    public const string SilverFerrule = "zl_relic_silver_ferrule";
    public const string RainBarrel = "zl_relic_rain_barrel";
    public const string PumpHandle = "zl_relic_pump_handle";
    public const string LeadLinedPail = "zl_relic_lead_lined_pail";
    public const string WashCopper = "zl_relic_wash_copper";
    public const string MastersHourglass = "zl_relic_masters_hourglass";
    public const string LeakyRoof = "zl_relic_leaky_roof";

    // Floor Cloth's two cards, owed to the next draw.
    public const string FloorClothDraw = "zl_floor_cloth_draw";

    // The rules his relics bend, read off their statuses (each relic hands out one stack per fight).
    public static IEnumerable<BroomBend> Bends =>
    [
        ZlKeywords.Bend(BentBristles, BroomBendKind.AnimateMomentum, 2),
        ZlKeywords.Bend(CoopersHoop, BroomBendKind.BucketWater, 3),
        ZlKeywords.Bend(OiledHandles, BroomBendKind.BucketMomentum),
        ZlKeywords.Bend(BristleComb, BroomBendKind.SweepLowestHealth),
        ZlKeywords.Bend(DrainGrate, BroomBendKind.DryTurnDrain, 3),
        ZlKeywords.Bend(BirchBinding, BroomBendKind.OldBroomMomentum, 2),
        ZlKeywords.Bend(BirchBinding, BroomBendKind.OldBroomRestless),
        ZlKeywords.Bend(IronBoundPail, BroomBendKind.BreakStopsHit),
        ZlKeywords.Bend(SilverFerrule, BroomBendKind.FrontStrikesAll),
        ZlKeywords.Bend(RainBarrel, BroomBendKind.OverflowAt, 5),
        ZlKeywords.Bend(RainBarrel, BroomBendKind.OverflowDamage, 5),
        ZlKeywords.Bend(PumpHandle, BroomBendKind.SweepMomentum),
        ZlKeywords.Bend(PumpHandle, BroomBendKind.SweepPuddles),
        ZlKeywords.Bend(LeadLinedPail, BroomBendKind.EmptyAddsPuddles, 3),
        ZlKeywords.Bend(WashCopper, BroomBendKind.StartBrooms, 2),
        ZlKeywords.Bend(WashCopper, BroomBendKind.StartPuddles, 5),
        ZlKeywords.Bend(MastersHourglass, BroomBendKind.NoSweepMomentum),
    ];

    private static StatusData Plain(string id, string name, string description) => Rule(id, name, description, []);

    private static StatusData Rules(string id, string name, string description, params StatusTriggerData[] triggers) =>
        Rule(id, name, description, triggers);

    // Every relic's rule, and Floor Cloth's owed cards.
    public static IReadOnlyList<StatusData> Statuses() =>
    [
        .. All().Select(r => r.CombatRule!),
        Status(FloorClothDraw, "Floor Cloth", StatusPolarity.Buff,
            "Draw this many more cards at the start of your next turn.",
            triggers: [On(TriggerEvent.CardsDrawn, CD.Remove(CD.Self, FloorClothDraw))],
            passives: [new PassiveModifierData(PassiveModifierPipeline.TurnStartDraw, PassiveModifierOperation.AddPerStack, 1)]),
    ];

    private static BnbRelic Own(string id, string name, Rarity rarity, string text, StatusData rule) =>
        Normal(id, name, rarity, text, eligibility: Eligibility.Apprentice, combatRule: rule);

    private static BnbRelic Shelf(string id, string name, string text, StatusData rule) =>
        Shop(id, name, text, eligibility: Eligibility.Apprentice, combatRule: rule);

    public static IReadOnlyList<BnbRelic> All() =>
    [
        // ── Common ────────────────────────────────────────────────────────────────────────────────────────
        Own(BentBristles, "Bent Bristles", Rarity.Common,
            "Brooms you animate start with 2 more Momentum.",
            Plain(BentBristles, "Bent Bristles", "Brooms you animate start with 2 more Momentum.")),
        Own(CoopersHoop, "Cooper's Hoop", Rarity.Common,
            "Every new bucket holds 3 more.",
            Plain(CoopersHoop, "Cooper's Hoop", "Every new bucket holds 3 more.")),
        Own(FloorCloth, "Floor Cloth", Rarity.Common,
            "When the Overflow comes, gain 1 Energy and draw 2 more cards next turn.",
            Rules(FloorCloth, "Floor Cloth", "When the Overflow comes, gain 1 Energy and draw 2 more cards next turn.",
                On(TriggerEvent.Overflow, BM.Seq(
                    HeldEnergy.Hold<BroomMomentTriggeredEffectContext>(1),
                    BM.Apply(BM.Self, FloorClothDraw, 2))))),

        // ── Uncommon ──────────────────────────────────────────────────────────────────────────────────────
        Own(SoggyGrimoire, "Soggy Grimoire", Rarity.Uncommon,
            "After each Overflow, animate a broom.",
            Rules(SoggyGrimoire, "Soggy Grimoire", "After each Overflow, animate a broom.",
                On(TriggerEvent.Overflow, ZlKeywords.Move<BroomMomentTriggeredEffectContext>(BroomMove.Animate)))),
        Own(OiledHandles, "Oiled Handles", Rarity.Uncommon,
            "Buckets gain 1 Momentum at the end of your turn too.",
            Plain(OiledHandles, "Oiled Handles", "Buckets gain 1 Momentum at the end of your turn too.")),
        Own(BristleComb, "Bristle Comb", Rarity.Uncommon,
            "Your brooms sweep the enemy with the lowest HP, not the front one.",
            Plain(BristleComb, "Bristle Comb", "Your brooms sweep the enemy with the lowest HP, not the front one.")),
        Own(RagBag, "Rag Bag", Rarity.Uncommon,
            "When an enemy is swept out, animate a broom.",
            Rules(RagBag, "Rag Bag", "When an enemy is swept out, animate a broom.",
                On(TriggerEvent.SweptOut, ZlKeywords.Move<BroomMomentTriggeredEffectContext>(BroomMove.Animate)))),
        Own(DrainGrate, "Drain Grate", Rarity.Uncommon,
            "At the end of your turn, if no broom swept, remove 3 Puddles.",
            Plain(DrainGrate, "Drain Grate", "At the end of your turn, if no broom swept, remove 3 Puddles.")),

        // ── Rare ──────────────────────────────────────────────────────────────────────────────────────────
        Own(BirchBinding, "Master's Birch Binding", Rarity.Rare,
            "The Old Broom starts each fight Restless, with 2 more Momentum.",
            Plain(BirchBinding, "Master's Birch Binding", "The Old Broom starts each fight Restless, with 2 more Momentum.")),
        Own(IronBoundPail, "Iron-Bound Pail", Rarity.Rare,
            "A bucket that breaks stops the whole hit.",
            Plain(IronBoundPail, "Iron-Bound Pail", "A bucket that breaks stops the whole hit.")),
        Own(DowsingRod, "Dowsing Rod", Rarity.Rare,
            "Whenever you remove Puddles, deal that much damage to a random enemy.",
            Rules(DowsingRod, "Dowsing Rod", "Whenever you remove Puddles, deal that much damage to a random enemy.",
                On(TriggerEvent.PuddlesRemoved, ZlKeywords.AmountToRandomEnemy()))),
        Own(SilverFerrule, "Silver Ferrule", Rarity.Rare,
            "Your front broom's strikes hit ALL enemies.",
            Plain(SilverFerrule, "Silver Ferrule", "Your front broom's strikes hit ALL enemies.")),

        // ── Shop: rules with a price ──────────────────────────────────────────────────────────────────────
        Shelf(RainBarrel, "Rain Barrel",
            "The Overflow comes at 15 Puddles and deals 15.",
            Plain(RainBarrel, "Rain Barrel", "The Overflow comes at 15 Puddles and deals 15.")),
        Shelf(PumpHandle, "Pump Handle",
            "Sweeps give 2 Momentum, and each brings 2 Puddles.",
            Plain(PumpHandle, "Pump Handle", "Sweeps give 2 Momentum, and each brings 2 Puddles.")),
        Shelf(LeadLinedPail, "Lead-Lined Pail",
            "Buckets can't break. A bucket that would break adds 3 Puddles instead.",
            Plain(LeadLinedPail, "Lead-Lined Pail", "Buckets can't break. A bucket that would break adds 3 Puddles instead.")),
        Shelf(WashCopper, "Wash Copper",
            "Start each fight with 2 more brooms and 5 Puddles.",
            Plain(WashCopper, "Wash Copper", "Start each fight with 2 more brooms and 5 Puddles.")),
        Shelf(MastersHourglass, "Master's Hourglass",
            "Gain 1 Energy each turn. Sweeping no longer adds Momentum.",
            Rules(MastersHourglass, "Master's Hourglass", "Gain 1 Energy each turn. Sweeping no longer adds Momentum.",
                On(TriggerEvent.TurnStarted, HeldEnergy.Hold<TurnStartedTriggeredEffectContext>(1)))),
        Shelf(LeakyRoof, "Leaky Roof",
            "Draw 1 more card each turn. Add 1 Puddle at the start of each turn.",
            Rule(LeakyRoof, "Leaky Roof", "Draw 1 more card each turn. Add 1 Puddle at the start of each turn.",
                [On(TriggerEvent.TurnStarted, ZlKeywords.Move(BroomMove.Puddles,
                    new ConstantExpression<TurnStartedTriggeredEffectContext>(1)))],
                passives: [new PassiveModifierData(PassiveModifierPipeline.TurnStartDraw, PassiveModifierOperation.AddFlat, 1)])),
    ];
}
