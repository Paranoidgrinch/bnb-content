using BnbContent.Converter.Witch;
using BnbContent.Converter.Zauberlehrling;
using RogueDeck.Core.Combat;
using RogueDeck.Run;
using RogueDeck.Sandbox.Run;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Scripting;
using static BnbContent.Tests.HedgeWitchTests;

namespace BnbContent.Tests;

// "If it dies / if it kills" on the two new characters (audit 2026-12-03): a dead target is no longer resolved, so
// a "downed" check on it never read true and these effects never happened. A second enemy keeps the fight going.
public class KillEffectTests
{
    private static EncounterDefinition WeakAndStrong(int weak) =>
        FightProbe.Roster("probe.kill", 9, ("ordinance_tablet", "stone_precedent", weak), ("embossed_seal", "heavy_impression", 300));

    private static CombatantId Weak(RunPlayback play) =>
        Now(play).State.Combatants.First(c => c.Id.value == "ordinance_tablet").Id;

    [Fact]
    public void Into_the_pot_with_you_plucks_three_times_when_it_kills_and_the_pot_boils()
    {
        var (play, session, _) = FightProbe.Start(WeakAndStrong(8),
            ["into_the_pot_with_you", "pot_lid", "pot_lid", "pot_lid", "pot_lid"], character: WitchCharacter.Id);
        using var _p = play;
        Play(play, session, "into_the_pot_with_you", Weak(play));
        Assert.Contains(WitchBrews.Strong(WitchCards.Fang), Hand(play));
        Assert.Equal(3, Pile(play, CardZone.ExhaustPile).Count(c => c == WitchBrews.Morsel(WitchCards.Fang)));
    }

    [Fact]
    public void Into_the_pot_with_you_plucks_nothing_when_it_does_not_kill()
    {
        var (play, session, _) = FightProbe.Start(WeakAndStrong(300),
            ["into_the_pot_with_you", "pot_lid", "pot_lid", "pot_lid", "pot_lid"], character: WitchCharacter.Id);
        using var _p = play;
        Play(play, session, "into_the_pot_with_you", Weak(play));
        Assert.Empty(Pot(play));
    }

    [Fact]
    public void A_fine_kettle_of_fish_gives_two_energy_when_it_kills()
    {
        var (play, session, _) = FightProbe.Start(WeakAndStrong(15),
            ["recipe_a_fine_kettle_of_fish", "pot_lid", "pot_lid", "pot_lid", "pot_lid"], character: WitchCharacter.Id);
        using var _p = play;
        Play(play, session, "pot_lid", null);   // spend some: Energy gained stops at the most she has
        Play(play, session, "pot_lid", null);
        var energy = Now(play).HeroEnergy;
        Play(play, session, "recipe_a_fine_kettle_of_fish", Weak(play));
        Assert.Equal(energy + 2, Now(play).HeroEnergy);
    }

    [Fact]
    public void Clean_sweep_gives_energy_and_a_card_when_it_kills()
    {
        string[] deck = ["zl_clean_sweep", "zl_hold_the_pail", "zl_hold_the_pail", "zl_hold_the_pail", "zl_hold_the_pail", "zl_shoo"];
        var (play, session, _) = FightProbe.Start(WeakAndStrong(1), deck, character: ZlCharacter.Id);
        using var _p = play;
        if (!Hand(play).Contains("zl_clean_sweep"))
            Assert.Fail("Clean Sweep was not drawn: " + string.Join(",", Hand(play)));
        var energy = Now(play).HeroEnergy;
        var hand = Now(play).Hand.Count;
        Play(play, session, "zl_clean_sweep", Weak(play));
        Assert.False(Body(play, Weak(play)).IsAlive);
        Assert.Equal(energy - 1 + 1, Now(play).HeroEnergy);
        Assert.Equal(hand - 1 + 1, Now(play).Hand.Count);
    }
}
