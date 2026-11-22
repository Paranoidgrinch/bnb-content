using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Scripting;
using static BnbContent.Tests.RelicBench;

namespace BnbContent.Tests;

// WHAT A CARD COSTS IS ITS LIVE PRICE (user, 2026-11-22): Held Energy pays for what the pool cannot cover, and a
// False Signature's discount makes the next card payable at 0 Energy. The screen asks ICombatView.CanAfford, so these
// hold that answer to what the engine then actually takes.
public class EnergyReserveTests
{
    private static bool Affords(RelicBench b, string card) =>
        ((ICombatView)b.Now).CanAfford(b.Now.Hand.First(c => c.DefinitionId.value == card).Id);

    [Fact]
    public void Held_energy_pays_what_the_pool_cannot_and_the_pool_pays_first()
    {
        using var b = Arm(null, Times("permit_a38", 10), energy: 3, hero: [("held_energy", 3)]);
        b.P("permit_a38");                          // 3 -> 1 Energy, the reserve untouched
        Assert.Equal((1, 3), (b.Energy, b.Stacks("held_energy")));
        Assert.True(Affords(b, "permit_a38"));      // 1 in the pool + 3 held
        b.P("permit_a38");
        Assert.Null(b.Session.Error);
        // 1 from the pool, 1 from the reserve; the pool is empty, so the 2 still held arrive.
        Assert.Equal((2, 0), (b.Energy, b.Stacks("held_energy")));
    }

    [Fact]
    public void Without_a_reserve_the_same_card_is_out_of_reach()
    {
        using var b = Arm(null, Times("permit_a38", 10), energy: 1);
        Assert.False(Affords(b, "permit_a38"));
    }

    [Fact]
    public void A_false_signature_at_no_energy_makes_every_one_cost_card_payable_until_one_is_played()
    {
        using var b = Arm(null, ["false_signature", .. Times("paper_cut", 9)], energy: 0);
        Assert.True(b.InHand("false_signature"));
        Assert.False(Affords(b, "paper_cut"));
        b.P("false_signature");
        Assert.All(b.Now.Hand.Where(c => c.DefinitionId.value == "paper_cut"),
            c => Assert.True(((ICombatView)b.Now).CanAfford(c.Id)));
        b.P("paper_cut");
        Assert.Null(b.Session.Error);
        Assert.False(Affords(b, "paper_cut"));     // the discount is spent, and the next one costs 1 more
    }
}
