using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Authoring;
using BnbContent.Converter.Lieutenant;

namespace BnbContent.Converter.Witch;

// Her one action (hedge_witch_master.md v2 §2): Into the Pot — a card from her hand goes into the pot instead of
// being played. An ACTION, not a card (CardDefinition.IsAction): never drawn, never counted as a card played. The pot
// boils by itself (WitchPot), so there is no Brew action any more.
public static class WitchActions
{
    public const string AddIngredient = "cauldron_add";
    public const string IngredientActionTag = "ingredient_action";

    // A card the pot will not take: a fight's own cards, a relic's, a Brew (ArchiveSections writes it on).
    public const string Uncookable = "uncookable";

    public static IReadOnlyList<CardData> All() => [IntoThePot()];

    private static CardData IntoThePot()
    {
        var you = N<CardPlayContext>.Self;
        var inHand = new CombatantZoneCardCountExpression<CardPlayContext>(you, CardZone.Hand);
        var uncookable = new CombatantZoneCardCountExpression<CardPlayContext>(you, CardZone.Hand, new TagId(Uncookable));
        return new CardData
        {
            Id = AddIngredient,
            NameKey = "Into the Pot",
            DescriptionKey = "Put a card from your hand into the pot instead of playing it. The first each turn is free. " +
                "A full pot boils.",
            IsAction = true,
            Costs = [new ResourceCost(StandardCombatIds.EnergyResource, 1)],
            Tags = [new TagId(IngredientActionTag)],
            // Something in hand the pot will take.
            PlayCondition = N<CardPlayContext>.Above(N<CardPlayContext>.Minus(inHand, uncookable), N<CardPlayContext>.C(0)),
            Program = new EffectProgram<CardPlayContext>(N<CardPlayContext>.Seq(
                CombatProgramModel.Build<CardPlayContext>(new CombatNodeModel("moveCardToZone", "source",
                    Card: new CombatCardSpec("chosen", CardZone.Hand, Purpose: "choose a card for the pot", ExcludeTag: Uncookable),
                    ToZone: CardZone.SetAsidePile)).Root,
                // The free one is spent first, then a Kettle On.
                N<CardPlayContext>.If(N<CardPlayContext>.Wears(you, WitchKeywords.FreeIngredient),
                    N<CardPlayContext>.Remove(you, WitchKeywords.FreeIngredient),
                    N<CardPlayContext>.If(N<CardPlayContext>.Wears(you, WitchKeywords.KettleOn),
                        N<CardPlayContext>.Adjust(you, WitchKeywords.KettleOn, N<CardPlayContext>.C(-1)))))),
        };
    }
}
