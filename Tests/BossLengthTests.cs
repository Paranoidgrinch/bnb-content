using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Sandbox.Run;
using RogueDeck.Scenario.Scripting;
using Xunit.Abstractions;

namespace BnbContent.Tests;

// How long a boss TAKES, not what it does — the mechanics are pinned one file per boss next door.
//
// The Warden of Sealed Volumes is why this file exists: he was carried for a week as "does not end within 100
// turns", which is the one kind of fault a mechanics test cannot see. He turned out to be fine — the walk that
// accused him was dying of something else — and the boss that really does not end was the Grandmother Clause,
// two acts further on, which nothing had drawn yet. That is the argument for a net rather than a probe: a
// walk only ever finds the boss its seed happens to pick, and every boss here is one seed away from being it.
//
// The tester is the walker's: greedy, unkillable, and carrying the same three guards — never repeat a play the
// engine refused, never repeat a play that moved nothing on the table, and cap the turn. It brings the
// character's OWN starting deck, which is deliberately the weakest hand a player can arrive with: a boss that
// falls to that will fall to anything, and the number this pins is the fight's ceiling, not its balance.
public class BossLengthTests(ITestOutputHelper output)
{
    // Generous on purpose: the point is to catch a fight that has stopped ending, not to hold a boss to a
    // design target it does not have. The slowest that passes today needs well under half of it.
    private const int TurnBudget = 40;
    private const int PlaysInATurnNobodyMakes = 50;

    [Theory]
    [InlineData("city_boss_01")]
    [InlineData("city_boss_02")]
    [InlineData("city_boss_03")]
    // The Lieutenant's starter (since 2026-12-04) needs a little over 40 turns for the Dragon.
    [InlineData("city_boss_04", 60)]
    [InlineData("city_boss_05")]
    // The reworked Warden (2026-11-03) keeps three of a ten-card starting deck for good unless it takes 20 in one
    // turn, which that deck seldom deals: 88 turns. Held at 100 until the user decides whether that is wanted.
    [InlineData("archives_boss_warden_of_sealed_volumes", 100)]
    [InlineData("archives_boss_whispering_catalogue_boss")]
    [InlineData("archives_boss_curator_of_misplaced_hours")]
    [InlineData("archives_boss_auditor_of_returned_lives")]
    [InlineData("archives_boss_grand_cross_reference")]
    // Act III's bosses carry 2.2× their authored health since the tuning of 2026-10-08 (ActTuning): priced, like
    // Act IV's below, against a deck two acts of upgrades deep, so the starting deck gets the same longer rope.
    [InlineData("green_docket_boss_ombudsman_of_root_and_road", 80)]
    [InlineData("green_docket_boss_notary_of_old_growth", 80)]
    [InlineData("green_docket_boss_grandmother_clause", 80)]
    [InlineData("green_docket_boss_the_answering_hill", 80)]
    [InlineData("green_docket_boss_queen_under_the_hill", 80)]
    // Act IV's bosses are priced against a deck three acts of upgrades deep, and this walker brings the
    // starting one — AND never engages: it refuses every Royal Command, so the Pharaoh's Cartouche Ward
    // stands at a fifth reduction for the whole fight and never once opens into an exposure window. That is
    // the worst case the fight has by construction, so it gets a longer rope. The property this file exists
    // for is unchanged: the fight still ENDS. Since the rework of 2026-11-04 every refused Tribute heals him 20
    // and the one Traitor strikes every round, so the walker needs a little over 80 turns: 90.
    [InlineData("labyrinth_boss_pharaoh_of_the_sealed_name", 90)]
    [InlineData("labyrinth_boss_weigher_of_the_unspoken_heart", 140)]
    [InlineData("labyrinth_boss_architect_of_the_impossible_pyramid", 80)]
    [InlineData("labyrinth_boss_lady_of_the_black_granaries", 80)]
    [InlineData("labyrinth_boss_first_scribe_of_the_house_of_life", 120)]
    [InlineData("labyrinth_boss_mother_of_natron_and_resin", 120)]
    [InlineData("labyrinth_boss_queen_of_the_flood_reckoning", 120)]
    // (The four above: the Lieutenant's starter, which has no Paperwork ticking all fight, needs 81–125 turns.)
    // Act V since the rework of 2026-11-05: 900–1100 HP a god, against the starting deck and a walker that never
    // borrows from tomorrow. Measured on this walker: Utu 41 turns, Enlil 38, Nanshe 44, Nanna-Suen 47, Nisaba 66
    // (her sentences keep coming and her Keeper sentence heals 80; the walker breaks only the Final Line), Inanna
    // 66 (25 % off for her Robe and the walker's own Weak from the Golden Ring until she leaves them at a gate).
    // 90 is a third above the slowest: room for the fight to change without the budget hiding one that stops ending.
    [InlineData("act_5_nisaba_keeper_of_the_first_tablet", 90)]
    [InlineData("act_5_inanna_mistress_of_the_eanna_ledger", 90)]
    [InlineData("act_5_nanshe_keeper_of_the_just_ration", 90)]
    [InlineData("act_5_nanna_sin_lord_of_the_counted_moon", 90)]
    [InlineData("act_5_utu_witness_of_every_oath", 90)]
    // Enlil can REFUSE the walker (the fourth work is the last), so this is also the proof that a refusal ends a
    // turn rather than looping it.
    [InlineData("act_5_enlil_voice_of_the_unalterable_decree", 90)]
    public void A_boss_dies_inside_the_turn_budget(string encounterId, int budget = TurnBudget)
    {
        // The SHIPPED game: how long a fight takes is a property of its tuned numbers, not its authored ones.
        // The walker brings the LIEUTENANT's starting deck (2026-12-04): the default hero used to be the Bureaucrat,
        // whose old Permit A38 ticked every turn for the whole fight; his rebuilt Paperwork hits only when a form is
        // Approved, which a greedy walker that ignores the desk seldom does. The question is unchanged: does it END.
        var (play, session, _) = FightProbe.Start(
            FightProbe.Authored(encounterId, game: FightProbe.Shipped), health: 9999, game: FightProbe.Shipped,
            character: BnbContent.Converter.Lieutenant.LieutenantCharacter.Id);
        using (play)
        {
            var driver = play.CombatDriver!;
            var rng = new Random(4711);
            var refused = new HashSet<CardInstanceId>();
            var barren = new HashSet<string>(StringComparer.Ordinal);
            var turn = 0;

            while (turn < budget && driver.Current is not null)
            {
                turn++;
                refused.Clear();
                barren.Clear();
                var plays = 0;
                string? lastPlayed = null;
                var tableBeforeThePlay = "";

                while (driver.Current is { } combat)
                {
                    if (Answer(driver, rng))
                        continue;

                    // A play only FINISHES here: a card that asks a question parks halfway through its own
                    // resolution, so a reading taken the moment PlayCard returns straddles an open question.
                    if (lastPlayed is { } finished)
                    {
                        if (TableState(combat) == tableBeforeThePlay)
                            barren.Add(finished);
                        lastPlayed = null;
                    }

                    var hero = combat.State.GetCombatant(combat.HeroId);
                    var energy = hero.Resources.TryGetValue(StandardCombatIds.EnergyResource, out var pool)
                        ? pool.Current : 0;
                    var card = combat.Hand.FirstOrDefault(c =>
                        !refused.Contains(c.Id) && !barren.Contains(c.DefinitionId.value)
                        && !BnbContent.Converter.Playtest.Greedy.Borrows(combat, c) && Affordable(play, combat, c, energy));
                    if (card is null)
                        break;

                    Assert.True(++plays < PlaysInATurnNobodyMakes,
                        $"'{encounterId}': turn {turn} played {plays} cards without ending — "
                        + $"last '{card.DefinitionId.value}'.");

                    // the walkers' own aim (Greedy.Enemy): the first enemy standing, passing over one held at 1 HP
                    var enemy = BnbContent.Converter.Playtest.Greedy.Enemy(combat) is { } aim ? combat.State.GetCombatant(aim) : null;
                    var needsTarget = play.CardNeedsTarget.GetValueOrDefault(card.DefinitionId.value);
                    var stepsBefore = combat.Steps.Count;
                    tableBeforeThePlay = TableState(combat);
                    lastPlayed = card.DefinitionId.value;
                    driver.PlayCard(card.Id, needsTarget ? enemy?.Id : null);
                    if (Refused(driver.Current, stepsBefore))
                        refused.Add(card.Id);
                }

                if (driver.Current is not { } live)
                    break;
                output.WriteLine($"turn {turn,3}: {Standing(live)}");
                while (Answer(driver, rng)) { }
                driver.EndTurn();
            }

            Assert.Null(session.Error);
            Assert.Null(play.Error);
            // Written as a branch, not an Assert.True with an interpolated message: the message would be built
            // on the passing path too, where there is no combat left to describe.
            if (driver.Current is { } stillStanding)
                Assert.Fail($"'{encounterId}' was still standing after {turn} turns: {Standing(stillStanding)}");
            output.WriteLine($"{encounterId}: down in {turn} turns (budget {budget})");
        }
    }

    private static string Standing(InteractiveCombat combat) => string.Join(", ",
        combat.State.Combatants.Where(c => c.Id != combat.HeroId)
            .Select(c => $"{c.Id.value} {c.Health.Current}/{c.Health.Max}"));

    // The walker's reading of everything a play could visibly move. The exhaust pile is deliberately not in
    // it: a card that burns itself and puts a fresh copy back in hand grows that pile on every play, and
    // counting it would make exactly the loop this reading exists to find look busy for ever.
    private static string TableState(InteractiveCombat combat)
    {
        var hero = combat.State.GetCombatant(combat.HeroId);
        var energy = hero.Resources.TryGetValue(StandardCombatIds.EnergyResource, out var pool) ? pool.Current : 0;
        var enemies = combat.State.Combatants.Where(c => c.Id != combat.HeroId).ToList();
        var zones = combat.State.GetCardZones(combat.HeroId);
        int Count(CardZone zone) => zones.GetCardsInZone(zone).Count;
        static int Stacks(IEnumerable<StatusInstance> statuses) => statuses.Sum(status => status.Stacks);
        return $"{energy}/{hero.Health.Current}/{hero.Statuses.Count}/{Stacks(hero.Statuses)}/"
            + $"{Count(CardZone.Hand)}/{Count(CardZone.DiscardPile)}/{Count(CardZone.DrawPile)}/"
            + $"{enemies.Sum(e => e.Health.Current)}/{enemies.Sum(e => e.Statuses.Count)}/"
            + $"{enemies.Sum(e => Stacks(e.Statuses))}";
    }

    private static bool Refused(InteractiveCombat? combat, int stepsBefore) =>
        combat is not null
        && (combat.Steps.Count <= stepsBefore || combat.Steps.Skip(stepsBefore).Any(step => step.HasProblems));

    private static bool Answer(InteractiveCombatDriver driver, Random rng)
    {
        if (driver.PendingCardChoice is { } cards)
        {
            var take = Math.Min(driver.PendingCardChoiceCount, cards.Count);
            driver.SupplyCardChoice([.. cards.OrderBy(_ => rng.Next()).Take(take).Select(c => c.Id)]);
            return true;
        }
        if (driver.PendingOptionChoice is { } options)
        {
            var take = Math.Min(driver.PendingOptionChoiceCount, options.Count);
            driver.SupplyOptionChoice([.. Enumerable.Range(0, options.Count).OrderBy(_ => rng.Next()).Take(take)]);
            return true;
        }
        return false;
    }

    private static bool Affordable(RunPlayback play, InteractiveCombat combat, CardInstance card, int energy)
    {
        var hero = combat.State.GetCombatant(combat.HeroId);
        var costs = play.ComposedCostsFor(card.DefinitionId.value)
            ?? play.CardFullCosts.GetValueOrDefault(card.DefinitionId.value);
        if (costs is null)
            return play.CardCosts.GetValueOrDefault(card.DefinitionId.value) <= energy;
        return costs.All(cost =>
            (hero.Resources.TryGetValue(cost.ResourceId, out var pool) ? pool.Current : 0) >= cost.Amount);
    }
}
