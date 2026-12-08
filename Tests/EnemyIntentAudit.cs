using System.Text;
using RogueDeck.Core.Combat;
using RogueDeck.Run;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Sandbox.Run;
using RogueDeck.Scenario.Scripting;

namespace BnbContent.Tests;

// THE ENEMY AUDIT (user, 2026-12-08): every encounter of the shipped (tuned) game, fought for 12 rounds by a hero who
// only ends the turn (and, once, by one who plays the opening hand), with every enemy's telegraph and its status chips
// written down turn by turn — what a player sees. Flags an enemy that only blocks two turns in a row.
//
// Off in an ordinary test run: set BNB_AUDIT=1 (and BNB_AUDIT_OUT=<dir>) to write the report.
public class EnemyIntentAudit
{
    private static readonly string? OutDir =
        Environment.GetEnvironmentVariable("BNB_AUDIT") == "1"
            ? Environment.GetEnvironmentVariable("BNB_AUDIT_OUT") ?? Path.GetTempPath()
            : null;

    private const int Rounds = 12;

    // "Iron Storage · 10 block", "Hold the Oath · 5 block to all": nothing but Block for itself or its side.
    internal static bool OnlyBlocks(string label)
    {
        var at = label.IndexOf(" · ", StringComparison.Ordinal);
        if (at < 0)
            return false;
        var parts = label[(at + 3)..].Split(", ", StringSplitOptions.TrimEntries);
        return parts.All(p => System.Text.RegularExpressions.Regex.IsMatch(p, @"^\d+ block( to all)?$"));
    }

    private static string Chips(InteractiveCombat now, CombatantState c)
    {
        var registry = now.State.DefinitionRegistry;
        return string.Join("  ", c.Statuses.Select(s =>
        {
            StatusDefinition? def = null;
            registry?.TryGetStatus(s.DefinitionId, out def);
            var name = def?.DisplayNameKey is { Length: > 0 } n ? n : s.DefinitionId.value;
            var mag = s.Stacks > 0 && (def?.UsesStacks ?? true) ? $" ×{s.Stacks}"
                : s.DurationTurns > 0 && (def?.UsesDuration ?? true) ? $" {s.DurationTurns}t"
                : s.Charges > 0 && (def?.UsesCharges ?? true) ? $" {s.Charges}c" : "";
            return name + mag;
        }));
    }

    private static string Counters(CombatantState c) =>
        string.Join(" ", c.Counters.Where(kv => kv.Value != 0).OrderBy(kv => kv.Key.value, StringComparer.Ordinal)
            .Select(kv => $"{kv.Key.value}={kv.Value}"));

    private static int Block(CombatantState c) =>
        c.DefensivePools.TryGetValue(StandardCombatIds.BlockDefensivePool, out var pool) ? pool.Current : 0;

    private static void Answer(RunPlayback play, InteractiveRunSession session)
    {
        for (var guard = 0; guard < 30 && session.Error is null; guard++)
        {
            var d = play.CombatDriver!;
            if (d.PendingCardChoice is { Count: > 0 } cards)
                d.SupplyCardChoice([.. cards.Take(Math.Max(1, d.PendingCardChoiceCount)).Select(c => c.Id)]);
            else if (d.PendingOptionChoice is { Count: > 0 } options)
                d.SupplyOptionChoice([.. Enumerable.Range(0, Math.Max(1, d.PendingOptionChoiceCount))]);
            else
                return;
        }
    }

    private static readonly List<string> Flags = [];
    private static readonly Dictionary<string, string> Logs = [];

    private static void Fight(StringBuilder report, string encounter, bool plays, bool hard = false)
    {
        report.AppendLine($"== {encounter}{(hard ? " (hero hits hard)" : plays ? " (hero plays its hand)" : "")}");
        RunPlayback? play = null;
        try
        {
            var probe = FightProbe.Authored(encounter, energy: hard ? 6 : null, game: FightProbe.Shipped);
            var deck = hard
                ? Enumerable.Repeat("spiteful_draft+", 10).ToList()
                : Enumerable.Repeat("lt_watch_cut", 5).Concat(Enumerable.Repeat("lt_buckler_up", 5)).ToList();
            (play, var session, _) = FightProbe.Start(probe, deck, 9999, character: "lieutenant", game: FightProbe.Shipped);
            Answer(play, session);
            var last = new Dictionary<string, (int Round, bool Block)>();
            for (var round = 1; round <= Rounds; round++)
            {
                if (play.CombatDriver?.Current is not { } now || now.IsOver)
                {
                    report.AppendLine($"  round {round}: fight over");
                    break;
                }
                foreach (var enemy in now.State.Combatants.Where(c => c.Id != now.HeroId && c.TeamId == StandardCombatIds.EnemyTeam))
                {
                    if (!enemy.IsAlive)
                        continue;
                    var intent = now.UpcomingIntentFor(enemy.Id);
                    var label = intent is null ? "-" : $"[{intent.Kind}] {intent.Label}";
                    var block = intent is not null && OnlyBlocks(intent.Label);
                    report.AppendLine($"  r{round} {enemy.Id.value} hp {enemy.Health.Current} blk {Block(enemy)} | {label}");
                    report.AppendLine($"      chips: {Chips(now, enemy)}");
                    var counters = Counters(enemy);
                    if (counters.Length > 0)
                        report.AppendLine($"      counters: {counters}");
                    if (block && last.TryGetValue(enemy.Id.value, out var prev) && prev.Round == round - 1 && prev.Block)
                    {
                        report.AppendLine("      ?? ONLY BLOCKS TWO TURNS IN A ROW");
                        Flags.Add($"{encounter}{(hard ? " (hard)" : plays ? " (plays)" : "")}: {enemy.Id.value} r{round - 1}-r{round}: {label}");
                    }
                    last[enemy.Id.value] = (round, block);
                }
                var hero = now.State.GetCombatant(now.HeroId);
                var heroChips = Chips(now, hero);
                report.AppendLine($"  r{round} hero hp {hero.Health.Current} blk {Block(hero)}: {heroChips}");
                if (plays || hard)
                    foreach (var card in now.Hand.ToList())
                    {
                        if (play.CombatDriver?.Current is not { } still || !still.IsHeroTurn || still.HeroEnergy <= 0)
                            break;
                        if (still.Hand.All(c => c.Id != card.Id))
                            continue;
                        var target = still.State.Combatants.FirstOrDefault(c => c.Id != still.HeroId && c.IsAlive)?.Id;
                        play.CombatDriver.PlayCard(card.Id, target);
                        Answer(play, session);
                    }
                if (play.CombatDriver?.Current is { IsOver: false })
                {
                    play.CombatDriver.EndTurn();
                    Answer(play, session);
                }
                if (session.Error is { } error)
                {
                    report.AppendLine($"  !! ERROR {error.Split('\n')[0]}");
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            report.AppendLine($"  !! EXCEPTION {ex.GetType().Name}: {ex.Message.Split('\n')[0]}");
        }
        finally
        {
            if (!plays && play?.CombatDriver?.Current is { } done)
                Logs[encounter] = done.RenderLog();
            play?.Dispose();
        }
        report.AppendLine();
    }

    [Fact]
    public void Every_encounter_turn_by_turn()
    {
        if (OutDir is null)
            return;
        Flags.Clear();
        var passive = new StringBuilder();
        var active = new StringBuilder();
        var hard = new StringBuilder();
        foreach (var encounter in FightProbe.Shipped.Encounters.Select(e => e.Id.Value))
        {
            Fight(passive, encounter, plays: false);
            Fight(active, encounter, plays: true);
            Fight(hard, encounter, plays: true, hard: true);
        }
        Directory.CreateDirectory(OutDir);
        File.WriteAllText(Path.Combine(OutDir, "enemies-passive.txt"), passive.ToString());
        File.WriteAllText(Path.Combine(OutDir, "enemies-active.txt"), active.ToString());
        File.WriteAllText(Path.Combine(OutDir, "enemies-hard.txt"), hard.ToString());
        File.WriteAllText(Path.Combine(OutDir, "enemies-FLAGS.txt"), string.Join("\n", Flags));
        File.WriteAllText(Path.Combine(OutDir, "enemies-logs.txt"),
            string.Join("\n", Logs.Select(kv => $"#### {kv.Key}\n{kv.Value}")));
    }
}
