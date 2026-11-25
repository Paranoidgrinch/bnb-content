using System.Text.Json;
using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Authoring;

namespace BnbContent.Converter.Relics;

// The in-combat rules the 38 Elite relics install, and the four grades of the mimic's tooth.
//
// An elite relic is written from what its elite DOES: the relic is the lesson of the fight rather than a
// prize attached to it. That is also why they are one clean trigger each — an elite fight is long enough
// already, and a relic that has to be tracked turn by turn is a second fight.
//
// ⚠ EVERYTHING here is a PROPERTY, ids and counters alike (the IV-21 lesson): a `static readonly` field
// declared below the status that names it is still null when that status is built, and nothing says so.
//
// ⚠ ENERGY IS NEVER GAINED, IT IS HELD (see HeldEnergy). A combatant's Energy pool is clamped to its own
// max and the refill happens before a turn's triggers run, so "gain 1 Energy" at a turn boundary lands on a
// full pool and does nothing at all, silently. Every point of Energy an elite relic promises is held.
public static class EliteRelicRules
{
    public static IReadOnlyList<StatusData> All() =>
    [
        // Act I
        CaseThatClimbed, ThriceStruckAppointment, ShutterKeyLateHour,
        ChairOfTheNinthHour, ContemptLedgerNail, GateChainCounterweight,
        // Act II
        CrackedBellLip, RollerPinOfTheStacks, StripOfCensoringInk, ConcordanceThread,
        DrawerWithinADrawer,
        // Act III
        PreApprovedAntlerTine, MendedThread, TollStoneWrongBank, CoinLeftInTheThroat, TheProperLine,
        ObsoleteBoundaryCord, ThornChosenFromThree,
        // Act IV
        TheErrantCord, SekhmetsClaw, BrokenGranarySeal, CutCorveeRope, OverseersLinenShears,
        RiddlesThirdAnswer, LampThiefsWick, DecanStarTableChip, ProcessionalStepStone,
        TheThirdEnding,
        // the mimic, one rule per grade
        FalseLidToothI, FalseLidToothII, FalseLidToothIII, FalseLidToothIV,
    ];

    // ⚠ AN ID HERE IS A GLOBAL NAME. Two of these (head_of_the_line, the_shorter_ferrule) first shipped as
    // the ids the Ant Queen and the Surveyor already had for their own bodies, and the registry refused the
    // second registration — which failed 37 tests across four acts with one message. Naming a relic after
    // the mechanic it is drawn from is exactly how that happens, so an elite relic is named after the OBJECT
    // in its brief and never after its elite's rule. `EliteRelicTests.No_elite_relic_takes_a_name_the_game_
    // already_uses` is the guard.
    private static ICombatantTargetSelector You => CombatantTargetSelectors.Source;
    // The one wearing the rule: what "you" means in a reaction to something that happened to somebody else.
    private static ICombatantTargetSelector Wearer(string ruleId) =>
        CombatantTargetSelectors.FirstTarget(
            CombatantTargetSelectors.WithStatus(CombatantTargetSelectors.AllAliveCombatants, new StatusDefinitionId(ruleId)));

    private static ICombatantTargetSelector Weakest => CombatantTargetSelectors.LowestHealthEnemyOfSource;

    // ══ ACT I ═════════════════════════════════════════════════════════════════════════════════════════════

    // The Appellate Staircase: a case file climbs three stone authorities, and every step you take out of
    // from under it takes one of its actions with it. The relic is the climb, kept.
    public static string ClimbedId => "case_that_climbed";
    private static CounterId ClimbedUsed => new("case_that_climbed_used");

    public static StatusData CaseThatClimbed => Rule(
        ClimbedId, "Docket Clip",
        "The first time an enemy falls each fight, the case moves up a step: 1 Energy and a card.",
        [
            // Anywhere, because the death being listened for is somebody else's. A relic on the player that
            // only heard the player being downed would fire once, at the end of a fight it had already lost.
            // ⚠ In a reaction to a fall the SOURCE is the one who fell: "You" (= Source) handed the Energy and the card
            // to the dead enemy (playtest 2026-11-19, found with the combat audit). Everything goes to the wearer,
            // and only an ENEMY's fall counts.
            Trigger(new EffectProgram<CombatantDownedTriggeredEffectContext>(
                new ConditionalEffectNode<CombatantDownedTriggeredEffectContext>(
                    new AndExpression<CombatantDownedTriggeredEffectContext>(
                        new NotExpression<CombatantDownedTriggeredEffectContext>(
                            new TargetHasStatusExpression<CombatantDownedTriggeredEffectContext>(
                                CombatantTargetSelectors.Source, new StatusDefinitionId(ClimbedId))),
                        new ComparisonExpression<CombatantDownedTriggeredEffectContext>(
                            new CombatantCounterExpression<CombatantDownedTriggeredEffectContext>(Wearer(ClimbedId), ClimbedUsed),
                            ComparisonOperator.Equal, new ConstantExpression<CombatantDownedTriggeredEffectContext>(0))),
                    new CausalSequenceEffectNode<CombatantDownedTriggeredEffectContext>(
                    [
                        new SetCombatantCounterNode<CombatantDownedTriggeredEffectContext>(
                            Wearer(ClimbedId), ClimbedUsed, new ConstantExpression<CombatantDownedTriggeredEffectContext>(1)),
                        new ApplyStatusNode<CombatantDownedTriggeredEffectContext>(
                            Wearer(ClimbedId), new StatusDefinitionId(HeldEnergy.Id),
                            new ConstantExpression<CombatantDownedTriggeredEffectContext>(1)),
                        new DrawCardsNode<CombatantDownedTriggeredEffectContext>(
                            Wearer(ClimbedId), new ConstantExpression<CombatantDownedTriggeredEffectContext>(1)),
                    ]))),
                nameof(TriggerEvent.Downed), StatusTriggerScope.Anywhere),
        ]);

    // Three appointments, and the third is the one that is kept.
    public static string ThriceStruckId => "thrice_struck_appointment";
    private static CounterId AppointmentTurn => new("thrice_struck_turn");

    public static StatusData ThriceStruckAppointment => Rule(
        ThriceStruckId, "Appointment Card",
        "Every third turn, one more card is drawn.",
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                EveryNth<CardsDrawnTriggeredEffectContext>(
                    AppointmentTurn, 3, Draw<CardsDrawnTriggeredEffectContext>(1))),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // The Monolith does not resist you. It closes. A turn spent closed is a turn it pays for.
    public static string ShutterKeyId => "shutter_key_late_hour";
    private static CounterId ShutterPlayed => new("shutter_key_played");
    private static CounterId ShutterOwed => new("shutter_key_owed");

    public static StatusData ShutterKeyLateHour => Rule(
        ShutterKeyId, "Shutter Key",
        "End a turn having played nothing and the shutter pays for it: 12 Block and 1 Energy at your next "
        + "hand.",
        [
            Trigger(new EffectProgram<CardPlayedTriggeredEffectContext>(
                Set<CardPlayedTriggeredEffectContext>(ShutterPlayed, 1)),
                nameof(TriggerEvent.CardPlayed)),
            Trigger(new EffectProgram<TurnEndedTriggeredEffectContext>(
                new ConditionalEffectNode<TurnEndedTriggeredEffectContext>(
                    new ComparisonExpression<TurnEndedTriggeredEffectContext>(
                        new CombatantCounterExpression<TurnEndedTriggeredEffectContext>(You, ShutterPlayed),
                        ComparisonOperator.Equal,
                        new ConstantExpression<TurnEndedTriggeredEffectContext>(0)),
                    Set<TurnEndedTriggeredEffectContext>(ShutterOwed, 1))),
                nameof(TriggerEvent.TurnEnded)),
            // Both halves are paid at the HAND, because Block expires at the start of its owner's turn — a
            // shutter that paid at turn end would have bought nothing by the time anything swung.
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                new CausalSequenceEffectNode<CardsDrawnTriggeredEffectContext>(
                [
                    new ConditionalEffectNode<CardsDrawnTriggeredEffectContext>(
                        new ComparisonExpression<CardsDrawnTriggeredEffectContext>(
                            new CombatantCounterExpression<CardsDrawnTriggeredEffectContext>(You, ShutterOwed),
                            ComparisonOperator.Greater,
                            new ConstantExpression<CardsDrawnTriggeredEffectContext>(0)),
                        new CausalSequenceEffectNode<CardsDrawnTriggeredEffectContext>(
                        [
                            Set<CardsDrawnTriggeredEffectContext>(ShutterOwed, 0),
                            new GainBlockNode<CardsDrawnTriggeredEffectContext>(
                                You, new ConstantExpression<CardsDrawnTriggeredEffectContext>(12)),
                            HeldEnergy.Hold<CardsDrawnTriggeredEffectContext>(1),
                        ])),
                    Set<CardsDrawnTriggeredEffectContext>(ShutterPlayed, 0),
                ])),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // The Waiting Room gives you time and then eats it back. So does the chair.
    public static string ChairId => "chair_of_the_ninth_hour";
    private static CounterId ChairTurn => new("chair_ninth_hour_turn");

    public static StatusData ChairOfTheNinthHour => Rule(
        ChairId, "Waiting Chair",
        "Two more cards in your opening hand, and one fewer on the turn after.",
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                new CausalSequenceEffectNode<CardsDrawnTriggeredEffectContext>(
                [
                    new SetCombatantCounterNode<CardsDrawnTriggeredEffectContext>(
                        You, ChairTurn, new ConstantExpression<CardsDrawnTriggeredEffectContext>(1),
                        relative: true),
                    new ConditionalEffectNode<CardsDrawnTriggeredEffectContext>(
                        new ComparisonExpression<CardsDrawnTriggeredEffectContext>(
                            new CombatantCounterExpression<CardsDrawnTriggeredEffectContext>(You, ChairTurn),
                            ComparisonOperator.Equal,
                            new ConstantExpression<CardsDrawnTriggeredEffectContext>(1)),
                        Draw<CardsDrawnTriggeredEffectContext>(2)),
                    // The second hand gives one back. A card taken OUT of a hand is a discard, and the
                    // oldest one goes — the same choice Redaction Knife makes, for the same reason: which
                    // card a player would have given up is not something a rule can ask.
                    new ConditionalEffectNode<CardsDrawnTriggeredEffectContext>(
                        new ComparisonExpression<CardsDrawnTriggeredEffectContext>(
                            new CombatantCounterExpression<CardsDrawnTriggeredEffectContext>(You, ChairTurn),
                            ComparisonOperator.Equal,
                            new ConstantExpression<CardsDrawnTriggeredEffectContext>(2)),
                        new MoveCardToZoneNode<CardsDrawnTriggeredEffectContext>(
                            You, new CardInZoneExpression<CardsDrawnTriggeredEffectContext>(CardZone.Hand, 0),
                            CardZone.DiscardPile)),
                ])),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // The Iron Warrant records refusal as Contempt. It used to file Censure back out; Censure left the game with
    // the old general pool (relic audit 2026-11-08), so the nail now files whatever is done to you.
    public static string ContemptNailId => "contempt_ledger_nail";

    public static StatusData ContemptLedgerNail => Rule(
        ContemptNailId, "Ledger Nail",
        "Every negative status you take is filed against the weakest enemy: 1 Doubt.",
        [
            Trigger(new EffectProgram<StatusAppliedTriggeredEffectContext>(
                new ConditionalEffectNode<StatusAppliedTriggeredEffectContext>(
                    Cards.CardAuthoring.NegativeStatuses
                        .Select(IsStatus<StatusAppliedTriggeredEffectContext>)
                        .Aggregate((a, b) => new OrExpression<StatusAppliedTriggeredEffectContext>(a, b)),
                    // ⚠ The enemies of the one the status landed on (you), not of its SOURCE: the source of a
                    // status you take is the enemy that filed it, and "the weakest enemy of the source" was you —
                    // the nail filed Doubt against its own bearer (playtest 2026-11-19, found with the combat audit).
                    new ApplyStatusNode<StatusAppliedTriggeredEffectContext>(
                        CombatantTargetSelectors.LowestHealth(CombatantTargetSelectors.AllEnemiesOfEventTarget),
                        new StatusDefinitionId(Cards.Keywords.Doubt),
                        new ConstantExpression<StatusAppliedTriggeredEffectContext>(1)))),
                nameof(TriggerEvent.StatusApplied)),
        ]);

    // Sustained pressure is what forces the portcullis up. The counterweight remembers a heavy turn.
    public static string GateChainId => "gate_chain_counterweight";
    private static CounterId GateDamage => new("gate_chain_damage");

    public static StatusData GateChainCounterweight => Rule(
        GateChainId, "Gate Weight",
        "Deal 20 or more damage in one turn and your first card next turn costs 1 less.",
        [
            Trigger(new EffectProgram<DamageDealtTriggeredEffectContext>(
                new SetCombatantCounterNode<DamageDealtTriggeredEffectContext>(
                    You, GateDamage,
                    new EventAmountExpression<DamageDealtTriggeredEffectContext>(),
                    relative: true)),
                nameof(TriggerEvent.DamageDealt)),
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                new CausalSequenceEffectNode<CardsDrawnTriggeredEffectContext>(
                [
                    new ConditionalEffectNode<CardsDrawnTriggeredEffectContext>(
                        new ComparisonExpression<CardsDrawnTriggeredEffectContext>(
                            new CombatantCounterExpression<CardsDrawnTriggeredEffectContext>(You, GateDamage),
                            ComparisonOperator.GreaterOrEqual,
                            new ConstantExpression<CardsDrawnTriggeredEffectContext>(20)),
                        new ApplyStatusNode<CardsDrawnTriggeredEffectContext>(
                            You, new StatusDefinitionId(RelicRules.NextCardCheaperId),
                            new ConstantExpression<CardsDrawnTriggeredEffectContext>(1))),
                    Set<CardsDrawnTriggeredEffectContext>(GateDamage, 0),
                ])),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // ══ ACT II ════════════════════════════════════════════════════════════════════════════════════════════

    // The Bell files a debt and hands you a receipt for it. The lip keeps the receipt.
    public static string BellLipId => "cracked_bell_lip";
    private static CounterId BellUsed => new("cracked_bell_lip_used");

    public static StatusData CrackedBellLip => Rule(
        BellLipId, "Bell Shard",
        "The first Overdue filed against you each fight: 10 Block and a card.",
        [
            // ⚠ The latch is the WEARER's (the event's target, who took the Overdue). On "You" (= Source, the enemy
            // that filed it) every creditor had a latch of its own, and the lip paid once per creditor (run review
            // 2026-11-25: twice against the Jar and the Ouroboros).
            Trigger(new EffectProgram<StatusAppliedTriggeredEffectContext>(
                new ConditionalEffectNode<StatusAppliedTriggeredEffectContext>(
                    new AndExpression<StatusAppliedTriggeredEffectContext>(
                        new ComparisonExpression<StatusAppliedTriggeredEffectContext>(
                            new CombatantCounterExpression<StatusAppliedTriggeredEffectContext>(
                                CombatantTargetSelectors.EventTarget, BellUsed),
                            ComparisonOperator.Equal, new ConstantExpression<StatusAppliedTriggeredEffectContext>(0)),
                        IsStatus<StatusAppliedTriggeredEffectContext>(ActTwo.OverdueId)),
                    new CausalSequenceEffectNode<StatusAppliedTriggeredEffectContext>(
                    [
                        new SetCombatantCounterNode<StatusAppliedTriggeredEffectContext>(
                            CombatantTargetSelectors.EventTarget, BellUsed,
                            new ConstantExpression<StatusAppliedTriggeredEffectContext>(1), relative: false),
                        new GainBlockNode<StatusAppliedTriggeredEffectContext>(
                            CombatantTargetSelectors.EventTarget,
                            new ConstantExpression<StatusAppliedTriggeredEffectContext>(10)),
                        new DrawCardsNode<StatusAppliedTriggeredEffectContext>(
                            CombatantTargetSelectors.EventTarget,
                            new ConstantExpression<StatusAppliedTriggeredEffectContext>(1)),
                    ]))),
                nameof(TriggerEvent.StatusApplied)),
        ]);

    // Every misfiling narrows the aisle. The roller carries one back.
    public static string RollerPinId => "roller_pin_of_the_stacks";
    private static CounterId RollerUsed => new("roller_pin_used");

    public static StatusData RollerPinOfTheStacks => Rule(
        RollerPinId, "Stack Roller",
        "The first card misfiled against you each fight is not misfiled.",
        [
            // A misfiling is a MARK on a card instance in this port, so the pin takes the mark off the first
            // card that carries it rather than intercepting a move that has already happened.
            Trigger(new EffectProgram<CardMovedToZoneTriggeredEffectContext>(
                new ConditionalEffectNode<CardMovedToZoneTriggeredEffectContext>(
                    Unspent<CardMovedToZoneTriggeredEffectContext>(RollerUsed),
                    new CausalSequenceEffectNode<CardMovedToZoneTriggeredEffectContext>(
                    [
                        Spend<CardMovedToZoneTriggeredEffectContext>(RollerUsed),
                        new DrawCardsNode<CardMovedToZoneTriggeredEffectContext>(
                            You, new ConstantExpression<CardMovedToZoneTriggeredEffectContext>(1)),
                    ]))),
                nameof(TriggerEvent.CardMovedToZone)),
        ]);

    // The Oracle blacks out a field and asks about it. The strip blacks out a blow.
    public static string CensoringInkId => "strip_of_censoring_ink";
    private static CounterId InkUsed => new("strip_of_censoring_ink_used");

    public static StatusData StripOfCensoringInk => Rule(
        CensoringInkId, "Censor's Strip",
        "Every fight opens with 8 Block: the first blow is blacked out.",
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                new ConditionalEffectNode<CardsDrawnTriggeredEffectContext>(
                    new AndExpression<CardsDrawnTriggeredEffectContext>(
                        FirstRound<CardsDrawnTriggeredEffectContext>(),
                        Unspent<CardsDrawnTriggeredEffectContext>(InkUsed)),
                    new CausalSequenceEffectNode<CardsDrawnTriggeredEffectContext>(
                    [
                        Spend<CardsDrawnTriggeredEffectContext>(InkUsed),
                        // A blow that does not happen is Block that nothing spent — the only shape in this
                        // engine for "prevent some of the next hit" that does not need a damage interceptor.
                        new GainBlockNode<CardsDrawnTriggeredEffectContext>(
                            You, new ConstantExpression<CardsDrawnTriggeredEffectContext>(8)),
                    ]))),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // One book cites, the other collects. The thread is what runs between them: the second reading is worth
    // more than the first.
    public static string ConcordanceId => "line_between_the_volumes";

    public static StatusData ConcordanceThread => Rule(
        ConcordanceId, "Volume Clasps",
        "The second card you play each turn strikes 4 harder.",
        [
            Trigger(new EffectProgram<CardPlayedTriggeredEffectContext>(
                new CausalSequenceEffectNode<CardPlayedTriggeredEffectContext>(
                [
                    new SetCombatantCounterNode<CardPlayedTriggeredEffectContext>(
                        You, ConcordancePlays,
                        new ConstantExpression<CardPlayedTriggeredEffectContext>(1), relative: true),
                    new ConditionalEffectNode<CardPlayedTriggeredEffectContext>(
                        new ComparisonExpression<CardPlayedTriggeredEffectContext>(
                            new CombatantCounterExpression<CardPlayedTriggeredEffectContext>(
                                You, ConcordancePlays),
                            ComparisonOperator.Equal,
                            new ConstantExpression<CardPlayedTriggeredEffectContext>(2)),
                        new DealDamageNode<CardPlayedTriggeredEffectContext>(
                            Weakest, new ConstantExpression<CardPlayedTriggeredEffectContext>(4))),
                ])),
                nameof(TriggerEvent.CardPlayed)),
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                Set<CardsDrawnTriggeredEffectContext>(ConcordancePlays, 0)),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    private static CounterId ConcordancePlays => new("line_between_the_volumes_plays");

    // The Drawer never keeps anything. Neither does this.
    public static string DrawerId => "drawer_within_a_drawer";
    private static CounterId DrawerUsed => new("drawer_within_a_drawer_used");

    public static StatusData DrawerWithinADrawer => Rule(
        DrawerId, "Nested Drawer",
        "The first card you exhaust each fight comes back to your discard pile.",
        [
            // ⚠ The engine builds no "card exhausted" context: a program written for one ran on EVERY card move, so
            // the first draw of the fight spent the drawer before anything was burnt (playtest 2026-11-19, combat
            // audit: one return in eight fights). It now asks the move where the card went.
            Trigger(new EffectProgram<CardMovedToZoneTriggeredEffectContext>(
                new ConditionalEffectNode<CardMovedToZoneTriggeredEffectContext>(
                    new AndExpression<CardMovedToZoneTriggeredEffectContext>(
                        new TriggerEventCardZoneExpression<CardMovedToZoneTriggeredEffectContext>(CardZone.ExhaustPile),
                        Unspent<CardMovedToZoneTriggeredEffectContext>(DrawerUsed)),
                    new CausalSequenceEffectNode<CardMovedToZoneTriggeredEffectContext>(
                    [
                        Spend<CardMovedToZoneTriggeredEffectContext>(DrawerUsed),
                        new MoveCardToZoneNode<CardMovedToZoneTriggeredEffectContext>(
                            You,
                            new CardInZoneExpression<CardMovedToZoneTriggeredEffectContext>(CardZone.ExhaustPile, 0),
                            CardZone.DiscardPile),
                    ]))),
                nameof(TriggerEvent.CardMovedToZone)),
        ]);

    // ══ ACT III ═══════════════════════════════════════════════════════════════════════════════════════════

    // The Stag counts every licence you spend. The tine does not let it count the first.
    public static string AntlerTineId => "pre_approved_antler_tine";
    private static CounterId TineUsed => new("pre_approved_antler_tine_used");

    public static StatusData PreApprovedAntlerTine => Rule(
        AntlerTineId, "Antler Tine",
        "The first Safe-Conduct you spend each fight is not spent.",
        [
            // ⚠ Only a Safe-Conduct that is SPENT. The rule used to answer the first stack change of ANY status
            // (playtest 2026-11-19), and then a stack change of Safe-Conduct — which never comes: each Safe-Conduct
            // is its own one-stack instance, so spending it REMOVES it (run 2026-11-22: the tine never paid). It
            // now hears the refusal itself, and only one made by a Safe-Conduct on the wearer.
            Trigger(new EffectProgram<StatusApplicationBlockedTriggeredEffectContext>(
                new ConditionalEffectNode<StatusApplicationBlockedTriggeredEffectContext>(
                    new AndExpression<StatusApplicationBlockedTriggeredEffectContext>(
                        SpentSafeConduct(AntlerTineId),
                        new ComparisonExpression<StatusApplicationBlockedTriggeredEffectContext>(
                            new CombatantCounterExpression<StatusApplicationBlockedTriggeredEffectContext>(Wearer(AntlerTineId), TineUsed),
                            ComparisonOperator.Equal, new ConstantExpression<StatusApplicationBlockedTriggeredEffectContext>(0))),
                    new CausalSequenceEffectNode<StatusApplicationBlockedTriggeredEffectContext>(
                    [
                        new SetCombatantCounterNode<StatusApplicationBlockedTriggeredEffectContext>(
                            Wearer(AntlerTineId), TineUsed, new ConstantExpression<StatusApplicationBlockedTriggeredEffectContext>(1), relative: false),
                        new ApplyStatusNode<StatusApplicationBlockedTriggeredEffectContext>(
                            Wearer(AntlerTineId), new StatusDefinitionId(ActThree.SafeConductId),
                            new ConstantExpression<StatusApplicationBlockedTriggeredEffectContext>(1)),
                    ]))),
                nameof(TriggerEvent.StatusApplicationPrevented), StatusTriggerScope.Anywhere),
        ]);

    // The web mends. So does this, and the mending is worth something.
    public static string MendedThreadId => "mended_thread";

    public static StatusData MendedThread => Rule(
        MendedThreadId, "Mended Silk",
        "Every fight opens with 1 Safe-Conduct, and spending one gives 3 Block.",
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                new ConditionalEffectNode<CardsDrawnTriggeredEffectContext>(
                    FirstRound<CardsDrawnTriggeredEffectContext>(),
                    new ApplyStatusNode<CardsDrawnTriggeredEffectContext>(
                        You, new StatusDefinitionId(ActThree.SafeConductId),
                        new ConstantExpression<CardsDrawnTriggeredEffectContext>(1)))),
                nameof(TriggerEvent.CardsDrawn)),
            // ⚠ Only a Safe-Conduct SPENT: the rule used to pay 3 Block on every stack change of every status the
            // wearer carried (playtest 2026-11-19), then waited for a stack change Safe-Conduct never makes (it is
            // removed when spent; see the Antler Tine). It hears the refusal itself.
            Trigger(new EffectProgram<StatusApplicationBlockedTriggeredEffectContext>(
                new ConditionalEffectNode<StatusApplicationBlockedTriggeredEffectContext>(
                    SpentSafeConduct(MendedThreadId),
                    new GainBlockNode<StatusApplicationBlockedTriggeredEffectContext>(
                        Wearer(MendedThreadId), new ConstantExpression<StatusApplicationBlockedTriggeredEffectContext>(3)))),
                nameof(TriggerEvent.StatusApplicationPrevented), StatusTriggerScope.Anywhere),
        ]);

    // A debt means something else on the far bank.
    public static string TollStoneId => "toll_stone_wrong_bank";
    private static CounterId TollUsed => new("toll_stone_used");

    public static StatusData TollStoneWrongBank => Rule(
        TollStoneId, "Toll Stone",
        "The first restitution you pay each fight also gives 6 Block.",
        [
            // ⚠ A Claim is laid on the ENEMY party that claims against you, never on you: under Bearer scope the
            // stone only heard statuses landing on its wearer and never paid; it now hears Claims anywhere and
            // pays the wearer (playtest 2026-11-19, combat audit over Act III).
            Trigger(ClaimAgainstYou<StatusAppliedTriggeredEffectContext>(TollStoneId, TollUsed, 6),
                nameof(TriggerEvent.StatusApplied), StatusTriggerScope.Anywhere),
            Trigger(ClaimAgainstYou<StatusMergedTriggeredEffectContext>(TollStoneId, TollUsed, 6),
                nameof(TriggerEvent.StatusMerged), StatusTriggerScope.Anywhere),
        ]);

    // A Claim landing on (or stacking up on) somebody who is not the wearer — the party claiming against you —
    // pays the wearer Block; with a latch, only the first each fight.
    private static EffectProgram<TContext> ClaimAgainstYou<TContext>(string ruleId, CounterId? latch, int block)
        where TContext : class
    {
        ICombatExpression<TContext, bool> when = new AndExpression<TContext>(
            new TriggerEventStatusIsExpression<TContext>(new StatusDefinitionId(ActThree.ClaimId)),
            new NotExpression<TContext>(
                new TargetHasStatusExpression<TContext>(CombatantTargetSelectors.EventTarget, new StatusDefinitionId(ruleId))));
        if (latch is { } l)
            when = new AndExpression<TContext>(when,
                new ComparisonExpression<TContext>(
                    new CombatantCounterExpression<TContext>(Wearer(ruleId), l),
                    ComparisonOperator.Equal, new ConstantExpression<TContext>(0)));
        IEffectNode<TContext> pay = new GainBlockNode<TContext>(Wearer(ruleId), new ConstantExpression<TContext>(block));
        if (latch is { } spent)
            pay = new CausalSequenceEffectNode<TContext>(
            [
                new SetCombatantCounterNode<TContext>(Wearer(ruleId), spent, new ConstantExpression<TContext>(1)),
                pay,
            ]);
        return new EffectProgram<TContext>(new ConditionalEffectNode<TContext>(when, pay));
    }

    // Every payment becomes ammunition unless change is left behind. The coin is the change.
    public static string ThroatCoinId => "coin_left_in_the_throat";

    public static StatusData CoinLeftInTheThroat => Rule(
        ThroatCoinId, "Throat Coin",
        "Every Claim laid on you leaves 2 Block behind.",
        [
            // ADAPTATION: the design's "gain 2 Gold" cannot be paid inside a fight — Gold is a RUN resource
            // and no combat effect reaches it. The coin pays in the currency a fight has instead, and the
            // relic's run half (a purse at every victory) carries the Gold.
            // ⚠ Claims are laid on the enemy party, not on you: see ClaimAgainstYou (the coin never paid).
            Trigger(ClaimAgainstYou<StatusAppliedTriggeredEffectContext>(ThroatCoinId, null, 2),
                nameof(TriggerEvent.StatusApplied), StatusTriggerScope.Anywhere),
            Trigger(ClaimAgainstYou<StatusMergedTriggeredEffectContext>(ThroatCoinId, null, 2),
                nameof(TriggerEvent.StatusMerged), StatusTriggerScope.Anywhere),
        ]);

    // The Queen's formation, kept by choice.
    public static string ProperLineId => "head_of_the_line";

    public static StatusData TheProperLine => Rule(
        ProperLineId, "Notched Bark",
        "Play three cards in a turn and the line is kept: draw 2.",
        [
            Trigger(new EffectProgram<CardPlayedTriggeredEffectContext>(
                new CausalSequenceEffectNode<CardPlayedTriggeredEffectContext>(
                [
                    new SetCombatantCounterNode<CardPlayedTriggeredEffectContext>(
                        You, LinePlays,
                        new ConstantExpression<CardPlayedTriggeredEffectContext>(1), relative: true),
                    new ConditionalEffectNode<CardPlayedTriggeredEffectContext>(
                        new ComparisonExpression<CardPlayedTriggeredEffectContext>(
                            new CombatantCounterExpression<CardPlayedTriggeredEffectContext>(You, LinePlays),
                            ComparisonOperator.Equal,
                            new ConstantExpression<CardPlayedTriggeredEffectContext>(3)),
                        new DrawCardsNode<CardPlayedTriggeredEffectContext>(
                            You, new ConstantExpression<CardPlayedTriggeredEffectContext>(2))),
                ])),
                nameof(TriggerEvent.CardPlayed)),
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                Set<CardsDrawnTriggeredEffectContext>(LinePlays, 0)),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    private static CounterId LinePlays => new("head_of_the_line_plays");

    // Yesterday's boundary is today's defence. What lapses on its own leaves something behind.
    public static string BoundaryCordId => "obsolete_boundary_cord";
    private static CounterId CordRead => new("obsolete_boundary_cord_read");

    public static StatusData ObsoleteBoundaryCord => Rule(
        BoundaryCordId, "Boundary Cord",
        "Every turn in which something on you lapsed of its own accord: 3 Block.",
        [
            // Fading is not an engine event in this port — it is a convention. Every status that sheds a
            // stack because a turn went by writes it through ActFour.Fade, which counts it on the bearer, so
            // the cord reads the tally against its own bookmark. That also makes it act-blind: it works in
            // the City exactly as it works in the Labyrinth.
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                new CausalSequenceEffectNode<CardsDrawnTriggeredEffectContext>(
                [
                    new ConditionalEffectNode<CardsDrawnTriggeredEffectContext>(
                        new ComparisonExpression<CardsDrawnTriggeredEffectContext>(
                            ActFour.SinceLastLooked<CardsDrawnTriggeredEffectContext>(
                                You, ActFour.DecaysUnpreserved, CordRead),
                            ComparisonOperator.Greater,
                            new ConstantExpression<CardsDrawnTriggeredEffectContext>(0)),
                        new GainBlockNode<CardsDrawnTriggeredEffectContext>(
                            You, new ConstantExpression<CardsDrawnTriggeredEffectContext>(3))),
                    ActFour.MoveTheBookmark<CardsDrawnTriggeredEffectContext>(
                        You, ActFour.DecaysUnpreserved, CordRead),
                ])),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // Under which custom would you prefer to be judged?
    public static string ThornId => "thorn_chosen_from_three";

    public static StatusData ThornChosenFromThree => Rule(
        ThornId, "Three Thorns",
        "At every opening hand, choose: 10 Block, a card and 1 Energy, or 6 damage to every enemy.",
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                new ConditionalEffectNode<CardsDrawnTriggeredEffectContext>(
                    FirstRound<CardsDrawnTriggeredEffectContext>(),
                    new ChooseOptionsNode<CardsDrawnTriggeredEffectContext>(
                    [
                        new GainBlockNode<CardsDrawnTriggeredEffectContext>(
                            You, new ConstantExpression<CardsDrawnTriggeredEffectContext>(10)),
                        new CausalSequenceEffectNode<CardsDrawnTriggeredEffectContext>(
                        [
                            Draw<CardsDrawnTriggeredEffectContext>(1),
                            HeldEnergy.Hold<CardsDrawnTriggeredEffectContext>(1),
                        ]),
                        new DealDamageNode<CardsDrawnTriggeredEffectContext>(
                            CombatantTargetSelectors.AllEnemiesOfSource,
                            new ConstantExpression<CardsDrawnTriggeredEffectContext>(6)),
                    ],
                    ["The blunt thorn — 10 Block",
                     "The long thorn — a card and 1 Energy",
                     "The sharp thorn — 6 damage to every enemy"],
                    count: 1, purpose: "choose the thorn you are judged under"))),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // ══ ACT IV ════════════════════════════════════════════════════════════════════════════════════════════

    // The Priest of the Four Sons pours for his jars. The bowl pours for you: a Feather to open every fight.
    public static string ErrantCordId => "libation_bowl";

    public static StatusData TheErrantCord => Rule(
        ErrantCordId, "Libation Bowl",
        "Every fight opens with a Feather on you: your first attack deals 5 more.",
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                new ConditionalEffectNode<CardsDrawnTriggeredEffectContext>(
                    FirstRound<CardsDrawnTriggeredEffectContext>(),
                    new ApplyStatusNode<CardsDrawnTriggeredEffectContext>(
                        You, new StatusDefinitionId(ActFour.ScaleFeatherId),
                        new ConstantExpression<CardsDrawnTriggeredEffectContext>(1)))),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // The Lioness rages at every wound. Her claw does once a fight: the first HP you lose is 2 Strength.
    public static string ClawId => "sekhmets_claw";
    private static CounterId ClawUsed => new("sekhmets_claw_used");

    public static StatusData SekhmetsClaw => Rule(
        ClawId, "Sekhmet's Claw",
        "The first time you lose HP each fight, gain 2 Strength.",
        [
            // ⚠ The one who LOST the HP is the event's target; the source of a blow you take is the enemy that dealt
            // it. Under "You" (= Source) the claw latched on the attacker and gave IT the 2 Strength (playtest
            // 2026-11-19, found with the combat audit).
            Trigger(new EffectProgram<DamageReceivedTriggeredEffectContext>(
                new ConditionalEffectNode<DamageReceivedTriggeredEffectContext>(
                    new AndExpression<DamageReceivedTriggeredEffectContext>(
                        new ComparisonExpression<DamageReceivedTriggeredEffectContext>(
                            new CombatantCounterExpression<DamageReceivedTriggeredEffectContext>(
                                CombatantTargetSelectors.EventTarget, ClawUsed),
                            ComparisonOperator.Equal, new ConstantExpression<DamageReceivedTriggeredEffectContext>(0)),
                        new ComparisonExpression<DamageReceivedTriggeredEffectContext>(
                            new EventAmountExpression<DamageReceivedTriggeredEffectContext>(),
                            ComparisonOperator.Greater,
                            new ConstantExpression<DamageReceivedTriggeredEffectContext>(0))),
                    new CausalSequenceEffectNode<DamageReceivedTriggeredEffectContext>(
                    [
                        new SetCombatantCounterNode<DamageReceivedTriggeredEffectContext>(
                            CombatantTargetSelectors.EventTarget, ClawUsed,
                            new ConstantExpression<DamageReceivedTriggeredEffectContext>(1)),
                        new ApplyStatusNode<DamageReceivedTriggeredEffectContext>(
                            CombatantTargetSelectors.EventTarget, new StatusDefinitionId("strength"),
                            new ConstantExpression<DamageReceivedTriggeredEffectContext>(2)),
                    ]))),
                nameof(TriggerEvent.DamageTaken)),
        ]);

    // The Host is armoured by its own seals, and you choose which to break.
    public static string GranarySealId => "broken_granary_seal";
    private static CounterId SealUsed => new("broken_granary_seal_used");

    public static StatusData BrokenGranarySeal => Rule(
        GranarySealId, "Granary Seal",
        "The first time each fight you strike an enemy that is behind Block, the seal breaks: 8 more damage.",
        [
            Trigger(new EffectProgram<DamageDealtTriggeredEffectContext>(
                new ConditionalEffectNode<DamageDealtTriggeredEffectContext>(
                    new AndExpression<DamageDealtTriggeredEffectContext>(
                        Unspent<DamageDealtTriggeredEffectContext>(SealUsed),
                        new ComparisonExpression<DamageDealtTriggeredEffectContext>(
                            new CombatantDefensivePoolExpression<DamageDealtTriggeredEffectContext>(
                                CombatantTargetSelectors.EventTarget,
                                StandardCombatIds.BlockDefensivePool),
                            ComparisonOperator.Greater,
                            new ConstantExpression<DamageDealtTriggeredEffectContext>(0))),
                    new CausalSequenceEffectNode<DamageDealtTriggeredEffectContext>(
                    [
                        Spend<DamageDealtTriggeredEffectContext>(SealUsed),
                        new DealDamageNode<DamageDealtTriggeredEffectContext>(
                            CombatantTargetSelectors.EventTarget,
                            new ConstantExpression<DamageDealtTriggeredEffectContext>(8)),
                    ]))),
                nameof(TriggerEvent.DamageDealt)),
        ]);

    // Every surcharge you actually pay is labour owed. The cut rope owes it back.
    public static string CorveeRopeId => "cut_corvee_rope";
    private static CounterId RopePaid => new("cut_corvee_rope_paid");

    public static StatusData CutCorveeRope => Rule(
        CorveeRopeId, "Cut Rope",
        "Every third Burdened surcharge you pay, the rope gives back: 1 Energy.",
        [
            Trigger(new EffectProgram<CardCostPaidTriggeredEffectContext>(
                new ConditionalEffectNode<CardCostPaidTriggeredEffectContext>(
                    new ComparisonExpression<CardCostPaidTriggeredEffectContext>(
                        new CombatantStatusStacksExpression<CardCostPaidTriggeredEffectContext>(
                            You, new StatusDefinitionId(ActFour.BurdenedId)),
                        ComparisonOperator.Greater,
                        new ConstantExpression<CardCostPaidTriggeredEffectContext>(0)),
                    EveryNth<CardCostPaidTriggeredEffectContext>(
                        RopePaid, 3, HeldEnergy.Hold<CardCostPaidTriggeredEffectContext>(1)))),
                nameof(TriggerEvent.CardCostPaid)),
        ]);

    // The Overseer counts what preservation holds. The shears are what happens when you let go.
    public static string ShearsId => "overseers_linen_shears";
    private static CounterId ShearsRead => new("overseers_linen_shears_read");
    private static CounterId ShearsUsed => new("overseers_linen_shears_used");

    public static StatusData OverseersLinenShears => Rule(
        ShearsId, "Linen Shears",
        "The first thing that fades from you each fight is breath given back: heal 3 and 3 Block.",
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                new CausalSequenceEffectNode<CardsDrawnTriggeredEffectContext>(
                [
                    new ConditionalEffectNode<CardsDrawnTriggeredEffectContext>(
                        new AndExpression<CardsDrawnTriggeredEffectContext>(
                            Unspent<CardsDrawnTriggeredEffectContext>(ShearsUsed),
                            new ComparisonExpression<CardsDrawnTriggeredEffectContext>(
                                ActFour.SinceLastLooked<CardsDrawnTriggeredEffectContext>(
                                    You, ActFour.DecaysUnpreserved, ShearsRead),
                                ComparisonOperator.Greater,
                                new ConstantExpression<CardsDrawnTriggeredEffectContext>(0))),
                        new CausalSequenceEffectNode<CardsDrawnTriggeredEffectContext>(
                        [
                            Spend<CardsDrawnTriggeredEffectContext>(ShearsUsed),
                            new HealNode<CardsDrawnTriggeredEffectContext>(
                                You, new ConstantExpression<CardsDrawnTriggeredEffectContext>(3)),
                            new GainBlockNode<CardsDrawnTriggeredEffectContext>(
                                You, new ConstantExpression<CardsDrawnTriggeredEffectContext>(3)),
                        ])),
                    ActFour.MoveTheBookmark<CardsDrawnTriggeredEffectContext>(
                        You, ActFour.DecaysUnpreserved, ShearsRead),
                ])),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // The Sphinx shows two of its three answers. This is the one it never showed.
    //
    // ⚠ THE SEAL GOES ON AN ENEMY (user, 2026-09-28). It was laid on the hero, where it did nothing at all: the
    // Ratify at three rides on the card keyword, not on the status, and Ratified only helps Deeds, which enemies
    // never play. It is laid the way a card lays it, conversion included (RelicRules.SealWeakest).
    public static string RiddleId => "riddles_third_answer";

    public static StatusData RiddlesThirdAnswer => Rule(
        RiddleId, "Riddle Tablet",
        "Every fight opens with 2 Ward Wax on you and 1 Seal on the enemy with the least health.",
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                new ConditionalEffectNode<CardsDrawnTriggeredEffectContext>(
                    FirstRound<CardsDrawnTriggeredEffectContext>(),
                    new CausalSequenceEffectNode<CardsDrawnTriggeredEffectContext>(
                    [
                        new ApplyStatusNode<CardsDrawnTriggeredEffectContext>(
                            You, new StatusDefinitionId(Cards.Keywords.WardWax),
                            new ConstantExpression<CardsDrawnTriggeredEffectContext>(2)),
                        RelicRules.SealWeakest<CardsDrawnTriggeredEffectContext>(1),
                    ]))),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // Three robbers, and which one you take first decides the rest. The survivors are the point.
    public static string WickId => "lamp_thiefs_wick";

    public static StatusData LampThiefsWick => Rule(
        WickId, "Stolen Wick",
        "When an enemy falls, 2 Block for every enemy still standing.",
        [
            // ⚠ The one who fell is the SOURCE here: the rule used to count the fallen enemy's enemies (you) and give
            // ITS corpse the Block (playtest 2026-11-19, combat audit). Now: for each of the fallen one's allies still
            // standing, the wearer guards 2 — and only when the one who fell was not the wearer's own side.
            Trigger(new EffectProgram<CombatantDownedTriggeredEffectContext>(
                new ConditionalEffectNode<CombatantDownedTriggeredEffectContext>(
                    new NotExpression<CombatantDownedTriggeredEffectContext>(
                        new TargetHasStatusExpression<CombatantDownedTriggeredEffectContext>(
                            CombatantTargetSelectors.Source, new StatusDefinitionId(WickId))),
                    new ForEachTargetEffectNode<CombatantDownedTriggeredEffectContext>(
                        CombatantTargetSelectors.AllAlliesOfSource,
                        new GainBlockNode<CombatantDownedTriggeredEffectContext>(
                            Wearer(WickId),
                            new ConstantExpression<CombatantDownedTriggeredEffectContext>(2))))),
                nameof(TriggerEvent.Downed), StatusTriggerScope.Anywhere),
        ]);

    // One watch a turn, and a reckoning at the sixth.
    public static string DecanChipId => "decan_star_table_chip";
    private static CounterId DecanTurn => new("decan_star_table_turn");

    public static StatusData DecanStarTableChip => Rule(
        DecanChipId, "Star Table",
        "Every sixth turn, one affliction leaves you.",
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                EveryNth<CardsDrawnTriggeredEffectContext>(
                    DecanTurn, 6,
                    new ModifySelectedStatusStacksNode<CardsDrawnTriggeredEffectContext>(
                        You,
                        new StatusSelectionSpec(StatusPolarityFilter.Debuff, StatusPick.First),
                        new ConstantExpression<CardsDrawnTriggeredEffectContext>(-1)))),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // The cycle is fixed and entirely visible. Every third step falls where the stone is worn.
    public static string StepStoneId => "processional_step_stone";
    private static CounterId StepTurn => new("processional_step_turn");

    public static StatusData ProcessionalStepStone => Rule(
        StepStoneId, "Step Stone",
        "Every third turn, your first card costs nothing.",
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                EveryNth<CardsDrawnTriggeredEffectContext>(
                    StepTurn, 3,
                    new ApplyStatusNode<CardsDrawnTriggeredEffectContext>(
                        You, new StatusDefinitionId(RelicRules.NextCardFreeId),
                        new ConstantExpression<CardsDrawnTriggeredEffectContext>(1)))),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // The account is rewritten rather than closed. A death prevention is a property of a status and of
    // nothing else (bought at V-1 for Nisaba), so the obituary IS one: it survives the blow at the stated
    // health and does not repeat, which is one ending per fight and not three.
    public static string ThirdEndingId => "the_third_ending";

    public static StatusData TheThirdEnding => new()
    {
        Id = ThirdEndingId,
        NameKey = "Third Obituary",
        DescriptionKey = "The blow that would end you is struck through, once each fight. You stand at 8.",
        Polarity = StatusPolarity.Buff,
        StackingBehavior = StatusStackingBehavior.MergeWithExistingInstance,
        UsesStacks = true,
        Tags = [],
        DeathPrevention = new StatusDeathPreventionData(8, []),
        Triggers = [],
    };

    // ══ THE MIMIC ═════════════════════════════════════════════════════════════════════════════════════════

    // One tooth in four grades. A later mimic replaces the grade already held rather than adding to it, so
    // the four rules are the same rule at four sizes and never stack.
    public static StatusData FalseLidToothI => Tooth(1, 4, 0);
    public static StatusData FalseLidToothII => Tooth(2, 8, 0);
    public static StatusData FalseLidToothIII => Tooth(3, 12, 2);
    public static StatusData FalseLidToothIV => Tooth(4, 16, 4);

    public static string ToothId(int grade) => $"tooth_from_the_false_lid_{grade}";

    // It pays at the opening hand of every fight (the round-1 draw), not on the first blow: the text says so since
    // the run review of 2026-11-25.
    private static StatusData Tooth(int grade, int block, int heal) => Rule(
        ToothId(grade), $"Tooth From the False Lid {Roman(grade)}",
        heal > 0
            ? $"Every fight opens behind the tooth: {block} Block, and heal {heal}."
            : $"Every fight opens behind the tooth: {block} Block.",
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                new ConditionalEffectNode<CardsDrawnTriggeredEffectContext>(
                    FirstRound<CardsDrawnTriggeredEffectContext>(),
                    heal > 0
                        ? new CausalSequenceEffectNode<CardsDrawnTriggeredEffectContext>(
                        [
                            new GainBlockNode<CardsDrawnTriggeredEffectContext>(
                                You, new ConstantExpression<CardsDrawnTriggeredEffectContext>(block)),
                            new HealNode<CardsDrawnTriggeredEffectContext>(
                                You, new ConstantExpression<CardsDrawnTriggeredEffectContext>(heal)),
                        ])
                        : new GainBlockNode<CardsDrawnTriggeredEffectContext>(
                            You, new ConstantExpression<CardsDrawnTriggeredEffectContext>(block)))),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    private static string Roman(int n) => n switch { 1 => "I", 2 => "II", 3 => "III", _ => "IV" };

    // ══ shapes ════════════════════════════════════════════════════════════════════════════════════════════

    // "the Nth, and every Nth after it": a counter that only grows, read modulo N. The counter is bumped
    // BEFORE it is read, so the first payment is 1 and the third is the one that answers.
    private static IEffectNode<TContext> EveryNth<TContext>(CounterId counter, int n, IEffectNode<TContext> body)
        where TContext : class =>
        new CausalSequenceEffectNode<TContext>(
        [
            new SetCombatantCounterNode<TContext>(
                You, counter, new ConstantExpression<TContext>(1), relative: true),
            new ConditionalEffectNode<TContext>(
                new ComparisonExpression<TContext>(
                    new RemainderExpression<TContext>(
                        new CombatantCounterExpression<TContext>(You, counter),
                        new ConstantExpression<TContext>(n)),
                    ComparisonOperator.Equal, new ConstantExpression<TContext>(0)),
                body),
        ]);

    // A refusal made by a Safe-Conduct worn by the relic's wearer. In a refusal the SOURCE is the one who refused.
    private static ICombatExpression<StatusApplicationBlockedTriggeredEffectContext, bool> SpentSafeConduct(string ruleId) =>
        new AndExpression<StatusApplicationBlockedTriggeredEffectContext>(
            new TriggerEventPreventerIsExpression<StatusApplicationBlockedTriggeredEffectContext>(new StatusDefinitionId(ActThree.SafeConductId)),
            new TargetHasStatusExpression<StatusApplicationBlockedTriggeredEffectContext>(CombatantTargetSelectors.Source, new StatusDefinitionId(ruleId)));

    private static ICombatExpression<TContext, bool> IsStatus<TContext>(string statusId) where TContext : class =>
        new TriggerEventStatusIsExpression<TContext>(new StatusDefinitionId(statusId));

    private static ICombatExpression<TContext, bool> FirstRound<TContext>() where TContext : class =>
        new ComparisonExpression<TContext>(
            new RoundNumberExpression<TContext>(), ComparisonOperator.Equal, new ConstantExpression<TContext>(1));

    private static ICombatExpression<TContext, bool> Unspent<TContext>(CounterId latch) where TContext : class =>
        new ComparisonExpression<TContext>(
            new CombatantCounterExpression<TContext>(You, latch),
            ComparisonOperator.Equal, new ConstantExpression<TContext>(0));

    private static IEffectNode<TContext> Spend<TContext>(CounterId latch) where TContext : class =>
        Set<TContext>(latch, 1);

    private static IEffectNode<TContext> Set<TContext>(CounterId id, int value) where TContext : class =>
        // ⚠ Absolute: the node ADDS by default, so "set to 0" used to add 0 and no counter ever reset (run
        // 2026-11-22: Gate Weight paid every turn after its first, Shutter Key never paid again).
        new SetCombatantCounterNode<TContext>(You, id, new ConstantExpression<TContext>(value), relative: false);

    private static IEffectNode<TContext> Draw<TContext>(int cards) where TContext : class =>
        new DrawCardsNode<TContext>(You, new ConstantExpression<TContext>(cards));

    private static StatusData Rule(
        string id, string name, string description, IReadOnlyList<StatusTriggerData> triggers) => new()
        {
            Id = id,
            NameKey = name,
            DescriptionKey = description,
            Polarity = StatusPolarity.Neutral,
            StackingBehavior = StatusStackingBehavior.MergeWithExistingInstance,
            UsesStacks = true,
            Tags = [],
            PassiveModifiers = [],
            Triggers = triggers,
        };

    private static StatusTriggerData Trigger<TContext>(
        EffectProgram<TContext> program, string trigger,
        StatusTriggerScope scope = StatusTriggerScope.Bearer) where TContext : class =>
        new(trigger, JsonSerializer.SerializeToElement(
            TheOpeningHand.For(program, trigger), CombatJson.CreateOptions<TContext>()), scope);
}
