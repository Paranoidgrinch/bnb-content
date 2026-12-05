using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Cards.CardAuthoring;
using static BnbContent.Converter.We.WeKeywords;

namespace BnbContent.Converter.We;

// The 25 Rares (we_master.md §4): 6 from Act I, 8 from Act II, 7 from Act III, 4 from Act IV.
public static partial class WeCards
{
    public static IReadOnlyList<BnbCard> Rares()
    {
        // Feed
        var banquet = Rare("we_banquet", "Banquet", DeedTag, 3, "Deal 20 damage. Feed 8. Exhaust.", Fed(Strike(20), 8), 1,
            tags: Exhausts);
        var redHarvest = Rite("we_red_harvest", "Red Harvest", 2, "Whenever an enemy dies, Feed 5.", WeRites.RedHarvest, "rare", 2);
        var insatiable = Rite("we_insatiable", "Insatiable", 1, "Your Feed heals 1 more.", WeRites.Insatiable, "rare", 2);
        var overflowingCup = Rare("we_overflowing_cup", "Overflowing Cup", WorkingTag, 0, "Double your Surplus. Exhaust.",
            SetCounter(Surplus, MinOf(Cap, Mul(Counter(Surplus), 2))), 3, tags: Exhausts);
        var glut = Rare("we_glut", "Glut", DeedTag, 2, "Spend all your Surplus. Deal 3 damage for each.", Glut(3), 3);
        var veinOfTheWorld = Rite("we_vein_of_the_world", "Vein of the World", 2,
            "Whenever you Feed, deal that much damage to a random enemy.", WeRites.VeinOfTheWorld, "rare", 4);

        // Swarm
        var hiveOfNight = Rare("we_hive_of_night", "Hive of Night", RiteTag, 3, "Gain 1 bat for this fight. It arrives full.",
            GainABat(), 1);
        var feastOfMany = Rare("we_feast_of_many", "Feast of Many", DeedTag, 2,
            "Deal 3 damage once for each bat. Feed 1 for each hit that got through.", PerBat(Fed(Strike(3), 1)), 2);
        var oneCloud = Rare("we_one_cloud", "One Cloud", WorkingTag, 2,
            "Until your next turn, the first time a bat dies, you Take Wing for free.", Apply(OneCloudWaiting, 1, You), 2);
        var thousandWings = Rite("we_thousand_wings", "Thousand Wings", 2, "Cards that count your bats count 2 more.",
            WeRites.ThousandWings, "rare", 3);
        var swarmOfTheDeadGod = Rite("we_swarm_of_the_dead_god", "Swarm of the Dead God", 3,
            "At the end of your turn, deal 1 damage to ALL enemies once for each bat.", WeRites.SwarmOfTheDeadGod, "rare", 3);
        var blackSky = Rare("we_black_sky", "Black Sky", DeedTag, 3, "Deal 4 damage to ALL enemies once for each bat. Exhaust.",
            PerBat(ForEachEnemy(Strike(4, It))), 4, tags: Exhausts);

        // Clay
        var slaughteredGod = Rite("we_the_slaughtered_god", "The Slaughtered God", 2,
            "At the start of your turn, lose 3 HP and gain 1 Energy.", WeRites.SlaughteredGod, "rare", 1);
        var burnTheTools = Rare("we_burn_the_tools", "Burn the Tools", DeedTag, 1, "Lose 8 HP. Deal 30 damage.",
            Seq(LoseHp(8), Strike(30)), 1, tags: Blood);
        var clayRemembers = Rare("we_clay_remembers", "Clay Remembers", DeedTag, 2,
            "Deal damage equal to the HP you lost this fight (max 40). Exhaust.", Strike(MinOf(Counter(LostThisFight), C(40))), 2,
            tags: Exhausts);
        var heartDrum = Rite("we_heart_drum", "Heart Drum", 1, "Whenever you lose HP on your turn, draw 1 card (at most 3 each turn).",
            WeRites.HeartDrum, "rare", 2);
        var strikeAgainstTheGods = Rite("we_strike_against_the_gods", "Strike Against the Gods", 2,
            "Cards that make you lose HP cost 1 less.", WeRites.StrikeAgainstTheGods, "rare", 3);
        var lentToTheClay = Rite("we_lent_to_the_clay", "Lent to the Clay", 3,
            "At the start of your turn, Feed the HP you lost during your last turn.", WeRites.LentToTheClay, "rare", 4);

        // Shades
        var sevenfoldDark = Rare("we_sevenfold_dark", "Sevenfold Dark", DeedTag, 2,
            "Deal 5 damage. Repeat once for each Shade (max 6).", Sevenfold(5), 1);
        var houseOfDust = Rite("we_house_of_dust", "House of Dust", 2, "Whenever a bat dies, gain 1 more Shade and draw 1 card.",
            WeRites.HouseOfDust, "rare", 1);
        var clothedLikeBirds = Rite("we_clothed_like_birds", "Clothed Like Birds", 2,
            "At the end of your turn, deal 3 damage to a random enemy for each missing bat.", WeRites.ClothedLikeBirds, "rare", 2);
        var dustTheirFood = Rare("we_dust_their_food", "Dust Their Food", WorkingTag, 2, "Spend all Shades. Feed 5 for each. Exhaust.",
            DustTheirFood(5), 2, tags: Exhausts);
        var sevenGates = Rare("we_through_the_seven_gates", "Through the Seven Gates", WorkingTag, 1,
            "Your bats die until one is left. For each, gain 1 Energy and draw 1 card. Exhaust.", SevenGates(0), 3,
            tags: BloodExhaust);
        var returnFromBelow = Rare("we_return_from_below", "Return from Below", WorkingTag, 2,
            "Spend all Shades. For every 2, a dead bat comes back full.", ReturnFromBelow(), 3);
        var ghostRemains = Rite("we_the_ghost_remains", "The Ghost Remains", 3, "Dead bats still count for your draw.",
            WeRites.GhostRemains, "rare", 4);

        return
        [
            banquet, banquet.Upgraded("Deal 28 damage. Feed 12. Exhaust.", Fed(Strike(28), 12)),
            redHarvest, redHarvest.Upgraded("Whenever an enemy dies, Feed 8.", InstallRite(WeRites.RedHarvestPlus)),
            insatiable, insatiable.Upgraded("Your Feed heals 1 more. When played, draw 2 cards.",
                Seq(InstallRite(WeRites.Insatiable), Draw(2))),
            overflowingCup, overflowingCup.Upgraded("Retain. Double your Surplus. Exhaust.", retainInHand: true),
            glut, glut.Upgraded("Spend all your Surplus. Deal 4 damage for each.", Glut(4)),
            veinOfTheWorld, veinOfTheWorld.Upgraded("Whenever you Feed, deal that much damage to ALL enemies.",
                InstallRite(WeRites.VeinOfTheWorldPlus)),
            hiveOfNight, hiveOfNight.Upgraded("Gain 1 bat for this fight. It arrives full. Draw 2 cards.", Seq(GainABat(), Draw(2))),
            feastOfMany, feastOfMany.Upgraded("Deal 4 damage once for each bat. Feed 1 for each hit that got through.",
                PerBat(Fed(Strike(4), 1))),
            oneCloud, oneCloud.Upgraded("Retain. Until your next turn, the first time a bat dies, you Take Wing for free.",
                retainInHand: true),
            thousandWings, thousandWings.Upgraded("Cards that count your bats count 3 more.", InstallRite(WeRites.ThousandWingsPlus)),
            swarmOfTheDeadGod, swarmOfTheDeadGod.Upgraded(
                "At the end of your turn, deal 1 damage to ALL enemies once for each bat, and gain 1 Block for each bat.",
                InstallRite(WeRites.SwarmOfTheDeadGodPlus)),
            blackSky, blackSky.Upgraded("Deal 5 damage to ALL enemies once for each bat. Exhaust.", PerBat(ForEachEnemy(Strike(5, It)))),
            slaughteredGod, slaughteredGod.Upgraded("At the start of your turn, lose 3 HP, gain 1 Energy and draw 1 card.",
                InstallRite(WeRites.SlaughteredGodPlus)),
            burnTheTools, burnTheTools.Upgraded("Lose 8 HP. Deal 40 damage.", Seq(LoseHp(8), Strike(40))),
            clayRemembers, clayRemembers.Upgraded("Deal damage equal to the HP you lost this fight (max 60). Exhaust.",
                Strike(MinOf(Counter(LostThisFight), C(60)))),
            heartDrum, heartDrum.Upgraded("Whenever you lose HP on your turn, draw 1 card (at most 4 each turn).",
                InstallRite(WeRites.HeartDrumPlus)),
            strikeAgainstTheGods, strikeAgainstTheGods.Upgraded("Cards that make you lose HP cost 1 less. When played, draw 2 cards.",
                Seq(InstallRite(WeRites.StrikeAgainstTheGods), Draw(2))),
            lentToTheClay, lentToTheClay.Upgraded("At the start of your turn, Feed the HP you lost during your last turn, plus 3.",
                InstallRite(WeRites.LentToTheClayPlus)),
            sevenfoldDark, sevenfoldDark.Upgraded("Deal 7 damage. Repeat once for each Shade (max 6).", Sevenfold(7)),
            houseOfDust, houseOfDust.Upgraded("Whenever a bat dies, gain 1 more Shade, draw 1 card and gain 3 Block.",
                InstallRite(WeRites.HouseOfDustPlus)),
            clothedLikeBirds, clothedLikeBirds.Upgraded("At the end of your turn, deal 4 damage to a random enemy for each missing bat.",
                InstallRite(WeRites.ClothedLikeBirdsPlus)),
            dustTheirFood, dustTheirFood.Upgraded("Spend all Shades. Feed 7 for each. Exhaust.", DustTheirFood(7)),
            sevenGates, sevenGates.Upgraded(
                "Your bats die until one is left. For each, gain 1 Energy, draw 1 card and gain 5 Block. Exhaust.", SevenGates(5)),
            returnFromBelow, returnFromBelow.Upgraded("Spend all Shades. For every 2, a dead bat comes back full.", cost: 1),
            ghostRemains, ghostRemains.Upgraded("Dead bats still count for your draw. When played, gain 2 Shades.",
                Seq(InstallRite(WeRites.GhostRemains), GainShades(2))),
        ];
    }

    private const string Spent = "we_spent";

    // "Spend all your Surplus. Deal N damage for each."
    private static CombatNodeModel Glut(int per) =>
        Seq(SetCounter(Spent, Counter(Surplus)),
            SetCounter(Surplus, C(0)),
            If(CounterAtLeast(Spent, 1), Strike(Mul(Counter(Spent), per))));

    // A bat gained for the fight: the maximum and the HP grow by one bat in one step (it arrives full), then the count
    // rises — the front bat stays where it was, so nothing died and nothing came back (audit 2026-12-05: a raise,
    // then a heal, re-split a hurt swarm in between and read as a bat dying, Shade included).
    private static CombatNodeModel GainABat()
    {
        return Seq(
            SetCounter(Spent, CombatAmountSpec.Binary("div", new CombatAmountSpec("maxHealth", SelectorKey: You),
                new CombatAmountSpec("segmentsValue", ReadId: nameof(SegmentField.Count)))),
            new CombatNodeModel("raiseMaxHealth", You, Counter(Spent)),
            InstallRite(HiveBat));
    }

    private static CombatNodeModel Sevenfold(int damage) =>
        Seq(Strike(damage), WeKeywords.Repeat(MinOf(Own(Shades), C(6)), Strike(damage)));

    // "Spend all Shades. Feed N for each." The Feed's own bonuses apply once.
    private static CombatNodeModel DustTheirFood(int per) =>
        Seq(SetCounter(Spent, Own(Shades)),
            If(CounterAtLeast(Spent, 1), Seq(
                new CombatNodeModel("removeStatus", You, StatusId: Shades),
                FeedNow(MaxOf(C(0), Plus(Mul(Counter(Spent), per), FeedOf(0, attack: false)))))));

    // "Your bats die until one is left. For each, …": everything above the first bat's top is paid.
    private static CombatNodeModel SevenGates(int blockEach) =>
        Seq(SetCounter(Spent, Minus(Living, C(1))),
            If(CounterAtLeast(Spent, 1), Seq(
                LoseHp(MaxOf(C(0), Minus(new CombatAmountSpec("currentHealth", SelectorKey: You),
                    CombatAmountSpec.Binary("div", new CombatAmountSpec("maxHealth", SelectorKey: You),
                        new CombatAmountSpec("segmentsValue", ReadId: nameof(SegmentField.Count)))))),
                new CombatNodeModel("gainResource", You, Counter(Spent), Energy.value),
                DrawN(Counter(Spent)),
                blockEach == 0 ? Seq() : Block(Mul(Counter(Spent), blockEach)))));

    // "Spend all Shades. For every 2, a dead bat comes back full": healed up to the top of the bats it brings back.
    private static CombatNodeModel ReturnFromBelow()
    {
        var count = new CombatAmountSpec("segmentsValue", ReadId: nameof(SegmentField.Count));
        var max = new CombatAmountSpec("maxHealth", SelectorKey: You);
        var back = MinOf(Missing, Div(Own(Shades), 2));
        var top = CombatAmountSpec.Binary("div", CombatAmountSpec.Binary("mul", Plus(Living, Counter(Spent)), max), count);
        return Seq(
            SetCounter(Spent, back),
            new CombatNodeModel("removeStatus", You, StatusId: Shades),
            If(CounterAtLeast(Spent, 1),
                new CombatNodeModel("heal", You, MaxOf(C(0), Minus(top, new CombatAmountSpec("currentHealth", SelectorKey: You))))));
    }
}
