using RogueDeck.Core.Combat;
using RogueDeck.Run;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Tests.LieutenantTests;

namespace BnbContent.Tests;

// The enemy audit (user, 2026-12-08: "enemies should not block two turns in a row without doing anything else", "the
// rules of single enemies are partly unclear and counters for effects are not visible"). EnemyIntentAudit walks every
// encounter turn by turn; what it found is pinned here.
public class EnemyAuditTests
{
    // What the cycle and the round rules make an enemy do in its first rounds (state-free rules only: a rule that
    // reads the fight's state is played out by EnemyIntentAudit).
    private static IEnumerable<string> Opening(EncounterEnemy enemy, int rounds)
    {
        var byRound = (enemy.IntentRules ?? [])
            .Where(r => r.Condition is RoundCondition { Op: ComparisonOperator.Equal })
            .OrderByDescending(r => r.Priority)
            .GroupBy(r => ((RoundCondition)r.Condition).Round)
            .ToDictionary(g => g.Key, g => g.First().Action.value);
        for (var round = 1; round <= rounds; round++)
            yield return byRound.GetValueOrDefault(round, enemy.Actions[(round - 1) % enemy.Actions.Count].value);
    }

    private static bool OnlyBlocks(RunBlueprint game, string actionId) =>
        EnemyIntentAudit.OnlyBlocks(game.EnemyActions.First(a => a.Id == actionId).Intent.Label);

    [Fact]
    public void No_enemy_opens_with_two_turns_of_nothing_but_block()
    {
        var game = FightProbe.Shipped;
        var offenders = new List<string>();
        foreach (var enemy in game.Encounters.SelectMany(e => e.Enemies).DistinctBy(e => e.Id))
        {
            if (enemy.Actions.Count == 0)
                continue;
            var opening = Opening(enemy, 2 * enemy.Actions.Count + 2).ToList();
            for (var i = 1; i < opening.Count; i++)
                if (OnlyBlocks(game, opening[i - 1]) && OnlyBlocks(game, opening[i]))
                    offenders.Add($"{enemy.Id}: rounds {i}-{i + 1} ({opening[i - 1]}, {opening[i]})");
        }
        // (The Priest of the Four Sons guards and then refills — its Refilling refills a broken jar, so it only does
        // nothing but block while all four jars stand. Left to the user, 2026-12-08.)
        Assert.Empty(offenders);
    }

    // The Paperwork grace no longer borrows the next move's Block for round 1: it plays the move without its Paperwork.
    [Theory]
    [InlineData("wax_notary", "drip_hot_wax__early")]
    [InlineData("living_certificate", "paper_cut_clause__early")]
    [InlineData("middle_appellate_step", "higher_filing__early")]
    public void The_paperwork_grace_opens_with_the_move_without_its_paperwork(string enemy, string opener)
    {
        var body = FightProbe.Shipped.Encounters.SelectMany(e => e.Enemies).First(e => e.Id == enemy);
        Assert.EndsWith(opener, Opening(body, 1).Single().Split('@')[0]);
    }

    // A rule that keeps its count in a counter shows it on its badge (Godot reads ShownCounter).
    [Theory]
    [InlineData("queue_advances", "queue_position")]
    [InlineData("stolen_sand_passive", "stolen_sand")]
    [InlineData("the_gatehouse", "gate_pressure")]
    [InlineData("one_remaining_seal", "seal_damage_this_turn")]
    [InlineData("the_warden_of_sealed_volumes", "warden_taken")]
    [InlineData("nothing_crosses_for_free", "frog_bruise")]
    [InlineData("learned_letter", "alphabet_learned_cost")]
    public void A_counted_rule_shows_its_count(string status, string counter) =>
        Assert.Equal(counter, FightProbe.Shipped.Statuses.First(s => s.Id == status).ShownCounter);

    // The appointments' countdown is on show from the first turn, and follows the counter down.
    [Fact]
    public void The_appointments_show_how_long_they_have()
    {
        var (play, session, _) = FightProbe.Start(FightProbe.Authored("city_elite_delay_01", game: FightProbe.Shipped),
            Enumerable.Repeat("lt_buckler_up", 10).ToList(), 999, character: "lieutenant", game: FightProbe.Shipped);
        using var _ = play;
        int Due(string enemy) => Stacks(Now(play).State.Combatants.First(c => c.Id.value == enemy), "due_in");
        Assert.Equal((2, 3, 4), (Due("first_appointment"), Due("second_appointment"), Due("final_appointment")));
        play.CombatDriver!.EndTurn();
        Assert.Null(session.Error);
        Assert.Equal((1, 2, 3), (Due("first_appointment"), Due("second_appointment"), Due("final_appointment")));
    }

    // The telegraph says what the program does: the moves written in code once carried the source sheet's numbers.
    [Theory]
    [InlineData("streamside_oath_fish.current_strike", "Current Strike · 12 dmg")]
    [InlineData("first_line_bearer.bite_out_of_order", "Bite Out of Order · 9 dmg")]
    [InlineData("cairn_of_stray_paths.loose_stone", "Loose Stones · 3 dmg per stone")]
    public void A_telegraph_names_the_damage_its_program_deals(string action, string label) =>
        Assert.Equal(label, FightProbe.Game.EnemyActions.First(a => a.Id == action).Intent.Label);

    // User decisions 2026-12-08: the rear Line-Bearers telegraph that they wait while a Bearer ahead stands, the
    // Priest's Seal strikes as it guards, and the Elsewhere Path's Name the Way does something.
    [Fact]
    public void The_rear_line_bearers_telegraph_that_they_wait()
    {
        var (play, session, _) = FightProbe.Start(
            FightProbe.Authored("green_docket_elite_ant_queen_of_the_proper_line", game: FightProbe.Shipped),
            Enumerable.Repeat("lt_buckler_up", 10).ToList(), 999, character: "lieutenant", game: FightProbe.Shipped);
        using var _ = play;
        string Telegraph(string enemy) =>
            Now(play).UpcomingIntentFor(Now(play).State.Combatants.First(c => c.Id.value == enemy).Id)!.Label;
        Assert.DoesNotContain("Waits", Telegraph("first_line_bearer"));
        Assert.StartsWith("Waits in Line", Telegraph("second_line_bearer"));
        Assert.StartsWith("Waits in Line", Telegraph("third_line_bearer"));

        Now(play).State.Combatants.First(c => c.Id.value == "first_line_bearer").SetLifecycleState(CombatantLifecycleState.Downed);
        Assert.DoesNotContain("Waits", Telegraph("second_line_bearer"));
        Assert.StartsWith("Waits in Line", Telegraph("third_line_bearer"));
        Assert.Null(session.Error);
    }

    [Theory]
    [InlineData("surveyor_of_the_errant_cord.seal", "Seal of the Necropolis · 12 dmg, 18 block")]
    [InlineData("elsewhere_path.name_the_way", "Name the Way · 8 dmg, Doubt +2")]
    public void The_guarding_and_the_empty_moves_now_do_something(string action, string label) =>
        Assert.Equal(label, FightProbe.Game.EnemyActions.First(a => a.Id == action).Intent.Label);
}
