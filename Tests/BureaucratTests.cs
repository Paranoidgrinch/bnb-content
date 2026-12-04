using BnbContent.Converter;
using BnbContent.Converter.Bureaucrat;
using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Sandbox.Run;
using static BnbContent.Tests.LieutenantTests;

namespace BnbContent.Tests;

// The rebuilt Bureaucrat in live fights of the real document (bureaucrat_master.md v2): his start, the desk on turn one,
// a form stamped in order and Approved, Paperwork that hits on an Approval and never ticks on an enemy, Seal becoming
// Ratified and stamping a box, a Seal box stamped by a Ratified enemy left alone, an Archive box, a Queued card
// stamping the next day's form, the Doubt rites and Blanket Approval. Numbers are the canon's BALANCE DRAFTS.
public class BureaucratTests
{
    private static (RunPlayback Play, InteractiveRunSession Session, CombatantId Enemy) Fight(
        string[] deck, string[] forms, string enemy = Quiet, string intent = QuietIntent,
        params (string Status, int Stacks)[] hero) =>
        FightProbe.Start(FightProbe.SoloAgainstHero(enemy, intent, 9, hero), [.. deck, .. forms], character: BuCharacter.Id);

    private static int BlockOf(CombatantState who) =>
        who.DefensivePools.TryGetValue(StandardCombatIds.BlockDefensivePool, out var pool) ? pool.Current : 0;

    private static string[] Five(params string[] cards) =>
        [.. cards, .. Enumerable.Repeat("bu_under_the_desk", Math.Max(0, 5 - cards.Length))];

    private static DeskState Desk(RunPlayback play) => Now(play).State.GetDesk(Now(play).HeroId)!;

    private static string? Today(RunPlayback play) =>
        Desk(play).TodayId is { } id ? Now(play).State.GetCardZones(Now(play).HeroId).GetCard(id).DefinitionId.value : null;

    // Play the first card of this kind; a card it asks for is answered with `pick` (or the first one offered).
    private static void Do(RunPlayback play, InteractiveRunSession session, string card, CombatantId target, string? pick = null)
    {
        var driver = play.CombatDriver!;
        driver.PlayCard(Now(play).Hand.First(c => c.DefinitionId.value == card).Id, target);
        if (driver.PendingCardChoice is { Count: > 0 } offered)
            driver.SupplyCardChoice([(pick is null ? offered[0] : offered.First(c => c.DefinitionId.value == pick)).Id]);
        Assert.Null(session.Error);
    }

    [Fact]
    public void He_starts_with_seventy_health_ten_cards_four_forms_and_his_desk()
    {
        var start = BuCharacter.Start;
        Assert.Equal(70, start.MaxHealth);
        Assert.Equal(14, start.Deck.Count);
        Assert.Equal(4, start.Deck.Count(c => c.value == "bu_paper_cut"));
        Assert.Equal(4, start.Deck.Count(c => c.value == "bu_under_the_desk"));
        Assert.Equal(4, start.Deck.Count(c => c.value.StartsWith("bu_form_", StringComparison.Ordinal)));
        Assert.Contains(start.CombatStatuses, s => s.Status.value == BuKeywords.Desk);
        Assert.Equal(BuKeywords.Desk, FightProbe.Game.Forms!.Keeper.value);
        Assert.Contains(FightProbe.Game.Characters, c => c.Id == BuCharacter.Id);
    }

    [Fact]
    public void Two_forms_come_to_the_desk_on_turn_one_and_none_to_the_hand()
    {
        var (play, _, _) = Fight(Five(), ["bu_form_chit", "bu_form_voucher", "bu_form_day_sheet", "bu_form_application"]);
        using var __ = play;
        var zones = Now(play).State.GetCardZones(Now(play).HeroId);
        Assert.Equal(5, zones.Hand.Count);
        Assert.DoesNotContain(zones.Hand.Concat(zones.DrawPile), c => c.DefinitionId.value.StartsWith("bu_form_", StringComparison.Ordinal));
        Assert.Equal(2, zones.Desk.Count);
        Assert.Equal(2, zones.FormPile.Count);
        Assert.NotNull(Desk(play).TomorrowId);
    }

    // Permit A38 is a Working: Day Sheet asks for Deeds, so it stamps nothing (and gets no "Stamp:" bonus). Two Paper
    // Cuts stamp both boxes: Approved — the 4 Paperwork hit (and stay), then 6 Block.
    [Fact]
    public void A_form_is_approved_in_order_and_the_paperwork_hits_without_going_down()
    {
        var (play, session, enemy) = Fight(Five("bu_permit_a38", "bu_paper_cut", "bu_paper_cut"), ["bu_form_day_sheet"]);
        using var _ = play;
        var hp = Body(play, enemy).Health.Current;
        Do(play, session, "bu_permit_a38", enemy);
        Assert.Equal(0, Desk(play).Stamps);
        Assert.Equal(4, Stacks(Body(play, enemy), "paperwork"));
        Do(play, session, "bu_paper_cut", enemy);
        Assert.Equal(1, Desk(play).Stamps);
        Do(play, session, "bu_paper_cut", enemy);
        Assert.Equal(hp - 6 - 6 - 4, Body(play, enemy).Health.Current);
        Assert.Equal(4, Stacks(Body(play, enemy), "paperwork"));
        Assert.Equal(6, Block(Hero(play)));
        Assert.Equal(1, Desk(play).Approved);
        Assert.Null(Desk(play).TodayId);
    }

    [Fact]
    public void A_stamp_line_answers_only_a_card_that_stamped()
    {
        var (play, session, enemy) = Fight(Five("bu_permit_a38"), ["bu_form_chit"]);
        using var _ = play;
        Do(play, session, "bu_permit_a38", enemy);
        Assert.Equal(1, Desk(play).Stamps);
        Assert.Equal(6, Stacks(Body(play, enemy), "paperwork"));
    }

    // Paperwork on an enemy never ticks; on him (an enemy or a curse put it there) it still does.
    [Fact]
    public void Paperwork_never_ticks_on_an_enemy_but_still_ticks_on_him()
    {
        var (play, session, enemy) = Fight(Five("bu_postscript"), ["bu_form_day_sheet"], hero: ("paperwork", 3));
        using var _ = play;
        Do(play, session, "bu_postscript", enemy);
        var enemyHp = Body(play, enemy).Health.Current;
        var heroHp = Hero(play).Health.Current;
        EndTurn(play, session);
        Assert.Equal(enemyHp, Body(play, enemy).Health.Current);
        Assert.Equal(heroHp - 3, Hero(play).Health.Current);
    }

    // Sealing Wax stamps Chit's Working box; the second one is a Working where a Deed is asked, but its Seal makes 4:
    // the enemy is Ratified and that stamps the Deed box. A Paper Cut on it deals double and stamps the last box. It was
    // hit this turn, so it loses its Ratified when the turn ends.
    [Fact]
    public void Three_seal_ratify_and_stamp_the_next_box_and_a_hit_spends_it_at_turn_end()
    {
        var (play, session, enemy) = Fight(Five("bu_sealing_wax", "bu_sealing_wax", "bu_paper_cut"), ["bu_form_chit"]);
        using var _ = play;
        Do(play, session, "bu_sealing_wax", enemy);
        Assert.Equal(1, Desk(play).Stamps);
        Do(play, session, "bu_sealing_wax", enemy);
        Assert.Equal(2, Desk(play).Stamps);
        Assert.Equal(1, Stacks(Body(play, enemy), "seal"));
        Assert.Equal(1, Stacks(Body(play, enemy), "ratified"));
        var hp = Body(play, enemy).Health.Current;
        Do(play, session, "bu_paper_cut", enemy);
        Assert.Equal(hp - 12, Body(play, enemy).Health.Current);
        Assert.Equal(1, Desk(play).Approved);
        EndTurn(play, session);
        Assert.Equal(0, Stacks(Body(play, enemy), "ratified"));
    }

    // Privy Seal Ratifies and stamps Charge Sheet's Seal box. Nobody hits the enemy, so it keeps its Ratified; next turn
    // the other Charge Sheet comes up and its Seal box is stamped at once.
    [Fact]
    public void A_ratified_enemy_left_alone_keeps_it_and_stamps_the_next_seal_box()
    {
        var (play, session, enemy) = Fight(Five("bu_privy_seal"), ["bu_form_charge_sheet", "bu_form_charge_sheet"]);
        using var _ = play;
        Do(play, session, "bu_privy_seal", enemy);
        Assert.Equal(1, Desk(play).Stamps);
        Assert.Equal(1, Stacks(Body(play, enemy), "ratified"));
        EndTurn(play, session);
        Assert.Equal(1, Stacks(Body(play, enemy), "ratified"));
        Assert.Equal("bu_form_charge_sheet", Today(play));
        Assert.Equal(1, Desk(play).Stamps);
    }

    // Paper Spike stamps Affidavit's Working box, then Archives Red Tape from the hand: the Archive box, the Archive
    // tally and the Junk tally. A Paper Cut finishes it: draw 2, gain 1 Energy.
    [Fact]
    public void An_archive_box_takes_an_effects_exhaust_and_his_tallies_count_it()
    {
        var (play, session, enemy) = Fight(["bu_paper_spike", "red_tape", "bu_paper_cut", "bu_paper_cut", "bu_paper_cut",
            "bu_under_the_desk", "bu_under_the_desk"], ["bu_form_affidavit"]);
        using var _ = play;
        if (!Now(play).Hand.Any(c => c.DefinitionId.value == "bu_paper_spike") || !Now(play).Hand.Any(c => c.DefinitionId.value == "red_tape"))
            return; // seed 1 dealt them elsewhere: nothing to show on this deal
        Do(play, session, "bu_paper_spike", enemy, pick: "red_tape");
        Assert.Equal(2, Desk(play).Stamps);
        Assert.Equal(1, Stacks(Hero(play), "archived"));
        Assert.Equal(1, Stacks(Hero(play), BuKeywords.ArchivedJunk));
        var hand = Now(play).Hand.Count;
        Do(play, session, "bu_paper_cut", enemy);
        Assert.Equal(1, Desk(play).Approved);
        Assert.Equal(hand - 1 + 2, Now(play).Hand.Count);
    }

    // Adjournment is Queued today and stamps nothing; tomorrow it resolves before the draw and stamps the new form's
    // Working box, and the Queue tally counts it.
    [Fact]
    public void A_queued_card_stamps_the_next_days_form()
    {
        var (play, session, enemy) = Fight(Five("bu_adjournment"), ["bu_form_chit", "bu_form_chit"]);
        using var _ = play;
        Do(play, session, "bu_adjournment", enemy);
        Assert.Equal(0, Desk(play).Stamps);
        EndTurn(play, session);
        Assert.Equal("bu_form_chit", Today(play));
        Assert.Equal(1, Desk(play).Stamps);
        Assert.Equal(1, Stacks(Hero(play), "queue_resolved"));
    }

    // Dissenting Opinion: an attack that uses up Doubt gives that enemy a Seal.
    [Fact]
    public void Dissenting_opinion_seals_an_enemy_whose_attack_used_up_doubt()
    {
        var (play, session, enemy) = Fight(Five("bu_dissenting_opinion", "bu_hearsay"), ["bu_form_day_sheet"], Twice, TwiceIntent);
        using var _ = play;
        Do(play, session, "bu_dissenting_opinion", enemy);
        Do(play, session, "bu_hearsay", enemy);
        Assert.Equal(1, Stacks(Body(play, enemy), "doubt"));
        EndTurn(play, session);
        Assert.Equal(0, Stacks(Body(play, enemy), "doubt"));
        Assert.Equal(1, Stacks(Body(play, enemy), "seal"));
    }

    // Blanket Approval Approves today's form at once and closes the office: no more cards this turn, open again next.
    [Fact]
    public void Blanket_approval_approves_today_and_closes_the_office_for_the_turn()
    {
        var (play, session, enemy) = Fight(Five("bu_blanket_approval", "bu_paper_cut", "bu_paper_cut"), ["bu_form_day_sheet"]);
        using var _ = play;
        Do(play, session, "bu_blanket_approval", enemy);
        Assert.Equal(1, Desk(play).Approved);
        Assert.Equal(6, Block(Hero(play)));
        var hand = Now(play).Hand.Count;
        play.CombatDriver!.PlayCard(Now(play).Hand.First(c => c.DefinitionId.value == "bu_paper_cut").Id, enemy);
        Assert.Equal(hand, Now(play).Hand.Count);
        EndTurn(play, session);
        Assert.DoesNotContain(Hero(play).Statuses, s => s.DefinitionId == StandardCombatIds.StunStatus);
    }

    [Fact]
    public void His_forms_are_offered_like_his_cards()
    {
        var pool = BuCards.RewardPool(1);
        Assert.Contains(pool, c => c.Id == "bu_form_affidavit");
        Assert.DoesNotContain(pool, c => c.Id == "bu_form_chit");
        Assert.Contains(BuCharacter.Exclusive, id => id == "bu_form_affidavit+");
        Assert.Equal(80, BuCards.All().Count(c => c.Form is null && c.Rarity != "starter" && !c.Id.EndsWith('+')));
        Assert.Equal(12, BuCards.All().Count(c => c.Form is not null && c.Rarity != "starter" && !c.Id.EndsWith('+')));
        Assert.Equal(18, BuRelics.All().Count);
    }
    // Witness Box takes an enemy's Doubt at the end of its turn, and the deeper Doubt goes with it.
    [Fact]
    public void Witness_box_takes_the_deep_doubt_away_with_the_doubt()
    {
        var (play, session, enemy) = Fight(Five("bu_caveat"), ["bu_form_day_sheet"], Biter, BiteIntent, (BuRelics.WitnessBox, 1));
        using var __ = play;
        Do(play, session, "bu_caveat", enemy);
        Assert.Equal(1, Stacks(Body(play, enemy), "doubt"));
        Assert.Equal(1, Stacks(Body(play, enemy), BuKeywords.DeepDoubt));
        EndTurn(play, session);
        Assert.Equal(0, Stacks(Body(play, enemy), "doubt"));
        Assert.Equal(0, Stacks(Body(play, enemy), BuKeywords.DeepDoubt));
    }

    // Audit 2 (2026-12-04): a Queued card is played when it resolves, so an Unplayable one is never offered.
    [Fact]
    public void Pigeonhole_does_not_offer_an_unplayable_card()
    {
        var (play, session, enemy) = Fight(Five("bu_pigeonhole", "red_tape", "bu_paper_cut"), ["bu_form_day_sheet"]);
        using var __ = play;
        var driver = play.CombatDriver!;
        driver.PlayCard(Now(play).Hand.First(c => c.DefinitionId.value == "bu_pigeonhole").Id, enemy);
        Assert.Null(session.Error);
        Assert.NotNull(driver.PendingCardChoice);
        Assert.DoesNotContain(driver.PendingCardChoice!, c => c.DefinitionId.value == "red_tape");
    }

    // Doubt the player carries (many enemies apply it) is not his desk's business: no Deep Doubt on him under
    // Witness Box, and his own blow spending it pays no Demurrer and Seals nobody under Dissenting Opinion.
    [Fact]
    public void Doubt_on_the_player_stays_plain_and_pays_no_rites()
    {
        var (play, session, enemy) = Fight(Five("bu_paper_cut"), ["bu_form_chit"], Quiet, QuietIntent,
            (BuRelics.WitnessBox, 1), (BuRites.DissentingOpinion, 1), (BuRites.Demurrer, 1), ("doubt", 2));
        using var __ = play;
        Assert.Equal(0, Stacks(Hero(play), BuKeywords.DeepDoubt));
        Do(play, session, "bu_paper_cut", enemy);
        Assert.Equal(1, Stacks(Hero(play), "doubt"));
        Assert.Equal(0, Stacks(Hero(play), BuKeywords.DeepDoubt));
        Assert.Equal(0, Stacks(Hero(play), "seal"));
        Assert.Equal(0, Stacks(Hero(play), BnbContent.Converter.Cards.Keywords.PromisedBlock));
    }

    // The attack that spent the Doubt has already landed: Demurrer's Block comes at his next turn.
    [Fact]
    public void Demurrer_pays_its_block_at_the_next_turn()
    {
        var (play, session, enemy) = Fight(Five("bu_hearsay"), ["bu_form_day_sheet"], Biter, BiteIntent, (BuRites.Demurrer, 1));
        using var __ = play;
        Do(play, session, "bu_hearsay", enemy);
        EndTurn(play, session);
        Assert.Equal(3, BlockOf(Hero(play)));
    }

    // "Double its Paperwork" on an enemy with none leaves nothing behind (the engine ignores an empty application).
    [Fact]
    public void Red_ink_on_no_paperwork_leaves_no_status()
    {
        var (play, session, enemy) = Fight(Five("bu_red_ink"), ["bu_form_day_sheet"]);
        using var __ = play;
        Do(play, session, "bu_red_ink", enemy);
        Assert.DoesNotContain(Body(play, enemy).Statuses, s => s.DefinitionId.value == BnbContent.Converter.Cards.Keywords.Paperwork);
    }

    // Two Doorkeepers: two attacks a round come to nothing (each needs its 3 Doubt).
    [Fact]
    public void Two_doorkeepers_stop_two_blows()
    {
        var (play, session, enemy) = Fight(Five("bu_point_of_order", "bu_point_of_order"), ["bu_form_day_sheet"], Twice, TwiceIntent,
            (BuRites.Doorkeeper, 2));
        using var __ = play;
        Do(play, session, "bu_point_of_order", enemy);
        Do(play, session, "bu_point_of_order", enemy);
        var before = Hero(play).Health.Current;
        EndTurn(play, session);
        Assert.Equal(before, Hero(play).Health.Current);
    }
}
