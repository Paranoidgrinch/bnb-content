using RogueDeck.Run;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Relics.RelicAuthoring;

namespace BnbContent.Converter.Relics;

// The final relic pools, from `source-data/design/BnB_Final_Relics_Master_PostAudit.md`.
//
// Six pools that never mix: Normal (Treasure, standard rewards, a shop's normal slots), Shop (shop stock
// and the three shop-like events), Event (one named branch each), Boss (a forced 1-of-3 after a boss),
// ELITE (one fixed relic per elite encounter) and MIMIC (one relic in four grades, one per act). The design
// is explicit that a Boss or Event relic must never turn up anywhere else, and the two pools added on
// 2026-09-10 hold the same wall: an elite's relic is won from that elite and from nowhere.
public static class FinalRelics
{
    public static IReadOnlyList<BnbRelic> All() =>
    [
        .. NormalRelics.All().Where(Kept),
        .. ShopRelics.All().Where(Kept),
        .. EventRelics.All(),
        .. BossRelics.All(),
        .. EliteRelics.All(),
        .. Witch.WitchRelics.All(),
        .. Archived.WithApprentice(() => Apprentice.ApprenticeRelics.All()),
        .. Archived.WithZauberlehrling(() => Zauberlehrling.ZlRelics.All()),
        .. Lieutenant.LieutenantRelics.All(),
        .. We.WeRelics.All(),
        .. Archived.WithNewBureaucrat(() => Bureaucrat.BuRelics.All()),
        EncounterTrial.Infirmary,
        .. ModifierRelics.All(NormalRelics.All()),
    ];

    // The old Bureaucrat's own relics leave every pool while he is shelved (Archived.Bureaucrat).
    private static bool Kept(BnbRelic relic) => !(Archived.Bureaucrat && relic.Eligibility == Eligibility.Bureaucrat);

    public static IReadOnlyList<RelicData> Compile() => All().Select(r => r.Compile()).ToList();

    // The in-combat rules the relics install, as the statuses that carry them.
    public static IReadOnlyList<StatusData> Statuses() =>
        [.. RelicRules.All(), .. ShopRelicRules.All(), .. EventRelicRules.All(), .. ActTwoEventRelicRules.All(),
         .. BossRelicRules.All(), .. ActThreeEventRelicRules.All(), .. ActFourEventRelicRules.All(),
         .. EliteRelicRules.All(), .. ModifierRelics.Statuses(),
         .. Archived.WithNewBureaucrat(() => Bureaucrat.BuRelics.All().Select(r => r.CombatRule!))];

    // What a given pool offers a given character. Character-specific relics are only eligible while that
    // character is played; everything else is open to everyone.
    public static IReadOnlyList<BnbRelic> Pool(Pool pool, Eligibility character = Eligibility.Bureaucrat) =>
        All().Where(r => r.Pool == pool && (r.Eligibility == Eligibility.General || r.Eligibility == character))
            .ToList();
}
