using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Cards.CardAuthoring;

namespace BnbContent.Converter.Witch;

// Her 35 uncommons (hedge_witch_master.md v2 §8.2–§8.6), seven a family; 28 from Act I, 7 from Act II.
public static partial class WitchCards
{
    private static BnbCard Uncommon(string id, string name, string type, int cost, string family, string text,
        CombatNodeModel program, int act = 1, IReadOnlyList<string>? tags = null, bool retain = false) =>
        Card(id, name, type, cost, family, text, program, "uncommon", tags, act, retain);

    public static IReadOnlyList<BnbCard> Uncommons()
    {
        // ── Fang — Teeth ──────────────────────────────────────────────────────────────────────────────────
        var crows = Uncommon("murder_of_crows", "Murder of Crows", DeedTag, 1, Fang,
            "Deal 3 damage to random enemies 4 times.", AtRandom(4, 3));
        var ripe = Uncommon("ripe_for_picking", "Ripe for Picking", WorkingTag, 1, Fang,
            "Apply 4 Ripe. Draw 1.", Seq(Apply(WitchKeywords.Ripe, 4), Draw(1)));
        var briar = Uncommon("briar_sweep", "Briar Sweep", DeedTag, 2, Fang,
            "Deal 9 damage to ALL enemies.", Damage(9, AllEnemies));
        var bite = Uncommon("bite_the_hand", "Bite the Hand", DeedTag, 1, Fang,
            "Deal 7 damage. If it has a buff, deal 7 more and Pluck.", Bite(7, 7));
        var twoBirds = Uncommon("kill_two_birds", "Kill Two Birds", DeedTag, 1, Fang,
            "Deal 6 damage to it and to another random enemy.", TwoBirds(6));
        var strike = Uncommon("strike_while_its_hot", "Strike While It's Hot", DeedTag, 1, Fang,
            "Deal 7 damage. If the pot boiled this turn, deal 7 more.", WhileHot(7, 7));
        var wolf = Uncommon("wolf_at_the_door", "Wolf at the Door", DeedTag, 2, Fang,
            "Retain. Deal 18 damage. Costs 1 less for each turn it waits.", Wolf(18), act: 2, retain: true);

        // ── Hex — Curses ──────────────────────────────────────────────────────────────────────────────────
        var muttered = Uncommon("muttered_name", "Muttered Name", WorkingTag, 1, Hex,
            "Apply 3 Hexed to ALL enemies.", Apply(WitchKeywords.Hexed, 3, AllEnemies));
        var thrice = Uncommon("thrice_spoken_name", "Thrice Named", WorkingTag, 1, Hex,
            "Apply 4 Hexed. Its next burst happens twice.", Seq(Apply(WitchKeywords.Hexed, 4), Apply(WitchRules.ThriceNamed, 1)));
        var nail = Uncommon("nail_in_the_doorpost", "Nail in the Doorpost", RiteTag, 1, Hex,
            "Whenever you apply Hexed, a random other enemy gains 1 Hexed.", Apply(WitchRules.NailInTheDoorpost, 1, You));
        var peg = Uncommon("take_down_a_peg", "Take Down a Peg", WorkingTag, 1, Hex,
            "Remove all its Block. Apply 3 Hexed.", Seq(StripBlock(), Apply(WitchKeywords.Hexed, 3)));
        var cord = Uncommon("knotted_cord", "Knotted Cord", WorkingTag, 1, Hex,
            "Apply 3 Hexed. Pot: fills two places.", Apply(WitchKeywords.Hexed, 3), tags: [FillsTwoTag, DoubleOf(Hex)]);
        var speakIll = Uncommon("dead_mans_hex", "Speak Ill of the Dead", WorkingTag, 1, Hex,
            "Apply 5 Hexed. When it dies, a random enemy gets its Hexed.",
            Seq(Apply(WitchKeywords.Hexed, 5), Apply(WitchRules.SpeakIll, 1)));
        var bottleTree = Uncommon("bottle_tree", "Bottle Tree", RiteTag, 1, Hex,
            "Whenever you play a Brew, ALL enemies gain 1 Hexed.", Apply(WitchRules.BottleTree, 1, You), act: 2);

        // ── Husk — Shelter ────────────────────────────────────────────────────────────────────────────────
        var fullPot = Uncommon("full_pot", "Full Pot", WorkingTag, 1, Husk,
            "Gain 5 Block, +4 per card in the pot.", Block(PerInPot(5, 4)));
        var curl = Uncommon("hedgehog_curl", "Hedgehog Curl", WorkingTag, 1, Husk,
            "Gain 6 Block. Enemies that attack you this turn take 3.", Seq(Block(6), Apply(WitchRules.HedgehogCurl, 3, You)));
        var nut = Uncommon("winter_bark", "Hard Nut to Crack", WorkingTag, 2, Husk,
            "Gain 15 Block. Next turn, up to 6 leftover Block becomes Ward Wax.",
            Seq(Block(15), Apply(WitchRules.WinterBark, 6, You)));
        var spoon = Uncommon("horn_spoon", "Horn Spoon", WorkingTag, 1, Husk,
            "Gain 6 Block. Pot: gain 3 Ward Wax when it boils.", Block(6), tags: [WaxRiderTag]);
        var bitten = Uncommon("scar_bark", "Once Bitten", WorkingTag, 1, Husk,
            "Gain 5 Block, +1 per HP you lost last turn (max +12).", Block(Scarred(5, 12)));
        var witchBottle = Uncommon("witch_bottle", "Witch Bottle", RiteTag, 2, Husk,
            "Whenever you play a Brew, gain 4 Block.", Apply(WitchRules.WitchBottle, 4, You));
        var ironwood = Uncommon("ironwood", "Ironwood", RiteTag, 2, Husk,
            "Whenever the pot boils, gain 5 Block.", Apply(WitchRules.Ironwood, 5, You), act: 2);

        // ── Hearth — Kitchen ──────────────────────────────────────────────────────────────────────────────
        var stir = Uncommon("stir_the_pot", "Stir the Pot", WorkingTag, 0, Hearth,
            "Swap a card in your hand with one in the pot.", Seq(TakeFromPot(), IntoPotIfAny()));
        var leftovers = Uncommon("leftovers", "Leftovers", WorkingTag, 0, Hearth,
            "Put a card from your discard pile into the pot.", FromDiscardIntoPot());
        var ails = Uncommon("for_what_ails_you", "For What Ails You", WorkingTag, 1, Hearth,
            "Choose one: Mend 5; draw 2; your next 2 ingredients are free.", Ails(1));
        var honey = Uncommon("honey_and_onion", "Honey and Onion", WorkingTag, 1, Hearth,
            "Mend 3. Remove 2 debuff stacks. Draw 1.", Seq(Mend(3), Cleanse(2), Draw(1)));
        var jug = Uncommon("pass_the_jug", "Pass the Jug", WorkingTag, 1, Hearth,
            "Draw 2. If you hold a Brew, gain 1 Energy.", Jug(2));
        var soup = Uncommon("stone_soup", "Stone Soup", WorkingTag, 0, Hearth,
            "Put a Junk from your hand into the pot; name its family. Draw 1.", Seq(Soup(), Draw(1)), act: 2);
        var bees = Uncommon("tell_the_bees", "Tell the Bees", RiteTag, 1, Hearth,
            "Whenever an enemy dies, Mend 3 and draw 1.", Apply(WitchRules.TellTheBees, 1, You), act: 2);

        // ── Fortune — Luck ────────────────────────────────────────────────────────────────────────────────
        var sorrow = Uncommon("one_for_sorrow", "One for Sorrow", WorkingTag, 1, Fortune,
            "Apply 25% Misfortune.", Apply(WitchKeywords.Misfortune, 25));
        var magpies = Uncommon("seven_magpies", "Seven Magpies", WorkingTag, 1, Fortune,
            "Apply 10% Misfortune to ALL enemies.", Apply(WitchKeywords.Misfortune, 10, AllEnemies));
        var penny = Uncommon("bad_penny", "Bad Penny", WorkingTag, 1, Fortune,
            "Apply 15% Misfortune. Whenever it misses, it gains 10% more.",
            Seq(Apply(WitchKeywords.Misfortune, 15), Apply(WitchRules.BadPenny, 10)));
        var ladder = Uncommon("under_the_ladder", "Under the Ladder", DeedTag, 1, Fortune,
            "Deal 8 damage, 16 if it is Jinxed.", If(HasStacks(WitchKeywords.Jinxed), Damage(16), Damage(8)));
        var thirdTime = Uncommon("third_time_lucky", "Third Time Lucky", WorkingTag, 1, Fortune,
            "Apply 10% Misfortune. Its next roll is made three times.",
            Seq(Apply(WitchKeywords.Misfortune, 10), Apply(WitchRules.ThirdTimeLucky, 1)));
        var horseshoe = Uncommon("horseshoe_over_the_door", "Horseshoe over the Door", RiteTag, 1, Fortune,
            "The first time each turn you're attacked, the attacker gains 15% Misfortune.",
            Apply(WitchRules.HorseshoeOverTheDoor, 15, You), act: 2);
        var mirror = Uncommon("broken_mirror", "Broken Mirror", WorkingTag, 1, Fortune,
            "Apply 40% Misfortune. Shuffle a Mirror Shard into your draw pile.",
            Seq(Apply(WitchKeywords.Misfortune, 40), AddJunk(MirrorShardId, CardZone.DrawPile)), act: 2);

        return
        [
            crows, crows.Upgraded("Deal 3 damage to random enemies 5 times.", AtRandom(5, 3)),
            ripe, ripe.Upgraded("Apply 6 Ripe. Draw 1.", Seq(Apply(WitchKeywords.Ripe, 6), Draw(1))),
            briar, briar.Upgraded("Deal 13 damage to ALL enemies.", Damage(13, AllEnemies)),
            bite, bite.Upgraded("Deal 10 damage. If it has a buff, deal 10 more and Pluck.", Bite(10, 10)),
            twoBirds, twoBirds.Upgraded("Deal 9 damage to it and to another random enemy.", TwoBirds(9)),
            strike, strike.Upgraded("Deal 10 damage. If the pot boiled this turn, deal 10 more.", WhileHot(10, 10)),
            wolf, wolf.Upgraded("Retain. Deal 25 damage. Costs 1 less for each turn it waits.", Wolf(25)),

            muttered, muttered.Upgraded("Apply 5 Hexed to ALL enemies.", Apply(WitchKeywords.Hexed, 5, AllEnemies)),
            thrice, thrice.Upgraded("Apply 7 Hexed. Its next burst happens twice.",
                Seq(Apply(WitchKeywords.Hexed, 7), Apply(WitchRules.ThriceNamed, 1))),
            nail, nail.Upgraded("Whenever you apply Hexed, a random other enemy gains 2 Hexed.",
                Apply(WitchRules.NailInTheDoorpost, 2, You)),
            peg, peg.Upgraded("Remove all its Block. Apply 5 Hexed.", Seq(StripBlock(), Apply(WitchKeywords.Hexed, 5))),
            cord, cord.Upgraded("Apply 4 Hexed. Draw 1. Pot: fills two places.", Seq(Apply(WitchKeywords.Hexed, 4), Draw(1))),
            speakIll, speakIll.Upgraded("Apply 8 Hexed. When it dies, a random enemy gets its Hexed.",
                Seq(Apply(WitchKeywords.Hexed, 8), Apply(WitchRules.SpeakIll, 1))),
            bottleTree, bottleTree.Upgraded("Whenever you play a Brew, ALL enemies gain 2 Hexed.", Apply(WitchRules.BottleTree, 2, You)),

            fullPot, fullPot.Upgraded("Gain 7 Block, +5 per card in the pot.", Block(PerInPot(7, 5))),
            curl, curl.Upgraded("Gain 8 Block. Enemies that attack you this turn take 4.",
                Seq(Block(8), Apply(WitchRules.HedgehogCurl, 4, You))),
            nut, nut.Upgraded("Gain 20 Block. Next turn, up to 9 leftover Block becomes Ward Wax.",
                Seq(Block(20), Apply(WitchRules.WinterBark, 9, You))),
            spoon, spoon.Upgraded("Gain 8 Block. Pot: gain 5 Ward Wax when it boils.", Block(8),
                tags: [.. spoon.Tags ?? [], WaxRiderMoreTag]),
            bitten, bitten.Upgraded("Gain 8 Block, +1 per HP you lost last turn (max +20).", Block(Scarred(8, 20))),
            witchBottle, witchBottle.Upgraded("Whenever you play a Brew, gain 6 Block.", Apply(WitchRules.WitchBottle, 6, You)),
            ironwood, ironwood.Upgraded("Whenever the pot boils, gain 7 Block.", Apply(WitchRules.Ironwood, 7, You)),

            stir, stir.Upgraded("Swap a card in your hand with one in the pot. Draw 1.", Seq(TakeFromPot(), IntoPotIfAny(), Draw(1))),
            leftovers, leftovers.Upgraded("Put a card from your discard pile into the pot. Draw 1.", Seq(FromDiscardIntoPot(), Draw(1))),
            ails, ails.Upgraded("Choose two: Mend 5; draw 2; your next 2 ingredients are free.", Ails(2)),
            honey, honey.Upgraded("Mend 4. Remove 3 debuff stacks. Draw 1.", Seq(Mend(4), Cleanse(3), Draw(1))),
            jug, jug.Upgraded("Draw 3. If you hold a Brew, gain 1 Energy.", Jug(3)),
            soup, soup.Upgraded("Put a Junk from your hand into the pot; name its family. Draw 2.", Seq(Soup(), Draw(2))),
            bees, bees.Upgraded("Whenever an enemy dies, Mend 5 and draw 2.", Apply(WitchRules.TellTheBeesPlus, 1, You)),

            sorrow, sorrow.Upgraded("Apply 35% Misfortune.", Apply(WitchKeywords.Misfortune, 35)),
            magpies, magpies.Upgraded("Apply 15% Misfortune to ALL enemies.", Apply(WitchKeywords.Misfortune, 15, AllEnemies)),
            penny, penny.Upgraded("Apply 20% Misfortune. Whenever it misses, it gains 15% more.",
                Seq(Apply(WitchKeywords.Misfortune, 20), Apply(WitchRules.BadPenny, 15))),
            ladder, ladder.Upgraded("Deal 11 damage, 22 if it is Jinxed.", If(HasStacks(WitchKeywords.Jinxed), Damage(22), Damage(11))),
            thirdTime, thirdTime.Upgraded("Apply 15% Misfortune. Its next roll is made three times.",
                Seq(Apply(WitchKeywords.Misfortune, 15), Apply(WitchRules.ThirdTimeLucky, 1))),
            horseshoe, horseshoe.Upgraded("The first time each turn you're attacked, the attacker gains 25% Misfortune.",
                Apply(WitchRules.HorseshoeOverTheDoor, 25, You)),
            mirror, mirror.Upgraded("Apply 50% Misfortune. Shuffle a Mirror Shard into your draw pile.",
                Seq(Apply(WitchKeywords.Misfortune, 50), AddJunk(MirrorShardId, CardZone.DrawPile))),
        ];
    }

    // ── shapes ────────────────────────────────────────────────────────────────────────────────────────────

    // A random enemy, picked afresh for each hit.
    private static CombatNodeModel AtRandom(int hits, int damage) =>
        Repeat(hits, CombatNodeModel.RandomTargets(AllEnemies, CombatAmountSpec.FromConst(1), Damage(damage, "iterationTarget")));

    // "If it has a buff, deal more and Pluck" — its buffs counted before the blow, then asked.
    private const string BuffsSeen = "bite_the_hand_buffs";

    private static CombatNodeModel Bite(int damage, int more) =>
        Seq(new CombatNodeModel("setCombatantCounter", You,
                new CombatAmountSpec("stacksByPolarity", SelectorKey: Target, Polarity: StatusPolarity.Buff),
                CounterId: BuffsSeen, Relative: false),
            If(new CombatConditionSpec("compare", You, ValueKind: "counter", Op: ComparisonOperator.Greater, Right: 0, Id: BuffsSeen),
                Seq(Damage(damage + more), Pluck(Fang)),
                Damage(damage)));

    // The target, then one other enemy at random (when there is one).
    private static CombatNodeModel TwoBirds(int damage) =>
        Seq(Damage(damage),
            CombatNodeModel.RandomTargets("otherEnemies", CombatAmountSpec.FromConst(1), Damage(damage, "iterationTarget")));

    private static CombatNodeModel WhileHot(int damage, int more) =>
        If(new CombatConditionSpec("compare", You, ValueKind: "counter", Op: ComparisonOperator.GreaterOrEqual, Right: 1,
                Id: WitchKeywords.BoilsThisTurn),
            Damage(damage + more), Damage(damage));

    // The wolf's price falls while it waits (WitchRules' habits feed the discount); played, the waiting is over.
    private static CombatNodeModel Wolf(int damage) =>
        Seq(Damage(damage), new CombatNodeModel("removeStatus", You, StatusId: WitchRules.WolfWaits));

    // Remove all of the target's Block.
    private static CombatNodeModel StripBlock() =>
        new("modifyDefensivePool", Target,
            CombatAmountSpec.Binary("mul", CombatAmountSpec.FromConst(-1),
                new CombatAmountSpec("defensivePool", SelectorKey: Target, ReadId: StandardCombatIds.BlockDefensivePool.value)),
            PoolId: StandardCombatIds.BlockDefensivePool.value);

    private static CombatAmountSpec PerInPot(int baseAmount, int per) =>
        Plus(CombatAmountSpec.FromConst(baseAmount), Times(CardsInZone(CardZone.SetAsidePile), per));

    // What the enemies' attacks took from her last turn, counted by the round's own tally.
    private static CombatAmountSpec Scarred(int baseAmount, int ceiling) =>
        Plus(CombatAmountSpec.FromConst(baseAmount),
            AtMost(CombatAmountSpec.Counter(You, Cards.Keywords.StruckLastRoundCounter.value), ceiling));

    // N stacks off negative statuses on herself, the engine picking which.
    private static CombatNodeModel Cleanse(int stacks) =>
        new("modifySelectedStatusStacks", You, CombatAmountSpec.FromConst(-stacks),
            Selection: new StatusSelectionSpec(StatusPolarityFilter.Debuff));

    private static CombatNodeModel Ails(int picks) =>
        CombatNodeModel.ChooseOptions(picks,
            ["Mend 5", "draw 2", "your next 2 ingredients are free"],
            [Mend(5), Draw(2), Apply(WitchKeywords.KettleOn, 2, You)],
            picks == 1 ? "choose one" : "choose two");

    private static CombatNodeModel Jug(int cards) =>
        Seq(Draw(cards), new CombatNodeModel("gainResource", You, Once(BrewsInHand), Energy.value));

    // Name a family; the first Junk in hand becomes that family's Soup Stone, and into the pot it goes.
    private static CombatNodeModel Soup() =>
        CombatNodeModel.ChooseOptions(1,
            [.. Families.Select(FamilyName)],
            [.. Families.Select(f => CombatNodeModel.ForEachCard(You, CardZone.Hand,
                Seq(
                    new CombatNodeModel("transformCard", You, Card: new CombatCardSpec("iterated"), ToDefinition: SoupStoneId(f)),
                    new CombatNodeModel("moveCardToZone", You, Card: new CombatCardSpec("iterated"), ToZone: CardZone.SetAsidePile)),
                tag: JunkTag, takeFirst: 1))],
            "name a family");
}
