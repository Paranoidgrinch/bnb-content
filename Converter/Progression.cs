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

    private static string[] Ids(string ids) => ids.Split([' ', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries);

    // The Hedge Witch v2 (hedge_witch_master.md v2 §11), the same shape: 30 of her 80 cards to start (12 Common, 12
    // Uncommon, the 6 Rares of Act I) and 9 of her 18 relics; the boosters deepen one family's axis at a time — Teeth,
    // Curses, Shelter, Kitchen, Luck — twice, then cross them. The other 9 relics ride in the boosters of their axis.
    public static Definition Witch { get; } = new(
        Converter.Witch.WitchCharacter.Id,
        Ids("""
            two_teeth bramble_switch crows_peck evil_eye old_grudge birch_bark_wrap thorn_hedge shed_skin
            feed_a_cold put_the_kettle_on black_cat spilled_salt
            murder_of_crows briar_sweep kill_two_birds muttered_name take_down_a_peg full_pot hedgehog_curl winter_bark
            honey_and_onion pass_the_jug one_for_sorrow under_the_ladder
            bird_in_the_hand last_breath_hex slow_and_steady too_many_cooks out_of_the_frying_pan rabbits_foot
            """),
        Ids("rowan_pin three_knot_cord stock_bone greasy_ladle crows_toe bone_strainer cracked_cauldron yesterdays_jar mandrake_root"),
        [
            new(2, "Teeth I", Ids("early_bird ripe_for_picking bite_the_hand strike_while_its_hot"), []),
            new(3, "Curses I", Ids("lock_of_hair third_knock thrice_spoken_name knotted_cord"), Ids("hag_stone")),
            new(4, "Shelter I", Ids("snail_shell horn_spoon scar_bark witch_bottle"), Ids("iron_trivet")),
            new(5, "Kitchen I", Ids("taste_the_broth waste_not stir_the_pot leftovers"), Ids("apothecarys_scale")),
            new(6, "Luck I", Ids("knock_on_wood many_a_slip seven_magpies bad_penny"), Ids("found_button")),
            new(7, "Teeth II", Ids("wolf_at_the_door into_the_pot_with_you carrion_flight last_drop"), Ids("blood_pudding")),
            new(8, "Curses II", Ids("nail_in_the_doorpost dead_mans_hex bottle_tree ill_wishing"), Ids("passing_bell")),
            new(9, "Shelter II", Ids("ironwood blackthorn_winter a_watched_pot under_the_hedge"), []),
            new(10, "Kitchen II", Ids("for_what_ails_you stone_soup tell_the_bees keep_the_pot_boiling hair_of_the_dog"),
                Ids("false_bottom_pot")),
            new(11, "Luck II", Ids("third_time_lucky horseshoe_over_the_door broken_mirror finders_keepers double_or_nothing"),
                Ids("black_cats_collar")),
            new(12, "Crossings", Ids("name_written_backwards call_the_third_night hex_in_the_rafters seven_years_bad_luck"),
                Ids("grandams_ember")),
            new(13, "The final folder", Ids("wild_hunt safe_as_houses never_wash_the_pot fortune_favours_the_bold"), []),
        ],
        Pay,
        LevelCosts);

    // The Bureaucrat v2 (bureaucrat_master.md §7), the same shape: 30 of his 80 cards to start (12 Common, 12 Uncommon,
    // the 6 Act I Rares), his 4 Common forms besides the 4 he starts with, and 9 of his 18 relics; the boosters deepen
    // one axis at a time — Paperwork, Doubt, Seal, Queue, Archive — twice, then cross them. The other forms and relics
    // ride in the boosters of their axis.
    private static string[] Bu(string ids) => [.. ids.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Select(id => "bu_" + id)];
    private static string[] BuRelic(string ids) => [.. ids.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Select(id => "bu_relic_" + id)];

    public static Definition Bureaucrat { get; } = new(
        ConversionPools.BureaucratId,
        Bu("""
            small_print foolscap postscript objection hearsay caveat sealing_wax wax_jack adjournment reschedule paper_spike weeding
            itemised_bill supplement rebuttal point_of_order second_signature embossing case_load diary_entry pigeonhole pulp box_file
            records_room
            spot_check the_doorkeeper privy_seal paperweight register_of_the_dead incinerator
            form_affidavit form_declaration form_licence form_memorandum
            """),
        BuRelic("blotting_sand inkstand letter_opener rubber_stamp signet_ring pending_tray clerks_bonus express_lane burn_bag"),
        [
            new(2, "Paperwork I", Bu("ream dossier arrears red_ink"), []),
            new(3, "Doubt I", Bu("leading_question cross_examination demurrer disclaimer form_testimonial"), BuRelic("witness_box")),
            new(4, "Seal I", Bu("initials attestation endorsement notarise form_charge_sheet"), BuRelic("lead_seal")),
            new(5, "Queue I", Bu("deferred_payment agenda out_tray night_session form_deposition"), BuRelic("ticket_roll")),
            new(6, "Archive I", Bu("waste_paper_basket misfiling disposal_order retention_schedule"), []),
            new(7, "Paperwork II", Bu("cross_reference carbon_copy endless_suit final_demand form_letters_patent"), BuRelic("double_entry")),
            new(8, "Doubt II", Bu("plea reasonable_doubt burden_of_proof contempt"), BuRelic("ear_trumpet")),
            new(9, "Seal II", Bu("sealing_clerk wax_wafer impress royal_assent fresh_wax form_circular form_mandate"),
                BuRelic("seal_press")),
            new(10, "Queue II", Bu("waiting_list late_sitting overdue_dispatch waiting_bench"), BuRelic("night_porter")),
            new(11, "Archive II", Bu("dead_letter_office strongroom muniment_room paper_mill"), BuRelic("dead_letter_box")),
            new(12, "Crossings", Bu("dissenting_opinion seal_of_office carry_forward clean_desk blanket_approval form_indenture"),
                BuRelic("carbon_paper")),
            new(13, "The final folder", Bu("grand_ledger grand_inquest proclamation clearance form_annual_return"), []),
        ],
        Pay,
        LevelCosts);

    // Wê (we_master.md §6), the same shape: 30 of his 80 cards to start (12 Common, 12 Uncommon, the 6 Act I Rares)
    // and 9 of his 18 relics; the boosters deepen one axis at a time — Feed, Swarm, Clay, Shades — twice, then cross
    // them. Reclaimed Blood is his from the start (it is how he works), never a booster's.
    private static string[] We_(string ids) => [.. ids.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Select(id => "we_" + id)];
    private static string[] WeRelic(string ids) => [.. ids.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Select(id => "we_relic_" + id)];

    public static Definition We { get; } = new(
        Converter.We.WeCharacter.Id,
        We_("""
            nip open_the_vein twin_fangs cloud_of_teeth screech hearing_in_the_dark rend wet_clay spit_blood grave_dirt
            veil_of_shades dust_bread
            gorge leech taste_first swarm_strike call_back pick_at_the_bones bloodletting pound_the_clay
            vengeful_clay rise_again burial_gift haunting
            banquet hive_of_night the_slaughtered_god burn_the_tools sevenfold_dark house_of_dust
            """),
        WeRelic("night_perch copper_fang bone_whistle cracked_bowl rams_horn_drum owl_feather blood_ledger funeral_bell gluttons_bowl"),
        [
            new(2, "Feed I", We_("drink_deep warm_wings thirst heavy_with_blood"), []),
            new(3, "Swarm I", We_("hang_together wingbeat wall_of_wings dense_swarm"), WeRelic("second_heart")),
            new(4, "Clay I", We_("blood_for_clay clay_skin fired_clay mixed_with_blood"), WeRelic("potters_wheel")),
            new(5, "Shades I", We_("fall_away bite_of_the_dead restless_dead the_ghost_in_the_clay"), WeRelic("mourning_veil")),
            new(6, "Feed II", We_("blood_bulwark spilt_blood full_belly bloodied_mouths red_harvest"), WeRelic("iron_teeth")),
            new(7, "Swarm II", We_("many_eyes umbrella_of_wings blot_out_the_moon mob feast_of_many"), WeRelic("hollow_bones")),
            new(8, "Clay II", We_("shaped_from_clay martyrs_due breath_into_clay dig_the_canals clay_remembers"), WeRelic("clay_mask")),
            new(9, "Shades II", We_("dirge call_below wings_of_the_dead clothed_like_birds dust_their_food"), WeRelic("death_mask")),
            new(10, "Wings", We_("insatiable heart_drum one_cloud overflowing_cup"), WeRelic("great_wings")),
            new(11, "Crossings", We_("glut thousand_wings strike_against_the_gods through_the_seven_gates"), WeRelic("tablet_shard")),
            new(12, "The Ledger", We_("swarm_of_the_dead_god return_from_below vein_of_the_world"), []),
            new(13, "Written Back In", We_("black_sky lent_to_the_clay the_ghost_remains"), []),
        ],
        Pay,
        LevelCosts);

    public static IReadOnlyList<Definition> All =>
        [Lieutenant, .. Archived.WithZauberlehrling(() => new[] { Apprentice }), Witch, .. Archived.WithNewBureaucrat(() => new[] { Bureaucrat }), We];

    public static IEnumerable<KeyValuePair<string, string>> Extra() =>
        All.Select(d => new KeyValuePair<string, string>(ExtraPrefix + d.Character, JsonSerializer.Serialize(d)));
}
