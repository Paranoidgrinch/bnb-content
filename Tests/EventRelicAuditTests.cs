using BnbContent.Converter;
using BnbContent.Converter.Relics;
using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Run;
using RogueDeck.Run;
using RogueDeck.Sandbox.Composition;
using static BnbContent.Tests.RelicBench;

namespace BnbContent.Tests;

// THE EVENT RELICS, EACH HELD TO ITS OWN TEXT (event relic audit of 2026-11-25). Every test sets up the one
// situation the text names, does it, and reads what changed off the live fight — numbers, timing, who is
// affected — and where the text has a limit ("once per combat", "the first", "each turn") a second play expects
// nothing more.
public class EventRelicAuditTests
{
    private const string Cut = "paper_cut";               // 1: Deed, deal 6
    private const string Cower = "cower_behind_a_desk";   // 1: Working, gain 5 Block
    private const string Permit = "permit_a38";           // 2: Working
    private const string Copy = "duplicate_copy";         // 0: Junk, exhausts
    private const string Misfiling = "secure_misfiling";  // 0: Working, draw 1 (a mid-turn draw)
    private const string Binder = "strong_binder";        // 1: Working, gain 7 Block, apply 1 Doubt
    private const string Sigil = "crossed_sigil";         // 0: Working, exhaust another card from hand, draw 2

    private const string Cart = "lock_cart";              // buffs itself: Strength +1, nothing else
    private const string CartIntent = "lock_the_load";
    private const string Tablet = "ordinance_tablet";     // 7 damage and a Doubt on the hero
    private const string Marking = "etched_subsection";
    private const string Thief = "hungry_grain_thief";    // 14 damage and a Burdened on the hero
    private const string Sack = "sack_weight";

    private static IReadOnlyList<CardInstance> Zone(RelicBench b, CardZone zone) =>
        b.Now.State.GetCardZones(b.Now.HeroId).GetCardsInZone(zone);

    private static int Delta(CardInstance card) => card.GetMarkCounter(StandardCombatIds.CardCostDeltaCounter);

    // What playing this exact copy costs: the Energy it takes.
    private static int Spend(RelicBench b, CardInstanceId card, CombatantId? at = null)
    {
        var before = b.Energy + b.Stacks(HeldEnergy.Id);
        b.Play.CombatDriver!.PlayCard(card, at ?? b.Enemy);
        Assert.Null(b.Session.Error);
        return before - (b.Energy + b.Stacks(HeldEnergy.Id));
    }

    // A bench over any probe — for a fight the stock RelicBench cannot set (an enemy opening with a status, the hero
    // standing on less than full health).
    private static RelicBench Bench(EncounterDefinition probe, string[] deck, string[] relics, int? health = null)
    {
        var (play, session, _) = FightProbe.Start(probe, deck, health: health, relics: relics);
        var combat = play.CombatDriver!.Current!;
        return new RelicBench
        {
            Play = play, Session = session,
            Enemies = combat.State.Combatants.Where(c => c.Id != combat.HeroId).Select(c => c.Id).ToList(),
        };
    }

    // ── Act I ─────────────────────────────────────────────────────────────────────────────────────────────

    // "Once per combat, the first non-Junk card you play is copied into your hand, and your next card costs 1 less."
    [Fact]
    public void Originality_stamp_copies_the_first_card_and_cheapens_the_next()
    {
        using var b = Arm("originality_stamp", [Cut, Permit, Cut, Cut, Cut], energy: 9);
        b.P(Cut);
        Assert.Equal(5, b.Hand);                                  // 5 - 1 + the copy
        Assert.Equal(1, Spend(b, b.Now.Hand.First(c => c.DefinitionId.value == Permit).Id));   // 2 - 1
        Assert.Equal(1, Spend(b, b.Now.Hand.First(c => c.DefinitionId.value == Cut).Id));      // the discount is spent
        Assert.Equal(3, b.Hand);                                  // and no second copy
    }

    // "...the first non-JUNK card": a Junk played first neither is copied nor spends the stamp.
    [Fact]
    public void Originality_stamp_is_not_spent_on_junk()
    {
        using var b = Arm("originality_stamp", [Copy, Cut, Cut, Cut, Cut], energy: 9);
        b.P(Copy);
        Assert.Equal(4, b.Hand);
        b.P(Cut);
        Assert.Equal(4, b.Hand);                                  // copied
    }

    // "Once per combat": the next turn's first card is not copied.
    [Fact]
    public void Originality_stamp_is_once_per_combat()
    {
        using var b = Arm("originality_stamp", Times(Cut, 20), energy: 9);
        b.P(Cut);
        b.End();
        var hand = b.Hand;
        b.P(Cut);
        Assert.Equal(hand - 1, b.Hand);
    }

    // "At the start of each combat, one card in your draw pile costs 1 less the first time you play it."
    [Fact]
    public void Unclaimed_property_tag_cheapens_one_draw_pile_card()
    {
        using var b = Arm("unclaimed_property_tag", Times(Cut, 6), energy: 9);
        var tagged = Assert.Single(Zone(b, CardZone.DrawPile));
        Assert.Equal(-1, Delta(tagged));
        Assert.All(b.Now.Hand, c => Assert.Equal(0, Delta(c)));
        b.End();
        Assert.Contains(b.Now.Hand, c => c.Id == tagged.Id);
        Assert.Equal(0, Spend(b, tagged.Id));
        // "the first time you play it": the next time the same card comes round, it is an ordinary one.
        while (b.Hand > 0)
            b.P(Cut);
        b.End();
        Assert.Contains(b.Now.Hand, c => c.Id == tagged.Id);
        Assert.Equal(1, Spend(b, tagged.Id));
    }

    // "Once per combat, a card still in your hand at the end of your turn goes back on top of your draw pile; next
    // turn you gain 1 Energy and draw 1."
    [Fact]
    public void Uncalled_ticket_pays_one_energy_and_one_card_once()
    {
        using var b = Arm("uncalled_ticket", Times(Cut, 30), energy: 3);
        b.P(Cut); b.P(Cut); b.P(Cut); b.P(Cut);                    // one left in hand
        b.End();
        Assert.Equal(6, b.Hand);                                   // 5 + 1
        Assert.Equal(4, b.Energy + b.Stacks(HeldEnergy.Id));       // 3 + 1
        b.P(Cut); b.P(Cut); b.P(Cut); b.P(Cut);                    // all four Energy spent, two cards left
        Assert.Equal(0, b.Energy + b.Stacks(HeldEnergy.Id));
        b.End();                                                   // the ticket is spent already
        Assert.Equal(5, b.Hand);
        Assert.Equal(3, b.Energy + b.Stacks(HeldEnergy.Id));
    }

    // "Start each combat with 6 Block."
    [Fact]
    public void Threshold_ward_opens_with_six_block()
    {
        using var b = Arm("threshold_ward", Times(Cut, 10));
        Assert.Equal(6, b.Block);
    }

    // "The first time an enemy gains a positive status each combat, gain 1 Energy and 6 Block." An enemy buffs itself
    // on ITS turn — the Energy and the Block have to be there for the player to use.
    [Fact]
    public void Threshold_ward_pays_when_an_enemy_is_blessed_and_only_once()
    {
        using var b = Arm("threshold_ward", Times(Cut, 30), energy: 3, roster: [(Cart, CartIntent, 999)]);
        b.P(Cut); b.P(Cut); b.P(Cut);
        b.End();                                                   // the cart locks its load: Strength +1
        Assert.True(b.StacksOn(b.Enemy, "strength") > 0);
        Assert.Equal(4, b.Energy + b.Stacks(HeldEnergy.Id));
        Assert.Equal(6, b.Block);
        b.P(Cut); b.P(Cut); b.P(Cut); b.P(Cut);
        b.End();                                                   // again: nothing more
        Assert.Equal(3, b.Energy + b.Stacks(HeldEnergy.Id));
        Assert.Equal(0, b.Block);
    }

    // The ward answers an ENEMY GAINING a POSITIVE status: a Doubt laid on a body that already carries Strength is
    // not one — the enemy's polarity, not the status's, was what the ward used to read.
    [Fact]
    public void Threshold_ward_ignores_a_debuff_on_an_already_blessed_enemy()
    {
        using var b = Bench(FightProbe.Solo(Quiet, QuietIntent, 3, ("strength", 1)), Times(Binder, 30),
            ["threshold_ward"]);
        Assert.Equal(0, b.Stacks(HeldEnergy.Id));                  // opening blessed is not gaining a blessing
        b.P(Binder);                                               // Doubt onto a Strength-bearing body
        b.End();
        Assert.Equal(0, b.Stacks(HeldEnergy.Id));
        Assert.Equal(0, b.Block);
    }

    // "Once, you may walk to any node in the next row, ignoring the paths." Taken at its door, it is one step.
    [Fact]
    public void Crossed_out_map_grants_exactly_one_step_off_the_paths()
    {
        using var r = RunBench.Start(["event:contradictory_map", RunBench.Fight]);
        r.Walk(x =>
        {
            if (x.Choices.Contains("fold")) { x.Pick("fold"); return true; }
            return false;
        });
        Assert.Contains(r.Run.Relics, rl => rl.Definition.Id.Value == "crossed_out_map");
        Assert.Equal(1, r.Run.UnrestrictedSteps);
    }

    // "At the start of each combat, one card in your draw pile costs 1 less this fight, and you draw 1 extra card."
    [Fact]
    public void Inherited_bone_folder_cheapens_one_card_and_draws_one_more()
    {
        using var b = Arm("inherited_bone_folder", Times(Cut, 12), energy: 9);
        Assert.Equal(6, b.Hand);
        var marked = Zone(b, CardZone.DrawPile).Concat(b.Now.Hand).Where(c => Delta(c) == -1).ToList();
        Assert.Single(marked);
        b.End();
        Assert.Equal(5, b.Hand);                                   // the extra card is the opening's only
    }

    // ── Act II ────────────────────────────────────────────────────────────────────────────────────────────

    private static CardInstance? Free(RelicBench b) =>
        b.Now.Hand.FirstOrDefault(c => Delta(c) <= -9);

    // "Once each combat, a card you end your turn still holding is waiting in your hand next turn, and it is free."
    [Fact]
    public void Unreturned_library_card_hands_back_a_held_card_free_once()
    {
        using var b = Arm("unreturned_library_card", Times(Cut, 30), energy: 3);
        b.P(Cut); b.P(Cut);                                        // three held
        b.End();
        Assert.Equal(6, b.Hand);                                   // 5 dealt + the one waiting
        var free = Free(b);
        Assert.NotNull(free);
        Assert.Equal(0, Spend(b, free!.Id));
        b.End();                                                   // once: nothing more comes back
        Assert.Equal(5, b.Hand);
        Assert.Null(Free(b));
    }

    // A turn that plays its whole hand holds nothing back, and must not use the card up.
    [Fact]
    public void Unreturned_library_card_is_not_spent_by_an_empty_hand()
    {
        using var b = Arm("unreturned_library_card", Times(Cut, 30), energy: 9);
        while (b.Hand > 0)
            b.P(Cut);
        b.End();
        Assert.Null(Free(b));
        b.End();                                                   // this time five were held
        Assert.NotNull(Free(b));
    }

    // "Once each combat, the label remembers a card you put down unplayed. When it next reaches your hand you draw 1
    // and it costs 1 less." A turn that plays everything puts nothing down, and must not spend the label.
    [Fact]
    public void Reversible_shelf_label_is_not_spent_by_an_empty_hand()
    {
        using var b = Arm("reversible_shelf_label", Times(Cut, 30), energy: 9);
        while (b.Hand > 0)
            b.P(Cut);
        b.End();
        b.End();                                                   // five put down unplayed
        Assert.Single(Zone(b, CardZone.DiscardPile), c => c.Marks.Contains(new TagId("shelf_labelled")));
    }

    // The label's card back in an opening hand: one more card, and one Energy cheaper.
    [Fact]
    public void Reversible_shelf_label_pays_when_the_card_comes_round()
    {
        // Six cards: the label goes on the held Permit, and turn 2 deals the whole deck again.
        using var b = Arm("reversible_shelf_label", [Permit, Cut, Cut, Cut, Cut], energy: 9);
        var permit = b.Now.Hand.First(c => c.DefinitionId.value == Permit).Id;
        b.P(Cut); b.P(Cut); b.P(Cut); b.P(Cut);
        b.End();                                                   // all five reshuffled and dealt again
        Assert.Contains(b.Now.Hand, c => c.Id == permit);
        Assert.Equal(1, Spend(b, permit));                         // 2 - 1
    }

    // "At each combat's opening one card in your hand is kept, costs 1 less, and cannot be marked by the archive."
    [Fact]
    public void Blank_cameo_keeps_one_card_and_cheapens_it()
    {
        using var b = Arm("blank_cameo", [Permit, Copy, Copy, Copy, Copy], energy: 9);
        var cameo = Assert.Single(b.Now.Hand, c => c.Marks.Contains(new TagId("blank_cameo_card")));
        Assert.Equal(Permit, cameo.DefinitionId.value);
        b.End();
        Assert.Contains(b.Now.Hand, c => c.Id == cameo.Id);        // kept through the turn's end
        Assert.Equal(1, Spend(b, cameo.Id));                       // 2 - 1
    }

    // "End a turn having played exactly 3 non-Junk cards and your next turn gains 1 Energy and 1 card."
    [Fact]
    public void Vow_bead_pays_for_exactly_three_real_cards()
    {
        using var b = Arm("vow_bead", Times(Cut, 30), energy: 3);
        b.P(Cut); b.P(Cut); b.P(Cut);
        b.End();
        Assert.Equal(6, b.Hand);
        Assert.Equal(4, b.Energy + b.Stacks(HeldEnergy.Id));
        b.P(Cut); b.P(Cut); b.P(Cut); b.P(Cut);                    // four real cards: not a kept vow
        b.End();
        Assert.Equal(5, b.Hand);
        Assert.Equal(3, b.Energy + b.Stacks(HeldEnergy.Id));
    }

    // Junk is not counted: three real cards and a Junk is still a kept vow.
    [Fact]
    public void Vow_bead_does_not_count_junk()
    {
        using var b = Arm("vow_bead", [Cut, Cut, Cut, Copy, Cut], energy: 3);
        b.P(Cut); b.P(Copy); b.P(Cut); b.P(Cut);
        b.End();
        Assert.Equal(4, b.Energy + b.Stacks(HeldEnergy.Id));
    }

    // "At each combat's opening one Deed or Working is sealed: the first time you play it, it comes back to your hand."
    [Fact]
    public void Inverted_sealstone_returns_the_card_when_played_and_only_once()
    {
        using var b = Arm("inverted_sealstone", Times(Cut, 30), energy: 9);
        var sealedCard = Assert.Single(b.Now.Hand, c => c.Marks.Contains(new TagId("inverted_seal")));
        b.Play.CombatDriver!.PlayCard(sealedCard.Id, b.Enemy);
        Assert.Contains(b.Now.Hand, c => c.Id == sealedCard.Id);   // straight back
        Assert.Equal(5, b.Hand);
        b.Play.CombatDriver!.PlayCard(sealedCard.Id, b.Enemy);
        Assert.DoesNotContain(b.Now.Hand, c => c.Id == sealedCard.Id);
        Assert.Contains(Zone(b, CardZone.DiscardPile), c => c.Id == sealedCard.Id);
    }

    // Only a PLAY turns the seal over: a sealed card merely held at the turn's end is discarded like any other.
    [Fact]
    public void Inverted_sealstone_does_not_retain_an_unplayed_card()
    {
        using var b = Arm("inverted_sealstone", Times(Cut, 30), energy: 9);
        var sealedCard = Assert.Single(b.Now.Hand, c => c.Marks.Contains(new TagId("inverted_seal")));
        foreach (var other in b.Now.Hand.Where(c => c.Id != sealedCard.Id).ToList())
            b.Play.CombatDriver!.PlayCard(other.Id, b.Enemy);
        b.End();
        Assert.DoesNotContain(b.Now.Hand, c => c.Id == sealedCard.Id);
    }

    // ── Act III ───────────────────────────────────────────────────────────────────────────────────────────

    // "The third real card you play each turn is put to the circle, and it answers: 10 Block, a card, or 7 damage to
    // everything standing."
    [Fact]
    public void Mootcap_asks_on_the_third_real_card_each_turn()
    {
        using var b = Arm("mootcap", [Cut, Copy, Cut, Cut, Cut], energy: 9,
            roster: [(Biter, BiteIntent, 999), (Twice, TwiceIntent, 999)]);
        b.P(Cut); b.P(Copy); b.P(Cut);                             // two real, one Junk: no question yet
        Assert.Null(b.Play.CombatDriver!.PendingOptionChoice);
        var block = b.Block;
        b.P(Cut, option: 0);
        Assert.Equal(block + 10, b.Block);
        b.P(Cut);                                                  // the fourth: no question
        Assert.Null(b.Play.CombatDriver!.PendingOptionChoice);
        b.End();
        b.P(Cut); b.P(Cut);
        var hand = b.Hand;
        b.P(Cut, option: 1);                                       // a new turn, a new circle: a card
        Assert.Equal(hand, b.Hand);
        b.End();
        var first = b.HealthOf(b.Enemies[0]);
        var second = b.HealthOf(b.Enemies[1]);
        b.P(Cut, at: b.Enemies[0]); b.P(Cut, at: b.Enemies[0]);
        b.P(Cut, at: b.Enemies[0], option: 2);                     // 7 to everything standing
        Assert.Equal(first - 18 - 7, b.HealthOf(b.Enemies[0]));
        Assert.Equal(second - 7, b.HealthOf(b.Enemies[1]));
    }

    // "An odd turn grows a spore and an even one costs you one. At three, the ring speaks: 1 Energy, an extra card
    // and 6 Block."
    [Fact]
    public void Dissenting_spore_grows_on_odd_turns_and_speaks_at_three()
    {
        using var b = Arm("dissenting_spore", Times(Cut, 40), energy: 3);
        b.P(Cut); b.End();                                         // odd: 1
        b.P(Cut); b.P(Cut); b.End();                               // even: 0
        Assert.Equal(0, b.Counter("dissenting_spore"));
        b.P(Cut); b.End();                                         // 1
        b.P(Cut); b.End();                                         // 2
        Assert.Equal(5, b.Hand);
        b.P(Cut); b.P(Cut); b.P(Cut); b.End();                     // 3 — the ring speaks at the next hand
        Assert.Equal(0, b.Counter("dissenting_spore"));
        Assert.Equal(6, b.Hand);
        Assert.Equal(4, b.Energy + b.Stacks(HeldEnergy.Id));
        Assert.Equal(6, b.Block);
    }

    // "Three real cards in a row, none cheaper than the one before: the third is worth 1 Energy and a card. Step out
    // of order and the line is broken for the turn."
    [Fact]
    public void Antway_marker_pays_a_rising_line_and_not_a_broken_one()
    {
        using var b = Arm("antway_marker", [Cut, Cut, Permit, Cut, Cut], energy: 9);
        b.P(Cut); b.P(Cut);
        var hand = b.Hand;
        var energy = b.Energy + b.Stacks(HeldEnergy.Id);
        b.P(Permit);                                               // 1, 1, 2: the line holds
        Assert.Equal(hand, b.Hand);                                // -1 played, +1 drawn
        Assert.Equal(energy - 2 + 1, b.Energy + b.Stacks(HeldEnergy.Id));
        b.End();
        b.P(Permit); b.P(Cut);                                     // 2, then 1: broken
        hand = b.Hand;
        b.P(Cut);
        Assert.Equal(hand - 1, b.Hand);
    }

    // "The first party to lay a hand on you is named the Respondent. While it is standing, one card in your hand each
    // turn costs 1 less."
    [Fact]
    public void Complaint_leaf_names_the_first_attacker_and_cheapens_one_card_a_turn()
    {
        using var b = Arm("complaint_leaf", Times(Cut, 40), energy: 9,
            roster: [(Biter, BiteIntent, 999), (Twice, TwiceIntent, 999)]);
        Assert.All(b.Now.Hand, c => Assert.Equal(0, Delta(c)));
        b.End();                                                   // both bite; only the first is named
        Assert.Contains(b.Body(b.Enemies[0]).Statuses, st => st.DefinitionId.value == ActThreeEventRelicRules.RespondentId);
        Assert.DoesNotContain(b.Body(b.Enemies[1]).Statuses, st => st.DefinitionId.value == ActThreeEventRelicRules.RespondentId);
        var cheap = Assert.Single(b.Now.Hand, c => Delta(c) == -1);
        Assert.Equal(0, Spend(b, cheap.Id));
        b.End();
        Assert.Single(b.Now.Hand, c => Delta(c) == -1);
    }

    // "...one card in your hand EACH TURN": a cheapened card put down unplayed is not still cheaper when it comes
    // round again.
    [Fact]
    public void Complaint_leaf_discount_lasts_the_turn()
    {
        using var b = Arm("complaint_leaf", Times(Cut, 40), energy: 9, roster: [(Biter, BiteIntent, 999)]);
        b.End();
        var cheap = Assert.Single(b.Now.Hand, c => Delta(c) == -1);
        b.End();                                                   // held, not played
        Assert.Equal(0, Delta(Zone(b, CardZone.DiscardPile).Single(c => c.Id == cheap.Id)));
    }

    // "While it is standing": once the Respondent is down, nothing is cheaper.
    [Fact]
    public void Complaint_leaf_stops_when_the_respondent_falls()
    {
        using var b = Arm("complaint_leaf", Times(Cut, 40), energy: 9,
            roster: [(Biter, BiteIntent, 12), (Twice, TwiceIntent, 999)]);
        b.End();
        b.P(Cut, at: b.Enemies[0]); b.P(Cut, at: b.Enemies[0]);   // 12: down
        b.End();
        Assert.DoesNotContain(b.Now.Hand, c => Delta(c) == -1);
    }

    // "You have been welcomed. Every combat opens with 8 Block and 1 Safe-Conduct."
    [Fact]
    public void Guest_right_brooch_opens_with_eight_block_and_a_safe_conduct()
    {
        using var b = Arm("guest_right_brooch", Times(Cut, 20));
        Assert.Equal(8, b.Block);
        Assert.Equal(1, b.Stacks(ActThree.SafeConductId));
        b.End();
        Assert.Equal(0, b.Block);
        Assert.Equal(1, b.Stacks(ActThree.SafeConductId));         // not a second one
    }
}
