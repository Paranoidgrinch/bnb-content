using BnbContent.Converter;
using BnbContent.Converter.Cards;
using BnbContent.Converter.Relics;
using RogueDeck.Core.Combat;
using RogueDeck.Run;
using static BnbContent.Tests.RunBench;

namespace BnbContent.Tests;

// What the Lieutenant run of 2026-11-23 (fights 14–26, replayed answer for answer) showed doing something other than
// its text says — the second half of the review. One test per finding, each held to the TEXT.
public class RunReviewTwoFixTestsB
{
    private const string Cut = "lt_watch_cut";   // 1 Energy, 6 damage, no Block of its own

    // Exactly five cards, the whole deck in the opening hand — so the hand is known whatever the shuffle.
    private static string[] Deck(params string[] first) => [.. first, .. Enumerable.Repeat(Cut, 5 - first.Length)];

    private static int CostDelta(CardInstance card) =>
        card.MarkCounters.GetValueOrDefault(StandardCombatIds.CardCostDeltaCounter);

    // ── Remembrance String: only what is RETAINED gets cheaper ────────────────────────────────────────────

    // "At the end of your turn, each card you Retain costs 1 less until it is played." A card the turn's end
    // discards was not retained.
    [Fact]
    public void The_remembrance_string_discounts_only_the_retained_card()
    {
        using var b = RelicBench.Arm("remembrance_string", Deck("third_and_final_writ"), energy: 9);
        b.End();   // the four Cuts are discarded (and dealt again), the Final Writ is retained
        var writ = b.Now.Hand.Single(c => c.DefinitionId.value == "third_and_final_writ");
        Assert.Equal(-1, CostDelta(writ));
        var cuts = b.Now.Hand.Where(c => c.DefinitionId.value == Cut).ToList();
        Assert.Equal(4, cuts.Count);
        Assert.All(cuts, c => Assert.Equal(0, CostDelta(c)));
    }

    // ── Hearth Kindling: what was thrown is what is drawn ─────────────────────────────────────────────────

    // "Discard any number of cards. Draw that many. Gain 4 Block for each." The Kindling as the third card of the
    // turn: Head of the Line draws 2 as it is played (the two Cuts already played, shuffled back), and all four
    // Cuts in hand are then thrown — four drawn back, 16 Block.
    [Fact]
    public void Hearth_kindling_draws_and_guards_for_every_card_thrown()
    {
        using var b = RelicBench.Arm("head_of_the_line", Deck("hearth_kindling+"), energy: 9);
        b.P(Cut);
        b.P(Cut);
        var block = b.Block;
        b.P("hearth_kindling+", option: 0, pick: Cut);
        b.Answer(option: 0, pick: Cut);
        b.Answer(option: 0, pick: Cut);
        b.Answer(option: 0, pick: Cut);
        Assert.Equal(block + 16, b.Block);
        Assert.Equal(4, b.Now.Hand.Count(c => c.DefinitionId.value == Cut));
    }

    // ── a bonus is part of the one blow ───────────────────────────────────────────────────────────────────

    private static int Dealt(string card, string[] before, int strength)
    {
        using var b = RelicBench.Arm(null, Deck([.. before, card]), energy: 9, hero: [("strength", strength)],
            roster: [(RelicBench.Quiet, RelicBench.QuietIntent, 400)]);
        foreach (var first in before)
            b.P(first);
        var health = b.HealthOf(b.Enemy);
        b.P(card);
        return health - b.HealthOf(b.Enemy);
    }

    // "Deal 16 damage. +10 if it is your first card this turn." One blow of 26: Strength 3 is added once.
    [Fact]
    public void Dawn_summons_first_card_is_one_blow()
    {
        Assert.Equal(16 + 10 + 3, Dealt("dawn_summons", [], 3));
        Assert.Equal(16 + 3, Dealt("dawn_summons", [Cut], 3));
    }

    // "Deal 4 damage. If you have played 2 or more cards this turn, deal 4 more."
    [Fact]
    public void Poppet_pins_more_is_part_of_the_one_blow()
    {
        Assert.Equal(4 + 4 + 3, Dealt("poppet_pin", [Cut, Cut], 3));
        Assert.Equal(4 + 3, Dealt("poppet_pin", [Cut], 3));
    }

    // "Deal 18 damage. If the target has no Paperwork… deal 5 additional damage."
    [Fact]
    public void Blank_warrants_additional_damage_is_part_of_the_one_blow()
    {
        Assert.Equal(18 + 5 + 3, Dealt("blank_warrant", [], 3));
    }

    // ── a card a fight lays in your hand is gone when an effect throws it ────────────────────────────────

    [Theory]
    [InlineData("return_slip")]
    [InlineData("borrowed_hour")]
    [InlineData("the_frogs_fare")]
    [InlineData("drink_from_the_cup")]
    public void A_given_card_is_marked_fleeting(string id) =>
        Assert.Contains(FightProbe.Game.Cards.Single(c => c.Id == id).Tags, t => t.value == CardAuthoring.FleetingTag);

    [Fact]
    public void A_given_card_discarded_by_an_effect_is_exhausted_not_shuffled_back()
    {
        using var b = RelicBench.Arm(null, Deck("borrowed_hour", "scattered_notes"), energy: 9);
        b.P("scattered_notes", pick: "borrowed_hour");
        var zones = b.Now.State.CardZonesByCombatant[b.Now.HeroId];
        Assert.DoesNotContain(zones.GetCardsInZone(CardZone.DiscardPile), c => c.DefinitionId.value == "borrowed_hour");
        Assert.Contains(zones.GetCardsInZone(CardZone.ExhaustPile), c => c.DefinitionId.value == "borrowed_hour");
    }

    // ── Cracked Bell Lip: once a fight, however many creditors ────────────────────────────────────────────

    // "The first Overdue filed against you each fight: 10 Block and a card." Two creditors file on one turn: one card.
    [Fact]
    public void The_bell_lip_pays_once_against_two_creditors()
    {
        using var b = RelicBench.Arm(EliteRelicRules.BellLipId, Deck(), energy: 3,
            roster: [("spare_life_jar", "borrowed_breath", null), ("dead_letter_ouroboros", "forwarding_loop", null)]);
        b.End();
        Assert.Equal(2, b.Stacks(ActTwo.OverdueId));
        Assert.Equal(5 + 1, b.Hand);
    }

    // ── Doubt: a quarter off the finished blow, one stack per attack ──────────────────────────────────────

    // "This character deals 25% less damage. Each of its actions that deals damage spends one stack." Strength 4 is
    // part of the blow Doubt softens: (6 + 4) × 0.75.
    [Fact]
    public void Doubt_softens_the_blow_with_its_strength()
    {
        using var b = RelicBench.Arm(null, Deck(), energy: 9, hero: [("doubt", 1), ("strength", 4)],
            roster: [(RelicBench.Quiet, RelicBench.QuietIntent, 400)]);
        var health = b.HealthOf(b.Enemy);
        b.P(Cut);
        Assert.Equal(7, health - b.HealthOf(b.Enemy));
        Assert.Equal(0, b.Stacks(Keywords.Doubt));
    }

    // Every hit of one attack is softened alike, and the one attack spends one stack.
    [Fact]
    public void Doubt_softens_every_hit_of_one_attack_and_spends_one_stack()
    {
        using var b = RelicBench.Arm(null, Deck("lt_pike_butt+"), energy: 9, hero: [("doubt", 1), ("strength", 4)],
            roster: [(RelicBench.Quiet, RelicBench.QuietIntent, 400)]);
        var health = b.HealthOf(b.Enemy);
        b.P("lt_pike_butt+");
        Assert.Equal(3 * 6, health - b.HealthOf(b.Enemy));   // (5 + 4) × 0.75, all three hits (was 7, 7, 9)
        Assert.Equal(0, b.Stacks(Keywords.Doubt));
        b.P(Cut);                                            // the next attack is whole: 6 + 4
        Assert.Equal(3 * 6 + 10, health - b.HealthOf(b.Enemy));
    }

    // ── what the texts say ────────────────────────────────────────────────────────────────────────────────

    private static string Text(string status) => FightProbe.Game.Statuses.Single(s => s.Id == status).DescriptionKey;

    [Fact]
    public void The_curators_texts_describe_the_borrowed_hour()
    {
        Assert.Contains("Borrowed Hour", Text("the_curator_of_misplaced_hours"));
        Assert.Contains("1 more damage", Text("kept_hours"));
        Assert.DoesNotContain("Each card you play", Text("the_curator_of_misplaced_hours"));
    }

    private static string Label(string action) => FightProbe.Game.EnemyActions.Single(a => a.Id == action).Intent.Label;

    [Fact]
    public void A_blow_struck_twice_is_labelled_per_hit()
    {
        Assert.EndsWith("8 dmg ×2", Label("grandmother_web.needle_leg_courtesy"));
        Assert.EndsWith("13 dmg ×2", FightProbe.Shipped.EnemyActions.Single(a => a.Id == "grandmother_web.needle_leg_courtesy").Intent.Label);
    }

    [Fact]
    public void Count_the_proper_order_says_it_counts_the_bearers()
    {
        Assert.Contains("12 dmg +4 per standing Bearer", Label("ant_queen_of_the_proper_line.count_the_proper_order"));
    }

    [Fact]
    public void The_tooth_paper_and_overdue_say_when_they_happen()
    {
        Assert.StartsWith("Every fight opens behind the tooth", Text(EliteRelicRules.ToothId(3)));
        Assert.DoesNotContain("enemy turn", FightProbe.Game.Presentation.Statuses["paperwork"].FlavorText);
        Assert.Contains("start of its turn", Text(ActTwo.OverdueId));
    }

    // ── Throat Coin: every victory WHILE you hold it ──────────────────────────────────────────────────────

    // "Every victory leaves 10 Gold." Held from the road's start, it pays every victory (the mark a pickup leaves
    // is cleared by the next room)…
    [Fact]
    public void The_throat_coin_pays_every_victory_while_held()
    {
        using var r = Start([Fight, Fight], relics: [EliteRelicRules.ThroatCoinId]);
        r.Walk(b =>
        {
            if (b.Play.CombatDriver?.Current is not null) { b.WinFight(); return true; }
            if (b.Session.IsAwaitingEntities) { b.Session.PickEntities([0]); return true; }
            if (b.Choices.Count == 0) return false;
            b.Pick(b.Choices[0]);
            return true;
        });
        Assert.Equal(20, r.Gold);
    }

    // …but taken as the Frog's reward, the victory that gave it is already over: the grant marks the coin new, and
    // a victory with the mark on pays nothing.
    [Fact]
    public void The_throat_coin_does_not_pay_for_the_fight_that_gave_it()
    {
        var coin = FinalRelics.All().Single(r => r.Id == EliteRelicRules.ThroatCoinId);
        var fresh = RelicAuthoring.FreshFlag(coin.Id);
        Assert.Contains(ConversionPools.Grant(coin), e => e is SetFlagRunEffect { Value: true } f && f.Flag == fresh);
        var won = new CombatResolvedRunEvent(new NodeId("frog"), CombatResult.Victory, 40, 0);
        var run = new RunState(new RunId("run"), new HealthState(40, 40), new RunMap([]));
        int Paid() => coin.RunPrograms!.Where(p => p.EventType == typeof(CombatResolvedRunEvent))
            .SelectMany(p => p.Build(won, run)).Count();
        Assert.Equal(1, Paid());          // held: the victory pays
        run.SetFlag(fresh, true);
        Assert.Equal(0, Paid());          // just won with it: nothing
    }
}
