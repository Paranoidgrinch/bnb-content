using BnbContent.Converter;
using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Sandbox.Run;
using RogueDeck.Scenario.Scripting;
using static BnbContent.Tests.LieutenantTests;

namespace BnbContent.Tests;

// What the Lieutenant run of 2026-11-23 (seed 1584233861, replayed answer for answer) showed doing something other
// than its text says — the first half of the fixes. One test per finding, each held to the TEXT.
public class RunReviewTwoFixTestsA
{
    private const string Cut = "lt_watch_cut";
    private static readonly string Lt = Converter.Lieutenant.LieutenantCharacter.Id;

    private static CombatantId Body(RunPlayback play, string enemyId) =>
        Now(play).State.Combatants.First(c => c.DefinitionId.value == enemyId).Id;

    private static IEnumerable<CardInstance> Cards(RunPlayback play, params CardZone[] zones) =>
        zones.SelectMany(z => Now(play).State.GetCardZones(Now(play).HeroId).GetCardsInZone(z));

    // ── Appellate Staircase: the Case climbs again after it was sent down ─────────────────────────────────

    // "Play a Deed each turn: the case goes down a step. Otherwise it climbs; at the top the ruling falls." A middle
    // step that climbed once, got the Case back and was not answered with a Deed hands it up again — it does not
    // announce a ruling only the top step can deliver (the top step then stood aside instead of attacking).
    [Fact]
    public void The_case_climbs_from_the_middle_step_a_second_time()
    {
        var (play, session, _) = FightProbe.Start(FightProbe.Authored("city_elite_appeal_01", energy: 9),
            [.. Enumerable.Repeat(Cut, 20)], health: 600, character: Lt);
        var lower = Body(play, "lower_appellate_step");
        var middle = Body(play, "middle_appellate_step");
        var upper = Body(play, "upper_appellate_step");
        bool Holds(CombatantId step) => Stacks(LieutenantTests.Body(play, step), PassiveStatuses.HoldsTheCaseId) > 0;

        Assert.True(Holds(lower));
        EndTurn(play, session);                    // no Deed: up to the middle
        Assert.True(Holds(middle));
        EndTurn(play, session);                    // no Deed: up to the top
        Assert.True(Holds(upper));
        Play(play, session, Cut, upper);           // a Deed: down to the middle
        EndTurn(play, session);
        Assert.True(Holds(middle));
        EndTurn(play, session);                    // no Deed: up again, no phantom ruling
        Assert.True(Holds(upper));
        Assert.False(Holds(middle));
        play.Dispose();
    }

    // "Await the Ruling" telegraphs the Block it gives, and to whom.
    [Fact]
    public void Await_the_ruling_telegraphs_its_block()
    {
        foreach (var action in FightProbe.Shipped.EnemyActions.Where(a => a.Id.Contains(".await_the_ruling")))
            Assert.Contains($"{RawIntentPrograms.AwaitTheRulingBlock} block", action.Intent.Label);
    }

    // ── Fanged Alphabet: nothing before a price is learned, then one card a turn ──────────────────────────

    private static bool Cited(CardInstance card) => card.HasMark(new TagId(ActTwo.AlphabetReferenceMark));

    // "Each turn it cites a card of the cost it learned": a 0-cost card was cited before anything was learned.
    [Fact]
    public void The_alphabet_cites_nothing_before_it_has_learned_a_cost()
    {
        var (play, session, _) = FightProbe.Start(FightProbe.Solo("fanged_alphabet", "re_index"),
            [.. Enumerable.Repeat("lt_witness", 20)], health: 400, character: Lt);
        Assert.DoesNotContain(Now(play).Hand, Cited);
        Assert.Null(session.Error);
        play.Dispose();
    }

    // …and a card that draws mid-turn does not have a second card cited (two Overdue in one turn in the run).
    [Fact]
    public void The_alphabet_cites_one_card_a_turn_whatever_draws()
    {
        var (play, session, alphabet) = FightProbe.Start(FightProbe.Solo("fanged_alphabet", "re_index", energy: 9),
            [.. Enumerable.Repeat("lamplit_study", 30)], health: 400, character: Lt);
        Play(play, session, "lamplit_study", alphabet);
        Play(play, session, "lamplit_study", alphabet);   // two at cost 1: it learns 1
        EndTurn(play, session);
        var cited = Now(play).Hand.Single(Cited);
        play.CombatDriver!.PlayCard(cited.Id, alphabet);  // answered, and it draws 2
        Assert.Null(session.Error);
        Assert.DoesNotContain(Now(play).Hand, Cited);
        play.Dispose();
    }

    // "Learned Bite: its attacks deal 3 more. Learning again adds nothing."
    [Fact]
    public void The_learned_bite_adds_three_however_often_it_learns()
    {
        var (play, session, alphabet) = FightProbe.Start(FightProbe.Solo("fanged_alphabet", "learned_letter", energy: 9),
            [.. Enumerable.Repeat(Cut, 20)], health: 400, character: Lt);
        for (var i = 0; i < 4; i++)
            Play(play, session, Cut, alphabet);           // three pairs in a row at cost 1
        var before = Hero(play).Health.Current;
        var written = int.Parse(System.Text.RegularExpressions.Regex.Match(
            FightProbe.Game.EnemyActions.Single(a => a.Id == "fanged_alphabet.learned_letter").Intent.Label, @"(\d+) dmg").Groups[1].Value);
        EndTurn(play, session);
        Assert.Equal(written + ActTwo.LearnedBiteDamage, before - Hero(play).Health.Current);
        play.Dispose();
    }

    // ── The Deputy: the Review's card stays for the review's two turns ────────────────────────────────────

    private const string Review = DeputyUndersecretary.ReviewCardId;

    private static (RunPlayback Play, InteractiveRunSession Session, CombatantId Deputy) DeputyWithReview()
    {
        var (play, session, deputy) = FightProbe.Start(FightProbe.Authored("city_boss_01"),
            [.. Enumerable.Repeat("lt_buckler_up", 20)], health: 600, character: Lt);
        for (var turn = 0; turn < 4 && Stacks(Hero(play), "matter_review") == 0; turn++)
            EndTurn(play, session);
        Assert.True(Stacks(Hero(play), "matter_review") > 0);
        Assert.Contains(Now(play).Hand, c => c.DefinitionId.value == Review);
        EndTurn(play, session);                            // the review's first turn passes unanswered
        return (play, session, deputy);
    }

    // "2 turns to do it" / "File the Request before the review lapses": on the second turn the card is still there.
    [Fact]
    public void The_review_can_still_be_filed_on_its_second_turn()
    {
        var (play, session, deputy) = DeputyWithReview();
        Assert.Equal(1, Stacks(Hero(play), "matter_review"));
        Play(play, session, Review, deputy);
        Assert.Equal(0, Stacks(Hero(play), "matter_review"));
        play.Dispose();
    }

    // …and the card leaves when the review lapses.
    [Fact]
    public void The_review_card_leaves_with_the_lapsed_review()
    {
        var (play, session, _) = DeputyWithReview();
        var card = Now(play).Hand.Single(c => c.DefinitionId.value == Review).Id;
        EndTurn(play, session);                            // lapsed (the Desk may file a fresh review with its own card)
        Assert.DoesNotContain(Cards(play, CardZone.Hand, CardZone.DrawPile, CardZone.DiscardPile), c => c.Id == card);
        Assert.Contains(Cards(play, CardZone.ExhaustPile), c => c.Id == card);
        play.Dispose();
    }

    // "Everything Outstanding" telegraphs the damage it deals.
    [Fact]
    public void Everything_outstanding_telegraphs_its_damage()
    {
        foreach (var action in FightProbe.Shipped.EnemyActions.Where(a => a.Id.Contains(".everything_outstanding")))
            Assert.Matches(@"\d+ dmg \+\d+ per File \(max \+\d+\)", action.Intent.Label);
    }

    // ── Inventory Lantern: its seal falls with it, and lasts the turn it was set ──────────────────────────

    private static readonly TagId Sealed = PassiveStatuses.InventoriedMark;

    // "Each turn it seals a card in your hand": a fallen Lantern seals nothing.
    [Fact]
    public void A_fallen_lantern_seals_nothing()
    {
        var (play, session, _) = FightProbe.Start(FightProbe.Authored("city_elite_enforcement_02", energy: 9),
            [.. Enumerable.Repeat(Cut, 20)], health: 600, character: Lt);
        var lantern = Body(play, PassiveStatuses.InventoryLanternId);
        while (LieutenantTests.Body(play, lantern).IsAlive && Now(play).Hand.Any(c => c.DefinitionId.value == Cut))
            Play(play, session, Cut, lantern);
        Assert.False(LieutenantTests.Body(play, lantern).IsAlive);
        EndTurn(play, session);
        Assert.Equal(0, Stacks(Hero(play), PassiveStatuses.InventoryPendingId));
        Assert.DoesNotContain(Cards(play, CardZone.Hand, CardZone.DrawPile, CardZone.DiscardPile), c => c.HasMark(Sealed));
        play.Dispose();
    }

    // "Play it this turn, or it is locked away": a seal is for its turn — last turn's sealed card, played and
    // shuffled back, is not locked away later.
    [Fact]
    public void Only_this_turns_card_is_under_seal()
    {
        var (play, session, lantern) = FightProbe.Start(FightProbe.Authored("city_elite_enforcement_02", energy: 9),
            [.. Enumerable.Repeat("lt_buckler_up", 20)], health: 600, character: Lt);
        var first = Now(play).Hand.Single(c => c.HasMark(Sealed));
        play.CombatDriver!.PlayCard(first.Id, lantern);
        Assert.Null(session.Error);
        EndTurn(play, session);
        Assert.Single(Cards(play, CardZone.Hand, CardZone.DrawPile, CardZone.DiscardPile), c => c.HasMark(Sealed));
        Assert.DoesNotContain(Cards(play, CardZone.DiscardPile), c => c.Id == first.Id && c.HasMark(Sealed));
        play.Dispose();
    }

    // ── Second-Person Entry: its Block is raised on its own turn end only ─────────────────────────────────

    [Fact]
    public void The_back_reference_raises_no_block_on_the_players_turn_end()
    {
        var status = FightProbe.Game.Statuses.Single(s => s.Id == ActTwo.EntryReferenceId);
        Assert.All(status.Triggers.Where(t => t.Event == "TurnEnded"),
            t => Assert.NotEqual(RogueDeck.Scenario.Authoring.StatusTriggerScope.Anywhere, t.Scope));
    }

    // ── texts that now say what happens ───────────────────────────────────────────────────────────────────

    private static string Text(string status) =>
        FightProbe.Shipped.Statuses.Single(s => s.Id == status).DescriptionKey ?? "";

    [Fact]
    public void The_texts_say_the_numbers_the_rules_use()
    {
        Assert.Contains($"{ActTwo.ReturnParcelDamage} more per Parcel", Text(ActTwo.ReturnParcelId));
        Assert.Contains("the Wisp takes 4 damage", Text(PassiveStatuses.YourNumberCameUpId));
        // The Hourglass hits for 8 + 4 a grain in one fight and 10 + 5 in another: the text points at the intent.
        Assert.DoesNotContain("8 + 4", Text(PassiveStatuses.StolenSandId));
        Assert.Contains("58 HP", Text(DeputyUndersecretary.DeputyId));
        Assert.Contains("two tasks", Text(DeputyUndersecretary.DeputyId));
        Assert.Contains("printed cost", Text(ActTwo.AlphabetMemoryId));
        Assert.StartsWith("Retain.", FightProbe.Shipped.Cards.Single(c => c.Id == Review).DescriptionKey);
    }
}
