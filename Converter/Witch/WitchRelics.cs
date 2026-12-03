using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Authoring;
using BnbContent.Converter.Lieutenant;
using static BnbContent.Converter.Lieutenant.Statuses;
using static BnbContent.Converter.Relics.RelicAuthoring;

namespace BnbContent.Converter.Witch;

// Her 18 relics (hedge_witch_master.md v2 §10): 3 Common, 5 Uncommon, 4 Rare, 6 Shop. The rare and shop ones bend the
// pot's rule; every shop relic is a rule with a price. Each relic's rule is a hidden status with the relic's own id,
// handed out when a fight opens; most are only READ by the pot, the burst or the roll. Offered to her alone.
public static class WitchRelics
{
    public const string RowanPin = "rowan_pin";
    public const string ThreeKnotCord = "three_knot_cord";
    public const string StockBone = "stock_bone";
    public const string GreasyLadle = "greasy_ladle";
    public const string CrowsToe = "crows_toe";
    public const string FoundButton = "found_button";
    public const string IronTrivet = "iron_trivet";
    public const string BoneStrainer = "bone_strainer";
    public const string FalseBottomPot = "false_bottom_pot";
    public const string PassingBell = "passing_bell";
    public const string BlackCatsCollar = "black_cats_collar";
    public const string GrandamsEmber = "grandams_ember";
    public const string CrackedCauldron = "cracked_cauldron";
    public const string YesterdaysJar = "yesterdays_jar";
    public const string ApothecarysScale = "apothecarys_scale";
    public const string HagStone = "hag_stone";
    public const string BloodPudding = "blood_pudding";
    public const string MandrakeRoot = "mandrake_root";

    private const string CrowsToeLatch = "crows_toe_turn";

    private static BnbRelic Own(string id, string name, Rarity rarity, string text, StatusData rule,
        IReadOnlyList<RogueDeck.Run.ITriggeredRunEffectDefinition>? runPrograms = null) =>
        Normal(id, name, rarity, text, eligibility: Eligibility.HedgeWitch, combatRule: rule, runPrograms: runPrograms);

    private static BnbRelic Shelf(string id, string name, string text, StatusData rule) =>
        Shop(id, name, text, eligibility: Eligibility.HedgeWitch, combatRule: rule);

    private static StatusData Plain(string id, string name, string text) => Rule(id, name, text, []);

    public static IReadOnlyList<BnbRelic> All() =>
    [
        // ── Common ────────────────────────────────────────────────────────────────────────────────────────
        Own(RowanPin, "Rowan Pin", Rarity.Common,
            "The first card you put into the pot each turn also gives 3 Block.",
            Plain(RowanPin, "Rowan Pin", "The first card you put into the pot each turn also gives 3 Block.")),
        Own(ThreeKnotCord, "Three-Knot Cord", Rarity.Common,
            "Whenever a Hex bursts, that enemy gains 1 Hexed.",
            Plain(ThreeKnotCord, "Three-Knot Cord", "Whenever a Hex bursts, that enemy gains 1 Hexed.")),
        Own(StockBone, "Stock Bone", Rarity.Common,
            "Each fight starts with a Hearth Morsel in the pot.",
            Plain(StockBone, "Stock Bone", "Each fight starts with a Hearth Morsel in the pot."),
            [Openings.EveryCombat(Cards.CardAuthoring.AddCard(WitchBrews.Morsel(WitchCards.Hearth), CardZone.SetAsidePile))]),

        // ── Uncommon ──────────────────────────────────────────────────────────────────────────────────────
        Own(GreasyLadle, "Greasy Ladle", Rarity.Uncommon,
            "Whenever the pot boils, draw 1 card.",
            Plain(GreasyLadle, "Greasy Ladle", "Whenever the pot boils, draw 1 card.")),
        Own(CrowsToe, "Crow's Toe", Rarity.Uncommon,
            "Your first hit each turn Plucks.",
            Rule(CrowsToe, "Crow's Toe", "Your first hit each turn Plucks.",
                [On(TriggerEvent.DamageDealt, N<DamageDealtTriggeredEffectContext>.If(
                    N<DamageDealtTriggeredEffectContext>.And(
                        N<DamageDealtTriggeredEffectContext>.Or(
                            N<DamageDealtTriggeredEffectContext>.CardTagged(Cards.CardAuthoring.DeedTag),
                            N<DamageDealtTriggeredEffectContext>.CardTagged(WitchBrews.BrewTag)),
                        N<DamageDealtTriggeredEffectContext>.Fresh(N<DamageDealtTriggeredEffectContext>.Self, CrowsToeLatch)),
                    WitchPot.Pluck<DamageDealtTriggeredEffectContext>(WitchCards.Fang, N<DamageDealtTriggeredEffectContext>.Self)))])),
        Own(FoundButton, "Found Button", Rarity.Uncommon,
            "Whenever an enemy's Misfortune misses, gain 4 Block.",
            Plain(FoundButton, "Found Button", "Whenever an enemy's Misfortune misses, gain 4 Block.")),
        Own(IronTrivet, "Iron Trivet", Rarity.Uncommon,
            "At the end of your turn, gain 3 Block for each Brew in your hand.",
            Rule(IronTrivet, "Iron Trivet", "At the end of your turn, gain 3 Block for each Brew in your hand.",
                [On(TriggerEvent.TurnEnded, N<TurnEndedTriggeredEffectContext>.Block(N<TurnEndedTriggeredEffectContext>.Self,
                    N<TurnEndedTriggeredEffectContext>.Times(new CombatantZoneCardCountExpression<TurnEndedTriggeredEffectContext>(
                        N<TurnEndedTriggeredEffectContext>.Self, CardZone.Hand, new TagId(WitchBrews.BrewTag)), 3)))])),
        Own(BoneStrainer, "Bone Strainer", Rarity.Uncommon,
            "Junk in the pot counts as a family you name when it boils.",
            Plain(BoneStrainer, "Bone Strainer", "Junk in the pot counts as a family you name when it boils.")),

        // ── Rare: the pot's rule bent ─────────────────────────────────────────────────────────────────────
        Own(FalseBottomPot, "False-Bottom Pot", Rarity.Rare,
            "The pot holds four. The Brew is made from the first three; the fourth card's gift happens when it boils.",
            Plain(FalseBottomPot, "False-Bottom Pot",
                "The pot holds four. The Brew is made from the first three; the fourth card's gift happens when it boils.")),
        Own(PassingBell, "Passing Bell", Rarity.Rare,
            "When the pot boils, every Hex bursts twice.",
            Plain(PassingBell, "Passing Bell", "When the pot boils, every Hex bursts twice.")),
        Own(BlackCatsCollar, "Black Cat's Collar", Rarity.Rare,
            "When the pot boils, Misfortune rolls twice; either roll can land.",
            Plain(BlackCatsCollar, "Black Cat's Collar", "When the pot boils, Misfortune rolls twice; either roll can land.")),
        Own(GrandamsEmber, "Grandam's Ember", Rarity.Rare,
            "At the start of your turn, if the pot holds two cards, add a Hearth Morsel.",
            Rule(GrandamsEmber, "Grandam's Ember", "At the start of your turn, if the pot holds two cards, add a Hearth Morsel.",
                [On(TriggerEvent.TurnStarted, N<TurnStartedTriggeredEffectContext>.If(
                    N<TurnStartedTriggeredEffectContext>.Is(WitchPot.PlacesTaken<TurnStartedTriggeredEffectContext>(), 2),
                    WitchPot.Pluck<TurnStartedTriggeredEffectContext>(WitchCards.Hearth, N<TurnStartedTriggeredEffectContext>.Self)))])),

        // ── Shop: rules with a price ──────────────────────────────────────────────────────────────────────
        Shelf(CrackedCauldron, "Cracked Cauldron",
            "The pot boils at two. Brews give only those two gifts.",
            Plain(CrackedCauldron, "Cracked Cauldron", "The pot boils at two. Brews give only those two gifts.")),
        Shelf(YesterdaysJar, "Yesterday's Jar",
            "After each boil, the last ingredient stays. Your first ingredient each turn isn't free.",
            // The cauldron grants no free ingredient while the jar is worn; on the first turn the jar arrives after
            // the cauldron has spoken, so it takes the free one back at the opening hand.
            Rule(YesterdaysJar, "Yesterday's Jar", "After each boil, the last ingredient stays. Your first ingredient each turn isn't free.",
                [On(TriggerEvent.CardsDrawn, N<CardsDrawnTriggeredEffectContext>.Remove(N<CardsDrawnTriggeredEffectContext>.Self,
                    WitchKeywords.FreeIngredient))])),
        Shelf(ApothecarysScale, "Apothecary's Scale",
            "Ingredients cost no Energy. Brews lose Retain.",
            // A Brew's Retain is the card's own, so the price is paid at the turn's end: the Brews in hand are gone.
            Rule(ApothecarysScale, "Apothecary's Scale", "Ingredients cost no Energy. Brews lose Retain.",
                [On(TriggerEvent.TurnEnded, new ForEachCardInZoneNode<TurnEndedTriggeredEffectContext>(
                    N<TurnEndedTriggeredEffectContext>.Self, CardZone.Hand,
                    new MoveCardToZoneNode<TurnEndedTriggeredEffectContext>(N<TurnEndedTriggeredEffectContext>.Self,
                        new IteratedCardExpression<TurnEndedTriggeredEffectContext>(), CardZone.ExhaustPile),
                    tagFilter: new TagId(WitchBrews.BrewTag)))],
                passives: [WitchKeywords.IngredientDiscount])),
        Shelf(HagStone, "Hag Stone",
            "Two of one family make a Strong Brew. You can't make Hidden Recipes.",
            Plain(HagStone, "Hag Stone", "Two of one family make a Strong Brew. You can't make Hidden Recipes.")),
        Shelf(BloodPudding, "Blood Pudding",
            "Every Morsel fills two places. Whenever you Pluck, lose 1 HP.",
            Plain(BloodPudding, "Blood Pudding", "Every Morsel fills two places. Whenever you Pluck, lose 1 HP.")),
        Shelf(MandrakeRoot, "Mandrake Root",
            "Whenever the pot boils, gain 1 Energy and lose 2 HP.",
            Plain(MandrakeRoot, "Mandrake Root", "Whenever the pot boils, gain 1 Energy and lose 2 HP.")),
    ];

    // Every relic's rule, for the status catalogue.
    public static IReadOnlyList<StatusData> Statuses() => [.. All().Select(r => r.CombatRule!)];
}
