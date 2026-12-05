using System.Text;
using BnbContent.Converter.Cards;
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

        // The card the next card prompt takes, if it is offered (a scenario's "pick:<id>").
        public string? Pick { get; set; }

        // Answers every prompt with its first offer (a pot choice prefers a non-Morsel card).
        public void Answer()
        {
            for (var guard = 0; guard < 20 && Session.Error is null; guard++)
            {
                var driver = Play.CombatDriver!;
                if (driver.PendingCardChoice is { Count: > 0 } cards)
                {
                    var take = Math.Max(1, driver.PendingCardChoiceCount);
                    var offered = cards.ToList();
                    if (Pick is { } pick && offered.FindIndex(c => c.DefinitionId.value == pick) is var at and >= 0)
                    {
                        offered.Insert(0, offered[at]);
                        offered.RemoveAt(at + 1);
                        Pick = null;
                    }
                    driver.SupplyCardChoice([.. offered.Take(take).Select(c => c.Id)]);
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

        // Plays one card instance at the first living enemy, quietly (the scripted fights try what they can pay).
        public void PlayInstance(CardInstance card)
        {
            Play.CombatDriver!.PlayCard(card.Id, Enemy);
            Answer();
            if (Session.Error is { } error)
                report.AppendLine($"    !! ERROR playing {card.DefinitionId.value}: {error}");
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
            .Where(s => s.DefinitionId.value is not ("hedge_witch_cauldron" or "hedge_witch_habits" or "zl_brooms" or "the_applicant" or "lt_command"
                or "we_bats" or "we_bat_limit"))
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
        if (hero.Statuses.Any(st => st.DefinitionId.value == BnbContent.Converter.We.WeKeywords.Bats))
        {
            var segments = HealthSegments.Count(now.Registry, hero);
            int C(string counter) => hero.GetCounter(new CounterId(counter));
            s["bats"] = $"{HealthSegments.Living(hero.Health.Current, hero.Health.Max, segments)}/{segments} front "
                + HealthSegments.FrontHealth(hero.Health.Current, hero.Health.Max, segments);
            s["pool"] = $"surplus {C("we_surplus")}/{C("we_surplus_cap")} price {C("we_wing_price")} wings {C("we_wings_taken")} "
                + $"lost turn {C("we_lost_this_turn")} fight {C("we_lost_this_fight")}";
        }
        if (now.State.GetDesk(now.HeroId) is { } desk)
        {
            string Form(CardInstanceId? id) => id is { } f && zones.ContainsCard(f) ? zones.GetCard(f).DefinitionId.value : "-";
            s["desk"] = $"today {Form(desk.TodayId)} stamps {desk.Stamps}{(desk.PendingApproval ? " pending" : "")} · tomorrow "
                + $"{Form(desk.TomorrowId)} · approved {desk.Approved} · stamped this turn {desk.StampedThisTurn}";
            s["forms"] = $"pile {zones.FormPile.Count} filed {zones.FiledForms.Count}";
            s["queue"] = string.Join(",", zones.Queue.Select(c => c.DefinitionId.value));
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
            Check(report, run);
            if (run.Now is null)
                return;
            run.EndTurn();
            Diff(report, "end turn → next turn", afterPlay, Snap(run), piles: false);
            Log(report, run.LogSinceMark(), 12, null);
            Check(report, run);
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
        (string Status, int Stacks)[]? Hero = null, int Health = 70, int Energy = 9);

    // Steps: "cook:<id>", "play:<id>" (at the first living enemy) or "play:<id>@<n>" (at enemy n), "end",
    // "pick:<id>" (the next card prompt takes that card, when it is offered).
    private static void RunScenario(StringBuilder report, string character, Scenario sc)
    {
        report.AppendLine($"== {sc.Title}");
        report.AppendLine($"   deck [{string.Join(",", sc.Deck)}] relics [{string.Join(",", sc.Relics)}]");
        try
        {
            var (play, session, _) = FightProbe.Start(Probe(sc.Energy, sc.Hero ?? [], sc.Enemies), sc.Deck, sc.Health,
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
                    case "wing":
                        run.Play.CombatDriver!.UseAction(new CardDefinitionId(BnbContent.Converter.We.WeKeywords.TakeWingId), null);
                        if (run.Session.Error is { } wingError)
                            report.AppendLine($"    !! ERROR taking wing: {wingError}");
                        break;
                    case "pick":
                        run.Pick = arg;
                        continue;
                }
                Diff(report, $"  {step}", before, Snap(run), piles: true);
                Log(report, run.LogSinceMark(), 40, null);
                Check(report, run);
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

    // The second, deeper pass (user, 2026-12-03): rites played twice, Soaked under multi-strikes, buckets under the
    // bucket relics, Puddle chains, relic-on-rite triggers, the Overflow killing him.
    [Fact]
    public void Apprentice_deep()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        const string A = ZlCharacter.Id;
        const string SW = "zl_sweepings";
        string[] D(params string[] cards) => [.. cards, .. Enumerable.Repeat("zl_hold_the_pail", Math.Max(0, 5 - cards.Length))];
        Scenario[] all =
        [
            new("Two Marching in Step, then Walle!: two strike rounds?", D("zl_marching_in_step", "zl_marching_in_step", "zl_walle_walle"), [], [Tablet()], ["play:zl_marching_in_step", "play:zl_marching_in_step", "play:zl_walle_walle"]),
            new("Marching in Step + Marching in Step+, then Walle!", D("zl_marching_in_step", "zl_marching_in_step+", "zl_walle_walle"), [], [Tablet()], ["play:zl_marching_in_step", "play:zl_marching_in_step+", "play:zl_walle_walle"]),
            new("Marching in Step + The Whole Cupboard: four animations", D("zl_marching_in_step", "zl_the_whole_cupboard"), [], [Tablet()], ["play:zl_marching_in_step", "play:zl_the_whole_cupboard"]),
            new("Two Wetter and Wetter, then Fill the Basin", D("zl_wetter_and_wetter", "zl_wetter_and_wetter", "zl_fill_the_basin"), [], [Tablet()], ["play:zl_wetter_and_wetter", "play:zl_wetter_and_wetter", "play:zl_fill_the_basin"]),
            new("Wetter and Wetter+: Puddles that bring the Overflow", D("zl_wetter_and_wetter+", "zl_fill_the_basin", "zl_fill_the_basin", "zl_fill_the_basin", "zl_fill_the_basin"), [], [Tablet(), Tablet()], ["play:zl_wetter_and_wetter+", "play:zl_fill_the_basin", "play:zl_fill_the_basin", "play:zl_fill_the_basin", "play:zl_fill_the_basin"]),
            new("Two Deluge, then Brimming Over: triple?", D("zl_deluge", "zl_deluge", "zl_brimming_over"), [], [Tablet()], ["play:zl_deluge", "play:zl_deluge", "play:zl_brimming_over"]),
            new("Two Heap Upon Heap: swept out at three times", D("zl_heap_upon_heap", "zl_heap_upon_heap", "zl_cobwebs+"), [], [Tablet(15)], ["play:zl_heap_upon_heap", "play:zl_heap_upon_heap", "play:zl_cobwebs+"]),
            new("They Keep Coming ×2 (stacks 2): two brooms each turn", D("zl_shoo"), [], [Tablet()], ["end"], Hero: [(ZlKeywords.TheyKeepComing, 2)]),
            new("Soapsuds + Heavy Handle: double of double", D("zl_soapsuds", "zl_heavy_handle"), [], [Tablet()], ["play:zl_soapsuds", "play:zl_heavy_handle"]),
            new("Soapsuds + Dust Storm on two enemies: the soak spent on one swing at all", D("zl_soapsuds", "zl_dust_storm"), [], [Tablet(), Tablet()], ["play:zl_soapsuds", "play:zl_dust_storm"]),
            new("Wetted Bristles + Top to Bottom: each broom's first strike double", D("zl_walle_walle", "zl_wetted_bristles", "zl_top_to_bottom"), [], [Tablet()], ["play:zl_walle_walle", "play:zl_wetted_bristles", "play:zl_top_to_bottom"]),
            new("Copper Bottoms + Brimful with two buckets", D("zl_copper_bottoms", "zl_walle_walle", "zl_stehe_stehe", "zl_brimful"), [], [Tablet()], ["play:zl_copper_bottoms", "play:zl_walle_walle", "play:zl_stehe_stehe", "play:zl_brimful"]),
            new("Iron-Bound Pail, two buckets: the front breaks, the back keeps its water", D("zl_walle_walle", "zl_stehe_stehe"), ["zl_relic_iron_bound_pail"], [Seal()], ["play:zl_walle_walle", "play:zl_stehe_stehe", "end"]),
            new("Lead-Lined Pail: an EMPTY bucket that would break", D("zl_runaway_broom", "zl_stehe_stehe"), ["zl_relic_lead_lined_pail"], [Seal()], ["play:zl_runaway_broom", "play:zl_stehe_stehe", "end"]),
            new("Lead-Lined Pail + Hoops and Staves: two buckets overflowed", D("zl_hoops_and_staves", "zl_walle_walle", "zl_stehe_stehe"), ["zl_relic_lead_lined_pail"], [Seal()], ["play:zl_hoops_and_staves", "play:zl_walle_walle", "play:zl_stehe_stehe", "end"]),
            new("Water Butt: a kept bucket breaks next enemy turn, Old Broom back", D("zl_water_butt", "zl_stehe_stehe"), [], [Seal()], ["play:zl_water_butt", "play:zl_stehe_stehe", "end", "end"]),
            new("Water Butt + Oiled Handles: kept bucket gains Momentum each turn end", D("zl_water_butt", "zl_hold_the_pail"), ["zl_relic_oiled_handles"], [Tablet()], ["play:zl_water_butt", "play:zl_hold_the_pail", "end", "end"]),
            new("Brooms and Buckets + Sleepless + Water Butt: kept buckets sweep at turn start", D("zl_brooms_and_buckets", "zl_sleepless_brooms", "zl_water_butt", "zl_hold_the_pail"), [], [Tablet()], ["play:zl_brooms_and_buckets", "play:zl_sleepless_brooms", "play:zl_water_butt", "play:zl_hold_the_pail", "end"]),
            new("Dowsing Rod + Bail Water + Pail and Ladle + In die Ecke", D("zl_bail_water", "zl_pail_and_ladle", "zl_in_die_ecke_besen"), ["zl_relic_dowsing_rod", "zl_relic_wash_copper"], [Tablet()], ["play:zl_pail_and_ladle", "play:zl_bail_water", "play:zl_in_die_ecke_besen"]),
            new("Drain Grate + Brooms and Buckets: buckets sweep, so no drain", D("zl_brooms_and_buckets", "zl_stehe_stehe"), ["zl_relic_drain_grate", "zl_relic_wash_copper"], [Tablet()], ["play:zl_brooms_and_buckets", "play:zl_stehe_stehe", "end"]),
            new("Spring Cleaning + Heap Upon Heap: swept out at the turn's end", D("zl_spring_cleaning", "zl_heap_upon_heap"), ["zl_relic_wash_copper"], [Tablet(14), Tablet()], ["play:zl_spring_cleaning", "play:zl_heap_upon_heap", "end"]),
            new("Rag Bag + Marching in Step: a sweep-out animates and every broom strikes", D("zl_marching_in_step", "zl_out_the_door"), ["zl_relic_rag_bag"], [Tablet(8, (SW, 4)), Tablet()], ["play:zl_marching_in_step", "play:zl_out_the_door@0"]),
            new("Soggy Grimoire + Marching in Step: the Overflow animates, every broom strikes", D("zl_marching_in_step", "zl_brimming_over"), ["zl_relic_soggy_grimoire"], [Tablet()], ["play:zl_marching_in_step", "play:zl_brimming_over"]),
            new("Silver Ferrule + Sweep Them Out on weak enemies", D("zl_sweep_them_out"), ["zl_relic_silver_ferrule"], [Tablet(3), Seal(3), Tablet()], ["play:zl_sweep_them_out@0"]),
            new("Bristle Comb + Restless: the turn-start sweep at the weakest", D("zl_wont_stand_still"), ["zl_relic_bristle_comb"], [Tablet(), Tablet(40)], ["play:zl_wont_stand_still", "end"]),
            new("Clean Sweep with Silver Ferrule kills the target", D("zl_clean_sweep"), ["zl_relic_silver_ferrule"], [Tablet(3), Tablet()], ["play:zl_clean_sweep@0"]),
            new("Shake the Rug on a Soaked front", D("zl_soapsuds", "zl_shake_the_rug"), [], [Tablet()], ["play:zl_soapsuds", "play:zl_shake_the_rug"]),
            new("Pour It All Out with Copper Bottoms buckets", D("zl_copper_bottoms", "zl_walle_walle", "zl_stehe_stehe", "zl_hold_the_pail", "zl_pour_it_all_out"), [], [Tablet(), Tablet()], ["play:zl_copper_bottoms", "play:zl_walle_walle", "play:zl_stehe_stehe", "play:zl_hold_the_pail", "play:zl_pour_it_all_out"]),
            new("Line Up+ when the strongest is a bucket at the back", D("zl_walle_walle+", "zl_bucket_line", "zl_line_up+"), [], [Tablet()], ["play:zl_walle_walle+", "play:zl_line_up+"]),
            new("The Hatchet on a Restless, Soaked front: both halves keep both", D("zl_wont_stand_still", "zl_soapsuds", "zl_the_hatchet"), [], [Tablet()], ["play:zl_wont_stand_still", "play:zl_soapsuds", "play:zl_the_hatchet", "end"]),
            new("Fresh Bristles + They Keep Coming+", D("zl_fresh_bristles", "zl_they_keep_coming+"), [], [Tablet()], ["play:zl_fresh_bristles", "play:zl_they_keep_coming+", "end"]),
            new("Bent Bristles + Wash Copper: the opening brooms", D("zl_shoo"), ["zl_relic_bent_bristles", "zl_relic_wash_copper"], [Tablet()], ["play:zl_shoo"]),
            new("Master's Hourglass + Faster and Faster", D("zl_faster_and_faster"), ["zl_relic_masters_hourglass"], [Tablet()], ["play:zl_faster_and_faster", "end"]),
            new("Pump Handle + Wetter and Wetter+", D("zl_wetter_and_wetter+", "zl_walle_walle"), ["zl_relic_pump_handle"], [Tablet(), Tablet()], ["play:zl_wetter_and_wetter+", "play:zl_walle_walle", "end"]),
            new("Leaky Roof + Rising Damp at 7 Puddles: the Overflow at turn start", D("zl_rising_damp"), ["zl_relic_leaky_roof", "zl_relic_wash_copper"], [Tablet()], ["play:zl_rising_damp", "end"]),
            new("Floor Cloth: the Overflow at the turn's end (sweeps from 9)", D("zl_fill_the_basin", "zl_fill_the_basin", "zl_fill_the_basin"), ["zl_relic_floor_cloth"], [Tablet()], ["play:zl_fill_the_basin", "play:zl_fill_the_basin", "play:zl_fill_the_basin", "end"]),
            new("The Overflow kills him (8 HP)", D("zl_brimming_over"), [], [Tablet()], ["play:zl_brimming_over"], Health: 8),
            new("Cloudburst at 5 Puddles + Dry Socks+ + Let It Rise", D("zl_dry_socks+", "zl_let_it_rise", "zl_cloudburst"), ["zl_relic_wash_copper"], [Tablet(), Tablet()], ["play:zl_dry_socks+", "play:zl_let_it_rise", "play:zl_cloudburst"], Health: 50),
            new("Let It Rise + Soggy Grimoire: does the new broom get the Momentum?", D("zl_let_it_rise", "zl_brimming_over"), ["zl_relic_soggy_grimoire"], [Tablet()], ["play:zl_let_it_rise", "play:zl_brimming_over"]),
            new("Pass the Handle with the front a bucket", D("zl_walle_walle", "zl_walle_walle", "zl_pass_the_handle+"), [], [Tablet()], ["play:zl_walle_walle", "play:zl_walle_walle", "play:zl_hold_the_pail", "play:zl_pass_the_handle+"]),
            new("Ladle Out+ with three buckets", D("zl_walle_walle", "zl_walle_walle", "zl_stehe_stehe+", "zl_ladle_out+"), [], [Tablet()], ["play:zl_walle_walle", "play:zl_walle_walle", "play:zl_stehe_stehe+", "play:zl_ladle_out+"]),
            new("Spirits I Called+ at 0 Energy (strikes once)", D("zl_the_spirits_i_called+", "zl_washtub", "zl_washtub", "zl_washtub", "zl_washtub"), [], [Tablet()], ["play:zl_washtub", "play:zl_washtub", "play:zl_washtub", "play:zl_washtub", "play:zl_the_spirits_i_called+"]),
            new("Dust to Dust swept out by its own damage? (HP 12, Sweepings 6)", D("zl_dust_to_dust"), [], [Tablet(12, (SW, 6)), Tablet(300, (SW, 3))], ["play:zl_dust_to_dust"]),
            new("Pile It Up kills under the sweep-out line", D("zl_pile_it_up"), [], [Tablet(20, (SW, 8))], ["play:zl_pile_it_up"]),
        ];
        foreach (var sc in all)
            RunScenario(report, A, sc);
        Write("apprentice-deep.txt", report);
    }

    // ── invariants: what must hold after every step, whatever was played ─────────────────────────────────

    private static bool Tagged(string definitionId, string tag) =>
        FightProbe.Game.Cards.FirstOrDefault(c => c.Id == definitionId)?.Tags.Any(t => t.value == tag) == true;

    private static IEnumerable<string> Violations(Run run)
    {
        if (run.Session.Error is { } error)
            yield return $"session error: {error}";
        if (run.Now is not { } now)
            yield break;
        var hero = now.State.GetCombatant(now.HeroId);
        if (hero.Health.Current > hero.Health.Max)
            yield return $"hero HP {hero.Health.Current} above max {hero.Health.Max}";
        if (now.HeroEnergy < 0)
            yield return $"energy {now.HeroEnergy}";
        foreach (var c in now.State.Combatants)
            if (c.Health.Current <= 0 && c.IsAlive && c.Id != now.HeroId)
                yield return $"{c.Id.value} stands at {c.Health.Current} HP";
        if (now.State.GetBroomLine(now.HeroId) is { } line)
        {
            if (line.Count > 5)
                yield return $"{line.Count} brooms in the line";
            var water = line.Figures.Sum(f => f.Water);
            if (water != BlockOf(hero))
                yield return $"Block {BlockOf(hero)} but the buckets hold {water}";
            if (line.Figures.Any(f => !f.IsBucket && f.Water != 0))
                yield return "a broom that is no bucket holds water";
            if (line.Puddles >= BroomView.OverflowAt(now.State, null, now.HeroId))
                yield return $"{line.Puddles} Puddles and no Overflow";
            if (!line.Figures.Any(f => f.IsOld) && !line.OldBroomDown)
                yield return "the Old Broom is gone for good";
        }
        if (hero.Statuses.Any(s => s.DefinitionId.value == BnbContent.Converter.We.WeKeywords.Bats))
        {
            int C(string counter) => hero.GetCounter(new CounterId(counter));
            var segments = HealthSegments.Count(now.Registry, hero);
            var living = HealthSegments.Living(hero.Health.Current, hero.Health.Max, segments);
            if (hero.Health.Current > 0 && living < 1)
                yield return $"{hero.Health.Current} HP but no living bat";
            if (C("we_surplus") < 0 || C("we_surplus") > C("we_surplus_cap"))
                yield return $"Surplus {C("we_surplus")} outside 0..{C("we_surplus_cap")}";
            if (C("we_wing_price") < 0)
                yield return $"Take Wing price {C("we_wing_price")}";
            if (C("we_lost_this_turn") > C("we_lost_this_fight"))
                yield return $"lost this turn {C("we_lost_this_turn")} above lost this fight {C("we_lost_this_fight")}";
            if (hero.Statuses.Any(s => s.Stacks < 0))
                yield return "a status below 0 stacks";
        }
        if (hero.Statuses.Any(s => s.DefinitionId.value == WitchKeywords.Cauldron))
        {
            var pot = now.State.GetCardZones(now.HeroId).AllCards.Where(c => c.Zone == CardZone.SetAsidePile).ToList();
            int Has(string id) => hero.Statuses.Any(s => s.DefinitionId.value == id) ? 1 : 0;
            var capacity = 3 + Has(WitchRelics.FalseBottomPot) - Has(WitchRelics.CrackedCauldron);
            var places = pot.Sum(c => 1 + (Tagged(c.DefinitionId.value, WitchCards.FillsTwoTag) ? 1 : 0)
                + (Has(WitchRelics.BloodPudding) == 1 && Tagged(c.DefinitionId.value, WitchBrews.MorselTag) ? 1 : 0));
            if (places >= capacity && pot.Any(c => !c.Marks.Any(m => m.value == "carried_over")))
                yield return $"the pot is full ({places}/{capacity}: {string.Join(",", pot.Select(c => c.DefinitionId.value))}) and did not boil";
        }
    }

    private static void Check(StringBuilder report, Run run)
    {
        foreach (var v in Violations(run))
            report.AppendLine($"    !! INVARIANT: {v}");
    }

    // ── a scripted fight: each turn, (cook two and) play what can be paid, end the turn ──────────────────

    private static bool Unplayable(string id) => Tagged(id, CardAuthoring.UnplayableTag);

    private static bool Affordable(Run run, InteractiveCombat now, CardInstance card)
    {
        var hero = now.State.GetCombatant(now.HeroId);
        var held = hero.Statuses.Where(s => s.DefinitionId.value == "held_energy").Sum(s => s.Stacks);
        return run.Play.CardCosts.GetValueOrDefault(card.DefinitionId.value) <= now.HeroEnergy + held;
    }

    private static void AutoTurn(Run run, bool cook)
    {
        if (cook)
            for (var i = 0; i < 2 && run.Now is { } n; i++)
                if (n.Hand.FirstOrDefault(c => !c.DefinitionId.value.StartsWith("brew_", StringComparison.Ordinal)
                        && !c.DefinitionId.value.StartsWith("recipe_", StringComparison.Ordinal)) is { } ingredient)
                    run.Cook(ingredient.DefinitionId.value);
        var tried = new HashSet<CardInstanceId>();
        for (var guard = 0; guard < 20 && run.Now is { } now && run.Session.Error is null; guard++)
        {
            var card = now.Hand.FirstOrDefault(c => !tried.Contains(c.Id) && !Unplayable(c.DefinitionId.value)
                && Affordable(run, now, c));
            if (card is null)
                break;
            tried.Add(card.Id);
            run.PlayInstance(card);
        }
        if (run.Now is not null && run.Session.Error is null)
            run.EndTurn();
    }

    private static readonly string[] SnapSkip = ["hand", "discard", "exhaust", "draw"];

    // One relic in a scripted three-turn fight, against the same fight without it: what it changed, step by step.
    private static void RelicVersusBaseline(StringBuilder report, string character, string[] deck, int health, string relic,
        IReadOnlyList<Dictionary<string, string>> baseline, Member[] enemies, bool cook)
    {
        report.AppendLine($"== {relic} · {RelicText(relic)}");
        try
        {
            var steps = ScriptedFight(report, character, deck, health, [relic], enemies, cook);
            var shown = 0;
            for (var i = 0; i < steps.Count && shown < 8; i++)
            {
                var b = i < baseline.Count ? baseline[i] : [];
                var lines = steps[i].Keys.Union(b.Keys).Where(k => !SnapSkip.Contains(k))
                    .Select(k => (k, b: b.GetValueOrDefault(k) ?? "-", a: steps[i].GetValueOrDefault(k) ?? "-"))
                    .Where(x => x.a != x.b && !(x.k == "hero statuses" && Strip(x.a, relic) == Strip(x.b, relic)))
                    .Select(x => $"{x.k}: [{x.b}] → [{x.a}]").ToList();
                if (lines.Count == 0)
                    continue;
                shown++;
                report.AppendLine($"    {StepName(i)} vs baseline: {string.Join(" | ", lines)}");
            }
            if (shown == 0)
                report.AppendLine("    (no difference from the fight without it)");
        }
        catch (Exception ex)
        {
            report.AppendLine($"    !! EXCEPTION {ex.GetType().Name}: {ex.Message.Split('\n')[0]}");
        }
        report.AppendLine();
    }

    private static string Strip(string statuses, string relic) =>
        string.Join(" ", statuses.Split(' ').Where(s => !s.StartsWith(relic + ":", StringComparison.Ordinal)));

    private static string StepName(int i) => i == 0 ? "opening" : $"after turn {i}";

    private static string RelicText(string id) =>
        BnbContent.Converter.Relics.FinalRelics.All().FirstOrDefault(r => r.Id == id)?.Text ?? "(no such relic)";

    // Snapshots: the opening, then after each of three turns.
    private static List<Dictionary<string, string>> ScriptedFight(StringBuilder report, string character, string[] deck,
        int health, string[] relics, Member[] enemies, bool cook)
    {
        var (play, session, _) = FightProbe.Start(Probe(3, enemies), deck, health, character: character, relics: relics);
        using var run = new Run(play, session, report);
        run.Answer();
        var steps = new List<Dictionary<string, string>> { Snap(run) };
        Check(report, run);
        for (var turn = 0; turn < 3 && run.Now is not null; turn++)
        {
            AutoTurn(run, cook);
            steps.Add(Snap(run));
            Check(report, run);
        }
        return steps;
    }

    private static IEnumerable<string> GeneralCombatRelics() =>
        BnbContent.Converter.Relics.FinalRelics.All()
            .Where(r => r.Eligibility == BnbContent.Converter.Relics.RelicAuthoring.Eligibility.General && r.CombatRule is not null
                && r.Pool != BnbContent.Converter.Relics.RelicAuthoring.Pool.Mimic)
            .Select(r => r.Id);

    private static void GeneralRelicsFor(string file, string character, string[] deck, int health, bool cook)
    {
        var report = new StringBuilder();
        Member[] enemies = [Tablet(120), Seal(120)];
        var baseline = ScriptedFight(report, character, deck, health, [], enemies, cook);
        report.AppendLine("== baseline (no relic)");
        for (var i = 0; i < baseline.Count; i++)
            report.AppendLine($"    {StepName(i)}: {string.Join(" | ", baseline[i].Where(kv => !SnapSkip.Contains(kv.Key)).Select(kv => $"{kv.Key}: {kv.Value}"))}");
        report.AppendLine();
        foreach (var relic in GeneralCombatRelics())
            RelicVersusBaseline(report, character, deck, health, relic, baseline, enemies, cook);
        Write(file, report);
    }

    // Every general card (and its +) played by one character in one setup.
    private static void GeneralCardsFor(string file, Func<StringBuilder, string, Run> start, Action<Run> prepare)
    {
        var report = new StringBuilder();
        foreach (var id in BnbContent.Converter.Cards.FinalCards.General().Select(c => c.Id))
        {
            report.AppendLine($"== {id} · {Name(id)} — {Text(id)}");
            PlayInSetup(report, "setup", () => start(report, id), prepare, id);
            report.AppendLine();
        }
        Write(file, report);
    }

    [Fact]
    public void Apprentice_general()
    {
        if (OutDir is null)
            return;
        GeneralCardsFor("apprentice-general-cards.txt",
            (report, id) => Start(report, ZlCharacter.Id, [id, "zl_hold_the_pail", "zl_shoo", "zl_walle_walle", "zl_wring_out"],
                [ZlRelics.WashCopper], 72, Tablet(), Seal()),
            run => run.PlayCard("zl_hold_the_pail"));
        GeneralRelicsFor("apprentice-general-relics.txt", ZlCharacter.Id, [.. ZlCards.StarterDeck], 72, cook: false);
    }

    [Fact]
    public void Witch_general()
    {
        if (OutDir is null)
            return;
        const string W = "hedge_witch";
        // Played from the hand, with a pot of one.
        GeneralCardsFor("witch-general-cards.txt",
            (report, id) => Start(report, W, [id, "adders_nip", "crooked_finger", "pot_lid", "black_cat"], [], 70, Tablet(), Seal()),
            run => run.Cook("adders_nip"));
        // Cooked into a pot of two: the boil it makes, and whatever its text does on the way in.
        var cooked = new StringBuilder();
        foreach (var id in BnbContent.Converter.Cards.FinalCards.General().Select(c => c.Id))
        {
            cooked.AppendLine($"== cook {id} · {Name(id)} — {Text(id)}");
            try
            {
                using var run = Start(cooked, W, [id, "adders_nip", "crooked_finger", "pot_lid", "black_cat"], [], 70, Tablet(), Seal());
                run.Cook("adders_nip");
                run.Cook("crooked_finger");
                run.Mark();
                var before = Snap(run);
                run.Cook(id);
                Diff(cooked, "cooked", before, Snap(run));
                Log(cooked, run.LogSinceMark(), 20, null);
                Check(cooked, run);
            }
            catch (Exception ex)
            {
                cooked.AppendLine($"    !! EXCEPTION {ex.GetType().Name}: {ex.Message.Split('\n')[0]}");
            }
            cooked.AppendLine();
        }
        Write("witch-general-cooked.txt", cooked);
        GeneralRelicsFor("witch-general-relics.txt", W, [.. WitchCards.StarterDeck], 70, cook: true);
    }

    [Fact]
    public void Witch_deep()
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
            new("Two Tell the Bees, then a kill: Mend 6, draw 2?", Deck("tell_the_bees", "tell_the_bees", "adders_nip"), [], [Seal(6), Tablet()], ["end", "play:tell_the_bees", "play:tell_the_bees", "play:adders_nip@0"]),
            new("Two Keep the Pot Boiling: two cards a turn?", ["keep_the_pot_boiling", "keep_the_pot_boiling", "adders_nip", "crooked_finger", "pot_lid", "two_teeth", "two_teeth", "two_teeth", "two_teeth", "two_teeth"], [], [Tablet()], ["play:keep_the_pot_boiling", "play:keep_the_pot_boiling", "end"]),
            new("Two Finders Keepers, then a Jinx: two Plucks?", Deck("finders_keepers", "finders_keepers", "brew_fortune_fortune_fortune"), [], [Tablet()], ["play:finders_keepers", "play:finders_keepers", "play:brew_fortune_fortune_fortune"]),
            new("Besom Guard cooked into a pot of two: it boils", Deck("besom_guard", "adders_nip", "crooked_finger"), [], [Tablet()], ["cook:adders_nip", "cook:crooked_finger", "cook:besom_guard"]),
            new("Besom Guard thrown away by Scattered Notes: back on the draw pile", Deck("scattered_notes", "besom_guard"), [], [Tablet()], ["play:scattered_notes"]),
            new("Record Pyre, then a Brew played (it exhausts)", Deck("pyre_of_old_records", "brew_fang"), [], [Tablet()], ["play:pyre_of_old_records", "play:brew_fang"]),
            new("Corpse Candle exhausted, then a Brew played: the Candle comes back", Deck("corpse_candle", "adders_nip", "brew_fang"), [], [Tablet()], ["play:corpse_candle", "play:brew_fang"]),
            new("Last Ember after a Brew: the Brew again, free", Deck("brew_fang_fang_fang", "last_ember"), [], [Tablet()], ["play:brew_fang_fang_fang", "play:last_ember"]),
            new("Counterfeit copies a Brew", Deck("moonlit_counterfeit", "brew_fang"), [], [Tablet()], ["play:moonlit_counterfeit", "play:brew_fang", "play:brew_fang"]),
            new("Melted Down exhausts a Brew: no Energy", Deck("melted_down", "brew_fang"), [], [Tablet()], ["play:melted_down"]),
            new("Hearth Kindling discards a retained Brew", Deck("hearth_kindling", "brew_fang"), [], [Tablet()], ["play:hearth_kindling"]),
            new("Whispers, then cooking: does the cooked card count as unplayed?", Deck("whispering_gallery", "adders_nip", "crooked_finger"), [], [Tablet()], ["play:whispering_gallery", "cook:adders_nip", "cook:crooked_finger"]),
            new("Escalation on Hexed 4, Misfortune 60, Ripe 2", Deck("compounded_grievance"), [], [Tablet(300, (H, 4), (M, 60), (WitchKeywords.Ripe, 2))], ["play:compounded_grievance"]),
            new("Escalation then a boil at 100%+ Misfortune", Deck("compounded_grievance", "adders_nip", "crooked_finger", "pot_lid"), [], [Tablet(300, (M, 60))], ["play:compounded_grievance", "cook:adders_nip", "cook:crooked_finger", "cook:pot_lid"]),
            new("Hair of the Dog + Record Pyre: a Brew played twice exhausts once", Deck("hair_of_the_dog", "pyre_of_old_records", "brew_fang"), [], [Tablet()], ["play:pyre_of_old_records", "play:hair_of_the_dog", "play:brew_fang"]),
            new("Volley of Quills counts Brews in hand", Deck("volley_of_quills", "brew_fang", "brew_husk", "brew_hex"), [], [Tablet()], ["play:volley_of_quills"]),
            new("Midnight Toll: cooking is not playing", Deck("midnight_toll", "adders_nip", "crooked_finger", "brew_fang"), [], [Tablet()], ["cook:adders_nip", "cook:crooked_finger", "play:brew_fang", "play:midnight_toll"]),
            new("Stolen Hour cooked: no Energy, a Hearth place", Deck("stolen_hour", "adders_nip", "crooked_finger"), [], [Tablet()], ["cook:adders_nip", "cook:crooked_finger", "cook:stolen_hour"]),
            new("Bottle Tree ×2 + a Brew: Hexed 2 to all", Deck("bottle_tree", "bottle_tree", "brew_fang"), [], [Tablet(), Tablet()], ["play:bottle_tree", "play:bottle_tree", "play:brew_fang@0"]),
            new("Nail in the Doorpost ×2 on three enemies", Deck("nail_in_the_doorpost", "nail_in_the_doorpost", "crooked_finger"), [], [Tablet(), Tablet(), Tablet()], ["play:nail_in_the_doorpost", "play:nail_in_the_doorpost", "play:crooked_finger@0"]),
            new("Every Pot rite at once: Slow and Steady, Ironwood, Under the Hedge, Never Wash, then a boil", Big("slow_and_steady", "ironwood", "under_the_hedge", "never_wash_the_pot", "adders_nip"), [], [Tablet()], ["play:slow_and_steady", "play:ironwood", "play:under_the_hedge", "play:never_wash_the_pot", "cook:adders_nip", "cook:two_teeth", "cook:two_teeth"]),
        ];
        foreach (var sc in all)
            RunScenario(report, W, sc);
        Write("witch-deep.txt", report);
    }

    // ── the Lieutenant ────────────────────────────────────────────────────────────────────────────────────

    private const string Lt = BnbContent.Converter.Lieutenant.LieutenantCharacter.Id;
    private const string LtAuthority = BnbContent.Converter.Lieutenant.LieutenantKeywords.Authority;

    private static Run StartLt(StringBuilder report, string[] deck, string[] relics, (string, int)[] hero, params Member[] members)
    {
        var (play, session, _) = FightProbe.Start(Probe(9, hero, members), deck, 80, character: Lt, relics: relics);
        var run = new Run(play, session, report);
        run.Answer();
        return run;
    }

    [Fact]
    public void Lieutenant_cards()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        foreach (var id in BnbContent.Converter.Lieutenant.LieutenantCards.All().Select(c => c.Id))
        {
            report.AppendLine($"== {id} · {Name(id)} — {Text(id)}");
            string[] Hand() => [id, "lt_watch_cut", "lt_buckler_up", "lt_watch_cut", "lt_buckler_up"];
            PlayInSetup(report, "fresh, one quiet enemy",
                () => StartLt(report, Hand(), [], [], Tablet(400)), _ => { }, id);
            PlayInSetup(report, "Authority 3, Strength 2; New Stripes: Open Guard 1 and a Challenge on the biter",
                () => StartLt(report, [id, "lt_new_stripes", "lt_watch_cut", "lt_buckler_up", "lt_buckler_up"], [],
                    [(LtAuthority, 3), ("strength", 2)], Seal(300)),
                run => run.PlayCard("lt_new_stripes"), id);
            PlayInSetup(report, "two enemies, turn 2 after a bite (HP lost last phase), Authority 2",
                () => StartLt(report, Hand(), [], [(LtAuthority, 2)], Seal(300), Tablet(300)),
                run => run.EndTurn(), id);
            report.AppendLine();
        }
        Write("lt-cards.txt", report);
    }

    // The text a card is written with against the text the game shows (card_texts.json may shorten it): every number
    // the long text names should still be in the short one — a mismatch is a stale text on one side.
    [Fact]
    public void Text_numbers_agree()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        IEnumerable<CardAuthoring.BnbCard> cards =
        [
            .. ZlCards.All(), .. WitchCards.All(), .. BnbContent.Converter.Lieutenant.LieutenantCards.All(),
            .. BnbContent.Converter.Cards.FinalCards.General(),
        ];
        static List<string> Numbers(string t) => [.. System.Text.RegularExpressions.Regex.Matches(t, @"\d+").Select(m => m.Value).Order()];
        foreach (var card in cards)
        {
            var shown = Text(card.Id);
            var a = Numbers(card.Text);
            var b = Numbers(shown);
            if (!a.SequenceEqual(b))
                report.AppendLine($"{card.Id}\n   code:  {card.Text.Replace('\n', ' ')}\n   shown: {shown}");
        }
        Write("text-numbers.txt", report);
    }

    [Fact]
    public void Lieutenant_combinations()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        const string L = Lt;
        const string A = LtAuthority;
        string[] D(params string[] cards) => [.. cards, .. Enumerable.Repeat("lt_buckler_up", Math.Max(0, 5 - cards.Length))];
        Scenario[] all =
        [
            new("First Orders, then Watch Cut: kept", D("lt_first_orders", "lt_watch_cut"), [], [Tablet()], ["play:lt_first_orders", "play:lt_watch_cut"], Health: 80),
            new("First Orders+, then Watch Cut: 1 Authority and 3 Block", D("lt_first_orders+", "lt_watch_cut"), [], [Tablet()], ["play:lt_first_orders+", "play:lt_watch_cut"], Health: 80),
            new("Roll Call, then a Deed and a Working", D("lt_roll_call", "lt_watch_cut", "lt_buckler_up"), [], [Tablet()], ["play:lt_roll_call", "play:lt_watch_cut", "play:lt_buckler_up"], Health: 80),
            new("Last Bell at 3 Energy, ending on exactly 0", D("lt_last_bell", "lt_watch_cut", "lt_buckler_up"), [], [Tablet()], ["play:lt_last_bell", "play:lt_watch_cut", "play:lt_buckler_up", "end"], Health: 80, Energy: 3),
            new("Against the Wall + two Buckler Up: 17 Block at the end", D("lt_against_the_wall", "lt_buckler_up", "lt_buckler_up"), [], [Tablet()], ["play:lt_against_the_wall", "play:lt_buckler_up", "play:lt_buckler_up", "end"], Health: 80),
            new("Double File: Deeds on two enemies", D("lt_double_file", "lt_watch_cut", "lt_watch_cut"), [], [Tablet(), Tablet()], ["play:lt_double_file", "play:lt_watch_cut@0", "play:lt_watch_cut@1"], Health: 80),
            new("Hold the Breach + Gird: Open Guard and 8 Block", D("lt_mind_the_gap", "lt_buckle", "lt_buckler_up"), [], [Tablet()], ["play:lt_mind_the_gap", "play:lt_buckle", "play:lt_buckler_up", "end"], Health: 80),
            new("Cadence, then exactly two cards", D("lt_cadence", "lt_watch_cut", "lt_buckler_up"), [], [Tablet()], ["play:lt_cadence", "play:lt_watch_cut", "play:lt_buckler_up", "end"], Health: 80),
            new("Cadence, then three cards: fails", D("lt_cadence", "lt_watch_cut", "lt_buckler_up", "lt_buckler_up"), [], [Tablet()], ["play:lt_cadence", "play:lt_watch_cut", "play:lt_buckler_up", "play:lt_buckler_up", "end"], Health: 80),
            new("Standing Orders, next turn opens with a Deed", D("lt_no_excuses", "lt_watch_cut", "lt_watch_cut"), [], [Tablet()], ["play:lt_no_excuses", "end", "play:lt_watch_cut"], Health: 80),
            new("No Surrender + New Stripes' Open Guard + Gatehouse Block vs a biter", D("lt_no_surrender", "lt_new_stripes", "lt_gatehouse"), [], [Seal()], ["play:lt_new_stripes", "play:lt_no_surrender", "play:lt_gatehouse", "end"], Health: 80),
            new("Marked Man, then Pike Butt (two hits): kept", D("lt_marked_man", "lt_pike_butt"), [], [Tablet()], ["play:lt_marked_man", "play:lt_pike_butt"], Health: 80),
            new("Arrest a weak enemy, kill it next turn", D("lt_arrest", "lt_watch_cut", "lt_watch_cut"), [], [Tablet(14), Tablet()], ["play:lt_arrest@0", "end", "play:lt_watch_cut@0"], Health: 80),
            new("Gauntlet, then Overhand for 14", D("lt_gauntlet", "lt_overhand"), [], [Tablet()], ["play:lt_gauntlet", "play:lt_overhand"], Health: 80),
            new("Pursuit: a Deed this turn and next", D("lt_pursuit", "lt_watch_cut", "lt_watch_cut"), [], [Tablet()], ["play:lt_pursuit", "play:lt_watch_cut", "end", "play:lt_watch_cut"], Health: 80),
            new("No Running on a guarded enemy, then a Deed that hurts it", D("lt_no_running", "lt_pike_butt", "lt_watch_cut"), [], [Tablet()], ["end", "play:lt_no_running", "play:lt_pike_butt"], Health: 80),
            new("Second Blade, then another Deed", D("lt_second_blade", "lt_watch_cut"), [], [Tablet()], ["play:lt_second_blade", "play:lt_watch_cut"], Health: 80),
            new("Testimony, then First Orders and a Deed", D("lt_testimony", "lt_first_orders", "lt_watch_cut"), [], [Tablet()], ["play:lt_testimony", "play:lt_first_orders", "play:lt_watch_cut"], Health: 80),
            new("Black Gauntlet: survive its attack, then hit it", D("lt_black_gauntlet", "lt_gatehouse", "lt_watch_cut"), [], [Seal()], ["play:lt_black_gauntlet", "play:lt_gatehouse", "end", "play:lt_watch_cut"], Health: 80),
            new("Succession: a kept Challenge lays a new one", D("lt_succession", "lt_new_stripes", "lt_watch_cut", "lt_watch_cut"), [], [Tablet(), Tablet()], ["play:lt_succession", "play:lt_new_stripes@0", "play:lt_watch_cut@0", "play:lt_watch_cut@1"], Health: 80),
            new("Redress: New Stripes copied, both kept", D("lt_new_stripes", "lt_redress", "lt_watch_cut", "lt_watch_cut"), [], [Tablet(), Tablet()], ["play:lt_new_stripes@0", "play:lt_redress", "play:lt_watch_cut@0", "play:lt_watch_cut@1"], Health: 80),
            new("Remand: New Stripes survives its deadline", D("lt_new_stripes", "lt_remand", "lt_watch_cut"), [], [Seal()], ["play:lt_new_stripes", "play:lt_remand", "end", "play:lt_watch_cut"], Hero: [(A, 2)], Health: 80),
            new("Witness: the Deed on another enemy counts", D("lt_new_stripes", "lt_witness", "lt_watch_cut"), [], [Tablet(), Tablet()], ["play:lt_new_stripes@0", "play:lt_witness", "play:lt_watch_cut@1"], Health: 80),
            new("Chain of Command: two Orders, both kept", D("lt_chain_of_command", "lt_first_orders", "lt_roll_call", "lt_watch_cut", "lt_buckler_up"), [], [Tablet()], ["play:lt_chain_of_command", "play:lt_first_orders", "play:lt_roll_call", "play:lt_watch_cut", "play:lt_buckler_up", "end"], Health: 80),
            new("Reprimand lets the Order fail now (Torn Standard: +1 Strength)", D("lt_first_orders", "lt_reprimand"), ["lt_relic_torn_standard"], [Tablet()], ["play:lt_first_orders", "play:lt_reprimand"], Health: 80),
            new("Insubordination abandons the Order: hits twice", D("lt_first_orders", "lt_insubordination"), [], [Tablet()], ["play:lt_first_orders", "play:lt_insubordination"], Health: 80),
            new("Field Pardon keeps an Order and a Challenge", D("lt_first_orders", "lt_new_stripes", "lt_field_pardon"), [], [Tablet()], ["play:lt_first_orders", "play:lt_new_stripes", "play:lt_field_pardon"], Health: 80),
            new("Riposte + Dare: the Challenged attacker is struck back", D("lt_riposte", "lt_dare"), [], [Seal()], ["play:lt_riposte", "play:lt_dare", "end"], Hero: [("strength", 2)], Health: 80),
            new("Two Scars, hurt: 4 Strength?", D("lt_scar", "lt_scar"), [], [Seal()], ["play:lt_scar", "play:lt_scar", "end"], Health: 80),
            new("Two Broken Nose, Open Guard hurt: 4 Authority?", D("lt_broken_nose", "lt_broken_nose", "lt_new_stripes"), [], [Seal()], ["play:lt_broken_nose", "play:lt_broken_nose", "play:lt_new_stripes", "end"], Health: 80),
            new("Two Under the Colours, then an Order kept", D("lt_under_the_colours", "lt_under_the_colours", "lt_first_orders", "lt_watch_cut"), [], [Tablet()], ["play:lt_under_the_colours", "play:lt_under_the_colours", "play:lt_first_orders", "play:lt_watch_cut"], Health: 80),
            new("Two Rising Star, spend the last Authority (Signal)", D("lt_rising_star", "lt_rising_star", "lt_signal"), [], [Tablet()], ["play:lt_rising_star", "play:lt_rising_star", "play:lt_signal"], Health: 80, Energy: 3),
            new("Authority cap 6: a payoff at 6 is lost", D("lt_first_orders", "lt_watch_cut"), [], [Tablet()], ["play:lt_first_orders", "play:lt_watch_cut"], Hero: [(A, 6)], Health: 80),
            new("Commission: cap 8", D("lt_first_orders", "lt_watch_cut"), ["lt_relic_commission"], [Tablet()], ["play:lt_first_orders", "play:lt_watch_cut"], Hero: [(A, 6)], Health: 80),
        ];
        foreach (var sc in all)
            RunScenario(report, L, sc);
        Write("lt-combos.txt", report);
    }

    [Fact]
    public void Lieutenant_relics()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        const string L = Lt;
        const string A = LtAuthority;
        string[] D(params string[] cards) => [.. cards, .. Enumerable.Repeat("lt_buckler_up", Math.Max(0, 5 - cards.Length))];
        Scenario[] all =
        [
            new("Tin Fife: issuing an Order draws 1, bottoms 1", ["lt_first_orders", "lt_watch_cut", "lt_buckler_up", "lt_buckler_up", "lt_buckler_up", "lt_pike_butt", "lt_pike_butt"], ["lt_relic_tin_fife"], [Tablet()], ["play:lt_first_orders"], Health: 80),
            new("Chipped Buckler: a Deed on a Challenged enemy gives 4 Block", D("lt_marked_man", "lt_watch_cut"), ["lt_relic_chipped_buckler"], [Tablet()], ["play:lt_marked_man", "play:lt_watch_cut"], Health: 80),
            new("Split Chinstrap: Open Guard lapses unspent: draw 1", ["lt_new_stripes", "lt_watch_cut", "lt_buckler_up", "lt_buckler_up", "lt_buckler_up", "lt_pike_butt", "lt_pike_butt"], ["lt_relic_split_chinstrap"], [Tablet()], ["play:lt_new_stripes", "end"], Health: 80),
            new("Sword Knot: spending Strength gives 1 Authority", D("lt_heave"), ["lt_relic_sword_knot"], [Tablet()], ["play:lt_heave"], Hero: [("strength", 3)], Health: 80),
            new("Warrant Cord: a kept Challenge draws 1", ["lt_new_stripes", "lt_watch_cut", "lt_buckler_up", "lt_buckler_up", "lt_buckler_up", "lt_pike_butt", "lt_pike_butt"], ["lt_relic_warrant_cord"], [Tablet()], ["play:lt_new_stripes", "play:lt_watch_cut"], Health: 80),
            new("Parade Spur: Open Guard at turn end, then attacked: 1 Authority", D("lt_new_stripes"), ["lt_relic_parade_spur"], [Seal()], ["play:lt_new_stripes", "end"], Health: 80),
            new("Pay Chest: 3+ Authority at turn end gives 5 Block", D("lt_watch_cut"), ["lt_relic_pay_chest"], [Seal()], ["end"], Hero: [(A, 3)], Health: 80),
            new("Dented Gorget: Open Guard spent, next Deed costs 1 less", D("lt_new_stripes", "lt_watch_cut"), ["lt_relic_dented_gorget"], [Seal()], ["play:lt_new_stripes", "end", "play:lt_watch_cut"], Health: 80),
            new("Torn Standard: a kept Order gives 1 Authority more; a failed one 1 Strength", D("lt_first_orders", "lt_watch_cut", "lt_last_bell"), ["lt_relic_torn_standard"], [Tablet()], ["play:lt_first_orders", "play:lt_watch_cut", "play:lt_last_bell", "end"], Health: 80),
            new("Full Tang: spending Strength deals 6 per Strength to the weakest", D("lt_heave"), ["lt_relic_full_tang"], [Tablet(), Tablet(50)], ["play:lt_heave@0"], Hero: [("strength", 3)], Health: 80),
            new("Scarlet Epaulette: Open Guard gained, next Deed strikes again for half", D("lt_new_stripes", "lt_watch_cut"), ["lt_relic_scarlet_epaulette"], [Tablet()], ["play:lt_new_stripes", "play:lt_watch_cut"], Health: 80),
            new("Lead Knuckles: a Deed with Open Guard may exhaust a card for 8 more", D("lt_new_stripes", "lt_watch_cut"), ["lt_relic_lead_knuckles"], [Tablet()], ["play:lt_new_stripes", "play:lt_watch_cut"], Health: 80),
            new("Iron Shackle: issuing a Challenge may take Open Guard for 2 Doubt", D("lt_marked_man"), ["lt_relic_iron_shackle"], [Tablet()], ["play:lt_marked_man"], Health: 80),
            new("Badge Chain: a kept Challenge's Authority may become Strength", D("lt_new_stripes", "lt_watch_cut"), ["lt_relic_badge_chain"], [Tablet()], ["play:lt_new_stripes", "play:lt_watch_cut"], Health: 80),
            new("Order of the Day: a kept Order makes the next Working cost 1 less", D("lt_first_orders", "lt_watch_cut", "lt_buckler_up"), ["lt_relic_worn_epaulette"], [Tablet()], ["play:lt_first_orders", "play:lt_watch_cut", "play:lt_buckler_up"], Health: 80, Energy: 3),
            new("Promissory Note: after a Strength payment, 1 more for 1 Energy", D("lt_heave"), ["lt_relic_spur_buckle"], [Tablet()], ["play:lt_heave"], Hero: [("strength", 4)], Health: 80, Energy: 3),
            new("Regimental Drum: opens with Open Guard, Authority, Strength", D("lt_watch_cut"), ["lt_relic_regimental_drum"], [Seal()], ["end"], Health: 80),
            new("Commission: Authority cap 8", D("lt_signal"), ["lt_relic_commission"], [Tablet()], ["play:lt_signal"], Hero: [(A, 8)], Health: 80),
            new("Every LT relic at once, a busy turn", D("lt_new_stripes", "lt_first_orders", "lt_heave", "lt_watch_cut", "lt_buckler_up"), ["lt_relic_tin_fife", "lt_relic_chipped_buckler", "lt_relic_split_chinstrap", "lt_relic_sword_knot", "lt_relic_warrant_cord", "lt_relic_parade_spur", "lt_relic_pay_chest", "lt_relic_dented_gorget", "lt_relic_torn_standard", "lt_relic_full_tang", "lt_relic_scarlet_epaulette", "lt_relic_commission", "lt_relic_iron_shackle", "lt_relic_badge_chain", "lt_relic_worn_epaulette", "lt_relic_spur_buckle", "lt_relic_regimental_drum"], [Seal(), Tablet()], ["play:lt_new_stripes@0", "play:lt_first_orders", "play:lt_heave@0", "play:lt_watch_cut@0", "end", "end"], Hero: [("strength", 2)], Health: 80),
        ];
        foreach (var sc in all)
            RunScenario(report, L, sc);
        Write("lt-relics.txt", report);
    }

    // Her promises against what the general pool can do to them.
    [Fact]
    public void Lieutenant_general_combinations()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        const string L = Lt;
        string[] D(params string[] cards) => [.. cards, .. Enumerable.Repeat("lt_buckler_up", Math.Max(0, 5 - cards.Length))];
        Scenario[] all =
        [
            new("New Stripes, then Scattered Notes discards Spiteful Draft: does its Unread hit count?", D("lt_new_stripes", "scattered_notes", "spiteful_draft"), [], [Seal()], ["play:lt_new_stripes", "pick:spiteful_draft", "play:scattered_notes", "end"], Health: 80),
            new("Marked Man, then Blunt Instrument discards Spiteful Draft: two hits in one action", D("lt_marked_man", "blacklisted", "spiteful_draft"), [], [Tablet()], ["play:lt_marked_man", "pick:spiteful_draft", "play:blacklisted"], Health: 80),
            new("Second Blade, then Blunt Instrument discards Spiteful Draft: two Deeds?", D("lt_second_blade", "blacklisted", "spiteful_draft"), [], [Tablet()], ["play:lt_second_blade", "pick:spiteful_draft", "play:blacklisted"], Health: 80),
            new("Marked Man, then Hailstones (two hits, one card)", D("lt_marked_man", "hailstones"), [], [Tablet()], ["play:lt_marked_man", "play:hailstones"], Health: 80),
            new("Second Blade, then Hailstones (two hits, one Deed): not kept", D("lt_second_blade", "hailstones"), [], [Tablet()], ["play:lt_second_blade", "play:hailstones"], Health: 80),
            new("Second Blade, then Thrown Inkpot and Beadle's Cudgel: kept", D("lt_second_blade", "thrown_inkpot", "beadles_cudgel"), [], [Tablet()], ["play:lt_second_blade", "play:thrown_inkpot", "play:beadles_cudgel"], Health: 80),
            new("Gauntlet, then Blunt Instrument (18)", D("lt_gauntlet", "blacklisted", "lt_watch_cut"), [], [Tablet()], ["play:lt_gauntlet", "play:blacklisted"], Health: 80),
            new("Arrest, then Burning Letter finishes it", D("lt_arrest", "smouldering_correspondence"), [], [Tablet(10), Tablet()], ["play:lt_arrest@0", "play:smouldering_correspondence"], Health: 80),
            new("New Stripes, then Record Pyre and Burnt Offering (Pyre's hit is no Deed)", D("lt_new_stripes", "pyre_of_old_records", "burnt_offering"), [], [Seal()], ["play:lt_new_stripes", "play:pyre_of_old_records", "play:burnt_offering", "end"], Health: 80),
            new("Last Bell with Miser's Coffer, 2 Energy left: must fail", D("lt_last_bell", "misers_coffer"), [], [Tablet()], ["play:misers_coffer", "play:lt_last_bell", "end"], Health: 80, Energy: 4),
            new("Scabbard with Miser's Coffer, Energy left: must keep", D("lt_scabbard", "misers_coffer"), [], [Tablet()], ["play:misers_coffer", "play:lt_scabbard", "end"], Health: 80, Energy: 4),
            new("Last Bell with Vigil Lamp, ending on 0", D("lt_last_bell", "vigil_lamp", "lt_watch_cut"), [], [Tablet()], ["play:vigil_lamp", "play:lt_last_bell", "play:lt_watch_cut", "end"], Health: 80, Energy: 3),
            new("Braced Pike, then Recess on it", D("lt_braced_pike", "stay_of_proceedings"), [], [Seal()], ["play:lt_braced_pike", "play:stay_of_proceedings", "end", "end"], Health: 80),
            new("Dare, then Recess on it", D("lt_dare", "stay_of_proceedings"), [], [Seal()], ["play:lt_dare", "play:stay_of_proceedings", "end", "end"], Health: 80),
            new("New Stripes, then Recess: does the deadline still come?", D("lt_new_stripes", "stay_of_proceedings"), [], [Seal()], ["play:lt_new_stripes", "play:stay_of_proceedings", "end", "end"], Health: 80),
            new("Escalation on a Challenged, Doubted enemy", D("lt_new_stripes", "seed_of_misgiving", "compounded_grievance"), [], [Seal()], ["play:lt_new_stripes", "play:seed_of_misgiving", "play:compounded_grievance"], Health: 80),
            new("Against the Wall with Waxen Surety only: Ward Wax is no Block", D("lt_against_the_wall", "waxen_surety+", "waxen_surety+"), [], [Tablet()], ["play:lt_against_the_wall", "play:waxen_surety+", "play:waxen_surety+", "end"], Health: 80),
            new("Gatehouse with Ward Wax soaking the bite", D("lt_gatehouse", "waxen_surety+", "waxen_surety+"), [], [Seal()], ["play:lt_gatehouse", "play:waxen_surety+", "play:waxen_surety+", "end"], Health: 80),
            new("Cadence, then Last Ember replays an Exhausted card: two more cards played?", D("lt_cadence", "burnt_offering", "last_ember", "lt_watch_cut"), [], [Tablet()], ["play:lt_cadence", "pick:lt_watch_cut", "play:burnt_offering", "play:last_ember", "end"], Health: 80),
            new("Counterfeit copies First Orders: two Orders laid", D("moonlit_counterfeit", "lt_first_orders", "lt_watch_cut"), [], [Tablet()], ["pick:lt_first_orders", "play:moonlit_counterfeit", "play:lt_first_orders", "play:lt_first_orders", "play:lt_watch_cut", "end"], Health: 80),
            new("Standing Orders, next turn opens with Thrown Inkpot (a general Deed)", D("lt_no_excuses", "lt_buckler_up", "lt_buckler_up", "lt_buckler_up", "lt_buckler_up", "thrown_inkpot", "lt_buckler_up", "lt_buckler_up", "lt_buckler_up", "lt_buckler_up"), [], [Tablet()], ["play:lt_no_excuses", "end", "play:thrown_inkpot"], Health: 80),
            new("Witness: Burning Letter on two enemies, Challenge on one", D("lt_new_stripes", "lt_witness", "smouldering_correspondence"), [], [Tablet(), Tablet()], ["play:lt_new_stripes@0", "play:lt_witness", "play:smouldering_correspondence"], Health: 80),
            new("Execution Seal-Shard: first Watch Cut +4", D("lt_watch_cut", "lt_watch_cut"), ["execution_seal_shard"], [Tablet()], ["play:lt_watch_cut", "play:lt_watch_cut", "end", "play:lt_watch_cut"], Health: 80),
            new("Conclusion Leaf: a Deed last, next turn's first Deed +8", D("lt_watch_cut", "lt_watch_cut"), ["conclusion_leaf"], [Tablet()], ["play:lt_watch_cut", "end", "play:lt_watch_cut", "play:lt_watch_cut"], Health: 80),
            new("Execution Seal-Shard: first Thrown Inkpot +4", D("thrown_inkpot", "thrown_inkpot"), ["execution_seal_shard"], [Tablet()], ["play:thrown_inkpot", "play:thrown_inkpot"], Health: 80),
            new("Execution Seal-Shard + New Stripes' Strength: Watch Cut", D("lt_new_stripes", "lt_watch_cut", "lt_watch_cut"), ["execution_seal_shard"], [Tablet()], ["play:lt_new_stripes", "play:lt_watch_cut"], Health: 80),
            new("Execution Seal-Shard: Inkpot, a draw, Inkpot again: only the first +4", D("thrown_inkpot", "lamplit_study", "thrown_inkpot", "lt_buckler_up", "lt_buckler_up", "lt_buckler_up", "lt_buckler_up"), ["execution_seal_shard"], [Tablet()], ["play:thrown_inkpot", "play:lamplit_study", "play:thrown_inkpot"], Health: 80),
            new("Conclusion Leaf: a Working that draws mid-turn pays nothing yet", D("lamplit_study", "lt_watch_cut", "lt_buckler_up", "lt_buckler_up", "lt_buckler_up", "lt_buckler_up", "lt_buckler_up"), ["conclusion_leaf"], [Tablet()], ["play:lt_watch_cut", "play:lamplit_study", "end"], Health: 80),
            new("Iron Prayer Bead: first Deed at the biter +4", D("lt_watch_cut", "lt_watch_cut"), ["iron_prayer_bead"], [Seal()], ["play:lt_watch_cut", "play:lt_watch_cut"], Health: 80),
        ];
        foreach (var sc in all)
            RunScenario(report, L, sc);
        foreach (var sc in new Scenario[]
                 {
                     new("APPRENTICE: Execution Seal-Shard, Watch Cut", D("lt_watch_cut", "lt_watch_cut"), ["execution_seal_shard"], [Tablet()], ["play:lt_watch_cut", "play:lt_watch_cut"], Health: 80),
                     new("APPRENTICE: Execution Seal-Shard, Thrown Inkpot", D("thrown_inkpot", "thrown_inkpot"), ["execution_seal_shard"], [Tablet()], ["play:thrown_inkpot", "play:thrown_inkpot"], Health: 80),
                 })
            RunScenario(report, BnbContent.Converter.Apprentice.ApprenticeCharacter.Id, sc);
        Write("lt-general-combos.txt", report);
    }

    [Fact]
    public void Lieutenant_general()
    {
        if (OutDir is null)
            return;
        GeneralCardsFor("lt-general-cards.txt",
            (report, id) => StartLt(report, [id, "lt_new_stripes", "lt_watch_cut", "lt_buckler_up", "lt_first_orders"], [],
                [(LtAuthority, 2)], Seal(), Tablet()),
            run => run.PlayCard("lt_new_stripes"));
        GeneralRelicsFor("lt-general-relics.txt", Lt, [.. BnbContent.Converter.Lieutenant.LieutenantCards.StarterDeck], 80, cook: false);
    }

    // ── the Bureaucrat (bureaucrat_master.md v2) ───────────────────────────────────────────────────────────

    private const string Bu = BnbContent.Converter.Bureaucrat.BuCharacter.Id;

    private static Run StartBu(StringBuilder report, string[] deck, string[] relics, (string, int)[] hero, params Member[] members)
    {
        var (play, session, _) = FightProbe.Start(Probe(9, hero, members), deck, 70, character: Bu, relics: relics);
        var run = new Run(play, session, report);
        run.Answer();
        return run;
    }

    private static string BuBoxCard(FormBox box) => box.Kind switch
    {
        FormBoxKind.Played when box.Tag?.value == CardAuthoring.DeedTag => "bu_paper_cut",
        FormBoxKind.Played => "bu_under_the_desk",
        FormBoxKind.Exhausted => "bu_weeding",
        FormBoxKind.OpponentStatus => "bu_privy_seal",
        _ => "bu_postscript",
    };

    // Five cards for the hand and five Wax Jack+ left in the draw pile, so a draw shows what it drew. FightProbe always
    // shuffles with seed 1: of ten cards the even places come to the opening hand.
    private static string[] WithDrawPile(params string[] hand) =>
        [.. hand.SelectMany(card => new[] { card, "bu_wax_jack+" })];

    [Fact]
    public void Bureaucrat_cards()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        foreach (var id in BnbContent.Converter.Bureaucrat.BuCards.All().Where(c => c.Form is null).Select(c => c.Id))
        {
            report.AppendLine($"== {id} · {Name(id)} — {Text(id)}");
            PlayInSetup(report, "fresh, one quiet enemy, Chit (Working, Deed, Deed) on the desk; five Wax Jack+ to draw",
                () => StartBu(report, [.. WithDrawPile(id, "bu_paper_cut", "bu_under_the_desk", "bu_paper_cut", "bu_under_the_desk"), "bu_form_chit"], [],
                    [], Tablet(400)), _ => { }, id);
            PlayInSetup(report, "Paperwork 5, Seal 2, Doubt 2, Ratified 1 on the biter; Memorandum (Any ×4); a Red Tape in hand",
                () => StartBu(report, [.. WithDrawPile(id, "red_tape", "bu_paper_cut", "bu_under_the_desk", "bu_adjournment"), "bu_form_memorandum"], [],
                    [], Seal(300, ("paperwork", 5), ("seal", 2), ("doubt", 2), ("ratified", 1))),
                run => run.PlayCard("bu_adjournment"), id);
            PlayInSetup(report, "two enemies, turn 2 after a bite, Affidavit (Working, Archive, Deed)",
                () => StartBu(report, [id, "bu_paper_spike", "bu_paper_cut", "bu_under_the_desk", "red_tape", "bu_form_affidavit"], [],
                    [], Seal(300), Tablet(300)),
                run => run.EndTurn(), id);
            report.AppendLine();
        }
        Write("bu-cards.txt", report);
    }

    // Every form, base and improved, filled in box by box with the card each box asks for.
    [Fact]
    public void Bureaucrat_forms()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        foreach (var form in BnbContent.Converter.Bureaucrat.BuCards.All().Where(c => c.Form is not null))
        {
            var boxes = form.Form!.Boxes;
            var cards = boxes.Select(BuBoxCard).ToList();
            var deck = cards.Concat(Enumerable.Repeat("red_tape", 1)).Concat(Enumerable.Repeat("bu_under_the_desk", Math.Max(0, 4 - cards.Count)))
                .Append(form.Id).ToArray();
            var steps = new List<string>();
            foreach (var card in cards)
            {
                if (card == "bu_weeding")
                    steps.Add("pick:red_tape");
                steps.Add($"play:{card}");
            }
            RunScenario(report, Bu, new Scenario($"{form.Id}: {form.RulesText}", deck, [], [Seal(300, ("paperwork", 4))], [.. steps]));
        }
        Write("bu-forms.txt", report);
    }

    [Fact]
    public void Bureaucrat_relics()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        string[] D(params string[] cards) => [.. cards, .. Enumerable.Repeat("bu_under_the_desk", Math.Max(0, 5 - cards.Length))];
        Scenario[] all =
        [
            new("Blotting Sand: an Approval gives 4 Block", D("bu_paper_cut", "bu_paper_cut", "bu_form_day_sheet"), ["bu_relic_blotting_sand"], [Tablet()], ["play:bu_paper_cut", "play:bu_paper_cut"]),
            new("Inkstand: 3 Paperwork on every enemy at the start", D("bu_paper_cut", "bu_form_day_sheet"), ["bu_relic_inkstand"], [Tablet(), Seal()], ["end"]),
            new("Letter Opener: Archiving a Junk draws 1", [.. D("bu_weeding", "red_tape", "bu_form_day_sheet"), "bu_paper_cut", "bu_paper_cut", "bu_paper_cut"], ["bu_relic_letter_opener"], [Tablet()], ["pick:red_tape", "play:bu_weeding"]),
            new("Rubber Stamp: the first card stamps any box", D("bu_under_the_desk", "bu_paper_cut", "bu_form_day_sheet"), ["bu_relic_rubber_stamp"], [Tablet()], ["play:bu_under_the_desk", "play:bu_paper_cut"]),
            new("Carbon Paper: the next form starts stamped", D("bu_paper_cut", "bu_paper_cut", "bu_form_day_sheet", "bu_form_day_sheet"), ["bu_relic_carbon_paper"], [Tablet()], ["play:bu_paper_cut", "play:bu_paper_cut", "end"]),
            new("Signet Ring: a Ratify draws 1", ["bu_privy_seal", "bu_paper_cut", "bu_under_the_desk", "bu_under_the_desk", "bu_under_the_desk", "bu_paper_cut", "bu_form_charge_sheet"], ["bu_relic_signet_ring"], [Tablet()], ["play:bu_privy_seal"]),
            new("Pending Tray: a Queued card resolving gives 3 Block", D("bu_adjournment", "bu_form_chit"), ["bu_relic_pending_tray"], [Tablet()], ["play:bu_adjournment", "end"]),
            new("Ear Trumpet: 1 Doubt on an enemy that intends to attack", D("bu_paper_cut", "bu_form_day_sheet"), ["bu_relic_ear_trumpet"], [Tablet(), Seal()], ["end"]),
            new("Seal Press: Ratified at 2 Seal", D("bu_sealing_wax", "bu_paper_cut", "bu_form_chit"), ["bu_relic_seal_press"], [Tablet()], ["play:bu_sealing_wax", "play:bu_paper_cut"]),
            new("Double Entry: a 4-box form makes Paperwork hit twice", D("bu_postscript", "bu_paper_cut", "bu_under_the_desk", "bu_paper_cut", "bu_form_declaration"), ["bu_relic_double_entry"], [Tablet()], ["play:bu_paper_cut", "play:bu_postscript", "play:bu_paper_cut", "play:bu_under_the_desk"], Hero: []),
            new("Night Porter: the oldest Queued card resolves at turn end (its Block takes the bite)", D("bu_adjournment", "bu_form_chit"), ["bu_relic_night_porter"], [Seal()], ["play:bu_adjournment", "end"]),
            new("Dead Letter Box: an Archive deals 3 to every enemy", D("bu_weeding", "red_tape", "bu_form_day_sheet"), ["bu_relic_dead_letter_box"], [Tablet(), Seal()], ["pick:red_tape", "play:bu_weeding"]),
            new("Clerk's Bonus: an Approval gives 1 Energy", D("bu_paper_cut", "bu_paper_cut", "bu_form_day_sheet", "bu_form_chit"), ["bu_relic_clerks_bonus"], [Tablet()], ["play:bu_under_the_desk", "play:bu_paper_cut", "play:bu_paper_cut"], Energy: 3),
            new("Express Lane: one box fewer, and no Paperwork hit", D("bu_postscript", "bu_paper_cut", "bu_form_day_sheet"), ["bu_relic_express_lane"], [Tablet()], ["play:bu_postscript", "play:bu_paper_cut"]),
            new("Burn Bag: an Archive draws 1; Red Tape at turn end", D("bu_weeding", "red_tape", "bu_form_day_sheet"), ["bu_relic_burn_bag"], [Tablet()], ["pick:red_tape", "play:bu_weeding", "end"]),
            new("Ticket Roll: a Queued card resolves twice; 4 cards drawn", D("bu_deferred_payment", "bu_form_day_sheet"), ["bu_relic_ticket_roll"], [Tablet()], ["play:bu_deferred_payment", "end"]),
            new("Witness Box: Doubt halves attacks; enemies lose Doubt at their turn end", D("bu_caveat", "bu_form_day_sheet"), ["bu_relic_witness_box"], [Seal()], ["play:bu_caveat", "end"]),
            new("Lead Seal: 2 Ratified, no stamp", D("bu_privy_seal", "bu_form_charge_sheet"), ["bu_relic_lead_seal"], [Tablet()], ["play:bu_privy_seal"]),
        ];
        foreach (var sc in all)
            RunScenario(report, Bu, sc);
        Write("bu-relics.txt", report);
    }

    [Fact]
    public void Bureaucrat_combinations()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        string[] D(params string[] cards) => [.. cards, .. Enumerable.Repeat("bu_under_the_desk", Math.Max(0, 5 - cards.Length))];
        Scenario[] all =
        [
            new("Embossing: three Seals in one card Ratify on the third hit and stamp a box", D("bu_embossing", "bu_form_chit"), [], [Tablet()], ["play:bu_embossing"]),
            new("Grand Ledger + Testimonial: Paperwork hits twice", D("bu_grand_ledger", "bu_ream", "bu_under_the_desk", "bu_under_the_desk", "bu_under_the_desk", "bu_form_testimonial"), [], [Tablet()], ["play:bu_grand_ledger", "play:bu_ream", "play:bu_under_the_desk", "play:bu_under_the_desk", "play:bu_under_the_desk"]),
            new("Endless Suit: every Approval adds Paperwork", D("bu_endless_suit", "bu_paper_cut", "bu_paper_cut", "bu_form_day_sheet"), [], [Tablet(), Seal()], ["play:bu_endless_suit", "play:bu_paper_cut", "play:bu_paper_cut"]),
            new("Blanket Approval stops the turn", D("bu_blanket_approval", "bu_paper_cut", "bu_form_memorandum"), [], [Tablet()], ["play:bu_blanket_approval", "play:bu_paper_cut", "end"]),
            new("Paperweight + Reschedule twice: the first form comes back with its stamp", D("bu_paperweight", "bu_under_the_desk", "bu_reschedule", "bu_reschedule", "bu_form_testimonial", "bu_form_testimonial"), [], [Tablet()], ["play:bu_paperweight", "play:bu_under_the_desk", "play:bu_reschedule", "play:bu_reschedule"]),
            new("Diary Entry: Queued, stamps twice next turn", D("bu_diary_entry", "bu_form_testimonial", "bu_form_testimonial"), [], [Tablet()], ["play:bu_diary_entry", "end"]),
            new("Pigeonhole: Queue a Paper Cut for 0", D("bu_pigeonhole", "bu_paper_cut", "bu_form_day_sheet", "bu_form_day_sheet"), [], [Tablet()], ["play:bu_pigeonhole", "end"]),
            new("Waiting Bench + Late Sitting: three cards Queued, one refunded", D("bu_late_sitting", "bu_waiting_bench", "bu_paper_cut", "bu_paper_cut", "bu_under_the_desk", "bu_form_day_sheet"), [], [Tablet()], ["play:bu_late_sitting", "play:bu_waiting_bench", "end"]),
            new("Carry Forward: a card Queued at turn end", D("bu_carry_forward", "bu_paper_cut", "bu_form_day_sheet", "bu_form_day_sheet"), [], [Tablet()], ["play:bu_carry_forward", "end"]),
            new("Clearance: every Queued card now", D("bu_adjournment", "bu_deferred_payment", "bu_clearance", "bu_form_memorandum"), [], [Tablet()], ["play:bu_adjournment", "play:bu_deferred_payment", "play:bu_clearance"]),
            new("Out-Tray: a resolution hits a random enemy", D("bu_out_tray", "bu_agenda", "bu_form_day_sheet"), [], [Tablet(), Seal()], ["play:bu_out_tray", "play:bu_agenda", "end"]),
            new("Records Room + Clean Desk: every card Archived gives Block", D("bu_records_room", "bu_clean_desk", "red_tape", "bu_paper_cut", "bu_form_affidavit"), [], [Tablet()], ["play:bu_records_room", "play:bu_clean_desk"]),
            new("Muniment Room: the Archived card comes back", D("bu_muniment_room", "bu_weeding", "bu_paper_cut", "bu_form_day_sheet"), [], [Tablet()], ["play:bu_muniment_room", "pick:bu_paper_cut", "play:bu_weeding", "end"]),
            new("Strongroom + Disposal Order: Junk Archived for Energy", D("bu_strongroom", "bu_disposal_order", "red_tape", "red_tape", "bu_form_licence"), [], [Tablet()], ["play:bu_strongroom", "play:bu_disposal_order"], Energy: 3),
            new("Incinerator: Junk burned for damage", D("bu_incinerator", "red_tape", "red_tape", "bu_form_licence"), [], [Tablet(), Seal()], ["play:bu_incinerator"]),
            new("Paper Mill: Duplicate Copies stamp Any boxes", D("bu_paper_mill", "bu_form_memorandum", "bu_form_memorandum"), [], [Tablet()], ["play:bu_paper_mill", "end"]),
            new("Demurrer + Dissenting Opinion against a biter with Doubt", D("bu_demurrer", "bu_dissenting_opinion", "bu_hearsay", "bu_form_day_sheet"), [], [Seal()], ["play:bu_demurrer", "play:bu_dissenting_opinion", "play:bu_hearsay", "end"]),
            new("Reasonable Doubt: Deep Doubt at 3", D("bu_reasonable_doubt", "bu_point_of_order", "bu_form_day_sheet"), [], [Seal()], ["play:bu_reasonable_doubt", "play:bu_point_of_order", "end"]),
            new("The Doorkeeper: a 3-Doubt attack deals 0", D("bu_the_doorkeeper", "bu_point_of_order", "bu_form_day_sheet"), [], [Seal()], ["play:bu_the_doorkeeper", "play:bu_point_of_order", "end"]),
            new("Fresh Wax: Deeds on a Ratified enemy add Seal", D("bu_fresh_wax", "bu_privy_seal", "bu_paper_cut", "bu_paper_cut", "bu_form_chit"), [], [Tablet()], ["play:bu_fresh_wax", "play:bu_privy_seal", "play:bu_paper_cut", "play:bu_paper_cut"]),
            new("Royal Assent and Proclamation over two enemies", D("bu_endorsement", "bu_royal_assent", "bu_proclamation", "bu_form_mandate"), [], [Tablet(), Tablet()], ["play:bu_endorsement", "play:bu_royal_assent", "play:bu_proclamation"]),
            new("Indenture: tomorrow's form comes up at once", ["bu_under_the_desk", "bu_weeding", "red_tape", "bu_privy_seal", "bu_paper_cut", "bu_form_indenture", "bu_form_day_sheet"], [], [Tablet()], ["play:bu_under_the_desk", "pick:red_tape", "play:bu_weeding", "play:bu_privy_seal", "play:bu_paper_cut"]),
            new("Annual Return goes back into the form deck", D("bu_paper_cut", "bu_under_the_desk", "bu_paper_cut", "bu_under_the_desk", "bu_paper_cut", "bu_form_annual_return"), [], [Tablet()], ["play:bu_paper_cut", "play:bu_under_the_desk", "play:bu_paper_cut", "play:bu_under_the_desk", "play:bu_paper_cut"]),
        ];
        foreach (var sc in all)
            RunScenario(report, Bu, sc);
        Write("bu-combos.txt", report);
    }

    [Fact]
    public void Bureaucrat_general()
    {
        if (OutDir is null)
            return;
        GeneralCardsFor("bu-general-cards.txt",
            (report, id) => StartBu(report, [id, "bu_paper_cut", "bu_under_the_desk", "bu_permit_a38", "bu_paper_cut", "bu_form_memorandum"],
                [], [], Seal(), Tablet()),
            run => run.PlayCard("bu_permit_a38"));
        GeneralRelicsFor("bu-general-relics.txt", Bu, [.. BnbContent.Converter.Bureaucrat.BuCards.StarterDeck], 70, cook: false);
    }

    // ── Wê ───────────────────────────────────────────────────────────────────────────────────────────────

    private const string We = BnbContent.Converter.We.WeCharacter.Id;

    // Five cards for the hand and five Huddle+ left in the draw pile (seed 1 deals the even places).
    private static string[] WeDrawPile(params string[] hand) => [.. hand.SelectMany(card => new[] { card, "we_huddle+" })];

    [Fact]
    public void We_cards()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        foreach (var id in BnbContent.Converter.We.WeCards.All().Select(c => c.Id))
        {
            report.AppendLine($"== {id} · {Name(id)} — {Text(id)}");
            PlayInSetup(report, "fresh: 70 HP, 5 bats, one quiet enemy; five Huddle+ to draw",
                () => Start(report, We, WeDrawPile(id, "we_bite", "we_huddle", "we_bite", "we_huddle"), [], 70, Tablet(400)), _ => { }, id);
            PlayInSetup(report, "hurt: 40 HP (3 bats, front 12), 3 Shades, against the biter",
                () => StartWe(report, WeDrawPile(id, "we_bite", "we_huddle", "we_flurry", "we_huddle"), [], 40, [("we_shades", 3)], Seal(300)),
                _ => { }, id);
            PlayInSetup(report, "15 Surplus banked at full HP, two enemies, turn 2 after a bite",
                () => Start(report, We, [id, "we_homing", "we_homing", "we_homing", "we_bite"], [], 70, Seal(300), Tablet(300)),
                run =>
                {
                    run.PlayCard("we_homing");
                    run.PlayCard("we_homing");
                    run.PlayCard("we_homing");
                    run.EndTurn();
                }, id);
            report.AppendLine();
        }
        Write("we-cards.txt", report);
    }

    private static Run StartWe(StringBuilder report, string[] deck, string[] relics, int health, (string Status, int Stacks)[] hero,
        params Member[] members)
    {
        var (play, session, _) = FightProbe.Start(Probe(9, hero, members), deck, health, character: We, relics: relics);
        var run = new Run(play, session, report);
        run.Answer();
        return run;
    }

    [Fact]
    public void We_relics()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        string[] D(params string[] cards) => [.. cards, .. Enumerable.Repeat("we_huddle", Math.Max(0, 5 - cards.Length))];
        string[] Big(params string[] cards) => [.. cards.SelectMany(c => new[] { c, "we_huddle" })];
        Scenario[] all =
        [
            new("Night Perch: a bat dies, 5 Block", D("we_shedding"), ["we_relic_night_perch"], [Tablet()], ["play:we_shedding"]),
            new("Copper Fang: Bite and Flurry +3", D("we_bite", "we_flurry", "we_nip"), ["we_relic_copper_fang"], [Tablet()], ["play:we_bite", "play:we_flurry", "play:we_nip"]),
            new("Bone Whistle: no bat missing at turn start, 3 Block", D("we_bite"), ["we_relic_bone_whistle"], [Tablet()], ["end"]),
            new("Bone Whistle: a bat missing, nothing", D("we_bite"), ["we_relic_bone_whistle"], [Tablet()], ["end"], Health: 50),
            new("Cracked Bowl: the pool holds 30", D("we_homing", "we_homing", "we_homing", "we_homing", "we_homing"), ["we_relic_cracked_bowl"], [Tablet()], ["play:we_homing", "play:we_homing", "play:we_homing", "play:we_homing", "play:we_homing"]),
            new("Mourning Veil: a bat dies, 2 Shades", D("we_shedding"), ["we_relic_mourning_veil"], [Tablet()], ["play:we_shedding"]),
            new("Ram's-Horn Drum: a bat comes back, draw 1 (52 HP: 4 bats, 4 cards, 4 left to draw)", WeDrawPile("we_homing", "we_bite", "we_huddle", "we_huddle"), ["we_relic_rams_horn_drum"], [Tablet()], ["play:we_homing"], Health: 52),
            new("Owl Feather: Take Wing costs 5", D("we_homing"), ["we_relic_owl_feather"], [Seal()], ["play:we_homing", "wing", "end"]),
            new("Potter's Wheel: lose 1 less", D("we_revolt", "we_spit_blood"), ["we_relic_potters_wheel"], [Tablet()], ["play:we_revolt", "play:we_spit_blood"]),
            new("Hollow Bones: 6 bats, same max HP, draws 6", Big("we_bite", "we_bite", "we_bite"), ["we_relic_hollow_bones"], [Seal()], ["end"]),
            new("Great Wings: Take Wing always 10", D("we_homing", "we_homing", "we_homing", "we_homing"), ["we_relic_great_wings"], [Seal()], ["play:we_homing", "play:we_homing", "wing", "end", "play:we_homing", "play:we_homing", "wing"]),
            new("Iron Teeth: a blocked Bite still Feeds (the tablet guards on its turn)", D("we_bite"), ["we_relic_iron_teeth"], [Tablet()], ["end", "play:we_bite"]),
            new("Death-Mask: the first biter leaves one bat, he Takes Wing, the second bites nothing", D("we_homing", "we_homing", "we_shedding", "we_shedding", "we_shedding"), ["we_relic_death_mask"], [Seal(300, ("strength", 20)), Seal(300, ("strength", 20))], ["play:we_homing", "play:we_homing", "play:we_shedding", "play:we_shedding", "play:we_shedding", "end"]),
            new("Blood Ledger: Take Wing costs 15", D("we_homing", "we_homing", "we_homing"), ["we_relic_blood_ledger"], [Seal()], ["play:we_homing", "play:we_homing", "wing", "play:we_homing", "wing"]),
            new("Second Heart: draws 6, a hit kills two bats", Big("we_bite", "we_bite", "we_bite"), ["we_relic_second_heart"], [Seal(300, ("strength", 40))], ["end"]),
            new("Clay Mask: 6 bats, 84 HP, hits kill any number", D("we_bite"), ["we_relic_clay_mask"], [Seal(300, ("strength", 40))], ["end"]),
            new("Funeral Bell: a bat dies, 6 to ALL; Feed heals 1 less", D("we_shedding", "we_homing"), ["we_relic_funeral_bell"], [Tablet(), Seal()], ["play:we_shedding", "play:we_homing"]),
            new("Glutton's Bowl: Feed +2, Take Wing +10", D("we_homing", "we_homing", "we_homing"), ["we_relic_gluttons_bowl"], [Seal()], ["play:we_homing", "play:we_homing", "play:we_homing", "wing"]),
            new("Tablet Shard: the fight starts with the front bat dead", D("we_bite"), ["we_relic_tablet_shard"], [Tablet()], ["end"]),
            new("Quickened: 6 bats", Big("we_bite", "we_bite", "we_bite"), ["we_aspect_quickened"], [Tablet()], ["end"]),
            new("Godblood: Feed +1", D("we_homing"), ["we_aspect_godblood"], [Tablet()], ["play:we_homing"]),
            new("Every relic that bends a rule at once", Big("we_bite", "we_homing", "we_shedding"), ["we_relic_hollow_bones", "we_relic_second_heart", "we_relic_great_wings", "we_relic_iron_teeth", "we_relic_night_perch", "we_relic_mourning_veil", "we_aspect_quickened", "we_aspect_godblood"], [Seal(300, ("strength", 30)), Tablet()], ["play:we_bite", "play:we_homing", "play:we_shedding", "end", "end"]),
        ];
        foreach (var sc in all)
            RunScenario(report, We, sc);
        Write("we-relics.txt", report);
    }

    [Fact]
    public void We_combinations()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        string[] D(params string[] cards) => [.. cards, .. Enumerable.Repeat("we_huddle", Math.Max(0, 5 - cards.Length))];
        Scenario[] all =
        [
            new("Take Wing against the biter: no HP lost, gone next turn", D("we_homing", "we_homing"), [], [Seal(300, ("strength", 30))], ["play:we_homing", "play:we_homing", "wing", "end", "end"]),
            new("A 40-damage hit kills one bat", D("we_huddle"), [], [Seal(300, ("strength", 34))], ["end"]),
            new("Block first, then the bat limit", D("we_huddle", "we_huddle"), [], [Seal(300, ("strength", 24))], ["play:we_huddle", "play:we_huddle", "end"]),
            new("Full Belly: Feed at full HP gives Block", D("we_full_belly", "we_homing", "we_bite"), [], [Tablet()], ["play:we_full_belly", "play:we_homing", "play:we_bite"]),
            new("Red Harvest: a kill Feeds 5", D("we_red_harvest", "we_rend"), [], [Tablet(5), Tablet()], ["play:we_red_harvest", "play:we_rend@0"], Health: 50),
            new("World Vein: every Feed hits a random enemy", D("we_world_vein", "we_homing", "we_bite"), [], [Tablet(), Seal()], ["play:we_world_vein", "play:we_homing", "play:we_bite"]),
            new("Insatiable + Thirst: Feed bigger", D("we_insatiable", "we_thirst", "we_homing"), [], [Tablet()], ["play:we_insatiable", "play:we_thirst", "play:we_homing"]),
            new("Dense Swarm: attacks +2 while no bat is missing", D("we_dense_swarm", "we_bite", "we_shedding", "we_bite"), [], [Tablet()], ["play:we_dense_swarm", "play:we_bite", "play:we_shedding", "play:we_bite"]),
            new("Many Eyes: no bat missing, draw 1 more", [.. D("we_many_eyes"), "we_bite", "we_bite", "we_bite"], [], [Tablet()], ["play:we_many_eyes", "end"]),
            new("Thousand Wings + Flurry: counts 2 more bats", D("we_thousand_wings", "we_flurry"), [], [Tablet()], ["play:we_thousand_wings", "play:we_flurry"]),
            new("Godswarm: turn end, 1 to ALL per bat", D("we_godswarm"), [], [Tablet(), Tablet()], ["play:we_godswarm", "end"]),
            new("Fired Clay + Martyr's Due + Heart Drum: losing HP on his turn", D("we_fired_clay", "we_martyrs_due", "we_heart_drum", "we_revolt", "we_spit_blood"), [], [Tablet()], ["play:we_fired_clay", "play:we_martyrs_due", "play:we_heart_drum", "play:we_revolt", "play:we_spit_blood"]),
            new("Fired Clay: an enemy's hit is not his turn", D("we_fired_clay"), [], [Seal()], ["play:we_fired_clay", "end"]),
            new("Godslain: lose 3, +1 Energy each turn", D("we_godslain"), [], [Tablet()], ["play:we_godslain", "end", "end"]),
            new("Uprising: HP cards cost 1 less", D("we_uprising", "we_revolt", "we_spit_blood"), [], [Tablet()], ["play:we_uprising", "play:we_revolt", "play:we_spit_blood"]),
            new("Payback: next turn Feeds what he lost", D("we_payback", "we_revolt"), [], [Tablet()], ["play:we_payback", "play:we_revolt", "end"]),
            new("Restless Dead + Irkalla + Shedding", [.. D("we_restless_dead", "we_irkalla", "we_shedding"), "we_bite", "we_bite"], [], [Tablet(), Tablet()], ["play:we_restless_dead", "play:we_irkalla", "play:we_shedding"]),
            new("Clay Ghost: turn end spends a Shade for Block", D("we_clay_ghost", "we_shedding"), [], [Seal()], ["play:we_clay_ghost", "play:we_shedding", "end"]),
            new("Feathered Dead: turn end, 3 per missing bat (two missing)", D("we_feathered_dead", "we_shedding", "we_shedding"), [], [Tablet()], ["play:we_shedding", "play:we_shedding", "play:we_feathered_dead", "end"]),
            new("Phantom Wings: dead bats still draw (two dead, still 5)", WeDrawPile("we_phantom_wings", "we_shedding", "we_shedding", "we_huddle", "we_huddle"), [], [Tablet()], ["play:we_shedding", "play:we_shedding", "play:we_phantom_wings", "end"]),
            new("One Cloud: the first bat lost gives a free Take Wing", D("we_one_cloud"), [], [Seal(300, ("strength", 20))], ["play:we_one_cloud", "end", "end"]),
            new("Nighthive: one more bat", [.. D("we_nighthive"), "we_bite", "we_bite"], [], [Tablet()], ["play:we_nighthive", "end"]),
            new("Bloodclay: the next attack doubled, then spent", D("we_bloodclay", "we_bite", "we_bite"), [], [Tablet()], ["play:we_bloodclay", "play:we_bite", "play:we_bite"]),
            new("Foretaste: the next attack Feeds more", D("we_foretaste", "we_bite", "we_bite"), [], [Tablet()], ["play:we_foretaste", "play:we_bite", "play:we_bite"], Health: 50),
            new("Canal Work: next cards cost less", D("we_canal_work", "we_revolt", "we_lancet"), [], [Tablet()], ["play:we_canal_work", "play:we_revolt", "play:we_lancet"]),
            new("Shedding + Bloodletting below the Energy cap", D("we_shedding", "we_bloodletting", "we_bite"), [], [Tablet()], ["play:we_bite", "play:we_shedding", "play:we_bloodletting"], Energy: 3),
            new("Effigies: two Clay Bites", D("we_effigies"), [], [Tablet()], ["play:we_effigies", "play:we_clay_bite", "play:we_clay_bite"]),
            new("Roost: next turn draws 1 more", [.. D("we_roost"), "we_bite", "we_bite"], [], [Tablet()], ["play:we_roost", "end"]),
            new("Surplus cap 20: Feed past the cap is lost", D("we_homing", "we_homing", "we_homing", "we_homing", "we_homing"), [], [Tablet()], ["play:we_homing", "play:we_homing", "play:we_homing", "play:we_homing", "play:we_homing"]),
            new("Feed heals the front bat and brings a dead one back (25 HP: 2 bats, 2 cards)", ["we_homing", "we_homing"], [], [Tablet()], ["play:we_homing", "play:we_homing"], Health: 25),
            new("A blocked Bite does not Feed (the tablet guards on its turn)", D("we_bite"), [], [Tablet()], ["end", "play:we_bite"]),
            new("One Cloud vs two biters: the first kills a bat, he Takes Wing free, the second bites nothing", D("we_one_cloud"), [], [Seal(300, ("strength", 20)), Seal(300, ("strength", 20))], ["play:we_one_cloud", "end"]),
            new("Canopy: two enemies intend to attack", D("we_canopy"), [], [Seal(), Seal()], ["play:we_canopy"]),
            new("After losing HP this turn: Wet Clay, Vengeful Clay, Pounding", D("we_spit_blood", "we_wet_clay", "we_vengeful_clay", "we_pounding"), [], [Tablet()], ["play:we_spit_blood", "play:we_wet_clay", "play:we_vengeful_clay", "play:we_pounding"]),
            new("After a bat died since his last turn: Grave Dirt and Heartbeat (4 cards, all in hand both turns)", ["we_grave_dirt", "we_heartbeat", "we_huddle", "we_huddle"], [], [Seal(300, ("strength", 20))], ["end", "play:we_grave_dirt", "play:we_heartbeat"]),
            new("Kills: Gorge Feeds more, Burial Gift gives Shades (40 HP: 3 bats draw both)", ["we_gorge", "we_burial_gift"], [], [Tablet(10), Tablet(9)], ["play:we_gorge@0", "play:we_burial_gift@1"], Health: 40),
            new("Two bats lost from one big hit? (no: one)", D("we_huddle"), [], [Seal(300, ("strength", 60))], ["end"], Health: 45),
        ];
        foreach (var sc in all)
            RunScenario(report, We, sc);
        Write("we-combos.txt", report);
    }

    // EVERYTHING MIXED (user, 2026-12-05): random decks from his cards AND the general pool, random relic sets from his
    // relics, his Aspects AND the general relics, random enemies; each turn the affordable cards in a random order and
    // now and then Take Wing. Only what went wrong is written out: errors, exceptions, broken invariants, stalls.
    [Fact]
    public void We_mixed()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        var cards = BnbContent.Converter.We.WeCards.All().Select(c => c.Id).Where(id => !id.StartsWith("we_clay_bite", StringComparison.Ordinal))
            .Concat(BnbContent.Converter.Cards.FinalCards.General().Select(c => c.Id)).ToList();
        var relics = BnbContent.Converter.We.WeRelics.All().Where(r => r.CombatRule is not null).Select(r => r.Id)
            .Concat(GeneralCombatRelics()).ToList();
        Member[][] rooms =
        [
            [Seal(150, ("strength", 12)), Tablet(150)],
            [new Member("levy_constable", "double_assessment", 150, [("strength", 6)]), Seal(150)],
            [Seal(150, ("strength", 30))],
            [Tablet(150), new Member("levy_constable", "double_assessment", 150, []), Seal(150, ("strength", 4))],
        ];
        var takeWing = new CardDefinitionId(BnbContent.Converter.We.WeKeywords.TakeWingId);
        var played = new Dictionary<string, int>(StringComparer.Ordinal);
        int fights = 0, problems = 0, wings = 0;
        var heldEver = new HashSet<string>(StringComparer.Ordinal);
        for (var seed = 1; seed <= 600; seed++)
        {
            var rng = new Random(seed);
            var deck = BnbContent.Converter.We.WeCards.StarterDeck.Take(rng.Next(4, 8))
                .Concat(Enumerable.Range(0, rng.Next(8, 16)).Select(_ => cards[rng.Next(cards.Count)])).ToArray();
            var held = Enumerable.Range(0, rng.Next(0, 7)).Select(_ => relics[rng.Next(relics.Count)]).Distinct().ToArray();
            var room = rooms[rng.Next(rooms.Length)];
            var health = rng.Next(10) < 4 ? 70 : rng.Next(20, 71);
            heldEver.UnionWith(held);
            var lines = new StringBuilder();
            void Problem(string what)
            {
                lines.AppendLine($"    !! {what}");
                problems++;
            }
            try
            {
                var (play, session, _) = FightProbe.Start(Probe(3, room), deck, health, character: We, relics: held);
                using var run = new Run(play, session, lines);
                run.Answer();
                fights++;
                foreach (var v in Violations(run))
                    Problem($"opening: {v}");
                for (var turn = 0; turn < 10 && run.Now is not null && run.Session.Error is null; turn++)
                {
                    var tried = new HashSet<CardInstanceId>();
                    for (var guard = 0; guard < 25 && run.Now is { } now && run.Session.Error is null; guard++)
                    {
                        var options = now.Hand.Where(c => !tried.Contains(c.Id) && !Unplayable(c.DefinitionId.value) && Affordable(run, now, c)).ToList();
                        if (options.Count == 0)
                            break;
                        var card = options[rng.Next(options.Count)];
                        tried.Add(card.Id);
                        played[card.DefinitionId.value] = played.GetValueOrDefault(card.DefinitionId.value) + 1;
                        run.PlayInstance(card);
                        foreach (var v in Violations(run))
                            Problem($"turn {turn + 1} after {card.DefinitionId.value}: {v}");
                        if (guard == 24)
                            Problem($"turn {turn + 1}: still playing after 25 cards");
                    }
                    if (run.Now is { } n && n.CanUse(takeWing) && rng.Next(2) == 0)
                    {
                        run.Play.CombatDriver!.UseAction(takeWing, null);
                        wings++;
                        foreach (var v in Violations(run))
                            Problem($"turn {turn + 1} after Take Wing: {v}");
                    }
                    if (run.Now is not null && run.Session.Error is null)
                        run.EndTurn();
                    foreach (var v in Violations(run))
                        Problem($"turn {turn + 1} after the enemy turn: {v}");
                }
                if (run.Session.Error is { } error)
                    Problem($"session error: {error}");
            }
            catch (Exception ex)
            {
                Problem($"EXCEPTION {ex.GetType().Name}: {ex.Message.Split('\n')[0]}");
            }
            var text = lines.ToString();
            if (text.Contains("!!"))
            {
                report.AppendLine($"== seed {seed}: {health} HP, relics [{string.Join(",", held)}], enemies [{string.Join(",", room.Select(m => m.Enemy))}]");
                report.AppendLine($"   deck [{string.Join(",", deck)}]");
                report.Append(text);
            }
        }
        var never = cards.Where(c => !played.ContainsKey(c) && !Unplayable(c)).ToList();
        var neverHeld = relics.Where(r => !heldEver.Contains(r)).ToList();
        report.Insert(0, $"{fights} fights, {problems} problems, {played.Values.Sum()} cards played ({played.Count} different), "
            + $"Take Wing {wings} times\nnever played: {string.Join(", ", never)}\nnever held: {string.Join(", ", neverHeld)}\n\n");
        Write("we-mixed.txt", report);
    }

    [Fact]
    public void We_general()
    {
        if (OutDir is null)
            return;
        GeneralCardsFor("we-general-cards.txt",
            (report, id) => Start(report, We, WeDrawPile(id, "we_bite", "we_huddle", "we_homing", "we_flurry"), [], 70, Seal(), Tablet()),
            run => run.PlayCard("we_homing"));
        GeneralRelicsFor("we-general-relics.txt", We, [.. BnbContent.Converter.We.WeCards.StarterDeck], 70, cook: false);
    }

    // What every character can reach beyond its own pool: the general cards and the general relics, listed.
    [Fact]
    public void General_listing()
    {
        if (OutDir is null)
            return;
        var report = new StringBuilder();
        foreach (var card in BnbContent.Converter.Cards.FinalCards.General())
            report.AppendLine($"card {card.Id} [{card.Rarity} act {card.Act} cost {card.Cost}] {card.Name} — {card.Text.Replace('\n', ' ')}");
        foreach (var relic in BnbContent.Converter.Relics.FinalRelics.All()
                     .Where(r => r.Eligibility == BnbContent.Converter.Relics.RelicAuthoring.Eligibility.General))
            report.AppendLine($"relic {relic.Id} [{relic.Pool} {relic.Rarity}] {relic.Name} — {relic.Text.Replace('\n', ' ')}"
                + (relic.CombatRule is null ? "" : $" (rule {relic.CombatRule.Id})"));
        Write("general-listing.txt", report);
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
