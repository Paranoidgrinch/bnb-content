using BnbContent.Converter.Playtest;

namespace BnbContent.Tests;

// The static card rating (BALANCE_PLAN K1): what it counts, what it refuses to count, and that it reads every
// card the game ships.
public partial class CardRatingTests
{
    private static readonly IReadOnlyDictionary<string, CardRating.Row> Rows =
        CardRating.Rate(FightProbe.Game).ToDictionary(r => r.Card.Id);

    [Fact]
    public void Paper_cut_is_the_yardstick_six_points_for_one_energy()
    {
        var cut = Rows["paper_cut"];
        Assert.Equal(6, cut.Read.Damage);
        Assert.Equal(6, cut.PerEnergy);
    }

    // "Spend up to 6 Ward Wax. Deal 10 damage, +5 per Wax."
    [Fact]
    public void A_scaling_card_is_ranked_by_what_it_does_with_no_set_up_and_shows_its_ceiling()
    {
        var judgment = Rows["tallow_judgment"];
        Assert.Equal(10, judgment.Read.Damage);
        Assert.Equal(5, judgment.PerEnergy);
        Assert.True(judgment.MaxPerEnergy > judgment.PerEnergy);
        Assert.Contains("scales", judgment.Read.Flags);
    }

    [Fact]
    public void Every_node_of_every_card_is_read()
    {
        var unread = Rows.Values
            .SelectMany(r => r.Read.Flags.Where(f => f.StartsWith("unread:", StringComparison.Ordinal))
                .Select(f => $"{r.Card.Id} {f}"))
            .ToList();
        Assert.Empty(unread);
    }

}
