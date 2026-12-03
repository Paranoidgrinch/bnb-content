using BnbContent.Converter;
using BnbContent.Converter.Witch;
using static BnbContent.Converter.Cards.CardAuthoring;

namespace BnbContent.Tests;

// The shape of the Hedge Witch's shelf (hedge_witch_master.md v2 §3, §8–§11): 4 starters and 20/35/25 cards, 16 a
// family, the act gates, short texts, every Brew and every Hidden Recipe, and her card progression.
public class WitchShelfTests
{
    private static readonly IReadOnlyList<BnbCard> Reward =
        [.. WitchCards.Commons(), .. WitchCards.Uncommons(), .. WitchCards.Rares()];
    private static IEnumerable<BnbCard> Base(IEnumerable<BnbCard> cards) => cards.Where(c => !c.Id.EndsWith('+'));

    private static string FamilyOf(BnbCard card) => (card.Tags ?? []).Single(t => WitchCards.Families.Contains(t));

    [Fact]
    public void She_has_four_starters_and_twenty_thirty_five_twenty_five_with_sixteen_a_family()
    {
        Assert.Equal(4, Base(WitchCards.Starter()).Count());
        Assert.Equal(20, Base(WitchCards.Commons()).Count());
        Assert.Equal(35, Base(WitchCards.Uncommons()).Count());
        Assert.Equal(25, Base(WitchCards.Rares()).Count());
        foreach (var family in WitchCards.Families)
        {
            Assert.Equal(4, Base(WitchCards.Commons()).Count(c => FamilyOf(c) == family));
            Assert.Equal(7, Base(WitchCards.Uncommons()).Count(c => FamilyOf(c) == family));
            Assert.Equal(5, Base(WitchCards.Rares()).Count(c => FamilyOf(c) == family));
        }
        // every card has its upgrade
        Assert.All(Base(Reward), c => Assert.Contains(Reward, u => u.Id == c.Id + "+"));
    }

    [Fact]
    public void The_act_gates_are_twenty_eight_and_seven_and_six_eight_seven_four()
    {
        Assert.All(Base(WitchCards.Commons()), c => Assert.Equal(1, c.Act));
        Assert.Equal(28, Base(WitchCards.Uncommons()).Count(c => c.Act == 1));
        Assert.Equal(7, Base(WitchCards.Uncommons()).Count(c => c.Act == 2));
        Assert.Equal([6, 8, 7, 4], Enumerable.Range(1, 4).Select(a => Base(WitchCards.Rares()).Count(c => c.Act == a)));
    }

    [Fact]
    public void No_card_text_runs_past_fourteen_words()
    {
        var words = Reward.Select(c => (c.Id, Count: c.RulesText.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length));
        Assert.All(Base(Reward).Select(c => (c.Id, Count: c.RulesText.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length)),
            w => Assert.True(w.Count <= 14, $"{w.Id}: {w.Count} words"));
        Assert.NotEmpty(words);
    }

    [Fact]
    public void The_pot_makes_thirty_five_family_brews_twenty_thin_ones_and_twenty_five_hidden_recipes()
    {
        var family = WitchBrews.FamilyBrews();
        Assert.Equal(35, family.Count(b => b.Name != "Thin Brew"));
        Assert.Equal(20, family.Count(b => b.Name == "Thin Brew"));
        Assert.Equal(25, WitchBrews.HiddenRecipes().Count);
        Assert.All([.. family, .. WitchBrews.HiddenRecipes()], b =>
        {
            Assert.Equal(0, b.Cost);
            Assert.True(b.RetainInHand);
            Assert.Contains(ExhaustTag, b.AllTags);
            Assert.Contains(WitchActions.Uncookable, b.AllTags);
        });
        Assert.Equal("Deal 12 damage. Apply 3 Hexed.", family.Single(b => b.Id == "brew_fang_fang_hex").Text);
        Assert.Equal("Deal 6 damage. Apply 3 Hexed. Apply 15% Misfortune.", family.Single(b => b.Id == "brew_fang_hex_fortune").Text);
    }

    [Fact]
    public void Every_rare_hides_one_recipe_with_two_partner_families()
    {
        var rares = Base(WitchCards.Rares()).ToDictionary(c => c.Id, FamilyOf);
        Assert.Equal(rares.Keys.Order(), WitchHiddenRecipes.All.Select(r => r.RareId).Order());
        Assert.All(WitchHiddenRecipes.All, r =>
        {
            Assert.Equal(rares[r.RareId], r.RareFamily);
            Assert.Contains(r.PartnerA, WitchCards.Families);
            Assert.Contains(r.PartnerB, WitchCards.Families);
            Assert.False(string.IsNullOrWhiteSpace(r.Clue));
        });
        Assert.Equal(25, WitchHiddenRecipes.All.Select(r => r.Name).Distinct().Count());
    }

    [Fact]
    public void Into_the_pot_carries_the_recipe_book_for_the_frontend()
    {
        var extra = FightProbe.Game.Presentation.Cards[WitchActions.AddIngredient].Extra!;
        Assert.Equal(35, extra.Keys.Count(k => k.StartsWith("recipe:", StringComparison.Ordinal)));
        Assert.Equal(20, extra.Keys.Count(k => k.StartsWith("thin:", StringComparison.Ordinal)));
        Assert.Equal(25, extra.Keys.Count(k => k.StartsWith("hidden:", StringComparison.Ordinal)));
        Assert.Equal(25, extra.Keys.Count(k => k.StartsWith("clue:", StringComparison.Ordinal)));
        Assert.Equal("Snake-Curse|Deal 12 damage. Apply 3 Hexed.|brew_fang_fang_hex", extra["recipe:fam_fang+fam_fang+fam_hex"]);
    }

    [Fact]
    public void Her_progression_holds_every_card_and_relic_once_and_starts_with_act_one_cards()
    {
        var witch = Progression.Witch;
        var cards = witch.StartCards.Concat(witch.Boosters.SelectMany(b => b.Cards)).ToList();
        var relics = witch.StartRelics.Concat(witch.Boosters.SelectMany(b => b.Relics)).ToList();
        Assert.Equal(Base(Reward).Select(c => c.Id).Order(), cards.Order());
        Assert.Equal(WitchRelics.All().Select(r => r.Id).Order(), relics.Order());
        Assert.Equal(30, witch.StartCards.Count);
        Assert.All(witch.StartCards, id => Assert.Equal(1, Base(Reward).Single(c => c.Id == id).Act));
        Assert.Equal(Enumerable.Range(2, 12), witch.Boosters.Select(b => b.Level));
    }

    [Fact]
    public void Every_general_card_has_one_family_for_her()
    {
        var general = Converter.Cards.FinalCards.GeneralPool(5).Where(c => !c.Id.EndsWith('+')).ToList();
        var marked = WitchFamilies.Mark([.. general.Select(c => c.Compile())]);
        Assert.All(marked, c => Assert.Single(c.Tags, t => WitchCards.Families.Contains(t.value)));
    }
}
