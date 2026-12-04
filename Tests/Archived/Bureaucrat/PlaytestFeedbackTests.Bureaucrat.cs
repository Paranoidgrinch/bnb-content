using BnbContent.Converter;
using BnbContent.Converter.Cards;
using BnbContent.Converter.Relics;
using RogueDeck.Core.Combat;
using RogueDeck.Run;

namespace BnbContent.Tests;

// The shelved Bureaucrat's part of this class (Converter/Archived.cs, 2026-12-04).
public partial class PlaytestFeedbackTests
{
    // P5-1 — an upgrade improves what the card is about, not only its damage.
    [Fact]
    public void Upgrades_grow_the_thing_the_card_is_about()
    {
        var text = FinalCards.All().ToDictionary(c => c.Id, c => c.RulesText);
        Assert.Equal("Deal 8 damage. Apply 3 Paperwork. If the target is Ratified, apply 2 more.", text["cursed_addendum+"]);
        Assert.Equal("Deal 5 damage twice. Each hit applies 1 Seal.", text["waxing_authority+"]);
        Assert.Equal("Gain 7 Block. If the target intends to Attack, apply 3 Doubt and gain 3 more Block.", text["petty_objection+"]);
        // The "+" of Skeleton Staff used to be the base card word for word.
        var staff = FinalCards.All().Single(c => c.Id == "skeleton_staff");
        var staffPlus = FinalCards.All().Single(c => c.Id == "skeleton_staff+");
        Assert.True(staffPlus.Cost < staff.Cost);
        // No card's "+" is its base card again.
        foreach (var card in FinalCards.All().Where(c => !c.Id.EndsWith('+')))
            if (FinalCards.All().FirstOrDefault(c => c.Id == card.Id + "+") is { } plus)
                Assert.False(plus.RulesText == card.RulesText && plus.Cost == card.Cost,
                    $"{card.Id}+ is {card.Id} again");
    }
}
