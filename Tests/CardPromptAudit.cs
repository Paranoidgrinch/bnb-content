using System.Text;
using BnbContent.Converter.Cards;
using RogueDeck.Core.Combat;
using RogueDeck.Run;
using RogueDeck.Sandbox.Run;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Scripting;
using RogueDeck.Scenario.Authoring;

namespace BnbContent.Tests;

// THE PROMPT AND UNREAD AUDIT (user, 2026-12-08: "Unread does not work at all", "some cards' choices do not work").
// Every card of every hero, and every general card, is played in two setups. Each prompt it raises is answered
// with the LAST candidates (the older audits always took the first, so a card that ignored its pick and took the
// first card anyway could not be seen), and the report says where each offered card went: the picked ones should
// be the ones the card acts on. A Tallow Stub waits in the hand: if the card throws it out unplayed, its Unread
// must hold 1 Energy.
//
// Off in an ordinary test run: set BNB_AUDIT=1 (and BNB_AUDIT_OUT=<dir>) to write the report.
public class CardPromptAudit
{
    private static readonly string? OutDir =
        Environment.GetEnvironmentVariable("BNB_AUDIT") == "1"
            ? Environment.GetEnvironmentVariable("BNB_AUDIT_OUT") ?? Path.GetTempPath()
            : null;

    private const string Quiet = "ordinance_tablet";
    private const string QuietIntent = "stone_precedent";
    private const string Stub = "tallow_stub";

    private sealed record Hero(string Id, string[] Starters, string[] Extra, (string Status, int Stacks)[]? Statuses = null);

    private static readonly Hero[] Heroes =
    [
        new("lieutenant", ["lt_watch_cut", "lt_buckler_up", "lt_first_orders", "lt_new_stripes"], [],
            [(BnbContent.Converter.Lieutenant.LieutenantKeywords.Authority, 4)]),
        new("hedge_witch", ["adders_nip", "pot_lid", "crooked_finger", "nettle_tea"], []),
        new("sorcerers_apprentice", ["zl_shoo", "zl_hold_the_pail", "zl_walle_walle", "zl_wring_out"], []),
        new("bureaucrat", ["bu_paper_cut", "bu_under_the_desk", "bu_strong_binder", "bu_permit_a38"], ["bu_form_chit"]),
        new("we", ["we_bite", "we_huddle", "we_flurry", "we_heartbeat"], []),
    ];

    private static IEnumerable<string> PoolOf(string hero) => hero switch
    {
        "lieutenant" => BnbContent.Converter.Lieutenant.LieutenantCards.All().Select(c => c.Id),
        "hedge_witch" => BnbContent.Converter.Witch.WitchCards.All().Select(c => c.Id),
        "sorcerers_apprentice" => BnbContent.Converter.Zauberlehrling.ZlCards.All().Select(c => c.Id),
        "bureaucrat" => BnbContent.Converter.Bureaucrat.BuCards.All().Where(c => c.Form is null).Select(c => c.Id),
        "we" => BnbContent.Converter.We.WeCards.All().Select(c => c.Id),
        _ => [],
    };

    private static EncounterDefinition TwoQuiet((string Status, int Stacks)[]? hero = null)
    {
        var solo = FightProbe.Solo(Quiet, QuietIntent, energy: 9);
        var a = solo.Enemies[0] with { MaxHealth = 400 };
        var b = solo.Enemies[0] with { MaxHealth = 400, Id = Quiet + "_1" };
        return new EncounterDefinition(new EncounterId("probe.prompts"), [a, b], solo.HeroResources,
            [.. solo.HeroStartingStatuses ?? [], .. (hero ?? []).Select(h => new StartingStatusSpec(new StatusDefinitionId(h.Status), h.Stacks))],
            solo.HeroDisplayName, solo.CardsDrawnPerTurn, solo.TriggeredEffects);
    }

    // Even places of a ten-card probe deck are the opening hand under the seed-1 shuffle (see CharacterCardAudit).
    private static string[] Deck(string[] hand, string[] draw, string[] extra) =>
        [.. hand.Zip(draw).SelectMany(p => new[] { p.First, p.Second }), .. extra];

    private sealed record CardSnap(string Def, string Zone, string Marks);

    private static Dictionary<string, CardSnap> Cards(InteractiveCombat now) =>
        now.State.GetCardZones(now.HeroId).AllCards.ToDictionary(
            c => c.Id.value,
            c => new CardSnap(c.DefinitionId.value, c.Zone.ToString(),
                string.Join(" ", c.Marks.Select(m => m.value).OrderBy(m => m, StringComparer.Ordinal)
                    .Concat(c.MarkCounters.Where(kv => kv.Value != 0 && kv.Key.value != "general_played_on")
                        .Select(kv => $"{kv.Key.value}={kv.Value}").OrderBy(m => m, StringComparer.Ordinal)))));

    private static int Held(InteractiveCombat now) =>
        now.State.GetCombatant(now.HeroId).Statuses.Where(s => s.DefinitionId.value == "held_energy").Sum(s => s.Stacks);

    private static string Short(CardSnap s) => $"{s.Def}@{s.Zone}{(s.Marks.Length > 0 ? "[" + s.Marks + "]" : "")}";

    private sealed class Probe(RunPlayback play, InteractiveRunSession session, StringBuilder report) : IDisposable
    {
        public InteractiveCombat? Now => play.CombatDriver?.Current;
        public InteractiveRunSession Session => session;
        public void Dispose() => play.Dispose();

        public List<(string Purpose, string[] Offered, string[] Picked)> CardPrompts { get; } = [];
        public List<(string Purpose, string[] Options, int Picked)> OptionPrompts { get; } = [];
        public HashSet<string> PickedIds { get; } = [];
        public HashSet<string> OfferedIds { get; } = [];
        public string? Prefer { get; set; }
        public string? Avoid { get; set; }
        public bool PreferStub { get; set; }
        public bool OptionFirst { get; set; }

        // Card prompts take the LAST candidates; option prompts the LAST option.
        public void Answer(bool record)
        {
            for (var guard = 0; guard < 30 && session.Error is null; guard++)
            {
                var driver = play.CombatDriver!;
                if (driver.PendingCardChoice is { Count: > 0 } cards)
                {
                    var take = Math.Max(1, driver.PendingCardChoiceCount);
                    var offered = cards.ToList();
                    var picks = offered.Skip(Math.Max(0, offered.Count - take)).ToList();
                    if (record && PreferStub && offered.FirstOrDefault(c => c.DefinitionId.value.StartsWith(Stub, StringComparison.Ordinal)) is { } stub)
                        picks = [stub, .. offered.Where(c => c.Id != stub.Id).Reverse().Take(take - 1)];
                    if (Avoid is { } avoid && offered.Count(c => c.DefinitionId.value != avoid) >= take)
                        picks = offered.Where(c => c.DefinitionId.value != avoid).Reverse().Take(take).ToList();
                    if (Prefer is { } p && offered.FirstOrDefault(c => c.DefinitionId.value == p) is { } want)
                    {
                        picks = [want, .. offered.Where(c => c.Id != want.Id).Reverse().Take(take - 1)];
                        Prefer = null;
                    }
                    if (record)
                    {
                        CardPrompts.Add((driver.PendingCardChoicePurpose,
                            [.. offered.Select(c => $"{c.DefinitionId.value}@{c.Zone}")],
                            [.. picks.Select(c => $"{c.DefinitionId.value}@{c.Zone}")]));
                        foreach (var c in offered)
                            OfferedIds.Add(c.Id.value);
                        foreach (var c in picks)
                            PickedIds.Add(c.Id.value);
                    }
                    driver.SupplyCardChoice([.. picks.Select(c => c.Id)]);
                }
                else if (driver.PendingOptionChoice is { Count: > 0 } options)
                {
                    var take = Math.Max(1, driver.PendingOptionChoiceCount);
                    var picks = OptionFirst && record
                        ? Enumerable.Range(0, Math.Min(take, options.Count)).ToList()
                        : Enumerable.Range(Math.Max(0, options.Count - take), Math.Min(take, options.Count)).ToList();
                    if (record)
                        OptionPrompts.Add((driver.PendingOptionChoicePurpose, [.. options], picks[0]));
                    driver.SupplyOptionChoice(picks);
                }
                else
                    return;
            }
        }

        public bool Play(string id, bool record, CombatantId? target = null)
        {
            if (Now is not { } now || now.Hand.FirstOrDefault(c => c.DefinitionId.value == id) is not { } card)
                return false;
            var enemy = target ?? now.State.Combatants.First(c => c.Id != now.HeroId && c.IsAlive).Id;
            play.CombatDriver!.PlayCard(card.Id, enemy);
            Answer(record);
            if (session.Error is { } error)
                report.AppendLine($"    !! ERROR playing {id}: {error.Split('\n')[0]}");
            return true;
        }

        public void EndTurn()
        {
            play.CombatDriver!.EndTurn();
            Answer(false);
        }
    }

    private static Probe Start(StringBuilder report, Hero hero, string[] deck)
    {
        var (play, session, _) = FightProbe.Start(TwoQuiet(hero.Statuses), deck, 80, character: hero.Id);
        var probe = new Probe(play, session, report);
        probe.Answer(false);
        return probe;
    }

    private static readonly List<string> Flags = [];

    private static void One(StringBuilder report, Hero hero, string id, string label, string[] deck, Action<Probe> prepare,
        bool preferStub, bool optionFirst)
    {
        report.AppendLine($"  [{label}]");
        try
        {
            using var probe = Start(report, hero, deck);
            prepare(probe);
            probe.PreferStub = preferStub;
            probe.OptionFirst = optionFirst;
            if (probe.Now is not { } before)
            {
                report.AppendLine("    (fight over before the play)");
                return;
            }
            var cardsBefore = Cards(before);
            var heldBefore = Held(before);
            var handBefore = before.Hand.Select(c => c.DefinitionId.value).ToList();
            var played = before.Hand.FirstOrDefault(c => c.DefinitionId.value == id)?.Id.value;
            if (played is null)
            {
                report.AppendLine($"    !! {id} not in hand ({string.Join(",", handBefore)})");
                Flags.Add($"{hero.Id} {id} [{label}]: not in hand");
                return;
            }
            report.AppendLine($"    hand: {string.Join(", ", handBefore)}");
            if (!probe.Play(id, record: true))
                return;
            foreach (var (purpose, offered, picked) in probe.CardPrompts)
                report.AppendLine($"    CARD PROMPT \"{purpose}\": offered [{string.Join(", ", offered)}] → picked [{string.Join(", ", picked)}]");
            foreach (var (purpose, options, picked) in probe.OptionPrompts)
                report.AppendLine($"    OPTION PROMPT \"{purpose}\": [{string.Join(" | ", options)}] → picked #{picked}");
            if (probe.Now is not { } after)
            {
                report.AppendLine("    (fight over)");
                return;
            }
            var cardsAfter = Cards(after);
            var moved = new List<string>();
            foreach (var (iid, b) in cardsBefore)
            {
                var a = cardsAfter.GetValueOrDefault(iid);
                var tag = iid == played ? " (the played card)" : probe.PickedIds.Contains(iid) ? " (PICKED)"
                    : probe.OfferedIds.Contains(iid) ? " (offered, not picked)" : "";
                if (a is null)
                    moved.Add($"{Short(b)} → gone{tag}");
                else if (a != b)
                    moved.Add($"{Short(b)} → {Short(a)}{tag}");
            }
            foreach (var (iid, a) in cardsAfter.Where(kv => !cardsBefore.ContainsKey(kv.Key)))
                moved.Add($"new {Short(a)}");
            foreach (var line in moved)
                report.AppendLine($"    {line}");

            // A pick nothing happened to while an unpicked offer changed: the card acted on the wrong card.
            foreach (var iid in probe.PickedIds)
            {
                var b = cardsBefore.GetValueOrDefault(iid);
                var a = cardsAfter.GetValueOrDefault(iid);
                if (b is not null && a == b)
                {
                    var others = probe.OfferedIds.Where(o => !probe.PickedIds.Contains(o) && cardsBefore.GetValueOrDefault(o) != cardsAfter.GetValueOrDefault(o)).ToList();
                    var flag = others.Count > 0 ? "PICK IGNORED, an unpicked card changed instead" : "picked card unchanged";
                    report.AppendLine($"    ?? {flag}: {Short(b)}");
                    Flags.Add($"{hero.Id} {id} [{label}]: {flag} ({Short(b)})");
                }
            }

            // Unread: every Tallow Stub that left the hand unplayed should have held 1 Energy (2 for a Stub+).
            var thrown = cardsBefore.Where(kv => kv.Value.Def.StartsWith(Stub, StringComparison.Ordinal) && kv.Value.Zone == "Hand"
                    && kv.Key != played && cardsAfter.GetValueOrDefault(kv.Key) is { Zone: not "Hand" })
                .Sum(kv => kv.Value.Def.EndsWith('+') ? 2 : 1);
            var held = Held(after) - heldBefore;
            if (thrown > 0 || held != 0)
            {
                var ok = held >= thrown;
                report.AppendLine($"    Unread probe: stubs thrown out worth {thrown}, Held Energy {heldBefore} → {Held(after)}{(ok ? "" : "  ?? UNREAD MISSED")}");
                if (!ok)
                    Flags.Add($"{hero.Id} {id} [{label}]: Unread missed (thrown {thrown}, held +{held})");
            }
        }
        catch (Exception ex)
        {
            report.AppendLine($"    !! EXCEPTION {ex.GetType().Name}: {ex.Message.Split('\n')[0]}");
            Flags.Add($"{hero.Id} {id} [{label}]: exception {ex.GetType().Name}");
        }
    }

    private static string Text(string id) =>
        FightProbe.Game.Cards.FirstOrDefault(c => c.Id == id)?.DescriptionKey?.Replace('\n', ' ') ?? "(no such card)";

    private static string Name(string id) => FightProbe.Game.Cards.FirstOrDefault(c => c.Id == id)?.NameKey ?? id;

    private static void Sweep(StringBuilder report, Hero hero, IEnumerable<string> ids)
    {
        var s = hero.Starters;
        foreach (var id in ids)
        {
            report.AppendLine($"== {hero.Id} · {id} · {Name(id)} — {Text(id)}");
            // 1. Fresh: the card, a Tallow Stub and three starters in hand; Unread cards and starters to draw.
            One(report, hero, id, "fresh; prompts: the Stub if offered, first options",
                Deck([id, Stub, s[0], s[1], s[2]], ["spiteful_draft", "ashen_receipt", s[3], "besom_guard", s[0]], hero.Extra),
                _ => { }, preferStub: true, optionFirst: true);
            // 2. Piles: Scattered Notes discards a starter and Burnt Offering exhausts one, so both piles hold a card.
            One(report, hero, id, "discard and exhaust piles filled; prompts: last cards, last options",
                Deck([id, Stub, "scattered_notes", "burnt_offering", s[0]], [s[1], s[2], s[3], "spiteful_draft", "ashen_receipt"], hero.Extra),
                p =>
                {
                    p.Avoid = id;
                    p.Prefer = s[0];
                    p.Play("scattered_notes", record: false);
                    p.Prefer = s[1];
                    if (!p.Play("burnt_offering", record: false))
                        report.AppendLine("    (no Burnt Offering in hand)");
                    p.Avoid = null;
                }, preferStub: false, optionFirst: false);
            report.AppendLine();
        }
    }

    [Fact]
    public void Prompts_and_unread()
    {
        if (OutDir is null)
            return;
        Flags.Clear();
        foreach (var hero in Heroes)
        {
            var report = new StringBuilder();
            Sweep(report, hero, PoolOf(hero.Id));
            Directory.CreateDirectory(OutDir);
            File.WriteAllText(Path.Combine(OutDir, $"prompts-{hero.Id}.txt"), report.ToString());
        }
        // The general pool, once with every hero (their own piles and rules hear the same cards differently).
        foreach (var hero in Heroes)
        {
            var report = new StringBuilder();
            Sweep(report, hero, FinalCards.General().Select(c => c.Id));
            File.WriteAllText(Path.Combine(OutDir, $"prompts-general-{hero.Id}.txt"), report.ToString());
        }
        File.WriteAllText(Path.Combine(OutDir, "prompts-FLAGS.txt"), string.Join("\n", Flags));
    }
}
