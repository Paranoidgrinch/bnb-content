using RogueDeck.Core.Combat;
using RogueDeck.Run;
using RogueDeck.Scenario.Authoring;

namespace BnbContent.Converter.Zauberlehrling;

// The Sorcerer's Apprentice, rebuilt as Goethe's Zauberlehrling (zauberlehrling_master.md §1–§2.6): his start, his
// standing status (the line of brooms), and what is his alone to be offered. He keeps the shelved Apprentice's id
// (user, 2026-12-02), so his place in the roster, the unlock chain and every save that names him stay as they were.
public static class ZlCharacter
{
    public const string Id = "sorcerers_apprentice";
    public const string Name = "The Sorcerer's Apprentice";
    public const int MaxHp = 72; // canon §2.6: below the Lieutenant's 80, he takes the Overflow on purpose

    public static RunStart Start => new()
    {
        HeroName = Name,
        MaxHealth = MaxHp,
        StartingHealth = MaxHp,
        Resources = new Dictionary<string, int> { [StandardRunIds.Gold.Value] = 0 },
        Deck = [.. ZlCards.StarterDeck.Select(id => new CardDefinitionId(id))],
        CombatStatuses = [new StartingStatusSpec(new StatusDefinitionId(ZlKeywords.Brooms), 1)],
    };

    // His cards (and their upgrades) and his relics: offered to him alone.
    public static IReadOnlyList<string> Exclusive =>
        [.. ZlCards.All().Select(c => c.Id), .. ZlRelics.All().Select(r => r.Id)];

    public static RunCharacter Roster() => new(Id, Start, Exclusive: Exclusive);
}
