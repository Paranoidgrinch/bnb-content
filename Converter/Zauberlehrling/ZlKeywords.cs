using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Lieutenant.Statuses;

namespace BnbContent.Converter.Zauberlehrling;

// The Sorcerer's Apprentice's own words (zauberlehrling_master.md §2): the line of brooms he fights with, and the two
// enemy statuses that belong to it. The brooms, their buckets, the Puddles and the Overflow are the engine's
// (RogueDeck.Core BroomRules); what is written here is who carries a line, every number it works with, and the two
// statuses the engine reads by id. Numbers are the canon's BALANCE DRAFT.
public static class ZlKeywords
{
    // His standing status, worn every fight: whoever wears it fights with a line of brooms.
    public const string Brooms = "zl_brooms";
    public const string Sweepings = "zl_sweepings";
    public const string Doused = "zl_doused";

    public static BroomRules Rules => new()
    {
        Bearer = new StatusDefinitionId(Brooms),
        OldBroomMomentum = 3,
        NewBroomMomentum = 2,
        MaxBrooms = 5,
        SweepMomentum = 1,
        SweepPuddles = 1,
        OverflowAt = 10,
        OverflowDamage = 10,
        OldBroomReturnMomentum = 1,
        Doused = new StatusDefinitionId(Doused),
        Sweepings = new StatusDefinitionId(Sweepings),
    };

    public static IReadOnlyList<StatusData> All() =>
    [
        Status(Brooms, "Brooms", StatusPolarity.Neutral,
            "Your brooms do the work. At the end of your turn every broom sweeps: it strikes the front enemy for its " +
            "Momentum, adds 1 Puddle and gains 1 Momentum. Block you gain goes into buckets in front of you; at 10 " +
            "Puddles the Overflow deals 10 damage to everyone, you included."),
        Status(Sweepings, "Sweepings", StatusPolarity.Debuff,
            "When this enemy's HP is at or below its Sweepings, it is swept out. Never decays."),
        Status(Doused, "Doused", StatusPolarity.Debuff,
            "The next Overflow deals this enemy double damage."),
        // The words his cards use, explained where the pointer is on them (Godot's Glossary reads every status's
        // name and description). Never worn by anybody: the brooms keep these numbers themselves.
        .. Terms.Select(t => Status(t.Id, t.Name, StatusPolarity.Neutral, t.Text)),
    ];

    public static readonly IReadOnlyList<(string Id, string Name, string Text)> Terms =
    [
        ("zl_term_momentum", "Momentum",
            "The number on a broom: what it strikes for, and what it brings as water when it becomes a bucket."),
        ("zl_term_strike", "Strike",
            "Your front broom hits for its Momentum. Strike +3 hits for 3 more."),
        ("zl_term_front_broom", "Front broom",
            "The first broom in your line, bucket or not."),
        ("zl_term_animate", "Animate",
            "A new broom joins the back of your line with 2 Momentum. You can have 5."),
        ("zl_term_bucket", "Bucket",
            "A broom standing still. It holds your Block as water, does not sweep, and breaks when hit for more than " +
            "it holds. Buckets tip out at the start of your turn."),
        ("zl_term_tip_out", "Tip out",
            "A bucket empties its water and stands up as a broom again."),
        ("zl_term_puddles", "Puddles",
            "Every sweep adds 1. At 10 the Overflow comes."),
        ("zl_term_overflow", "Overflow",
            "10 damage to every enemy and to you, past Block. Then the Puddles go back to 0."),
        ("zl_term_soaked", "Soaked",
            "This broom's next strike deals double."),
        ("zl_term_restless", "Restless",
            "This broom also sweeps at the start of your turn."),
    ];
}
