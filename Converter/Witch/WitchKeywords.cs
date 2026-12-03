using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Authoring;
using BnbContent.Converter.Lieutenant;
using static BnbContent.Converter.Lieutenant.Statuses;

namespace BnbContent.Converter.Witch;

// The Hedge Witch's keywords (hedge_witch_master.md v2 §2, §4–§7): Hexed and its burst, Misfortune and its roll,
// Jinxed, Ripe — and the cauldron, the hidden rule she wears every fight, which hears every card that lands in
// the pot and boils it when it is full (WitchPot). Numbers are BALANCE DRAFTS.
//
// A burst and a roll are asked for by a MARK: the boil, a card or a Brew puts hex_burst / luck_roll on an enemy,
// and that enemy's own Hexed / Misfortune hears the mark arrive and does the work — one burst and one roll in the
// whole game, with every card's and relic's answer in one place. A mark goes only on an enemy that carries the
// status meant to hear it; nothing else would ever take it off again.
public static class WitchKeywords
{
    public const string Hexed = "hexed";
    public const string Misfortune = "misfortune";
    public const string Jinxed = "jinxed";
    public const string Ripe = "ripe";
    public const string Unlucky = "unlucky";                // Fortune Favours the Bold: double damage while Jinxed
    public const string HexBurst = "hex_burst";             // the mark that bursts a Hex
    public const string LuckRoll = "luck_roll";             // the mark that rolls a Misfortune
    public const string LuckRollTwice = "luck_roll_twice";  // … twice, either may land (Black Cat's Collar)
    public const string Cauldron = "hedge_witch_cauldron";  // her standing rule, worn every fight
    public const string FreeIngredient = "free_ingredient"; // "the first ingredient each turn costs nothing"
    public const string KettleOn = "kettle_on";             // Put the Kettle On / For What Ails You: the next ones too

    public const string CombatStartHp = "combat_start_hp";
    public const string BoilsThisTurn = "boils_this_turn";
    private const string Landed = "luck_landed";
    private const string RowanLatch = "rowan_pin_turn";

    // §5: written in %, 1 stack = 1 %, at most 60 % — BALANCE DRAFT.
    public const int MisfortuneCap = 60;

    public static IReadOnlyList<StatusData> All() =>
    [
        HexedStatus(), MisfortuneStatus(), JinxedStatus(), RipeStatus(), UnluckyStatus(),
        Marker(HexBurst, "Hex Burst"), Marker(LuckRoll, "Luck Roll"), Marker(LuckRollTwice, "Luck Roll"),
        CauldronStatus(), FreeIngredientStatus(), KettleStatus(),
        .. Terms.Select(t => Status(t.Id, t.Name, StatusPolarity.Neutral, t.Text)),
    ];

    // ── the Witch and the enemies, read from anywhere ─────────────────────────────────────────────────────

    // The one who carries the cauldron.
    public static ICombatantTargetSelector WitchSet =>
        CombatantTargetSelectors.WithStatus(CombatantTargetSelectors.AllCombatants, new StatusDefinitionId(Cauldron));

    public static ICombatantTargetSelector TheWitch => CombatantTargetSelectors.FirstTarget(WitchSet);

    // Every living enemy of hers but this one.
    public static ICombatantTargetSelector OtherEnemies(ICombatantTargetSelector one) =>
        CombatantTargetSelectors.Except(CombatantTargetSelectors.Except(CombatantTargetSelectors.AllAliveCombatants, WitchSet), one);

    public static ICombatantTargetSelector EnemiesWith(string status) =>
        CombatantTargetSelectors.AllEnemiesOfSourceWithStatus(new StatusDefinitionId(status));

    // ── Hexed (§4) ────────────────────────────────────────────────────────────────────────────────────────

    private static StatusData HexedStatus() =>
        Status(Hexed, "Hexed", StatusPolarity.Debuff,
            "When your pot boils, this enemy's Hex bursts: it loses HP equal to its Hexed. Never fades.",
            triggers:
            [
                On(TriggerEvent.StatusApplied, BurstOnMark<StatusAppliedTriggeredEffectContext>()),
                On(TriggerEvent.StatusMerged, BurstOnMark<StatusMergedTriggeredEffectContext>()),
            ]);

    private static IEffectNode<T> BurstOnMark<T>() where T : class =>
        N<T>.If(N<T>.StatusIs(HexBurst),
            N<T>.Seq(
                new RepeatEffectNode<T>(N<T>.Stacks(N<T>.Event, HexBurst), Burst<T>()),
                N<T>.Remove(N<T>.Event, HexBurst)));

    // One burst of the bearer's Hex, and what answers it. Thrice Named makes the next one happen twice.
    private static IEffectNode<T> Burst<T>() where T : class =>
        N<T>.Seq(
            BurstOnce<T>(),
            N<T>.If(N<T>.Wears(N<T>.Event, WitchRules.ThriceNamed),
                N<T>.Seq(N<T>.Remove(N<T>.Event, WitchRules.ThriceNamed), BurstOnce<T>())));

    private static IEffectNode<T> BurstOnce<T>() where T : class =>
        N<T>.Seq(
            new DealDamageNode<T>(N<T>.Event, N<T>.Stacks(N<T>.Event, Hexed), ignoresBlock: true, kind: DamageKind.DamageOverTime),
            N<T>.If(N<T>.Wears(TheWitch, WitchRelics.ThreeKnotCord), N<T>.Apply(N<T>.Event, Hexed, 1)),
            N<T>.If(N<T>.Wears(TheWitch, WitchRules.HexInTheRafters),
                N<T>.Each(OtherEnemies(N<T>.Event),
                    N<T>.Apply(N<T>.It, Hexed, N<T>.Stacks(TheWitch, WitchRules.HexInTheRafters)))));

    // ── Misfortune and Jinxed (§5) ────────────────────────────────────────────────────────────────────────

    private static StatusData MisfortuneStatus() =>
        Status(Misfortune, "Misfortune", StatusPolarity.Debuff,
            $"When your pot boils, roll: this many % (at most {MisfortuneCap}%) that this enemy is Jinxed. On a hit the " +
            "Misfortune is gone; on a miss it stays.",
            triggers:
            [
                On(TriggerEvent.StatusApplied, RollOnMark<StatusAppliedTriggeredEffectContext>(LuckRoll, 1)),
                On(TriggerEvent.StatusMerged, RollOnMark<StatusMergedTriggeredEffectContext>(LuckRoll, 1)),
                On(TriggerEvent.StatusApplied, RollOnMark<StatusAppliedTriggeredEffectContext>(LuckRollTwice, 2)),
                On(TriggerEvent.StatusMerged, RollOnMark<StatusMergedTriggeredEffectContext>(LuckRollTwice, 2)),
            ]);

    // Kept shallow on purpose: the game document is JSON, and its reader stops at 64 levels.
    private static IEffectNode<T> RollOnMark<T>(string mark, int tries) where T : class =>
        N<T>.If(N<T>.StatusIs(mark),
            N<T>.Seq(
                new RepeatEffectNode<T>(N<T>.Stacks(N<T>.Event, mark), Roll<T>(tries)),
                N<T>.Remove(N<T>.Event, mark)));

    // One roll: `tries` throws, any of which may land; Third Time Lucky adds two more.
    private static IEffectNode<T> Roll<T>(int tries) where T : class
    {
        var self = N<T>.Event;
        IEffectNode<T> Throw() =>
            N<T>.If(N<T>.Cmp(new RandomBelowExpression<T>(100), ComparisonOperator.Less,
                    N<T>.Min(N<T>.Stacks(self, Misfortune), N<T>.C(MisfortuneCap))),
                N<T>.Set(self, Landed, 1));

        return N<T>.If(N<T>.Above(N<T>.Stacks(self, Misfortune), N<T>.C(0)),
            N<T>.Seq(
            [
                N<T>.Set(self, Landed, 0),
                .. Enumerable.Range(0, tries).Select(_ => Throw()),
                N<T>.If(N<T>.Wears(self, WitchRules.ThirdTimeLucky),
                    N<T>.Seq(Throw(), Throw(), N<T>.Remove(self, WitchRules.ThirdTimeLucky))),
                N<T>.If(N<T>.Is(N<T>.Counter(self, Landed), 1), RollLanded<T>(), RollMissed<T>()),
            ]));
    }

    // A hit: Jinxed (Finders Keepers and Fortune Favours the Bold hear it arrive), and the Misfortune is spent.
    private static IEffectNode<T> RollLanded<T>() where T : class =>
        N<T>.Seq(
            N<T>.Apply(N<T>.Event, Jinxed, 1),
            N<T>.If(N<T>.Not(N<T>.Wears(N<T>.Event, WitchRules.SevenYears)), N<T>.Remove(N<T>.Event, Misfortune)));

    private static IEffectNode<T> RollMissed<T>() where T : class =>
        N<T>.Seq(
            N<T>.If(N<T>.Wears(TheWitch, WitchRelics.FoundButton), N<T>.Each(WitchSet, N<T>.Block(N<T>.It, 4))),
            N<T>.If(N<T>.Wears(N<T>.Event, WitchRules.BadPenny),
                N<T>.Apply(N<T>.Event, Misfortune, N<T>.Stacks(N<T>.Event, WitchRules.BadPenny))));

    // Its next action fails: the engine's mark, put on as the action is announced.
    private static StatusData JinxedStatus() =>
        Status(Jinxed, "Jinxed", StatusPolarity.Debuff, "This enemy's next action fails.",
            triggers:
            [
                On(TriggerEvent.ActionStarting, N<ActionStartingTriggeredEffectContext>.Seq(
                    N<ActionStartingTriggeredEffectContext>.Apply(N<ActionStartingTriggeredEffectContext>.Self,
                        StandardCombatIds.ActionFailsStatus.value, 1),
                    N<ActionStartingTriggeredEffectContext>.Remove(N<ActionStartingTriggeredEffectContext>.Self, Jinxed),
                    N<ActionStartingTriggeredEffectContext>.Remove(N<ActionStartingTriggeredEffectContext>.Self, Unlucky))),
            ],
            tags: [StandardCombatIds.DebuffTag.value]);

    private static StatusData UnluckyStatus() =>
        Status(Unlucky, "Unlucky", StatusPolarity.Debuff, "Takes double damage while Jinxed.",
            passives: [new PassiveModifierData(PassiveModifierPipeline.DamageReceived, PassiveModifierOperation.ScalePercent, 200)]);

    // ── Ripe (§6) ─────────────────────────────────────────────────────────────────────────────────────────

    // A hit is damage from one of her cards — a Deed or a Brew; a Hex burst is no hit.
    private static StatusData RipeStatus()
    {
        var self = N<DamageReceivedTriggeredEffectContext>.Event;
        return Status(Ripe, "Ripe", StatusPolarity.Debuff,
            "Each of your next hits on this enemy, up to its Ripe, Plucks a Fang Morsel into your pot.",
            triggers:
            [
                On(TriggerEvent.DamageTaken, N<DamageReceivedTriggeredEffectContext>.If(
                    N<DamageReceivedTriggeredEffectContext>.And(
                        N<DamageReceivedTriggeredEffectContext>.Above(
                            N<DamageReceivedTriggeredEffectContext>.Stacks(self, Ripe),
                            N<DamageReceivedTriggeredEffectContext>.C(0)),
                        N<DamageReceivedTriggeredEffectContext>.Or(
                            N<DamageReceivedTriggeredEffectContext>.CardTagged(Cards.CardAuthoring.DeedTag),
                            N<DamageReceivedTriggeredEffectContext>.CardTagged(WitchBrews.BrewTag))),
                    N<DamageReceivedTriggeredEffectContext>.Seq(
                        N<DamageReceivedTriggeredEffectContext>.Adjust(self, Ripe, N<DamageReceivedTriggeredEffectContext>.C(-1)),
                        WitchPot.Pluck<DamageReceivedTriggeredEffectContext>(WitchCards.Fang, WitchSet)))),
            ]);
    }

    // ── the cauldron: her standing rule (§2) ──────────────────────────────────────────────────────────────

    private static StatusData CauldronStatus()
    {
        var self = N<TurnStartedTriggeredEffectContext>.Self;
        var turnStart = N<TurnStartedTriggeredEffectContext>.Seq(
            N<TurnStartedTriggeredEffectContext>.If(
                N<TurnStartedTriggeredEffectContext>.Is(N<TurnStartedTriggeredEffectContext>.Counter(self, CombatStartHp), 0),
                N<TurnStartedTriggeredEffectContext>.Set(self, CombatStartHp,
                    new CombatantCurrentHealthExpression<TurnStartedTriggeredEffectContext>(self))),
            N<TurnStartedTriggeredEffectContext>.Set(self, BoilsThisTurn, 0),
            N<TurnStartedTriggeredEffectContext>.If(
                N<TurnStartedTriggeredEffectContext>.And(
                    N<TurnStartedTriggeredEffectContext>.Not(N<TurnStartedTriggeredEffectContext>.Wears(self, FreeIngredient)),
                    N<TurnStartedTriggeredEffectContext>.Not(N<TurnStartedTriggeredEffectContext>.Wears(self, WitchRelics.YesterdaysJar))),
                N<TurnStartedTriggeredEffectContext>.Apply(self, FreeIngredient, 1)));

        return Status(Cauldron, "The Cauldron", StatusPolarity.Neutral,
            "Instead of playing a card you may put it into the pot. When the pot is full it boils: you get a Brew, " +
            "every Hex bursts and every Misfortune rolls.",
            triggers:
            [
                On(TriggerEvent.TurnStarted, turnStart),
                On(TriggerEvent.CardMovedToZone, WitchPot.Entry<CardMovedToZoneTriggeredEffectContext>()),
                On(TriggerEvent.CardInstanceCreated, WitchPot.Entry<CardInstanceCreatedTriggeredEffectContext>()),
            ]);
    }

    // The first card into the pot each turn costs nothing. A STATUS rather than a once-a-turn claim, so asking what
    // an ingredient costs — which the screen does all the time — never spends it. Neutral: it is the pot's rule,
    // and as a buff it was eaten by whatever stops buffs.
    private static StatusData FreeIngredientStatus() =>
        Status(FreeIngredient, "Free Ingredient", StatusPolarity.Neutral,
            "The next card you put into the pot this turn costs no Energy.",
            passives: [IngredientDiscount]);

    private static StatusData KettleStatus() =>
        Status(KettleOn, "Kettle On", StatusPolarity.Neutral,
            "The next this-many cards you put into the pot this turn cost no Energy.",
            triggers: [On(TriggerEvent.TurnEnded, N<TurnEndedTriggeredEffectContext>.Remove(N<TurnEndedTriggeredEffectContext>.Self, KettleOn))],
            passives: [IngredientDiscount]);

    public static PassiveModifierData IngredientDiscount =>
        new(PassiveModifierPipeline.CardCost, PassiveModifierOperation.AddFlat, -1,
            RestrictDamageKind: null, RestrictSourceCardTag: WitchActions.IngredientActionTag);

    // A mark that lives only between its application and the status that hears it.
    private static StatusData Marker(string id, string name) =>
        Status(id, name, StatusPolarity.Neutral, "Being dealt with.");

    // Rowan Pin's latch lives here because the pot's entry reads it.
    public static string RowanPinLatch => RowanLatch;

    // ── the words her cards use (Godot's glossary reads every status's name and description) ──────────────

    public static readonly IReadOnlyList<(string Id, string Name, string Text)> Terms =
    [
        ("hw_term_pot", "pot",
            "Her cauldron. Put a card in instead of playing it (the first each turn is free, then 1 Energy). When it " +
            "holds three, it boils."),
        ("hw_term_boils", "boils",
            "The pot is full: you get a Brew, the ingredients go to your discard pile, every Hex bursts and every " +
            "Misfortune rolls."),
        ("hw_term_brew", "Brew",
            "A card the pot makes: 0 Energy, Retain, Exhaust. Each ingredient adds its family's gift; three of one " +
            "family make a Strong Brew."),
        ("hw_term_burst", "bursts",
            "A Hexed enemy loses HP equal to its Hexed, past Block."),
        ("hw_term_pluck", "Pluck",
            "Put a Morsel of the target into your pot: an ingredient of the card's family that vanishes once boiled."),
        ("hw_term_morsel", "Morsel",
            "A bit of an enemy in your pot. It counts as its family and vanishes once boiled."),
        ("hw_term_mend", "Mend",
            "Heal, but never above the HP you began this fight with."),
        ("hw_term_places", "places",
            "The pot has three. A card fills one."),
        ("hw_term_roll", "roll",
            "Its Misfortune is thrown: on a hit it is Jinxed and the Misfortune is gone; on a miss it stays."),
    ];
}
