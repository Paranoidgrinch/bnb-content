using RogueDeck.Core.Combat;
using static BnbContent.Tests.RelicBench;

namespace BnbContent.Tests;

// THE MARKS AN EVENT LEAVES ON THE HERO, each held to its own text (event audit of 2026-11-20). An event puts a rule
// into the next fight as a status the hero opens with; the bench opens the fight with that status already worn, so
// what the test reads is the rule and nothing else.
public class EventMarkerBehaviourTests
{
    private static RelicBench With(string status, string[] deck, int energy = 3,
        (string Enemy, string Intent, int? Health)[]? roster = null, params (string Status, int Stacks)[] more) =>
        Arm(null, deck, energy, roster: roster, hero: [(status, 1), .. more]);

    private static readonly (string, string, int?)[] Bite = [(Biter, BiteIntent, 200)];

    // ── Act I ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Witnessed_procedure_files_doubt_for_the_same_type_twice_in_a_row_only()
    {
        using var d = With("witnessed_procedure", [.. Times("paper_cut", 5), .. Times("cower_behind_a_desk", 5)], energy: 9);
        d.P("paper_cut");
        Assert.Equal(0, d.Stacks("doubt"));
        d.P("cower_behind_a_desk");
        Assert.Equal(0, d.Stacks("doubt"));
        d.P("cower_behind_a_desk");
        Assert.Equal(1, d.Stacks("doubt"));
    }

    [Fact]
    public void Restricted_public_hours_takes_one_energy_now_and_gives_it_back_next_round()
    {
        using var d = With("restricted_public_hours", Times("paper_cut", 15));
        Assert.Equal(2, d.Energy);
        d.End();
        Assert.Equal(3, d.Energy);
        Assert.Equal(1, d.Stacks("held_energy"));
        Assert.Equal(0, d.Stacks("restricted_public_hours"));
    }

    [Fact]
    public void Restricted_public_hours_extra_energy_arrives_when_the_pool_runs_dry()
    {
        using var d = With("restricted_public_hours", Times("paper_cut", 15));
        d.End();
        d.P("paper_cut"); d.P("paper_cut"); d.P("paper_cut");
        Assert.Equal(1, d.Energy);                // the held one arrives as the third is paid
        d.P("paper_cut");
        Assert.Equal(0, d.Energy);
    }

    [Fact]
    public void Administrative_exemption_refuses_the_first_debuff_only()
    {
        using var d = With("administrative_exemption", Times("paper_cut", 10), energy: 9,
            more: ("witnessed_procedure", 1));
        d.P("paper_cut");
        d.P("paper_cut");
        Assert.Equal(0, d.Stacks("doubt"));
        d.P("paper_cut");
        Assert.Equal(1, d.Stacks("doubt"));
    }

    [Fact]
    public void Witness_protection_gives_ten_block_and_ten_more_once_when_hurt()
    {
        using var d = With("witness_protection", Times("cower_behind_a_desk", 10), roster: Bite);
        Assert.Equal(10, d.Block);
        var health = d.Health;
        d.End();                                  // the bite: 6 into 10 Block — not hurt
        Assert.Equal(health, d.Health);
        Assert.Equal(1, d.Stacks("witness_protection"));
        d.End();                                  // no Block now: the bite hurts, and the 10 arrive
        Assert.Equal(health - 6, d.Health);
        Assert.Equal(0, d.Stacks("witness_protection"));
        // The 10 arrive after the blow and stand for the rest of that enemy turn (gone at your turn start).
    }

    [Fact]
    public void Witness_protection_never_feeds_the_enemy_when_you_strike_it()
    {
        using var d = With("witness_protection", Times("paper_cut", 10), roster: Bite);
        d.P("paper_cut");
        Assert.Equal(0, LieutenantTests.Block(d.It));
    }

    [Fact]
    public void Priority_number_gives_two_cards_and_an_energy_on_the_first_turn_only()
    {
        using var d = With("priority_number", Times("paper_cut", 20));
        Assert.Equal(7, d.Hand);
        Assert.Equal(1, d.Stacks("held_energy"));
        d.End();
        Assert.Equal(5, d.Hand);
    }

    [Fact]
    public void Authorized_overtime_carries_unspent_energy_once()
    {
        using var d = With("authorized_overtime", Times("paper_cut", 20));
        d.P("paper_cut");
        d.End();                                  // 2 unspent
        Assert.Equal(2, d.Stacks("held_energy"));
        Assert.Equal(0, d.Stacks("authorized_overtime"));
    }

    [Fact]
    public void Correct_window_cheapens_the_first_deed_of_round_one_and_not_beyond_it()
    {
        using var d = With("correct_window", Times("paper_cut", 20), energy: 9);
        var e = d.Energy;
        d.P("paper_cut");
        Assert.Equal(e, d.Energy);                // round 1: Deeds, the first is 1 less
        d.P("paper_cut");
        Assert.Equal(e - 1, d.Energy);
        d.End();                                  // round 2: Workings — every Deed full price
        for (var i = 0; i < 5; i++)
        {
            var before = d.Energy;
            d.P("paper_cut");
            Assert.Equal(before - 1, d.Energy);
        }
    }

    [Fact]
    public void Correct_window_discount_unplayed_in_its_round_does_not_ride_into_later_rounds()
    {
        using var d = With("correct_window", Times("paper_cut", 10), energy: 9);
        d.End();                                  // round 1's Deed discount never used; whole hand discarded
        d.End();                                  // round 2 (Workings)
        // round 3 (Rites): the 10-card deck has cycled; no Deed may be cheap now.
        for (var i = 0; i < 5; i++)
        {
            var before = d.Energy;
            d.P("paper_cut");
            Assert.Equal(before - 1, d.Energy);
        }
    }

    [Fact]
    public void Fine_print_taxes_the_first_card_played_each_turn_while_it_is_in_hand()
    {
        using var d = With("fine_print_tax", ["fine_print", .. Times("paper_cut", 4)], energy: 9);
        Assert.True(d.InHand("fine_print"));
        var e = d.Energy;
        d.P("paper_cut");
        Assert.Equal(e - 2, d.Energy);
        d.P("paper_cut");
        Assert.Equal(e - 3, d.Energy);
    }

    [Fact]
    public void Fine_print_taxes_whichever_card_is_played_first_and_only_that_one()
    {
        using var d = With("fine_print_tax", ["fine_print", .. Times("paper_cut", 2), .. Times("cower_behind_a_desk", 2)], energy: 9);
        var e = d.Energy;
        d.P("cower_behind_a_desk");
        Assert.Equal(e - 2, d.Energy);
        d.P("paper_cut"); d.P("paper_cut"); d.P("cower_behind_a_desk");
        Assert.Equal(e - 5, d.Energy);
    }

    [Fact]
    public void Fine_print_tax_does_not_pile_up_on_a_card_left_unplayed()
    {
        using var d = With("fine_print_tax", ["fine_print", .. Times("paper_cut", 4)], energy: 9);
        d.End(); d.End(); d.End();                // the same five come round again and again
        var e = d.Energy;
        d.P("paper_cut");
        Assert.Equal(e - 2, d.Energy);            // still only the one Energy of tax
    }

    // ── Act II ───────────────────────────────────────────────────────────────────────────────────────────

    private static IReadOnlyList<CardInstance> Zone(RelicBench d, CardZone zone) =>
        d.Now.State.GetCardZones(d.Now.HeroId).GetCardsInZone(zone);

    private static int Marked(RelicBench d, string mark) =>
        new[] { CardZone.Hand, CardZone.DrawPile, CardZone.DiscardPile, CardZone.ExhaustPile }
            .Sum(z => Zone(d, z).Count(c => c.HasMark(new TagId(mark))));

    [Fact]
    public void Read_under_supervision_redacts_one_other_card_on_the_fourth_play()
    {
        using var d = With("act_two_fourth_card", Times("paper_cut", 10), energy: 9);
        d.P("paper_cut"); d.P("paper_cut"); d.P("paper_cut");
        Assert.Equal(0, Marked(d, "redacted"));
        d.P("paper_cut");
        Assert.Equal(1, Marked(d, "redacted"));
        Assert.Single(Zone(d, CardZone.Hand), c => c.HasMark(new TagId("redacted")));
    }

    [Fact]
    public void Entered_under_another_name_blocks_one_card_until_another_is_played()
    {
        using var d = With("act_two_registered_elsewhere", Times("paper_cut", 5), energy: 9);
        Assert.Equal(1, Marked(d, "registered_elsewhere"));
        var e = d.Energy;
        d.P("paper_cut");                         // the first card played releases the register
        Assert.Equal(0, Marked(d, "registered_elsewhere"));
        for (var i = 0; i < 4; i++) d.P("paper_cut");
        Assert.Equal(e - 5, d.Energy);
    }

    [Fact]
    public void Entered_under_another_name_misfiles_the_card_when_nothing_was_played()
    {
        using var d = With("act_two_registered_elsewhere", Times("paper_cut", 5), energy: 9);
        d.End();                                  // nothing filed: the registered card is misfiled
        Assert.Equal(0, Marked(d, "registered_elsewhere"));
        Assert.Equal(1, Marked(d, "misfiled"));
        Assert.Equal(4, d.Hand);
    }

    [Fact]
    public void Entered_under_another_name_never_leaves_a_card_unpayable_for_the_fight()
    {
        using var d = With("act_two_registered_elsewhere", Times("paper_cut", 10), energy: 9);
        d.End();                                  // registered card discarded unplayed
        d.P("paper_cut");                         // round 2: filing something releases it wherever it is
        d.End();
        d.End();
        for (var i = 0; i < 5; i++)
        {
            var before = d.Energy;
            d.P("paper_cut");
            Assert.Equal(before - 1, d.Energy);
        }
    }

    [Fact]
    public void The_vow_notices_a_fourth_real_card_in_a_turn()
    {
        using (var d = With("act_two_vow", Times("paper_cut", 10), energy: 9))
        {
            d.P("paper_cut"); d.P("paper_cut"); d.P("paper_cut");
            Assert.Equal(1, d.Counter("act_two_vow_held"));
            d.End();
            d.P("paper_cut"); d.P("paper_cut"); d.P("paper_cut");
            Assert.Equal(1, d.Counter("act_two_vow_held"));
        }
        using var e = With("act_two_vow", Times("paper_cut", 10), energy: 9);
        e.P("paper_cut"); e.P("paper_cut"); e.P("paper_cut"); e.P("paper_cut");
        Assert.Equal(0, e.Counter("act_two_vow_held"));
    }

    [Fact]
    public void The_redacted_leaf_redacts_one_other_card_and_is_spent()
    {
        using var d = With("redacted_leaf_rule", ["redacted_leaf", .. Times("paper_cut", 4)]);
        Assert.Equal(1, Marked(d, "redacted"));
        Assert.False(d.InHand("redacted_leaf"));
        Assert.Equal(4, d.Hand);
    }

    // ── Act III ──────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 0)]
    [InlineData(3, 1)]
    [InlineData(4, 0)]
    public void Wait_for_quorum_holds_for_one_or_three_real_cards_a_turn(int plays, int held)
    {
        using var d = With("quorum_vow", Times("paper_cut", 10), energy: 9);
        for (var i = 0; i < plays; i++) d.P("paper_cut");
        d.End();
        Assert.Equal(held, d.Counter("quorum_vow_held"));
    }

    [Fact]
    public void The_proper_line_notices_a_cheaper_card_after_a_dearer_one_within_a_turn_only()
    {
        using (var d = With("ant_line_vow", [.. Times("permit_a38", 5), .. Times("paper_cut", 5)], energy: 20))
        {
            if (d.InHand("paper_cut") && d.InHand("permit_a38"))
            {
                d.P("paper_cut"); d.P("permit_a38");
                Assert.Equal(1, d.Counter("ant_line_vow_held"));
                d.P("paper_cut");
                Assert.Equal(0, d.Counter("ant_line_vow_held"));
            }
        }
    }

    // ── Act IV ───────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Spare_hand_cheapens_one_card_and_goes_at_the_end_of_the_turn()
    {
        using var d = With("spare_hand", Times("paper_cut", 10), energy: 9);
        var e = d.Energy;
        d.P("paper_cut");
        Assert.Equal(e, d.Energy);
        d.P("paper_cut");
        Assert.Equal(e - 1, d.Energy);
        Assert.Equal(0, d.Stacks("spare_hand"));
    }
}

public class EventMarkerTagTests
{
    [Fact]
    public void Every_event_marker_is_a_status_of_the_game_and_carries_its_tag()
    {
        var game = FightProbe.Shipped;
        foreach (var id in BnbContent.Converter.EventMarkers.Ids)
        {
            Assert.Contains(game.Statuses, s => s.Id == id);
            Assert.Contains(BnbContent.Converter.EventMarkers.Tag, game.Presentation.Statuses[id].Tags);
        }
    }
}
