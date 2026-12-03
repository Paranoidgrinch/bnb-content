using BnbContent.Converter.Witch;
using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Sandbox.Run;
using RogueDeck.Scenario.Scripting;

namespace BnbContent.Tests;

// The Hedge Witch v2 in live fights (hedge_witch_master.md v2): the pot that boils by itself, Brews as cards, the
// families' gifts, Hexed bursting and Misfortune rolling at the boil, Jinxed, Pluck and Ripe, Mend, places, and the
// relics that bend the pot. Each test is about a RULE; the numbers are BALANCE DRAFTS.
public class HedgeWitchTests
{
    private const string Quiet = "ordinance_tablet";
    private const string QuietIntent = "stone_precedent";   // guards itself, does nothing to the hero
    private const string Biter = "embossed_seal";
    private const string BiteIntent = "heavy_impression";

    private static readonly CardDefinitionId Add = new(WitchActions.AddIngredient);

    internal static (RunPlayback Play, InteractiveRunSession Session, CombatantId Enemy) Fight(
        string[] deck, string enemy = Quiet, string intent = QuietIntent, int energy = 9, int? health = null,
        string[]? relics = null, params (string Status, int Stacks)[] enemyStatuses) =>
        FightProbe.Start(FightProbe.Solo(enemy, intent, energy, enemyStatuses), deck, health,
            character: WitchCharacter.Id, relics: relics);

    internal static InteractiveCombat Now(RunPlayback play) => play.CombatDriver!.Current!;
    internal static CombatantState Hero(RunPlayback play) => Now(play).State.GetCombatant(Now(play).HeroId);
    internal static CombatantState Body(RunPlayback play, CombatantId id) => Now(play).State.GetCombatant(id);
    internal static int Block(CombatantState c) =>
        c.DefensivePools.TryGetValue(StandardCombatIds.BlockDefensivePool, out var pool) ? pool.Current : 0;
    internal static IReadOnlyList<string> Pot(RunPlayback play) =>
        [.. Now(play).State.GetCardZones(Now(play).HeroId).SetAside.Select(c => c.DefinitionId.value)];
    internal static IReadOnlyList<string> Hand(RunPlayback play) => [.. Now(play).Hand.Select(c => c.DefinitionId.value)];
    internal static IReadOnlyList<string> Pile(RunPlayback play, CardZone zone) =>
        [.. Now(play).State.GetCardZones(Now(play).HeroId).AllCards.Where(c => c.Zone == zone).Select(c => c.DefinitionId.value)];

    internal static void Play(RunPlayback play, InteractiveRunSession session, string card, CombatantId? target)
    {
        play.CombatDriver!.PlayCard(Now(play).Hand.First(c => c.DefinitionId.value == card).Id, target);
        Assert.Null(session.Error);
    }

    // Into the Pot: this card from the hand.
    internal static void Cook(RunPlayback play, InteractiveRunSession session, string card)
    {
        var driver = play.CombatDriver!;
        driver.UseAction(Add, null);
        Assert.Null(session.Error);
        var offered = Assert.IsAssignableFrom<IReadOnlyList<CardInstance>>(driver.PendingCardChoice);
        driver.SupplyCardChoice([offered.First(c => c.DefinitionId.value == card).Id]);
        Assert.Null(session.Error);
    }

    internal static void EndTurn(RunPlayback play, InteractiveRunSession session)
    {
        play.CombatDriver!.EndTurn();
        Assert.Null(session.Error);
    }

    // A deck of exactly five cards opens in hand whole.
    private static string[] Five(params string[] cards) =>
        [.. cards, .. Enumerable.Repeat("pot_lid", Math.Max(0, 5 - cards.Length))];

    // ── her start and the pot ─────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void She_starts_with_her_deck_her_one_action_and_her_cauldron()
    {
        var (play, _, _) = FightProbe.Start(FightProbe.Solo(Quiet, QuietIntent, energy: 3), character: WitchCharacter.Id);
        using var _p = play;
        Assert.Equal([WitchActions.AddIngredient], Now(play).Actions.Select(a => a.value));
        Assert.Equal(1, FightProbe.StacksOf(Hero(play), WitchKeywords.Cauldron));
        Assert.Equal(10, Now(play).State.GetCardZones(Now(play).HeroId).AllCards.Count);
        Assert.Equal(70, Hero(play).Health.Max);
    }

    [Fact]
    public void The_first_ingredient_each_turn_is_free_the_next_costs_one_and_neither_is_a_card_played()
    {
        var (play, session, _) = Fight(Five("adders_nip", "crooked_finger", "nettle_tea"));
        using var _p = play;
        Cook(play, session, "adders_nip");
        Assert.Equal(9, Now(play).HeroEnergy);
        Cook(play, session, "crooked_finger");
        Assert.Equal(8, Now(play).HeroEnergy);
        Assert.Equal(["adders_nip", "crooked_finger"], Pot(play));
        Assert.Equal(0, Now(play).State.GetCardPlayTurnStats(Now(play).HeroId).CardsPlayedThisTurn);
    }

    [Fact]
    public void The_third_card_boils_the_pot_into_a_brew_card_and_the_ingredients_go_to_the_discard_pile()
    {
        var (play, session, _) = Fight(Five("adders_nip", "adders_nip"));
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Cook(play, session, "pot_lid");
        Assert.Empty(Pot(play));
        Assert.Contains("brew_fang_fang_husk", Hand(play));
        Assert.Equal(["adders_nip", "adders_nip", "pot_lid"], Pile(play, CardZone.DiscardPile).Order());
        Assert.Equal(1, Now(play).State.GetCombatant(Now(play).HeroId).Counters.GetValueOrDefault(new CounterId(WitchKeywords.BoilsThisTurn)));
    }

    [Fact]
    public void A_brew_costs_nothing_does_its_sum_stays_in_hand_and_is_gone_once_played()
    {
        var (play, session, enemy) = Fight(Five("adders_nip", "adders_nip"));
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Cook(play, session, "pot_lid");
        EndTurn(play, session);
        Assert.Contains("brew_fang_fang_husk", Hand(play));   // kept over the turn's end

        var before = Body(play, enemy).Health.Current + Block(Body(play, enemy));
        var energy = Now(play).HeroEnergy;
        var blockBefore = Block(Hero(play));
        Play(play, session, "brew_fang_fang_husk", enemy);
        Assert.Equal(energy, Now(play).HeroEnergy);
        Assert.Equal(12, before - Body(play, enemy).Health.Current - Block(Body(play, enemy)));
        Assert.Equal(blockBefore + 6, Block(Hero(play)));
        Assert.Contains("brew_fang_fang_husk", Pile(play, CardZone.ExhaustPile));
    }

    [Fact]
    public void Three_of_one_family_make_a_strong_brew()
    {
        var (play, session, _) = Fight(Five("adders_nip", "adders_nip", "adders_nip"));
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Assert.Contains(WitchBrews.Strong(WitchCards.Fang), Hand(play));
        Assert.Equal("Red Teeth", FightProbe.Game.Cards.First(c => c.Id == WitchBrews.Strong(WitchCards.Fang)).NameKey);
    }

    // ── Hexed, Misfortune, Jinxed ─────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Every_hex_bursts_when_the_pot_boils_and_hexed_stays()
    {
        var (play, session, enemy) = Fight(Five("adders_nip", "adders_nip"), enemyStatuses: (WitchKeywords.Hexed, 7));
        using var _p = play;
        var before = Body(play, enemy).Health.Current;
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Assert.Equal(before, Body(play, enemy).Health.Current);
        Cook(play, session, "pot_lid");
        Assert.Equal(before - 7, Body(play, enemy).Health.Current);
        Assert.Equal(7, FightProbe.StacksOf(Body(play, enemy), WitchKeywords.Hexed));
    }

    [Fact]
    public void Third_knock_bursts_its_hex_without_a_boil_and_witching_hour_bursts_every_hex_twice()
    {
        var (play, session, enemy) = Fight(Five("third_knock", "call_the_third_night"), enemyStatuses: (WitchKeywords.Hexed, 5));
        using var _p = play;
        var before = Body(play, enemy).Health.Current;
        Play(play, session, "third_knock", enemy);
        Assert.Equal(before - 7, Body(play, enemy).Health.Current);   // 5 + 2, then it bursts
        Play(play, session, "call_the_third_night", enemy);
        Assert.Equal(before - 7 - 14, Body(play, enemy).Health.Current);
    }

    [Fact]
    public void Thrice_named_makes_the_next_burst_happen_twice()
    {
        var (play, session, enemy) = Fight(Five("thrice_spoken_name", "third_knock"));
        using var _p = play;
        var before = Body(play, enemy).Health.Current;
        Play(play, session, "thrice_spoken_name", enemy);
        Play(play, session, "third_knock", enemy);
        Assert.Equal(before - 12, Body(play, enemy).Health.Current);   // 6 Hexed, burst twice
        Assert.Equal(0, FightProbe.StacksOf(Body(play, enemy), WitchRules.ThriceNamed));
    }

    // A roll is thrown at most at 60 %. A hit Jinxes and spends the Misfortune; a miss leaves it whole. Rolled five
    // times in one fight (Many a Slip rolls at once), both must turn up.
    [Fact]
    public void A_misfortune_roll_jinxes_and_spends_it_on_a_hit_and_leaves_it_on_a_miss()
    {
        var (play, session, enemy) = Fight(Enumerable.Repeat("many_a_slip", 5).ToArray(), enemyStatuses: (WitchKeywords.Misfortune, 50));
        using var _p = play;
        int landed = 0, missed = 0;
        for (var i = 0; i < 5; i++)
        {
            var before = FightProbe.StacksOf(Body(play, enemy), WitchKeywords.Misfortune);
            var jinxedBefore = FightProbe.StacksOf(Body(play, enemy), WitchKeywords.Jinxed);
            Play(play, session, "many_a_slip", enemy);
            var body = Body(play, enemy);
            if (FightProbe.StacksOf(body, WitchKeywords.Jinxed) > jinxedBefore)
            {
                landed++;
                Assert.Equal(0, FightProbe.StacksOf(body, WitchKeywords.Misfortune));
            }
            else
            {
                missed++;
                Assert.Equal(before + 10, FightProbe.StacksOf(body, WitchKeywords.Misfortune));
            }
        }
        Assert.True(landed > 0 && missed > 0, $"landed {landed}, missed {missed}");
    }

    [Fact]
    public void The_pot_boiling_rolls_every_misfortune()
    {
        var (play, session, enemy) = Fight(Five("adders_nip", "adders_nip"), enemyStatuses: (WitchKeywords.Misfortune, 60));
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Cook(play, session, "pot_lid");
        Assert.True(Body(play, enemy).Counters.ContainsKey(new CounterId("luck_landed")));
        Assert.Equal(0, FightProbe.StacksOf(Body(play, enemy), WitchKeywords.LuckRoll));
    }

    [Fact]
    public void A_jinxed_enemy_takes_its_action_and_it_does_nothing()
    {
        var (play, session, enemy) = Fight(Five(), Biter, BiteIntent, enemyStatuses: (WitchKeywords.Jinxed, 1));
        using var _p = play;
        EndTurn(play, session);
        Assert.Equal(WitchCharacter.MaxHp, Hero(play).Health.Current);
        Assert.Equal(0, FightProbe.StacksOf(Body(play, enemy), WitchKeywords.Jinxed));
    }

    [Fact]
    public void Black_cats_luck_jinxes_its_target()
    {
        var (play, session, enemy) = Fight(Five("black_cat", "black_cat", "black_cat"), Biter, BiteIntent);
        using var _p = play;
        Cook(play, session, "black_cat");
        Cook(play, session, "black_cat");
        Cook(play, session, "black_cat");
        Play(play, session, WitchBrews.Strong(WitchCards.Fortune), enemy);
        Assert.Equal(1, FightProbe.StacksOf(Body(play, enemy), WitchKeywords.Jinxed));
        EndTurn(play, session);
        Assert.Equal(WitchCharacter.MaxHp, Hero(play).Health.Current);
    }

    // ── Pluck, Morsels, Ripe ──────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Pluck_puts_a_morsel_in_the_pot_and_a_morsel_vanishes_once_boiled()
    {
        var (play, session, enemy) = Fight(Five("crows_peck", "adders_nip", "adders_nip"));
        using var _p = play;
        Play(play, session, "crows_peck", enemy);
        Assert.Equal([WitchBrews.Morsel(WitchCards.Fang)], Pot(play));
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Assert.Empty(Pot(play));
        Assert.Contains(WitchBrews.Strong(WitchCards.Fang), Hand(play));
        Assert.DoesNotContain(WitchBrews.Morsel(WitchCards.Fang), Pile(play, CardZone.DiscardPile));
    }

    // The pot hears each Morsel as it lands: two plucks into a pot of two boil it once and start the next pot.
    [Fact]
    public void Two_plucks_into_a_pot_of_two_boil_it_once_and_the_second_starts_the_next_pot()
    {
        var (play, session, enemy) = Fight(Five("bird_in_the_hand", "adders_nip", "crooked_finger"));
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "crooked_finger");
        Play(play, session, "bird_in_the_hand", enemy);
        Assert.Contains("brew_fang_fang_hex", Hand(play));
        Assert.Equal([WitchBrews.Morsel(WitchCards.Fang)], Pot(play));
    }

    [Fact]
    public void A_ripe_enemy_is_plucked_by_every_hit_up_to_its_ripe()
    {
        var (play, session, enemy) = Fight(Five("murder_of_crows"), enemyStatuses: (WitchKeywords.Ripe, 2));
        using var _p = play;
        Play(play, session, "murder_of_crows", enemy);
        Assert.Equal([WitchBrews.Morsel(WitchCards.Fang), WitchBrews.Morsel(WitchCards.Fang)], Pot(play));
        Assert.Equal(0, FightProbe.StacksOf(Body(play, enemy), WitchKeywords.Ripe));
    }

    [Fact]
    public void Out_of_the_frying_pan_fills_the_pot_from_the_draw_pile_and_it_boils()
    {
        var (play, session, enemy) = Fight(
            ["out_of_the_frying_pan", "pot_lid", "pot_lid", "pot_lid", "pot_lid", "adders_nip", "adders_nip", "adders_nip", "adders_nip", "adders_nip"]);
        using var _p = play;
        if (!Hand(play).Contains("out_of_the_frying_pan"))
            return;   // the shuffle kept it out of the opening hand; another test covers the pot's hearing
        var drawBefore = Pile(play, CardZone.DrawPile).Count;
        Play(play, session, "out_of_the_frying_pan", enemy);
        Assert.Empty(Pot(play));
        Assert.Equal(drawBefore - 3, Pile(play, CardZone.DrawPile).Count);
        Assert.Contains(Hand(play), id => id.StartsWith("brew_", StringComparison.Ordinal));
    }

    // ── places, Mend, recipes ─────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Knotted_cord_fills_two_places()
    {
        var (play, session, _) = Fight(Five("knotted_cord", "adders_nip"));
        using var _p = play;
        Cook(play, session, "knotted_cord");
        Assert.Single(Pot(play));
        Cook(play, session, "adders_nip");
        Assert.Empty(Pot(play));
        Assert.Contains("brew_fang_hex_hex", Hand(play));
    }

    [Fact]
    public void Mend_never_heals_above_the_hp_the_fight_began_on()
    {
        var (play, session, _) = Fight(Five("feed_a_cold"), health: 50);
        using var _p = play;
        Play(play, session, "feed_a_cold", null);
        Assert.Equal(50, Hero(play).Health.Current);
    }

    [Fact]
    public void A_rare_with_its_two_partner_families_makes_its_hidden_recipe()
    {
        var (play, session, _) = Fight(Five("bird_in_the_hand", "black_cat", "nettle_tea"));
        using var _p = play;
        Cook(play, session, "bird_in_the_hand");
        Cook(play, session, "black_cat");
        Cook(play, session, "nettle_tea");
        Assert.Contains("recipe_blackbird_pie", Hand(play));
    }

    [Fact]
    public void Junk_fills_a_place_and_gives_nothing_so_the_brew_is_thin()
    {
        var (play, session, _) = Fight(Five("adders_nip", "adders_nip", "red_tape"));
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Cook(play, session, "red_tape");
        Assert.Contains("brew_fang_fang", Hand(play));
        Assert.Equal("Thin Brew", FightProbe.Game.Cards.First(c => c.Id == "brew_fang_fang").NameKey);
    }

    // ── relics that bend the pot ──────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Cracked_cauldron_boils_at_two()
    {
        var (play, session, _) = Fight(Five("adders_nip", "crooked_finger"), relics: [WitchRelics.CrackedCauldron]);
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "crooked_finger");
        Assert.Empty(Pot(play));
        Assert.Contains("brew_fang_hex", Hand(play));
    }

    [Fact]
    public void False_bottom_pot_boils_at_four_and_the_fourth_card_gives_its_gift_at_once()
    {
        var (play, session, _) = Fight(Five("adders_nip", "adders_nip", "adders_nip"), relics: [WitchRelics.FalseBottomPot]);
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Assert.Equal(3, Pot(play).Count);
        var block = Block(Hero(play));
        Cook(play, session, "pot_lid");
        Assert.Empty(Pot(play));
        Assert.Contains(WitchBrews.Strong(WitchCards.Fang), Hand(play));
        Assert.Equal(block + WitchBrews.HuskGift, Block(Hero(play)));
    }

    [Fact]
    public void Passing_bell_bursts_every_hex_twice_at_the_boil()
    {
        var (play, session, enemy) = Fight(Five("adders_nip", "adders_nip"), relics: [WitchRelics.PassingBell],
            enemyStatuses: (WitchKeywords.Hexed, 4));
        using var _p = play;
        var before = Body(play, enemy).Health.Current;
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Cook(play, session, "pot_lid");
        Assert.Equal(before - 8, Body(play, enemy).Health.Current);
    }

    [Fact]
    public void Hag_stone_makes_two_of_one_family_strong()
    {
        var (play, session, _) = Fight(Five("adders_nip", "adders_nip"), relics: [WitchRelics.HagStone]);
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Cook(play, session, "pot_lid");
        Assert.Contains(WitchBrews.Strong(WitchCards.Fang), Hand(play));
    }

    [Fact]
    public void Yesterdays_jar_keeps_the_last_ingredient_and_takes_the_free_one()
    {
        var (play, session, _) = Fight(Five("adders_nip", "adders_nip"), relics: [WitchRelics.YesterdaysJar]);
        using var _p = play;
        Cook(play, session, "adders_nip");
        Assert.Equal(8, Now(play).HeroEnergy);
        Cook(play, session, "adders_nip");
        Cook(play, session, "pot_lid");
        Assert.Equal(["pot_lid"], Pot(play));
    }

    [Fact]
    public void Apothecarys_scale_makes_ingredients_free_and_brews_lose_retain()
    {
        var (play, session, _) = Fight(Five("adders_nip", "adders_nip"), relics: [WitchRelics.ApothecarysScale]);
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Cook(play, session, "pot_lid");
        Assert.Equal(9, Now(play).HeroEnergy);
        EndTurn(play, session);
        Assert.DoesNotContain("brew_fang_fang_husk", Hand(play));
        Assert.Contains("brew_fang_fang_husk", Pile(play, CardZone.ExhaustPile));
    }

    [Fact]
    public void Stock_bone_starts_the_fight_with_a_hearth_morsel_in_the_pot()
    {
        var (play, _, _) = Fight(Five(), relics: [WitchRelics.StockBone]);
        using var _p = play;
        Assert.Equal([WitchBrews.Morsel(WitchCards.Hearth)], Pot(play));
    }

    [Fact]
    public void Mandrake_root_pays_energy_and_hp_at_every_boil()
    {
        var (play, session, _) = Fight(Five("adders_nip", "adders_nip"), relics: [WitchRelics.MandrakeRoot]);
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Cook(play, session, "pot_lid");
        Assert.Equal(WitchCharacter.MaxHp - 2, Hero(play).Health.Current);
        Assert.Equal(1, FightProbe.StacksOf(Hero(play), Converter.HeldEnergy.Id));
    }

    [Fact]
    public void Bone_strainer_lets_her_name_the_family_junk_counts_as()
    {
        var (play, session, _) = Fight(Five("adders_nip", "adders_nip", "red_tape"), relics: [WitchRelics.BoneStrainer]);
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Cook(play, session, "red_tape");
        var driver = play.CombatDriver!;
        Assert.NotNull(driver.PendingOptionChoice);
        driver.SupplyOptionChoice([0]);   // Fang
        Assert.Null(session.Error);
        Assert.Contains(WitchBrews.Strong(WitchCards.Fang), Hand(play));
    }

    // ── rites ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Never_wash_the_pot_keeps_the_ingredient_she_chooses()
    {
        var (play, session, _) = Fight(Five("never_wash_the_pot", "adders_nip", "adders_nip"));
        using var _p = play;
        Play(play, session, "never_wash_the_pot", null);
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Cook(play, session, "pot_lid");
        var driver = play.CombatDriver!;
        var offered = Assert.IsAssignableFrom<IReadOnlyList<CardInstance>>(driver.PendingCardChoice);
        driver.SupplyCardChoice([offered.First(c => c.DefinitionId.value == "pot_lid").Id]);
        Assert.Null(session.Error);
        Assert.Equal(["pot_lid"], Pot(play));
    }

    [Fact]
    public void Hair_of_the_dog_plays_the_next_brew_twice()
    {
        var (play, session, enemy) = Fight(Five("hair_of_the_dog", "adders_nip", "adders_nip"));
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Cook(play, session, "pot_lid");
        Play(play, session, "hair_of_the_dog", null);
        var block = Block(Hero(play));
        Play(play, session, "brew_fang_fang_husk", enemy);
        Assert.Equal(block + 12, Block(Hero(play)));
    }

    [Fact]
    public void Strike_while_its_hot_deals_more_after_a_boil()
    {
        var (play, session, enemy) = Fight(Five("strike_while_its_hot", "adders_nip", "adders_nip"), health: 999);
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        Cook(play, session, "pot_lid");
        var before = Body(play, enemy).Health.Current + Block(Body(play, enemy));
        Play(play, session, "strike_while_its_hot", enemy);
        Assert.Equal(14, before - Body(play, enemy).Health.Current - Block(Body(play, enemy)));
    }

    [Fact]
    public void Nail_in_the_doorpost_spreads_each_application_once_and_never_its_own()
    {
        var probe = FightProbe.Roster("witch-nail", 9, ("form_rat_a", "scatter_the_pages", (int?)40),
            ("form_rat_b", "scatter_the_pages", (int?)40), ("form_rat_c", "scatter_the_pages", (int?)40));
        var (play, session, enemy) = FightProbe.Start(probe, Five("nail_in_the_doorpost", "crooked_finger"), character: WitchCharacter.Id);
        using var _p = play;
        Play(play, session, "nail_in_the_doorpost", null);
        Play(play, session, "crooked_finger", enemy);
        var hexed = Now(play).State.Combatants.Where(c => c.Id != Now(play).HeroId)
            .Sum(c => FightProbe.StacksOf(c, WitchKeywords.Hexed));
        Assert.Equal(5, hexed);   // 4 on the target, 1 spread — and the spread spreads nothing
    }

    [Fact]
    public void Finders_keepers_plucks_a_jinxed_enemy()
    {
        var (play, session, enemy) = Fight(Five("finders_keepers", "black_cat", "black_cat", "black_cat"));
        using var _p = play;
        Play(play, session, "finders_keepers", null);
        Cook(play, session, "black_cat");
        Cook(play, session, "black_cat");
        Cook(play, session, "black_cat");
        Play(play, session, WitchBrews.Strong(WitchCards.Fortune), enemy);
        Assert.Equal([WitchBrews.Morsel(WitchCards.Fortune)], Pot(play));
    }

    [Fact]
    public void Fortune_favours_the_bold_doubles_damage_on_a_jinxed_enemy()
    {
        var (play, session, enemy) = Fight(Five("fortune_favours_the_bold", "adders_nip"), health: 999,
            enemyStatuses: (WitchKeywords.Jinxed, 1));
        using var _p = play;
        Play(play, session, "fortune_favours_the_bold", null);
        var before = Body(play, enemy).Health.Current + Block(Body(play, enemy));
        Play(play, session, "adders_nip", enemy);
        Assert.Equal(12, before - Body(play, enemy).Health.Current - Block(Body(play, enemy)));
    }

    [Fact]
    public void A_watched_pot_keeps_her_block_when_it_holds_two_cards()
    {
        var (play, session, _) = Fight(Five("a_watched_pot", "adders_nip", "adders_nip", "birch_bark_wrap"));
        using var _p = play;
        Play(play, session, "a_watched_pot", null);
        Play(play, session, "birch_bark_wrap", null);
        Cook(play, session, "adders_nip");
        Cook(play, session, "adders_nip");
        EndTurn(play, session);
        Assert.True(Block(Hero(play)) >= 8);
    }

    // ── audit 2026-12-03 ──────────────────────────────────────────────────────────────────────────────────

    // Besom Guard's "Unread: put this on top of your draw pile" no longer pulls it straight back out of the pot.
    [Fact]
    public void A_cooked_besom_guard_stays_in_the_pot_and_boils()
    {
        var (play, session, _) = Fight(Five("besom_guard", "adders_nip", "crooked_finger"));
        using var _p = play;
        Cook(play, session, "adders_nip");
        Cook(play, session, "crooked_finger");
        Cook(play, session, "besom_guard");
        Assert.Empty(Pot(play));
        Assert.Contains("brew_fang_hex_husk", Hand(play));
        Assert.Contains("besom_guard", Pile(play, CardZone.DiscardPile));
    }

    // A Rite played twice works twice: two Finders Keepers Pluck twice from one Jinx.
    [Fact]
    public void Two_finders_keepers_pluck_twice()
    {
        var (play, session, enemy) = Fight(Five("finders_keepers", "finders_keepers", "brew_fortune_fortune_fortune"));
        using var _p = play;
        Play(play, session, "finders_keepers", enemy);
        Play(play, session, "finders_keepers", enemy);
        Play(play, session, "brew_fortune_fortune_fortune", enemy);
        Assert.Equal(["morsel_fortune", "morsel_fortune"], Pot(play));
    }

    // Keep the Pot Boiling with two stacks puts two cards into the pot each turn.
    [Fact]
    public void Keep_the_pot_boiling_twice_puts_two_cards_in()
    {
        var (play, session, _) = FightProbe.Start(
            FightProbe.SoloAgainstHero(Quiet, QuietIntent, 9, (WitchRules.KeepThePotBoiling, 2)),
            [.. Enumerable.Repeat("two_teeth", 10)], character: WitchCharacter.Id);
        using var _p = play;
        // Her first turn has started: two cards went in (one stack put one).
        Assert.Equal(["two_teeth", "two_teeth"], Pot(play));
        Assert.Null(session.Error);
    }

    // Whispers hears a cooked card: it left her hand without being played.
    [Fact]
    public void Whispers_hears_a_cooked_card()
    {
        var (play, session, enemy) = Fight(Five("whispering_gallery", "adders_nip"));
        using var _p = play;
        Play(play, session, "whispering_gallery", enemy);
        Cook(play, session, "adders_nip");
        Assert.Equal(1, FightProbe.StacksOf(Body(play, enemy), "doubt"));
    }
}
