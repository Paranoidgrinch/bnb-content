using System.Text.Json;
using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Authoring;

namespace BnbContent.Converter;

// Energy promised at a moment when there is no room for it.
//
// A combatant's Energy pool has a HARD ceiling: the engine clamps every gain to the pool's own max, and
// setting it higher throws — "the pool's OWN max is always the hard ceiling" (ResourceEffects). In this game
// that max is the 3 a turn refills to, and the refill happens BEFORE a turn's triggers run. So every promise
// of the form "at the start of your turn / of this combat, gain 1 Energy" lands on a full pool and does
// nothing whatsoever — silently, because nothing in the engine complains about a clamped gain.
//
// The answer is not to gain it but to HOLD it: the point waits as a status and arrives the moment its holder
// runs dry, which is the same one extra card the design's numbers are for, one moment later.
public static class HeldEnergy
{
    public const string Id = "held_energy";
    public const string EmberBoxId = "ember_box";

    public static readonly StatusData Status = new()
    {
        Id = Id,
        NameKey = "Held Energy",
        DescriptionKey = "Energy kept in reserve. It pays for cards your Energy cannot cover, and arrives the moment you run out.",
        Polarity = StatusPolarity.Buff,
        // A reserve of Energy (Core: StandardCombatIds.ReserveTagPrefix): a card the pool and the held points can
        // pay together is playable, the pool paying first (user, 2026-11-22).
        Tags = [StandardCombatIds.ReserveTag(StandardCombatIds.EnergyResource).value],
        StackingBehavior = StatusStackingBehavior.MergeWithExistingInstance,
        UsesStacks = true,
        Triggers =
        [
            Trigger(new EffectProgram<CardPlayedTriggeredEffectContext>(
                new ConditionalEffectNode<CardPlayedTriggeredEffectContext>(
                    new ComparisonExpression<CardPlayedTriggeredEffectContext>(
                        new CombatantCurrentResourceExpression<CardPlayedTriggeredEffectContext>(
                            CombatantTargetSelectors.Source, StandardCombatIds.EnergyResource),
                        ComparisonOperator.Equal, new ConstantExpression<CardPlayedTriggeredEffectContext>(0)),
                    new CausalSequenceEffectNode<CardPlayedTriggeredEffectContext>(
                    [
                        new GainResourceNode<CardPlayedTriggeredEffectContext>(
                            CombatantTargetSelectors.Source, StandardCombatIds.EnergyResource,
                            new CombatantStatusStacksExpression<CardPlayedTriggeredEffectContext>(
                                CombatantTargetSelectors.Source, new StatusDefinitionId(Id))),
                        new RemoveStatusNode<CardPlayedTriggeredEffectContext>(
                            CombatantTargetSelectors.Source, new StatusDefinitionId(Id)),
                        // Ember Box (relic audit 2026-11-08): the arrival draws a card.
                        new ConditionalEffectNode<CardPlayedTriggeredEffectContext>(
                            new TargetHasStatusExpression<CardPlayedTriggeredEffectContext>(
                                CombatantTargetSelectors.Source, new StatusDefinitionId(EmberBoxId)),
                            new DrawCardsNode<CardPlayedTriggeredEffectContext>(
                                CombatantTargetSelectors.Source, new ConstantExpression<CardPlayedTriggeredEffectContext>(1))),
                    ]))),
                nameof(TriggerEvent.CardPlayed)),
        ],
    };

    // Hold `amount` Energy for the source.
    public static IEffectNode<TContext> Hold<TContext>(int amount) where TContext : class =>
        Hold<TContext>(new ConstantExpression<TContext>(amount));

    // A computed amount is held only when there is something to hold: an empty store (the Black Granary Key on a
    // turn that spent everything) left a "Held Energy 0" on the hero (audit 2026-12-03).
    public static IEffectNode<TContext> Hold<TContext>(ICombatExpression<TContext, int> amount)
        where TContext : class =>
        amount is ConstantExpression<TContext>
            ? new ApplyStatusNode<TContext>(CombatantTargetSelectors.Source, new StatusDefinitionId(Id), amount)
            : new ConditionalEffectNode<TContext>(
                new ComparisonExpression<TContext>(amount, ComparisonOperator.Greater, new ConstantExpression<TContext>(0)),
                new ApplyStatusNode<TContext>(CombatantTargetSelectors.Source, new StatusDefinitionId(Id), amount));

    private static StatusTriggerData Trigger<TContext>(EffectProgram<TContext> program, string trigger)
        where TContext : class =>
        new(trigger, JsonSerializer.SerializeToElement(program, CombatJson.CreateOptions<TContext>()),
            StatusTriggerScope.Bearer);
}
