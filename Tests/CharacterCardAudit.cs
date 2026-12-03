using System.Text;
using BnbContent.Converter.Witch;
using BnbContent.Converter.Zauberlehrling;
using RogueDeck.Core.Combat;
using RogueDeck.Run;
using RogueDeck.Scenario.Authoring;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Sandbox.Run;
using RogueDeck.Scenario.Scripting;

namespace BnbContent.Tests;

// THE CARD AND RELIC AUDIT of the two rebuilt characters (user, 2026-12-03): every card of the Sorcerer's Apprentice
// and of the Hedge Witch, base and upgraded, and every Brew, Hidden Recipe and relic, played in probe fights under
// several setups. What each play changed — health, Block, Energy, statuses, the piles, the pot, the line of brooms —
// and the combat log it raised are written to a report a human reads against the card's text.
//
// Off in an ordinary test run: set BNB_AUDIT=1 (and BNB_AUDIT_OUT=<dir>) to write the reports.
public class CharacterCardAudit
{
    private static readonly string? OutDir =
        Environment.GetEnvironmentVariable("BNB_AUDIT") == "1"
            ? Environment.GetEnvironmentVariable("BNB_AUDIT_OUT") ?? Path.GetTempPath()
            : null;

    private const string Quiet = "ordinance_tablet";
    private const string QuietIntent = "stone_precedent";
    private const string Biter = "embossed_seal";
    private const string BiteIntent = "heavy_impression";

    // ── fights ────────────────────────────────────────────────────────────────────────────────────────────

    private sealed record Member(string Enemy, string Intent, int Hp, (string Status, int Stacks)[] Statuses);

    private static EncounterDefinition Probe(int energy, params Member[] members) => Probe(energy, [], members);

    private static EncounterDefinition Probe(int energy, (string Status, int Stacks)[] hero, params Member[] members)
    {
        var solos = members.Select(m => FightProbe.Solo(m.Enemy, m.Intent, energy, m.Statuses)).ToList();
        var bodies = solos.Select((s, i) => s.Enemies[0] with
        {
            MaxHealth = members[i].Hp,
            Id = members.Take(i).Any(m => m.Enemy == members[i].Enemy) ? $"{members[i].Enemy}_{i}" : members[i].Enemy,
        }).ToList();
        var first = solos[0];
        return new EncounterDefinition(new EncounterId("probe.audit"), bodies, first.HeroResources,
            [.. first.HeroStartingStatuses ?? [], .. hero.Select(h => new StartingStatusSpec(new StatusDefinitionId(h.Status), h.Stacks))], first.HeroDisplayName, first.CardsDrawnPerTurn,
            [.. solos.SelectMany(s => s.TriggeredEffects ?? []).Distinct()]);
    }

    private sealed class Run(RunPlayback play, InteractiveRunSession session, StringBuilder report) : IDisposable
    {
        public RunPlayback Play { get; } = play;
        public InteractiveRunSession Session { get; } = session;
        public InteractiveCombat? Now => Play.CombatDriver?.Current;

        public void Dispose() => Play.Dispose();

        public CombatantId? Enemy => Now?.State.Combatants
            .FirstOrDefault(c => c.Id != Now.HeroId && c.IsAlive && c.TeamId == StandardCombatIds.EnemyTeam)?.Id;

        // Answers every prompt with its first offer (a pot choice prefers a non-Morsel card).
        public void Answer()
        {
            for (var guard = 0; guard < 20 && Session.Error is null; guard++)
            {
                var driver = Play.CombatDriver!;
                if (driver.PendingCardChoice is { Count: > 0 } cards)
                {
                    var take = Math.Max(1, driver.PendingCardChoiceCount);
                    driver.SupplyCardChoice([.. cards.Take(take).Select(c => c.Id)]);
                }
                else if (driver.PendingOptionChoice is { Count: > 0 } options)
                    driver.SupplyOptionChoice([.. Enumerable.Range(0, Math.Max(1, driver.PendingOptionChoiceCount))]);
                else
                    return;
            }
        }

        public bool PlayCard(string id, bool quiet = false)
        {
            if (Now is not { } now || now.Hand.FirstOrDefault(c => c.DefinitionId.value == id) is not { } card)
            {
                if (!quiet)
                    report.AppendLine($"    !! {id} not in hand ({string.Join(",", Now?.Hand.Select(c => c.DefinitionId.value) ?? [])})");
                return false;
            }
            var energy = now.HeroEnergy;
            Play.CombatDriver!.PlayCard(card.Id, Enemy);
            Answer();
            if (Session.Error is { } error)
                report.AppendLine($"    !! ERROR playing {id}: {error}");
            else if (Now is { } after && after.Hand.Any(c => c.Id == card.Id) && after.HeroEnergy == energy)
                report.AppendLine($"    !! {id} was not played (still in hand)");
            return true;
        }

        public void PlayAt(string id, int enemy)
        {
            var target = Now?.State.Combatants.Where(c => c.Id != Now.HeroId).ElementAtOrDefault(enemy)?.Id;
            if (Now is not { } now || now.Hand.FirstOrDefault(c => c.DefinitionId.value == id) is not { } card)
            {
                report.AppendLine($"    !! {id} not in hand ({string.Join(",", Now?.Hand.Select(c => c.DefinitionId.value) ?? [])})");
                return;
            }
            Play.CombatDriver!.PlayCard(card.Id, target);
            Answer();
            if (Session.Error is { } error)
                report.AppendLine($"    !! ERROR playing {id}: {error}");
        }

        public void Cook(string id)
        {
            if (Now is not { } now || now.Hand.FirstOrDefault(c => c.DefinitionId.value == id) is not { } card)
            {
                report.AppendLine($"    !! cannot cook {id}: not in hand");
                return;
            }
            var driver = Play.CombatDriver!;
            driver.UseAction(new CardDefinitionId(WitchActions.AddIngredient), null);
            if (driver.PendingCardChoice is { } offered && offered.FirstOrDefault(c => c.Id == card.Id) is { } pick)
                driver.SupplyCardChoice([pick.Id]);
            Answer();
            if (Session.Error is { } error)
                report.AppendLine($"    !! ERROR cooking {id}: {error}");
        }

        public void EndTurn()
        {
            Play.CombatDriver!.EndTurn();
            Answer();
            if (Session.Error is { } error)
                report.AppendLine($"    !! ERROR ending the turn: {error}");
        }

        // The log lines written since the mark (the rendered log's header changes, so lines are compared, not text).
        public string LogSinceMark()
        {
            if (Now is not { } now)
                return "";
            var all = Lines(now.RenderLog());
            var fresh = all.Skip(_seen).ToList();
            _seen = all.Count;
            return string.Join("\n", fresh);
        }

        private int _seen;

        private static List<string> Lines(string log) =>
            [.. log.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0 && !l.StartsWith('═')
                && !l.Contains("Scenario playtest log") && !l.StartsWith("Result:") && !l.Contains("No problems detected")
                && !l.StartsWith("──") && !l.StartsWith("Problems") && !l.StartsWith("!"))];

        public void Mark() => _seen = Now is { } now ? Lines(now.RenderLog()).Count : 0;
    }

    private static Run Start(StringBuilder report, string character, string[] deck, string[] relics, int health,
        params Member[] members)
    {
        var (play, session, _) = FightProbe.Start(Probe(9, members), deck, health, character: character, relics: relics);
        var run = new Run(play, session, report);
        run.Answer();
        return run;
    }

    // ── what a fight looks like, and what changed ─────────────────────────────────────────────────────────

    private static int BlockOf(CombatantState c) =>
        c.DefensivePools.TryGetValue(StandardCombatIds.BlockDefensivePool, out var pool) ? pool.Current : 0;

    private static string StatusesOf(CombatantState c) =>
        string.Join(" ", c.Statuses
            .Where(s => s.DefinitionId.value is not ("hedge_witch_cauldron" or "hedge_witch_habits" or "zl_brooms" or "the_applicant"))
            .GroupBy(s => s.DefinitionId.value).OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => $"{g.Key}:{g.Sum(s => s.Stacks)}"));

    private static Dictionary<string, string> Snap(Run run)
    {
        var s = new Dictionary<string, string>(StringComparer.Ordinal);
        if (run.Now is not { } now)
        {
            s["fight"] = "over";
            return s;
        }
        var hero = now.State.GetCombatant(now.HeroId);
        s["hero"] = $"hp {hero.Health.Current} block {BlockOf(hero)} energy {now.HeroEnergy}";
        s["hero statuses"] = StatusesOf(hero);
        var zones = now.State.GetCardZones(now.HeroId);
        string Pile(CardZone zone) => string.Join(",", zones.AllCards.Where(c => c.Zone == zone).Select(c => c.DefinitionId.value));
        s["hand"] = Pile(CardZone.Hand);
        s["draw"] = $"{zones.AllCards.Count(c => c.Zone == CardZone.DrawPile)} cards";
        s["discard"] = Pile(CardZone.DiscardPile);
        s["exhaust"] = Pile(CardZone.ExhaustPile);
        s["pot"] = Pile(CardZone.SetAsidePile);
        foreach (var enemy in now.State.Combatants.Where(c => c.Id != now.HeroId))
        {
            s[$"enemy {enemy.Id.value}"] = $"hp {enemy.Health.Current}{(enemy.IsAlive ? "" : " DEAD")} block {BlockOf(enemy)}";
            s[$"enemy {enemy.Id.value} statuses"] = StatusesOf(enemy);
        }
        if (now.State.GetBroomLine(now.HeroId) is { } line)
        {
            s["brooms"] = string.Join(" ", line.Figures.Select(f =>
                (f.IsOld ? "O" : "") + (f.IsBucket ? $"B{f.Momentum}/w{f.Water}" : $"M{f.Momentum}")
                + (f.Restless ? "r" : "") + (f.Soaked ? "s" : "")));
            s["puddles"] = $"{line.Puddles} (overflows {line.Overflows}, lost {line.BroomsLost})";
        }
        return s;
    }

    private static readonly string[] Piles = ["hand", "discard", "exhaust", "pot"];

    private static void Diff(StringBuilder report, string label, Dictionary<string, string> before, Dictionary<string, string> after,
        bool piles = true)
    {
        var lines = new List<string>();
        foreach (var k in after.Keys.Union(before.Keys))
        {
            var (b, a) = (before.GetValueOrDefault(k) ?? "-", after.GetValueOrDefault(k) ?? "-");
            if (a == b || (!piles && (Piles.Contains(k) || k == "draw")))
                continue;
            if (Piles.Contains(k))
            {
                var bs = b.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                var as_ = a.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                var gone = bs.ToList();
                foreach (var x in as_)
                    gone.Remove(x);
                var come = as_.ToList();
                foreach (var x in bs)
                    come.Remove(x);
                if (gone.Count + come.Count > 0)
                    lines.Add($"      {k}: {string.Join(" ", gone.Select(x => "-" + x).Concat(come.Select(x => "+" + x)))}");
                continue;
            }
            lines.Add($"      {k}: [{b}] → [{a}]");
        }
        report.AppendLine($"    {label}:{(lines.Count == 0 ? " (nothing changed)" : "")}");
        foreach (var line in lines)
            report.AppendLine(line);
    }

    private static void Log(StringBuilder report, string log, int max = 30, string? from = null)
    {
        var lines = log.Split('\n').Select(l => l.Trim())
            .Where(l => l.Length > 0 && !l.StartsWith('═') && !l.Contains("Scenario playtest log") && !l.StartsWith("Result:")
                && !l.Contains("No problems detected") && !l.StartsWith("── Round"))
            .ToList();
        if (from is not null && lines.FindLastIndex(l => l.Contains($"plays '{from}'")) is var at and >= 0)
            lines = lines.Skip(at + 1).ToList();
        foreach (var line in lines.Take(max))
            report.AppendLine($"      | {line}");
        if (lines.Count > max)
            report.AppendLine($"      | … {lines.Count - max} more lines");
    }

    // One card in one setup: the setup's moves, then the card, then the turn's end.
    private static void PlayInSetup(StringBuilder report, string label, Func<Run> start, Action<Run> prepare, string card)
    {
        report.AppendLine($"  [{label}]");
        try
        {
            using var run = start();
            prepare(run);
            run.Mark();
            var before = Snap(run);
            if (!run.PlayCard(card))
                return;
            var afterPlay = Snap(run);
            Diff(report, "play", before, afterPlay);
            Log(report, run.LogSinceMark(), 24, card);
            if (run.Now is null)
                return;
            run.EndTurn();
            Diff(report, "end turn → next turn", afterPlay, Snap(run), piles: false);
            Log(report, run.LogSinceMark(), 12, null);
        }
        catch (Exception ex)
        {
            report.AppendLine($"    !! EXCEPTION {ex.GetType().Name}: {ex.Message.Split('\n')[0]}");
        }
    }

    private static string Text(string id) =>
        FightProbe.Game.Cards.FirstOrDefault(c => c.Id == id)?.DescriptionKey?.Replace('\n', ' ') ?? "(no such card)";

    private static string Name(string id) => FightProbe.Game.Cards.FirstOrDefault(c => c.Id == id)?.NameKey ?? id;

    private static void Write(string file, StringBuilder report)
    {
        Directory.CreateDirectory(OutDir!);
        File.WriteAllText(Path.Combine(OutDir!, file), report.ToString());
    }

    // ── the Apprentice ────────────────────────────────────────────────────────────────────────────────────

    private static readonly Member ApTarget = new(Quiet, QuietIntent, 400, []);

    [Fact]
    public void Apprentice_cards()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        var cards = ZlCards.All().Select(c => c.Id).ToList();
        foreach (var id in cards)
        {
            report.AppendLine($"== {id} · {Name(id)} — {Text(id)}");
            string[] Hand(params string[] more) => [id, .. more, .. Enumerable.Repeat("zl_hold_the_pail", Math.Max(0, 4 - more.Length))];
            PlayInSetup(report, "fresh, one broom",
                () => Start(report, ZlCharacter.Id, Hand(), [], 72, ApTarget), _ => { }, id);
            PlayInSetup(report, "Wash Copper (3 brooms, 5 puddles), Old Broom a bucket",
                () => Start(report, ZlCharacter.Id, Hand(), [ZlRelics.WashCopper], 72, ApTarget),
                run => run.PlayCard("zl_hold_the_pail"), id);
            PlayInSetup(report, "two enemies, Wash Copper, one bucket",
                () => Start(report, ZlCharacter.Id, Hand(), [ZlRelics.WashCopper], 72,
                    new Member(Quiet, QuietIntent, 300, []), new Member(Biter, BiteIntent, 300, [])),
                run => run.PlayCard("zl_hold_the_pail"), id);
            report.AppendLine();
        }
        Write("apprentice-cards.txt", report);
    }

    // ── the Witch ─────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Witch_cards()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        var cards = WitchCards.All().Where(c => !c.Id.StartsWith("brew_", StringComparison.Ordinal)
            && !c.Id.StartsWith("recipe_", StringComparison.Ordinal) && !c.Id.StartsWith("morsel_", StringComparison.Ordinal))
            .Select(c => c.Id).ToList();
        foreach (var id in cards)
        {
            report.AppendLine($"== {id} · {Name(id)} — {Text(id)}");
            WitchSetups(report, id);
            report.AppendLine();
        }
        Write("witch-cards.txt", report);
    }

    private static void WitchSetups(StringBuilder report, string id)
    {
        PlayInSetup(report, "fresh, empty pot",
            () => Start(report, WitchCharacter.Id, [id, "adders_nip", "pot_lid", "crooked_finger", "black_cat"], [], 70,
                new Member(Quiet, QuietIntent, 400, [])), _ => { }, id);
        // Stock Bone's Morsel + two cooked = a boil (a Brew in hand); one more cooked = a pot of one; Junk in hand.
        PlayInSetup(report, "enemy Hexed 6 / Misfortune 40 / Ripe 2; after a boil (Brew in hand), pot of one, Junk in hand",
            () => Start(report, WitchCharacter.Id, [id, "adders_nip", "crooked_finger", "pot_lid", "red_tape"],
                [WitchRelics.StockBone], 70,
                new Member(Quiet, QuietIntent, 400, [(WitchKeywords.Hexed, 6), (WitchKeywords.Misfortune, 40), (WitchKeywords.Ripe, 2)])),
            run => { run.Cook("adders_nip"); run.Cook("crooked_finger"); run.Cook("pot_lid"); }, id);
        // Two enemies, one of them biting, both Hexed and Jinx-free; pot of two; she has been hit (turn 2).
        PlayInSetup(report, "two enemies (one bites) Hexed 4, turn 2 after a bite, pot of two",
            () => Start(report, WitchCharacter.Id, [id, "adders_nip", "crooked_finger", "pot_lid", "black_cat"], [], 70,
                new Member(Biter, BiteIntent, 300, [(WitchKeywords.Hexed, 4)]), new Member(Quiet, QuietIntent, 300, [(WitchKeywords.Hexed, 4)])),
            run =>
            {
                run.EndTurn();
                if (id != "adders_nip")
                    run.Cook("adders_nip");
                if (id != "pot_lid")
                    run.Cook("pot_lid");
            }, id);
    }

    [Fact]
    public void Witch_brews()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        var brews = WitchBrews.FamilyBrews().Concat(WitchBrews.HiddenRecipes()).Select(c => c.Id).ToList();
        foreach (var id in brews)
        {
            report.AppendLine($"== {id} · {Name(id)} — {Text(id)}");
            PlayInSetup(report, "two enemies Hexed 3 Misfortune 30, hurt (turn 2), Brew in a deck of five",
                () => Start(report, WitchCharacter.Id, [id, "brew_fang_fang_fang", "adders_nip", "pot_lid", "nettle_tea"], [], 70,
                    new Member(Biter, BiteIntent, 300, [(WitchKeywords.Hexed, 3), (WitchKeywords.Misfortune, 30)]),
                    new Member(Quiet, QuietIntent, 300, [(WitchKeywords.Hexed, 3), (WitchKeywords.Misfortune, 30)])),
                run => run.EndTurn(), id);
            report.AppendLine();
        }
        Write("witch-brews.txt", report);
    }

    // ── combinations: a script of moves, what each changed ────────────────────────────────────────────────

    private sealed record Scenario(string Title, string[] Deck, string[] Relics, Member[] Enemies, string[] Steps,
        (string Status, int Stacks)[]? Hero = null, int Health = 70);

    // Steps: "cook:<id>", "play:<id>" (at the first living enemy) or "play:<id>@<n>" (at enemy n), "end",
    // "pick:<id>" (answer the next card prompt with that card), "opt:<n>".
    private static void RunScenario(StringBuilder report, string character, Scenario sc)
    {
        report.AppendLine($"== {sc.Title}");
        report.AppendLine($"   deck [{string.Join(",", sc.Deck)}] relics [{string.Join(",", sc.Relics)}]");
        try
        {
            var (play, session, _) = FightProbe.Start(Probe(9, sc.Hero ?? [], sc.Enemies), sc.Deck, sc.Health,
                character: character, relics: sc.Relics);
            using var run = new Run(play, session, report);
            run.Answer();
            report.AppendLine($"   start: {string.Join(" | ", Snap(run).Select(kv => $"{kv.Key}: {kv.Value}"))}");
            run.Mark();
            foreach (var step in sc.Steps)
            {
                if (run.Now is null)
                {
                    report.AppendLine("   (the fight is over)");
                    break;
                }
                var before = Snap(run);
                var (verb, arg) = step.Contains(':') ? (step[..step.IndexOf(':')], step[(step.IndexOf(':') + 1)..]) : (step, "");
                switch (verb)
                {
                    case "cook":
                        run.Cook(arg);
                        break;
                    case "play":
                        var at = arg.Split('@');
                        if (at.Length == 2)
                            run.PlayAt(at[0], int.Parse(at[1]));
                        else
                            run.PlayCard(arg);
                        break;
                    case "end":
                        run.EndTurn();
                        break;
                }
                Diff(report, $"  {step}", before, Snap(run), piles: true);
                Log(report, run.LogSinceMark(), 40, null);
            }
        }
        catch (Exception ex)
        {
            report.AppendLine($"    !! EXCEPTION {ex.GetType().Name}: {ex.Message.Split('\n')[0]}");
        }
        report.AppendLine();
    }

    private static Member Tablet(int hp = 300, params (string, int)[] statuses) => new(Quiet, QuietIntent, hp, statuses);
    private static Member Seal(int hp = 300, params (string, int)[] statuses) => new(Biter, BiteIntent, hp, statuses);
    private static string[] Deck(params string[] cards) => [.. cards, .. Enumerable.Repeat("pot_lid", Math.Max(0, 5 - cards.Length))];

    [Fact]
    public void Witch_combinations()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        const string W = "hedge_witch";
        var H = WitchKeywords.Hexed;
        var M = WitchKeywords.Misfortune;
        Scenario[] all =
        [
            new("Waste Not with a draw pile (top card into the pot)", ["waste_not", "adders_nip", "crooked_finger", "black_cat", "nettle_tea", "two_teeth", "two_teeth", "two_teeth"], [], [Tablet()], ["play:waste_not"]),
            new("Waste Not+ with a draw pile", ["waste_not+", "adders_nip", "crooked_finger", "black_cat", "nettle_tea", "two_teeth", "two_teeth", "two_teeth"], [], [Tablet()], ["play:waste_not+"]),
            new("Feed a Cold with a draw pile, hurt", ["feed_a_cold", "adders_nip", "crooked_finger", "black_cat", "nettle_tea", "two_teeth", "two_teeth", "two_teeth"], [], [Seal()], ["end", "play:feed_a_cold"]),
            new("Knotted Cord cooked: fills two places, one more card boils", Deck("knotted_cord", "adders_nip"), [], [Tablet()], ["cook:knotted_cord", "cook:adders_nip"]),
            new("Knotted Cord cooked into a pot of two: does the double fit?", Deck("knotted_cord", "adders_nip", "black_cat"), [], [Tablet()], ["cook:adders_nip", "cook:black_cat", "cook:knotted_cord"]),
            new("Bite the Hand vs a buffed enemy (Strength 2)", Deck("bite_the_hand"), [], [Tablet(300, ("strength", 2))], ["play:bite_the_hand"]),
            new("Take Down a Peg vs an enemy with Block", Deck("take_down_a_peg"), [], [Tablet()], ["end", "play:take_down_a_peg"]),
            new("Horn Spoon cooked into a boil: 3 Ward Wax", Deck("horn_spoon", "adders_nip", "crooked_finger"), [], [Tablet()], ["cook:horn_spoon", "cook:adders_nip", "cook:crooked_finger"]),
            new("Horn Spoon+ cooked into a boil: 5 Ward Wax", Deck("horn_spoon+", "adders_nip", "crooked_finger"), [], [Tablet()], ["cook:horn_spoon+", "cook:adders_nip", "cook:crooked_finger"]),
            new("Thrice Named then a boil: the burst happens twice, then once", Deck("thrice_spoken_name", "adders_nip", "crooked_finger", "black_cat", "two_teeth"), [], [Tablet()], ["play:thrice_spoken_name", "cook:adders_nip", "cook:crooked_finger", "cook:black_cat", "end", "cook:two_teeth", "cook:adders_nip", "cook:black_cat"]),
            new("Speak Ill of the Dead: kill it, its Hexed goes to a random enemy", Deck("dead_mans_hex", "adders_nip", "adders_nip"), [], [Tablet(8), Tablet(300)], ["play:dead_mans_hex@0", "play:adders_nip@0", "play:adders_nip@0"]),
            new("Last-Breath Hex: kill it, ALL enemies gain its Hexed", Deck("last_breath_hex", "adders_nip", "adders_nip"), [], [Tablet(8), Tablet(300), Seal(300)], ["play:last_breath_hex@0", "play:adders_nip@0", "play:adders_nip@0"]),
            new("Into the Pot With You kills: Pluck 3 times, the pot boils", Deck("into_the_pot_with_you"), [], [Tablet(8), Tablet(300)], ["play:into_the_pot_with_you@0"]),
            new("Into the Pot With You+ does not kill: no Pluck", Deck("into_the_pot_with_you+"), [], [Tablet(300)], ["play:into_the_pot_with_you+"]),
            new("Tell the Bees, hurt, then a kill", Deck("tell_the_bees", "adders_nip", "adders_nip", "two_teeth", "nettle_tea"), [], [Seal(6), Tablet(300)], ["end", "play:tell_the_bees", "play:adders_nip@0"]),
            new("Tell the Bees+, hurt, then a kill", Deck("tell_the_bees+", "adders_nip", "adders_nip", "two_teeth", "nettle_tea"), [], [Seal(6), Tablet(300)], ["end", "play:tell_the_bees+", "play:adders_nip@0"]),
            new("Nail in the Doorpost + Crooked Finger + Muttered Name on two enemies", Deck("nail_in_the_doorpost", "crooked_finger", "muttered_name"), [], [Tablet(), Tablet()], ["play:nail_in_the_doorpost", "play:crooked_finger@0", "play:muttered_name"]),
            new("Nail in the Doorpost alone (no other enemy)", Deck("nail_in_the_doorpost", "crooked_finger"), [], [Tablet()], ["play:nail_in_the_doorpost", "play:crooked_finger"]),
            new("Bottle Tree + Witch Bottle, then a boil and its Brew played", Deck("bottle_tree", "witch_bottle", "adders_nip", "adders_nip", "adders_nip"), [], [Tablet(), Tablet()], ["play:bottle_tree", "play:witch_bottle", "cook:adders_nip", "cook:adders_nip", "cook:adders_nip", "play:brew_fang_fang_fang@0"]),
            new("Ironwood + Slow and Steady, then three cooked", Deck("ironwood", "slow_and_steady", "adders_nip", "adders_nip", "adders_nip"), [], [Tablet()], ["play:ironwood", "play:slow_and_steady", "cook:adders_nip", "cook:adders_nip", "cook:adders_nip"]),
            new("Under the Hedge+, then three cooked", Deck("under_the_hedge+", "adders_nip", "adders_nip", "adders_nip"), [], [Tablet()], ["play:under_the_hedge+", "cook:adders_nip", "cook:adders_nip", "cook:adders_nip"]),
            new("Hex in the Rafters + Third Knock on two enemies", Deck("hex_in_the_rafters", "third_knock"), [], [Tablet(300, (H, 2)), Tablet(300)], ["play:hex_in_the_rafters", "play:third_knock@0"]),
            new("Hex in the Rafters + Witching Hour, three enemies Hexed", Deck("hex_in_the_rafters", "call_the_third_night"), [], [Tablet(300, (H, 3)), Tablet(300, (H, 3)), Tablet(300, (H, 3))], ["play:hex_in_the_rafters", "play:call_the_third_night"]),
            new("A Watched Pot: pot of two at turn end keeps Block vs a biter", Deck("a_watched_pot", "birch_bark_wrap", "adders_nip", "black_cat"), [], [Seal()], ["play:a_watched_pot", "play:birch_bark_wrap", "cook:adders_nip", "cook:black_cat", "end"]),
            new("A Watched Pot: pot of one at turn end — Block fades", Deck("a_watched_pot", "birch_bark_wrap", "adders_nip"), [], [Seal()], ["play:a_watched_pot", "play:birch_bark_wrap", "cook:adders_nip", "end"]),
            new("Honey and Onion vs her debuffs (Panic 3)", Deck("honey_and_onion"), [], [Tablet()], ["end", "play:honey_and_onion"], Hero: [("weak", 3), ("frail", 2)]),
            new("Morning After recipe vs her debuffs", Deck("recipe_morning_after"), [], [Tablet()], ["play:recipe_morning_after"], Hero: [("weak", 3), ("frail", 2)]),
            new("Bad Penny: three boils that miss grow its Misfortune", Deck("bad_penny", "adders_nip", "adders_nip", "adders_nip", "pot_lid"), [], [Tablet(300)], ["play:bad_penny", "cook:adders_nip", "cook:adders_nip", "cook:adders_nip", "end", "cook:adders_nip", "cook:adders_nip", "cook:adders_nip", "end", "cook:adders_nip", "cook:adders_nip", "cook:adders_nip"]),
            new("Cracked Glass then Under the Ladder (Jinxed: double)", Deck("recipe_cracked_glass", "under_the_ladder"), [], [Tablet()], ["play:recipe_cracked_glass", "play:under_the_ladder"]),
            new("Jinxed biter: its attack fails", Deck("brew_fortune_fortune_fortune"), [], [Seal()], ["play:brew_fortune_fortune_fortune", "end", "end"]),
            new("Third Time Lucky at 10%: next roll three times", Deck("third_time_lucky", "adders_nip", "adders_nip", "adders_nip"), [], [Tablet()], ["play:third_time_lucky", "cook:adders_nip", "cook:adders_nip", "cook:adders_nip"]),
            new("Finders Keepers + Black Cat's Luck: Jinx plucks", Deck("finders_keepers", "brew_fortune_fortune_fortune"), [], [Tablet()], ["play:finders_keepers", "play:brew_fortune_fortune_fortune"]),
            new("Fortune Favours the Bold + Jinx: Unlucky", Deck("fortune_favours_the_bold", "brew_fortune_fortune_fortune", "adders_nip"), [], [Tablet()], ["play:fortune_favours_the_bold", "play:brew_fortune_fortune_fortune", "play:adders_nip"]),
            new("Seven Years (rare) + a Jinx", Deck("seven_years_bad_luck", "brew_fortune_fortune_fortune"), [], [Tablet()], ["play:seven_years_bad_luck", "play:brew_fortune_fortune_fortune", "end"]),
            new("Never Wash the Pot: a boil keeps one", Deck("never_wash_the_pot", "adders_nip", "crooked_finger", "black_cat"), [], [Tablet()], ["play:never_wash_the_pot", "cook:adders_nip", "cook:crooked_finger", "cook:black_cat"]),
            new("Never Wash the Pot+: keeps one, draws 1", ["never_wash_the_pot+", "adders_nip", "crooked_finger", "black_cat", "pot_lid", "two_teeth", "two_teeth"], [], [Tablet()], ["play:never_wash_the_pot+", "cook:adders_nip", "cook:crooked_finger", "cook:black_cat"]),
            new("Keep the Pot Boiling: top card into the pot each turn", ["keep_the_pot_boiling", "adders_nip", "crooked_finger", "black_cat", "pot_lid", "two_teeth", "two_teeth", "two_teeth", "two_teeth", "two_teeth"], [], [Tablet()], ["play:keep_the_pot_boiling", "end", "end"]),
            new("Stone Soup names a family; the stone boils as it", Deck("stone_soup", "red_tape", "adders_nip", "adders_nip"), [], [Tablet()], ["play:stone_soup", "cook:adders_nip", "cook:adders_nip"]),
            new("Mirror Shard cooked counts as Fortune", Deck("mirror_shard", "adders_nip", "adders_nip"), [], [Tablet()], ["cook:mirror_shard", "cook:adders_nip", "cook:adders_nip"]),
            new("Junk cooked: Thin Brew", Deck("red_tape", "adders_nip", "adders_nip"), [], [Tablet()], ["cook:red_tape", "cook:adders_nip", "cook:adders_nip"]),
            new("Leftovers from a discard pile", Deck("leftovers", "adders_nip"), [], [Tablet()], ["play:adders_nip", "play:leftovers"]),
            new("Stir the Pot with a full-ish pot", Deck("stir_the_pot", "adders_nip", "black_cat", "crooked_finger"), [], [Tablet()], ["cook:adders_nip", "cook:black_cat", "play:stir_the_pot"]),
            new("Wolf at the Door waits two turns: costs 0", Deck("wolf_at_the_door"), [], [Tablet()], ["end", "end", "play:wolf_at_the_door"]),
            new("Taste the Broth takes a Morsel?", Deck("taste_the_broth", "crows_peck"), [], [Tablet()], ["play:crows_peck", "play:taste_the_broth"]),
            new("Put the Kettle On: next two ingredients free (after the free one)", Deck("put_the_kettle_on", "adders_nip", "adders_nip", "adders_nip"), [], [Tablet()], ["play:put_the_kettle_on", "cook:adders_nip", "cook:adders_nip", "cook:adders_nip"]),
            new("For What Ails You option 3 (free ingredients)", Deck("for_what_ails_you", "adders_nip", "adders_nip", "adders_nip"), [], [Tablet()], ["play:for_what_ails_you", "cook:adders_nip", "cook:adders_nip", "cook:adders_nip"]),
            new("Ripe + Wild Hunt on three enemies (many Morsels at once)", Deck("wild_hunt+"), [], [Tablet(300, (WitchKeywords.Ripe, 3)), Tablet(), Tablet()], ["play:wild_hunt+@0"]),
            new("Murder of Crows kills a weak enemy mid-volley", Deck("murder_of_crows+"), [], [Tablet(4), Tablet(300)], ["play:murder_of_crows+"]),
            new("Third Night on Hexed enemies with Thrice Named", Deck("thrice_spoken_name", "brew_hex_hex_hex"), [], [Tablet(300, (H, 2)), Tablet(300)], ["play:thrice_spoken_name@0", "play:brew_hex_hex_hex"]),
            new("Backwards Brew + Crooked Sixpence on mixed enemies", Deck("recipe_backwards_brew", "recipe_crooked_sixpence"), [], [Tablet(300, (H, 5), (M, 20)), Tablet(300)], ["play:recipe_backwards_brew", "play:recipe_crooked_sixpence"]),
            new("A Fine Kettle of Fish kills: +2 Energy", Deck("recipe_a_fine_kettle_of_fish"), [], [Tablet(15), Tablet()], ["play:recipe_a_fine_kettle_of_fish@0"]),
            new("Hearth and Home with two other Brews", Deck("recipe_hearth_and_home", "brew_fang", "brew_husk"), [], [Tablet()], ["play:recipe_hearth_and_home"]),
            new("Out of the Frying Pan fills the pot from the draw pile", ["out_of_the_frying_pan", "adders_nip", "crooked_finger", "black_cat", "nettle_tea", "two_teeth", "two_teeth", "two_teeth"], [], [Tablet()], ["play:out_of_the_frying_pan"]),
            new("Out of the Frying Pan+ into a pot of one", ["out_of_the_frying_pan+", "adders_nip", "crooked_finger", "black_cat", "nettle_tea", "two_teeth", "two_teeth", "two_teeth"], [], [Tablet()], ["cook:crooked_finger", "play:out_of_the_frying_pan+"]),
            new("Hair of the Dog then a Brew: played twice", Deck("hair_of_the_dog", "brew_fang_hex", "brew_husk"), [], [Tablet()], ["play:hair_of_the_dog", "play:brew_fang_hex", "play:brew_husk"]),
            new("Hair of the Dog then Red Teeth vs a dying enemy", Deck("hair_of_the_dog", "brew_fang_fang_fang"), [], [Tablet(20), Tablet()], ["play:hair_of_the_dog", "play:brew_fang_fang_fang@0"]),
            new("Seven Years' Bad Luck: four Rabbit's Feet at 60%", Deck("seven_years_bad_luck", "rabbits_foot", "rabbits_foot", "rabbits_foot", "rabbits_foot"), [], [Tablet(300, (M, 30))], ["play:seven_years_bad_luck", "play:rabbits_foot", "play:rabbits_foot", "play:rabbits_foot", "play:rabbits_foot"]),
            new("Without Seven Years: four Rabbit's Feet at 60%", Deck("rabbits_foot", "rabbits_foot", "rabbits_foot", "rabbits_foot"), [], [Tablet(300, (M, 60))], ["play:rabbits_foot", "play:rabbits_foot", "play:rabbits_foot", "play:rabbits_foot"]),
            new("Rabbit's Foot on two enemies, Finders Keepers+", ["finders_keepers+", "rabbits_foot", "rabbits_foot", "rabbits_foot", "pot_lid", "two_teeth", "two_teeth"], [], [Tablet(300, (M, 60)), Seal(300, (M, 60))], ["play:finders_keepers+", "play:rabbits_foot", "play:rabbits_foot", "play:rabbits_foot"]),
            new("Double or Nothing on no Misfortune", Deck("double_or_nothing", "name_written_backwards"), [], [Tablet()], ["play:double_or_nothing", "play:name_written_backwards"]),
            new("Mend over the start HP never heals past it", Deck("recipe_grandmother_s_stock"), [], [Tablet()], ["play:recipe_grandmother_s_stock"], Health: 60),
        ];
        foreach (var sc in all)
            RunScenario(report, W, sc);
        Write("witch-combos.txt", report);
    }

    [Fact]
    public void Witch_relics()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        const string W = "hedge_witch";
        var H = WitchKeywords.Hexed;
        var M = WitchKeywords.Misfortune;
        string[] Big(params string[] cards) => [.. cards, "two_teeth", "two_teeth", "two_teeth", "nettle_tea", "nettle_tea"];
        Scenario[] all =
        [
            new("Rowan Pin: first ingredient each turn gives 3 Block", Deck("adders_nip", "adders_nip", "black_cat"), ["rowan_pin"], [Tablet()], ["cook:adders_nip", "cook:adders_nip", "end", "cook:adders_nip"]),
            new("Three-Knot Cord: a burst adds 1 Hexed", Deck("adders_nip", "adders_nip", "adders_nip"), ["three_knot_cord"], [Tablet(300, (H, 3))], ["cook:adders_nip", "cook:adders_nip", "cook:adders_nip"]),
            new("Stock Bone: a Hearth Morsel in the pot at the start", Deck("adders_nip", "adders_nip"), ["stock_bone"], [Tablet()], ["cook:adders_nip", "cook:adders_nip"]),
            new("Greasy Ladle: a boil draws 1", Big("adders_nip", "adders_nip", "adders_nip"), ["greasy_ladle"], [Tablet()], ["cook:two_teeth", "cook:two_teeth", "cook:nettle_tea"]),
            new("Crow's Toe: first hit each turn Plucks", Deck("two_teeth", "adders_nip", "two_teeth"), ["crows_toe"], [Tablet()], ["play:two_teeth", "play:adders_nip", "end", "play:adders_nip"]),
            new("Crow's Toe: a Brew's hit is a hit", Deck("brew_fang"), ["crows_toe"], [Tablet()], ["play:brew_fang"]),
            new("Found Button: a miss gives 4 Block", Deck("adders_nip", "adders_nip", "adders_nip"), ["found_button"], [Tablet(300, (M, 5))], ["cook:adders_nip", "cook:adders_nip", "cook:adders_nip"]),
            new("Iron Trivet: turn end, 3 Block per Brew in hand (vs a biter)", Deck("brew_fang", "brew_husk"), ["iron_trivet"], [Seal()], ["end"]),
            new("Bone Strainer: name the Junk's family", Deck("red_tape", "adders_nip", "adders_nip"), ["bone_strainer"], [Tablet()], ["cook:red_tape", "cook:adders_nip", "cook:adders_nip"]),
            new("False-Bottom Pot: four places, the fourth's gift", Deck("adders_nip", "adders_nip", "adders_nip", "pot_lid"), ["false_bottom_pot"], [Tablet()], ["cook:adders_nip", "cook:adders_nip", "cook:adders_nip", "cook:pot_lid"]),
            new("False-Bottom Pot: a Fang fourth hits a random enemy", Deck("pot_lid", "pot_lid", "pot_lid", "adders_nip"), ["false_bottom_pot"], [Tablet(), Tablet()], ["cook:pot_lid", "cook:pot_lid", "cook:pot_lid", "cook:adders_nip"]),
            new("Passing Bell: every Hex bursts twice", Deck("adders_nip", "adders_nip", "adders_nip"), ["passing_bell"], [Tablet(300, (H, 3))], ["cook:adders_nip", "cook:adders_nip", "cook:adders_nip"]),
            new("Black Cat's Collar: rolls twice", Deck("adders_nip", "adders_nip", "adders_nip"), ["black_cats_collar"], [Tablet(300, (M, 40))], ["cook:adders_nip", "cook:adders_nip", "cook:adders_nip"]),
            new("Grandam's Ember: pot of two at turn start gets a Hearth Morsel", Deck("adders_nip", "adders_nip"), ["grandams_ember"], [Tablet()], ["cook:adders_nip", "cook:adders_nip", "end"]),
            new("Cracked Cauldron: boils at two, Thin Brew", Deck("adders_nip", "pot_lid"), ["cracked_cauldron"], [Tablet()], ["cook:adders_nip", "cook:pot_lid"]),
            new("Cracked Cauldron: no Hidden Recipe", Deck("bird_in_the_hand", "black_cat", "nettle_tea"), ["cracked_cauldron"], [Tablet()], ["cook:bird_in_the_hand", "cook:black_cat"]),
            new("Yesterday's Jar: the last stays, the first isn't free", Deck("adders_nip", "adders_nip", "pot_lid"), ["yesterdays_jar"], [Tablet()], ["cook:adders_nip", "cook:adders_nip", "cook:pot_lid", "end"]),
            new("Apothecary's Scale: ingredients free, Brews lose Retain", Deck("adders_nip", "adders_nip", "adders_nip"), ["apothecarys_scale"], [Tablet()], ["cook:adders_nip", "cook:adders_nip", "cook:adders_nip", "end"]),
            new("Hag Stone: two of a kind make the Strong Brew", Deck("adders_nip", "adders_nip", "pot_lid"), ["hag_stone"], [Tablet()], ["cook:adders_nip", "cook:adders_nip", "cook:pot_lid"]),
            new("Hag Stone: no Hidden Recipe", Deck("bird_in_the_hand", "black_cat", "nettle_tea"), ["hag_stone"], [Tablet()], ["cook:bird_in_the_hand", "cook:black_cat", "cook:nettle_tea"]),
            new("Blood Pudding: a Morsel fills two, a Pluck costs 1 HP", Deck("crows_peck", "adders_nip"), ["blood_pudding"], [Tablet()], ["play:crows_peck", "cook:adders_nip"]),
            new("Blood Pudding + Stock Bone: the opening Morsel", Deck("adders_nip", "adders_nip"), ["blood_pudding", "stock_bone"], [Tablet()], ["cook:adders_nip"]),
            new("Mandrake Root: a boil holds 1 Energy and costs 2 HP", Deck("adders_nip", "adders_nip", "adders_nip"), ["mandrake_root"], [Tablet()], ["cook:adders_nip", "cook:adders_nip", "cook:adders_nip", "end"]),
            new("Every relic at once, a busy turn", Big("crows_peck", "adders_nip", "black_cat"), ["rowan_pin", "three_knot_cord", "greasy_ladle", "crows_toe", "found_button", "iron_trivet", "passing_bell", "black_cats_collar", "mandrake_root"], [Tablet(300, (H, 2), (M, 20)), Seal(300, (H, 2))], ["play:two_teeth@0", "cook:two_teeth", "cook:nettle_tea", "cook:nettle_tea", "end"]),
        ];
        foreach (var sc in all)
            RunScenario(report, W, sc);
        Write("witch-relics.txt", report);
    }

    [Fact]
    public void Apprentice_combinations()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        const string A = ZlCharacter.Id;
        const string SW = "zl_sweepings";
        string[] D(params string[] cards) => [.. cards, .. Enumerable.Repeat("zl_hold_the_pail", Math.Max(0, 5 - cards.Length))];
        Scenario[] all =
        [
            new("Rap on the Knuckles vs an attacker: two strikes", D("zl_rap_on_the_knuckles"), [], [Seal()], ["play:zl_rap_on_the_knuckles"]),
            new("Rap on the Knuckles+ vs an attacker", D("zl_rap_on_the_knuckles+"), [], [Seal()], ["play:zl_rap_on_the_knuckles+"]),
            new("A bucket that breaks: the Old Broom is lost and back at Momentum 1", D("zl_stehe_stehe"), [], [Seal()], ["play:zl_stehe_stehe", "end"]),
            new("A new broom's bucket breaks: the broom is lost for good", D("zl_walle_walle", "zl_stehe_stehe"), [], [Seal()], ["play:zl_walle_walle", "play:zl_stehe_stehe", "end"]),
            new("Hoops and Staves: a breaking bucket empties, the broom stays", D("zl_hoops_and_staves", "zl_stehe_stehe"), [], [Seal()], ["play:zl_hoops_and_staves", "play:zl_stehe_stehe", "end"]),
            new("Hoops and Staves+: new buckets hold 2 more", D("zl_hoops_and_staves+", "zl_stehe_stehe"), [], [Seal()], ["play:zl_hoops_and_staves+", "play:zl_stehe_stehe", "end"]),
            new("Sweepings reach its HP: swept out", D("zl_into_the_dustpan", "zl_cobwebs+"), [], [Tablet(9)], ["play:zl_into_the_dustpan", "play:zl_cobwebs+"]),
            new("Under the Rug, then Pile It Up and Dust to Dust", D("zl_cobwebs+", "zl_under_the_rug", "zl_pile_it_up", "zl_dust_to_dust"), [], [Tablet(), Seal(300, (SW, 4))], ["play:zl_cobwebs+@0", "play:zl_under_the_rug@0", "play:zl_pile_it_up@0", "play:zl_dust_to_dust"]),
            new("Out the Door: HP at most twice its Sweepings", D("zl_out_the_door"), [], [Tablet(10, (SW, 5)), Tablet()], ["play:zl_out_the_door@0"]),
            new("Out the Door on a too-healthy enemy", D("zl_out_the_door"), [], [Tablet(11, (SW, 5))], ["play:zl_out_the_door"]),
            new("Heap Upon Heap: swept out at twice", D("zl_heap_upon_heap", "zl_shoo"), [], [Tablet(16, (SW, 5)), Tablet()], ["play:zl_heap_upon_heap", "play:zl_shoo@0"]),
            new("Sweep Them Out chains through weak enemies", D("zl_sweep_them_out"), [], [Tablet(3), Seal(3), Tablet(300)], ["play:zl_sweep_them_out@0"]),
            new("Well Struck! at Momentum 13", D("zl_elbow_grease+", "zl_elbow_grease+", "zl_well_struck"), [], [Tablet()], ["play:zl_elbow_grease+", "play:zl_elbow_grease+", "play:zl_well_struck"]),
            new("Let It Rise + Dry Socks + Brimming Over", D("zl_let_it_rise", "zl_dry_socks", "zl_brimming_over"), [], [Tablet()], ["play:zl_let_it_rise", "play:zl_dry_socks", "play:zl_brimming_over"]),
            new("Splash (Doused), then Brimming Over: double", D("zl_splash", "zl_brimming_over"), [], [Tablet(), Tablet()], ["play:zl_splash@0", "play:zl_brimming_over"]),
            new("Marching in Step + Walle! Walle!", D("zl_marching_in_step", "zl_walle_walle", "zl_walle_walle"), [], [Tablet()], ["play:zl_marching_in_step", "play:zl_walle_walle", "play:zl_walle_walle"]),
            new("Fresh Bristles + Walle! + The Hatchet + Wehe!", D("zl_fresh_bristles", "zl_walle_walle", "zl_the_hatchet", "zl_wehe_wehe"), [], [Tablet()], ["play:zl_fresh_bristles", "play:zl_walle_walle", "play:zl_the_hatchet", "play:zl_wehe_wehe"]),
            new("Copper Bottoms: Block into every bucket", D("zl_copper_bottoms", "zl_walle_walle", "zl_stehe_stehe", "zl_hold_the_pail"), [], [Seal()], ["play:zl_copper_bottoms", "play:zl_walle_walle", "play:zl_stehe_stehe", "play:zl_hold_the_pail", "end"]),
            new("Dustpan and Brush + Clean Corners", D("zl_dustpan_and_brush", "zl_walle_walle", "zl_clean_corners"), [], [Tablet()], ["play:zl_dustpan_and_brush", "play:zl_walle_walle", "play:zl_clean_corners"]),
            new("Six brooms: the sixth gives its Momentum to the back broom", D("zl_the_whole_cupboard", "zl_walle_walle+", "zl_wehe_wehe"), [], [Tablet()], ["play:zl_the_whole_cupboard", "play:zl_walle_walle+", "play:zl_wehe_wehe"]),
            new("Line Up with the strongest broom at the back", D("zl_walle_walle+", "zl_line_up"), [], [Tablet()], ["play:zl_walle_walle+", "play:zl_line_up"]),
            new("Slosh with no bucket; Brimful with no bucket", D("zl_slosh", "zl_brimful"), [], [Tablet()], ["play:zl_slosh", "play:zl_brimful"]),
            new("The Spirits I Called at 0 Energy", D("zl_the_spirits_i_called", "zl_hold_the_pail", "zl_hold_the_pail"), [], [Tablet()], ["play:zl_hold_the_pail", "play:zl_hold_the_pail", "play:zl_the_spirits_i_called"]),
            new("Overflow kills a weak enemy and hurts him past his buckets", D("zl_hold_the_pail+", "zl_brimming_over"), [], [Tablet(8), Tablet()], ["play:zl_hold_the_pail+", "play:zl_brimming_over"]),
            new("Wring Out at 9 Puddles, two enemies", D("zl_fill_the_basin", "zl_fill_the_basin", "zl_fill_the_basin", "zl_wring_out"), [], [Tablet(), Seal()], ["play:zl_fill_the_basin", "play:zl_fill_the_basin", "play:zl_fill_the_basin", "play:zl_wring_out"]),
            new("Restless Old Broom sweeps at turn start, then Overflow from 9", D("zl_wont_stand_still", "zl_fill_the_basin", "zl_fill_the_basin", "zl_fill_the_basin"), [], [Tablet()], ["play:zl_wont_stand_still", "play:zl_fill_the_basin", "play:zl_fill_the_basin", "play:zl_fill_the_basin", "end"]),
        ];
        foreach (var sc in all)
            RunScenario(report, A, sc);
        Write("apprentice-combos.txt", report);
    }

    [Fact]
    public void Apprentice_relics()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        const string A = ZlCharacter.Id;
        string[] D(params string[] cards) => [.. cards, .. Enumerable.Repeat("zl_hold_the_pail", Math.Max(0, 5 - cards.Length))];
        string[] Big(params string[] cards) => [.. cards, "zl_shoo", "zl_shoo", "zl_shoo", "zl_shoo", "zl_shoo", "zl_shoo"];
        Scenario[] all =
        [
            new("Bent Bristles: animated brooms +2", D("zl_walle_walle", "zl_the_hatchet"), ["zl_relic_bent_bristles"], [Tablet()], ["play:zl_walle_walle", "play:zl_the_hatchet"]),
            new("Cooper's Hoop: new buckets hold 3 more", D("zl_hold_the_pail", "zl_stehe_stehe", "zl_walle_walle"), ["zl_relic_coopers_hoop"], [Tablet()], ["play:zl_walle_walle", "play:zl_hold_the_pail", "play:zl_stehe_stehe"]),
            new("Floor Cloth: Overflow gives 1 Energy and 2 more cards next turn", Big("zl_brimming_over"), ["zl_relic_floor_cloth"], [Tablet()], ["play:zl_brimming_over", "end"]),
            new("Soggy Grimoire: after an Overflow, animate", D("zl_brimming_over"), ["zl_relic_soggy_grimoire"], [Tablet()], ["play:zl_brimming_over"]),
            new("Oiled Handles: buckets gain Momentum at turn end", D("zl_hold_the_pail"), ["zl_relic_oiled_handles"], [Tablet()], ["play:zl_hold_the_pail", "end"]),
            new("Bristle Comb: sweeps hit the lowest HP", D("zl_walle_walle"), ["zl_relic_bristle_comb"], [Tablet(300), Tablet(50)], ["play:zl_walle_walle", "end"]),
            new("Rag Bag: a sweep-out animates", D("zl_into_the_dustpan+"), ["zl_relic_rag_bag"], [Tablet(10), Tablet()], ["play:zl_into_the_dustpan+@0"]),
            new("Drain Grate: no sweep, remove 3 Puddles", D("zl_stehe_stehe"), ["zl_relic_drain_grate", "zl_relic_wash_copper"], [Tablet()], ["play:zl_stehe_stehe", "end"]),
            new("Drain Grate: brooms swept, keep the Puddles", D("zl_shoo"), ["zl_relic_drain_grate", "zl_relic_wash_copper"], [Tablet()], ["play:zl_shoo", "end"]),
            new("Master's Birch Binding: Old Broom Restless +2", D("zl_shoo"), ["zl_relic_masters_birch_binding"], [Tablet()], ["play:zl_shoo", "end"]),
            new("Iron-Bound Pail: a breaking bucket stops the whole hit", D("zl_stehe_stehe"), ["zl_relic_iron_bound_pail"], [Seal()], ["play:zl_stehe_stehe", "end"]),
            new("Dowsing Rod: removed Puddles hit a random enemy", D("zl_mop_up", "zl_wring_out"), ["zl_relic_dowsing_rod", "zl_relic_wash_copper"], [Tablet()], ["play:zl_mop_up", "play:zl_wring_out"]),
            new("Dowsing Rod + the Overflow (Puddles back to 0)", D("zl_brimming_over"), ["zl_relic_dowsing_rod", "zl_relic_wash_copper"], [Tablet()], ["play:zl_brimming_over"]),
            new("Silver Ferrule: front broom hits ALL", D("zl_shoo"), ["zl_relic_silver_ferrule"], [Tablet(), Seal()], ["play:zl_shoo@0", "end"]),
            new("Rain Barrel: Overflow at 15, deals 15", D("zl_fill_the_basin", "zl_fill_the_basin", "zl_fill_the_basin"), ["zl_relic_rain_barrel", "zl_relic_wash_copper"], [Tablet()], ["play:zl_fill_the_basin", "play:zl_fill_the_basin", "play:zl_fill_the_basin", "end"]),
            new("Pump Handle: +2 Momentum and +2 Puddles per sweep", D("zl_walle_walle"), ["zl_relic_pump_handle"], [Tablet()], ["play:zl_walle_walle", "end"]),
            new("Lead-Lined Pail: buckets can't break, +3 Puddles", D("zl_stehe_stehe"), ["zl_relic_lead_lined_pail"], [Seal()], ["play:zl_stehe_stehe", "end"]),
            new("Master's Hourglass: +1 Energy, no Momentum from sweeps", D("zl_shoo"), ["zl_relic_masters_hourglass"], [Tablet()], ["play:zl_shoo", "end"]),
            new("Leaky Roof: 1 more card, 1 Puddle each turn", Big("zl_walle_walle"), ["zl_relic_leaky_roof"], [Tablet()], ["end"]),
            new("Every relic at once", Big("zl_walle_walle", "zl_hold_the_pail", "zl_brimming_over"), ["zl_relic_bent_bristles", "zl_relic_coopers_hoop", "zl_relic_floor_cloth", "zl_relic_soggy_grimoire", "zl_relic_oiled_handles", "zl_relic_bristle_comb", "zl_relic_rag_bag", "zl_relic_dowsing_rod", "zl_relic_silver_ferrule", "zl_relic_masters_birch_binding", "zl_relic_iron_bound_pail"], [Tablet(), Seal(40)], ["play:zl_walle_walle", "play:zl_hold_the_pail", "play:zl_brimming_over", "end", "end"]),
        ];
        foreach (var sc in all)
            RunScenario(report, A, sc);
        Write("apprentice-relics.txt", report);
    }
}
