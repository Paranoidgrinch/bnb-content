using static BnbContent.Tests.RunBench;

namespace BnbContent.Tests;

// AN OPENING PROMISED FOR SEVERAL FIGHTS OPENS EACH OF THEM (2026-11-22). A fight checkpoints at every turn, and a
// save taken inside a fight used to write the opening queue as the fight had left it; the restored run re-entered
// the fight's node and took its share again, so "the next three fights" ended with the first. These walk real
// events on a road of real fights through the interactive session, which is the path that checkpoints.
public class MultiFightOpeningTests
{
    private static List<(int Hand, int SafeConduct)> Openings(string evt, string choice, int fights)
    {
        using var r = Start([$"event:{evt}", .. Enumerable.Repeat(Fight, fights)], health: 60);
        var seen = new List<(int, int)>();
        r.Walk(b =>
        {
            if (b.Play.CombatDriver?.Current is { } c)
            {
                seen.Add((c.Hand.Count, FightProbe.StacksOf(c.State.GetCombatant(c.HeroId), "safe_conduct")));
                b.WinFight();
                return true;
            }
            if (b.Session.IsAwaitingEntities) { b.Session.PickEntities([]); return true; }
            if (b.Choices.Count == 0) return false;
            b.Pick(b.Choices.Contains(choice) ? choice : b.Choices[0]);
            return true;
        });
        return seen;
    }

    [Fact]
    public void A_three_fight_opening_opens_three_fights_and_no_fourth()
    {
        var seen = Openings("the_conceptual_toll", "use_anyway", 4);
        Assert.Equal([2, 2, 2, 0], seen.Select(s => s.SafeConduct));
    }

    [Fact]
    public void A_drawing_opening_draws_in_each_of_its_fights()
    {
        // Keep walking through the rain: one more card in hand in each of the next two fights.
        var seen = Openings("rain_beneath_the_rowan", "keep_walking", 3);
        Assert.Equal([6, 6, 5], seen.Select(s => s.Hand));
    }
}
