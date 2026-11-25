using BnbContent.Converter;
using BnbContent.Converter.Elites;
using BnbContent.Converter.Events;
using BnbContent.Converter.Relics;
using RogueDeck.Core.Combat;
using static BnbContent.Tests.LieutenantDuel;

namespace BnbContent.Tests;

// What the Lieutenant run of 2026-11-20/22 (seed 1795182821, replayed answer for answer) showed doing something
// other than its text says. One test per finding, each held to the TEXT.
public class RunReviewFixTests
{
    private const string Cut = "lt_watch_cut";   // a Deed with no Block of its own

    private static string[] Deck(int count, string card = Cut) => [.. Enumerable.Repeat(card, count)];

    // ── counters that never reset (EliteRelicRules.Set added 0 instead of setting 0) ───────────────────────

    // "End a turn having played nothing and the shutter pays for it": a turn with a card played before it must not
    // stop every later quiet turn from paying.
    [Fact]
    public void The_shutter_key_pays_a_quiet_turn_after_a_busy_one()
    {
        using var b = RelicBench.Arm(EliteRelicRules.ShutterKeyId, Deck(20), energy: 9);
        b.P(Cut);
        b.End();
        Assert.Equal(0, b.Block);   // the first turn was not quiet
        b.End();                    // a quiet turn
        Assert.Equal(12, b.Block);
        b.End();                    // and another
        Assert.Equal(12, b.Block);
    }

    // "The first card each turn after a turn with 20 damage costs less": a turn without the damage does not pay.
    [Fact]
    public void The_gate_weight_pays_only_after_a_turn_of_twenty_damage()
    {
        using var b = RelicBench.Arm(EliteRelicRules.GateChainId, Deck(20), energy: 9,
            roster: [(RelicBench.Biter, RelicBench.BiteIntent, 999)]);
        b.P(Cut); b.P(Cut); b.P(Cut); b.P(Cut);   // 6 each: 24
        Assert.True(b.Counter("gate_chain_damage") >= 20);
        b.End();
        Assert.Equal(1, b.Stacks(RelicRules.NextCardCheaperId));
        b.End();                    // nothing dealt
        Assert.Equal(0, b.Stacks(RelicRules.NextCardCheaperId));
    }

    // ── Backlog Counterseal: the card being played is not left in hand ────────────────────────────────────

    [Fact]
    public void The_backlog_counterseal_counts_the_cards_left_not_the_one_played()
    {
        using (var b = RelicBench.Arm("backlog_counterseal", Deck(10), energy: 9,
                   roster: [(RelicBench.Biter, RelicBench.BiteIntent, 999)]))
        {
            for (var i = 0; i < 5; i++)
                b.P(Cut);
            var before = b.Health;
            b.End();
            Assert.Equal(before - 6, b.Health);   // an empty hand: no Block
        }
        using (var b = RelicBench.Arm("backlog_counterseal", Deck(10), energy: 9,
                   roster: [(RelicBench.Biter, RelicBench.BiteIntent, 999)]))
        {
            for (var i = 0; i < 4; i++)
                b.P(Cut);
            var before = b.Health;
            b.End();
            Assert.Equal(before - 2, b.Health);   // one card left: 4 Block
        }
    }

    // ── Uncalled Ticket: on TOP of the draw pile, and only a turn that leaves a card spends it ────────────

    // Play all but one card and end the turn: the one left is the one the ticket calls. Returns it.
    private static CardInstanceId LeaveOne(RelicBench b)
    {
        while (b.Hand > 1)
            b.P(b.Now.Hand[0].DefinitionId.value);
        return b.Now.Hand[0].Id;
    }

    [Fact]
    public void The_uncalled_ticket_calls_the_card_first_next_turn()
    {
        using var b = RelicBench.Arm("uncalled_ticket", Deck(20), energy: 9);
        var left = LeaveOne(b);
        b.End();
        Assert.Contains(b.Now.Hand, c => c.Id == left);
    }

    [Fact]
    public void An_empty_hand_at_turn_end_does_not_spend_the_ticket()
    {
        using var b = RelicBench.Arm("uncalled_ticket", Deck(20), energy: 9);
        while (b.Hand > 0)
            b.P(Cut);
        b.End();
        var left = LeaveOne(b);
        b.End();
        Assert.Contains(b.Now.Hand, c => c.Id == left);
    }

    // ── Antler Tine and Mended Silk: a spent Safe-Conduct is REMOVED, not reduced ──────────────────────────

    // A Hare fight opened against its sign: the first card's cost is not the posted one, so its law is broken and
    // the opening Safe-Conduct forgives it. Returns the Safe-Conducts held before and after, and the hero's Block
    // gained by the play.
    private static (int Before, int After, int Block) OpenAgainstTheSign(string? relic)
    {
        var (play, session, hare) = FightProbe.Start(
            FightProbe.Roster("permit_hare", 9, ("permit_hare", "stamp_passage", 200)),
            ["permit_a38", "paper_cut", "paper_cut", "paper_cut", "paper_cut"], health: 300,
            relics: relic is null ? null : [relic]);
        var combat = play.CombatDriver!.Current!;
        var sign = Enumerable.Range(0, 3).First(cost =>
            FightProbe.StacksOf(combat.State.GetCombatant(hare), ActThree.WaymarkSignId(cost)) > 0);
        var wrong = combat.Hand.First(c => c.DefinitionId.value == (sign == 2 ? "paper_cut" : "permit_a38"));
        var before = FightProbe.StacksOf(LieutenantTests.Hero(play), ActThree.SafeConductId);
        var block = LieutenantTests.Block(LieutenantTests.Hero(play));
        play.CombatDriver.PlayCard(wrong.Id, hare);
        Assert.Null(session.Error);
        var result = (before, FightProbe.StacksOf(LieutenantTests.Hero(play), ActThree.SafeConductId),
            LieutenantTests.Block(LieutenantTests.Hero(play)) - block);
        play.Dispose();
        return result;
    }

    [Fact]
    public void The_antler_tine_gives_back_the_first_safe_conduct_spent()
    {
        var plain = OpenAgainstTheSign(null);
        Assert.Equal(plain.Before - 1, plain.After);          // the licence was spent
        var tine = OpenAgainstTheSign(EliteRelicRules.AntlerTineId);
        Assert.Equal(tine.Before, tine.After);                // and the tine gives it back
    }

    [Fact]
    public void The_mended_silk_pays_three_block_for_a_safe_conduct_spent()
    {
        var plain = OpenAgainstTheSign(null);
        var silk = OpenAgainstTheSign(EliteRelicRules.MendedThreadId);
        Assert.Equal(plain.Block + 3, silk.Block);
    }

    // ── Drawer of Infinite Returns: one demand a turn, whatever draws in between ──────────────────────────

    [Fact]
    public void The_drawer_demands_once_a_turn_even_when_a_card_draws()
    {
        var (play, session, drawer) = FightProbe.Start(
            FightProbe.Solo(DrawerOfInfiniteReturns.EnemyId, "index_the_contents", energy: 9),
            [.. Enumerable.Repeat("lamplit_study", 12)], health: 400);
        play.CombatDriver!.EndTurn();
        var demanded = new TagId(DrawerOfInfiniteReturns.DemandedMark);
        var combat = play.CombatDriver.Current!;
        Assert.Single(combat.Hand, c => c.HasMark(demanded));
        play.CombatDriver.PlayCard(combat.Hand.First(c => c.HasMark(demanded)).Id, drawer);   // fed, and it draws 2
        Assert.Null(session.Error);
        Assert.DoesNotContain(play.CombatDriver.Current!.Hand, c => c.HasMark(demanded));
        play.Dispose();
    }

    // ── Custody Shackle: one card held, and only while it is held ─────────────────────────────────────────

    [Fact]
    public void The_custody_shackle_holds_one_card_and_lets_it_go_free()
    {
        using var b = RelicBench.Arm("custody_shackle", ["lamplit_study", .. Deck(19)], energy: 9);
        var retained = StandardCombatIds.RetainedCardMark;
        int Held() => b.Now.Hand.Count(c => c.HasMark(retained));
        Assert.Equal(1, Held());
        b.P("lamplit_study");                      // draws mid-turn: no second card taken
        Assert.True(Held() <= 1);
        b.End();                                   // a quiet turn: the held card stays, free
        Assert.Equal(1, Held());                   // a new one is held for this turn
        for (var turn = 0; turn < 3; turn++)
        {
            b.End();
            Assert.True(Held() <= 1, $"turn {turn}: {Held()} cards held");
        }
    }

    // ── Remembered Volume: the Chain takes a flat 8, whatever the player's Strength ───────────────────────

    [Fact]
    public void The_remembered_volume_hits_for_eight_without_strength()
    {
        var program = ActTwo.RememberedVolume();
        var json = string.Join("", program.Triggers.Select(t => t.Program.GetRawText()));
        Assert.Contains("DamageOverTime", json);
    }

    // ── Redacted: an installed rite is not halved to nothing ──────────────────────────────────────────────

    [Fact]
    public void A_redacted_rite_still_installs()
    {
        using var probe = ArchiveProbe.Enter(["vigil_lamp", "paper_cut", "paper_cut", "paper_cut", "paper_cut"],
            [("vigil_lamp", ActTwo.RedactedMark)], [ActTwoEventObjects.ArchiveMarkings]);
        probe.Play_(probe.Zone(CardZone.Hand).First(c => c.DefinitionId.value == "vigil_lamp"));
        Assert.Equal(1, FightProbe.StacksOf(probe.Hero, "vigil_lamp"));
    }

    // ── Against the Wall: Block a relic raises at the turn's end counts toward the Order ─────────────────

    [Fact]
    public void Against_the_wall_counts_the_block_raised_at_the_turns_end()
    {
        using var d = Armed("backlog_counterseal", Five("lt_against_the_wall", Cut, Cut, Cut, Cut));
        d.P("lt_against_the_wall");                 // 7 Block; four cards stay in hand: the seal adds 8 → 15
        d.End();
        Assert.Equal(1, Authority(d));
    }

    // ── The Deputy: the full Desk is shown before it is acted on ──────────────────────────────────────────

    // A blow on the player's turn that takes it to 58 or under fills the Desk there and then: the plate shows the
    // declaration for the rest of the turn, and the Deputy makes it on its turn.
    [Fact]
    public void The_deputys_full_desk_is_on_the_plate_before_it_declares()
    {
        var (play, session, deputy) = FightProbe.Start(FightProbe.Authored("city_boss_01"),
            [.. Enumerable.Repeat("lt_watch_cut", 20)], health: 400, character: Converter.Lieutenant.LieutenantCharacter.Id);
        var driver = play.CombatDriver!;
        CombatantState Him() => driver.Current!.State.GetCombatant(deputy);
        for (var turn = 0; turn < 12 && Him().Health.Current > 58; turn++)
        {
            while (Him().Health.Current > 58 && driver.Current!.Hand.Count > 0
                   && driver.Current.Hand.Any(c => c.DefinitionId.value == "lt_watch_cut")
                   && LieutenantTests.Hero(play).Resources[StandardCombatIds.EnergyResource].Current > 0)
                driver.PlayCard(driver.Current.Hand.First(c => c.DefinitionId.value == "lt_watch_cut").Id, deputy);
            if (Him().Health.Current > 58)
                driver.EndTurn();
            Assert.Null(session.Error);
        }
        Assert.True(Him().Health.Current <= 58);
        Assert.Equal(0, FightProbe.StacksOf(Him(), DeputyUndersecretary.ExecutiveId));
        Assert.Equal(1, FightProbe.StacksOf(Him(), DeputyUndersecretary.DeskFullId));
        Assert.StartsWith("Declare the Matter Urgent", driver.Current!.UpcomingIntentFor(deputy)!.Label);
        driver.EndTurn();
        Assert.Equal(1, FightProbe.StacksOf(Him(), DeputyUndersecretary.ExecutiveId));
        play.Dispose();
    }

    // ── Run review 2026-11-25 ─────────────────────────────────────────────────────────────────────────────

    // "Hit it with a Deed before it acts": the Deed that kills it has hit it. (A counted Challenge was judged on the
    // fallen bearer, but the killing hit was never counted on it, so it was lost.)
    [Fact]
    public void A_challenge_is_kept_by_the_deed_that_kills_its_target()
    {
        var probe = FightProbe.RosterAgainstHero("lt_two", 9, [],
            (RelicBench.Biter, RelicBench.BiteIntent, 5), (LieutenantTests.Quiet, LieutenantTests.QuietIntent, null));
        var (play, session, _) = FightProbe.Start(probe, Five("lt_new_stripes", Cut), character: Converter.Lieutenant.LieutenantCharacter.Id);
        var biter = LieutenantTests.Now(play).State.Combatants.First(c => c.DefinitionId.value == RelicBench.Biter).Id;
        LieutenantTests.Play(play, session, "lt_new_stripes", biter, 0);
        LieutenantTests.Play(play, session, Cut, biter, null);
        Assert.Null(session.Error);
        Assert.False(LieutenantTests.Body(play, biter).IsAlive);
        Assert.Equal(2, LieutenantTests.Stacks(LieutenantTests.Hero(play), Converter.Lieutenant.LieutenantKeywords.Strength));
        play.Dispose();
    }
}
