using BnbContent.Converter.Cards;
using BnbContent.Converter.Relics;
using RogueDeck.Core.Combat;
using RogueDeck.Run;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Sandbox.Run;

namespace BnbContent.Tests;

// The shelved Bureaucrat's part of this class (Converter/Archived.cs, 2026-12-04).
public partial class RelicCombatTests
{
    // "The first time each turn you Archive a card, gain 5 Block and draw 1." The Archive keyword announces
    // itself with a status on the player, so this also proves the relic hears the player's own filings — and
    // that the once-a-turn latch holds when the second Archive follows in the same turn.
    [Fact]
    public void Archive_key_pays_for_the_first_archive_of_a_turn_only()
    {
        var (play, session, enemyId) = WithRelic("archive_key", Enumerable.Repeat("smudged_index", 12).ToArray());

        ArchiveOne(play, session, enemyId);          // 6 Block from the card + 5 from the relic
        Assert.Equal(11, Block(Hero(play)));

        ArchiveOne(play, session, enemyId);          // the same turn: the card's 6 Block alone
        Assert.Equal(17, Block(Hero(play)));
        play.Dispose();
    }
}
