using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Cards.CardAuthoring;

namespace BnbContent.Converter.Zauberlehrling;

// The Sorcerer's Apprentice's own cards (zauberlehrling_master.md §3; ZAUBERLEHRLING_PLAN steps 1–2: the four starters
// and the 20 Commons). The canon's names and rules; its numbers are BALANCE DRAFTS, and its upgrades give way to the
// game's upgrade rules. Card ids are zl_*, so the shelved Apprentice's ap_* cards stay restorable.
public static class ZlCards
{
    public const string CharacterTag = "sorcerers_apprentice";

    public static string Self(string cardId) => "self_" + cardId.TrimEnd('+');

    private static BnbCard Card(
        string id, string name, string type, int cost, string text, CombatNodeModel program,
        string rarity = "starter", int act = 1, IReadOnlyList<string>? tags = null) =>
        new(id, name, type, cost, text, program, Rarity: rarity, Act: act, Tags: [CharacterTag, Self(id), .. tags ?? []]);

    // ── the line of brooms in a card's program ────────────────────────────────────────────────────────────

    private static CombatNodeModel Broom(BroomMove move, int amount = 0, int times = 1) =>
        new("broom", You, CombatAmountSpec.FromConst(amount), BroomMove: move.ToString(), Times: times);

    private static CombatAmountSpec Read(BroomField field) => new("broomValue", ReadId: field.ToString());

    // "Strike +N" (N = 0: "Strike."), Times times.
    private static CombatNodeModel Strike(int bonus = 0, int times = 1) => Broom(BroomMove.Strike, bonus, times);

    private static CombatNodeModel Momentum(BroomMove who, int amount) => Broom(who, amount);

    private static CombatNodeModel Puddles(int amount) => Broom(BroomMove.Puddles, amount);

    private static CombatNodeModel Animate(int extraMomentum = 0) => Broom(BroomMove.Animate, extraMomentum);

    private const string Sweepings = ZlKeywords.Sweepings;
    private const string Doused = ZlKeywords.Doused;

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
            spareBroom, spareBroom.Upgraded("Animate a broom. Draw 2 cards.", Seq(Animate(), Draw(2))),
            cleanCorners, cleanCorners.Upgraded("Every broom strikes +1.", Broom(BroomMove.StrikeEvery, 1)),
            manyHands, manyHands.Upgraded("Every broom gains 1 Momentum. Draw 1 card.",
                Seq(Momentum(BroomMove.MomentumEvery, 1), Draw(1))),
            broomCupboard, broomCupboard.Upgraded("Gain 4 Block for each broom.", Block(Times(Read(BroomField.Brooms), 4))),
            swat, swat.Upgraded("Deal 5 damage. Your front broom gains 1 Momentum.",
                Seq(Damage(5), Momentum(BroomMove.MomentumFront, 1))),
            beatTheRug, beatTheRug.Upgraded("Strike three times.", Strike(times: 3)),
            elbowGrease, elbowGrease.Upgraded("Your front broom gains 5 Momentum.", Momentum(BroomMove.MomentumFront, 5)),
            soapsuds, soapsuds.Upgraded("Your front broom is Soaked. Draw 3 cards.", Seq(Broom(BroomMove.SoakFront), Draw(3))),
            pailAndLadle, pailAndLadle.Upgraded("Gain 9 Block. Remove 2 Puddles.", Seq(Block(9), Puddles(-2))),
            wetMop, wetMop.Upgraded("Strike +2. Gain 6 Block.", Seq(Strike(2), Block(6))),
            washtub, washtub.Upgraded("Gain 17 Block. Every other broom gains 1 Momentum.",
                Seq(Block(17), Momentum(BroomMove.MomentumOthers, 1))),
            slosh, slosh.Upgraded("Tip out your front bucket. Deal damage equal to its water.", cost: 0),
            mopUp, mopUp.Upgraded("Remove 5 Puddles. Draw 1 card.", Seq(Puddles(-5), Draw(1))),
            fillTheBasin, fillTheBasin.Upgraded("Add 3 Puddles. Every broom gains 2 Momentum.",
                Seq(Puddles(3), Momentum(BroomMove.MomentumEvery, 2))),
            splash, splash.Upgraded("Deal 9 damage. Apply Doused.", Seq(Damage(9), Apply(Doused, 1))),
            dishwater, dishwater.Upgraded("Deal damage equal to three times your Puddles.",
                Damage(Times(Read(BroomField.Puddles), 3))),
            intoTheDustpan, intoTheDustpan.Upgraded("Strike. Apply 6 Sweepings.", Seq(Strike(), Apply(Sweepings, 6))),
            dustUp, dustUp.Upgraded("Your front broom strikes ALL enemies. Apply 3 Sweepings to ALL enemies.",
                Seq(Broom(BroomMove.StrikeAll), Apply(Sweepings, 3, AllEnemies))),
            cobwebs, cobwebs.Upgraded("Apply 5 Sweepings. Draw 1 card.", Seq(Apply(Sweepings, 5), Draw(1))),
            brushOff, brushOff.Upgraded("Deal 10 damage. Apply 3 Sweepings.", Seq(Damage(10), Apply(Sweepings, 3))),
        ];
    }

    public static IReadOnlyList<BnbCard> All() => [.. Starter(), .. Commons()];

    // His reward cards gated to an act, as the others' are: starters and the upgraded twins are never offered.
    public static IReadOnlyList<BnbCard> RewardPool(int act) => Cards.FinalCards.Offerable([.. Commons()], act);

    public static IReadOnlyList<CardData> Compile() => All().Select(c => c.Compile()).ToList();
}
