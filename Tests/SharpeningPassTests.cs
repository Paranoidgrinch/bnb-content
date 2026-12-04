using BnbContent.Converter.Cards;
using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Sandbox.Run;

namespace BnbContent.Tests;

// The sharpening pass after the content audit (2026-10-21): each test pins the DIRECTION of one change, so it is
// red against the card or relic as it was before. The Hearth brew, the Iron Astrolabe and the Crown are pinned
// beside their kin (HedgeWitchTests, HeldEnergyTests, ActFourBossRelicTests).
public partial class SharpeningPassTests
{
    private const string Quiet = "ordinance_tablet";
    private const string QuietIntent = "stone_precedent";

    private static CombatantState Hero(RunPlayback play) =>
        play.CombatDriver!.Current!.State.GetCombatant(play.CombatDriver.Current!.HeroId);

    private static CombatantState Enemy(RunPlayback play, CombatantId id) =>
        play.CombatDriver!.Current!.State.GetCombatant(id);

    private static int Block(CombatantState combatant) =>
        combatant.DefensivePools.TryGetValue(StandardCombatIds.BlockDefensivePool, out var pool) ? pool.Current : 0;

    private static void Play(RunPlayback play, InteractiveRunSession session, string cardId, CombatantId target)
    {
        var card = play.CombatDriver!.Current!.Hand.First(c => c.DefinitionId.value == cardId);
        play.CombatDriver.PlayCard(card.Id, target);
        Assert.Null(session.Error);
    }

    private static (RunPlayback Play, InteractiveRunSession Session, CombatantId EnemyId) Fight(
        string[] deck, string? character = null, IReadOnlyList<string>? relics = null) =>
        FightProbe.Start(FightProbe.Solo(Quiet, QuietIntent, energy: 9), deck, character: character, relics: relics);

    private static string Text(string cardId) =>
        FightProbe.Game.Cards.Single(c => c.Id == cardId).DescriptionKey;

    // ── Bureaucrat ─────────────────────────────────────────────────────────────────────────────────────────

    // ── Second round: O2–O10 of SHARPENING_PLAN.md ────────────────────────────────────────────────────────

    private static (RunPlayback Play, InteractiveRunSession Session, CombatantId EnemyId) Against(
        string[] deck, string? character, params (string Status, int Stacks)[] enemyStatuses) =>
        FightProbe.Start(FightProbe.Solo(Quiet, QuietIntent, 9, enemyStatuses), deck, character: character);

    // The general pool's new neutral tools.
    [Fact]
    public void Second_wind_pays_an_energy_and_a_card()
    {
        var (play, session, enemy) = Fight(["sanctioned_charm", "paper_cut", "paper_cut", "paper_cut", "paper_cut", "paper_cut"]);
        Play(play, session, "paper_cut", enemy);                     // the probe's pool may not pass its max
        var energy = play.CombatDriver!.Current!.HeroEnergy;
        var hand = play.CombatDriver.Current.Hand.Count;
        Play(play, session, "sanctioned_charm", enemy);
        Assert.Equal(energy + 1, play.CombatDriver.Current!.HeroEnergy);
        Assert.Equal(hand, play.CombatDriver.Current.Hand.Count);   // played one, drew one
        Assert.Equal("Second Wind", FightProbe.Game.Cards.Single(c => c.Id == "sanctioned_charm").NameKey);
        play.Dispose();
    }

    [Fact]
    public void Blunt_instrument_throws_a_card_away_for_eighteen()
    {
        var (play, session, enemy) = Fight(["blacklisted", "paper_cut", "paper_cut", "paper_cut", "paper_cut"]);
        var before = Enemy(play, enemy).Health.Current;
        Play(play, session, "blacklisted", enemy);
        var offered = Assert.IsAssignableFrom<IReadOnlyList<CardInstance>>(play.CombatDriver!.PendingCardChoice);
        play.CombatDriver.SupplyCardChoice([offered[0].Id]);
        Assert.Null(session.Error);
        Assert.Equal(before - 18, Enemy(play, enemy).Health.Current);
        play.Dispose();
    }

    [Fact]
    public void Fresh_ledger_exhausts_one_card_and_draws_two()
    {
        var (play, session, enemy) = Fight(
            ["crossed_sigil", "paper_cut", "paper_cut", "paper_cut", "paper_cut", "paper_cut", "paper_cut", "paper_cut"]);
        var hand = play.CombatDriver!.Current!.Hand.Count;
        Play(play, session, "crossed_sigil", enemy);
        var offered = play.CombatDriver.PendingCardChoice;
        Assert.NotNull(offered);
        Assert.DoesNotContain(offered!, c => c.DefinitionId.value == "crossed_sigil");
        play.CombatDriver.SupplyCardChoice([offered![0].Id]);
        Assert.Null(session.Error);
        Assert.Equal(hand - 2 + 2, play.CombatDriver.Current!.Hand.Count);
        play.Dispose();
    }

    // The general shop's new relics: a rule with a price.
    [Fact]
    public void Glass_inkwell_sharpens_attacks()
    {
        var (play, session, enemy) = Fight(["paper_cut", "paper_cut", "paper_cut", "paper_cut", "paper_cut"],
            relics: ["copper_receipt_roll"]);
        var before = Enemy(play, enemy).Health.Current;
        Play(play, session, "paper_cut", enemy);
        Assert.True(before - Enemy(play, enemy).Health.Current > 6);
        play.Dispose();
    }

    [Fact]
    public void Iron_thimble_takes_one_off_every_block()
    {
        var (play, session, enemy) = Fight(["cower_behind_a_desk", "paper_cut", "paper_cut", "paper_cut", "paper_cut"],
            relics: ["witchmarket_purse"]);
        Play(play, session, "cower_behind_a_desk", enemy);
        Assert.Equal(4, Block(Hero(play)));
        play.Dispose();
    }

    [Fact]
    public void Stale_loaf_costs_the_first_turn_and_pays_the_next()
    {
        var (play, _, _) = FightProbe.Start(FightProbe.Solo(Quiet, QuietIntent),
            ["paper_cut", "paper_cut", "paper_cut", "paper_cut", "paper_cut", "paper_cut", "paper_cut", "paper_cut",
             "paper_cut", "paper_cut"], relics: ["merchant_punchcard"]);
        Assert.Equal(1, play.CombatDriver!.Current!.HeroEnergy);
        play.CombatDriver.EndTurn();
        Assert.Equal(1, FightProbe.StacksOf(Hero(play), "held_energy"));
        play.Dispose();
    }

    [Fact]
    public void Pawned_wedding_ring_opens_with_strength()
    {
        var (play, _, _) = Fight(["paper_cut", "paper_cut", "paper_cut", "paper_cut", "paper_cut"],
            relics: ["warranty_tag"]);
        Assert.Equal(2, FightProbe.StacksOf(Hero(play), "strength"));
        play.Dispose();
    }

    // ── Rewards ────────────────────────────────────────────────────────────────────────────────────────────

    // General cards take a bounded share of every reward, for every character — the Witch's Act-IV offers were
    // 60 % general before. With the 70-card pool (2026-11-08) the halving rule gives a little under two fifths; the
    // rebuilt Bureaucrat's 12 forms beside his 80 cards (2026-12-04) take his down to about a third.
    [Theory]
    [InlineData(1, 0.33, 0.41)]
    [InlineData(4, 0.33, 0.40)]
    public void General_cards_take_a_bounded_share_of_every_reward(int act, double low, double high)
    {
        var pools = BnbContent.Converter.ConversionPools.Build(act);
        var source = Assert.IsType<RogueDeck.Run.PoolRewardSource>(pools.CardRewardSource());
        var generalIds = pools.GeneralCards.Select(c => "card-" + c.Id).ToHashSet();
        // (The rebuilt Apprentice is measured on his own below: his shelf holds only Commons until step 4.)
        string[] characters = [BnbContent.Converter.ConversionPools.BureaucratId, BnbContent.Converter.Witch.WitchCharacter.Id,
            .. BnbContent.Converter.Archived.WithApprentice(() => new[] { BnbContent.Converter.Apprentice.ApprenticeCharacter.Id })];
        foreach (var who in characters)
        {
            var entries = source.Pool.Entries
                .Where(e => e.Value.Tags?.Contains(BnbContent.Converter.ConversionPools.For(who)) == true).ToList();
            var share = entries.Where(e => generalIds.Contains(e.Value.Id)).Sum(e => (double)e.Weight)
                / entries.Sum(e => (double)e.Weight);
            Assert.InRange(share, low, high);
        }
    }

    // ── Relics ─────────────────────────────────────────────────────────────────────────────────────────────

    // The Brass Service Bell rings every second turn (was every third), so the boss relic stays above the Iron
    // Astrolabe, which now pays every second turn too.
    [Fact]
    public void The_bell_rings_on_the_second_turn()
    {
        var (play, _, _) = Fight(
            ["paper_cut", "paper_cut", "paper_cut", "paper_cut", "paper_cut", "paper_cut", "paper_cut", "paper_cut",
             "paper_cut", "paper_cut"], relics: ["brass_service_bell"]);
        Assert.Equal(0, FightProbe.StacksOf(Hero(play), "held_energy"));
        play.CombatDriver!.EndTurn();
        Assert.Equal(1, FightProbe.StacksOf(Hero(play), "held_energy"));
        play.Dispose();
    }

    // The mimic's tooth says what it gives.
    [Fact]
    public void Each_tooth_names_its_block()
    {
        var teeth = BnbContent.Converter.Relics.FinalRelics.All()
            .Where(r => r.Id.StartsWith("tooth_from_the_false_lid_", StringComparison.Ordinal)).ToList();
        Assert.Equal(4, teeth.Count);
        Assert.All(teeth, t => Assert.Contains(" Block", t.Text));
    }
}
