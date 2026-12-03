using BnbContent.Converter;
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

    private static (RunPlayback Play, InteractiveRunSession Session, CombatantId Enemy) WithRelics(
        string[] deck, string[] relics, string enemy = Quiet, string intent = QuietIntent) =>
        FightProbe.Start(FightProbe.SoloAgainstHero(enemy, intent, 9), deck, character: ZlCharacter.Id, relics: relics);

    private static int Sweepings(RunPlayback play, CombatantId enemy) =>
        FightProbe.StacksOf(Body(play, enemy), ZlKeywords.Sweepings);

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

    // ── the full pool (design v0.4) ───────────────────────────────────────────────────────────────────────

    // Fresh Bristles bends both halves of a split: the Old Broom (3) splits into 2 + 2 and 1 + 2.
    [Fact]
    public void Fresh_bristles_and_the_hatchet()
    {
        var (play, session, enemy) = Fight(Five("zl_fresh_bristles", "zl_the_hatchet"));
        using var _ = play;
        Play(play, session, "zl_fresh_bristles", enemy);
        Play(play, session, "zl_the_hatchet", enemy);
        Assert.Equal([4, 3], Line(play).Figures.Select(f => f.Momentum));
    }

    // Dustpan and Brush hears every strike, a card's and a sweep's.
    [Fact]
    public void Dustpan_and_brush_piles_sweepings_on_every_strike()
    {
        var (play, session, enemy) = Fight(Five("zl_dustpan_and_brush", "zl_beat_the_rug"));
        using var _ = play;
        Play(play, session, "zl_dustpan_and_brush", enemy);
        Play(play, session, "zl_beat_the_rug", enemy);
        Assert.Equal(2, Sweepings(play, enemy));
        EndTurn(play, session);
        Assert.Equal(3, Sweepings(play, enemy));
    }

    [Fact]
    public void Splash_back_douses_an_enemy_that_means_to_attack()
    {
        var (play, session, enemy) = Fight(Five("zl_splash_back"), Twice, TwiceIntent);
        using var _ = play;
        Play(play, session, "zl_splash_back", enemy);
        Assert.Equal(1, FightProbe.StacksOf(Body(play, enemy), ZlKeywords.Doused));
        Assert.Equal(6 + 3, Block(Hero(play)));
    }

    // The Spirits I Called spends all three Energy: every broom strikes three times.
    [Fact]
    public void The_spirits_i_called_spend_every_energy()
    {
        var (play, session, enemy) = Fight(Five("zl_the_spirits_i_called"));
        using var _ = play;
        var hp = Body(play, enemy).Health.Current;
        var energy = Now(play).HeroEnergy;
        Play(play, session, "zl_the_spirits_i_called", enemy);
        Assert.Equal(hp - 3 * energy, Body(play, enemy).Health.Current);
        Assert.Equal(0, Now(play).HeroEnergy);
    }

    [Fact]
    public void Under_the_rug_doubles_the_pile()
    {
        var (play, session, enemy) = Fight(Five("zl_cobwebs", "zl_under_the_rug"));
        using var _ = play;
        Play(play, session, "zl_cobwebs", enemy);
        Play(play, session, "zl_under_the_rug", enemy);
        Assert.Equal(6, Sweepings(play, enemy));
    }

    // Dry Socks heals what the Overflow took, after it took it.
    [Fact]
    public void Dry_socks_heal_after_the_overflow()
    {
        var (play, session, enemy) = Fight(Five("zl_dry_socks", "zl_brimming_over"));
        using var _ = play;
        Play(play, session, "zl_dry_socks", enemy);
        Play(play, session, "zl_brimming_over", enemy);
        Assert.Equal(ZlCharacter.MaxHp - 10 + 4, Hero(play).Health.Current);
        Assert.Equal(1, Line(play).Overflows);
    }

    // Iron-Bound Pail: two hits of 5 against a bucket of 8. The second breaks it, and the rest of that hit stops.
    [Fact]
    public void The_iron_bound_pail_stops_the_hit_that_breaks_a_bucket()
    {
        var (play, session, enemy) = WithRelics(Five(), [ZlRelics.IronBoundPail], Twice, TwiceIntent);
        using var _ = play;
        Play(play, session, "zl_hold_the_pail", enemy);
        EndTurn(play, session);
        Assert.Equal(ZlCharacter.MaxHp, Hero(play).Health.Current);
    }

    [Fact]
    public void Wash_copper_starts_the_fight_with_three_brooms_and_five_puddles()
    {
        var (play, _, _) = WithRelics(Five(), [ZlRelics.WashCopper]);
        using var __ = play;
        Assert.Equal(3, Line(play).Count);
        Assert.Equal(5, Line(play).Puddles);
    }

    // Floor Cloth: an Overflow on his turn pays a held Energy and two more cards next turn.
    [Fact]
    public void Floor_cloth_pays_after_the_overflow()
    {
        var (play, session, enemy) = WithRelics(Five("zl_brimming_over"), [ZlRelics.FloorCloth]);
        using var _ = play;
        Play(play, session, "zl_brimming_over", enemy);
        Assert.Equal(1, FightProbe.StacksOf(Hero(play), HeldEnergy.Id));
        Assert.Equal(2, FightProbe.StacksOf(Hero(play), ZlRelics.FloorClothDraw));
    }

    // Well Struck! asks the front broom's Momentum after the first strike.
    [Fact]
    public void Well_struck_strikes_twice_more_with_a_heavy_broom()
    {
        var (play, session, enemy) = Fight(Five("zl_elbow_grease", "zl_elbow_grease", "zl_many_hands", "zl_well_struck"));
        using var _ = play;
        Play(play, session, "zl_elbow_grease", enemy);
        Play(play, session, "zl_elbow_grease", enemy);
        Play(play, session, "zl_many_hands", enemy);
        var hp = Body(play, enemy).Health.Current;
        Play(play, session, "zl_well_struck", enemy);
        Assert.Equal(hp - 3 * 10, Body(play, enemy).Health.Current);
    }

    // A rite played twice works twice (audit 2026-12-03): two Marching in Step make two strike rounds per animate.
    [Fact]
    public void Marching_in_step_played_twice_strikes_twice_per_animate()
    {
        var (play, session, enemy) = Fight(Five("zl_marching_in_step", "zl_marching_in_step", "zl_walle_walle"));
        using var _ = play;
        Play(play, session, "zl_marching_in_step", enemy);
        Play(play, session, "zl_marching_in_step", enemy);
        var hp = Body(play, enemy).Health.Current;
        Play(play, session, "zl_walle_walle", enemy);
        Assert.Equal(hp - 2 * (3 + 2), Body(play, enemy).Health.Current);
    }

    // Two Wetter and Wetter: three Puddles added hit for 3, twice.
    [Fact]
    public void Wetter_and_wetter_played_twice_hits_twice()
    {
        var (play, session, enemy) = Fight(Five("zl_wetter_and_wetter", "zl_wetter_and_wetter", "zl_fill_the_basin"));
        using var _ = play;
        Play(play, session, "zl_wetter_and_wetter", enemy);
        Play(play, session, "zl_wetter_and_wetter", enemy);
        var hp = Body(play, enemy).Health.Current;
        Play(play, session, "zl_fill_the_basin", enemy);
        Assert.Equal(hp - 2 * 3, Body(play, enemy).Health.Current);
    }

    // Rag Bag animates a broom when Out the Door sweeps an enemy out; Marching in Step makes every broom strike. Those
    // strikes go to the enemy still standing, not to the body that is already at 0 (audit 2026-12-03).
    [Fact]
    public void A_broom_animated_by_a_sweep_out_strikes_the_next_enemy()
    {
        var (play, session, _) = FightProbe.Start(
            FightProbe.Roster("rag_bag", 9, (Quiet, QuietIntent, 8), ("embossed_seal", "heavy_impression", 300)),
            Five("zl_marching_in_step", "zl_cobwebs+", "zl_out_the_door"), character: ZlCharacter.Id, relics: [ZlRelics.RagBag]);
        using var _ = play;
        var enemies = Now(play).State.Combatants.Where(c => c.Id != Now(play).HeroId).Select(c => c.Id).ToList();
        Play(play, session, "zl_marching_in_step", enemies[0]);
        Play(play, session, "zl_cobwebs+", enemies[0]);
        Play(play, session, "zl_out_the_door", enemies[0]);
        Assert.False(Body(play, enemies[0]).IsAlive);
        Assert.Equal(2, Line(play).Count);
        Assert.Equal(300 - (3 + 2), Body(play, enemies[1]).Health.Current);
    }
}
