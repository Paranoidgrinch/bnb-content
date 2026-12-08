using BnbContent.Converter.Bureaucrat;
using BnbContent.Converter.Cards;
using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Run;
using RogueDeck.Sandbox.Composition;
using static BnbContent.Tests.LieutenantTests;

namespace BnbContent.Tests;

// The card prompt and Unread audit (user, 2026-12-08: "Unread does not work at all", "some cards' choices do not
// work"; CardPromptAudit plays every card answering its prompts with the LAST offers). What it found, pinned:
// Pigeonhole asked twice, "Queue up to N" forced all N, a Queued card fired its Unread, and the keywords every hero's
// cards use had no explanation in the game.
public class PromptAuditTests
{
    private static (RunPlayback Play, InteractiveRunSession Session, CombatantId Enemy) Fight(params string[] deck) =>
        FightProbe.Start(FightProbe.Solo(Quiet, QuietIntent, energy: 9), [.. deck, "bu_form_memorandum"], character: BuCharacter.Id);

    private static InteractiveCombatDriver Driver(RunPlayback play) => play.CombatDriver!;

    private static IReadOnlyList<CardInstance> Zone(RunPlayback play, CardZone zone) =>
        Now(play).State.GetCardZones(Now(play).HeroId).GetCardsInZone(zone);

    private static int Held(RunPlayback play) => Stacks(Body(play, Now(play).HeroId), "held_energy");

    private static void Play(RunPlayback play, InteractiveRunSession session, string card, CombatantId target)
    {
        Driver(play).PlayCard(Now(play).Hand.First(c => c.DefinitionId.value == card).Id, target);
        Assert.Null(session.Error);
    }

    private static void Pick(RunPlayback play, InteractiveRunSession session, string card)
    {
        var offered = Assert.IsAssignableFrom<IReadOnlyList<CardInstance>>(Driver(play).PendingCardChoice);
        Driver(play).SupplyCardChoice([offered.First(c => c.DefinitionId.value == card).Id]);
        Assert.Null(session.Error);
    }

    // One question, and the card asked about is the one queued and priced: Strong Binder (2) for 1.
    [Fact]
    public void Pigeonhole_asks_once_and_queues_and_prices_the_card_picked()
    {
        var (play, session, enemy) = Fight("bu_pigeonhole", "bu_strong_binder", "bu_paper_cut", "bu_under_the_desk", "bu_paper_cut");
        using var _ = play;
        var energy = Now(play).HeroEnergy;
        Play(play, session, "bu_pigeonhole", enemy);
        Pick(play, session, "bu_strong_binder");
        Assert.Null(Driver(play).PendingCardChoice);
        Assert.Equal("bu_strong_binder", Assert.Single(Zone(play, CardZone.QueuePile)).DefinitionId.value);
        Assert.Equal(energy - 1, Now(play).HeroEnergy);
    }

    // "Up to 3": one card, then "Queue another card / Stop" — and Stop leaves it at one.
    [Fact]
    public void Waiting_bench_queues_up_to_three_and_may_stop_after_one()
    {
        var (play, session, enemy) = Fight("bu_waiting_bench", "bu_strong_binder", "bu_paper_cut", "bu_under_the_desk", "bu_paper_cut");
        using var _ = play;
        Play(play, session, "bu_waiting_bench", enemy);
        Pick(play, session, "bu_strong_binder");
        var options = Assert.IsAssignableFrom<IReadOnlyList<string>>(Driver(play).PendingOptionChoice);
        Assert.Equal([BuCards.QueueAnother, "Stop"], options);
        Driver(play).SupplyOptionChoice([1]);
        Assert.Null(session.Error);
        Assert.Null(Driver(play).PendingCardChoice);
        Assert.Single(Zone(play, CardZone.QueuePile));
    }

    [Fact]
    public void Waiting_bench_takes_the_next_card_when_asked_to()
    {
        var (play, session, enemy) = Fight("bu_waiting_bench", "bu_strong_binder", "bu_paper_cut", "bu_under_the_desk", "bu_paper_cut");
        using var _ = play;
        Play(play, session, "bu_waiting_bench", enemy);
        Pick(play, session, "bu_strong_binder");
        Driver(play).SupplyOptionChoice([0]);
        Pick(play, session, "bu_under_the_desk");
        Driver(play).SupplyOptionChoice([1]);
        Assert.Null(session.Error);
        Assert.Equal(["bu_strong_binder", "bu_under_the_desk"], Zone(play, CardZone.QueuePile).Select(c => c.DefinitionId.value));
    }

    // A Queued card counts as played when it is queued: its Unread does not fire on the way into the Queue.
    [Fact]
    public void A_queued_unread_card_does_not_fire_its_unread()
    {
        var (play, session, enemy) = Fight("bu_pigeonhole", "tallow_stub", "bu_paper_cut", "bu_under_the_desk", "bu_paper_cut");
        using var _ = play;
        Play(play, session, "bu_pigeonhole", enemy);
        Pick(play, session, "tallow_stub");
        Assert.Equal("tallow_stub", Assert.Single(Zone(play, CardZone.QueuePile)).DefinitionId.value);
        Assert.Equal(0, Held(play));
    }

    // …while one Archived (an effect sends it to the Exhaust pile) does.
    [Fact]
    public void An_archived_unread_card_fires_its_unread()
    {
        var (play, session, enemy) = Fight("bu_paper_spike", "tallow_stub", "bu_paper_cut", "bu_under_the_desk", "bu_paper_cut");
        using var _ = play;
        Play(play, session, "bu_paper_spike", enemy);
        Pick(play, session, "tallow_stub");
        Assert.Equal(1, Held(play));
    }

    [Fact]
    public void The_general_keywords_are_glossary_terms()
    {
        foreach (var name in new[] { "Unread", "Retain", "Exhaust", "Temporary", "Unplayable", "Pledge", "Challenge", "Success" })
            Assert.Contains(FightProbe.Game.Statuses, s => s.NameKey == name && !string.IsNullOrWhiteSpace(s.DescriptionKey));
    }
}
