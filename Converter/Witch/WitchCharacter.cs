using RogueDeck.Core.Combat;
using RogueDeck.Run;
using RogueDeck.Scenario.Authoring;

namespace BnbContent.Converter.Witch;

// The Hedge Witch as a playable character (hedge_witch_master.md v2): her start, her action and standing statuses,
// and what is hers alone to be offered.
public static class WitchCharacter
{
    public const string Id = "hedge_witch";
    public const string Name = "The Hedge Witch";
    public const int MaxHp = 70; // BALANCE DRAFT

    public static RunStart Start => new()
    {
        HeroName = Name,
        MaxHealth = MaxHp,
        StartingHealth = MaxHp,
        Resources = new Dictionary<string, int> { [StandardRunIds.Gold.Value] = 0 },
        Deck = [.. WitchCards.StarterDeck.Select(id => new CardDefinitionId(id))],
        CombatActions = [new CardDefinitionId(WitchActions.AddIngredient)],
        CombatStatuses =
        [
            new StartingStatusSpec(new StatusDefinitionId(WitchKeywords.Cauldron), 1),
            new StartingStatusSpec(new StatusDefinitionId(WitchRules.Habits), 1),
        ],
    };

    // Her cards (their upgrades, her Brews and Morsels) and her relics: offered to her alone.
    public static IReadOnlyList<string> Exclusive =>
        [.. WitchCards.All().Select(c => c.Id), .. WitchRelics.All().Select(r => r.Id)];

    public static RunCharacter Roster() => new(Id, Start, Exclusive: Exclusive);
}
