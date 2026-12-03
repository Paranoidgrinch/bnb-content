using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Cards.CardAuthoring;

namespace BnbContent.Converter.Witch;

// WHAT THE POT MAKES (hedge_witch_master.md v2 §3): every Brew she can bottle, as a card of its own — 0 Energy,
// Retain, Exhaust, Temporary — whose text is the exact sum of its gifts. 35 family Brews (5 Strong, 30 mixed),
// 20 Thin Brews (one or two gifts: Junk in the pot, or Cracked Cauldron), the 25 Hidden Recipes
// (WitchHiddenRecipes), and the five Morsels a Pluck puts into the pot. The boil (WitchPot) picks one by the
// families' weights; nothing here decides anything.
public static class WitchBrews
{
    public const string BrewTag = "brew";
    public const string MorselTag = "morsel";

    // The gifts (§2) — BALANCE DRAFT.
    public const int FangGift = 6, HexGift = 3, HuskGift = 6, HearthDraw = 1, HearthMend = 2, FortuneGift = 15;

    private static readonly Dictionary<string, string> Short = new()
    {
        [WitchCards.Fang] = "fang",
        [WitchCards.Hex] = "hex",
        [WitchCards.Husk] = "husk",
        [WitchCards.Hearth] = "hearth",
        [WitchCards.Fortune] = "fortune",
    };

    // Every family mix of one to three gifts, families in canonical order (Fang, Hex, Husk, Hearth, Fortune).
    public static IEnumerable<string[]> Mixes()
    {
        var f = WitchCards.Families;
        for (var a = 0; a < f.Length; a++)
        {
            yield return [f[a]];
            for (var b = a; b < f.Length; b++)
            {
                yield return [f[a], f[b]];
                for (var c = b; c < f.Length; c++)
                    yield return [f[a], f[b], f[c]];
            }
        }
    }

    public static string IdOf(IReadOnlyList<string> mix) => "brew_" + string.Join("_", mix.Select(m => Short[m]));
    public static string Strong(string family) => IdOf([family, family, family]);
    public static string Morsel(string family) => "morsel_" + Short[family];
    public static string MorselOf(string family) => "morsel_of_" + family;

    // The names (§3.1–§3.2), by the families joined in canonical order.
    private static readonly Dictionary<string, string> Names = new()
    {
        ["fang_fang_fang"] = "Red Teeth",
        ["hex_hex_hex"] = "Third Night",
        ["husk_husk_husk"] = "Heartwood",
        ["hearth_hearth_hearth"] = "Hearth Physic",
        ["fortune_fortune_fortune"] = "Black Cat's Luck",

        ["fang_fang_hex"] = "Snake-Curse",
        ["fang_fang_husk"] = "Thornhide",
        ["fang_fang_hearth"] = "Hunter's Stew",
        ["fang_fang_fortune"] = "Hare's Luck",
        ["fang_hex_hex"] = "Witch-Bite",
        ["hex_hex_husk"] = "Black Bark",
        ["hex_hex_hearth"] = "Bitter Ale",
        ["hex_hex_fortune"] = "Crooked Moon",
        ["fang_husk_husk"] = "Hedgehog Broth",
        ["hex_husk_husk"] = "Bark and Bane",
        ["husk_husk_hearth"] = "Bone Broth",
        ["husk_husk_fortune"] = "Wishbone Soup",
        ["fang_hearth_hearth"] = "Oxtail Soup",
        ["hex_hearth_hearth"] = "Fever Tea",
        ["husk_hearth_hearth"] = "Thick Stew",
        ["hearth_hearth_fortune"] = "Wassail",
        ["fang_fortune_fortune"] = "Cat's Claw",
        ["hex_fortune_fortune"] = "Ill Star",
        ["husk_fortune_fortune"] = "Salt Pork",
        ["hearth_fortune_fortune"] = "Tea Leaves",

        ["fang_hex_husk"] = "Briar Hex",
        ["fang_hex_hearth"] = "Hotchpotch",
        ["fang_hex_fortune"] = "Snake Oil",
        ["fang_husk_hearth"] = "Poacher's Pot",
        ["fang_husk_fortune"] = "Fox's Chance",
        ["fang_hearth_fortune"] = "Rook Pie",
        ["hex_husk_hearth"] = "Countercharm",
        ["hex_husk_fortune"] = "Witch Cake",
        ["hex_hearth_fortune"] = "Poppy Tea",
        ["husk_hearth_fortune"] = "House Blessing",
    };

    public static string NameOf(IReadOnlyList<string> mix) =>
        mix.Count == 3 ? Names[string.Join("_", mix.Select(m => Short[m]))] : "Thin Brew";

    // ── the text and the program of a family Brew ─────────────────────────────────────────────────────────

    public static (string Text, CombatNodeModel Program) Effect(IReadOnlyList<string> mix)
    {
        int Count(string family) => mix.Count(m => m == family);
        if (mix.Count == 3 && mix.Distinct().Count() == 1)
            return mix[0] switch
            {
                WitchCards.Fang => ("Deal 8 damage 3 times.", Repeat(3, Damage(8))),
                WitchCards.Hex => ("Apply 5 Hexed to ALL enemies. Every Hex bursts.",
                    Seq(Apply(WitchKeywords.Hexed, 5, AllEnemies), WitchCards.EveryHexBursts(1))),
                WitchCards.Husk => ("Gain 14 Block and 5 Ward Wax.",
                    Seq(Block(14), Apply(Cards.Keywords.WardWax, 5, You))),
                WitchCards.Hearth => ("Draw 2. Gain 1 Energy. Mend 5.", Seq(Draw(2), Energy_(1), WitchCards.Mend(5))),
                WitchCards.Fortune => ("It is Jinxed.", WitchCards.Jinx()),
                _ => throw new ArgumentOutOfRangeException(nameof(mix)),
            };

        var text = new List<string>();
        var steps = new List<CombatNodeModel>();
        void Add(int n, Func<int, string> words, Func<int, CombatNodeModel> step)
        {
            if (n == 0)
                return;
            text.Add(words(n));
            steps.Add(step(n));
        }
        Add(Count(WitchCards.Fang), n => $"Deal {FangGift * n} damage.", n => Damage(FangGift * n));
        Add(Count(WitchCards.Hex), n => $"Apply {HexGift * n} Hexed.", n => Apply(WitchKeywords.Hexed, HexGift * n));
        Add(Count(WitchCards.Fortune), n => $"Apply {FortuneGift * n}% Misfortune.",
            n => Apply(WitchKeywords.Misfortune, FortuneGift * n));
        Add(Count(WitchCards.Husk), n => $"Gain {HuskGift * n} Block.", n => Block(HuskGift * n));
        Add(Count(WitchCards.Hearth), n => $"Draw {HearthDraw * n}. Mend {HearthMend * n}.",
            n => Seq(Draw(HearthDraw * n), WitchCards.Mend(HearthMend * n)));
        return (string.Join(" ", text), Seq([.. steps]));
    }

    // ── the cards ─────────────────────────────────────────────────────────────────────────────────────────

    // A Brew: 0 Energy, kept in hand, gone when played, never copied or recorded.
    public static BnbCard Brew(string id, string name, string text, CombatNodeModel program) =>
        new(id, name, WorkingTag, 0, text, program, Rarity: "token",
            Tags: [BrewTag, TemporaryTag, ExhaustTag, WitchActions.Uncookable, WitchCards.CharacterTag],
            RetainInHand: true);

    public static IReadOnlyList<BnbCard> FamilyBrews() =>
    [
        .. Mixes().Select(mix =>
        {
            var (text, program) = Effect(mix);
            return Brew(IdOf(mix), NameOf(mix), text, program);
        }),
    ];

    public static IReadOnlyList<BnbCard> HiddenRecipes() =>
        [.. WitchHiddenRecipes.All.Select(r => Brew(r.Id, r.Name, r.Text, r.Program))];

    // A Morsel: a bit of an enemy in her pot, of one family. It cannot be played, and vanishes once boiled.
    public static IReadOnlyList<BnbCard> Morsels() =>
    [
        .. WitchCards.Families.Select(f => new BnbCard(Morsel(f), $"Morsel ({WitchCards.FamilyName(f)})", JunkTag, 0,
            $"Unplayable. In the pot, it is {WitchCards.FamilyName(f)}; it vanishes once boiled.", Seq(),
            Rarity: "token", Tags: [MorselTag, MorselOf(f), f, TemporaryTag, UnplayableTag, WitchCards.CharacterTag])),
    ];

    public static IReadOnlyList<BnbCard> All() => [.. FamilyBrews(), .. HiddenRecipes(), .. Morsels()];
}
