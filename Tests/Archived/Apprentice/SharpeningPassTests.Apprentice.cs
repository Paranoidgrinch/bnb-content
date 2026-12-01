using BnbContent.Converter.Apprentice;
using BnbContent.Converter.Cards;

namespace BnbContent.Tests;

// The Apprentice's part of the sharpening pass, shelved with him (Converter/Archived.cs).
public partial class SharpeningPassTests
{
    // ── Apprentice ─────────────────────────────────────────────────────────────────────────────────────────

    // Final Draft pays 2 for each Rote and Poise (was 1).
    [Fact]
    public void Final_draft_pays_two_for_each_rote()
    {
        var (play, session, enemy) = Fight(
            ["ap_recitation", "ap_final_draft", "ap_candle_stub", "ap_candle_stub", "ap_candle_stub"],
            character: ApprenticeCharacter.Id);
        Play(play, session, "ap_recitation", enemy);               // 2 Rote
        var before = Enemy(play, enemy).Health.Current;
        Play(play, session, "ap_final_draft", enemy);
        Assert.Equal(before - (14 + 2 * 2), Enemy(play, enemy).Health.Current);
        play.Dispose();
    }

    // Lectern gives Poise as well as Rote, so it is no longer a dearer Recitation.
    [Fact]
    public void Lectern_gives_rote_and_poise()
    {
        var (play, session, enemy) = Fight(
            ["ap_lectern", "ap_candle_stub", "ap_candle_stub", "ap_candle_stub", "ap_candle_stub"],
            character: ApprenticeCharacter.Id);
        Play(play, session, "ap_lectern", enemy);
        Assert.Equal(3, FightProbe.StacksOf(Hero(play), ApprenticeKeywords.Rote));
        Assert.Equal(3, FightProbe.StacksOf(Hero(play), ApprenticeKeywords.Poise));
        play.Dispose();
    }

    // His six cards with a lasting effect are Rites, so everything that reads Rites sees them.
    [Theory]
    [InlineData("ap_copybook")]
    [InlineData("ap_borrowed_grimoire")]
    [InlineData("ap_burning_glass")]
    [InlineData("ap_masters_hat")]
    [InlineData("ap_examiners_bell")]
    [InlineData("ap_apprentices_oath")]
    public void His_lasting_cards_are_rites(string cardId) =>
        Assert.Contains(FightProbe.Game.Cards.Single(c => c.Id == cardId).Tags, t => t.value == CardAuthoring.RiteTag);
}
