using RogueDeck.Core.Combat;
using RogueDeck.Run;
using RogueDeck.Scenario.Authoring;

namespace BnbContent.Converter.Bureaucrat;

// The Bureaucrat, rebuilt around the form deck (bureaucrat_master.md v2): his start, his standing status (the desk), and
// what is his alone to be offered. He keeps the shelved Bureaucrat's id, so his place in the roster, the unlock chain
// and every save that names him stay as they were.
public static class BuCharacter
{
    public const string Id = ConversionPools.BureaucratId;
    public const string Name = "The Bureaucrat";
    public const int MaxHp = 70; // BALANCE DRAFT

    public static RunStart Start => new()
    {
        HeroName = Name,
        MaxHealth = MaxHp,
        StartingHealth = MaxHp,
        Resources = new Dictionary<string, int> { [StandardRunIds.Gold.Value] = 0 },
        Deck = [.. BuCards.StarterDeck.Select(id => new CardDefinitionId(id))],
        CombatStatuses = [new StartingStatusSpec(new StatusDefinitionId(BuKeywords.Desk), 1)],
    };

    // His cards (their upgrades, his forms) and his relics: offered to him alone.
    public static IReadOnlyList<string> Exclusive =>
        [.. BuCards.All().Select(c => c.Id), .. BuRelics.All().Select(r => r.Id)];

    public static RunCharacter Roster() => new(Id, Start, Exclusive: Exclusive);
}
