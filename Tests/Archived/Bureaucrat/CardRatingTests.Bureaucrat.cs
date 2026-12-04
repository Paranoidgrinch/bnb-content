using BnbContent.Converter.Playtest;

namespace BnbContent.Tests;

// The shelved Bureaucrat's part of this class (Converter/Archived.cs, 2026-12-04).
public partial class CardRatingTests
{
    // ⚠ The Seal conversion is compiled into every card that grants Seal. Counted as the card's own effect it
    // would pay Waxing Authority for three stacks spent and a Ratify it only sometimes causes.
    [Fact]
    public void The_seal_conversion_is_the_keyword_not_the_card()
    {
        var wax = Rows["waxing_authority"];   // Deal 6 damage. Apply 1 Seal.
        Assert.Equal(6, wax.Read.Damage);
        Assert.Equal(1, wax.Read.Statuses["seal"]);
        Assert.DoesNotContain("ratified", wax.Read.Statuses.Keys);
        Assert.DoesNotContain("if", wax.Read.Flags);
    }

    [Fact]
    public void A_rite_is_flagged_rather_than_scored_as_nothing()
    {
        var rite = Rows["black_ledger"];
        Assert.Contains(rite.Read.Flags, f => f.StartsWith("rule:", StringComparison.Ordinal));
    }

    // "Requires at least 1 Seal. … Ratify it immediately. Draw 1 card." Asking about Seal is not the
    // conversion; only "at least 3" is.
    [Fact]
    public void A_card_that_asks_about_seal_for_itself_is_read()
    {
        var privy = Rows["privy_seal"];
        Assert.Contains("if", privy.Read.Flags);
        Assert.True(privy.Read.Draw > 0);
    }
}
