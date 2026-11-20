using RogueDeck.Core.Combat;
using RogueDeck.Run;
using static BnbContent.Tests.RunBench;

namespace BnbContent.Tests;

// WHAT AN EVENT PROMISES FOR LATER, each held to its own words on a short road of real rooms (event audit of
// 2026-11-20): the event itself, then the fights it is about. A promise for "the next fight" must be in that fight
// and gone from the one after; a promise for "the next N" must be in exactly N; a promise paid "if you win" must be
// paid once, and only then.
public class EventProgramBehaviourTests
{
    private static readonly EncounterDefinition Soft =
        FightProbe.Roster("soft", 3, (LieutenantTests.Biter, LieutenantTests.BiteIntent, 12));

    // Answer the road: at the event take `choice`, every later page Continue / the first offer; fights are won by
    // playing at most `perTurn` cards a turn.
    private static bool Walker(RunBench b, string choice, int perTurn = 5)
    {
        if (b.Play.CombatDriver?.Current is { } c && !c.IsOver)
        {
            Win(b, perTurn);
            return true;
        }
        if (b.Session.IsAwaitingEntities) { b.Session.PickEntities([0]); return true; }
        var choices = b.Choices;
        if (choices.Count == 0) return false;
        b.Pick(choices.Contains(choice) ? choice : choices[0]);
        return true;
    }

    private static void Win(RunBench b, int perTurn)
    {
        for (var turn = 0; turn < 40 && b.Play.CombatDriver!.Current is { IsOver: false } combat; turn++)
        {
            var played = 0;
            foreach (var card in combat.Hand.ToList())
            {
                if (played >= perTurn || b.Play.CombatDriver.Current is not { IsOver: false } now) break;
                var target = now.State.Combatants.FirstOrDefault(x => x.Id != now.HeroId && x.Health.Current > 0);
                if (target is null || !now.CanPlay(card.Id)) continue;
                b.Play.CombatDriver.PlayCard(card.Id, target.Id);
                played++;
                while (b.Play.CombatDriver.PendingOptionChoice is not null) b.Play.CombatDriver.SupplyOptionChoice([0]);
                while (b.Play.CombatDriver.PendingCardChoice is { Count: > 0 } offered)
                    b.Play.CombatDriver.SupplyCardChoice([offered[0].Id]);
            }
            if (b.Play.CombatDriver.Current is { IsOver: false })
                b.Play.CombatDriver.EndTurn();
        }
        while (b.Session.IsAwaitingEntities) b.Session.PickEntities([]);
        Assert.True(b.Session.Error is null, b.Session.Error);
    }

    // The hero's stacks of `status` as each fight on the road opens.
    private static List<int> AtEachOpening(string ev, string choice, string status, int fights, int gold = 300,
        string[]? deck = null)
    {
        using var r = Start([$"event:{ev}", .. Enumerable.Repeat(Fight, fights)], gold: gold, deck: deck, fight: Soft);
        var seen = new List<int>();
        var opened = new HashSet<object>(ReferenceEqualityComparer.Instance);
        r.Walk(b =>
        {
            if (b.Play.CombatDriver?.Current is { IsOver: false } c && Fresh(b, opened))
            {
                seen.Add(FightProbe.StacksOf(c.State.GetCombatant(c.HeroId), status));
            }
            return Walker(b, choice);
        }, steps: 600);
        return seen;
    }

    [Theory]
    [InlineData("the_black_granary", "break_the_seal", "burdened", 2, 2)]
    [InlineData("the_black_granary", "restore_the_record", "burdened", 1, 1)]
    [InlineData("the_unnamed_throne", "take_the_gold_leaf", "paperwork", 2, 3)]
    [InlineData("the_wall_of_old_complaints", "read_them_all", "doubt", 1, 2)]
    [InlineData("the_chamber_of_false_measures", "heavy_weight", "weighed", 3, 2)]
    [InlineData("the_dry_nilometer", "move_the_marker", "burdened", 1, 2)]
    [InlineData("the_nameless_cartouche", "inscribe_your_name", "burdened", 1, 3)]
    [InlineData("the_forewritten_tablet", "sign_beneath_it", "paperwork", 3, 2)]
    // An event's "next fight" lasts three (playtest feedback G1)…
    [InlineData("waiting_token_exchange", "place_in_line", "priority_number", 1, 3)]
    [InlineData("complaint_ledger", "complain", "administrative_exemption", 1, 3)]
    [InlineData("clerks_tea_break", "notes", "authorized_overtime", 1, 3)]
    // …"the next two" lasts two…
    [InlineData("stargazing", "road_star", "safe_conduct", 1, 2)]
    // …and a rule a run program reads off ONE fight is worn in that one only.
    [InlineData("self_amending_fee_table", "waiver", "audit_notice", 1, 1)]
    [InlineData("licensed_vendor", "sample", "garnished_reward", 1, 1)]
    [InlineData("contradictory_map", "direct", "expedited_route", 1, 1)]
    [InlineData("last_quiet_table", "vow", "act_two_vow", 1, 1)]
    [InlineData("moonlit_mushrooms", "quorum", "quorum_vow", 1, 1)]
    [InlineData("the_ant_queue", "walk_with", "ant_line_vow", 1, 1)]
    public void A_stretch_is_in_exactly_the_fights_it_names(string ev, string choice, string status, int stacks, int fights)
    {
        var seen = AtEachOpening(ev, choice, status, fights + 1);
        Assert.Equal([.. Enumerable.Repeat(stacks, fights), 0], seen);
    }

    [Fact]
    public void The_audit_takes_four_gold_a_point_of_health_after_its_fight_only()
    {
        using var r = Start(["event:self_amending_fee_table", Fight, Fight], health: 60, fight: Soft);
        int? healthBefore = null, goldBefore = null;
        var after = new List<(int Health, int Gold)>();
        r.Walk(b =>
        {
            if (b.Play.CombatDriver?.Current is { IsOver: false })
            {
                healthBefore ??= b.Health; goldBefore ??= b.Gold;
                Win(b, 1);
                after.Add((b.Health, b.Gold));
                return true;
            }
            return Walker(b, "waiver");
        }, steps: 600);
        var lost = healthBefore!.Value - after[0].Health;
        Assert.True(lost > 0, "the fight should have cost health");
        Assert.Equal(goldBefore!.Value - Math.Min(80, 4 * lost), after[0].Gold);
        Assert.Equal(after[0].Gold, after[1].Gold);
    }

    [Theory]
    [InlineData(3, true)]
    [InlineData(4, false)]
    public void The_vow_bead_is_paid_only_for_a_fight_won_without_a_fourth_card_a_turn(int perTurn, bool paid)
    {
        using var r = Start(["event:last_quiet_table", Fight, Fight],
            fight: FightProbe.Roster("tough", 9, (LieutenantTests.Biter, LieutenantTests.BiteIntent, 60)), health: 90);
        r.Walk(b => b.Play.CombatDriver?.Current is { IsOver: false } ? Do(() => Win(b, perTurn)) : Walker(b, "vow"), steps: 600);
        Assert.Equal(paid, r.Run.Relics.Any(x => x.Id.Value == "vow_bead"));
        Assert.DoesNotContain(r.Run.InstalledPrograms, p => p.Id.Value.StartsWith("act_two_vow", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(2, false)]
    public void The_quorum_spore_is_paid_only_for_one_or_three_cards_every_turn(int perTurn, bool paid)
    {
        using var r = Start(["event:moonlit_mushrooms", Fight, Fight],
            fight: FightProbe.Roster("tough", 9, (LieutenantTests.Biter, LieutenantTests.BiteIntent, 30)), health: 90);
        r.Walk(b => b.Play.CombatDriver?.Current is { IsOver: false } ? Do(() => Win(b, perTurn)) : Walker(b, "quorum"), steps: 600);
        Assert.Equal(paid, r.Run.Relics.Any(x => x.Id.Value == "dissenting_spore"));
    }

    [Fact]
    public void Wrong_form_is_shuffled_into_each_of_the_next_two_fights_only()
    {
        using var r = Start(["event:contradictory_map", Fight, Fight, Fight], fight: Soft);
        var counts = new List<int>();
        var opened = new HashSet<object>(ReferenceEqualityComparer.Instance);
        r.Walk(b =>
        {
            if (b.Play.CombatDriver?.Current is { IsOver: false } c && Fresh(b, opened))
            {
                var z = c.State.GetCardZones(c.HeroId);
                counts.Add(new[] { CardZone.Hand, CardZone.DrawPile }.Sum(zone =>
                    z.GetCardsInZone(zone).Count(x => x.DefinitionId.value == "wrong_form")));
            }
            return Walker(b, "fold");
        }, steps: 600);
        Assert.Equal([1, 1, 0], counts);   // "each of the next 2 combats"
    }

    [Fact]
    public void Misfiling_cabinet_marking_is_honoured_by_the_next_fight_and_then_gone()
    {
        using var r = Start(["event:misfiling_cabinet", Fight, Fight], fight: Soft);
        var tagged = new List<int>();
        var opened = new HashSet<object>(ReferenceEqualityComparer.Instance);
        r.Walk(b =>
        {
            if (b.Play.CombatDriver?.Current is { IsOver: false } c && Fresh(b, opened))
            {
                tagged.Add(b.Run.Deck.Count(x => x.Tags.Any(t => t.Value == "misfiled")));
            }
            return Walker(b, "refile");
        }, steps: 600);
        Assert.Equal([1, 0], tagged);
    }

    [Fact]
    public void The_boat_wins_the_next_ordinary_fight_before_it_starts()
    {
        using var r = Start(["event:the_boat_of_millions_of_years", Fight, Fight], gold: 100, health: 60);
        var fought = 0;
        r.Walk(b =>
        {
            if (b.Play.CombatDriver?.Current is { IsOver: false }) fought++;
            return Walker(b, "pay_gold");
        }, steps: 600);
        Assert.Equal(1, fought);
        Assert.Equal(40, r.Gold);
    }

    [Fact]
    public void The_public_footpath_pays_its_purse_after_a_won_fight_once()
    {
        using var r = Start(["event:the_public_footpath_dispute", Fight, Fight], fight: Soft);
        r.Walk(b => Walker(b, "declare"), steps: 600);
        Assert.Equal(80, r.Gold);
    }

    private static bool Do(Action a) { a(); return true; }

    // The first look at a fight: each fight stands on its own room of the road.
    private static bool Fresh(RunBench b, HashSet<object> opened) =>
        b.Play.CombatDriver?.Current is { } c && opened.Add(c);
}
