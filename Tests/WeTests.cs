using BnbContent.Converter.We;
using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Sandbox.Run;
using static BnbContent.Tests.LieutenantTests;

namespace BnbContent.Tests;

// Wê in live fights of the real document (we_master.md v1): his start, the bats, the one-bat limit after Block, the draw
// per living bat, Feed into Surplus, Take Wing, Shades, and his own costs passing the limit. Numbers are the canon's
// BALANCE DRAFTS.
public class WeTests
{
    private static (RunPlayback Play, InteractiveRunSession Session, CombatantId Enemy) Fight(
        string[] deck, int? health = null, string enemy = Quiet, string intent = QuietIntent, string[]? relics = null) =>
        FightProbe.Start(FightProbe.SoloAgainstHero(enemy, intent, 9), deck, health, character: WeCharacter.Id, relics: relics);

    private static string[] Ten(params string[] cards) =>
        [.. cards, .. Enumerable.Repeat("we_huddle", Math.Max(0, 10 - cards.Length))];

    private static int Surplus(RunPlayback play) => Counter(Hero(play), WeKeywords.Surplus);

    private static int Living(RunPlayback play)
    {
        var hero = Hero(play);
        var count = Stacks(hero, WeKeywords.Bats);
        return HealthSegments.Living(hero.Health.Current, hero.Health.Max, count);
    }

    private static void UseTakeWing(RunPlayback play, InteractiveRunSession session)
    {
        play.CombatDriver!.UseAction(new CardDefinitionId(WeKeywords.TakeWingId), null);
        Assert.Null(session.Error);
    }

    [Fact]
    public void He_starts_with_seventy_health_ten_cards_five_bats_and_his_blood()
    {
        var start = WeCharacter.Start;
        Assert.Equal(70, start.MaxHealth);
        Assert.Equal(10, start.Deck.Count);
        Assert.Equal(4, start.Deck.Count(c => c.value == "we_bite"));
        Assert.Equal(4, start.Deck.Count(c => c.value == "we_huddle"));
        Assert.Contains(start.CombatStatuses!, s => s.Status.value == WeKeywords.Bats && s.Stacks == 5);
        Assert.Contains(start.CombatStatuses!, s => s.Status.value == WeKeywords.BatLimit);
        Assert.Equal([WeKeywords.TakeWingId], start.CombatActions!.Select(a => a.value));
        Assert.Equal([WeRelics.ReclaimedBlood], start.StartingRelics);
        Assert.Contains(FightProbe.Game.Characters, c => c.Id == WeCharacter.Id);
    }

    [Fact]
    public void Five_living_bats_draw_five()
    {
        var (play, _, _) = Fight(Ten());
        using var _ = play;
        Assert.Equal(5, Now(play).Hand.Count);
        Assert.Equal(5, Living(play));
    }

    // At 57 HP the front bat holds 1: the 6-damage hit takes that 1, the rest is lost — and next turn he draws 4.
    [Fact]
    public void A_hit_kills_at_most_one_bat_and_the_next_draw_follows_the_bats()
    {
        var (play, session, _) = Fight(Ten(), health: 57, enemy: Biter, intent: BiteIntent);
        using var _ = play;
        EndTurn(play, session);
        Assert.Equal(56, Hero(play).Health.Current);
        Assert.Equal(4, Living(play));
        Assert.Equal(4, Now(play).Hand.Count);
        Assert.Equal(1, Stacks(Hero(play), WeKeywords.Shades));
    }

    // Block first, then the limit: 5 Block against the 6 lets 1 through, which is all the front bat holds anyway.
    [Fact]
    public void Block_counts_before_the_limit()
    {
        var (play, session, _) = Fight(Ten(), health: 60, enemy: Biter, intent: BiteIntent);
        using var _ = play;
        Play(play, session, "we_huddle", Hero(play).Id);
        EndTurn(play, session);
        // 60 HP: the front bat holds 4 (bounds 56/70); 6 − 5 Block = 1 gets through.
        Assert.Equal(59, Hero(play).Health.Current);
    }

    [Fact]
    public void Bite_at_full_health_fills_the_pool()
    {
        var (play, session, enemy) = Fight(Ten("we_bite", "we_bite"));
        using var _ = play;
        var hp = Body(play, enemy).Health.Current;
        Play(play, session, "we_bite", enemy);
        Assert.Equal(hp - 6, Body(play, enemy).Health.Current);
        Assert.Equal(2, Surplus(play));
        Assert.Equal(70, Hero(play).Health.Current);
    }

    [Fact]
    public void Bite_when_hurt_heals_first()
    {
        var (play, session, enemy) = Fight(Ten("we_bite"), health: 69);
        using var _ = play;
        Play(play, session, "we_bite", enemy);
        Assert.Equal(70, Hero(play).Health.Current);
        Assert.Equal(1, Surplus(play));
    }

    [Fact]
    public void Take_wing_spends_ten_surplus_and_no_blow_lands()
    {
        var (play, session, enemy) = Fight(Ten("we_call_back", "we_huddle", "we_call_back"), enemy: Biter, intent: BiteIntent);
        using var _ = play;
        Play(play, session, "we_call_back", Hero(play).Id);
        Play(play, session, "we_call_back", Hero(play).Id);
        Assert.Equal(10, Surplus(play));
        UseTakeWing(play, session);
        Assert.Equal(0, Surplus(play));
        Assert.Equal(1, Stacks(Hero(play), WeKeywords.OnTheWing));
        EndTurn(play, session);
        Assert.Equal(70, Hero(play).Health.Current);
        // Gone at his next turn.
        Assert.Equal(0, Stacks(Hero(play), WeKeywords.OnTheWing));
    }

    [Fact]
    public void His_own_price_passes_the_limit()
    {
        var (play, session, enemy) = Fight(Ten("we_burn_the_tools"), health: 57);
        using var _ = play;
        Play(play, session, "we_burn_the_tools", enemy);
        // 8 HP paid whole, though the front bat held 1.
        Assert.Equal(49, Hero(play).Health.Current);
        Assert.Equal(8, Counter(Hero(play), WeKeywords.LostThisTurn));
    }

    [Fact]
    public void Swarm_out_hits_once_for_each_bat()
    {
        var (play, session, enemy) = Fight(Ten("we_swarm_out"));
        using var _ = play;
        var hp = Body(play, enemy).Health.Current;
        Play(play, session, "we_swarm_out", enemy);
        Assert.Equal(hp - 10, Body(play, enemy).Health.Current);
    }

    [Fact]
    public void Fall_away_kills_the_front_bat_for_a_shade_and_energy()
    {
        var (play, session, _) = Fight(Ten("we_fall_away"), health: 60);
        using var _ = play;
        Play(play, session, "we_huddle", Hero(play).Id);  // below the Energy cap first
        var energy = Hero(play).Resources[StandardCombatIds.EnergyResource].Current;
        Play(play, session, "we_fall_away", Hero(play).Id);
        Assert.Equal(56, Hero(play).Health.Current);
        Assert.Equal(1, Stacks(Hero(play), WeKeywords.Shades));
        Assert.Equal(energy + 1, Hero(play).Resources[StandardCombatIds.EnergyResource].Current);
    }
}
