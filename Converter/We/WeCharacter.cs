using RogueDeck.Core.Combat;
using RogueDeck.Run;
using RogueDeck.Scenario.Authoring;

namespace BnbContent.Converter.We;

// Wê, the slain god (we_master.md §1–§2): his start, his standing statuses (the bats and the one-bat limit), his
// action (Take Wing), the relic that counts his blood, and what is his alone to be offered.
public static class WeCharacter
{
    public const string Id = "we";
    public const string Name = "Wê";
    public const int MaxHp = WeKeywords.StartingBats * WeRelics.BatSize; // 5 bats of 14: BALANCE DRAFT

    public static RunStart Start => new()
    {
        HeroName = Name,
        MaxHealth = MaxHp,
        StartingHealth = MaxHp,
        Resources = new Dictionary<string, int> { [StandardRunIds.Gold.Value] = 0 },
        Deck = [.. WeCards.StarterDeck.Select(id => new CardDefinitionId(id))],
        StartingRelics = [WeRelics.ReclaimedBlood],
        CombatActions = [new CardDefinitionId(WeKeywords.TakeWingId)],
        CombatStatuses =
        [
            new StartingStatusSpec(new StatusDefinitionId(WeKeywords.Bats), WeKeywords.StartingBats),
            new StartingStatusSpec(new StatusDefinitionId(WeKeywords.BatLimit), 1),
        ],
    };

    // His cards (and their upgrades) and his relics: offered to him alone.
    public static IReadOnlyList<string> Exclusive =>
        [.. WeCards.All().Select(c => c.Id), .. WeRelics.All().Select(r => r.Id)];

    public static RunCharacter Roster() => new(Id, Start, Exclusive: Exclusive);
}
