using BnbContent.Converter;
using RogueDeck.Core.Combat;
using static BnbContent.Tests.RelicBench;

namespace BnbContent.Tests;

// THE BOSS RELICS OF ACTS I AND II, EACH HELD TO ITS TEXT (relic audit 2026-11-25). Every clause of the line the
// player reads — its numbers, its moment, who it touches, whether it resets and whether it fires once — is one
// scenario on a held-still fight. A five-card deck is drawn whole every turn, so a test knows its hand.
public class BossRelicAuditActOneTwoTests
{
    private const string Cut = "paper_cut";               // Deed, 1 Energy, 6 damage
    private const string Big = "blacklisted";             // Deed, 1 Energy, 14 damage
    private const string Cower = "cower_behind_a_desk";   // Working, 1 Energy, 5 Block
    private const string Rite = "bill_of_attainder";      // Rite, 1 Energy, exhausts
    private const string Notes = "scattered_notes";       // Working, 0 Energy: discard 1, draw 2
    private const string Held = HeldEnergy.Id;

    private static readonly (string, string, int?)[] Biter = [(RelicBench.Biter, BiteIntent, 999)];
    private static readonly (string, string, int?)[] Twice = [(RelicBench.Twice, TwiceIntent, 999)];
    private static readonly (string, string, int?)[] Striker = [(Quiet, "etched_subsection", null)]; // 7 and a Doubt

    // A bench whose enemies outlast any test here.
    private static RelicBench Bench(string relic, string[] deck, int energy = 3,
        (string, string, int?)[]? roster = null, string[]? more = null) =>
        Arm(relic, deck, energy, roster: roster ?? [(Quiet, QuietIntent, 999)], more: more);

    // Play this very copy; the Energy it took.
    private static int Spend(RelicBench b, CardInstance card)
    {
        var before = b.Energy;
        b.Play.CombatDriver!.PlayCard(card.Id, b.Enemy);
        Assert.Null(b.Session.Error);
        return before - b.Energy;
    }

    private static int Spend(RelicBench b, string card) =>
        Spend(b, b.Now.Hand.First(c => c.DefinitionId.value == card));

    private static IEnumerable<CardInstance> AllCards(RelicBench b) =>
        new[] { CardZone.Hand, CardZone.DrawPile, CardZone.DiscardPile }
            .SelectMany(z => b.Now.State.CardZonesByCombatant[b.Now.HeroId].GetCardsInZone(z));

    private static int Delta(CardInstance c) =>
        c.MarkCounters.TryGetValue(StandardCombatIds.CardCostDeltaCounter, out var d) ? d : 0;

    private static bool Marked(CardInstance c, string mark) => c.HasMark(new TagId(mark));

    private static int EnemyBlock(RelicBench b) => LieutenantTests.Block(b.It);

    // ══ Act I ═════════════════════════════════════════════════════════════════════════════════════════════

    // ── The Deputy Undersecretary ─────────────────────────────────────────────────────────────────────────

    // "At the end of your turn, store up to 1 unspent Energy. You gain it next turn."
    [Fact]
    public void Unfinished_docket_stores_one_unspent_energy_and_pays_it_next_turn()
    {
        using var b = Bench("unfinished_docket", Times(Cut, 5));
        b.P(Cut);                       // 2 left unspent: only 1 is stored
        b.End();
        Assert.Equal(1, b.Stacks(Held));
        for (var i = 0; i < 4; i++)     // three from the pool, the fourth from the stored point
            b.P(Cut);
        Assert.Equal(0, b.Energy);
        Assert.Equal(0, b.Stacks(Held));
        b.End();                        // nothing left unspent: nothing stored
        Assert.Equal(0, b.Stacks(Held));
    }

    // "keep 1 card in hand. It costs 1 less" — one card at a time, kept until it is played, and only while it is kept.
    [Fact]
    public void Red_ribboned_matter_keeps_one_card_cheaper_until_it_is_played()
    {
        using var b = Bench("red_ribboned_matter", [Cut, Cut, Cut, Cut, Cower], energy: 9);
        b.Answer(pick: Cower);
        for (var i = 0; i < 4; i++)
            b.P(Cut);
        b.End();

        // Kept through the discard, still exactly one cheaper, and no second card is asked for.
        Assert.Null(b.Play.CombatDriver!.PendingCardChoice);
        Assert.Equal(5, b.Hand);
        Assert.Equal(0, Spend(b, Cower));
        b.End();

        // Played, it is an ordinary card again: a new one is chosen, and it pays full price.
        b.Answer(pick: Cut);
        Assert.Equal(1, Spend(b, Cower));
        b.End();
        // The ribboned Cut was kept, not played: it is still the one, and nothing new is asked.
        Assert.Null(b.Play.CombatDriver!.PendingCardChoice);
        Assert.Single(AllCards(b), c => Marked(c, "ribboned"));
        Assert.DoesNotContain(AllCards(b), c => c.DefinitionId.value == Cower && Delta(c) != 0);
    }

    // "gain 4 Block for each card left in your hand, up to 8."
    [Theory]
    [InlineData(4, 4)]   // one card left: 4 Block against the 10
    [InlineData(3, 8)]   // two left: 8
    [InlineData(1, 8)]   // four left: still 8
    [InlineData(5, 0)]   // none left: nothing
    public void Backlog_counterseal_pays_four_block_a_card_left_up_to_eight(int played, int block)
    {
        using var b = Bench("backlog_counterseal", Times(Cut, 5), energy: 9, roster: Twice);
        for (var i = 0; i < played; i++)
            b.P(Cut);
        var before = b.Health;
        b.End();
        Assert.Equal(10 - block, before - b.Health);
    }

    // Player log 2026-11-25: the last card of the turn drew (Scattered Notes), and two cards left in hand paid nothing.
    [Fact]
    public void Backlog_counterseal_counts_cards_a_drawing_last_card_brought_in()
    {
        using var b = Bench("backlog_counterseal", [Notes, Cut, Cut, Cut, Cut], energy: 9, roster: Twice);
        b.P(Cut); b.P(Cut); b.P(Cut);
        b.P(Notes, pick: Cut);          // discard the last Cut, draw two
        Assert.Equal(2, b.Hand);
        var before = b.Health;
        b.End();
        Assert.Equal(2, before - b.Health);   // 8 Block against 10
    }

    // ── The Queue Commissioner ────────────────────────────────────────────────────────────────────────────

    // "At the start of every second turn, gain 1 Energy and draw 1 card."
    [Fact]
    public void Brass_service_bell_rings_on_every_second_turn()
    {
        using var b = Bench("brass_service_bell", Times(Cut, 15));
        Assert.Equal((5, 0), (b.Hand, b.Stacks(Held)));
        b.End();
        Assert.Equal((6, 1), (b.Hand, b.Stacks(Held)));
        b.End();
        Assert.Equal((5, 1), (b.Hand, b.Stacks(Held)));
        b.End();
        Assert.Equal((6, 2), (b.Hand, b.Stacks(Held)));
    }

    // "The first time each turn you deal 15 or more damage, gain 8 Block."
    [Fact]
    public void Priority_sash_pays_once_a_turn_when_the_turns_damage_reaches_fifteen()
    {
        using var b = Bench("priority_sash", Times(Cut, 20), energy: 9, roster: Biter);
        b.P(Cut); b.P(Cut);              // 12
        Assert.Equal(0, b.Block);
        b.P(Cut);                        // 18: the sash pays on the card that crossed
        Assert.Equal(8, b.Block);
        b.P(Cut);
        Assert.Equal(8, b.Block);        // once a turn
        b.End();
        b.P(Cut); b.P(Cut);              // 12 this turn: last turn's damage does not count
        Assert.Equal(0, b.Block);
        b.P(Cut);                        // 18: a new turn pays again
        Assert.Equal(8, b.Block);
    }

    // "Two enemy turns in a row without losing HP: gain 1 Energy and draw 1 card."
    [Fact]
    public void Ivory_number_disc_pays_after_two_untouched_enemy_turns()
    {
        using var b = Bench("ivory_number_disc", Times(Cut, 20));
        b.End();
        Assert.Equal((5, 0), (b.Hand, b.Stacks(Held)));   // one untouched turn
        b.End();
        Assert.Equal((6, 1), (b.Hand, b.Stacks(Held)));   // two: called
        b.End();
        Assert.Equal((5, 1), (b.Hand, b.Stacks(Held)));   // the count started over
        b.End();
        Assert.Equal((6, 2), (b.Hand, b.Stacks(Held)));
    }

    [Fact]
    public void Ivory_number_disc_never_pays_while_the_enemy_hits()
    {
        using var b = Bench("ivory_number_disc", Times(Cut, 20), roster: Biter);
        for (var i = 0; i < 4; i++)
        {
            b.End();
            Assert.Equal((5, 0), (b.Hand, b.Stacks(Held)));
        }
    }

    // ── The Lord Sealkeeper ───────────────────────────────────────────────────────────────────────────────

    // "At the start of each combat, gain 1 Energy and draw 1 extra card."
    [Fact]
    public void Access_seal_shard_pays_once_as_the_fight_opens()
    {
        using var b = Bench("access_seal_shard", Times(Cut, 15));
        Assert.Equal((6, 1), (b.Hand, b.Stacks(Held)));
        b.End();
        Assert.Equal((5, 1), (b.Hand, b.Stacks(Held)));   // not again
    }

    // "gain 8 Block and refuse the first negative status applied to you."
    [Fact]
    public void Testimony_seal_shard_opens_with_block_and_refuses_the_first_affliction_only()
    {
        using var b = Bench("testimony_seal_shard", Times(Cut, 15), roster: Striker);
        Assert.Equal(8, b.Block);
        b.End();
        Assert.Equal(0, b.Stacks("doubt"));       // the first Doubt is refused
        Assert.Equal(0, b.Block);                 // the Block was the opening's only
        b.End();
        Assert.True(b.Stacks("doubt") > 0);       // the second lands
    }

    // "Your first Deed each turn deals 4 additional damage."
    [Fact]
    public void Execution_seal_shard_sharpens_the_first_deed_each_turn_and_does_not_stack()
    {
        using var b = Bench("execution_seal_shard", [Cut, Cut, Cut, Cut, Cower], energy: 9, roster: Biter);
        var hp = b.HealthOf(b.Enemy);
        b.P(Cower);                               // not a Deed: the seal waits
        b.P(Cut);
        Assert.Equal(10, hp - b.HealthOf(b.Enemy));
        b.P(Cut);
        Assert.Equal(16, hp - b.HealthOf(b.Enemy));
        b.End();
        b.End();                                  // a turn with no Deed at all
        hp = b.HealthOf(b.Enemy);
        b.P(Cut);
        Assert.Equal(10, hp - b.HealthOf(b.Enemy));   // +4, not +8
    }

    // ── The Municipal Dragon ──────────────────────────────────────────────────────────────────────────────

    // "Once per combat, when you run out of Energy with cards in hand, gain 2 Energy."
    [Fact]
    public void Stamped_expedition_writ_pays_two_once_when_you_run_dry_holding_cards()
    {
        using var b = Bench("stamped_expedition_writ", Times(Cut, 5));
        b.P(Cut); b.P(Cut);
        Assert.Equal(1, b.Energy);
        b.P(Cut);                                 // dry, two cards still in hand
        Assert.Equal(2, b.Energy);
        b.P(Cut); b.P(Cut);
        Assert.Equal(0, b.Energy);                // once
        b.End();
        b.P(Cut); b.P(Cut); b.P(Cut);
        Assert.Equal(0, b.Energy);                // once per combat
    }

    // Running dry on the last card is not running dry WITH CARDS IN HAND, and must not spend the writ.
    [Fact]
    public void Stamped_expedition_writ_is_not_spent_by_playing_out_the_hand()
    {
        using var b = Bench("stamped_expedition_writ", Times(Cut, 5), energy: 5);
        for (var i = 0; i < 5; i++)
            b.P(Cut);
        Assert.Equal((0, 0), (b.Energy, b.Counter("expedition_writ_done")));
    }

    // "...gain 1 Energy and strip every enemy's Block."
    [Fact]
    public void Civic_entry_warrant_pays_one_and_strips_every_enemy_once()
    {
        using var b = Bench("civic_entry_warrant", Times(Cut, 5),
            roster: [(Quiet, QuietIntent, 999), Biter[0]]);
        b.End();                                   // both tablets guard
        Assert.True(EnemyBlock(b) > 0);
        b.P(Cut, at: b.Enemies[1]); b.P(Cut, at: b.Enemies[1]);
        Assert.True(EnemyBlock(b) > 0);
        b.P(Cut, at: b.Enemies[1]);                // dry with two in hand
        Assert.Equal(1, b.Energy);
        Assert.Equal(0, EnemyBlock(b));
        b.P(Cut, at: b.Enemies[1]);
        b.End();
        b.P(Cut); b.P(Cut); b.P(Cut);
        Assert.Equal(0, b.Energy);                 // once per combat
    }

    [Fact]
    public void Civic_entry_warrant_is_not_spent_by_playing_out_the_hand()
    {
        using var b = Bench("civic_entry_warrant", Times(Cut, 5), energy: 5);
        for (var i = 0; i < 5; i++)
            b.P(Cut);
        Assert.Equal((0, 0), (b.Energy, b.Counter("civic_warrant_done")));
    }

    // "At the start of each combat, gain 8 Block."
    [Fact]
    public void Inspectors_brass_charter_guards_the_opening_only()
    {
        using var b = Bench("inspectors_brass_charter", Times(Cut, 15));
        Assert.Equal(8, b.Block);
        b.End();
        Assert.Equal(0, b.Block);
    }

    // ── The Living Charter ────────────────────────────────────────────────────────────────────────────────

    // "At the end of your turn, up to 8 Block carries into your next turn." What CARRIES is what the enemies left.
    [Theory]
    [InlineData(null, 2, 8)]     // 10 Block, untouched: 8 carry
    [InlineData("bite", 2, 4)]   // 10 Block, 6 knocked off: the 4 left carry
    [InlineData("bite", 1, 0)]   // 5 Block, all of it knocked off: nothing carries
    public void Continuance_fragment_carries_up_to_eight_of_what_is_left(string? enemy, int cowers, int carried)
    {
        using var b = Bench("continuance_fragment", Times(Cower, 5), roster: enemy is null ? null : Biter);
        for (var i = 0; i < cowers; i++)
            b.P(Cower);
        b.End();
        Assert.Equal(carried, b.Block);
    }

    // "The first time you have lost 12 HP in a combat, your next turn opens with 15 Block and 2 cards."
    [Fact]
    public void Right_of_redress_pays_the_turn_after_the_twelfth_hp_and_only_once()
    {
        using var b = Bench("right_of_redress", Times(Cut, 20), roster: Twice);
        b.End();                                   // 10 lost
        Assert.Equal((5, 0), (b.Hand, b.Block));
        b.End();                                   // 20 lost: this turn opens with the redress
        Assert.Equal((7, 15), (b.Hand, b.Block));
        b.End();
        Assert.Equal((5, 0), (b.Hand, b.Block));   // once
    }

    // "Once per combat, the enemies' next turn is appealed: they deal half damage."
    [Fact]
    public void Margin_of_appeal_halves_the_enemies_first_turn_only()
    {
        using var b = Bench("margin_of_appeal", Times(Cut, 15), roster: [Biter[0], Twice[0]]);
        var hp = b.Health;
        b.End();
        Assert.Equal(3 + 2 + 2, hp - b.Health);    // 6 → 3, 5 → 2 twice
        hp = b.Health;
        b.End();
        Assert.Equal(6 + 5 + 5, hp - b.Health);
    }

    // ══ Act II ════════════════════════════════════════════════════════════════════════════════════════════

    // ── The Whispering Catalogue ──────────────────────────────────────────────────────────────────────────

    // "Play 3+ cards or fewer than 3 — change from last turn for 1 Energy, repeat it for 6 Block." Paid next turn.
    [Fact]
    public void Errata_ribbon_pays_energy_for_a_change_of_pace_and_block_for_a_repeat()
    {
        using var b = Bench("errata_ribbon", Times(Cut, 20), energy: 9);
        b.P(Cut); b.P(Cut); b.P(Cut);              // busy
        b.End();
        Assert.Equal((0, 0), (b.Block, b.Stacks(Held)));   // nothing to compare the first turn with
        b.End();                                   // quiet: a change
        Assert.Equal((0, 1), (b.Block, b.Stacks(Held)));
        b.End();                                   // quiet again: a repeat
        Assert.Equal((6, 1), (b.Block, b.Stacks(Held)));
        b.P(Cut); b.P(Cut); b.P(Cut);              // busy: a change
        b.End();
        Assert.Equal((0, 2), (b.Block, b.Stacks(Held)));
    }

    // "The first time each turn you play a card of a different type than the one before, draw 1 and gain 3 Block."
    [Fact]
    public void Index_of_contradictions_pays_the_first_change_of_type_each_turn()
    {
        using var b = Bench("index_of_contradictions", [Cut, Cut, Cower, Rite, Cower], energy: 9);
        b.P(Cut); b.P(Cut);
        Assert.Equal((0, 3), (b.Block, b.Hand));
        b.P(Cower);                                // a change: 5 + 3 Block and a card
        Assert.Equal((8, 3), (b.Block, b.Hand));
        b.P(Rite);                                 // another change: nothing more this turn
        Assert.Equal((8, 2), (b.Block, b.Hand));
        b.End();
        b.P(Cut);                                  // a new turn pays again (the card before was the Rite)
        Assert.Equal(3, b.Block);
        b.P(Cower);
        Assert.Equal(8, b.Block);                  // and only once
    }

    // "The type you played most on turn 1 is registered: its first card each turn costs 1 less."
    [Fact]
    public void Registry_tab_discounts_the_first_card_of_the_registered_type_each_turn()
    {
        using var b = Bench("registry_tab", [Cut, Cut, Cut, Cower, Cower], energy: 9);
        Assert.Equal(1, Spend(b, Cut));            // nothing registered on turn 1
        b.P(Cut); b.P(Cut); b.P(Cower);            // Deeds 3, Workings 1
        b.End();

        // The first Deed PLAYED is the cheap one, whichever copy it is.
        Assert.Equal(1, Spend(b, Cower));
        Assert.Equal(0, Spend(b, b.Now.Hand.Last(c => c.DefinitionId.value == Cut)));
        Assert.Equal(1, Spend(b, Cut));
        b.End();

        // A turn that plays no Deed leaves no discount behind…
        b.End();
        // …and the next turn's is still exactly one.
        Assert.Equal(0, Spend(b, Cut));
        Assert.Equal(1, Spend(b, Cut));
        Assert.Equal(1, Spend(b, Cut));
    }

    // ── The Warden of Sealed Volumes ──────────────────────────────────────────────────────────────────────

    // "End a turn having played 2 cards or fewer and 1 card stays in hand, free next turn."
    [Fact]
    public void Custody_shackle_holds_a_card_after_a_quiet_turn_free_for_the_next_one_only()
    {
        using var b = Bench("custody_shackle", Times(Cut, 5), energy: 9);
        Spend(b, b.Now.Hand.Last());               // quiet (the first card in hand is the one held)
        b.End();
        var free = b.Now.Hand.Where(c => Delta(c) < 0).ToList();
        Assert.Single(free);
        Assert.Equal(0, Spend(b, free[0]));
        b.P(Cut); b.P(Cut);                        // three played: busy
        b.End();
        // Nothing held over a busy turn, and the card freed last turn is back to its price.
        Assert.All(b.Now.Hand, c => Assert.Equal(0, Delta(c)));
        Assert.Equal(1, Spend(b, free[0]));
    }

    // "On turn 1, seal a card of your choice in hand. Next turn it costs 0."
    [Fact]
    public void Master_release_key_seals_one_chosen_card_once_and_frees_it_for_one_turn()
    {
        using var b = Bench("master_release_key", [Cut, Cut, Cut, Cut, Cower], energy: 9);
        b.Answer(pick: Cower);
        for (var i = 0; i < 4; i++)
            b.P(Cut);
        b.End();
        Assert.Null(b.Play.CombatDriver!.PendingCardChoice);   // once a fight
        Assert.True(b.InHand(Cower));
        Assert.Equal(0, Spend(b, Cower));
        b.End();
        Assert.Equal(1, Spend(b, Cower));          // free for that one turn only
    }

    [Fact]
    public void Master_release_key_card_kept_unplayed_is_back_to_full_price()
    {
        using var b = Bench("master_release_key", [Cut, Cut, Cut, Cut, Cower], energy: 9);
        b.Answer(pick: Cower);
        b.End();
        b.End();                                   // the free turn passes unplayed
        Assert.Equal(1, Spend(b, Cower));
    }

    // "After each draw, 1 card in hand costs 1 less and gains you 4 Block when played." — one card, every turn.
    [Fact]
    public void Release_tag_tags_exactly_one_card_each_turn()
    {
        using var b = Bench("release_tag", Times(Cut, 5), energy: 9, roster: [(Quiet, QuietIntent, 999)]);
        int PlayAll()
        {
            var spent = 0;
            while (b.Hand > 0)
                spent += Spend(b, Cut);
            return spent;
        }
        Assert.Equal(4, PlayAll());
        Assert.Equal(4, b.Block);
        b.End();
        Assert.Equal(1, b.Now.Hand.Count(c => Marked(c, "evidence")));
        Assert.Equal(4, PlayAll());
        Assert.Equal(4, b.Block);
        b.End();
        b.End();                                   // a turn with the tagged card left unplayed
        Assert.Equal(1, b.Now.Hand.Count(c => Marked(c, "evidence")));
        Assert.Equal(4, PlayAll());
        Assert.Equal(4, b.Block);
    }

    // ── The Curator of Misplaced Hours ────────────────────────────────────────────────────────────────────

    // "Your last turn pays this one: no cards → 8 Block, 1–2 → 1 Energy, 3+ → draw 1."
    [Fact]
    public void Misdated_pocket_watch_pays_by_last_turns_count()
    {
        using var b = Bench("misdated_pocket_watch", Times(Cut, 20), energy: 9);
        Assert.Equal((5, 0, 0), (b.Hand, b.Block, b.Stacks(Held)));   // nothing on turn 1
        b.End();                                                     // none played
        Assert.Equal((5, 8, 0), (b.Hand, b.Block, b.Stacks(Held)));
        b.P(Cut); b.P(Cut);
        b.End();
        Assert.Equal((5, 0, 1), (b.Hand, b.Block, b.Stacks(Held)));
        b.P(Cut); b.P(Cut); b.P(Cut);
        b.End();
        Assert.Equal((6, 0, 1), (b.Hand, b.Block, b.Stacks(Held)));
    }

    // "Borrow 1 Energy at the start of a turn; the next turn repays it and gains 4 Block."
    [Fact]
    public void Borrowed_minute_lends_one_and_takes_it_back_with_block()
    {
        using var b = Bench("borrowed_minute", Times(Cut, 20));
        Assert.Equal((3, 1, 0), (b.Energy, b.Stacks(Held), b.Block));
        for (var i = 0; i < 4; i++)
            b.P(Cut);                                                   // the borrowed point spent
        b.End();
        Assert.Equal((2, 0, 4), (b.Energy, b.Stacks(Held), b.Block));   // repaid
        b.End();
        Assert.Equal((3, 1, 0), (b.Energy, b.Stacks(Held), b.Block));   // borrowed again
    }

    // "Turn 2: draw 2. Turn 3: gain 2 Energy. Turn 4: gain 15 Block."
    [Fact]
    public void Deferred_appointment_book_keeps_all_three_appointments_once()
    {
        using var b = Bench("deferred_appointment_book", Times(Cut, 20));
        Assert.Equal((5, 0, 0), (b.Hand, b.Stacks(Held), b.Block));
        b.End();
        Assert.Equal((7, 0, 0), (b.Hand, b.Stacks(Held), b.Block));
        b.End();
        Assert.Equal((5, 2, 0), (b.Hand, b.Stacks(Held), b.Block));
        b.End();
        Assert.Equal((5, 2, 15), (b.Hand, b.Stacks(Held), b.Block));
        b.End();
        Assert.Equal((5, 2, 0), (b.Hand, b.Stacks(Held), b.Block));
    }

    // ── The Auditor of Returned Lives ─────────────────────────────────────────────────────────────────────

    // "The first time each turn you play a second card of the same type, draw 1."
    [Fact]
    public void Identity_writ_draws_once_for_a_repeated_type_and_then_pays_no_block()
    {
        using var b = Bench("identity_writ", [Cut, Cut, Cut, Cower, Rite], energy: 9, roster: Biter);
        b.P(Cut);
        Assert.Equal(4, b.Hand);
        b.P(Cut);
        Assert.Equal(4, b.Hand);                   // drew one
        b.P(Cut);
        Assert.Equal(3, b.Hand);                   // once a turn
        var hp = b.Health;
        b.End();
        Assert.Equal(6, hp - b.Health);            // no Block: the turn repeated itself
    }

    // "If you never do, gain 5 Block at the end of the turn."
    [Fact]
    public void Identity_writ_guards_a_turn_that_never_repeats()
    {
        using var b = Bench("identity_writ", [Cut, Cut, Cut, Cower, Rite], energy: 9, roster: Biter);
        b.P(Cut); b.P(Rite);
        var hp = b.Health;
        b.End();
        Assert.Equal(1, hp - b.Health);            // 5 Block against 6
    }

    // "Every 4 Energy you spend on cards returns 1 Energy." What is SPENT, carried across turns.
    [Fact]
    public void Settled_ledger_returns_one_for_every_four_spent_across_turns()
    {
        using var b = Bench("settled_ledger", Times(Cut, 20));
        b.P(Cut); b.P(Cut); b.P(Cut);
        Assert.Equal(0, b.Energy);
        b.End();
        b.P(Cut);                                  // the fourth: one comes back
        Assert.Equal(3, b.Energy);
    }

    [Fact]
    public void Settled_ledger_counts_what_a_discounted_card_actually_cost()
    {
        using var b = Bench("settled_ledger", [Cut, Cut, Cut, Cut, Cower], energy: 9, more: ["red_ribboned_matter"]);
        b.Answer(pick: Cower);
        Assert.Equal(0, Spend(b, Cower));          // free: nothing spent
        b.P(Cut); b.P(Cut); b.P(Cut);
        Assert.Equal(6, b.Energy);                 // 3 spent: nothing back yet
        b.P(Cut);
        Assert.Equal(6, b.Energy);                 // the fourth spent comes straight back
    }

    // "After winning a combat, heal a quarter of the health you are missing, up to 10."
    [Theory]
    [InlineData(20)]
    [InlineData(-8)]
    public void Closure_writ_heals_a_quarter_of_what_is_missing_up_to_ten(int health)
    {
        int After(string[] relics)
        {
            using var max = RunBench.Start([RunBench.Fight]);
            var start = health > 0 ? health : max.MaxHealth + health;
            using var r = RunBench.Start([RunBench.Fight], relics: relics, health: start);
            r.Walk(x => { if (x.Play.CombatDriver?.Current is not null) { x.WinFight(); return true; } return false; });
            return r.Health;
        }
        using var probe = RunBench.Start([RunBench.Fight]);
        var maxHealth = probe.MaxHealth;
        var missing = health > 0 ? maxHealth - health : -health;
        Assert.Equal(Math.Min(10, missing / 4), After(["closure_writ"]) - After([]));
    }

    // ── The Grand Cross-Reference ─────────────────────────────────────────────────────────────────────────

    // "cards of other types cost 1 less until you follow it"
    [Fact]
    public void Premise_slip_discounts_other_types_until_the_premise_is_followed()
    {
        using var b = Bench("premise_slip", [Cut, Cut, Cower, Cower, Rite], energy: 9);
        Assert.Equal(1, Spend(b, Cut));            // the premise
        Assert.Equal(0, Spend(b, Cower));          // another type: 1 less, and the premise is followed
        Assert.Equal(1, Spend(b, Cower));          // no longer
        Assert.Equal(5 + 5, b.Block);              // no Block for following in another type
    }

    // "and following it in kind gains 6 Block."
    [Fact]
    public void Premise_slip_pays_six_block_for_following_in_kind()
    {
        using var b = Bench("premise_slip", [Cut, Cut, Cower, Cower, Rite], energy: 9);
        b.P(Cut);
        Assert.Equal(1, Spend(b, Cut));            // same type: full price
        Assert.Equal(6, b.Block);
        Assert.Equal(1, Spend(b, Cower));          // the premise is spent
        Assert.Equal(11, b.Block);
    }

    // A premise left unfollowed takes its discount with it when the turn ends.
    [Fact]
    public void Premise_slip_leaves_no_discount_behind_an_unfollowed_turn()
    {
        using var b = Bench("premise_slip", [Cut, Cut, Cower, Cower, Rite], energy: 9);
        b.P(Cut);
        b.End();
        Assert.DoesNotContain(AllCards(b), c => Delta(c) != 0);
        Assert.Equal(1, Spend(b, Cut));
        Assert.Equal(0, Spend(b, Cower));
        Assert.Equal(1, Spend(b, Cower));
    }

    // "1 card in hand is threaded: playing it draws a card that costs 1 less this turn."
    [Fact]
    public void Concordance_thread_threads_one_card_a_turn_whose_draw_is_cheaper_this_turn()
    {
        using var b = Bench("concordance_thread", Times(Cut, 10), energy: 9);
        var threaded = b.Now.Hand.Single(c => Marked(c, "threaded"));
        var before = b.Now.Hand.Select(c => c.Id).ToHashSet();
        Spend(b, threaded);
        var drawn = Assert.Single(b.Now.Hand, c => !before.Contains(c.Id));
        Assert.Equal(0, Spend(b, drawn));
        while (b.Hand > 0)
            b.P(Cut);
        b.End();
        // One thread a turn, and nothing left cheaper from the last one.
        Assert.Single(AllCards(b), c => Marked(c, "threaded"));
        Assert.DoesNotContain(AllCards(b), c => Delta(c) != 0);
    }

    [Fact]
    public void Concordance_thread_discount_is_for_this_turn_only()
    {
        using var b = Bench("concordance_thread", Times(Cut, 10), energy: 9);
        var threaded = b.Now.Hand.Single(c => Marked(c, "threaded"));
        var before = b.Now.Hand.Select(c => c.Id).ToHashSet();
        Spend(b, threaded);
        var drawn = b.Now.Hand.Single(c => !before.Contains(c.Id));
        b.End();
        Assert.DoesNotContain(AllCards(b), c => c.Id == drawn.Id && Delta(c) != 0);
    }

    // "The last card type you played decides your next turn: Deed → your first Deed deals 8 more…"
    [Fact]
    public void Conclusion_leaf_after_a_deed_sharpens_the_next_turns_first_deed()
    {
        using var b = Bench("conclusion_leaf", [Cut, Cut, Cut, Cut, Cower], energy: 9, roster: Biter);
        b.P(Cower); b.P(Cut);
        b.End();
        Assert.Equal(0, b.Block);
        var hp = b.HealthOf(b.Enemy);
        b.P(Cut);
        Assert.Equal(14, hp - b.HealthOf(b.Enemy));
        b.P(Cut);
        Assert.Equal(20, hp - b.HealthOf(b.Enemy));
    }

    // "…Working → 8 Block…" and a turn with no card decides nothing.
    [Fact]
    public void Conclusion_leaf_after_a_working_opens_with_block_and_after_nothing_with_nothing()
    {
        using var b = Bench("conclusion_leaf", [Cut, Cut, Cut, Cut, Cower], energy: 9);
        b.P(Cut); b.P(Cower);
        b.End();
        Assert.Equal((8, 5), (b.Block, b.Hand));
        b.End();
        Assert.Equal((0, 5), (b.Block, b.Hand));
    }

    // "…Rite → draw 1."
    [Fact]
    public void Conclusion_leaf_after_a_rite_draws_one()
    {
        using var b = Bench("conclusion_leaf", Times(Rite, 15), energy: 9);
        b.P(Rite);
        b.End();
        Assert.Equal((0, 6), (b.Block, b.Hand));
        b.End();
        Assert.Equal(5, b.Hand);
    }
}
