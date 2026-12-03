using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Cards.CardAuthoring;

namespace BnbContent.Converter.Witch;

// The Hedge Witch's own cards (hedge_witch_master.md v2 §8): 4 starters and 80 reward cards, 16 a family. Every one
// carries exactly one family and a tag naming the card itself (the Hidden Recipes ask for a Rare by it, whatever its
// upgrade). Numbers are BALANCE DRAFTS. Ids of cards that survived the overhaul are kept, renamed or not.
public static partial class WitchCards
{
    public const string CharacterTag = "hedge_witch";
    public static string Ingredient(string cardId) => "ing_" + cardId.TrimEnd('+');

    // ── the families (§2) ─────────────────────────────────────────────────────────────────────────────────

    public const string Fang = "fam_fang";
    public const string Hex = "fam_hex";
    public const string Husk = "fam_husk";
    public const string Hearth = "fam_hearth";
    public const string Fortune = "fam_fortune";

    // A property, not a field: cards built during type initialisation read it first.
    public static string[] Families => [Fang, Hex, Husk, Hearth, Fortune];

    public static string FamilyName(string family) => family switch
    {
        Fang => "Fang",
        Hex => "Hex",
        Husk => "Husk",
        Hearth => "Hearth",
        Fortune => "Fortune",
        _ => throw new ArgumentOutOfRangeException(nameof(family)),
    };

    // "Pot:" riders (§2): fills two places (Knotted Cord); Horn Spoon's Ward Wax when the pot boils.
    public const string FillsTwoTag = "fills_two";
    public static string DoubleOf(string family) => "double_" + family;
    public const string WaxRiderTag = "rider_ward_wax";
    public const string WaxRiderMoreTag = "rider_ward_wax_more";
    public const int WaxRider = 3, WaxRiderMore = 2;

    // ── starter (§8.1) ────────────────────────────────────────────────────────────────────────────────────

    private static readonly BnbCard AddersNip = Card("adders_nip", "Adder's Nip", DeedTag, 1, Fang,
        "Deal 6 damage.", Damage(6), "starter");

    private static readonly BnbCard PotLid = Card("pot_lid", "Pot-Lid", WorkingTag, 1, Husk,
        "Gain 5 Block.", Block(5), "starter");

    private static readonly BnbCard CrookedFinger = Card("crooked_finger", "Crooked Finger", WorkingTag, 1, Hex,
        "Apply 4 Hexed.", Apply(WitchKeywords.Hexed, 4), "starter");

    private static readonly BnbCard NettleTea = Card("nettle_tea", "Nettle Tea", WorkingTag, 0, Hearth,
        "Draw 1. Mend 2.", Seq(Draw(1), Mend(2)), "starter");

    public static IReadOnlyList<BnbCard> Starter() =>
    [
        AddersNip, AddersNip.Upgraded("Deal 9 damage.", Damage(9)),
        PotLid, PotLid.Upgraded("Gain 8 Block.", Block(8)),
        CrookedFinger, CrookedFinger.Upgraded("Apply 6 Hexed.", Apply(WitchKeywords.Hexed, 6)),
        NettleTea, NettleTea.Upgraded("Draw 2. Mend 2.", Seq(Draw(2), Mend(2))),
    ];

    public static IReadOnlyList<string> StarterDeck =>
    [
        "adders_nip", "adders_nip", "adders_nip", "adders_nip",
        "pot_lid", "pot_lid", "pot_lid", "pot_lid",
        "crooked_finger", "nettle_tea",
    ];

    // ── commons (§8.2–§8.6): four a family ────────────────────────────────────────────────────────────────

    private static BnbCard Common(string id, string name, string type, int cost, string family, string text,
        CombatNodeModel program, IReadOnlyList<string>? tags = null) =>
        Card(id, name, type, cost, family, text, program, "common", tags);

    public static IReadOnlyList<BnbCard> Commons()
    {
        var twoTeeth = Common("two_teeth", "Two Teeth", DeedTag, 1, Fang, "Deal 4 damage twice.", Repeat(2, Damage(4)));
        var crowsPeck = Common("crows_peck", "Crow's Peck", DeedTag, 0, Fang, "Deal 3 damage. Pluck.", Seq(Damage(3), Pluck(Fang)));
        var bramble = Common("bramble_switch", "Bramble Switch", DeedTag, 1, Fang, "Deal 7 damage, 11 if it is Hexed.",
            IfHexed(Damage(11), Damage(7)));
        var earlyBird = Common("early_bird", "Early Bird", DeedTag, 1, Fang,
            "Deal 8 damage. If it's your first card this turn, Pluck.", Seq(Damage(8), IfFirstCard(Pluck(Fang))));

        var evilEye = Common("evil_eye", "Evil Eye", DeedTag, 1, Hex, "Deal 4 damage. Apply 3 Hexed.",
            Seq(Damage(4), Apply(WitchKeywords.Hexed, 3)));
        var lockOfHair = Common("lock_of_hair", "Lock of Hair", WorkingTag, 0, Hex, "Apply 2 Hexed. Pluck.",
            Seq(Apply(WitchKeywords.Hexed, 2), Pluck(Hex)));
        var thirdKnock = Common("third_knock", "Third Knock", WorkingTag, 1, Hex, "Apply 2 Hexed. Its Hex bursts.",
            Seq(Apply(WitchKeywords.Hexed, 2), ItsHexBursts()));
        var badBlood = Common("old_grudge", "Bad Blood", WorkingTag, 2, Hex, "Apply 9 Hexed.", Apply(WitchKeywords.Hexed, 9));

        var birch = Common("birch_bark_wrap", "Birch-Bark Wrap", WorkingTag, 1, Husk, "Gain 8 Block.", Block(8));
        var thornHedge = Common("thorn_hedge", "Thorn Hedge", WorkingTag, 1, Husk,
            "Gain 6 Block. The first enemy to attack you this turn takes 5.", Seq(Block(6), Apply(WitchRules.ThornHedge, 5, You)));
        var snailShell = Common("snail_shell", "Snail Shell", WorkingTag, 1, Husk,
            "Gain 6 Block. If nothing gets through this turn, gain 3 Ward Wax.", Seq(Block(6), Apply(WitchRules.SnailShell, 3, You)));
        var shedSkin = Common("shed_skin", "Shed Skin", WorkingTag, 0, Husk, "Gain 4 Block.", Block(4));

        var kettle = Common("put_the_kettle_on", "Put the Kettle On", WorkingTag, 1, Hearth,
            "Gain 4 Block. Your next 2 ingredients this turn are free.", Seq(Block(4), Apply(WitchKeywords.KettleOn, 2, You)));
        var taste = Common("taste_the_broth", "Taste the Broth", WorkingTag, 0, Hearth,
            "Take a card from the pot into your hand. Mend 2.", Seq(TakeFromPot(), Mend(2)));
        var wasteNot = Common("waste_not", "Waste Not", WorkingTag, 0, Hearth,
            "Put the top card of your draw pile into the pot.", TopOfDrawIntoPot());
        var feedACold = Common("feed_a_cold", "Feed a Cold", WorkingTag, 1, Hearth, "Draw 2. Mend 2.", Seq(Draw(2), Mend(2)));

        var blackCat = Common("black_cat", "Black Cat", DeedTag, 1, Fortune, "Deal 5 damage. Apply 15% Misfortune.",
            Seq(Damage(5), Apply(WitchKeywords.Misfortune, 15)));
        var spilledSalt = Common("spilled_salt", "Spilled Salt", WorkingTag, 1, Fortune, "Gain 5 Block. Apply 15% Misfortune.",
            Seq(Block(5), Apply(WitchKeywords.Misfortune, 15)));
        var knockOnWood = Common("knock_on_wood", "Knock on Wood", WorkingTag, 0, Fortune,
            "Gain 3 Block, 6 if any enemy has Misfortune.", Block(IfAnyEnemyHas(WitchKeywords.Misfortune, 3, 3)));
        var manyASlip = Common("many_a_slip", "Many a Slip", WorkingTag, 1, Fortune,
            "Apply 10% Misfortune. Roll its Misfortune now.", Seq(Apply(WitchKeywords.Misfortune, 10), RollIts()));

        return
        [
            twoTeeth, twoTeeth.Upgraded("Deal 6 damage twice.", Repeat(2, Damage(6))),
            crowsPeck, crowsPeck.Upgraded("Deal 5 damage. Pluck.", Seq(Damage(5), Pluck(Fang))),
            bramble, bramble.Upgraded("Deal 10 damage, 15 if it is Hexed.", IfHexed(Damage(15), Damage(10))),
            earlyBird, earlyBird.Upgraded("Deal 11 damage. If it's your first card this turn, Pluck.",
                Seq(Damage(11), IfFirstCard(Pluck(Fang)))),
            evilEye, evilEye.Upgraded("Deal 6 damage. Apply 4 Hexed.", Seq(Damage(6), Apply(WitchKeywords.Hexed, 4))),
            lockOfHair, lockOfHair.Upgraded("Apply 3 Hexed. Pluck.", Seq(Apply(WitchKeywords.Hexed, 3), Pluck(Hex))),
            thirdKnock, thirdKnock.Upgraded("Apply 4 Hexed. Its Hex bursts.", Seq(Apply(WitchKeywords.Hexed, 4), ItsHexBursts())),
            badBlood, badBlood.Upgraded("Apply 13 Hexed.", Apply(WitchKeywords.Hexed, 13)),
            birch, birch.Upgraded("Gain 11 Block.", Block(11)),
            thornHedge, thornHedge.Upgraded("Gain 8 Block. The first enemy to attack you this turn takes 7.",
                Seq(Block(8), Apply(WitchRules.ThornHedge, 7, You))),
            snailShell, snailShell.Upgraded("Gain 8 Block. If nothing gets through this turn, gain 4 Ward Wax.",
                Seq(Block(8), Apply(WitchRules.SnailShell, 4, You))),
            shedSkin, shedSkin.Upgraded("Gain 4 Block. Draw 1.", Seq(Block(4), Draw(1))),
            kettle, kettle.Upgraded("Gain 7 Block. Your next 2 ingredients this turn are free.",
                Seq(Block(7), Apply(WitchKeywords.KettleOn, 2, You))),
            taste, taste.Upgraded("Take a card from the pot into your hand. Mend 2. Draw 1.", Seq(TakeFromPot(), Mend(2), Draw(1))),
            wasteNot, wasteNot.Upgraded("Put the top card of your draw pile into the pot. Draw 1.", Seq(TopOfDrawIntoPot(), Draw(1))),
            feedACold, feedACold.Upgraded("Draw 3. Mend 2.", Seq(Draw(3), Mend(2))),
            blackCat, blackCat.Upgraded("Deal 7 damage. Apply 20% Misfortune.", Seq(Damage(7), Apply(WitchKeywords.Misfortune, 20))),
            spilledSalt, spilledSalt.Upgraded("Gain 7 Block. Apply 20% Misfortune.", Seq(Block(7), Apply(WitchKeywords.Misfortune, 20))),
            knockOnWood, knockOnWood.Upgraded("Gain 5 Block, 9 if any enemy has Misfortune.",
                Block(IfAnyEnemyHas(WitchKeywords.Misfortune, 5, 4))),
            manyASlip, manyASlip.Upgraded("Apply 20% Misfortune. Roll its Misfortune now.",
                Seq(Apply(WitchKeywords.Misfortune, 20), RollIts())),
        ];
    }

    // ── Junk ──────────────────────────────────────────────────────────────────────────────────────────────

    public const string MirrorShardId = "mirror_shard";

    public static IReadOnlyList<BnbCard> Junk() =>
    [
        new(MirrorShardId, "Mirror Shard", JunkTag, 0, "Unplayable. Pot: counts as Fortune.", Seq(),
            Rarity: "junk", Tags: [UnplayableTag, MirrorShardId, Fortune, CharacterTag]),
        // What Stone Soup makes of a Junk card: an ingredient of the family she named.
        .. Families.Select(f => new BnbCard(SoupStoneId(f), $"Soup Stone ({FamilyName(f)})", JunkTag, 0,
            $"Unplayable. Pot: counts as {FamilyName(f)}.", Seq(),
            Rarity: "junk", Tags: [UnplayableTag, f, CharacterTag])),
    ];

    public static string SoupStoneId(string family) => "soup_stone_" + family["fam_".Length..];

    // ── the whole shelf ───────────────────────────────────────────────────────────────────────────────────

    public static IReadOnlyList<BnbCard> All() =>
        [.. Starter(), .. Commons(), .. Uncommons(), .. Rares(), .. Junk(), .. WitchBrews.All()];

    // Her reward cards gated to an act: starters, Junk, Brews and the upgraded twins are never offered.
    public static IReadOnlyList<BnbCard> RewardPool(int act) =>
        Cards.FinalCards.Offerable([.. Commons(), .. Uncommons(), .. Rares()], act);

    public static IReadOnlyList<CardData> Compile() => All().Select(c => c.Compile()).ToList();

    // ── shapes ────────────────────────────────────────────────────────────────────────────────────────────

    private static BnbCard Card(
        string id, string name, string type, int cost, string family, string text, CombatNodeModel program,
        string rarity, IReadOnlyList<string>? tags = null, int act = 1, bool retain = false) =>
        new(id, name, type, cost, text, program, Rarity: rarity, Act: act,
            Tags: [family, Ingredient(id), CharacterTag, .. tags ?? []], RetainInHand: retain);

    // Pluck: a Morsel of this family is made straight into her pot — one at a time, so the pot hears each.
    public static CombatNodeModel Pluck(string family, int times = 1) =>
        Seq([.. Enumerable.Repeat(AddCard(WitchBrews.Morsel(family), CardZone.SetAsidePile), times)]);

    // Mend: heal, never above the HP she began the fight on.
    public static CombatNodeModel Mend(int amount) => Mend(CombatAmountSpec.FromConst(amount));

    public static CombatNodeModel Mend(CombatAmountSpec amount) =>
        new("heal", You, CombatAmountSpec.Binary("min", amount, LostThisFight));

    private static CombatAmountSpec LostThisFight =>
        CombatAmountSpec.Binary("max", CombatAmountSpec.FromConst(0),
            CombatAmountSpec.Binary("sub",
                new CombatAmountSpec("counter", SelectorKey: You, CounterId: WitchKeywords.CombatStartHp),
                new CombatAmountSpec("currentHealth", SelectorKey: You)));

    // A burst or a roll is asked for by its mark, and only of an enemy whose status will hear it (WitchKeywords).
    public static CombatNodeModel ItsHexBursts() =>
        If(HasStacks(WitchKeywords.Hexed), Apply(WitchKeywords.HexBurst, 1));

    public static CombatNodeModel EveryHexBursts(int times) => OnEveryEnemyWith(WitchKeywords.Hexed,
        Apply(WitchKeywords.HexBurst, times, "iterationTarget"));

    public static CombatNodeModel RollIts() =>
        If(HasStacks(WitchKeywords.Misfortune), Apply(WitchKeywords.LuckRoll, 1));

    public static CombatNodeModel RollEvery() => OnEveryEnemyWith(WitchKeywords.Misfortune,
        Apply(WitchKeywords.LuckRoll, 1, "iterationTarget"));

    public static CombatNodeModel Jinx(string to = Target) => Apply(WitchKeywords.Jinxed, 1, to);

    // "Double its <status>": it gains what it has — nothing at all when it has none (no empty status left behind).
    public static CombatNodeModel DoubleIts(string status) => If(HasStacks(status), Apply(status, Stacks(status)));

    // "Double every enemy's <status>": each gains what it has.
    public static CombatNodeModel DoubleOnEvery(string status) => OnEveryEnemyWith(status,
        Apply(status, Stacks(status, "iterationTarget"), "iterationTarget"));

    public static CombatNodeModel OnEveryEnemyWith(string status, CombatNodeModel body) =>
        new("forEachTarget", SelectorKey: "enemiesWithStatus", SelectorStatusId: status, Children: [body]);

    // The Brews in her hand — a Brew asking it does not count itself (a card is in the hand while it is played).
    public static CombatAmountSpec OtherBrewsInHand =>
        CombatAmountSpec.Binary("max", CombatAmountSpec.FromConst(0),
            CombatAmountSpec.Binary("sub", CardsTagged(WitchBrews.BrewTag), CombatAmountSpec.FromConst(1)));

    public static CombatAmountSpec BrewsInHand => CardsTagged(WitchBrews.BrewTag);

    public static CombatNodeModel KeepBlockNextTurn() => Apply(WitchRules.KeepBlock, 2, You);

    public static CombatNodeModel EnergyNextTurn(int amount) => Apply(WitchRules.EnergyNextTurn, amount, You);

    // "If it dies": the hit target is no longer alive. (Not "downed": a dead target is no longer resolved, so a
    // downed check on it always reads false — the Lieutenant's Split Lip asks it this way round.)
    public static CombatNodeModel IfKilled(CombatNodeModel then) => If(new CombatConditionSpec("isAlive", Target), Seq(), then);

    // "If it's your first card this turn": the cards played so far are written down, then asked (this one counts).
    private const string PlayedSoFar = "witch_played_so_far";

    private static CombatNodeModel IfFirstCard(CombatNodeModel then) =>
        Seq(new CombatNodeModel("setCombatantCounter", You, new CombatAmountSpec("cardsPlayedThisTurn", SelectorKey: You),
                CounterId: PlayedSoFar, Relative: false),
            If(new CombatConditionSpec("compare", You, ValueKind: "counter", Op: ComparisonOperator.LessOrEqual, Right: 1,
                Id: PlayedSoFar), then));

    private static CombatNodeModel IfHexed(CombatNodeModel then, CombatNodeModel otherwise) =>
        If(HasStacks(WitchKeywords.Hexed), then, otherwise);

    // base, plus a bonus when any enemy carries the status.
    private static CombatAmountSpec IfAnyEnemyHas(string status, int baseAmount, int bonus) =>
        Plus(CombatAmountSpec.FromConst(baseAmount), Times(Once(new CombatAmountSpec("countTargets",
            ReadSelector: new CombatSelectorSpec("enemiesWithStatus", status))), bonus));

    // ── into and out of the pot ───────────────────────────────────────────────────────────────────────────

    public static CombatNodeModel PutFromHand(string purpose = "choose a card for the pot") =>
        new("moveCardToZone", You,
            Card: new CombatCardSpec("chosen", CardZone.Hand, Purpose: purpose, ExcludeTag: WitchActions.Uncookable),
            ToZone: CardZone.SetAsidePile);

    private static CombatNodeModel TopOfDrawIntoPot() =>
        new("moveCardToZone", You, Card: new CombatCardSpec("inZone", CardZone.DrawPile, Index: 0), ToZone: CardZone.SetAsidePile);

    private static CombatNodeModel FromDiscardIntoPot() =>
        CombatNodeModel.Repeat(Once(CardsInZone(CardZone.DiscardPile)),
            new CombatNodeModel("moveCardToZone", You,
                Card: new CombatCardSpec("chosen", CardZone.DiscardPile, Purpose: "choose a card for the pot",
                    ExcludeTag: WitchActions.Uncookable),
                ToZone: CardZone.SetAsidePile));

    // One card back out of the pot — if there is one to take.
    private static CombatNodeModel TakeFromPot() =>
        CombatNodeModel.Repeat(Once(CardsInZone(CardZone.SetAsidePile)),
            new CombatNodeModel("moveCardToZone", You,
                Card: new CombatCardSpec("chosen", CardZone.SetAsidePile, Purpose: "take a card from the pot"),
                ToZone: CardZone.Hand));

    // One card from the hand into the pot — if there is one it will take.
    private static CombatNodeModel IntoPotIfAny() =>
        CombatNodeModel.Repeat(Once(CombatAmountSpec.Binary("sub", CardsInZone(CardZone.Hand),
                CardsTagged(WitchActions.Uncookable))),
            PutFromHand());
}
