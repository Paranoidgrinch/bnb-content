using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Cards.CardAuthoring;
using static BnbContent.Converter.We.WeKeywords;

namespace BnbContent.Converter.We;

// The 35 Uncommons (we_master.md §4): 28 from Act I, 7 from Act II.
public static partial class WeCards
{
    public static IReadOnlyList<BnbCard> Uncommons()
    {
        // Feed
        var gorge = Uncommon("we_gorge", "Gorge", DeedTag, 2, "Deal 10 damage. Feed 3. If it dies, Feed 3 more.", Gorge(10, 3));
        var thirst = Uncommon("we_thirst", "Thirst", WorkingTag, 0, "This turn, your Feed heals 1 more. Draw 1 card.",
            Seq(Apply(Thirst, 1, You), Draw(1)));
        var heavyWithBlood = Uncommon("we_heavy_with_blood", "Heavy with Blood", DeedTag, 1,
            "Deal 6 damage, +1 for every 2 Surplus.", Strike(Plus(C(6), Div(Counter(Surplus), 2))));
        var bloodBulwark = Uncommon("we_blood_bulwark", "Blood Bulwark", WorkingTag, 1, "Gain 5 Block, +1 for every 2 Surplus.",
            Block(Plus(C(5), Div(Counter(Surplus), 2))));
        var spiltBlood = Uncommon("we_spilt_blood", "Spilt Blood", WorkingTag, 0, "Spend 5 Surplus: gain 2 Energy.",
            SpendSurplus(5, Energy_(2)));
        var leech = Uncommon("we_leech", "Leech", DeedTag, 1, "Retain. Deal 6 damage. Feed 3.", Fed(Strike(6), 3), retain: true);
        var fullBelly = Rite("we_full_belly", "Full Belly", 1, "Whenever you Feed at full HP, gain 2 Block.",
            WeRites.FullBelly, "uncommon", 1);
        var tasteFirst = Uncommon("we_taste_first", "Taste First", DeedTag, 0,
            "Deal 3 damage. Your next attack this turn Feeds 2 more.", Seq(Strike(3), Apply(TasteFirst, 2, You)));
        var bloodiedMouths = Uncommon("we_bloodied_mouths", "Bloodied Mouths", DeedTag, 2,
            "Deal 7 damage to ALL enemies. Feed 2 for each enemy that lost HP.", ForEachEnemy(Fed(Strike(7, It), 2)), act: 2);

        // Swarm
        var swarmStrike = Uncommon("we_swarm_strike", "Swarm Strike", DeedTag, 1, "Deal 3 damage, +2 for each bat.",
            Strike(Plus(C(3), Mul(BatsCounted, 2))));
        var wallOfWings = Uncommon("we_wall_of_wings", "Wall of Wings", WorkingTag, 2, "Gain 3 Block for each bat.",
            Block(Mul(BatsCounted, 3)));
        var callBack = Uncommon("we_call_back", "Call Back", WorkingTag, 1, "Feed 5. Exhaust.", Feed(5), tags: Exhausts);
        var denseSwarm = Rite("we_dense_swarm", "Dense Swarm", 1, "While no bat is missing, your attacks deal 2 more damage.",
            WeRites.DenseSwarm, "uncommon", 1, IfNoBatMissing(Apply(WeRites.DenseBonus, 2, You)));
        var manyEyes = Rite("we_many_eyes", "Many Eyes", 1, "At the start of your turn, if no bat is missing, draw 1 card.",
            WeRites.ManyEyes, "uncommon", 1);
        var pickAtTheBones = Uncommon("we_pick_at_the_bones", "Pick at the Bones", DeedTag, 1, "Deal 2 damage three times. Feed 1.",
            Fed(Again(3, Strike(2)), 1));
        var umbrellaOfWings = Uncommon("we_umbrella_of_wings", "Umbrella of Wings", WorkingTag, 1,
            "Gain 5 Block. If two or more enemies intend to attack, gain 5 more.", Umbrella(5));
        var blotOutTheMoon = Uncommon("we_blot_out_the_moon", "Blot Out the Moon", WorkingTag, 2,
            "Apply 1 Doubt to ALL enemies for each bat. Exhaust.", ForEachEnemy(Doubt(BatsCounted, It)), act: 2, tags: Exhausts);
        var mob = Uncommon("we_mob", "Mob", DeedTag, 2, "Deal 4 damage to a random enemy once for each bat.",
            PerBat(CombatNodeModel.RandomTargets(AllEnemies, C(1), Strike(4, It))), act: 2);

        // Clay
        var vengefulClay = Uncommon("we_vengeful_clay", "Vengeful Clay", DeedTag, 1,
            "Deal 4 damage, +2 for each HP you lost this turn (max +16).", Vengeful(4, 2, 16));
        var firedClay = Rite("we_fired_clay", "Fired Clay", 1, "Whenever you lose HP on your turn, gain 2 Block.",
            WeRites.FiredClay, "uncommon", 1);
        var bloodletting = Uncommon("we_bloodletting", "Bloodletting", WorkingTag, 1, "Lose 4 HP. Draw 3 cards.",
            Seq(LoseHp(4), Draw(3)), tags: Blood);
        var mixedWithBlood = Uncommon("we_mixed_with_blood", "Mixed with Blood", WorkingTag, 1,
            "Lose 5 HP. Your next attack this turn deals double damage.", Seq(LoseHp(5), Apply(MixedWithBlood, 1, You)), tags: Blood);
        var shapedFromClay = Uncommon("we_shaped_from_clay", "Shaped from Clay", WorkingTag, 1,
            "Lose 4 HP. Add 2 Clay Bites to your hand.", Seq(LoseHp(4), AddCard(ClayBiteId, CardZone.Hand, 2)), tags: Blood);
        var poundTheClay = Uncommon("we_pound_the_clay", "Pound the Clay", DeedTag, 2,
            "Deal 8 damage twice. If you lost HP this turn, three times.", Pound(8));
        var martyrsDue = Rite("we_martyrs_due", "Martyr's Due", 1, "Whenever you lose HP on your turn, deal 3 damage to a random enemy.",
            WeRites.MartyrsDue, "uncommon", 1);
        var breathIntoClay = Uncommon("we_breath_into_clay", "Breath into Clay", WorkingTag, 1, "Lose 6 HP. Gain 3 Energy. Exhaust.",
            Seq(LoseHp(6), Energy_(3)), act: 2, tags: BloodExhaust);
        var digTheCanals = Uncommon("we_dig_the_canals", "Dig the Canals", WorkingTag, 1,
            "Lose 3 HP. Your next 2 cards this turn cost 1 less.", Seq(LoseHp(3), Apply(DigTheCanals, 2, You)), act: 2, tags: Blood);

        // Shades
        var restlessDead = Rite("we_restless_dead", "Restless Dead", 1, "Whenever a bat dies, deal 4 damage to ALL enemies.",
            WeRites.RestlessDead, "uncommon", 1);
        var riseAgain = Uncommon("we_rise_again", "Rise Again", WorkingTag, 1, "Spend 2 Shades: gain 2 Energy and draw 2 cards.",
            SpendShades(2, Seq(Energy_(2), Draw(2))));
        var haunting = Uncommon("we_haunting", "Haunting", WorkingTag, 1, "Apply 2 Liable. Spend 1 Shade: apply 2 Doubt too.",
            Seq(Liable(2), SpendShades(1, Doubt(2))));
        var dirge = Uncommon("we_dirge", "Dirge", DeedTag, 2, "Deal 2 damage to ALL enemies, +2 for each Shade.",
            ForEachEnemy(Strike(Plus(C(2), Mul(Own(Shades), 2)), It)));
        var burialGift = Uncommon("we_burial_gift", "Burial Gift", DeedTag, 1, "Deal 9 damage. If it dies, gain 2 Shades.",
            Seq(Strike(9), If(ItDied, GainShades(2))));
        var ghostInTheClay = Rite("we_the_ghost_in_the_clay", "The Ghost in the Clay", 2,
            "At the end of your turn, spend 1 Shade to gain 8 Block.", WeRites.GhostInTheClay, "uncommon", 1);
        var callBelow = Uncommon("we_call_below", "Call Below", WorkingTag, 0, "Lose 4 HP. Gain 1 Shade. Draw 1 card.",
            Seq(LoseHp(4), GainShades(1), Draw(1)), act: 2, tags: Blood);
        var wingsOfTheDead = Uncommon("we_wings_of_the_dead", "Wings of the Dead", WorkingTag, 1,
            "Gain 4 Block. Spend all Shades: gain 4 more for each.", WingsOfTheDead(4, 4), act: 2);

        return
        [
            gorge, gorge.Upgraded("Deal 14 damage. Feed 4. If it dies, Feed 4 more.", Gorge(14, 4)),
            thirst, thirst.Upgraded("This turn, your Feed heals 2 more. Draw 1 card.", Seq(Apply(Thirst, 2, You), Draw(1))),
            heavyWithBlood, heavyWithBlood.Upgraded("Deal 9 damage, +1 for every 2 Surplus.",
                Strike(Plus(C(9), Div(Counter(Surplus), 2)))),
            bloodBulwark, bloodBulwark.Upgraded("Gain 8 Block, +1 for every 2 Surplus.", Block(Plus(C(8), Div(Counter(Surplus), 2)))),
            spiltBlood, spiltBlood.Upgraded("Spend 5 Surplus: gain 2 Energy and draw 1 card.", SpendSurplus(5, Seq(Energy_(2), Draw(1)))),
            leech, leech.Upgraded("Retain. Deal 9 damage. Feed 4.", Fed(Strike(9), 4)),
            fullBelly, fullBelly.Upgraded("Whenever you Feed at full HP, gain 3 Block.", InstallRite(WeRites.FullBellyPlus)),
            tasteFirst, tasteFirst.Upgraded("Deal 5 damage. Your next attack this turn Feeds 3 more.",
                Seq(Strike(5), Apply(TasteFirst, 3, You))),
            bloodiedMouths, bloodiedMouths.Upgraded("Deal 10 damage to ALL enemies. Feed 2 for each enemy that lost HP.",
                ForEachEnemy(Fed(Strike(10, It), 2))),
            swarmStrike, swarmStrike.Upgraded("Deal 4 damage, +3 for each bat.", Strike(Plus(C(4), Mul(BatsCounted, 3)))),
            wallOfWings, wallOfWings.Upgraded("Gain 4 Block for each bat.", Block(Mul(BatsCounted, 4))),
            callBack, callBack.Upgraded("Feed 7. Exhaust.", Feed(7)),
            denseSwarm, denseSwarm.Upgraded("While no bat is missing, your attacks deal 3 more damage.",
                Seq(InstallRite(WeRites.DenseSwarmPlus), IfNoBatMissing(Apply(WeRites.DenseBonus, 3, You)))),
            manyEyes, manyEyes.Upgraded("At the start of your turn, if no bat is missing, draw 1 card and gain 3 Block.",
                InstallRite(WeRites.ManyEyesPlus)),
            pickAtTheBones, pickAtTheBones.Upgraded("Deal 3 damage three times. Feed 1.", Fed(Again(3, Strike(3)), 1)),
            umbrellaOfWings, umbrellaOfWings.Upgraded("Gain 7 Block. If two or more enemies intend to attack, gain 7 more.",
                Umbrella(7)),
            blotOutTheMoon, blotOutTheMoon.Upgraded("Retain. Apply 1 Doubt to ALL enemies for each bat. Exhaust.",
                retainInHand: true),
            mob, mob.Upgraded("Deal 5 damage to a random enemy once for each bat.",
                PerBat(CombatNodeModel.RandomTargets(AllEnemies, C(1), Strike(5, It)))),
            vengefulClay, vengefulClay.Upgraded("Deal 6 damage, +3 for each HP you lost this turn (max +24).", Vengeful(6, 3, 24)),
            firedClay, firedClay.Upgraded("Whenever you lose HP on your turn, gain 3 Block.", InstallRite(WeRites.FiredClayPlus)),
            bloodletting, bloodletting.Upgraded("Lose 4 HP. Draw 4 cards.", Seq(LoseHp(4), Draw(4))),
            mixedWithBlood, mixedWithBlood.Upgraded("Lose 3 HP. Your next attack this turn deals double damage.",
                Seq(LoseHp(3), Apply(MixedWithBlood, 1, You))),
            shapedFromClay, shapedFromClay.Upgraded("Lose 4 HP. Add 2 Clay Bites+ to your hand.",
                Seq(LoseHp(4), AddCard(ClayBiteId + "+", CardZone.Hand, 2))),
            poundTheClay, poundTheClay.Upgraded("Deal 11 damage twice. If you lost HP this turn, three times.", Pound(11)),
            martyrsDue, martyrsDue.Upgraded("Whenever you lose HP on your turn, deal 5 damage to a random enemy.",
                InstallRite(WeRites.MartyrsDuePlus)),
            breathIntoClay, breathIntoClay.Upgraded("Lose 4 HP. Gain 3 Energy. Exhaust.", Seq(LoseHp(4), Energy_(3))),
            digTheCanals, digTheCanals.Upgraded("Lose 3 HP. Your next 2 cards this turn cost 1 less.", cost: 0),
            restlessDead, restlessDead.Upgraded("Whenever a bat dies, deal 6 damage to ALL enemies.", InstallRite(WeRites.RestlessDeadPlus)),
            riseAgain, riseAgain.Upgraded("Spend 2 Shades: gain 2 Energy and draw 3 cards.", SpendShades(2, Seq(Energy_(2), Draw(3)))),
            haunting, haunting.Upgraded("Apply 3 Liable. Spend 1 Shade: apply 3 Doubt too.", Seq(Liable(3), SpendShades(1, Doubt(3)))),
            dirge, dirge.Upgraded("Deal 4 damage to ALL enemies, +3 for each Shade.",
                ForEachEnemy(Strike(Plus(C(4), Mul(Own(Shades), 3)), It))),
            burialGift, burialGift.Upgraded("Deal 12 damage. If it dies, gain 2 Shades.", Seq(Strike(12), If(ItDied, GainShades(2)))),
            ghostInTheClay, ghostInTheClay.Upgraded("At the end of your turn, spend 1 Shade to gain 11 Block.",
                InstallRite(WeRites.GhostInTheClayPlus)),
            callBelow, callBelow.Upgraded("Lose 2 HP. Gain 1 Shade. Draw 1 card.", Seq(LoseHp(2), GainShades(1), Draw(1))),
            wingsOfTheDead, wingsOfTheDead.Upgraded("Gain 5 Block. Spend all Shades: gain 5 more for each.", WingsOfTheDead(5, 5)),
        ];
    }

    private static CombatNodeModel Gorge(int damage, int feed) =>
        Seq(Fed(Strike(damage), feed), If(ItDied, FeedNow(FeedOf(feed, attack: false))));

    private static CombatNodeModel Vengeful(int flat, int per, int max) =>
        Strike(Plus(C(flat), MinOf(Mul(Counter(LostThisTurn), per), C(max))));

    private static CombatNodeModel Pound(int damage) =>
        If(LostHpThisTurn, Again(3, Strike(damage)), Again(2, Strike(damage)));

    // "If two or more enemies intend to attack": counted one enemy at a time.
    private static CombatNodeModel Umbrella(int block) =>
        Seq(Block(block),
            SetCounter(Scratch, C(0)),
            ForEachEnemy(If(new CombatConditionSpec("intends", It, Id: nameof(IntentKind.Attack)),
                new CombatNodeModel("setCombatantCounter", You, C(1), CounterId: Scratch, Relative: true))),
            If(CounterAtLeast(Scratch, 2), Block(block)));

    // "Spend all Shades: gain N more for each."
    private static CombatNodeModel WingsOfTheDead(int block, int per) =>
        Seq(Block(block),
            SetCounter(Scratch, Own(Shades)),
            If(CounterAtLeast(Scratch, 1), Seq(
                new CombatNodeModel("removeStatus", You, StatusId: Shades),
                Block(Mul(Counter(Scratch), per)))));
}
