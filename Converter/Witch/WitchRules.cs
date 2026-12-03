using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Authoring;
using BnbContent.Converter.Lieutenant;
using static BnbContent.Converter.Lieutenant.Statuses;

namespace BnbContent.Converter.Witch;

// The marks and Rites her cards leave on the table (hedge_witch_master.md v2 §8). A rule that outlives its card lives
// on a status. A Rite's stacks are its amount, so a second copy — or the upgrade — adds to the first; a Rite with two
// numbers has a "+" status of its own. Some marks are only READ (by the burst, the roll, the pot): they carry no
// trigger and say what they mean.
public static class WitchRules
{
    // ── marks on an enemy ─────────────────────────────────────────────────────────────────────────────────
    public const string ThriceNamed = "thrice_named";          // its next burst happens twice (read by Hexed)
    public const string SpeakIll = "speak_ill_of_the_dead";    // dying, a random enemy gets its Hexed
    public const string LastBreath = "last_breath_hex";        // dying, every enemy gains its Hexed
    public const string BadPenny = "bad_penny";                // a miss adds this much Misfortune (read by the roll)
    public const string ThirdTimeLucky = "third_time_lucky";   // its next roll is three throws (read by the roll)
    public const string SevenYears = "seven_years";            // keeps its Misfortune when it lands (read by the roll)

    // ── marks on her ──────────────────────────────────────────────────────────────────────────────────────
    public const string ThornHedge = "thorn_hedge";
    public const string SnailShell = "snail_shell";
    public const string HedgehogCurl = "hedgehog_curl";
    public const string WinterBark = "winter_bark";
    public const string WolfWaits = "wolf_waits";
    public const string Habits = "hedge_witch_habits";
    public const string KeepBlock = "keep_block";              // Tortoise Soup: Block does not fade next turn
    public const string EnergyNextTurn = "energy_next_turn";   // It Never Boils
    public const string HairOfTheDog = "hair_of_the_dog";
    public const string WatchedPotHold = "watched_pot_hold";   // A Watched Pot, granted for one turn start

    // ── Rites ─────────────────────────────────────────────────────────────────────────────────────────────
    public const string NailInTheDoorpost = "nail_in_the_doorpost";
    public const string BottleTree = "bottle_tree";
    public const string WitchBottle = "witch_bottle";
    public const string Ironwood = "ironwood";                 // read by the boil
    public const string UnderTheHedge = "under_the_hedge";     // read by the boil
    public const string SlowAndSteady = "slow_and_steady";     // read by the pot's entry
    public const string BlackthornWinter = "blackthorn_winter";
    public const string BlackthornWinterPlus = "blackthorn_winter_plus";
    public const string AWatchedPot = "a_watched_pot";
    public const string IllWishing = "ill_wishing";
    public const string HexInTheRafters = "hex_in_the_rafters"; // read by Hexed
    public const string KeepThePotBoiling = "keep_the_pot_boiling";
    public const string KeepThePotBoilingPlus = "keep_the_pot_boiling_plus";
    public const string NeverWashThePot = "never_wash_the_pot";         // read by the boil
    public const string NeverWashThePotPlus = "never_wash_the_pot_plus"; // read by the boil
    public const string TellTheBees = "tell_the_bees";
    public const string TellTheBeesPlus = "tell_the_bees_plus";
    public const string HorseshoeOverTheDoor = "horseshoe_over_the_door";
    public const string FindersKeepers = "finders_keepers";
    public const string FindersKeepersPlus = "finders_keepers_plus";
    public const string FortuneFavours = "fortune_favours_the_bold";

    public const string WolfTag = "ing_wolf_at_the_door";
    private const string NailSpreading = "nail_spreading";
    private const string HorseshoeLatch = "horseshoe_turn";

    public static IReadOnlyList<StatusData> All() =>
    [
        Mark(ThriceNamed, "Thrice Named", StatusPolarity.Debuff, "Its next Hex burst happens twice."),
        DyingCurse(SpeakIll, "Speak Ill of the Dead", "When this enemy dies, a random enemy gets its Hexed.", spreadToAll: false),
        DyingCurse(LastBreath, "Last-Breath Hex", "When this enemy dies, every enemy gains its Hexed.", spreadToAll: true),
        Mark(BadPenny, "Bad Penny", StatusPolarity.Debuff, "Whenever its Misfortune misses, it gains this much more."),
        Mark(ThirdTimeLucky, "Third Time Lucky", StatusPolarity.Debuff, "Its next Misfortune roll is made three times."),
        Mark(SevenYears, "Seven Years' Bad Luck", StatusPolarity.Debuff, "It keeps its Misfortune when it lands."),

        ThornHedgeMark(), SnailShellMark(), Retaliation(HedgehogCurl, "Hedgehog Curl",
            "Every enemy that attacks you this turn takes this much damage.", thisTurnOnly: true, hexedToo: 0),
        WinterBarkMark(), WolfWaitsStatus(), HabitsStatus(), KeepBlockStatus(), EnergyNextTurnStatus(), HairOfTheDogStatus(),
        Status(WatchedPotHold, "A Watched Pot", StatusPolarity.Buff, "Your Block doesn't fade at the start of your turn.",
            tags: [StandardCombatIds.RetainBlockTag.value]),

        NailRite(),
        OnBrew(BottleTree, "Bottle Tree", "Whenever you play a Brew, ALL enemies gain this much Hexed.",
            N<CardPlayedTriggeredEffectContext>.Apply(CombatantTargetSelectors.AllEnemiesOfSource, WitchKeywords.Hexed,
                N<CardPlayedTriggeredEffectContext>.Stacks(N<CardPlayedTriggeredEffectContext>.Self, BottleTree))),
        OnBrew(WitchBottle, "Witch Bottle", "Whenever you play a Brew, gain this much Block.",
            N<CardPlayedTriggeredEffectContext>.Block(N<CardPlayedTriggeredEffectContext>.Self,
                N<CardPlayedTriggeredEffectContext>.Stacks(N<CardPlayedTriggeredEffectContext>.Self, WitchBottle))),
        Rite(Ironwood, "Ironwood", "Whenever the pot boils, gain this much Block."),
        Rite(UnderTheHedge, "Under the Hedge", "Whenever the pot boils, gain this much Ward Wax."),
        Rite(SlowAndSteady, "Slow and Steady", "Whenever a card goes into the pot, gain this much Block."),
        Retaliation(BlackthornWinter, "Blackthorn Winter",
            "Whenever you're attacked, the attacker takes 3 and gains 2 Hexed.", thisTurnOnly: false, hexedToo: 2, damage: 3),
        Retaliation(BlackthornWinterPlus, "Blackthorn Winter+",
            "Whenever you're attacked, the attacker takes 4 and gains 3 Hexed.", thisTurnOnly: false, hexedToo: 3, damage: 4),
        WatchedPotRite(),
        Rite(IllWishing, "Ill-Wishing", "At the start of your turn, ALL enemies gain this much Hexed.",
            [On(TriggerEvent.TurnStarted, N<TurnStartedTriggeredEffectContext>.Apply(
                CombatantTargetSelectors.AllEnemiesOfSource, WitchKeywords.Hexed,
                N<TurnStartedTriggeredEffectContext>.Stacks(N<TurnStartedTriggeredEffectContext>.Self, IllWishing)))]),
        Rite(HexInTheRafters, "Hex in the Rafters", "Whenever a Hex bursts, every other enemy gains this much Hexed."),
        KeepBoiling(KeepThePotBoiling, "Keep the Pot Boiling",
            "Each turn, put the top card of your draw pile into the pot, once for each stack.", draw: false),
        KeepBoiling(KeepThePotBoilingPlus, "Keep the Pot Boiling+",
            "Each turn, put the top card of your draw pile into the pot and draw 1, once for each stack.", draw: true),
        Rite(NeverWashThePot, "Never Wash the Pot", "After each boil, one ingredient of your choice stays in the pot."),
        Rite(NeverWashThePotPlus, "Never Wash the Pot+",
            "After each boil, one ingredient of your choice stays in the pot. Draw 1 when it does."),
        Bees(TellTheBees, "Tell the Bees", "Whenever an enemy dies, Mend 3 and draw 1 for each stack.", mend: 3, draw: 1),
        Bees(TellTheBeesPlus, "Tell the Bees+", "Whenever an enemy dies, Mend 5 and draw 2 for each stack.", mend: 5, draw: 2),
        HorseshoeRite(),
        // A Rite played twice works twice (audit 2026-12-03): Finders Keepers, Keep the Pot Boiling and Tell the Bees
        // count their stacks like the rest.
        OnJinx(FindersKeepers, "Finders Keepers", "Whenever an enemy becomes Jinxed, Pluck from it, once for each stack.",
            PerStack<StatusAppliedTriggeredEffectContext>(FindersKeepers,
                WitchPot.Pluck<StatusAppliedTriggeredEffectContext>(WitchCards.Fortune, WitchKeywords.WitchSet))),
        OnJinx(FindersKeepersPlus, "Finders Keepers+", "Whenever an enemy becomes Jinxed, Pluck from it and draw 1, once for each stack.",
            PerStack<StatusAppliedTriggeredEffectContext>(FindersKeepersPlus, N<StatusAppliedTriggeredEffectContext>.Seq(
                WitchPot.Pluck<StatusAppliedTriggeredEffectContext>(WitchCards.Fortune, WitchKeywords.WitchSet),
                N<StatusAppliedTriggeredEffectContext>.Each(WitchKeywords.WitchSet,
                    N<StatusAppliedTriggeredEffectContext>.Draw(N<StatusAppliedTriggeredEffectContext>.It, 1))))),
        OnJinx(FortuneFavours, "Fortune Favours the Bold", "Jinxed enemies take double damage from you.",
            N<StatusAppliedTriggeredEffectContext>.Apply(N<StatusAppliedTriggeredEffectContext>.Event, WitchKeywords.Unlucky, 1)),
    ];

    // ── builders ──────────────────────────────────────────────────────────────────────────────────────────

    private static StatusData Mark(string id, string name, StatusPolarity polarity, string description,
        IReadOnlyList<StatusTriggerData>? triggers = null, IReadOnlyList<string>? tags = null) =>
        Status(id, name, polarity, description, triggers: triggers, tags: tags);

    private static StatusData Rite(string id, string name, string description, IReadOnlyList<StatusTriggerData>? triggers = null) =>
        Status(id, name, StatusPolarity.Neutral, description, triggers: triggers);

    // Dying, it hands its Hexed on: to one random enemy, or to every enemy left. Each heir reads the dead at once.
    private static StatusData DyingCurse(string id, string name, string description, bool spreadToAll)
    {
        var dead = CombatantTargetSelectors.SourceIncludingDowned;
        var gift = N<CombatantDownedTriggeredEffectContext>.Apply(N<CombatantDownedTriggeredEffectContext>.It, WitchKeywords.Hexed,
            N<CombatantDownedTriggeredEffectContext>.Stacks(dead, WitchKeywords.Hexed));
        IEffectNode<CombatantDownedTriggeredEffectContext> body = spreadToAll
            ? N<CombatantDownedTriggeredEffectContext>.Each(WitchKeywords.OtherEnemies(dead), gift)
            : new RandomTargetSelectionNode<CombatantDownedTriggeredEffectContext>(WitchKeywords.OtherEnemies(dead),
                N<CombatantDownedTriggeredEffectContext>.C(1), gift);
        return Mark(id, name, StatusPolarity.Debuff, description, [On(TriggerEvent.Downed, body)]);
    }

    // When the round closes — the first moment after the enemy turn — off the round's tally of what got through.
    private static StatusData SnailShellMark()
    {
        var wearer = CombatantTargetSelectors.IterationTarget;
        return Mark(SnailShell, "Snail Shell", StatusPolarity.Buff,
            "If nothing gets through this enemy turn, gain this much Ward Wax.",
            [On(TriggerEvent.RoundEnded, N<RoundEndedTriggeredEffectContext>.Each(
                CombatantTargetSelectors.WithStatus(CombatantTargetSelectors.AllCombatants, new StatusDefinitionId(SnailShell)),
                N<RoundEndedTriggeredEffectContext>.Seq(
                    N<RoundEndedTriggeredEffectContext>.If(
                        N<RoundEndedTriggeredEffectContext>.Is(
                            N<RoundEndedTriggeredEffectContext>.Counter(wearer, Cards.Keywords.StruckThisRoundCounter.value), 0),
                        N<RoundEndedTriggeredEffectContext>.Apply(wearer, Cards.Keywords.WardWax,
                            N<RoundEndedTriggeredEffectContext>.Stacks(wearer, SnailShell))),
                    N<RoundEndedTriggeredEffectContext>.Remove(wearer, SnailShell))), StatusTriggerScope.Anywhere)]);
    }

    // The first enemy action that strikes her this turn is answered; her next turn clears what is left.
    private static StatusData ThornHedgeMark()
    {
        var wearer = CombatantTargetSelectors.IterationTarget;
        var answer = N<ActionResolvedTriggeredEffectContext>.If(
            N<ActionResolvedTriggeredEffectContext>.And(
                new ActionDealtDamageExpression<ActionResolvedTriggeredEffectContext>(),
                N<ActionResolvedTriggeredEffectContext>.Not(
                    N<ActionResolvedTriggeredEffectContext>.Wears(N<ActionResolvedTriggeredEffectContext>.Self, WitchKeywords.Cauldron))),
            N<ActionResolvedTriggeredEffectContext>.Each(
                CombatantTargetSelectors.WithStatus(CombatantTargetSelectors.AllCombatants, new StatusDefinitionId(ThornHedge)),
                N<ActionResolvedTriggeredEffectContext>.Seq(
                    N<ActionResolvedTriggeredEffectContext>.Hit(N<ActionResolvedTriggeredEffectContext>.Self,
                        N<ActionResolvedTriggeredEffectContext>.Stacks(wearer, ThornHedge)),
                    N<ActionResolvedTriggeredEffectContext>.Remove(wearer, ThornHedge))));
        return Mark(ThornHedge, "Thorn Hedge", StatusPolarity.Buff,
            "The first enemy to attack you this turn takes this much damage.",
            [
                On(TriggerEvent.ActionResolved, answer, StatusTriggerScope.Anywhere),
                On(TriggerEvent.TurnStarted, N<TurnStartedTriggeredEffectContext>.Remove(N<TurnStartedTriggeredEffectContext>.Self, ThornHedge)),
            ]);
    }

    // Every enemy action that strikes her is answered: damage (this turn's stacks, or a fixed number) and Hexed.
    private static StatusData Retaliation(string id, string name, string description, bool thisTurnOnly, int hexedToo, int damage = 0)
    {
        var actor = N<ActionResolvedTriggeredEffectContext>.Self;
        var wearer = CombatantTargetSelectors.IterationTarget;
        ICombatExpression<ActionResolvedTriggeredEffectContext, int> amount = damage > 0
            ? N<ActionResolvedTriggeredEffectContext>.Times(N<ActionResolvedTriggeredEffectContext>.Stacks(wearer, id), damage)
            : N<ActionResolvedTriggeredEffectContext>.Stacks(wearer, id);
        var answer = N<ActionResolvedTriggeredEffectContext>.If(
            N<ActionResolvedTriggeredEffectContext>.And(
                new ActionDealtDamageExpression<ActionResolvedTriggeredEffectContext>(),
                N<ActionResolvedTriggeredEffectContext>.Not(N<ActionResolvedTriggeredEffectContext>.Wears(actor, WitchKeywords.Cauldron))),
            N<ActionResolvedTriggeredEffectContext>.Each(
                CombatantTargetSelectors.WithStatus(CombatantTargetSelectors.AllCombatants, new StatusDefinitionId(id)),
                N<ActionResolvedTriggeredEffectContext>.Seq(
                    N<ActionResolvedTriggeredEffectContext>.Hit(actor, amount),
                    hexedToo > 0
                        ? N<ActionResolvedTriggeredEffectContext>.Apply(actor, WitchKeywords.Hexed,
                            N<ActionResolvedTriggeredEffectContext>.Times(N<ActionResolvedTriggeredEffectContext>.Stacks(wearer, id), hexedToo))
                        : N<ActionResolvedTriggeredEffectContext>.Nothing)));
        return Status(id, name, thisTurnOnly ? StatusPolarity.Buff : StatusPolarity.Neutral, description,
            triggers:
            [
                On(TriggerEvent.ActionResolved, answer, StatusTriggerScope.Anywhere),
                .. thisTurnOnly
                    ? [On(TriggerEvent.TurnStarted, N<TurnStartedTriggeredEffectContext>.Remove(N<TurnStartedTriggeredEffectContext>.Self, id))]
                    : Array.Empty<StatusTriggerData>(),
            ]);
    }

    // After the enemy turn, up to this much of her unused Block becomes Ward Wax.
    private static StatusData WinterBarkMark()
    {
        var wearer = CombatantTargetSelectors.IterationTarget;
        return Mark(WinterBark, "Hard Nut to Crack", StatusPolarity.Buff,
            "After the enemy turn, up to this much of your unused Block becomes Ward Wax.",
            [On(TriggerEvent.RoundEnded, N<RoundEndedTriggeredEffectContext>.Each(
                CombatantTargetSelectors.WithStatus(CombatantTargetSelectors.AllCombatants, new StatusDefinitionId(WinterBark)),
                N<RoundEndedTriggeredEffectContext>.Seq(
                    N<RoundEndedTriggeredEffectContext>.Apply(wearer, Cards.Keywords.WardWax,
                        N<RoundEndedTriggeredEffectContext>.Min(N<RoundEndedTriggeredEffectContext>.Stacks(wearer, WinterBark),
                            N<RoundEndedTriggeredEffectContext>.BlockOf(wearer))),
                    N<RoundEndedTriggeredEffectContext>.Remove(wearer, WinterBark))), StatusTriggerScope.Anywhere)]);
    }

    // Wolf at the Door costs 1 less for each turn it has waited in her hand (at most 2); played, the waiting ends.
    private static StatusData WolfWaitsStatus() =>
        Status(WolfWaits, "Wolf at the Door", StatusPolarity.Buff, "Wolf at the Door costs 1 less for each stack.",
            passives:
            [
                new PassiveModifierData(PassiveModifierPipeline.CardCost, PassiveModifierOperation.AddPerStack, -1,
                    RestrictDamageKind: null, RestrictSourceCardTag: WolfTag),
            ]);

    // Her habits, worn every fight with the cauldron: a wolf still in her hand at her turn's end has waited.
    private static StatusData HabitsStatus()
    {
        var self = N<TurnEndedTriggeredEffectContext>.Self;
        return Status(Habits, "Hedge Habits", StatusPolarity.Neutral, "What waits in her hand grows.",
            triggers:
            [
                On(TriggerEvent.TurnEnded, N<TurnEndedTriggeredEffectContext>.If(
                    N<TurnEndedTriggeredEffectContext>.And(
                        N<TurnEndedTriggeredEffectContext>.Above(
                            new CombatantZoneCardCountExpression<TurnEndedTriggeredEffectContext>(self, CardZone.Hand, new TagId(WolfTag)),
                            N<TurnEndedTriggeredEffectContext>.C(0)),
                        N<TurnEndedTriggeredEffectContext>.Cmp(N<TurnEndedTriggeredEffectContext>.Stacks(self, WolfWaits),
                            ComparisonOperator.Less, N<TurnEndedTriggeredEffectContext>.C(2))),
                    N<TurnEndedTriggeredEffectContext>.Apply(self, WolfWaits, 1))),
            ]);
    }

    // Tortoise Soup: applied with two stacks, one goes at each of her turn ends — so the turn start between keeps Block.
    private static StatusData KeepBlockStatus()
    {
        var self = N<TurnEndedTriggeredEffectContext>.Self;
        return Status(KeepBlock, "Tortoise Soup", StatusPolarity.Buff, "Your Block doesn't fade next turn.",
            triggers:
            [
                On(TriggerEvent.TurnEnded, N<TurnEndedTriggeredEffectContext>.If(
                    N<TurnEndedTriggeredEffectContext>.AtLeast(N<TurnEndedTriggeredEffectContext>.Stacks(self, KeepBlock), 2),
                    N<TurnEndedTriggeredEffectContext>.Adjust(self, KeepBlock, N<TurnEndedTriggeredEffectContext>.C(-1)),
                    N<TurnEndedTriggeredEffectContext>.Remove(self, KeepBlock))),
            ],
            tags: [StandardCombatIds.RetainBlockTag.value]);
    }

    private static StatusData EnergyNextTurnStatus()
    {
        var self = N<TurnStartedTriggeredEffectContext>.Self;
        return Status(EnergyNextTurn, "It Never Boils", StatusPolarity.Buff, "At the start of your next turn, gain this much Energy.",
            triggers:
            [
                On(TriggerEvent.TurnStarted, N<TurnStartedTriggeredEffectContext>.Seq(
                    HeldEnergy.Hold(N<TurnStartedTriggeredEffectContext>.Stacks(self, EnergyNextTurn)),
                    N<TurnStartedTriggeredEffectContext>.Remove(self, EnergyNextTurn))),
            ]);
    }

    // Hair of the Dog: the next Brew she plays this turn is played again, on the same target.
    private static StatusData HairOfTheDogStatus()
    {
        var self = N<CardPlayedTriggeredEffectContext>.Self;
        return Status(HairOfTheDog, "Hair of the Dog", StatusPolarity.Buff, "The next Brew you play this turn is played twice.",
            triggers:
            [
                On(TriggerEvent.CardPlayed, N<CardPlayedTriggeredEffectContext>.If(
                    N<CardPlayedTriggeredEffectContext>.CardTagged(WitchBrews.BrewTag),
                    N<CardPlayedTriggeredEffectContext>.Seq(
                        N<CardPlayedTriggeredEffectContext>.Adjust(self, HairOfTheDog, N<CardPlayedTriggeredEffectContext>.C(-1)),
                        new ReplayCardProgramNode<CardPlayedTriggeredEffectContext>(
                            new TriggerEventCardInstanceExpression<CardPlayedTriggeredEffectContext>(), CombatantTargetSelectors.EventTarget)))),
                On(TriggerEvent.TurnEnded, N<TurnEndedTriggeredEffectContext>.Remove(N<TurnEndedTriggeredEffectContext>.Self, HairOfTheDog)),
            ]);
    }

    // Whenever she applies Hexed to an enemy, another enemy at random gains this much — but not from its own spread.
    private static StatusData NailRite()
    {
        IEffectNode<T> Spread<T>() where T : class
        {
            var self = WitchKeywords.TheWitch;
            return N<T>.If(
                N<T>.And(N<T>.And(N<T>.StatusIs(WitchKeywords.Hexed), N<T>.Is(N<T>.Counter(self, NailSpreading), 0)),
                    N<T>.Not(N<T>.Wears(N<T>.Event, WitchKeywords.Cauldron))),
                N<T>.Seq(
                    N<T>.Set(self, NailSpreading, 1),
                    new RandomTargetSelectionNode<T>(WitchKeywords.OtherEnemies(N<T>.Event), N<T>.C(1),
                        N<T>.Apply(N<T>.It, WitchKeywords.Hexed, N<T>.Stacks(self, NailInTheDoorpost))),
                    N<T>.Set(self, NailSpreading, 0)));
        }

        return Rite(NailInTheDoorpost, "Nail in the Doorpost",
            "Whenever you apply Hexed, a random other enemy gains this much Hexed.",
            [
                On(TriggerEvent.StatusApplied, Spread<StatusAppliedTriggeredEffectContext>(), StatusTriggerScope.Anywhere),
                On(TriggerEvent.StatusMerged, Spread<StatusMergedTriggeredEffectContext>(), StatusTriggerScope.Anywhere),
            ]);
    }

    private static StatusData OnBrew(string id, string name, string description, IEffectNode<CardPlayedTriggeredEffectContext> answer) =>
        Rite(id, name, description,
            [On(TriggerEvent.CardPlayed, N<CardPlayedTriggeredEffectContext>.If(
                N<CardPlayedTriggeredEffectContext>.CardTagged(WitchBrews.BrewTag), answer))]);

    // A Watched Pot: at the end of her turn, a pot holding two cards keeps her Block over the next turn start.
    private static StatusData WatchedPotRite()
    {
        var self = N<TurnEndedTriggeredEffectContext>.Self;
        return Rite(AWatchedPot, "A Watched Pot", "If the pot holds two cards at turn end, your Block doesn't fade.",
            [On(TriggerEvent.TurnEnded, N<TurnEndedTriggeredEffectContext>.If(
                N<TurnEndedTriggeredEffectContext>.Is(WitchPot.PlacesTaken<TurnEndedTriggeredEffectContext>(), 2),
                N<TurnEndedTriggeredEffectContext>.If(N<TurnEndedTriggeredEffectContext>.Not(N<TurnEndedTriggeredEffectContext>.Wears(self, WatchedPotHold)),
                    N<TurnEndedTriggeredEffectContext>.Apply(self, WatchedPotHold, 1)),
                N<TurnEndedTriggeredEffectContext>.Remove(self, WatchedPotHold)))]);
    }

    private static StatusData KeepBoiling(string id, string name, string description, bool draw)
    {
        var self = N<TurnStartedTriggeredEffectContext>.Self;
        var move = new MoveCardToZoneNode<TurnStartedTriggeredEffectContext>(self,
            new CardInOwnerZoneExpression<TurnStartedTriggeredEffectContext>(self, CardZone.DrawPile), CardZone.SetAsidePile);
        return Rite(id, name, description,
            [On(TriggerEvent.TurnStarted, PerStack<TurnStartedTriggeredEffectContext>(id, draw
                ? N<TurnStartedTriggeredEffectContext>.Seq(move, N<TurnStartedTriggeredEffectContext>.Draw(self, 1))
                : move))]);
    }

    // Whenever an enemy dies, she is a little mended and draws.
    private static StatusData Bees(string id, string name, string description, int mend, int draw)
    {
        var wearer = CombatantTargetSelectors.IterationTarget;
        return Rite(id, name, description,
            [On(TriggerEvent.Downed, N<CombatantDownedTriggeredEffectContext>.If(
                N<CombatantDownedTriggeredEffectContext>.Not(N<CombatantDownedTriggeredEffectContext>.Wears(
                    CombatantTargetSelectors.SourceIncludingDowned, WitchKeywords.Cauldron)),
                N<CombatantDownedTriggeredEffectContext>.Each(
                    CombatantTargetSelectors.WithStatus(CombatantTargetSelectors.AllCombatants, new StatusDefinitionId(id)),
                    N<CombatantDownedTriggeredEffectContext>.Seq(
                        WitchPot.Mend(wearer, N<CombatantDownedTriggeredEffectContext>.Times(
                            N<CombatantDownedTriggeredEffectContext>.Stacks(wearer, id), mend)),
                        new DrawCardsNode<CombatantDownedTriggeredEffectContext>(wearer, N<CombatantDownedTriggeredEffectContext>.Times(
                            N<CombatantDownedTriggeredEffectContext>.Stacks(wearer, id), draw))))), StatusTriggerScope.Anywhere)]);
    }

    // The first enemy action each turn that strikes her: the attacker gains this much Misfortune.
    private static StatusData HorseshoeRite()
    {
        var actor = N<ActionResolvedTriggeredEffectContext>.Self;
        var wearer = CombatantTargetSelectors.IterationTarget;
        return Rite(HorseshoeOverTheDoor, "Horseshoe over the Door",
            "The first time each turn you're attacked, the attacker gains this much Misfortune.",
            [On(TriggerEvent.ActionResolved, N<ActionResolvedTriggeredEffectContext>.If(
                N<ActionResolvedTriggeredEffectContext>.And(
                    new ActionDealtDamageExpression<ActionResolvedTriggeredEffectContext>(),
                    N<ActionResolvedTriggeredEffectContext>.Not(N<ActionResolvedTriggeredEffectContext>.Wears(actor, WitchKeywords.Cauldron))),
                N<ActionResolvedTriggeredEffectContext>.Each(
                    CombatantTargetSelectors.WithStatus(CombatantTargetSelectors.AllCombatants, new StatusDefinitionId(HorseshoeOverTheDoor)),
                    N<ActionResolvedTriggeredEffectContext>.If(N<ActionResolvedTriggeredEffectContext>.Fresh(wearer, HorseshoeLatch),
                        N<ActionResolvedTriggeredEffectContext>.Apply(actor, WitchKeywords.Misfortune,
                            N<ActionResolvedTriggeredEffectContext>.Stacks(wearer, HorseshoeOverTheDoor))))),
                StatusTriggerScope.Anywhere)]);
    }

    // Whenever an enemy becomes Jinxed (the status arrives fresh): the answer, with Event = that enemy.
    // The effect once for each stack of the rite on the Witch.
    private static IEffectNode<T> PerStack<T>(string rite, IEffectNode<T> once) where T : class =>
        new RepeatEffectNode<T>(N<T>.Stacks(WitchKeywords.TheWitch, rite), once);

    private static StatusData OnJinx(string id, string name, string description, IEffectNode<StatusAppliedTriggeredEffectContext> answer) =>
        Rite(id, name, description,
            [On(TriggerEvent.StatusApplied, N<StatusAppliedTriggeredEffectContext>.If(
                N<StatusAppliedTriggeredEffectContext>.StatusIs(WitchKeywords.Jinxed), answer), StatusTriggerScope.Anywhere)]);
}
