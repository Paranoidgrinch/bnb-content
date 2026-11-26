using BnbContent.Converter.Relics;
using RogueDeck.Core.Combat;
using RogueDeck.Run;
using static BnbContent.Tests.RelicBench;

namespace BnbContent.Tests;

// THE ACT-III AND ACT-IV BOSS RELICS, EACH HELD TO ITS OWN TEXT (boss relic audit of 2026-11-25). Every test sets
// up the situation the text names, does it, and reads what changed off the live fight — the numbers, the moment, who
// is touched, and that a "once" happens once. Where the text has a limit, the test does it again and expects nothing.
public class BossRelicAuditActThreeFourTests
{
    private const string Cut = "paper_cut";              // Deed, 1: deal 6
    private const string Pin = "poppet_pin";             // Deed, 0: deal 4
    private const string Guard = "cower_behind_a_desk";  // Working, 1: 5 Block
    private const string Door = "barred_door";           // Working, 2: Retain, 14 Block
    private const string Junk = "misfiled_paper";        // Junk, 1: draw 1, Exhaust
    private const string Striking = "etched_subsection"; // the Quiet's other line: 7 damage and a Doubt
    private const string Quiet2 = "living_certificate";    // a second body that only guards…
    private const string Quiet2Intent = "fold_into_validity";
    private const string Biter2 = "margin_note_gnawer";    // …and a second that bites, for 7
    private const string Bite2Intent = "chew_the_blank_space";

    private static int Purse(RelicBench b) => b.Energy + b.Stacks("held_energy");
    private static int GuardOf(RelicBench b, CombatantId id) => LieutenantTests.Block(b.Body(id));
    private static int Count(RelicBench b, string card) => b.Now.Hand.Count(c => c.DefinitionId.value == card);
    private static int Discounted(RelicBench b) =>
        b.Now.Hand.Count(c => c.GetMarkCounter(StandardCombatIds.CardCostDeltaCounter) < 0);

    private static RelicBench Bench(string? relic, string[] deck, int energy = 3,
        (string Enemy, string Intent, int? Health)[]? roster = null, (string Status, int Stacks)[]? hero = null,
        int? health = null)
    {
        roster ??= [(Quiet, QuietIntent, null)];
        var probe = FightProbe.RosterAgainstHero("boss_relic_audit", energy, hero ?? [], roster);
        var (play, session, _) = FightProbe.Start(probe, deck, health: health,
            relics: relic is null ? [] : [relic]);
        var combat = play.CombatDriver!.Current!;
        var enemies = combat.State.Combatants.Where(c => c.Id != combat.HeroId).Select(c => c.Id).ToList();
        return new RelicBench { Play = play, Session = session, Enemies = enemies };
    }

    // ══ Act III ══════════════════════════════════════════════════════════════════════════════════════════════

    // "on a road turn your first real card costs 1 less, on a root turn you open with 10 Block."
    [Fact]
    public void Boundary_tally_road_discounts_the_first_real_card_and_root_opens_with_10_block()
    {
        using var b = Bench("boundary_tally", [Junk, Cut, Cut, Cut, Cut]);
        Assert.Equal(0, b.Block);                   // turn 1 is a road turn
        b.P(Junk);
        Assert.Equal(2, Purse(b));                  // Junk is not a real card: full price
        b.P(Cut);
        Assert.Equal(2, Purse(b));                  // the first real card: 1 less
        b.P(Cut);
        Assert.Equal(1, Purse(b));                  // the second: full price
        b.End();
        Assert.Equal(10, b.Block);                  // turn 2, root
        var purse = Purse(b);
        b.P(Cut);
        Assert.Equal(purse - 1, Purse(b));          // no discount on a root turn
        b.End();
        Assert.Equal(0, b.Block);                   // turn 3, road again
        purse = Purse(b);
        b.P(Cut);
        Assert.Equal(purse, Purse(b));
        Assert.Equal(0, Discounted(b));             // nothing left cheaper in hand to ride along
    }

    [Fact]
    public void Boundary_tallys_road_discount_does_not_go_to_junk()
    {
        using var b = Bench("boundary_tally", [Junk, Junk, Junk, Junk, Cut]);
        b.P(Junk);
        Assert.Equal(2, Purse(b));
        b.P(Cut);
        Assert.Equal(2, Purse(b));
    }

    // "Once a turn you may re-argue a card: discard one, draw one, and gain 1 Energy."
    [Fact]
    public void Counter_petition_twine_discards_draws_and_pays_once_a_turn()
    {
        using var b = Bench("counter_petition_twine", Times(Cut, 12));
        Assert.Equal(1, Count(b, ActThreeBossRelicCards.TwineId));
        var hand = b.Hand;
        var discard = b.Pile(CardZone.DiscardPile);
        b.P(ActThreeBossRelicCards.TwineId, pick: Cut);
        Assert.Equal(hand - 1 - 1 + 1, b.Hand);     // the twine and the discarded card out, one drawn
        Assert.Equal(discard + 1, b.Pile(CardZone.DiscardPile));
        Assert.Equal(4, Purse(b));
        Assert.Equal(0, Count(b, ActThreeBossRelicCards.TwineId));
        b.End();
        Assert.Equal(1, Count(b, ActThreeBossRelicCards.TwineId));
        b.End();                                     // not used: still exactly one
        Assert.Equal(1, Count(b, ActThreeBossRelicCards.TwineId));
    }

    // "Come through an enemy turn untouched for 1 Energy and a card; come through it hurt for 8 Block."
    [Fact]
    public void Signed_settlement_pays_for_an_untouched_night_and_guards_after_a_hurt_one()
    {
        using (var b = Bench("signed_settlement", Times(Guard, 12), roster: [(Biter, BiteIntent, null)]))
        {
            Assert.Equal(0, b.Stacks("held_energy"));   // the first turn is nobody's settlement
            Assert.Equal(5, b.Hand);
            b.P(Guard);
            b.P(Guard);                                   // 10 Block meets the bite of 6: untouched
            b.End();
            Assert.Equal(1, b.Stacks("held_energy"));
            Assert.Equal(6, b.Hand);
            Assert.Equal(0, b.Block);
            b.End();                                      // bitten through no Block
            Assert.Equal(8, b.Block);
            Assert.Equal(5, b.Hand);
        }
    }

    // "Your first real card each turn sets a price; the next card at that price is refunded. A turn with no match
    // ends in 5 Block."
    [Fact]
    public void Ring_of_passage_refunds_the_first_match_and_guards_an_unmatched_turn()
    {
        using (var b = Bench("countersealed_ring_of_passage", [Junk, Cut, Cut, Cut, Cut], energy: 4,
            roster: [(Biter, BiteIntent, null)]))
        {
            b.P(Junk);                                   // Junk sets nothing
            b.P(Cut);
            Assert.Equal(2, Purse(b));
            b.P(Cut);
            Assert.Equal(2, Purse(b));                   // the match: refunded
            b.P(Cut);
            Assert.Equal(1, Purse(b));                   // only the first match
            var health = b.Health;
            b.End();
            Assert.Equal(health - 6, b.Health);          // matched: no Block
        }
        using (var b = Bench("countersealed_ring_of_passage", [Cut, Pin, Pin, Pin, Pin],
            roster: [(Biter, BiteIntent, null)]))
        {
            b.P(Cut);
            b.P(Pin);                                    // 0 is not 1: no match
            Assert.Equal(2, Purse(b));
            var health = b.Health;
            b.End();
            Assert.Equal(health - 1, b.Health);          // 5 Block met the bite of 6
        }
    }

    // "Each turn, the fourth real card you play is refunded and draws a card."
    [Fact]
    public void Ring_of_restraint_refunds_the_fourth_real_card_and_draws()
    {
        using var b = Bench("countersealed_ring_of_restraint", Times(Cut, 15), energy: 6);
        for (var i = 0; i < 3; i++) b.P(Cut);
        Assert.Equal(3, Purse(b));
        Assert.Equal(2, b.Hand);
        b.P(Cut);
        Assert.Equal(3, Purse(b));                       // the fourth: refunded
        Assert.Equal(2, b.Hand);                         // …and drew one
        b.P(Cut);
        Assert.Equal(2, Purse(b));                       // the fifth: nothing
        Assert.Equal(1, b.Hand);
        b.End();
        var purse = Purse(b);
        for (var i = 0; i < 4; i++) b.P(Cut);
        Assert.Equal(purse - 3, Purse(b));               // again the next turn
    }

    // "Empty your hand of real cards and the next turn opens with 1 Energy and two extra cards; keep something back
    // and one card stays, cheaper."
    [Fact]
    public void Ring_of_keeping_pays_for_an_empty_hand()
    {
        using var b = Bench("countersealed_ring_of_keeping", Times(Cut, 15), energy: 5);
        for (var i = 0; i < 5; i++) b.P(Cut);
        Assert.Equal(0, b.Hand);
        b.End();
        Assert.Equal(7, b.Hand);
        Assert.Equal(1, b.Stacks("held_energy"));
    }

    [Fact]
    public void Ring_of_keeping_holds_one_card_back_cheaper_when_the_hand_is_not_emptied()
    {
        using var b = Bench("countersealed_ring_of_keeping", Times(Cut, 15));
        b.P(Cut);
        b.End();
        Assert.Equal(6, b.Hand);                         // one stayed with you
        Assert.Equal(0, b.Stacks("held_energy"));
        Assert.Equal(1, Discounted(b));                  // …a little cheaper
    }

    // "Once a turn you may take 2 Energy. End that turn with at least 1 Energy, or it costs you 6 HP."
    [Fact]
    public void Honey_spoon_gives_two_and_costs_six_only_when_the_promise_is_broken()
    {
        using (var b = Bench("honey_spoon", Times(Cut, 12)))
        {
            b.P(ActThreeBossRelicCards.HoneyId);
            Assert.Equal(5, Purse(b));
            b.P(Cut);
            b.P(Cut);
            var health = b.Health;
            b.End();                                     // 1 Energy left: kept
            Assert.Equal(health, b.Health);
        }
        using (var b = Bench("honey_spoon", Times(Cut, 12)))
        {
            b.P(ActThreeBossRelicCards.HoneyId);
            for (var i = 0; i < 5; i++) b.P(Cut);
            Assert.Equal(0, Purse(b));
            var health = b.Health;
            b.End();                                     // dry: broken
            Assert.Equal(health - 6, b.Health);
        }
        using (var b = Bench("honey_spoon", Times(Cut, 12)))
        {
            for (var i = 0; i < 3; i++) b.P(Cut);
            var health = b.Health;
            b.End();                                     // not taken: nothing owed
            Assert.Equal(health, b.Health);
            Assert.True(b.InHand(ActThreeBossRelicCards.HoneyId));
        }
    }

    // "Once a turn you may take 14 Block. End that turn holding a real card, or it costs you 6 HP."
    [Fact]
    public void Better_chair_cushion_gives_14_block_and_costs_six_only_for_an_empty_hand()
    {
        using (var b = Bench("better_chair_cushion", Times(Cut, 12)))
        {
            b.P(ActThreeBossRelicCards.CushionId);
            Assert.Equal(14, b.Block);
            b.P(Cut);
            var health = b.Health;
            b.End();                                     // four real cards still in hand: kept
            Assert.Equal(health, b.Health);
        }
        using (var b = Bench("better_chair_cushion", Times(Cut, 12), energy: 5))
        {
            b.P(ActThreeBossRelicCards.CushionId);
            for (var i = 0; i < 5; i++) b.P(Cut);
            Assert.Equal(0, b.Hand);
            var health = b.Health;
            b.End();
            Assert.Equal(health - 6, b.Health);
        }
    }

    // "Once a turn you may draw 2. Play no more than four real cards that turn, or it costs you 6 HP."
    [Fact]
    public void Last_slice_tin_draws_two_and_allows_four_real_cards()
    {
        using (var b = Bench("last_slice_tin", Times(Cut, 12), energy: 4))
        {
            b.P(ActThreeBossRelicCards.TinId);
            Assert.Equal(7, b.Hand);
            for (var i = 0; i < 4; i++) b.P(Cut);
            var health = b.Health;
            b.End();                                     // four real cards: kept
            Assert.Equal(health, b.Health);
        }
        using (var b = Bench("last_slice_tin", Times(Cut, 12), energy: 5))
        {
            b.P(ActThreeBossRelicCards.TinId);
            for (var i = 0; i < 5; i++) b.P(Cut);
            var health = b.Health;
            b.End();                                     // five: broken
            Assert.Equal(health - 6, b.Health);
        }
    }

    // "The largest thing on the field is a landmark: first bringing it past three quarters, half and a quarter
    // grants 1 Energy and a card."
    [Fact]
    public void Surveyed_milestone_pays_at_each_quarter_of_the_landmark()
    {
        using var b = Bench("surveyed_milestone", Times(Cut, 15), energy: 9, roster: [(Quiet, QuietIntent, 40)]);
        b.P(Cut);                                        // 34 of 40
        Assert.Equal(8, Purse(b));
        b.P(Cut);                                        // 28: past three quarters
        Assert.Equal(8, Purse(b));
        Assert.Equal(4, b.Hand);
        b.P(Cut);                                        // 22
        b.P(Cut);                                        // 16: past half
        Assert.Equal(7, Purse(b));
        b.P(Cut);                                        // 10: exactly a quarter, not past it
        Assert.Equal(6, Purse(b));
        b.P(Cut);                                        // 4: past a quarter
        Assert.Equal(6, Purse(b));
        b.End();
        var purse = Purse(b);
        b.P(Cut);                                        // nothing left to cross
        Assert.Equal(purse - 1, Purse(b));
    }

    [Fact]
    public void Surveyed_milestones_landmark_stays_the_largest_enemy_as_it_is_worn_down()
    {
        using var b = Bench("surveyed_milestone", Times(Cut, 15), energy: 5,
            roster: [(Quiet, QuietIntent, 40), (Quiet2, Quiet2Intent, 30)]);
        var big = b.Enemies.First(e => b.HealthOf(e) == 40);
        b.P(Cut, big);
        b.P(Cut, big);                                   // 28 of 40, below the other's 30
        Assert.Equal(4, Purse(b));                       // still the landmark: paid
    }

    // "End a turn with 12 Block or more and the cairn buries twelve of it; the next turn opens with 1 Energy and a
    // card."
    [Fact]
    public void Survey_cairn_buries_twelve_and_pays_the_next_turn()
    {
        using var b = Bench("survey_cairn", Times(Guard, 15), roster: [(Biter, BiteIntent, null)]);
        for (var i = 0; i < 3; i++) b.P(Guard);          // 15 Block
        var health = b.Health;
        b.End();
        Assert.Equal(health - 3, b.Health);              // 12 buried, 3 met the bite of 6
        Assert.Equal(1, b.Stacks("held_energy"));
        Assert.Equal(6, b.Hand);
        b.P(Guard);
        b.P(Guard);                                      // 10: not enough
        b.End();
        Assert.Equal(1, b.Stacks("held_energy"));        // the unspent one, nothing new
        Assert.Equal(5, b.Hand);
    }

    // "What the enemies take out of you is weight in the stone: next turn it is Block, and it is on your first
    // Deed. Up to 12."
    [Fact]
    public void Loadstone_cairn_turns_what_you_lost_into_block_and_a_heavier_first_deed()
    {
        using var b = Bench("loadstone_cairn", Times(Cut, 15),
            roster: [(Biter, BiteIntent, null), (Quiet, QuietIntent, 200)]);
        var biter = b.Enemies[0];
        var big = b.Enemies[1];
        b.End();                                         // bitten for 6
        Assert.Equal(6, b.Block);
        int Standing() => b.HealthOf(big) + GuardOf(b, big);   // the Quiet raises Block: count both
        var before = Standing();
        b.P(Cut, big);
        Assert.Equal(before - 12, Standing());           // the weight is on the Deed, at its target
        b.P(Cut, big);
        Assert.Equal(before - 18, Standing());           // only the first
        _ = biter;
    }

    [Fact]
    public void Loadstone_cairn_holds_at_most_twelve()
    {
        using var b = Bench("loadstone_cairn", Times(Guard, 15),
            roster: [(Biter, BiteIntent, null), (Biter2, Bite2Intent, null), (Twice, TwiceIntent, null)]);
        b.End();                                         // 6 + 7 + 10 = 23
        Assert.Equal(12, b.Block);
    }

    // "Once a turn the cup offers an Energy, a card or 10 Block. Take it and every enemy guards for 6."
    [Fact]
    public void Royal_grace_cup_gives_one_of_three_and_every_enemy_guards_six()
    {
        using var b = Bench("royal_grace_cup", Times(Cut, 15),
            roster: [(Biter, BiteIntent, null), (Biter2, Bite2Intent, null)]);
        b.P(ActThreeBossRelicCards.GraceId, option: 2);
        Assert.Equal(10, b.Block);
        Assert.All(b.Enemies, e => Assert.Equal(6, GuardOf(b, e)));
        Assert.False(b.InHand(ActThreeBossRelicCards.GraceId));
        b.End();
        var hand = b.Hand;
        b.P(ActThreeBossRelicCards.GraceId, option: 1);
        Assert.Equal(hand, b.Hand);                      // the cup out, a card in
        b.End();
        b.P(ActThreeBossRelicCards.GraceId, option: 0);
        Assert.Equal(4, Purse(b));
    }

    // "Spending your purse to the bottom is remembered, up to three times; open a turn owed all three and it pays 1
    // Energy, two cards and 8 Block."
    [Fact]
    public void Hollow_court_token_pays_after_three_turns_spent_to_the_bottom()
    {
        using var b = Bench("hollow_court_token", Times(Cut, 20));
        for (var turn = 1; turn <= 3; turn++)
        {
            for (var i = 0; i < 3; i++) b.P(Cut);
            Assert.Equal(turn, b.Counter("hollow_court_favor"));
            b.End();
        }
        Assert.Equal(8, b.Block);
        Assert.Equal(7, b.Hand);
        Assert.Equal(1, b.Stacks("held_energy"));
        Assert.Equal(0, b.Counter("hollow_court_favor"));
        b.End();
        Assert.Equal(0, b.Block);                        // spent: nothing the turn after
    }

    // "Once a combat: one enemy's guard is gone, you gain 10 Block against what it was about to do, and your next
    // card that turn is refunded."
    [Fact]
    public void Silver_name_tally_strips_the_named_enemy_guards_you_and_refunds_the_next_card()
    {
        using var b = Bench("silver_name_tally", Times(Cut, 15),
            roster: [(Quiet, QuietIntent, 60), (Quiet2, Quiet2Intent, 50)]);
        b.End();                                         // both guard on their turn
        var named = b.Enemies.First(e => b.HealthOf(e) == 60);   // not the weakest
        var other = b.Enemies.First(e => e != named);
        var otherGuard = GuardOf(b, other);
        Assert.True(GuardOf(b, named) > 0);
        b.P(ActThreeBossRelicCards.TallyId, named);
        Assert.Equal(0, GuardOf(b, named));
        Assert.Equal(otherGuard, GuardOf(b, other));
        Assert.Equal(10, b.Block);
        b.P(Cut, named);
        Assert.Equal(3, Purse(b));                       // the next card: refunded
        b.P(Cut, named);
        Assert.Equal(2, Purse(b));                       // only that one
        b.End();
        Assert.False(b.InHand(ActThreeBossRelicCards.TallyId));
        Assert.Equal(0, Discounted(b));
    }

    // ══ Act IV ═══════════════════════════════════════════════════════════════════════════════════════════════

    // "Gain 1 Energy at the start of each turn. Every enemy starts each combat with 1 Strength."
    [Fact]
    public void Crown_of_the_three_names_pays_an_energy_a_turn_and_strengthens_every_enemy_once()
    {
        using var b = Bench("crown_of_the_three_names", Times(Guard, 15),
            roster: [(Biter, BiteIntent, null), (Biter2, Bite2Intent, null)]);
        Assert.Equal(4, Purse(b));
        Assert.All(b.Enemies, e => Assert.Equal(1, b.StacksOn(e, "strength")));
        var health = b.Health;
        b.End();
        Assert.Equal(health - 15, b.Health);             // bites of 6 and 7, each + 1
        Assert.Equal(5, Purse(b));                       // one more, on top of the unspent one
        Assert.All(b.Enemies, e => Assert.Equal(1, b.StacksOn(e, "strength")));
    }

    // "Once a combat, every card in your hand is heard for nothing."
    [Fact]
    public void Edict_of_the_open_audience_frees_the_hand_for_one_turn_only()
    {
        using var b = Bench("edict_of_the_open_audience", [Cut, Cut, Cut, Cut, Cut]);
        b.P(ActFourBossRelicCards.AudienceId);
        for (var i = 0; i < 4; i++) b.P(Cut);
        Assert.Equal(3, Purse(b));                       // four cards, nothing paid
        b.End();                                         // one went to the discard pile unplayed
        Assert.False(b.InHand(ActFourBossRelicCards.AudienceId));
        Assert.Equal(0, Discounted(b));
        for (var i = 0; i < 3; i++) b.P(Cut);
        Assert.Equal(0, Purse(b));                       // full price again
    }

    [Fact]
    public void Edict_of_the_open_audience_does_not_free_a_card_drawn_afterwards()
    {
        using var b = Bench("edict_of_the_open_audience", Times(Junk, 12));
        b.P(ActFourBossRelicCards.AudienceId);
        b.P(Junk);                                       // free, and draws one
        Assert.Equal(1, b.Now.Hand.Count(c => c.GetMarkCounter(StandardCombatIds.CardCostDeltaCounter) == 0));
    }

    // "The first blow that would end you does not: you stand again, clean of every affliction, and the cartouche is
    // spent for good."
    [Fact]
    public void Eternal_cartouche_stands_you_up_once_cleansed()
    {
        using var b = Bench("eternal_cartouche", Times(Guard, 15), roster: [(Biter, BiteIntent, null)],
            hero: [("frail", 3)], health: 5);
        b.End();                                         // the bite of 6 onto 5
        Assert.False(b.Now.IsOver);
        Assert.Equal(BossRelicRules.CartoucheHealth, b.Health);
        Assert.Equal(0, b.Stacks("frail"));
        for (var turn = 0; turn < 5 && b.Play.CombatDriver!.Current is { IsOver: false }; turn++) b.End();
        Assert.True(b.Play.CombatDriver!.Current is null or { IsOver: true });   // the second blow ends it
    }

    [Fact]
    public void Eternal_cartouche_is_gone_from_the_run_once_spent()
    {
        using var run = RunBench.Start([RunBench.Fight], relics: ["eternal_cartouche"], health: 5,
            fight: FightProbe.Solo(Biter, BiteIntent, energy: 3));
        run.WinFight();
        Assert.True(run.Health > 0);
        Assert.Null(run.Run.FindRelic(new RelicId("eternal_cartouche")));
    }

    // "Every fight you win puts 15 HP back."
    [Fact]
    public void Granary_reserve_seal_heals_fifteen_after_a_won_fight()
    {
        using var run = RunBench.Start([RunBench.Fight, RunBench.Fight], relics: ["granary_reserve_seal"], health: 20);
        run.WinFight();
        Assert.Equal(35, run.Health);
    }

    // "Your first card each turn costs 1 less; the first card of another kind after it draws 1 and gains 8 Block."
    [Fact]
    public void Feather_cheapens_the_lead_and_pays_the_first_answer()
    {
        using var b = Bench("feather_of_perfect_measure", [Cut, Cut, Guard, Guard, Guard], energy: 4);
        b.P(Cut);
        Assert.Equal(4, Purse(b));                       // the lead: 1 less
        b.P(Cut);
        Assert.Equal(3, Purse(b));                       // same kind: nothing
        Assert.Equal(0, b.Block);
        var hand = b.Hand;
        b.P(Guard);
        Assert.Equal(13, b.Block);                       // the answer: 5 + 8
        Assert.Equal(hand, b.Hand);                      // …and drew one
        b.P(Guard);
        Assert.Equal(18, b.Block);                       // only the first answer
        b.End();
        var purse = Purse(b);
        b.P(Guard);
        Assert.Equal(purse, Purse(b));                   // a new turn, a new lead
    }

    // "Every third turn the court sits: enemy guards fall and you strike 30% harder. You read one judgment further
    // ahead than anyone else."
    [Fact]
    public void Acquittal_scarab_sits_every_third_turn()
    {
        using var b = Bench("acquittal_scarab", Times(Cut, 20), roster: [(Quiet, QuietIntent, 300)]);
        var hp = b.HealthOf(b.Enemy);
        b.P(Cut);
        Assert.Equal(hp - 6, b.HealthOf(b.Enemy));
        b.End();
        Assert.True(LieutenantTests.Block(b.It) > 0);    // turn 2: it stands guarded
        b.End();
        Assert.Equal(0, LieutenantTests.Block(b.It));    // turn 3: the court sits
        hp = b.HealthOf(b.Enemy);
        b.P(Cut);
        Assert.Equal(hp - 7, b.HealthOf(b.Enemy));       // 6, 30% harder
        b.End();
        Assert.True(LieutenantTests.Block(b.It) > 0);    // turn 4: risen again
        var guard = LieutenantTests.Block(b.It);
        hp = b.HealthOf(b.Enemy);
        b.P(Cut);
        Assert.Equal(guard >= 6 ? hp : hp - (6 - guard), b.HealthOf(b.Enemy));
        Assert.Equal(1, b.Now.HeroDisclosure.IntentLookahead);
    }

    // "End a turn with as many Deeds as Workings, one of each at least, to heal 2 and open the next turn with an
    // Energy. An unbalanced turn ends in 12 Block."
    [Fact]
    public void Balance_of_the_two_pans_heals_and_pays_a_balanced_turn_and_guards_an_unbalanced_one()
    {
        using var b = Bench("balance_of_the_two_pans", [Cut, Cut, Guard, Guard, Guard],
            roster: [(Biter, BiteIntent, null)], health: 30);
        b.P(Cut);
        b.P(Guard);
        b.End();                                         // balanced: +2, then the bite of 6 on 5 Block
        Assert.Equal(31, b.Health);
        Assert.Equal(1, b.Stacks("held_energy"));
        b.P(Cut);
        var health = b.Health;
        b.End();                                         // unbalanced: 12 Block
        Assert.Equal(health, b.Health);
        b.End();                                         // nothing played is unbalanced too
        Assert.Equal(health, b.Health);
    }

    [Fact]
    public void Balance_of_the_two_pans_heals_at_most_ten_a_fight()
    {
        using var b = Bench("balance_of_the_two_pans", [Cut, Cut, Guard, Guard, Guard],
            roster: [(Quiet, QuietIntent, 500)], health: 20);
        for (var turn = 0; turn < 7; turn++)
        {
            b.P(Cut);
            b.P(Guard);
            b.End();
        }
        Assert.Equal(30, b.Health);
    }

    // "Half of whatever Block you still hold at the end of a turn is still there at the start of the next."
    [Fact]
    public void Impossible_capstone_keeps_half_the_block()
    {
        using var b = Bench("impossible_capstone", Times(Guard, 15));
        for (var i = 0; i < 3; i++) b.P(Guard);
        b.End();
        Assert.Equal(7, b.Block);
        b.End();
        Assert.Equal(3, b.Block);
    }

    // "Every sixth real card you play in a fight happens twice, and the second time is free."
    [Fact]
    public void Pyramidion_repeats_every_sixth_real_card_on_its_own_target()
    {
        using var b = Bench("pyramidion_of_repetition", Times(Cut, 20),
            roster: [(Quiet, QuietIntent, 300), (Quiet2, Quiet2Intent, 100)]);
        var big = b.Enemies.First(e => b.HealthOf(e) == 300);
        var small = b.Enemies.First(e => e != big);
        int Standing() => b.HealthOf(big) + GuardOf(b, big);   // the Quiet raises Block: count both
        for (var i = 0; i < 3; i++) b.P(Cut, big);
        b.End();
        var hp = Standing();
        b.P(Cut, big);
        b.P(Cut, big);
        Assert.Equal(hp - 12, Standing());
        b.P(Cut, big);                                   // the sixth
        Assert.Equal(hp - 24, Standing());               // twice, at its own target
        Assert.Equal(100, b.HealthOf(small));
        Assert.Equal(0, Purse(b));                       // the repeat cost nothing
    }

    // "The first time in a turn you follow a card with one of another kind, up to 2 Energy comes back. A turn that
    // never bends ends in 10 Block."
    [Fact]
    public void Crooked_plumb_line_refunds_the_first_bend_and_guards_a_straight_turn()
    {
        using (var b = Bench("crooked_plumb_line", [Cut, Junk, Guard, Cut, Door], energy: 5,
            roster: [(Biter, BiteIntent, null)]))
        {
            b.P(Cut);
            b.P(Junk);                                   // Junk does not count
            Assert.Equal(3, Purse(b));
            b.P(Guard);
            Assert.Equal(3, Purse(b));                   // the bend: refunded
            b.P(Cut);
            Assert.Equal(2, Purse(b));                   // only the first
            var health = b.Health;
            b.End();
            Assert.Equal(health - 1, b.Health);          // bent: no Block, the Guard's 5 met 6
        }
        using (var b = Bench("crooked_plumb_line", [Cut, Door, Pin, Pin, Pin], energy: 3))
        {
            b.P(Cut);
            b.P(Door);
            Assert.Equal(2, Purse(b));                   // up to 2 came back
        }
        using (var b = Bench("crooked_plumb_line", Times(Cut, 12), roster: [(Biter, BiteIntent, null)]))
        {
            b.P(Cut);
            b.P(Cut);
            var health = b.Health;
            b.End();
            Assert.Equal(health, b.Health);              // straight: 10 Block
        }
    }

    // "Energy you do not spend is stored, and it comes back the moment you run out."
    [Fact]
    public void Black_granary_key_stores_unspent_energy()
    {
        using var b = Bench("black_granary_key", Times(Cut, 15));
        b.P(Cut);
        b.End();
        Assert.Equal(2, b.Stacks("held_energy"));
        Assert.Equal(5, Purse(b));
        for (var i = 0; i < 3; i++) b.P(Cut);
        Assert.Equal(2, b.Energy);                       // ran out: the stored two arrived
    }

    // "The fourth real card of a turn is free and draws you another. A turn that never gets there ends in 10 Block."
    [Fact]
    public void Ration_seal_frees_the_fourth_card_and_guards_a_short_turn()
    {
        using (var b = Bench("ration_seal", Times(Cut, 15), energy: 5))
        {
            for (var i = 0; i < 3; i++) b.P(Cut);
            b.P(Cut);
            Assert.Equal(2, Purse(b));                   // the fourth: free
            Assert.Equal(2, b.Hand);                     // …and drew one
            b.P(Cut);
            Assert.Equal(1, Purse(b));
        }
        using (var b = Bench("ration_seal", Times(Cut, 15), roster: [(Biter, BiteIntent, null)]))
        {
            for (var i = 0; i < 3; i++) b.P(Cut);
            var health = b.Health;
            b.End();
            Assert.Equal(health, b.Health);              // three: 10 Block
        }
    }

    // "The first real card you play each turn is copied down; the copy is in your hand next turn, and it is free."
    [Fact]
    public void Palimpsest_reed_hands_a_free_copy_back_next_turn()
    {
        using var b = Bench("palimpsest_reed", [Cut, Cut, Cut, Cut, Cut]);
        b.P(Cut);
        b.P(Cut);
        b.End();                                         // the discard pile is shuffled back for the next hand
        // The copy is in the hand — drawn with the reshuffle or fetched after it, either way exactly one.
        Assert.Single(b.Now.Hand, c => c.HasMark(StandardCombatIds.TemporaryCopyMark));
        var copy = b.Now.Hand.Single(c => c.GetMarkCounter(StandardCombatIds.CardCostDeltaCounter) < 0);
        b.Play.CombatDriver!.PlayCard(copy.Id, b.Enemy);
        Assert.Equal(3, Purse(b));                       // free
        Assert.Equal(1, b.Pile(CardZone.ExhaustPile));   // and spent
    }

    // "Once a combat you may erase what the enemies were about to do; they guard for 20 instead."
    [Fact]
    public void Erasure_tablet_erases_every_enemy_line_once_a_combat()
    {
        using var b = Bench("erasure_tablet", Times(Cut, 15),
            roster: [(Biter, BiteIntent, null), (Quiet, Striking, null)]);
        b.P(ActFourBossRelicCards.ErasureId);
        var health = b.Health;
        b.End();
        Assert.Equal(health, b.Health);                  // nothing they were about to do happened
        // The text promises no damage, not no effect: the Striking line's Doubt may still land.
        Assert.All(b.Enemies, e => Assert.Equal(20, GuardOf(b, e)));
        Assert.False(b.InHand(ActFourBossRelicCards.ErasureId));
        b.End();
        Assert.True(b.Health < health);                  // the next turn they act again
    }

    // "Once a turn you may correct the record: a card away, a card back out of the discard pile, and the one you take
    // back comes cheaper."
    [Fact]
    public void Correction_reed_trades_a_card_for_a_cheaper_one_from_the_discard_once_a_turn()
    {
        using var b = Bench("correction_reed", [Cut, Cut, Cut, Door, .. Times(Guard, 16)]);   // big enough that turn 2 does not reshuffle
        var hand = b.Hand;
        b.P(ActFourBossRelicCards.CorrectionId);        // nothing in the discard pile: draw 1
        Assert.Equal(hand, b.Hand);
        b.End();
        Assert.True(b.InHand(ActFourBossRelicCards.CorrectionId));
        hand = b.Hand;
        var discard = b.Pile(CardZone.DiscardPile);
        b.Play.CombatDriver!.PlayCard(b.Now.Hand.First(c => c.DefinitionId.value == ActFourBossRelicCards.CorrectionId).Id, b.Enemy);
        Assert.NotNull(b.Play.CombatDriver.PendingCardChoice);
        var away = b.Play.CombatDriver.PendingCardChoice![0];
        b.Play.CombatDriver.SupplyCardChoice([away.Id]);
        var back = b.Play.CombatDriver.PendingCardChoice!.First(c => c.Id != away.Id);
        b.Play.CombatDriver.SupplyCardChoice([back.Id]);
        Assert.Null(b.Session.Error);
        Assert.Equal(hand - 1, b.Hand);                  // the reed is spent, one out, one in
        Assert.Equal(discard, b.Pile(CardZone.DiscardPile));
        Assert.Contains(b.Now.Hand, c => c.Id == back.Id);
        Assert.Equal(-1, b.Now.Hand.Single(c => c.Id == back.Id)
            .GetMarkCounter(StandardCombatIds.CardCostDeltaCounter));
        Assert.Equal(1, Discounted(b));
        Assert.False(b.InHand(ActFourBossRelicCards.CorrectionId));
    }

    // "The fight opens with 12 Block, and the first two afflictions laid on you are refused outright."
    [Fact]
    public void Canopic_cabinet_opens_with_12_block_and_refuses_two_afflictions()
    {
        using var b = Bench("canopic_cabinet", Times(Guard, 15), roster: [(Quiet, Striking, null)]);
        Assert.Equal(12, b.Block);
        b.End();
        Assert.Equal(0, b.Stacks("doubt"));
        Assert.Equal(0, b.Block);                        // only the fight's opening
        b.End();
        Assert.Equal(0, b.Stacks("doubt"));
        b.End();
        Assert.True(b.Stacks("doubt") > 0);              // the third is laid
    }

    // "Once a fight, coming round below half your health strips every affliction and wraps you in 25 Block."
    [Fact]
    public void Resin_shroud_wraps_once_below_half()
    {
        using var b = Bench("resin_shroud", Times(Guard, 15), hero: [("frail", 3)], health: 20);
        Assert.Equal(25, b.Block);
        Assert.Equal(0, b.Stacks("frail"));
        b.End();
        Assert.Equal(0, b.Block);                        // once a fight
    }

    [Fact]
    public void Resin_shroud_waits_until_you_come_round_below_half()
    {
        using var b = Bench("resin_shroud", Times(Guard, 15), roster: [(Biter, BiteIntent, null)], health: 40);
        var max = b.Me.Health.Max;
        Assert.Equal(0, b.Block);
        for (var turn = 0; turn < 20 && b.Health * 2 >= max; turn++) b.End();
        Assert.Equal(25, b.Block);
    }

    // "Each turn the basin washes a stack off one of your afflictions — or gives you 12 Block if you have none."
    [Fact]
    public void Basin_of_black_natron_washes_a_stack_or_guards()
    {
        using (var b = Bench("basin_of_black_natron", Times(Guard, 15), hero: [("doubt", 2)]))
        {
            Assert.Equal(1, b.Stacks("doubt"));
            Assert.Equal(0, b.Block);
            b.End();
            Assert.Equal(0, b.Stacks("doubt"));
            b.End();
            Assert.Equal(12, b.Block);
        }
        using (var b = Bench("basin_of_black_natron", Times(Guard, 15)))
            Assert.Equal(12, b.Block);
    }

    // "Once a turn you may work the gate: 12 Block into an Energy, or an Energy into 12 Block."
    [Fact]
    public void Sluice_gate_trades_block_and_energy_once_a_turn()
    {
        using var b = Bench("sluice_gate_of_the_two_lands", Times(Guard, 15), energy: 4);
        b.P(ActFourBossRelicCards.SluiceId, option: 1);  // close: 1 Energy for 12 Block
        Assert.Equal(12, b.Block);
        Assert.Equal(3, Purse(b));
        Assert.False(b.InHand(ActFourBossRelicCards.SluiceId));
        b.End();
        for (var i = 0; i < 3; i++) b.P(Guard);          // 15 Block
        b.P(ActFourBossRelicCards.SluiceId, option: 0);  // open: 12 Block for 1 Energy
        Assert.Equal(3, b.Block);
        Assert.Equal(2, Purse(b));
    }

    // "How you ended decides how you open: dry, and the crown pays an Energy and a card; with something left, an
    // Energy and 15 Block. The first turn opens with 10 Block."
    [Fact]
    public void Flood_reckoning_crown_reads_how_the_last_turn_ended()
    {
        using var b = Bench("flood_reckoning_crown", Times(Cut, 20), roster: [(Quiet, QuietIntent, 300)]);
        Assert.Equal(10, b.Block);
        Assert.Equal(3, Purse(b));
        for (var i = 0; i < 3; i++) b.P(Cut);
        b.End();                                         // dry
        Assert.Equal(0, b.Block);
        Assert.Equal(6, b.Hand);
        Assert.Equal(4, Purse(b));
        b.P(Cut);
        b.End();                                         // something left (held arrived? no: 2 + 1 held left)
        Assert.Equal(15, b.Block);
        Assert.Equal(5, b.Hand);
    }

    // "Once a combat you may pour the whole hand away and draw seven fresh ones, with 2 Energy to spend on them."
    [Fact]
    public void Black_flood_vessel_pours_the_hand_away_once_a_combat()
    {
        using var b = Bench("black_flood_vessel", Times(Cut, 20));
        var away = b.Hand - 1;
        b.P(ActFourBossRelicCards.VesselId);
        Assert.Equal(7, b.Hand);
        Assert.Equal(away, b.Pile(CardZone.DiscardPile));   // the vessel itself is spent, not thrown in
        Assert.Equal(1, b.Pile(CardZone.ExhaustPile));
        Assert.Equal(5, Purse(b));
        b.End();
        Assert.False(b.InHand(ActFourBossRelicCards.VesselId));
    }
}
