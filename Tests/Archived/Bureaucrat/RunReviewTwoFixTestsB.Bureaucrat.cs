using BnbContent.Converter;
using BnbContent.Converter.Cards;
using BnbContent.Converter.Relics;
using RogueDeck.Core.Combat;
using RogueDeck.Run;
using static BnbContent.Tests.RunBench;

namespace BnbContent.Tests;

// The shelved Bureaucrat's part of this class (Converter/Archived.cs, 2026-12-04).
public partial class RunReviewTwoFixTestsB
{
    // "Deal 18 damage. If the target has no Paperwork… deal 5 additional damage."
    [Fact]
    public void Blank_warrants_additional_damage_is_part_of_the_one_blow()
    {
        Assert.Equal(18 + 5 + 3, Dealt("blank_warrant", [], 3));
    }
}
