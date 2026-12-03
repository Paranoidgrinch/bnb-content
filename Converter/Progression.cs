using System.Text.Json;

namespace BnbContent.Converter;

// ── THE CARD PROGRESSION, AS THE GAME DOCUMENT CARRIES IT (META_PROGRESSION_PLAN.md §1, user 2026-11-17/18) ──
// The Lieutenant starts with 30 of her 80 cards and 10 of her 19 relics, and earns the rest over twelve levels:
// every level from 2 to 13 is a booster (a sealed folder in the Safe Deposit Box) that deepens one mechanic, or
// bridges two. Variety over power (user, 2026-11-18): the start set was bot-checked against the full pool
// (bnb-balance/bots/startset-20261117) and wins Act I as well, so the boosters bring ways to play, not strength.
//
// The relics the start does not hold ride in the boosters of their mechanic (the plan's relic chests were never
// specified; one folder is simpler than a second faucet). The frontend (bnb-godot CardProgression.cs) reads this
// from Extra["progression:<character>"], counts XP and locks what is not owned yet for normal runs only.
// The rebuilt Sorcerer's Apprentice has the same shape (user, 2026-12-03; zauberlehrling_master.md §9).
public static class Progression
{
    public const string ExtraPrefix = "progression:";

    public sealed record Booster(int Level, string Name, IReadOnlyList<string> Cards, IReadOnlyList<string> Relics);

    public sealed record Xp(int Room, int Elite, int Boss, int Win);

    public sealed record Definition(
        string Character, IReadOnlyList<string> StartCards, IReadOnlyList<string> StartRelics,
        IReadOnlyList<Booster> Boosters, Xp Xp, IReadOnlyList<int> LevelCosts);

    private static string[] Lt(string ids) => [.. ids.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(id => "lt_" + id)];
    private static string[] LtRelics(string ids) => [.. ids.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(id => "lt_relic_" + id)];

    // XP: a room 1, an elite 3, a boss 10, the win 15. Level 2 after about one Act I run; level n → n+1 costs
    // 30 + 15·(n−1), 1350 in all — about 25 runs.
    public static readonly Xp Pay = new(1, 3, 10, 15);
    public static readonly IReadOnlyList<int> LevelCosts = [.. Enumerable.Range(1, 12).Select(n => 30 + 15 * (n - 1))];

    public static Definition Lieutenant { get; } = new(
        "lieutenant",
        Lt("""
           pike_butt cut_the_strap clear_the_square split_lip heel_turn clenched_jaw whetstone armguard arrest marked_man roll_call second_rank
           heave shield_punch broken_pike scar front_rank bloody_cobbles gauntlet pursuit against_the_wall no_excuses flank whistle
           armsmaster last_ditch black_gauntlet drum_major rising_star splintered_shield
           """.Replace('\n', ' ')),
        LtRelics("chipped_buckler split_chinstrap tin_fife dented_gorget parade_spur pay_chest sword_knot warrant_cord regimental_drum brandy_flask"),
        [
            new(2, "Orders I", Lt("gatehouse cadence double_file parade_ground"), LtRelics("worn_epaulette")),
            new(3, "Orders II", Lt("last_bell scabbard no_surrender chain_of_command"), []),
            new(4, "Challenges I", Lt("braced_pike no_running second_blade service_record"), LtRelics("badge_chain")),
            new(5, "Challenges II", Lt("witness dare on_your_feet redress"), []),
            new(6, "Open Guard I", Lt("headlong recoil ruckus full_tilt"), LtRelics("lead_knuckles")),
            new(7, "Orders and Challenges", Lt("testimony watchword field_pardon watch_surgeon"), []),
            new(8, "Orders, Strength and Open Guard", Lt("mind_the_gap under_the_colours reprimand insubordination"), LtRelics("scarlet_epaulette")),
            new(9, "Challenges, Strength and Authority", Lt("remand riposte succession countercharge"), LtRelics("iron_shackle")),
            new(10, "Open Guard II", Lt("buckle overreach broken_nose open_visor"), []),
            new(11, "Authority", Lt("signal dispatch poise brevet"), LtRelics("commission")),
            new(12, "Strength", Lt("arms_drill grip overhand hilt_knot pike_square"), LtRelics("full_tang spur_buckle")),
            new(13, "The final folder", Lt("make_an_example ultimatum stand_down blood_debt forced_march"), LtRelics("torn_standard")),
        ],
        Pay,
        LevelCosts);

    private static string[] Zl(string ids) => [.. ids.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(id => "zl_" + id)];
    private static string[] ZlRelics(string ids) => [.. ids.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(id => "zl_relic_" + id)];

    // The rebuilt Sorcerer's Apprentice (zauberlehrling_master.md §9), on the Lieutenant's pattern: he starts with 30 of
    // his 80 cards (12 Common, 12 Uncommon and the 6 Rares of Act I) and 10 of his 18 relics (the Common, the Uncommon
    // and two shop relics). Every axis is playable from the start with its plain glue; the boosters deepen one axis at a
    // time, twice, then cross them. The other 8 relics ride in the boosters of their axis.
    public static Definition Apprentice { get; } = new(
        Zauberlehrling.ZlCharacter.Id,
        Zl("""
           spare_broom clean_corners swat beat_the_rug elbow_grease pail_and_ladle wet_mop washtub mop_up splash into_the_dustpan brush_off
           flying_bristles head_count heavy_handle rap_on_the_knuckles runaway_broom top_up splash_back bucket_line undertow bail_water clean_sweep dust_sheet
           wehe_wehe the_whole_cupboard quick_as_lightning sweep_them_out in_die_ecke_besen bow_wave
           """.Replace('\n', ' ')),
        ZlRelics("bent_bristles coopers_hoop floor_cloth soggy_grimoire oiled_handles bristle_comb rag_bag drain_grate wash_copper leaky_roof"),
        [
            new(2, "Many Brooms I", Zl("many_hands broom_cupboard the_hatchet more_water"), []),
            new(3, "Momentum I", Zl("soapsuds pass_the_handle wont_stand_still line_up"), ZlRelics("pump_handle")),
            new(4, "Buckets I", Zl("slosh stehe_stehe brimful ladle_out"), ZlRelics("iron_bound_pail")),
            new(5, "Rising Water I", Zl("fill_the_basin dishwater cloudburst ankle_deep"), ZlRelics("rain_barrel")),
            new(6, "Sweepings I", Zl("dust_up cobwebs shake_the_rug pile_it_up"), []),
            new(7, "Many Brooms II", Zl("fresh_bristles top_to_bottom they_keep_coming marching_in_step"), ZlRelics("masters_birch_binding")),
            new(8, "Momentum II", Zl("faster_and_faster wetted_bristles the_masters_broom well_struck"), ZlRelics("silver_ferrule")),
            new(9, "Buckets II", Zl("hoops_and_staves water_butt pour_it_all_out brooms_and_buckets"), ZlRelics("lead_lined_pail")),
            new(10, "Rising Water II", Zl("let_it_rise dry_socks brimming_over rising_damp the_forgotten_word"), ZlRelics("dowsing_rod")),
            new(11, "Sweepings II", Zl("dustpan_and_brush under_the_rug dust_devil spring_cleaning dust_storm"), []),
            new(12, "Crossings", Zl("the_spirits_i_called sleepless_brooms deluge wetter_and_wetter"), ZlRelics("masters_hourglass")),
            new(13, "The final folder", Zl("copper_bottoms out_the_door heap_upon_heap dust_to_dust"), []),
        ],
        Pay,
        LevelCosts);

    public static IReadOnlyList<Definition> All => [Lieutenant, .. Archived.WithZauberlehrling(() => new[] { Apprentice })];

    public static IEnumerable<KeyValuePair<string, string>> Extra() =>
        All.Select(d => new KeyValuePair<string, string>(ExtraPrefix + d.Character, JsonSerializer.Serialize(d)));
}
