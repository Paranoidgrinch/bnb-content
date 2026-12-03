using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Cards.CardAuthoring;

namespace BnbContent.Converter.Witch;

// Her 25 rares (hedge_witch_master.md v2 §8.2–§8.6), five a family, gated 6/8/7/4 over Acts I–IV. Every one hides a
// recipe (WitchHiddenRecipes).
public static partial class WitchCards
{
    private static BnbCard Rare(string id, string name, string type, int cost, string family, string text,
        CombatNodeModel program, int act, IReadOnlyList<string>? tags = null, bool retain = false) =>
        Card(id, name, type, cost, family, text, program, "rare", tags, act, retain);

    public static IReadOnlyList<BnbCard> Rares()
    {
        // ── Fang ──────────────────────────────────────────────────────────────────────────────────────────
        var bird = Rare("bird_in_the_hand", "Bird in the Hand", DeedTag, 1, Fang,
            "Deal 5 damage twice. Pluck twice.", Seq(Repeat(2, Damage(5)), Pluck(Fang, 2)), act: 1);
        var intoThePot = Rare("into_the_pot_with_you", "Into the Pot With You", DeedTag, 2, Fang,
            "Deal 10 damage. If it dies, it goes into the pot: Pluck 3 times.",
            Seq(Damage(10), If(Killed, Pluck(Fang, 3))), act: 2);
        var carrion = Rare("carrion_flight", "Carrion Flight", DeedTag, 2, Fang,
            "Apply 2 Ripe to ALL enemies. Deal 3 damage to random enemies 6 times.",
            Seq(Apply(WitchKeywords.Ripe, 2, AllEnemies), AtRandom(6, 3)), act: 2);
        var lastDrop = Rare("last_drop", "Last Drop", DeedTag, 1, Fang,
            "Deal 7 damage for each Brew in your hand.", Damage(Times(BrewsInHand, 7)), act: 3);
        var wildHunt = Rare("wild_hunt", "Wild Hunt", DeedTag, 3, Fang,
            "Deal 5 damage to ALL enemies 3 times. Every hit Plucks.", Hunt(5), act: 4);

        // ── Hex ───────────────────────────────────────────────────────────────────────────────────────────
        var lastBreath = Rare("last_breath_hex", "Last-Breath Hex", WorkingTag, 1, Hex,
            "Apply 6 Hexed. When it dies, ALL enemies gain its Hexed.",
            Seq(Apply(WitchKeywords.Hexed, 6), Apply(WitchRules.LastBreath, 1)), act: 1);
        var illWishing = Rare("ill_wishing", "Ill-Wishing", RiteTag, 2, Hex,
            "At the start of your turn, ALL enemies gain 2 Hexed.", Apply(WitchRules.IllWishing, 2, You), act: 2);
        var reversed = Rare("name_written_backwards", "Reversed Name", WorkingTag, 1, Hex,
            "Double its Hexed. Exhaust.", Apply(WitchKeywords.Hexed, Stacks(WitchKeywords.Hexed)), act: 2, tags: [ExhaustTag]);
        var witchingHour = Rare("call_the_third_night", "Witching Hour", WorkingTag, 2, Hex,
            "Every Hex bursts twice.", EveryHexBursts(2), act: 3);
        var rafters = Rare("hex_in_the_rafters", "Hex in the Rafters", RiteTag, 2, Hex,
            "Whenever a Hex bursts, every other enemy gains 2 Hexed.", Apply(WitchRules.HexInTheRafters, 2, You), act: 3);

        // ── Husk ──────────────────────────────────────────────────────────────────────────────────────────
        var slow = Rare("slow_and_steady", "Slow and Steady", RiteTag, 1, Husk,
            "Whenever a card goes into the pot, gain 3 Block.", Apply(WitchRules.SlowAndSteady, 3, You), act: 1);
        var blackthorn = Rare("blackthorn_winter", "Blackthorn Winter", RiteTag, 2, Husk,
            "Whenever you're attacked, the attacker takes 3 and gains 2 Hexed.", Apply(WitchRules.BlackthornWinter, 1, You), act: 2);
        var watched = Rare("a_watched_pot", "A Watched Pot", RiteTag, 2, Husk,
            "If the pot holds two cards at turn end, your Block doesn't fade.",
            Apply(WitchRules.AWatchedPot, 1, You), act: 3);
        var hedge = Rare("under_the_hedge", "Under the Hedge", RiteTag, 2, Husk,
            "Whenever the pot boils, gain 4 Ward Wax.", Apply(WitchRules.UnderTheHedge, 4, You), act: 3);
        var safe = Rare("safe_as_houses", "Safe as Houses", WorkingTag, 1, Husk,
            "Gain 6 Block, +6 per Brew in your hand.", Block(Plus(CombatAmountSpec.FromConst(6), Times(BrewsInHand, 6))), act: 4);

        // ── Hearth ────────────────────────────────────────────────────────────────────────────────────────
        var cooks = Rare("too_many_cooks", "Too Many Cooks", WorkingTag, 0, Hearth,
            "Put 2 cards from your hand into the pot for free. Draw 2.",
            Seq(IntoPotIfAny(), IntoPotIfAny(), Draw(2)), act: 1);
        var fryingPan = Rare("out_of_the_frying_pan", "Out of the Frying Pan", WorkingTag, 1, Hearth,
            "Fill the pot from the top of your draw pile.", FillFromDraw(), act: 1);
        var keepBoiling = Rare("keep_the_pot_boiling", "Keep the Pot Boiling", RiteTag, 2, Hearth,
            "Each turn, put the top card of your draw pile into the pot.", Apply(WitchRules.KeepThePotBoiling, 1, You), act: 2);
        var hair = Rare("hair_of_the_dog", "Hair of the Dog", WorkingTag, 0, Hearth,
            "The next Brew you play this turn is played twice.", Apply(WitchRules.HairOfTheDog, 1, You), act: 3);
        var neverWash = Rare("never_wash_the_pot", "Never Wash the Pot", RiteTag, 2, Hearth,
            "After each boil, one ingredient of your choice stays in the pot.", Apply(WitchRules.NeverWashThePot, 1, You), act: 4);

        // ── Fortune ───────────────────────────────────────────────────────────────────────────────────────
        var rabbit = Rare("rabbits_foot", "Rabbit's Foot", WorkingTag, 0, Fortune,
            "Retain. Every enemy rolls its Misfortune now.", RollEvery(), act: 1, retain: true);
        var finders = Rare("finders_keepers", "Finders Keepers", RiteTag, 1, Fortune,
            "Whenever an enemy becomes Jinxed, Pluck from it.", Apply(WitchRules.FindersKeepers, 1, You), act: 2);
        var doubleOr = Rare("double_or_nothing", "Double or Nothing", WorkingTag, 1, Fortune,
            "Double its Misfortune.", Apply(WitchKeywords.Misfortune, Stacks(WitchKeywords.Misfortune)), act: 2);
        var sevenYears = Rare("seven_years_bad_luck", "Seven Years' Bad Luck", WorkingTag, 2, Fortune,
            "Apply 30% Misfortune. It keeps its Misfortune even when it lands.",
            Seq(Apply(WitchKeywords.Misfortune, 30), Apply(WitchRules.SevenYears, 1)), act: 3);
        var bold = Rare("fortune_favours_the_bold", "Fortune Favours the Bold", RiteTag, 2, Fortune,
            "Jinxed enemies take double damage from you.", Bold(), act: 4);

        return
        [
            bird, bird.Upgraded("Deal 7 damage twice. Pluck twice.", Seq(Repeat(2, Damage(7)), Pluck(Fang, 2))),
            intoThePot, intoThePot.Upgraded("Deal 15 damage. If it dies, it goes into the pot: Pluck 3 times.",
                Seq(Damage(15), If(Killed, Pluck(Fang, 3)))),
            carrion, carrion.Upgraded("Apply 2 Ripe to ALL enemies. Deal 3 damage to random enemies 8 times.",
                Seq(Apply(WitchKeywords.Ripe, 2, AllEnemies), AtRandom(8, 3))),
            lastDrop, lastDrop.Upgraded("Deal 10 damage for each Brew in your hand.", Damage(Times(BrewsInHand, 10))),
            wildHunt, wildHunt.Upgraded("Deal 7 damage to ALL enemies 3 times. Every hit Plucks.", Hunt(7)),

            lastBreath, lastBreath.Upgraded("Apply 9 Hexed. When it dies, ALL enemies gain its Hexed.",
                Seq(Apply(WitchKeywords.Hexed, 9), Apply(WitchRules.LastBreath, 1))),
            illWishing, illWishing.Upgraded("At the start of your turn, ALL enemies gain 3 Hexed.", Apply(WitchRules.IllWishing, 3, You)),
            reversed, reversed.Upgraded("Retain. Double its Hexed. Exhaust.", retainInHand: true),
            witchingHour, witchingHour.Upgraded("Retain. Every Hex bursts twice.", retainInHand: true),
            rafters, rafters.Upgraded("Whenever a Hex bursts, every other enemy gains 3 Hexed.", Apply(WitchRules.HexInTheRafters, 3, You)),

            slow, slow.Upgraded("Whenever a card goes into the pot, gain 4 Block.", Apply(WitchRules.SlowAndSteady, 4, You)),
            blackthorn, blackthorn.Upgraded("Whenever you're attacked, the attacker takes 4 and gains 3 Hexed.",
                Apply(WitchRules.BlackthornWinterPlus, 1, You)),
            watched, watched.Upgraded("Retain. If the pot holds two cards at turn end, your Block doesn't fade.",
                retainInHand: true),
            hedge, hedge.Upgraded("Whenever the pot boils, gain 6 Ward Wax.", Apply(WitchRules.UnderTheHedge, 6, You)),
            safe, safe.Upgraded("Gain 9 Block, +8 per Brew in your hand.", Block(Plus(CombatAmountSpec.FromConst(9), Times(BrewsInHand, 8)))),

            cooks, cooks.Upgraded("Put 2 cards from your hand into the pot for free. Draw 3.",
                Seq(IntoPotIfAny(), IntoPotIfAny(), Draw(3))),
            fryingPan, fryingPan.Upgraded("Fill the pot from the top of your draw pile. Draw 1.", Seq(FillFromDraw(), Draw(1))),
            keepBoiling, keepBoiling.Upgraded("Each turn, put the top card of your draw pile into the pot. Draw 1.",
                Apply(WitchRules.KeepThePotBoilingPlus, 1, You)),
            hair, hair.Upgraded("Retain. The next Brew you play this turn is played twice.", retainInHand: true),
            neverWash, neverWash.Upgraded("After each boil, one ingredient of your choice stays in the pot. Draw 1 when it does.",
                Apply(WitchRules.NeverWashThePotPlus, 1, You)),

            rabbit, rabbit.Upgraded("Retain. Every enemy rolls its Misfortune now. Draw 1.", Seq(RollEvery(), Draw(1))),
            finders, finders.Upgraded("Whenever an enemy becomes Jinxed, Pluck from it and draw 1.", Apply(WitchRules.FindersKeepersPlus, 1, You)),
            doubleOr, doubleOr.Upgraded("Retain. Double its Misfortune.", retainInHand: true),
            sevenYears, sevenYears.Upgraded("Apply 45% Misfortune. It keeps its Misfortune even when it lands.",
                Seq(Apply(WitchKeywords.Misfortune, 45), Apply(WitchRules.SevenYears, 1))),
            bold, bold.Upgraded("Jinxed enemies take double damage from you. Apply 20% Misfortune to ALL enemies.",
                Seq(Bold(), Apply(WitchKeywords.Misfortune, 20, AllEnemies))),
        ];
    }

    // ── shapes ────────────────────────────────────────────────────────────────────────────────────────────

    // Three rounds over every enemy, each hit plucking a Fang Morsel.
    private static CombatNodeModel Hunt(int damage) =>
        Repeat(3, new CombatNodeModel("forEachTarget", AllEnemies,
            Children: [Seq(Damage(damage, "iterationTarget"), Pluck(Fang))]));

    // The pot filled from the draw pile: as many cards as it has places free.
    private static CombatNodeModel FillFromDraw() =>
        CombatNodeModel.Repeat(
            CombatAmountSpec.Binary("max", CombatAmountSpec.FromConst(0),
                CombatAmountSpec.Binary("sub", PotCapacity, CardsInZone(CardZone.SetAsidePile))),
            new CombatNodeModel("moveCardToZone", You, Card: new CombatCardSpec("inZone", CardZone.DrawPile, Index: 0),
                ToZone: CardZone.SetAsidePile));

    // Three places; four with False-Bottom Pot; two with Cracked Cauldron.
    private static CombatAmountSpec PotCapacity =>
        CombatAmountSpec.Binary("sub",
            Plus(CombatAmountSpec.FromConst(WitchPot.Places), Once(Stacks(WitchRelics.FalseBottomPot, You))),
            Once(Stacks(WitchRelics.CrackedCauldron, You)));

    // The rite, and every enemy already Jinxed made Unlucky at once.
    private static CombatNodeModel Bold() =>
        Seq(Apply(WitchRules.FortuneFavours, 1, You),
            OnEveryEnemyWith(WitchKeywords.Jinxed, Apply(WitchKeywords.Unlucky, 1, "iterationTarget")));
}
