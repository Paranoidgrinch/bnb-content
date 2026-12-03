using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Cards.CardAuthoring;

namespace BnbContent.Converter.Zauberlehrling;

// The Sorcerer's Apprentice's own cards (zauberlehrling_master.md §3, v0.4): the four starters, 20 Common, 35 Uncommon
// and 25 Rare on five axes (Brooms, Momentum, Buckets, Rising Water, Sweepings). The canon's names and rules; its
// numbers are BALANCE DRAFTS, and the upgrades follow the game's upgrade rules (+50 %, facets). Card ids are zl_*, so
// the shelved Apprentice's ap_* cards stay restorable.
public static class ZlCards
{
    public const string CharacterTag = "sorcerers_apprentice";

    public static string Self(string cardId) => "self_" + cardId.TrimEnd('+');

    private static BnbCard Card(
        string id, string name, string type, int cost, string text, CombatNodeModel program,
        string rarity = "starter", int act = 1, IReadOnlyList<string>? tags = null, bool retain = false) =>
        new(id, name, type, cost, text, program, Rarity: rarity, Act: act, Tags: [CharacterTag, Self(id), .. tags ?? []],
            RetainInHand: retain);

    // ── the line of brooms in a card's program ────────────────────────────────────────────────────────────

    private static CombatNodeModel Broom(BroomMove move, int amount = 0, int times = 1) =>
        Broom(move, CombatAmountSpec.FromConst(amount), times);

    private static CombatNodeModel Broom(BroomMove move, CombatAmountSpec amount, int times = 1) =>
        new("broom", You, amount, BroomMove: move.ToString(), Times: times);

    private static CombatAmountSpec Read(BroomField field) => new("broomValue", ReadId: field.ToString());

    // "with N or more brooms", "if you have a bucket": a test on the line.
    private static CombatConditionSpec AtLeast(BroomField field, int value) =>
        new("compare", You, "broomValue", ComparisonOperator.GreaterOrEqual, value, field.ToString());

    private static CombatConditionSpec IntendsAttack(string who = Target) => new("intends", who, Id: nameof(IntentKind.Attack));

    // "If it kills": the struck target is no longer alive ("downed" never reads true: a dead target is not resolved).
    private static CombatNodeModel IfKilled(CombatNodeModel then) => If(new CombatConditionSpec("isAlive", Target), Seq(), then);

    // "Strike +N" (N = 0: "Strike."), Times times.
    private static CombatNodeModel Strike(int bonus = 0, int times = 1) => Broom(BroomMove.Strike, bonus, times);

    private static CombatNodeModel Momentum(BroomMove who, int amount) => Broom(who, amount);

    private static CombatNodeModel Puddles(int amount) => Broom(BroomMove.Puddles, amount);

    private static CombatNodeModel Animate(int extraMomentum = 0, int times = 1) => Broom(BroomMove.Animate, extraMomentum, times);

    private static CombatAmountSpec YourBlock =>
        new("defensivePool", SelectorKey: You, ReadId: StandardCombatIds.BlockDefensivePool.value);

    private static CombatAmountSpec Half(CombatAmountSpec a) => CombatAmountSpec.Binary("div", a, CombatAmountSpec.FromConst(2));

    private static CombatAmountSpec Plus(CombatAmountSpec a, int b) => CombatAmountSpec.Binary("add", a, CombatAmountSpec.FromConst(b));

    private static CombatAmountSpec CurrentEnergy => new("currentResource", SelectorKey: You, ReadId: Energy.value);

    private static CombatNodeModel ForEachEnemy(CombatNodeModel body) => new("forEachTarget", AllEnemies, Children: [body]);

    private const string Sweepings = ZlKeywords.Sweepings;
    private const string Doused = ZlKeywords.Doused;
    private const string It = "iterationTarget";
    private static readonly string[] Exhausts = [ExhaustTag];

    // ── starter (§3.1) ───────────────────────────────────────────────────────────────────────────────────

    private static readonly BnbCard Shoo = Card(
        "zl_shoo", "Shoo!", DeedTag, 1, "Strike +3.", Strike(3));

    private static readonly BnbCard HoldThePail = Card(
        "zl_hold_the_pail", "Hold the Pail", WorkingTag, 1, "Gain 5 Block.", Block(5));

    private static readonly BnbCard WalleWalle = Card(
        "zl_walle_walle", "Walle! Walle!", WorkingTag, 1, "Animate a broom.", Animate());

    private static CombatNodeModel WringOutProgram() =>
        Seq(Broom(BroomMove.RemoveAllPuddles), Damage(Read(BroomField.PuddlesRemoved), AllEnemies));

    private static readonly BnbCard WringOut = Card(
        "zl_wring_out", "Wring Out", WorkingTag, 1,
        "Remove all Puddles. Deal that much damage to ALL enemies.", WringOutProgram());

    public static IReadOnlyList<BnbCard> Starter() =>
    [
        Shoo, Shoo.Upgraded("Strike +5.", Strike(5)),
        HoldThePail, HoldThePail.Upgraded("Gain 8 Block.", Block(8)),
        WalleWalle, WalleWalle.Upgraded("Animate a broom with 2 more Momentum.", Animate(2)),
        WringOut, WringOut.Upgraded("Remove all Puddles. Deal that much damage to ALL enemies.", cost: 0),
    ];

    public static IReadOnlyList<string> StarterDeck =>
    [
        Shoo.Id, Shoo.Id, Shoo.Id, Shoo.Id,
        HoldThePail.Id, HoldThePail.Id, HoldThePail.Id, HoldThePail.Id,
        WalleWalle.Id, WringOut.Id,
    ];

    // ── Commons (§3.2), four on each of the five axes ─────────────────────────────────────────────────────

    private static BnbCard Common(string id, string name, string type, int cost, string text, CombatNodeModel program) =>
        Card(id, name, type, cost, text, program, rarity: "common");

    public static IReadOnlyList<BnbCard> Commons()
    {
        // Many Brooms
        var spareBroom = Common("zl_spare_broom", "Spare Broom", WorkingTag, 1,
            "Animate a broom. Draw 1 card.", Seq(Animate(), Draw(1)));
        var cleanCorners = Common("zl_clean_corners", "Clean Corners", DeedTag, 1,
            "Every broom strikes.", Broom(BroomMove.StrikeEvery));
        var manyHands = Common("zl_many_hands", "Many Hands", WorkingTag, 0,
            "Every broom gains 1 Momentum.", Momentum(BroomMove.MomentumEvery, 1));
        var broomCupboard = Common("zl_broom_cupboard", "Broom Cupboard", WorkingTag, 1,
            "Gain 3 Block for each broom.", Block(Times(Read(BroomField.Brooms), 3)));

        // Momentum
        var swat = Common("zl_swat", "Swat", DeedTag, 0,
            "Deal 3 damage. Your front broom gains 1 Momentum.", Seq(Damage(3), Momentum(BroomMove.MomentumFront, 1)));
        var beatTheRug = Common("zl_beat_the_rug", "Beat the Rug", DeedTag, 1,
            "Strike twice.", Strike(times: 2));
        var elbowGrease = Common("zl_elbow_grease", "Elbow Grease", WorkingTag, 1,
            "Your front broom gains 3 Momentum.", Momentum(BroomMove.MomentumFront, 3));
        var soapsuds = Common("zl_soapsuds", "Soapsuds", WorkingTag, 1,
            "Your front broom is Soaked. Draw 2 cards.", Seq(Broom(BroomMove.SoakFront), Draw(2)));

        // Buckets
        var pailAndLadle = Common("zl_pail_and_ladle", "Pail and Ladle", WorkingTag, 1,
            "Gain 6 Block. Remove 2 Puddles.", Seq(Block(6), Puddles(-2)));
        var wetMop = Common("zl_wet_mop", "Wet Mop", DeedTag, 1,
            "Strike. Gain 4 Block.", Seq(Strike(), Block(4)));
        var washtub = Common("zl_washtub", "Washtub", WorkingTag, 2,
            "Gain 12 Block. Every other broom gains 1 Momentum.", Seq(Block(12), Momentum(BroomMove.MomentumOthers, 1)));
        var slosh = Common("zl_slosh", "Slosh", DeedTag, 1,
            "Tip out your front bucket. Deal damage equal to its water.",
            Seq(Broom(BroomMove.TipOutFront), Damage(Read(BroomField.WaterTipped))));

        // Rising Water
        var mopUp = Common("zl_mop_up", "Mop Up", WorkingTag, 0,
            "Remove 3 Puddles. Draw 1 card.", Seq(Puddles(-3), Draw(1)));
        var fillTheBasin = Common("zl_fill_the_basin", "Fill the Basin", WorkingTag, 0,
            "Add 3 Puddles. Every broom gains 1 Momentum.", Seq(Puddles(3), Momentum(BroomMove.MomentumEvery, 1)));
        var splash = Common("zl_splash", "Splash", DeedTag, 1,
            "Deal 6 damage. Apply Doused.", Seq(Damage(6), Apply(Doused, 1)));
        var dishwater = Common("zl_dishwater", "Dishwater", DeedTag, 1,
            "Deal damage equal to twice your Puddles.", Damage(Times(Read(BroomField.Puddles), 2)));

        // Sweepings
        var intoTheDustpan = Common("zl_into_the_dustpan", "Into the Dustpan", DeedTag, 1,
            "Strike. Apply 4 Sweepings.", Seq(Strike(), Apply(Sweepings, 4)));
        var dustUp = Common("zl_dust_up", "Dust Up", DeedTag, 1,
            "Your front broom strikes ALL enemies. Apply 2 Sweepings to ALL enemies.",
            Seq(Broom(BroomMove.StrikeAll), Apply(Sweepings, 2, AllEnemies)));
        var cobwebs = Common("zl_cobwebs", "Cobwebs", WorkingTag, 0,
            "Apply 3 Sweepings. Draw 1 card.", Seq(Apply(Sweepings, 3), Draw(1)));
        var brushOff = Common("zl_brush_off", "Brush Off", DeedTag, 1,
            "Deal 7 damage. Apply 2 Sweepings.", Seq(Damage(7), Apply(Sweepings, 2)));

        return
        [
            spareBroom, spareBroom.Upgraded("Animate a broom with 2 more Momentum. Draw 1 card.", Seq(Animate(2), Draw(1))),
            cleanCorners, cleanCorners.Upgraded("Every broom strikes +2.", Broom(BroomMove.StrikeEvery, 2)),
            manyHands, manyHands.Upgraded("Every broom gains 1 Momentum. Your front broom gains 1 more.",
                Seq(Momentum(BroomMove.MomentumEvery, 1), Momentum(BroomMove.MomentumFront, 1))),
            broomCupboard, broomCupboard.Upgraded("Retain. Gain 4 Block for each broom.",
                Block(Times(Read(BroomField.Brooms), 4)), retainInHand: true),
            swat, swat.Upgraded("Deal 4 damage. Your front broom gains 2 Momentum.",
                Seq(Damage(4), Momentum(BroomMove.MomentumFront, 2))),
            beatTheRug, beatTheRug.Upgraded("Strike three times.", Strike(times: 3)),
            elbowGrease, elbowGrease.Upgraded("Your front broom gains 5 Momentum.", Momentum(BroomMove.MomentumFront, 5)),
            soapsuds, soapsuds.Upgraded("Your front broom is Soaked. Draw 3 cards.", Seq(Broom(BroomMove.SoakFront), Draw(3))),
            pailAndLadle, pailAndLadle.Upgraded("Gain 9 Block. Remove 3 Puddles.", Seq(Block(9), Puddles(-3))),
            wetMop, wetMop.Upgraded("Strike +2. Gain 6 Block.", Seq(Strike(2), Block(6))),
            washtub, washtub.Upgraded("Gain 18 Block. Every other broom gains 1 Momentum.",
                Seq(Block(18), Momentum(BroomMove.MomentumOthers, 1))),
            slosh, slosh.Upgraded("Tip out your front bucket. Deal damage equal to its water.", cost: 0),
            mopUp, mopUp.Upgraded("Remove 5 Puddles. Draw 1 card.", Seq(Puddles(-5), Draw(1))),
            fillTheBasin, fillTheBasin.Upgraded("Add 3 Puddles. Every broom gains 2 Momentum.",
                Seq(Puddles(3), Momentum(BroomMove.MomentumEvery, 2))),
            splash, splash.Upgraded("Deal 9 damage. Apply Doused.", Seq(Damage(9), Apply(Doused, 1))),
            dishwater, dishwater.Upgraded("Deal damage equal to three times your Puddles.",
                Damage(Times(Read(BroomField.Puddles), 3))),
            intoTheDustpan, intoTheDustpan.Upgraded("Strike +2. Apply 6 Sweepings.", Seq(Strike(2), Apply(Sweepings, 6))),
            dustUp, dustUp.Upgraded("Your front broom strikes ALL enemies. Apply 3 Sweepings to ALL enemies.",
                Seq(Broom(BroomMove.StrikeAll), Apply(Sweepings, 3, AllEnemies))),
            cobwebs, cobwebs.Upgraded("Apply 5 Sweepings. Draw 1 card.", Seq(Apply(Sweepings, 5), Draw(1))),
            brushOff, brushOff.Upgraded("Deal 10 damage. Apply 3 Sweepings.", Seq(Damage(10), Apply(Sweepings, 3))),
        ];
    }

    // ── Uncommons (§3.3), seven on each axis ──────────────────────────────────────────────────────────────

    private static BnbCard Uncommon(string id, string name, string type, int cost, string text, CombatNodeModel program,
        int act = 1, IReadOnlyList<string>? tags = null) =>
        Card(id, name, type, cost, text, program, rarity: "uncommon", act: act, tags: tags);

    public static IReadOnlyList<BnbCard> Uncommons()
    {
        // Many Brooms
        var hatchet = Uncommon("zl_the_hatchet", "The Hatchet", WorkingTag, 1,
            "Split your front broom in two, each with half its Momentum.", Broom(BroomMove.SplitHalf));
        var freshBristles = Uncommon("zl_fresh_bristles", "Fresh Bristles", RiteTag, 1,
            "Brooms you animate or split start with 2 more Momentum.", Apply(ZlKeywords.FreshBristles, 2, You));
        var moreWater = Uncommon("zl_more_water", "More Water!", WorkingTag, 1,
            "Animate 2 brooms. Add 3 Puddles.", Seq(Animate(times: 2), Puddles(3)));
        var topToBottom = Uncommon("zl_top_to_bottom", "Top to Bottom", DeedTag, 2,
            "Every broom strikes twice.", Broom(BroomMove.StrikeEvery, 0, 2), act: 2);
        var flyingBristles = Uncommon("zl_flying_bristles", "Flying Bristles", DeedTag, 1,
            "Deal 2 damage to ALL enemies for each broom.", Damage(Times(Read(BroomField.Brooms), 2), AllEnemies));
        var headCount = Uncommon("zl_head_count", "Head Count", WorkingTag, 1,
            "Draw 2 cards. With 4 or more brooms, gain 1 Energy.",
            Seq(Draw(2), If(AtLeast(BroomField.Brooms, 4), Energy_(1))));
        var lineUp = Uncommon("zl_line_up", "Line Up", WorkingTag, 0,
            "Your strongest broom moves to the front. Draw 1 card.",
            Seq(Broom(BroomMove.MoveStrongestFront), Draw(1)));

        // Momentum
        var fasterAndFaster = Uncommon("zl_faster_and_faster", "Faster and Faster", RiteTag, 1,
            "Brooms gain 2 Momentum when they sweep, not 1.", Apply(ZlKeywords.FasterAndFaster, 1, You), act: 2);
        var heavyHandle = Uncommon("zl_heavy_handle", "Heavy Handle", DeedTag, 2,
            "Strike for double.", Broom(BroomMove.StrikeMultiplied, 2));
        var passTheHandle = Uncommon("zl_pass_the_handle", "Pass the Handle", WorkingTag, 0,
            "Every other broom gives 1 Momentum to your front broom.", Broom(BroomMove.GiveFront, 1));
        var wontStandStill = Uncommon("zl_wont_stand_still", "Won't Stand Still", WorkingTag, 1,
            "Your front broom becomes Restless. Exhaust.", Broom(BroomMove.RestlessFront), tags: Exhausts);
        var rapOnTheKnuckles = Uncommon("zl_rap_on_the_knuckles", "Rap on the Knuckles", DeedTag, 1,
            "Strike. If the enemy intends to attack, strike again.", Seq(Strike(), If(IntendsAttack(), Strike())));
        var runawayBroom = Uncommon("zl_runaway_broom", "Runaway Broom", DeedTag, 1,
            "Strike +8. Your front broom loses 3 Momentum.", Seq(Strike(8), Momentum(BroomMove.MomentumFront, -3)));
        var wettedBristles = Uncommon("zl_wetted_bristles", "Wetted Bristles", WorkingTag, 1,
            "Every broom is Soaked. Add 2 Puddles.", Seq(Broom(BroomMove.SoakEvery), Puddles(2)), act: 2);

        // Buckets
        var stehe = Uncommon("zl_stehe_stehe", "Stehe! Stehe!", WorkingTag, 1,
            "Every broom becomes a bucket.", Broom(BroomMove.BucketEvery));
        var brimful = Uncommon("zl_brimful", "Brimful", WorkingTag, 1,
            "Double the water in your front bucket.", Block(Read(BroomField.FrontWater)));
        var topUp = Uncommon("zl_top_up", "Top Up", WorkingTag, 0,
            "If you have a bucket, gain 5 Block.", If(AtLeast(BroomField.Buckets, 1), Block(5)));
        var splashBack = Uncommon("zl_splash_back", "Splash Back", WorkingTag, 1,
            "Gain 6 Block. Every enemy that intends to attack is Doused.",
            Seq(Block(6), ForEachEnemy(If(IntendsAttack(It), Apply(Doused, 1, It)))));
        var ladleOut = Uncommon("zl_ladle_out", "Ladle Out", DeedTag, 1,
            "Deal damage equal to half your Block.", Damage(Half(YourBlock)));
        var hoops = Uncommon("zl_hoops_and_staves", "Hoops and Staves", RiteTag, 1,
            "A bucket that would break empties instead. Its broom stays.", InstallRite(ZlKeywords.HoopsAndStaves), act: 2);
        var bucketLine = Uncommon("zl_bucket_line", "Bucket Line", WorkingTag, 1,
            "Your two front brooms become buckets. Each holds 4 more.", Broom(BroomMove.BucketFront, 4, 2));

        // Rising Water
        var letItRise = Uncommon("zl_let_it_rise", "Let It Rise", RiteTag, 1,
            "When the Overflow comes, every broom gains 3 Momentum.", Apply(ZlKeywords.LetItRise, 3, You));
        var cloudburst = Uncommon("zl_cloudburst", "Cloudburst", WorkingTag, 1,
            "Apply Doused to ALL enemies. Add 5 Puddles.", Seq(Apply(Doused, 1, AllEnemies), Puddles(5)));
        var drySocks = Uncommon("zl_dry_socks", "Dry Socks", RiteTag, 1,
            "After each Overflow, heal 4 HP.", Apply(ZlKeywords.DrySocks, 4, You));
        var brimmingOver = Uncommon("zl_brimming_over", "Brimming Over", WorkingTag, 2,
            "The Overflow comes now. Exhaust.", Broom(BroomMove.Overflow), act: 2, tags: Exhausts);
        var undertow = Uncommon("zl_undertow", "Undertow", DeedTag, 1,
            "Deal 8 damage. With 5 or more Puddles, deal it to ALL enemies.",
            If(AtLeast(BroomField.Puddles, 5), Damage(8, AllEnemies), Damage(8)));
        var ankleDeep = Uncommon("zl_ankle_deep", "Ankle Deep", WorkingTag, 0,
            "Gain Block equal to your Puddles.", Block(Read(BroomField.Puddles)));
        var bailWater = Uncommon("zl_bail_water", "Bail Water", WorkingTag, 1,
            "Remove up to 5 Puddles. Gain 2 Block for each.",
            Seq(Puddles(-5), Block(Times(Read(BroomField.PuddlesRemoved), 2))));

        // Sweepings
        var dustpanAndBrush = Uncommon("zl_dustpan_and_brush", "Dustpan and Brush", RiteTag, 1,
            "Whenever a broom strikes, apply 1 Sweepings.", Apply(ZlKeywords.DustpanAndBrush, 1, You));
        var cleanSweep = Uncommon("zl_clean_sweep", "Clean Sweep", DeedTag, 1,
            "Strike. If it kills, gain 1 Energy and draw 1 card.", Seq(Strike(), IfKilled(Seq(Energy_(1), Draw(1)))));
        var underTheRug = Uncommon("zl_under_the_rug", "Under the Rug", WorkingTag, 1,
            "Double an enemy's Sweepings.", If(HasStacks(Sweepings), Apply(Sweepings, Stacks(Sweepings))), act: 2);
        var pileItUp = Uncommon("zl_pile_it_up", "Pile It Up", DeedTag, 1,
            "Deal damage equal to the enemy's Sweepings.", Damage(Stacks(Sweepings)));
        var dustSheet = Uncommon("zl_dust_sheet", "Dust Sheet", WorkingTag, 1,
            "Gain 6 Block. Apply 2 Sweepings to ALL enemies.", Seq(Block(6), Apply(Sweepings, 2, AllEnemies)));
        var dustDevil = Uncommon("zl_dust_devil", "Dust Devil", DeedTag, 2,
            "Deal 3 damage to ALL enemies three times. Each hit applies 1 Sweepings.",
            Repeat(3, Seq(Damage(3, AllEnemies), Apply(Sweepings, 1, AllEnemies))), act: 2);
        var shakeTheRug = Uncommon("zl_shake_the_rug", "Shake the Rug", DeedTag, 1,
            "Strike. Apply Sweepings equal to your front broom's Momentum.",
            Seq(Strike(), Apply(Sweepings, Read(BroomField.FrontMomentum))));

        return
        [
            hatchet, hatchet.Upgraded("Split your front broom in two, each with half its Momentum.", cost: 0),
            freshBristles, freshBristles.Upgraded("Brooms you animate or split start with 3 more Momentum.",
                Apply(ZlKeywords.FreshBristles, 3, You)),
            moreWater, moreWater.Upgraded("Animate 3 brooms. Add 3 Puddles.", Seq(Animate(times: 3), Puddles(3))),
            topToBottom, topToBottom.Upgraded("Every broom strikes three times.", Broom(BroomMove.StrikeEvery, 0, 3)),
            flyingBristles, flyingBristles.Upgraded("Deal 3 damage to ALL enemies for each broom.",
                Damage(Times(Read(BroomField.Brooms), 3), AllEnemies)),
            headCount, headCount.Upgraded("Draw 2 cards. With 3 or more brooms, gain 1 Energy.",
                Seq(Draw(2), If(AtLeast(BroomField.Brooms, 3), Energy_(1)))),
            lineUp, lineUp.Upgraded("Your strongest broom moves to the front and gains 2 Momentum. Draw 1 card.",
                Seq(Broom(BroomMove.MoveStrongestFront), Momentum(BroomMove.MomentumFront, 2), Draw(1))),
            fasterAndFaster, fasterAndFaster.Upgraded("Sweeps give brooms 2 Momentum, not 1. Every broom gains 1 now.",
                Seq(Apply(ZlKeywords.FasterAndFaster, 1, You), Momentum(BroomMove.MomentumEvery, 1))),
            heavyHandle, heavyHandle.Upgraded("Strike for triple.", Broom(BroomMove.StrikeMultiplied, 3)),
            passTheHandle, passTheHandle.Upgraded("Every other broom gives 2 Momentum to your front broom.",
                Broom(BroomMove.GiveFront, 2)),
            wontStandStill, wontStandStill.Upgraded("Your front broom becomes Restless and gains 2 Momentum. Exhaust.",
                Seq(Broom(BroomMove.RestlessFront), Momentum(BroomMove.MomentumFront, 2))),
            rapOnTheKnuckles, rapOnTheKnuckles.Upgraded("Strike +2. If the enemy intends to attack, strike +2 again.",
                Seq(Strike(2), If(IntendsAttack(), Strike(2)))),
            runawayBroom, runawayBroom.Upgraded("Strike +12. Your front broom loses 3 Momentum.",
                Seq(Strike(12), Momentum(BroomMove.MomentumFront, -3))),
            wettedBristles, wettedBristles.Upgraded("Every broom is Soaked. Add 2 Puddles.", cost: 0),
            stehe, stehe.Upgraded("Every broom becomes a bucket. Each holds 3 more.", Broom(BroomMove.BucketEvery, 3)),
            brimful, brimful.Upgraded("Double the water in your front bucket.", cost: 0),
            topUp, topUp.Upgraded("If you have a bucket, gain 7 Block.", If(AtLeast(BroomField.Buckets, 1), Block(7))),
            splashBack, splashBack.Upgraded("Gain 9 Block. Every enemy that intends to attack is Doused.",
                Seq(Block(9), ForEachEnemy(If(IntendsAttack(It), Apply(Doused, 1, It))))),
            ladleOut, ladleOut.Upgraded("Deal damage equal to half your Block, +4.", Damage(Plus(Half(YourBlock), 4))),
            hoops, hoops.Upgraded("Buckets that would break empty instead and stay. New buckets hold 2 more.",
                InstallRite(ZlKeywords.HoopsAndStavesPlus)),
            bucketLine, bucketLine.Upgraded("Your two front brooms become buckets. Each holds 6 more.",
                Broom(BroomMove.BucketFront, 6, 2)),
            letItRise, letItRise.Upgraded("When the Overflow comes, every broom gains 5 Momentum.",
                Apply(ZlKeywords.LetItRise, 5, You)),
            cloudburst, cloudburst.Upgraded("Apply Doused to ALL enemies. Add 5 Puddles.", cost: 0),
            drySocks, drySocks.Upgraded("After each Overflow, heal 6 HP.", Apply(ZlKeywords.DrySocks, 6, You)),
            brimmingOver, brimmingOver.Upgraded("The Overflow comes now. Exhaust.", cost: 1),
            undertow, undertow.Upgraded("Deal 12 damage. With 5 or more Puddles, deal it to ALL enemies.",
                If(AtLeast(BroomField.Puddles, 5), Damage(12, AllEnemies), Damage(12))),
            ankleDeep, ankleDeep.Upgraded("Gain Block equal to your Puddles, +3.", Block(Plus(Read(BroomField.Puddles), 3))),
            bailWater, bailWater.Upgraded("Remove up to 5 Puddles. Gain 3 Block for each.",
                Seq(Puddles(-5), Block(Times(Read(BroomField.PuddlesRemoved), 3)))),
            dustpanAndBrush, dustpanAndBrush.Upgraded("Whenever a broom strikes, apply 1 Sweepings. Apply 3 to ALL enemies now.",
                Seq(Apply(ZlKeywords.DustpanAndBrush, 1, You), Apply(Sweepings, 3, AllEnemies))),
            cleanSweep, cleanSweep.Upgraded("Strike +3. If it kills, gain 1 Energy and draw 1 card.",
                Seq(Strike(3), IfKilled(Seq(Energy_(1), Draw(1))))),
            underTheRug, underTheRug.Upgraded("Double an enemy's Sweepings.", cost: 0),
            pileItUp, pileItUp.Upgraded("Retain. Deal damage equal to the enemy's Sweepings.", retainInHand: true),
            dustSheet, dustSheet.Upgraded("Gain 9 Block. Apply 3 Sweepings to ALL enemies.",
                Seq(Block(9), Apply(Sweepings, 3, AllEnemies))),
            dustDevil, dustDevil.Upgraded("Deal 4 damage to ALL enemies three times. Each hit applies 1 Sweepings.",
                Repeat(3, Seq(Damage(4, AllEnemies), Apply(Sweepings, 1, AllEnemies)))),
            shakeTheRug, shakeTheRug.Upgraded("Strike +3. Apply Sweepings equal to your front broom's Momentum.",
                Seq(Strike(3), Apply(Sweepings, Read(BroomField.FrontMomentum)))),
        ];
    }

    // ── Rares (§3.4), five on each axis ───────────────────────────────────────────────────────────────────

    private static BnbCard Rare(string id, string name, string type, int cost, string text, CombatNodeModel program,
        int act = 1, IReadOnlyList<string>? tags = null) =>
        Card(id, name, type, cost, text, program, rarity: "rare", act: act, tags: tags);

    // "Spend all your Energy: every broom strikes that many times" (+1). The game has no X cost: the card costs 0 and
    // spends what is left itself, after the strikes have read it.
    private static CombatNodeModel SpiritsProgram(int extra) =>
        Seq(CombatNodeModel.Repeat(Plus(CurrentEnergy, extra), Broom(BroomMove.StrikeEvery)),
            new CombatNodeModel("loseResource", You, CurrentEnergy, ResourceId: Energy.value));

    public static IReadOnlyList<BnbCard> Rares()
    {
        // Many Brooms
        var wehe = Rare("zl_wehe_wehe", "Wehe! Wehe!", WorkingTag, 1,
            "Split your front broom. Both halves keep its full Momentum. Exhaust.", Broom(BroomMove.SplitFull), tags: Exhausts);
        var theyKeepComing = Rare("zl_they_keep_coming", "They Keep Coming", RiteTag, 2,
            "At the start of your turn, animate a broom.", InstallRite(ZlKeywords.TheyKeepComing), act: 2);
        var wholeCupboard = Rare("zl_the_whole_cupboard", "The Whole Cupboard", WorkingTag, 2,
            "Animate brooms until you have 5. Exhaust.", Broom(BroomMove.AnimateFill), tags: Exhausts);
        var spirits = Rare("zl_the_spirits_i_called", "The Spirits I Called", DeedTag, 0,
            "Spend all your Energy: every broom strikes that many times.", SpiritsProgram(0), act: 3);
        var marching = Rare("zl_marching_in_step", "Marching in Step", RiteTag, 1,
            "Whenever you animate a broom, every broom strikes.", InstallRite(ZlKeywords.MarchingInStep), act: 2);

        // Momentum
        var sleepless = Rare("zl_sleepless_brooms", "Sleepless Brooms", RiteTag, 2,
            "Every broom is Restless.", InstallRite(ZlKeywords.SleeplessBrooms), act: 3);
        var mastersBroom = Rare("zl_the_masters_broom", "The Master's Broom", WorkingTag, 1,
            "Double your front broom's Momentum. Exhaust.",
            Broom(BroomMove.MomentumFront, Read(BroomField.FrontMomentum)), act: 2, tags: Exhausts);
        var quick = Rare("zl_quick_as_lightning", "Quick as Lightning", DeedTag, 1,
            "Strike three times.", Strike(times: 3));
        var sweepThemOut = Rare("zl_sweep_them_out", "Sweep Them Out", DeedTag, 2,
            "Strike. If it kills, strike the next enemy, and so on.", Broom(BroomMove.StrikeChain));
        var wellStruck = Rare("zl_well_struck", "Well Struck!", DeedTag, 1,
            "Strike. If your front broom has 10 or more Momentum, strike twice more.",
            Seq(Strike(), If(AtLeast(BroomField.FrontMomentum, 10), Strike(times: 2))), act: 2);

        // Buckets
        var waterButt = Rare("zl_water_butt", "Water Butt", RiteTag, 2,
            "Your buckets don't tip out at the start of your turn.", InstallRite(ZlKeywords.WaterButt), act: 2);
        var pourItAllOut = Rare("zl_pour_it_all_out", "Pour It All Out", DeedTag, 2,
            "Tip out every bucket. Deal their water to ALL enemies.",
            Seq(Broom(BroomMove.TipOutEvery), Damage(Read(BroomField.WaterTipped), AllEnemies)), act: 2);
        var broomsAndBuckets = Rare("zl_brooms_and_buckets", "Brooms and Buckets", RiteTag, 2,
            "Buckets sweep too.", InstallRite(ZlKeywords.BroomsAndBuckets), act: 3);
        var inDieEcke = Rare("zl_in_die_ecke_besen", "In die Ecke, Besen!", WorkingTag, 2,
            "Every broom strikes, then becomes a bucket. Remove all Puddles. Exhaust.",
            Seq(Broom(BroomMove.StrikeEvery), Broom(BroomMove.BucketEvery), Broom(BroomMove.RemoveAllPuddles)), tags: Exhausts);
        var copperBottoms = Rare("zl_copper_bottoms", "Copper Bottoms", RiteTag, 2,
            "Block you gain goes into every bucket, not just the front one.", InstallRite(ZlKeywords.CopperBottoms), act: 4);

        // Rising Water
        var deluge = Rare("zl_deluge", "Deluge", RiteTag, 2,
            "The Overflow deals double damage to enemies.", InstallRite(ZlKeywords.Deluge), act: 3);
        var risingDamp = Rare("zl_rising_damp", "Rising Damp", RiteTag, 1,
            "At the start of your turn, gain 1 Energy and add 2 Puddles.", InstallRite(ZlKeywords.RisingDamp), act: 2);
        var wetter = Rare("zl_wetter_and_wetter", "Wetter and Wetter", RiteTag, 1,
            "Whenever you add Puddles, deal that much damage to a random enemy.", InstallRite(ZlKeywords.WetterAndWetter), act: 3);
        var forgottenWord = Rare("zl_the_forgotten_word", "The Forgotten Word", WorkingTag, 0,
            "Double your Puddles. Every broom gains 3 Momentum. Exhaust.",
            Seq(Broom(BroomMove.Puddles, Read(BroomField.Puddles)), Momentum(BroomMove.MomentumEvery, 3)), act: 2, tags: Exhausts);
        var bowWave = Rare("zl_bow_wave", "Bow Wave", DeedTag, 2,
            "Deal damage equal to your Puddles to ALL enemies, twice.", Repeat(2, Damage(Read(BroomField.Puddles), AllEnemies)));

        // Sweepings
        var springCleaning = Rare("zl_spring_cleaning", "Spring Cleaning", RiteTag, 2,
            "At the end of your turn, ALL enemies gain 1 Sweepings per broom.", Apply(ZlKeywords.SpringCleaning, 1, You), act: 3);
        var outTheDoor = Rare("zl_out_the_door", "Out the Door", WorkingTag, 1,
            "Sweep out an enemy whose HP is at most twice its Sweepings. Exhaust.", Broom(BroomMove.SweepOut, 2), act: 4, tags: Exhausts);
        var dustStorm = Rare("zl_dust_storm", "Dust Storm", DeedTag, 2,
            "Every broom strikes ALL enemies. Each strike applies 1 Sweepings.", Broom(BroomMove.DustStorm, 1), act: 3);
        var heapUponHeap = Rare("zl_heap_upon_heap", "Heap Upon Heap", RiteTag, 2,
            "Enemies are swept out at twice their Sweepings.", Apply(ZlKeywords.HeapUponHeap, 1, You), act: 4);
        var dustToDust = Rare("zl_dust_to_dust", "Dust to Dust", DeedTag, 2,
            "Deal damage to ALL enemies equal to their own Sweepings.", Broom(BroomMove.DamageBySweepings), act: 4);

        return
        [
            wehe, wehe.Upgraded("Split your front broom. Both halves keep its full Momentum. Exhaust.", cost: 0),
            theyKeepComing, theyKeepComing.Upgraded("At the start of your turn, animate a broom with 2 more Momentum.",
                InstallRite(ZlKeywords.TheyKeepComingPlus)),
            wholeCupboard, wholeCupboard.Upgraded("Animate brooms until you have 5. Exhaust.", cost: 1),
            spirits, spirits.Upgraded("Spend all your Energy: every broom strikes that many times, plus once.", SpiritsProgram(1)),
            marching, marching.Upgraded("Whenever you animate a broom, every broom strikes +2.",
                InstallRite(ZlKeywords.MarchingInStepPlus)),
            sleepless, sleepless.Upgraded("Every broom is Restless. Every broom gains 2 Momentum now.",
                Seq(InstallRite(ZlKeywords.SleeplessBrooms), Momentum(BroomMove.MomentumEvery, 2))),
            mastersBroom, mastersBroom.Upgraded("Double your front broom's Momentum. Exhaust.", cost: 0),
            quick, quick.Upgraded("Strike four times.", Strike(times: 4)),
            sweepThemOut, sweepThemOut.Upgraded("Strike +5. If it kills, strike the next enemy, and so on.",
                Broom(BroomMove.StrikeChain, 5)),
            wellStruck, wellStruck.Upgraded("Strike. If your front broom has 8 or more Momentum, strike twice more.",
                Seq(Strike(), If(AtLeast(BroomField.FrontMomentum, 8), Strike(times: 2)))),
            waterButt, waterButt.Upgraded("Your buckets don't tip out at your turn's start. Gain 5 Block.",
                Seq(InstallRite(ZlKeywords.WaterButt), Block(5))),
            pourItAllOut, pourItAllOut.Upgraded("Tip out every bucket. Deal their water to ALL enemies.", cost: 1),
            broomsAndBuckets, broomsAndBuckets.Upgraded("Buckets sweep too. Gain 6 Block.",
                Seq(InstallRite(ZlKeywords.BroomsAndBuckets), Block(6))),
            inDieEcke, inDieEcke.Upgraded("Every broom strikes, then becomes a bucket. Remove all Puddles. Exhaust.", cost: 1),
            copperBottoms, copperBottoms.Upgraded("Gain 4 Block. Block you gain goes into every bucket.",
                Seq(InstallRite(ZlKeywords.CopperBottoms), Block(4))),
            deluge, deluge.Upgraded("The Overflow deals double damage to enemies. Add 3 Puddles.",
                Seq(InstallRite(ZlKeywords.Deluge), Puddles(3))),
            risingDamp, risingDamp.Upgraded("At the start of your turn, gain 1 Energy and add 1 Puddle.",
                InstallRite(ZlKeywords.RisingDampPlus)),
            wetter, wetter.Upgraded("Whenever you add Puddles, deal that much damage to ALL enemies.",
                InstallRite(ZlKeywords.WetterAndWetterPlus)),
            forgottenWord, forgottenWord.Upgraded("Double your Puddles. Every broom gains 5 Momentum. Exhaust.",
                Seq(Broom(BroomMove.Puddles, Read(BroomField.Puddles)), Momentum(BroomMove.MomentumEvery, 5))),
            bowWave, bowWave.Upgraded("Deal damage equal to your Puddles to ALL enemies, three times.",
                Repeat(3, Damage(Read(BroomField.Puddles), AllEnemies))),
            springCleaning, springCleaning.Upgraded("Now and at each turn's end, ALL enemies gain 1 Sweepings per broom.",
                Seq(Apply(ZlKeywords.SpringCleaning, 1, You), Apply(Sweepings, Read(BroomField.Brooms), AllEnemies))),
            outTheDoor, outTheDoor.Upgraded("Sweep out an enemy whose HP is at most twice its Sweepings. Exhaust.", cost: 0),
            dustStorm, dustStorm.Upgraded("Every broom strikes ALL enemies. Each strike applies 2 Sweepings.",
                Broom(BroomMove.DustStorm, 2)),
            heapUponHeap, heapUponHeap.Upgraded("Enemies are swept out at twice their Sweepings. ALL enemies gain 5 now.",
                Seq(Apply(ZlKeywords.HeapUponHeap, 1, You), Apply(Sweepings, 5, AllEnemies))),
            dustToDust, dustToDust.Upgraded("Deal damage to ALL enemies equal to their own Sweepings.", cost: 1),
        ];
    }

    public static IReadOnlyList<BnbCard> All() => [.. Starter(), .. Commons(), .. Uncommons(), .. Rares()];

    // His reward cards gated to an act, as the others' are: starters and the upgraded twins are never offered.
    public static IReadOnlyList<BnbCard> RewardPool(int act) =>
        Cards.FinalCards.Offerable([.. Commons(), .. Uncommons(), .. Rares()], act);

    public static IReadOnlyList<CardData> Compile() => All().Select(c => c.Compile()).ToList();
}
