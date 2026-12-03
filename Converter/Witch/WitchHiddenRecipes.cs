using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Cards.CardAuthoring;
using static BnbContent.Converter.Witch.WitchCards;

namespace BnbContent.Converter.Witch;

// EVERY RARE HIDES A RECIPE (hedge_witch_master.md v2 §9): the Rare in the pot with its two partner families (the
// other two places) makes this instead of the ordinary Brew. Upgrades do not matter. Not with Cracked Cauldron's
// two places or with Hag Stone. The Recipe Book shows the clue until it is made once.
public static class WitchHiddenRecipes
{
    public sealed record HiddenRecipe(
        int Number, string Id, string Name, string RareId, string RareFamily, string PartnerA, string PartnerB,
        string Text, CombatNodeModel Program, string Clue);

    private static HiddenRecipe R(int n, string rareId, string rareFamily, string a, string b, string name,
        string text, CombatNodeModel program, string clue) =>
        new(n, "recipe_" + Snake(name), name, rareId, rareFamily, a, b, text, program, clue);

    private static string Snake(string name) =>
        new string([.. name.ToLowerInvariant().Select(c => char.IsLetter(c) ? c : '_')]).Replace("__", "_").Trim('_');

    public static readonly IReadOnlyList<HiddenRecipe> All =
    [
        // ── Fang ─────────────────────────────────────────────────────────────────────────────────────────
        R(1, "bird_in_the_hand", Fang, Fortune, Hearth, "Blackbird Pie",
            "Deal 6 damage 3 times. Draw 2.", Seq(Repeat(3, Damage(6)), Draw(2)),
            "Four and twenty, baked with a little luck."),
        R(2, "into_the_pot_with_you", Fang, Fang, Hearth, "A Fine Kettle of Fish",
            "Deal 20 damage. If it dies, gain 2 Energy.", Seq(Damage(20), If(Killed, Energy_(2))),
            "What went in whole comes out a supper."),
        R(3, "carrion_flight", Fang, Hex, Fortune, "Crow's Feast",
            "Apply 3 Ripe and 3 Hexed to ALL enemies.",
            Seq(Apply(WitchKeywords.Ripe, 3, AllEnemies), Apply(WitchKeywords.Hexed, 3, AllEnemies)),
            "The crows know an ill-starred field."),
        R(4, "last_drop", Fang, Husk, Hearth, "Last Orders",
            "Gain 1 Energy and draw 1 for each Brew in your hand.",
            Seq(new CombatNodeModel("gainResource", You, OtherBrewsInHand, Energy.value),
                new CombatNodeModel("drawCards", You, OtherBrewsInHand)),
            "Drink up — and keep your coat on."),
        R(5, "wild_hunt", Fang, Hex, Fortune, "The Hunt Rides Out",
            "Deal 8 damage to ALL enemies twice. Each gains 20% Misfortune.",
            Seq(Repeat(2, Damage(8, AllEnemies)), Apply(WitchKeywords.Misfortune, 20, AllEnemies)),
            "Curse the night, and pray your luck holds."),

        // ── Hex ──────────────────────────────────────────────────────────────────────────────────────────
        R(6, "last_breath_hex", Hex, Fang, Hex, "Dead Man's Ale",
            "Apply 8 Hexed to ALL enemies.", Apply(WitchKeywords.Hexed, 8, AllEnemies),
            "A dying curse, sharpened, served to all."),
        R(7, "ill_wishing", Hex, Hex, Fortune, "Bad Moon",
            "ALL enemies gain 4 Hexed and 20% Misfortune.",
            Seq(Apply(WitchKeywords.Hexed, 4, AllEnemies), Apply(WitchKeywords.Misfortune, 20, AllEnemies)),
            "Wish them ill under a crooked moon."),
        R(8, "name_written_backwards", Hex, Hex, Husk, "Backwards Brew",
            "Double every enemy's Hexed.", DoubleOnEvery(WitchKeywords.Hexed),
            "Read the bark backwards."),
        R(9, "call_the_third_night", Hex, Hex, Hearth, "Midnight Broth",
            "Every Hex bursts twice. Mend 5.", Seq(EveryHexBursts(2), Mend(5)),
            "At midnight the kettle sings twice."),
        R(10, "hex_in_the_rafters", Hex, Fang, Hex, "Smoke in the Rafters",
            "Every Hex bursts. ALL enemies gain 4 Hexed.",
            Seq(EveryHexBursts(1), Apply(WitchKeywords.Hexed, 4, AllEnemies)),
            "Teeth and a curse, hung up to smoke."),

        // ── Husk ─────────────────────────────────────────────────────────────────────────────────────────
        R(11, "slow_and_steady", Husk, Husk, Hearth, "Tortoise Soup",
            "Gain 12 Block. Your Block doesn't fade next turn.", Seq(Block(12), KeepBlockNextTurn()),
            "A shell and a slow fire."),
        R(12, "blackthorn_winter", Husk, Husk, Hex, "Sloe Gin",
            "Gain 10 Block. ALL enemies gain 4 Hexed.", Seq(Block(10), Apply(WitchKeywords.Hexed, 4, AllEnemies)),
            "Sloes after the cold snap, bitter as spite."),
        R(13, "a_watched_pot", Husk, Husk, Fortune, "It Never Boils",
            "Gain 20 Block. Next turn, gain 1 Energy.", Seq(Block(20), EnergyNextTurn(1)),
            "Don't stare at it. Knock on wood instead."),
        R(14, "under_the_hedge", Husk, Fang, Husk, "Hedge Pudding",
            "Gain 10 Ward Wax.", Apply(Cards.Keywords.WardWax, 10, You),
            "Thorns and bark, boiled in a cloth."),
        R(15, "safe_as_houses", Husk, Husk, Hearth, "Hearth and Home",
            "Gain 8 Block for each Brew in your hand.", Block(Times(OtherBrewsInHand, 8)),
            "Walls, a fire, and full bottles on the shelf."),

        // ── Hearth ───────────────────────────────────────────────────────────────────────────────────────
        R(16, "too_many_cooks", Hearth, Fang, Hearth, "Spoiled Broth",
            "Deal 6 damage to ALL enemies. Draw 3.", Seq(Damage(6, AllEnemies), Draw(3)),
            "Everyone threw something in."),
        R(17, "out_of_the_frying_pan", Hearth, Fang, Fortune, "Into the Fire",
            "Deal 12 damage to ALL enemies.", Damage(12, AllEnemies),
            "Leap — and hope."),
        R(18, "keep_the_pot_boiling", Hearth, Hex, Hearth, "Perpetual Stew",
            "Draw 2. Gain 2 Energy.", Seq(Draw(2), Energy_(2)),
            "Never let it go cold; curse anyone who does."),
        R(19, "hair_of_the_dog", Hearth, Hearth, Fortune, "Morning After",
            "Mend 10. Remove all your debuffs.",
            Seq(Mend(10), new CombatNodeModel("cleanse", You, Polarity: RogueDeck.Core.Combat.StatusPolarity.Debuff)),
            "A cure that is mostly luck."),
        R(20, "never_wash_the_pot", Hearth, Husk, Hearth, "Grandmother's Stock",
            "Gain 2 Energy. Draw 3. Mend 6.", Seq(Energy_(2), Draw(3), Mend(6)),
            "Seasoned since before your mother's mother."),

        // ── Fortune ──────────────────────────────────────────────────────────────────────────────────────
        R(21, "rabbits_foot", Fortune, Fang, Fortune, "Jugged Hare",
            "Deal 15 damage. It gains 30% Misfortune.", Seq(Damage(15), Apply(WitchKeywords.Misfortune, 30)),
            "Lucky for one of you."),
        R(22, "finders_keepers", Fortune, Hearth, Fortune, "Magpie's Hoard",
            "Draw 3. Gain 1 Energy.", Seq(Draw(3), Energy_(1)),
            "Shiny things, kept by the hearth."),
        R(23, "double_or_nothing", Fortune, Hex, Fortune, "Crooked Sixpence",
            "Double every enemy's Misfortune.", DoubleOnEvery(WitchKeywords.Misfortune),
            "Found on a crooked stile."),
        R(24, "seven_years_bad_luck", Fortune, Husk, Fortune, "Cracked Glass",
            "Every enemy is Jinxed.", Jinx(AllEnemies),
            "A broken mirror, a cracked shell."),
        R(25, "fortune_favours_the_bold", Fortune, Fang, Fortune, "Fool's Luck",
            "It is Jinxed. Deal 20 damage.", Seq(Jinx(), Damage(20)),
            "Bite first, and trust the cat."),
    ];

    public static IReadOnlyDictionary<int, string> Clues => All.ToDictionary(r => r.Number, r => r.Clue);
}
