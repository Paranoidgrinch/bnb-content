namespace BnbContent.Converter.Witch;

// What the pot can make, for the frontend (hedge_witch_master.md v2 §3, §9, §12): written onto Into the Pot's
// presentation (Extra), so the pot can say what it is about to make and the Recipe Book can list it. A frontend only
// reads; the rule itself is WitchPot.
//
//   recipe:<fam>+<fam>+<fam>  = "Name|effect|brew card id"   (the 35 family Brews; families in canonical order)
//   thin:<fam>[+<fam>]        = "Name|effect|brew card id"   (the 20 Thin Brews)
//   hidden:<n>                = "Name|rare card id+<fam>+<fam>|effect|brew card id"
//   clue:<n>                  = the margin note shown until the Hidden Recipe is made
public static class WitchRecipes
{
    public static IReadOnlyDictionary<string, string> Presentation()
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var mix in WitchBrews.Mixes())
        {
            var (text, _) = WitchBrews.Effect(mix);
            var key = (mix.Length == 3 ? "recipe:" : "thin:") + string.Join("+", mix);
            result[key] = $"{WitchBrews.NameOf(mix)}|{text}|{WitchBrews.IdOf(mix)}";
        }
        foreach (var recipe in WitchHiddenRecipes.All)
        {
            result[$"hidden:{recipe.Number}"] =
                $"{recipe.Name}|{recipe.RareId}+{recipe.PartnerA}+{recipe.PartnerB}|{recipe.Text}|{recipe.Id}";
            result[$"clue:{recipe.Number}"] = recipe.Clue;
        }
        return result;
    }
}
