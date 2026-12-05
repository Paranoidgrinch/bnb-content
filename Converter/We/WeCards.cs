using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Cards.CardAuthoring;
using static BnbContent.Converter.We.WeKeywords;

namespace BnbContent.Converter.We;

// Wê's own cards (we_master.md §3–§4): four starters and 20 Common, 35 Uncommon and 25 Rare on four axes (Feed,
// Swarm, Clay, Shades). The canon's names and rules; its numbers are BALANCE DRAFTS. Card ids are we_*.
public static partial class WeCards
{
    private static BnbCard Card(
        string id, string name, string type, int cost, string text, CombatNodeModel program,
        string rarity = "starter", int act = 1, IReadOnlyList<string>? tags = null, bool retain = false) =>
        new(id, name, type, cost, text, program, Rarity: rarity, Act: act, Tags: tags, RetainInHand: retain);

    private static BnbCard Common(string id, string name, string type, int cost, string text, CombatNodeModel program,
        IReadOnlyList<string>? tags = null, bool retain = false) =>
        Card(id, name, type, cost, text, program, "common", 1, tags, retain);

    private static BnbCard Uncommon(string id, string name, string type, int cost, string text, CombatNodeModel program,
        int act = 1, IReadOnlyList<string>? tags = null, bool retain = false) =>
        Card(id, name, type, cost, text, program, "uncommon", act, tags, retain);

    private static BnbCard Rare(string id, string name, string type, int cost, string text, CombatNodeModel program,
        int act, IReadOnlyList<string>? tags = null, bool retain = false) =>
        Card(id, name, type, cost, text, program, "rare", act, tags, retain);

    // A Rite installs its status (and an upgrade that changes a number installs the "+" status).
    private static BnbCard Rite(string id, string name, int cost, string text, string status, string rarity, int act,
        CombatNodeModel? then = null) =>
        Card(id, name, RiteTag, cost, text, then is null ? InstallRite(status) : Seq(InstallRite(status), then), rarity, act);

    // Cards that make him lose HP carry the blood-price tag (Strike Against the Gods prices them).
    private static readonly string[] Blood = [BloodPriceTag];
    private static readonly string[] BloodExhaust = [BloodPriceTag, ExhaustTag];
    private static readonly string[] Exhausts = [ExhaustTag];

    private static CombatNodeModel DrawN(CombatAmountSpec n) => new("drawCards", You, n);

    private static CombatNodeModel ForEachEnemy(CombatNodeModel body) => CombatNodeModel.ForEach(AllEnemies, body);

    private static CombatNodeModel Doubt(int n, string to = Target) => Apply(Cards.Keywords.Doubt, n, to);

    private static CombatNodeModel Doubt(CombatAmountSpec n, string to = Target) => Apply(Cards.Keywords.Doubt, n, to);

    private static CombatNodeModel Liable(int n, string to = Target) => Apply(Cards.Keywords.Liable, n, to);

    // "If it dies": asked as "is it still alive? otherwise…" — a dead target is no longer resolved, so a "downed" test
    // on it never reads true after the kill (the Lieutenant's Split Lip pattern; audit 2026-12-05).
    private static CombatNodeModel IfItDied(CombatNodeModel then) =>
        If(new CombatConditionSpec("isAlive", Target), Seq(), then);

    // "Deal N damage, K times."
    private static CombatNodeModel Again(int k, CombatNodeModel body) => Repeat(k, body);

    // "Once for each bat", counted as Thousand Wings says.
    private static CombatNodeModel PerBat(CombatNodeModel body) => WeKeywords.Repeat(BatsCounted, body);

    // ── starters (§3) ──────────────────────────────────────────────────────────────────────────────────────

    private static readonly string[] StarterAttack = [WeRelics.StarterAttackTag];

    private static readonly BnbCard Bite = Card("we_bite", "Bite", DeedTag, 1, "Deal 6 damage. Feed 2.",
        Fed(Strike(6), 2), tags: StarterAttack);
    private static readonly BnbCard Huddle = Card("we_huddle", "Huddle", WorkingTag, 1, "Gain 5 Block.", Block(5));
    private static readonly BnbCard SwarmOut = Card("we_swarm_out", "Swarm Out", DeedTag, 1,
        "Deal 2 damage once for each bat.", PerBat(Strike(2)), tags: StarterAttack);
    private static readonly BnbCard Heartbeat = Card("we_heartbeat", "Heartbeat", WorkingTag, 1,
        "Draw 2 cards. If a bat died since your last turn, draw 1 more.",
        Seq(Draw(2), If(BatDiedSinceLastTurn, Draw(1))));

    // The token Shaped from Clay makes: never a reward (its rarity is none of the offerable three).
    public const string ClayBiteId = "we_clay_bite";

    private static readonly BnbCard ClayBite = Card(ClayBiteId, "Clay Bite", DeedTag, 0, "Deal 6 damage. Feed 2. Exhaust.",
        Fed(Strike(6), 2), rarity: "token", tags: Exhausts);

    private static IReadOnlyList<BnbCard> Starter() =>
    [
        Bite, Bite.Upgraded("Deal 9 damage. Feed 3.", Fed(Strike(9), 3)),
        Huddle, Huddle.Upgraded("Gain 8 Block.", Block(8)),
        SwarmOut, SwarmOut.Upgraded("Deal 3 damage once for each bat.", PerBat(Strike(3))),
        Heartbeat, Heartbeat.Upgraded("Draw 3 cards. If a bat died since your last turn, draw 1 more.",
            Seq(Draw(3), If(BatDiedSinceLastTurn, Draw(1)))),
        ClayBite, ClayBite.Upgraded("Deal 9 damage. Feed 3. Exhaust.", Fed(Strike(9), 3)),
    ];

    public static IReadOnlyList<string> StarterDeck =>
    [
        Bite.Id, Bite.Id, Bite.Id, Bite.Id,
        Huddle.Id, Huddle.Id, Huddle.Id, Huddle.Id,
        SwarmOut.Id, Heartbeat.Id,
    ];

    // ── Commons (§4), five on each axis ────────────────────────────────────────────────────────────────────

    public static IReadOnlyList<BnbCard> Commons()
    {
        // Feed
        var nip = Common("we_nip", "Nip", DeedTag, 0, "Deal 3 damage. Feed 1.", Fed(Strike(3), 1));
        var openTheVein = Common("we_open_the_vein", "Open the Vein", DeedTag, 1, "Deal 8 damage. Feed 2.", Fed(Strike(8), 2));
        var drinkDeep = Common("we_drink_deep", "Drink Deep", DeedTag, 2, "Deal 13 damage. Feed 4.", Fed(Strike(13), 4));
        var twinFangs = Common("we_twin_fangs", "Twin Fangs", DeedTag, 1, "Deal 4 damage twice. Feed 2.",
            Fed(Again(2, Strike(4)), 2));
        var warmWings = Common("we_warm_wings", "Warm Wings", WorkingTag, 1, "Gain 6 Block. If your HP is full, draw 1 card.",
            Seq(Block(6), If(FullHp, Draw(1))));

        // Swarm
        var cloudOfTeeth = Common("we_cloud_of_teeth", "Cloud of Teeth", DeedTag, 2,
            "Deal 2 damage to ALL enemies once for each bat.", PerBat(ForEachEnemy(Strike(2, It))));
        var hangTogether = Common("we_hang_together", "Hang Together", WorkingTag, 1, "Gain 6 Block. Next turn, draw 1 card.",
            Seq(Block(6), Apply(NextTurnDraw, 1, You)));
        var screech = Common("we_screech", "Screech", WorkingTag, 0, "Apply 1 Doubt to ALL enemies.", ForEachEnemy(Doubt(1, It)));
        var wingbeat = Common("we_wingbeat", "Wingbeat", WorkingTag, 1,
            "Gain 4 Block. Draw 1 card for each missing bat (max 3).", Seq(Block(4), DrawN(MinOf(Missing, C(3)))));
        var hearingInTheDark = Common("we_hearing_in_the_dark", "Hearing in the Dark", WorkingTag, 0,
            "Look at the top 3 cards of your draw pile. Put 1 into your hand and discard the others.", LookAtTop(3));

        // Clay
        var bloodForClay = Common("we_blood_for_clay", "Blood for Clay", WorkingTag, 0, "Lose 3 HP. Gain 1 Energy.",
            Seq(LoseHp(3), Energy_(1)), tags: Blood);
        var rend = Common("we_rend", "Rend", DeedTag, 1, "Lose 2 HP. Deal 11 damage.", Seq(LoseHp(2), Strike(11)), tags: Blood);
        var claySkin = Common("we_clay_skin", "Clay Skin", WorkingTag, 1, "Lose 3 HP. Gain 12 Block.",
            Seq(LoseHp(3), Block(12)), tags: Blood);
        var wetClay = Common("we_wet_clay", "Wet Clay", WorkingTag, 1, "Gain 5 Block. If you lost HP this turn, gain 5 more.",
            Seq(Block(5), If(LostHpThisTurn, Block(5))));
        var spitBlood = Common("we_spit_blood", "Spit Blood", DeedTag, 0, "Lose 1 HP. Deal 6 damage.",
            Seq(LoseHp(1), Strike(6)), tags: Blood);

        // Shades
        var graveDirt = Common("we_grave_dirt", "Grave Dirt", DeedTag, 1,
            "Deal 7 damage. If a bat died since your last turn, deal 7 more.", Seq(Strike(7), If(BatDiedSinceLastTurn, Strike(7))));
        var veilOfShades = Common("we_veil_of_shades", "Veil of Shades", WorkingTag, 1, "Gain 5 Block, +2 for each Shade.",
            Block(Plus(C(5), Mul(Own(Shades), 2))));
        var fallAway = Common("we_fall_away", "Fall Away", WorkingTag, 0, "Your front bat dies (not your last). Gain 1 Energy.",
            FrontBatDiesThen(Energy_(1)), tags: Blood);
        var biteOfTheDead = Common("we_bite_of_the_dead", "Bite of the Dead", DeedTag, 1, "Deal 6 damage, +2 for each Shade.",
            Strike(Plus(C(6), Mul(Own(Shades), 2))));
        var dustBread = Common("we_dust_bread", "Dust-Bread", WorkingTag, 0, "Spend 2 Shades: Feed 7.",
            SpendShades(2, Feed(7)));

        return
        [
            nip, nip.Upgraded("Deal 5 damage. Feed 2.", Fed(Strike(5), 2)),
            openTheVein, openTheVein.Upgraded("Deal 11 damage. Feed 3.", Fed(Strike(11), 3)),
            drinkDeep, drinkDeep.Upgraded("Deal 18 damage. Feed 6.", Fed(Strike(18), 6)),
            twinFangs, twinFangs.Upgraded("Deal 6 damage twice. Feed 2.", Fed(Again(2, Strike(6)), 2)),
            warmWings, warmWings.Upgraded("Gain 9 Block. If your HP is full, draw 1 card.", Seq(Block(9), If(FullHp, Draw(1)))),
            cloudOfTeeth, cloudOfTeeth.Upgraded("Deal 3 damage to ALL enemies once for each bat.",
                PerBat(ForEachEnemy(Strike(3, It)))),
            hangTogether, hangTogether.Upgraded("Gain 9 Block. Next turn, draw 1 card.", Seq(Block(9), Apply(NextTurnDraw, 1, You))),
            screech, screech.Upgraded("Apply 2 Doubt to ALL enemies.", ForEachEnemy(Doubt(2, It))),
            wingbeat, wingbeat.Upgraded("Gain 6 Block. Draw 1 card for each missing bat (max 3).",
                Seq(Block(6), DrawN(MinOf(Missing, C(3))))),
            hearingInTheDark, hearingInTheDark.Upgraded(
                "Look at the top 4 cards of your draw pile. Put 1 into your hand and discard the others.", LookAtTop(4)),
            bloodForClay, bloodForClay.Upgraded("Lose 3 HP. Gain 1 Energy. Draw 1 card.", Seq(LoseHp(3), Energy_(1), Draw(1))),
            rend, rend.Upgraded("Lose 2 HP. Deal 15 damage.", Seq(LoseHp(2), Strike(15))),
            claySkin, claySkin.Upgraded("Lose 3 HP. Gain 16 Block.", Seq(LoseHp(3), Block(16))),
            wetClay, wetClay.Upgraded("Gain 7 Block. If you lost HP this turn, gain 7 more.",
                Seq(Block(7), If(LostHpThisTurn, Block(7)))),
            spitBlood, spitBlood.Upgraded("Lose 1 HP. Deal 9 damage.", Seq(LoseHp(1), Strike(9))),
            graveDirt, graveDirt.Upgraded("Deal 10 damage. If a bat died since your last turn, deal 10 more.",
                Seq(Strike(10), If(BatDiedSinceLastTurn, Strike(10)))),
            veilOfShades, veilOfShades.Upgraded("Gain 7 Block, +3 for each Shade.", Block(Plus(C(7), Mul(Own(Shades), 3)))),
            fallAway, fallAway.Upgraded("Your front bat dies (not your last). Gain 1 Energy. Draw 1 card.",
                FrontBatDiesThen(Seq(Energy_(1), Draw(1)))),
            biteOfTheDead, biteOfTheDead.Upgraded("Deal 8 damage, +3 for each Shade.", Strike(Plus(C(8), Mul(Own(Shades), 3)))),
            dustBread, dustBread.Upgraded("Spend 2 Shades: Feed 10.", SpendShades(2, Feed(10))),
        ];
    }

    // "Look at the top N cards of your draw pile. Put 1 into your hand and discard the others."
    private static CombatNodeModel LookAtTop(int n) =>
        Seq(new CombatNodeModel("moveCardToZone", You,
                Card: new CombatCardSpec("chosen", CardZone.DrawPile, Purpose: "choose a card to take", Top: n),
                ToZone: CardZone.Hand),
            CombatNodeModel.ForEachCard(You, CardZone.DrawPile,
                new CombatNodeModel("moveCardToZone", You, Card: new CombatCardSpec("iterated"), ToZone: CardZone.DiscardPile),
                takeFirst: n - 1));

    // "Your front bat dies (not your last). …": the rest only when a bat did die.
    private static CombatNodeModel FrontBatDiesThen(CombatNodeModel then) =>
        Seq(SetCounter(Scratch, Living),
            If(CounterAtLeast(Scratch, 2),
                Seq(LoseHp(new CombatAmountSpec("segmentsValue", ReadId: nameof(SegmentField.FrontHealth))), then)));

    // ── the whole pool ─────────────────────────────────────────────────────────────────────────────────────

    public static IReadOnlyList<BnbCard> All() => [.. Starter(), .. Commons(), .. Uncommons(), .. Rares()];

    public static IReadOnlyList<BnbCard> RewardPool(int act) =>
        Cards.FinalCards.Offerable([.. Commons(), .. Uncommons(), .. Rares()], act);

    public static IReadOnlyList<CardData> Compile() => [.. All().Select(c => c.Compile())];
}
