namespace BnbContent.Converter;

// WHAT AN EVENT LEFT ON YOU (user, 2026-11-20: "viele event effekte die auf dem charakter liegen gehen total unter").
// These statuses are put on the hero by an event's choice, not by anything in the fight, and they used to stand
// among the fight's own chips where nobody could tell them apart. Tagged, the frontend gathers them under the hero
// as their own block, each with its one-line rule. The common vocabulary an event may also hand out (Strength,
// Doubt, Paperwork, Burdened, Safe-Conduct…) is not here: those are ordinary statuses wherever they come from.
public static class EventMarkers
{
    public const string Tag = "event_marker";

    public static readonly IReadOnlySet<string> Ids = new HashSet<string>(StringComparer.Ordinal)
    {
        // Act I
        "witnessed_procedure", "restricted_public_hours", "administrative_exemption", "witness_protection",
        "priority_number", "authorized_overtime", "correct_window", "fine_print_tax", "audit_notice",
        "garnished_reward", "expedited_route",
        // Act II
        "archive_regulations", "act_two_fourth_card", "act_two_registered_elsewhere", "act_two_amendment_watch",
        "act_two_readers_pass", "act_two_vow", "redacted_leaf_rule",
        // Act III
        "quorum_vow", "ant_line_vow",
        // Act IV
        "spare_hand",
    };
}
