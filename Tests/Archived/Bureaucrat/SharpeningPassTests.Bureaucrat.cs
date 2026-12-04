using BnbContent.Converter.Cards;
using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Sandbox.Run;

namespace BnbContent.Tests;

// The shelved Bureaucrat's part of this class (Converter/Archived.cs, 2026-12-04).
public partial class SharpeningPassTests
{
    // Form is printed on the cards the Form relics reward.
    [Theory]
    [InlineData("permit_a38")]
    [InlineData("form_of_ill_intent+")]
    [InlineData("broom_dispatch")]
    public void A_form_says_so(string cardId) =>
        Assert.StartsWith("Form. ", Text(cardId));

    [Fact]
    public void Assent_ribbon_files_against_a_ratified_enemy()
    {
        var (play, session, enemy) = Fight(["waxing_authority", "waxing_authority", "waxing_authority", "paper_cut", "paper_cut"],
            relics: ["archive_voucher_roll"]);
        for (var i = 0; i < 3; i++)
            Play(play, session, "waxing_authority", enemy);
        Assert.Equal(1, FightProbe.StacksOf(Enemy(play, enemy), Keywords.Doubt));
        Assert.Equal(2, FightProbe.StacksOf(Enemy(play, enemy), Keywords.Paperwork));
        play.Dispose();
    }

    // Candle Tribunal+ hits for 7 (was 9): ratified, it was 108 for 2 Energy.
    [Fact]
    public void Candle_tribunal_plus_hits_for_seven()
    {
        var (play, session, enemy) = Fight(["candle_tribunal+", "paper_cut", "paper_cut", "paper_cut", "paper_cut"]);
        var before = Enemy(play, enemy).Health.Current;
        Play(play, session, "candle_tribunal+", enemy);
        Assert.Equal(before - 21, Enemy(play, enemy).Health.Current);
        play.Dispose();
    }

    // Continuance+ keeps up to 20 Block (it used to keep 12 and cost less).
    [Fact]
    public void Continuance_plus_keeps_twenty()
    {
        var (play, session, enemy) = Fight(["continuance+", "deskward+", "deskward+", "deskward+", "paper_cut"]);
        Play(play, session, "continuance+", enemy);
        for (var i = 0; i < 3; i++)
            Play(play, session, "deskward+", enemy);
        play.CombatDriver!.EndTurn();
        Assert.Equal(20, Block(Hero(play)));
        play.Dispose();
    }

    // Dead Letter Office reads the discard pile too, at 2 Paperwork a Junk type. Off the Exhaust pile alone this
    // fight would have filed nothing.
    [Fact]
    public void Dead_letter_office_counts_the_junk_in_the_discard_pile()
    {
        var (play, session, enemy) = Fight(
            ["cauldron_copy", "deskward", "dead_letter_office", "paper_cut", "paper_cut"]);
        Play(play, session, "cauldron_copy", enemy);               // Duplicate Copy into the discard pile
        Play(play, session, "deskward", enemy);                    // Red Tape into the discard pile
        Play(play, session, "dead_letter_office", enemy);
        Assert.Equal(4, FightProbe.StacksOf(Enemy(play, enemy), Keywords.Paperwork));
        play.Dispose();
    }

    // Presumption costs nothing; its upgrade applies 2 Doubt instead of costing less.
    [Fact]
    public void Presumption_of_error_is_free_and_its_upgrade_doubts_twice()
    {
        var (play, session, enemy) = Fight(["presumption_of_error+", "paper_cut", "paper_cut", "paper_cut", "paper_cut"]);
        var energy = play.CombatDriver!.Current!.HeroEnergy;
        Play(play, session, "presumption_of_error+", enemy);
        Assert.Equal(energy, play.CombatDriver.Current!.HeroEnergy);
        Assert.Equal(2, FightProbe.StacksOf(Enemy(play, enemy), Keywords.Doubt));
        Assert.Contains("Apply 2 Doubt", Text("presumption_of_error+"));
        play.Dispose();
    }

    [Fact]
    public void Priority_window_pass_files_when_the_queue_resolves()
    {
        var (play, session, enemy) = Fight(["protective_adjournment", "paper_cut", "paper_cut", "paper_cut", "paper_cut"],
            relics: ["priority_window_pass"]);
        Play(play, session, "protective_adjournment", enemy);
        play.CombatDriver!.EndTurn();
        Assert.Equal(2, FightProbe.StacksOf(Enemy(play, enemy), Keywords.Paperwork));
        play.Dispose();
    }

    // Seal Dividend+ draws two (it used to cost 1 less and draw one). Two Paper Cuts go first, so the discard
    // pile has cards to give when the five-card deck has run dry.
    [Fact]
    public void Seal_dividend_plus_draws_two()
    {
        var (play, session, enemy) = Fight(["seal_dividend+", "seal_of_concern+", "seal_of_concern+", "paper_cut", "paper_cut"]);
        Play(play, session, "seal_dividend+", enemy);
        Play(play, session, "paper_cut", enemy);
        Play(play, session, "paper_cut", enemy);
        Play(play, session, "seal_of_concern+", enemy);
        Play(play, session, "seal_of_concern+", enemy);            // 4 Seal → Ratify, from an empty hand
        Assert.Equal(2, play.CombatDriver!.Current!.Hand.Count);
        play.Dispose();
    }

    // The Bureaucrat's new shop relics bend his strands.
    [Fact]
    public void Second_opinion_adds_a_doubt()
    {
        var (play, session, enemy) = Fight(["strong_binder", "paper_cut", "paper_cut", "paper_cut", "paper_cut"],
            relics: ["departmental_purchase_order"]);
        Play(play, session, "strong_binder", enemy);
        Assert.Equal(2, FightProbe.StacksOf(Enemy(play, enemy), Keywords.Doubt));
        play.Dispose();
    }

    // Paper Bastion counts the Junk in the discard pile as well as the hand.
    [Fact]
    public void Wastepaper_bastion_counts_the_junk_in_the_discard_pile()
    {
        var (play, session, enemy) = Fight(["deskward", "wastepaper_bastion", "paper_cut", "paper_cut", "paper_cut"]);
        Play(play, session, "deskward", enemy);                    // 8 Block, Red Tape into the discard pile
        Play(play, session, "wastepaper_bastion", enemy);          // 5 + 2 for the one Red Tape
        Assert.Equal(8 + 7, Block(Hero(play)));
        play.Dispose();
    }
}
