using BnbContent.Converter.Zauberlehrling;
using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Sandbox.Run;
using static BnbContent.Tests.LieutenantTests;

namespace BnbContent.Tests;

// The rebuilt Sorcerer's Apprentice in live fights of the real document (zauberlehrling_master.md §2): his start, the
// canon's turn one, a bucket breaking and the Old Broom standing up again, the water as a weapon, and the general
// pool working through his brooms (Ward Wax). The numbers are the canon's BALANCE DRAFTS.
public class ZauberlehrlingTests
{
    private static (RunPlayback Play, InteractiveRunSession Session, CombatantId Enemy) Fight(
        string[] deck, string enemy = Quiet, string intent = QuietIntent, params (string Status, int Stacks)[] hero) =>
        FightProbe.Start(FightProbe.SoloAgainstHero(enemy, intent, 9, hero), deck, character: ZlCharacter.Id);

    private static string[] Five(params string[] cards) =>
        [.. cards, .. Enumerable.Repeat("zl_hold_the_pail", Math.Max(0, 5 - cards.Length))];

    private static BroomLineState Line(RunPlayback play) => Now(play).State.GetBroomLine(Now(play).HeroId)!;

    [Fact]
    public void He_starts_with_seventy_two_health_ten_cards_and_his_brooms()
    {
        var start = ZlCharacter.Start;
        Assert.Equal(72, start.MaxHealth);
        Assert.Equal(10, start.Deck.Count);
        Assert.Equal(4, start.Deck.Count(c => c.value == "zl_shoo"));
        Assert.Equal(4, start.Deck.Count(c => c.value == "zl_hold_the_pail"));
        Assert.Single(start.Deck, c => c.value == "zl_walle_walle");
        Assert.Single(start.Deck, c => c.value == "zl_wring_out");
        Assert.Contains(start.CombatStatuses, s => s.Status.value == ZlKeywords.Brooms);
        Assert.Equal(ZlKeywords.Brooms, FightProbe.Game.Brooms!.Bearer.value);
        Assert.Contains(FightProbe.Game.Characters, c => c.Id == ZlCharacter.Id);
    }

    // Canon §2.6: Walle! Walle! (a second broom at 2), Shoo! (the Old Broom hits for 3 + 3), Hold the Pail (the Old
    // Broom stands still as a bucket of 3 + 5). The new broom sweeps for 2 at the turn's end and speeds up to 3.
    [Fact]
    public void The_canons_first_turn()
    {
        var (play, session, enemy) = Fight(Five("zl_walle_walle", "zl_shoo"));
        using var _ = play;
        Play(play, session, "zl_walle_walle", enemy);
        Assert.Equal(2, Line(play).Count);
        var before = Body(play, enemy).Health.Current;
        Play(play, session, "zl_shoo", enemy);
        Assert.Equal(before - 6, Body(play, enemy).Health.Current);
        Play(play, session, "zl_hold_the_pail", enemy);
        Assert.True(Line(play).Figures[0].IsBucket);
        Assert.Equal(8, Line(play).Figures[0].Water);
        Assert.Equal(8, Block(Hero(play)));

        EndTurn(play, session);
        var line = Line(play);
        Assert.Equal(1, line.Puddles);
        Assert.Equal((3, 3), (line.Figures[0].Momentum, line.Figures[1].Momentum));
        Assert.All(line.Figures, f => Assert.False(f.IsBucket));
        Assert.Equal(0, Block(Hero(play)));
    }

    // Two hits of 5 against a bucket of 8: the first leaves 3, the second breaks it and 2 reach him. The Old Broom is
    // back next turn at the front with 1 Momentum.
    [Fact]
    public void A_bucket_breaks_and_the_old_broom_stands_up_again()
    {
        var (play, session, enemy) = Fight(Five(), Twice, TwiceIntent);
        using var _ = play;
        Play(play, session, "zl_hold_the_pail", enemy);
        EndTurn(play, session);
        Assert.Equal(70, Hero(play).Health.Current);
        var line = Line(play);
        Assert.Single(line.Figures);
        Assert.True(line.Figures[0].IsOld);
        Assert.Equal(1, line.Figures[0].Momentum);
    }

    [Fact]
    public void The_water_is_a_weapon()
    {
        var (play, session, enemy) = Fight(Five("zl_fill_the_basin", "zl_dishwater", "zl_fill_the_basin", "zl_wring_out"));
        using var _ = play;
        Play(play, session, "zl_fill_the_basin", enemy);
        Assert.Equal(3, Line(play).Puddles);
        Assert.Equal(4, Line(play).Figures[0].Momentum);
        var hp = Body(play, enemy).Health.Current;
        Play(play, session, "zl_dishwater", enemy);
        Assert.Equal(hp - 6, Body(play, enemy).Health.Current);
        Play(play, session, "zl_fill_the_basin", enemy);
        Play(play, session, "zl_wring_out", enemy);
        Assert.Equal(hp - 6 - 6, Body(play, enemy).Health.Current);
        Assert.Equal(0, Line(play).Puddles);
    }

    // The general pool is never restricted (user, 2026-12-02): Ward Wax gives its Block as for anyone, and that Block
    // stands in a bucket — the Old Broom's, which brings its Momentum too.
    [Fact]
    public void Ward_wax_works_through_his_buckets()
    {
        var (play, session, _) = Fight(Five(), hero: ("ward_wax", 5));
        using var __ = play;
        Assert.Null(session.Error);
        var line = Line(play);
        Assert.True(line.Figures[0].IsBucket);
        Assert.Equal(Block(Hero(play)), line.TotalWater);
        Assert.Equal(5 + 3, Block(Hero(play)));
    }

    // Card text stays short (playtest 3): about ten words, none of his over fourteen.
    [Fact]
    public void His_card_texts_are_short()
    {
        foreach (var card in ZlCards.All())
            Assert.True(card.RulesText.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length <= 14, card.Id);
    }
}
