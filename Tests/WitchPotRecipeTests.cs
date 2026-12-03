using BnbContent.Converter.Witch;
using RogueDeck.Core.Combat;
using static BnbContent.Tests.HedgeWitchTests;

namespace BnbContent.Tests;

// Every Brew the pot can make, made the way she makes it (audit 2026-12-03): three plain cards of the mix's
// families cooked by hand bottle exactly that family Brew, and every Rare cooked with its two partner families
// bottles its Hidden Recipe. Plus the pot that fills again in the step it boiled.
public class WitchPotRecipeTests
{
    // One plain card per family: one gift, no rider.
    private static readonly Dictionary<string, string> Plain = new()
    {
        [WitchCards.Fang] = "adders_nip",
        [WitchCards.Hex] = "crooked_finger",
        [WitchCards.Husk] = "pot_lid",
        [WitchCards.Hearth] = "nettle_tea",
        [WitchCards.Fortune] = "black_cat",
    };

    public static TheoryData<string> ThreeGiftMixes() =>
        [.. WitchBrews.Mixes().Where(m => m.Length == 3).Select(m => string.Join(",", m))];

    [Theory]
    [MemberData(nameof(ThreeGiftMixes))]
    public void Three_cooked_cards_bottle_the_brew_of_their_families(string families)
    {
        var mix = families.Split(',');
        var cards = mix.Select(f => Plain[f]).ToArray();
        var (play, session, _) = Fight([.. cards, "pot_lid", "pot_lid"], energy: 9);
        using var _p = play;
        foreach (var card in cards)
            Cook(play, session, card);
        Assert.Empty(Pot(play));
        Assert.Contains(WitchBrews.IdOf(mix), Hand(play));
    }

    public static TheoryData<int> Recipes() => [.. WitchHiddenRecipes.All.Select(r => r.Number)];

    [Theory]
    [MemberData(nameof(Recipes))]
    public void A_rare_cooked_with_its_two_partner_families_bottles_its_hidden_recipe(int number)
    {
        var recipe = WitchHiddenRecipes.All.Single(r => r.Number == number);
        string[] cards = [recipe.RareId, Plain[recipe.PartnerA], Plain[recipe.PartnerB]];
        var (play, session, _) = Fight([.. cards, "pot_lid", "pot_lid"], energy: 9);
        using var _p = play;
        foreach (var card in cards)
            Cook(play, session, card);
        Assert.Empty(Pot(play));
        Assert.Contains(recipe.Id, Hand(play));
    }

    [Fact]
    public void A_pot_that_is_full_again_after_its_boil_boils_again()
    {
        // Two cooked, then Bird in the Hand on a Ripe enemy: two hits and two Plucks, two more from Ripe — four
        // Morsels in one step. The first fills the pot (a Brew); the three that waited fill it again (a second).
        var (play, session, enemy) = Fight(["adders_nip", "pot_lid", "bird_in_the_hand", "pot_lid", "pot_lid"],
            enemyStatuses: (WitchKeywords.Ripe, 2));
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "pot_lid");
        Play(play, session, "bird_in_the_hand", enemy);
        Assert.True(Pot(play).Count < WitchPot.Places, $"the pot waits full: {string.Join(",", Pot(play))}");
        Assert.Equal(2, Hand(play).Count(c => c.StartsWith("brew_", StringComparison.Ordinal)));
    }

    [Fact]
    public void Six_morsels_in_one_step_boil_the_pot_twice_and_leave_it_empty()
    {
        // Wild Hunt+ on two enemies: six hits, six Plucks, all in one step — two full pots, two Red Teeth.
        var probe = FightProbe.Roster("probe.witch.hunt", 9, ("ordinance_tablet", "stone_precedent", 300),
            ("embossed_seal", "heavy_impression", 300));
        var (play, session, enemy) = FightProbe.Start(probe, ["wild_hunt+", "pot_lid", "pot_lid", "pot_lid", "pot_lid"],
            character: WitchCharacter.Id);
        using var _p = play;
        Play(play, session, "wild_hunt+", enemy);
        Assert.Empty(Pot(play));
        Assert.Equal(2, Hand(play).Count(c => c == WitchBrews.Strong(WitchCards.Fang)));
        Assert.Equal(6, Pile(play, CardZone.ExhaustPile).Count(c => c == WitchBrews.Morsel(WitchCards.Fang)));
    }

    [Fact]
    public void Cards_the_boil_kept_never_boil_the_pot_again_by_themselves()
    {
        // Cracked Cauldron (two places) and Never Wash the Pot: Knotted Cord fills both places and boils the pot;
        // kept in it, it still fills both — but alone it is no new pot. One Brew, the cord waits.
        var (play, session, _) = Fight(["never_wash_the_pot", "knotted_cord", "pot_lid", "pot_lid", "pot_lid"],
            relics: [WitchRelics.CrackedCauldron]);
        using var _p = play;
        Play(play, session, "never_wash_the_pot", null);
        var driver = play.CombatDriver!;
        driver.UseAction(new CardDefinitionId(WitchActions.AddIngredient), null);
        driver.SupplyCardChoice([driver.PendingCardChoice!.First(c => c.DefinitionId.value == "knotted_cord").Id]);
        Assert.Null(session.Error);
        // Never Wash the Pot asks which card stays: the cord.
        driver.SupplyCardChoice([driver.PendingCardChoice!.First(c => c.DefinitionId.value == "knotted_cord").Id]);
        Assert.Null(session.Error);
        Assert.Null(driver.PendingCardChoice);
        Assert.Equal(["knotted_cord"], Pot(play));
        Assert.Single(Hand(play), c => c.StartsWith("brew_", StringComparison.Ordinal));
    }
}
