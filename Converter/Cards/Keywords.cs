using System.Text.Json;
using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Authoring;

namespace BnbContent.Converter.Cards;

// The keyword substrate the final card pool stands on: the Bureaucrat's own statuses (Paperwork, Doubt,
// Seal, Ratified) and the five character-unspecific ones (Censure, Lien, Citation, Blood Ink, Ward Wax).
//
// Everything here is authored as a RAW EffectProgram against the engine types and serialized through the
// CombatJson converters — the same path PassiveStatuses.cs uses for the enemy passives, and the same path
// game.roguedeck.json is written on. The curated CombatNodeModel cannot reach the expressions these need
// (event deltas, "which status moved", status stacks read off a second combatant).
//
// Two rules govern the numbers here: what the design docs say wins over the older port, and every HP loss
// these statuses cause is authored as DamageOverTime — the design calls it "HP loss, not damage", and that
// kind is exactly what Strength, Doubt and every other Direct-restricted modifier leaves alone.
public static class Keywords
{
    public const string Paperwork = "paperwork";
    public const string Doubt = "doubt";
    public const string Liable = "liable";
    public const string Seal = "seal";
    public const string Ratified = "ratified";

    // Archive is an ACTION, not a zone: an Archived card is in the Exhaust pile, but not every exhausted card
    // was Archived, and "whenever you Archive" must fire only for the deliberate act. The action therefore
    // leaves a mark — one stack of this on the archivist, per card — which is both the event a Rite listens
    // for and the running count the cards that scale on it read ("5 damage for each card you have Archived
    // this combat"). It only ever grows, which is what keeps it out of Blood Ink's way.
    public const string Archived = "archived";

    // Two Bureaucrat cards change what a Paperwork tick does, and both are answered inside the tick rather
    // than by watching it from outside — the tick is the only place that knows the HP loss was PAPERWORK'S
    // and not some other lingering effect's.
    //
    // Stay of Execution sits on the enemy and is spent by the tick it skips. Red Ink Doctrine is a Rite the
    // player carries; the tick looks for it on whoever holds it, which is what makes it a rule of the fight
    // rather than a rule of one combatant.
    public const string StayOfExecution = "stay_of_execution";
    public const string RedInkDoctrine = "red_ink_doctrine";
    public const int RedInkPaperwork = 2;

    // A Queue card's program runs ONLY when it resolves, never when it is played — so the pulse it leaves is
    // exactly "a queued card has just resolved", which Pending Matters and Petitioner's Token wait for.
    public const string QueueResolved = "queue_resolved";

    // Junk being FILED, as an event: the cards that create Junk leave this behind so Clerk's Familiar can
    // answer it. A running count that only grows, which is what keeps it clear of Blood Ink.
    public const string JunkFiled = "junk_filed";

    // How much a Lien resolution actually took, written on the holder as it happens. A scratch value, and the
    // only way to do this at all: the three steps of a resolution each change something the next one would
    // otherwise re-read, so the amount is computed ONCE, stored, and spent from storage. It is also the
    // number Usurer's Moon needs ("1 Citation for every 3 Block removed").
    public static CounterId LienResolvedCounter => new("lien_resolved");

    // Usurer's Moon, a Rite the player carries: the Lien resolution looks for it, because only the resolution
    // knows how much Block it took.
    public const string UsurersMoon = "usurers_moon";
    public const string UsurersMoonPlus = "usurers_moon+";

    // Standing Citation, a Rite the player carries: the Citation trigger looks for it, because only that
    // trigger knows it is about to spend a stack.
    public const string StandingCitation = "standing_citation";
    public static CounterId StandingCitationSpared => new("standing_citation_spared");

    public const string Censure = "censure";
    public const string Lien = "lien";
    public const string Citation = "citation";
    public const string BloodInk = "blood_ink";
    public const string WardWax = "ward_wax";

    // Ratified lasts "until the end of the current player turn", so something has to notice that the PLAYER's
    // turn ended. Selectors are structural, not named, so the hero is found the way the rest of this converter
    // finds it: by the marker every encounter puts on the applicant.
    public const string ApplicantMarker = PassiveStatuses.ApplicantId;

    // Ward Wax decays faster when the enemy turn actually got through. "Got through" is counted on the bearer
    // as unblocked HP damage from an ordinary hit, and read (and cleared) when the round ends.
    public static CounterId StruckThisRoundCounter => new("ward_wax_struck");

    // What the round that just ended did to you, kept for the cards that ask about "the previous enemy turn"
    // (Restitution Writ, Blood Testimony). Snapshotted when the round closes, before this round's count is
    // cleared, so it is available all through the turn that follows.
    public static CounterId StruckLastRoundCounter => new("struck_last_round");

    public static IReadOnlyList<StatusData> All() =>
    [
        PaperworkStatus(),
        DoubtStatus(),
        LiableStatus(),
        SealStatus(),
        RatifiedStatus(),
        ArchivedStatus(),
        ApplicantStatus(),
        Tally(StayOfExecution, "Stay of Execution",
            "This character's Paperwork does not resolve at the end of its next turn."),
        Tally(RedInkDoctrine, "Red Ink Doctrine", "Paperwork that draws blood writes itself deeper."),
        Tally(QueueResolved, "Resolved from the Queue", "How many queued cards have resolved this combat."),
        Tally(JunkFiled, "Junk Filed", "How much rubbish you have generated this combat."),
        // Usurer's Moon has no rules of its own: the Lien resolution looks for it, because only the
        // resolution knows how much Block it took.
        Tally(UsurersMoon, "Usurer's Moon", "Lien that takes Block also files Citation."),
        Tally(UsurersMoonPlus, "Usurer's Moon+", "Lien that takes Block also files Citation."),
        CensureStatus(),
        PromisedBlockStatus(),
        LienStatus(),
        CitationStatus(),
        BloodInkStatus(),
        WardWaxStatus(),
    ];

    // ── Bureaucrat ────────────────────────────────────────────────────────────────────────────────────────

    // "At the end of the affected enemy's turn, it loses HP equal to its current Paperwork. Paperwork ignores
    // Block and does not decay."
    //
    // The port used to tick this at the bearer's TURN START through the engine's damage-over-time automation,
    // because that was the only way to keep Doubt's attack penalty off it. Authoring the tick directly gets
    // the design's timing back AND keeps it out of the attack pipeline: the hit is DamageOverTime, which no
    // Direct-restricted modifier touches, and it ignores Block outright rather than relying on Block having
    // just been cleared.
    //
    // The Bureaucrat v2 (bureaucrat_master.md §2.5, user 2026-12-04) split it by side. On YOU — enemies, curses and
    // events put it there — it ticks at the end of your turn exactly as before. On an ENEMY it never ticks: it hits
    // whenever the Bureaucrat's form is Approved (his desk rule, Bureaucrat.BuKeywords), and does not go down.
    private static StatusData PaperworkStatus() => Status(
        Paperwork, "Paperwork", StatusPolarity.Debuff,
        "Never decays. On you: at the end of your turn, lose HP equal to it. On an enemy: it loses that much HP "
        + "whenever a form is Approved. Ignores Block.",
        triggers:
        [
            Trigger(TurnEnded(new ConditionalEffectNode<TurnEndedTriggeredEffectContext>(
              Wears<TurnEndedTriggeredEffectContext>(CombatantTargetSelectors.Source, ApplicantMarker),
              new ConditionalEffectNode<TurnEndedTriggeredEffectContext>(
                // A stay spends itself on the tick it holds off, so the reprieve is exactly one turn long.
                Wears<TurnEndedTriggeredEffectContext>(CombatantTargetSelectors.Source, StayOfExecution),
                new RemoveStatusNode<TurnEndedTriggeredEffectContext>(
                    CombatantTargetSelectors.Source, new StatusDefinitionId(StayOfExecution)),
                @else: new SequenceEffectNode<TurnEndedTriggeredEffectContext>(
                [
                    HpLoss<TurnEndedTriggeredEffectContext>(
                        CombatantTargetSelectors.Source, Stacks<TurnEndedTriggeredEffectContext>(Paperwork)),

                    // "After an enemy takes HP loss from its Paperwork trigger, if it survives, apply 2
                    // Paperwork to it." Asked here because only the tick knows the loss was Paperwork's;
                    // watching the damage from outside could not tell it from any other lingering effect.
                    new ConditionalEffectNode<TurnEndedTriggeredEffectContext>(
                        new AndExpression<TurnEndedTriggeredEffectContext>(
                            new TargetIsAliveExpression<TurnEndedTriggeredEffectContext>(CombatantTargetSelectors.Source),
                            new ComparisonExpression<TurnEndedTriggeredEffectContext>(
                                new CountTargetsExpression<TurnEndedTriggeredEffectContext>(
                                    CombatantTargetSelectors.WithStatus(
                                        CombatantTargetSelectors.AllCombatants,
                                        new StatusDefinitionId(RedInkDoctrine))),
                                ComparisonOperator.Greater,
                                new ConstantExpression<TurnEndedTriggeredEffectContext>(0))),
                        new ApplyStatusNode<TurnEndedTriggeredEffectContext>(
                            CombatantTargetSelectors.Source, new StatusDefinitionId(Paperwork),
                            new ConstantExpression<TurnEndedTriggeredEffectContext>(RedInkPaperwork))),
                ]))))),
        ]);

    // "The next X enemy Attack actions each deal 25% less damage. After one full Attack action resolves,
    // remove 1 Doubt. Multi-hit Attacks consume only 1 Doubt for the entire Attack action."
    //
    // The reduction is a passive on every ordinary hit the bearer deals, so a multi-hit attack is softened on
    // each of its hits — which is what "the Attack action as a whole deals 25% less" comes to. The CONSUMPTION
    // is the part the old port got wrong: it spent a stack per damage event, so a three-hit attack ate three
    // Doubt. One stack is now claimed for the first hit of each ACTION and no more, which reads the same from
    // both sides of the fight: one enemy attack, or one card the player plays. Deliberately kept from the
    // design: a blocked attack still spends its Doubt, because the hit happened.
    // Hedge Covenant's Block: the prevented quarter of an attack, worked back from what landed (a third of it,
    // rounded up), times the rite's factor.
    private static IEffectNode<DamageDealtTriggeredEffectContext> CovenantBlock(int factor) =>
        new GainBlockNode<DamageDealtTriggeredEffectContext>(
            CombatantTargetSelectors.IterationTarget,
            new MultiplyExpression<DamageDealtTriggeredEffectContext>(
                new DivideExpression<DamageDealtTriggeredEffectContext>(
                    new AddExpression<DamageDealtTriggeredEffectContext>(
                        new EventAmountExpression<DamageDealtTriggeredEffectContext>(),
                        new ConstantExpression<DamageDealtTriggeredEffectContext>(2)),
                    new ConstantExpression<DamageDealtTriggeredEffectContext>(3)),
                new ConstantExpression<DamageDealtTriggeredEffectContext>(factor)));

    // Liable (general pool, 2026-11-08): Doubt's mirror. The bearer takes a quarter more from attacks; the stacks
    // are turns, one fading at the end of each of its own turns. Attacks only — Paperwork, Poison and the other
    // HP losses are DamageOverTime and pass it by, as they pass Doubt.
    private static StatusData LiableStatus() => Status(
        Liable, "Liable", StatusPolarity.Debuff,
        "Takes 25% more damage from attacks. One stack wears off at the end of its turn.",
        passives:
        [
            new PassiveModifierData(PassiveModifierPipeline.DamageReceived,
                PassiveModifierOperation.ScalePercent, 125, RestrictDamageKind: DamageKind.Direct),
        ],
        triggers:
        [
            Trigger(TurnEnded(ActFour.Fade<TurnEndedTriggeredEffectContext>(CombatantTargetSelectors.Source, Liable))),
        ]);

    // Run review 2026-11-25. ① The quarter comes off the FINISHED blow: Strength, Claims and every other bonus are
    // added first. At the shared priority the fold went by status id, so "doubt" came before "strength" (Strength
    // escaped it) but after "claim". ② The stack is spent when the action is over, so every hit of one attack is
    // softened alike; spent on the first hit's trigger, it lapsed between the hits of a three-hit card. ③ Damage
    // outside any action (a rule's own blow at a turn's start) is softened too and spends nothing; the text says so.
    //
    // The action's end (ActionResolved) and its first hit's trigger come in either order: a hit the program queued
    // last is heard after the action has closed. So whichever of the two comes second pays: the first hit leaves
    // DoubtOwed for the action's end, and an action's end that finds nothing owed yet leaves DoubtLate for the hit.
    public const int DoubtPriority = 500;
    private static readonly CounterId DoubtOwed = new("doubt_owed");
    private static readonly CounterId DoubtLate = new("doubt_late");

    private static IEffectNode<TContext> SetOn<TContext>(CounterId counter, int value) where TContext : class =>
        new SetCombatantCounterNode<TContext>(CombatantTargetSelectors.Source, counter,
            new ConstantExpression<TContext>(value), relative: false);

    private static ICombatExpression<TContext, bool> CounterIs<TContext>(CounterId counter, int value) where TContext : class =>
        new ComparisonExpression<TContext>(
            new CombatantCounterExpression<TContext>(CombatantTargetSelectors.Source, counter),
            ComparisonOperator.Equal, new ConstantExpression<TContext>(value));

    private static ICombatExpression<TContext, bool> Compacted<TContext>() where TContext : class =>
        new OrExpression<TContext>(
            Present<TContext>(BureaucratHistory.HearthCompact),
            Present<TContext>(BureaucratHistory.HearthCompact + "+"));

    private static StatusData DoubtStatus() => Status(
        Doubt, "Doubt", StatusPolarity.Debuff,
        "This character deals 25% less damage. Each of its actions that deals damage spends one stack.",
        passives:
        [
            new PassiveModifierData(PassiveModifierPipeline.DamageDealt,
                PassiveModifierOperation.ScalePercent, 75, Priority: DoubtPriority, RestrictDamageKind: DamageKind.Direct),
        ],
        triggers:
        [
            Trigger(new EffectProgram<DamageDealtTriggeredEffectContext>(
                new ConditionalEffectNode<DamageDealtTriggeredEffectContext>(
                    new ClaimOnceThisActionExpression<DamageDealtTriggeredEffectContext>("doubt.spent"),
                    new CausalSequenceEffectNode<DamageDealtTriggeredEffectContext>(
                    [
                        // Hedge Covenant: the doubted attack's softening is paid to the player as Block, twice
                        // over (sharpening pass 2026-10-21; the text said half and the rule paid it whole). The
                        // hit that landed is three quarters of what was aimed, so a quarter was prevented —
                        // which is a third of what landed, rounded up. The engine reports what landed, not
                        // what was averted, so that is how the figure is worked back.
                        Held<DamageDealtTriggeredEffectContext>(BureaucratHistory.HedgeCovenant,
                            new ForEachTargetEffectNode<DamageDealtTriggeredEffectContext>(
                                CombatantTargetSelectors.WithStatus(CombatantTargetSelectors.AllCombatants,
                                    new StatusDefinitionId(ApplicantMarker)),
                                // Twice the prevented damage, three times with the upgraded rite.
                                new ConditionalEffectNode<DamageDealtTriggeredEffectContext>(
                                    Present<DamageDealtTriggeredEffectContext>(BureaucratHistory.HedgeCovenant + "+"),
                                    CovenantBlock(3), @else: CovenantBlock(2)))),

                        // Host's Compact (hearth_compact): an attack that got nothing through costs no Doubt.
                        new ConditionalEffectNode<DamageDealtTriggeredEffectContext>(
                            new AndExpression<DamageDealtTriggeredEffectContext>(
                                Compacted<DamageDealtTriggeredEffectContext>(),
                                new ComparisonExpression<DamageDealtTriggeredEffectContext>(
                                    new EventAmountExpression<DamageDealtTriggeredEffectContext>(),
                                    ComparisonOperator.Equal,
                                    new ConstantExpression<DamageDealtTriggeredEffectContext>(0))),
                            SetOn<DamageDealtTriggeredEffectContext>(DoubtLate, 0),
                            @else: new ConditionalEffectNode<DamageDealtTriggeredEffectContext>(
                                CounterIs<DamageDealtTriggeredEffectContext>(DoubtLate, 1),
                                // The action has already closed: pay now.
                                new CausalSequenceEffectNode<DamageDealtTriggeredEffectContext>(
                                [
                                    SetOn<DamageDealtTriggeredEffectContext>(DoubtLate, 0),
                                    Spend<DamageDealtTriggeredEffectContext>(Doubt, 1),
                                    DoubtSpentRites<DamageDealtTriggeredEffectContext>(),
                                ]),
                                @else: SetOn<DamageDealtTriggeredEffectContext>(DoubtOwed, 1))),
                    ]))),
                nameof(TriggerEvent.DamageDealt)),
            // The action is over.
            Trigger(new EffectProgram<ActionResolvedTriggeredEffectContext>(
                new ConditionalEffectNode<ActionResolvedTriggeredEffectContext>(
                    CounterIs<ActionResolvedTriggeredEffectContext>(DoubtOwed, 1),
                    new CausalSequenceEffectNode<ActionResolvedTriggeredEffectContext>(
                    [
                        SetOn<ActionResolvedTriggeredEffectContext>(DoubtOwed, 0),
                        Spend<ActionResolvedTriggeredEffectContext>(Doubt, 1),
                        DoubtSpentRites<ActionResolvedTriggeredEffectContext>(),
                    ]),
                    @else: new ConditionalEffectNode<ActionResolvedTriggeredEffectContext>(
                        new ActionDealtDamageExpression<ActionResolvedTriggeredEffectContext>(),
                        // It struck, and its first hit has not been heard yet: that hit pays (it alone can see
                        // whether anything got through, for the Compact).
                        SetOn<ActionResolvedTriggeredEffectContext>(DoubtLate, 1)))),
                nameof(TriggerEvent.ActionResolved)),
        ]);

    // An attack has just used up a Doubt (the bearer, Source, is the enemy that attacked). The Bureaucrat's Doubt rites
    // answer it (bureaucrat_master.md §5.2): Demurrer's Block, Dissenting Opinion's Seal (his desk turns it into
    // Ratified) and Block, each once for each of its stacks on him.
    private static IEffectNode<TContext> DoubtSpentRites<TContext>() where TContext : class
    {
        var keeper = Bureaucrat.BuKeywords.Keeper;
        ICombatExpression<TContext, int> On(string rite) => Bureaucrat.BuKeywords.KeeperStacks<TContext>(rite);
        // The attack that spent the Doubt has already landed and his Block is swept at his turn start, so the Block
        // is promised for his next turn (Promised Block) rather than gained now, where it would guard nothing.
        IEffectNode<TContext> KeeperBlock(ICombatExpression<TContext, int> amount) =>
            new ApplyStatusNode<TContext>(keeper, new StatusDefinitionId(PromisedBlock), amount);
        ICombatExpression<TContext, int> Times(ICombatExpression<TContext, int> a, int n) =>
            new MultiplyExpression<TContext>(a, new ConstantExpression<TContext>(n));
        // Only an ENEMY's spent Doubt: the player can carry Doubt too (many enemies apply it), and his own blow
        // spending it must not pay him Block or Seal him.
        return new ConditionalEffectNode<TContext>(
            new NotExpression<TContext>(Wears<TContext>(CombatantTargetSelectors.Source, ApplicantMarker)),
            new CausalSequenceEffectNode<TContext>(
        [
            Held<TContext>(Bureaucrat.BuRites.Demurrer, KeeperBlock(Times(On(Bureaucrat.BuRites.Demurrer), 3))),
            Held<TContext>(Bureaucrat.BuRites.Demurrer + "+", KeeperBlock(Times(On(Bureaucrat.BuRites.Demurrer + "+"), 5))),
            Held<TContext>(Bureaucrat.BuRites.DissentingOpinion,
                new ApplyStatusNode<TContext>(CombatantTargetSelectors.Source, new StatusDefinitionId(Seal),
                    On(Bureaucrat.BuRites.DissentingOpinion))),
            Held<TContext>(Bureaucrat.BuRites.DissentingOpinion + "+", new CausalSequenceEffectNode<TContext>(
            [
                new ApplyStatusNode<TContext>(CombatantTargetSelectors.Source, new StatusDefinitionId(Seal),
                    On(Bureaucrat.BuRites.DissentingOpinion + "+")),
                KeeperBlock(Times(On(Bureaucrat.BuRites.DissentingOpinion + "+"), 2)),
            ])),
        ]));
    }

    // Guest Right: "once per turn, when an enemy with at least 3 Doubt would deal unblocked damage, remove
    // 3 Doubt and reduce that remaining damage to 0."
    //
    // Nothing can stop a hit that is already landing, so the hit is taken and immediately given back — the
    // player ends the exchange exactly where the card says they should. Recorded in ADAPTATIONS.
    // The Bureaucrat v2's The Doorkeeper is the same rule (3 Doubt, or 2 with the upgrade).
    private static IEffectNode<TContext> GuestRight<TContext>() where TContext : class =>
        new ConditionalEffectNode<TContext>(
            Present<TContext>(Bureaucrat.BuRites.Doorkeeper + "+"),
            GuestRight<TContext>(threshold: 2, loss: 2, Uses<TContext>(Bureaucrat.BuRites.Doorkeeper + "+")),
            @else: new ConditionalEffectNode<TContext>(
                Present<TContext>(Bureaucrat.BuRites.Doorkeeper),
                GuestRight<TContext>(threshold: 3, loss: 3, Uses<TContext>(Bureaucrat.BuRites.Doorkeeper)),
                @else: new ConditionalEffectNode<TContext>(
                    new OrExpression<TContext>(
                        Present<TContext>(BureaucratHistory.GuestRight),
                        Present<TContext>(BureaucratHistory.GuestRight + "+")),
                    GuestRight<TContext>(threshold: 3, loss: 3, new ConstantExpression<TContext>(1)))));

    // The Doorkeeper: once each enemy turn for each stack the player carries (the guest is the one hit).
    private static ICombatExpression<TContext, int> Uses<TContext>(string rite) where TContext : class =>
        new CombatantStatusStacksExpression<TContext>(CombatantTargetSelectors.EventTarget, new StatusDefinitionId(rite));

    private static IEffectNode<TContext> GuestRight<TContext>(int threshold, int loss, ICombatExpression<TContext, int> uses)
        where TContext : class
    {
        var attacker = CombatantTargetSelectors.Source;
        var guest = CombatantTargetSelectors.EventTarget;

        return new ConditionalEffectNode<TContext>(
                new AndExpression<TContext>(
                    new ComparisonExpression<TContext>(
                        new CombatantStatusStacksExpression<TContext>(attacker, new StatusDefinitionId(Doubt)),
                        ComparisonOperator.GreaterOrEqual, new ConstantExpression<TContext>(threshold)),
                    new ComparisonExpression<TContext>(
                        new CombatantCounterExpression<TContext>(guest, BureaucratHistory.GuestRightUsed),
                        ComparisonOperator.Less, uses)),
            new CausalSequenceEffectNode<TContext>(
            [
                new HealNode<TContext>(guest, new EventAmountExpression<TContext>()),
                new ModifyStatusStacksNode<TContext>(attacker, new StatusDefinitionId(Doubt),
                    new ConstantExpression<TContext>(-loss)),
                new SetCombatantCounterNode<TContext>(guest, BureaucratHistory.GuestRightUsed,
                    new ConstantExpression<TContext>(1), relative: true),
            ]));
    }

    // Wax Indemnity: "whenever you would take unblocked Attack damage, you may consume up to 4 Ward Wax;
    // reduce that damage by 3 per Wax consumed." Nothing can soften a hit that is already landing, so the Wax
    // buys it back afterwards — the player ends the exchange where the card says they should, at the cost of
    // the healing being visible as healing. Recorded in ADAPTATIONS. The upgrade buys back 4 per Wax; until
    // 2026-10-02 it laid the same marker as the base card and so healed 3.
    private static IEffectNode<TContext> WaxIndemnity<TContext>() where TContext : class =>
        new ConditionalEffectNode<TContext>(
            Present<TContext>(GeneralWax.WaxIndemnity + "+"),
            WaxIndemnity<TContext>(perWax: 4),
            new ConditionalEffectNode<TContext>(Present<TContext>(GeneralWax.WaxIndemnity), WaxIndemnity<TContext>(perWax: 3)));

    private static IEffectNode<TContext> WaxIndemnity<TContext>(int perWax) where TContext : class
    {
        var guest = CombatantTargetSelectors.EventTarget;
        // As much Wax as the hit is worth, never more than four and never more than is worn.
        var spend = new MinExpression<TContext>(
            new MinExpression<TContext>(
                new CombatantStatusStacksExpression<TContext>(guest, new StatusDefinitionId(WardWax)),
                new ConstantExpression<TContext>(4)),
            new DivideExpression<TContext>(
                new AddExpression<TContext>(
                    new EventAmountExpression<TContext>(),
                    new ConstantExpression<TContext>(perWax - 1)),
                new ConstantExpression<TContext>(perWax)));

        return new ConditionalEffectNode<TContext>(
            new ComparisonExpression<TContext>(
                new CombatantStatusStacksExpression<TContext>(guest, new StatusDefinitionId(WardWax)),
                ComparisonOperator.Greater, new ConstantExpression<TContext>(0)),
            new CausalSequenceEffectNode<TContext>(
            [
                new SetCombatantCounterNode<TContext>(guest, IndemnitySpent, spend, relative: false),
                new ModifyStatusStacksNode<TContext>(guest, new StatusDefinitionId(WardWax),
                    new SubtractExpression<TContext>(new ConstantExpression<TContext>(0),
                        new CombatantCounterExpression<TContext>(guest, IndemnitySpent))),
                new HealNode<TContext>(guest,
                    new MinExpression<TContext>(
                        new EventAmountExpression<TContext>(),
                        new MultiplyExpression<TContext>(
                            new CombatantCounterExpression<TContext>(guest, IndemnitySpent),
                            new ConstantExpression<TContext>(perWax)))),
            ]));
    }

    private static CounterId IndemnitySpent => new("wax_indemnity_spent");

    // "Is this rule in force?" — a Rite the player carries is found by looking for it on anybody, since a
    // program run from the enemy's seat cannot address the player directly.
    private static ICombatExpression<TContext, bool> Present<TContext>(string rite) where TContext : class =>
        new ComparisonExpression<TContext>(
            new CountTargetsExpression<TContext>(
                CombatantTargetSelectors.WithStatus(CombatantTargetSelectors.AllCombatants,
                    new StatusDefinitionId(rite))),
            ComparisonOperator.Greater, new ConstantExpression<TContext>(0));

    // The same, for both a rule and its upgrade, running the body when either is in force.
    private static IEffectNode<TContext> Held<TContext>(string rite, IEffectNode<TContext> body)
        where TContext : class =>
        new ConditionalEffectNode<TContext>(
            new OrExpression<TContext>(Present<TContext>(rite), Present<TContext>(rite + "+")),
            body);

    // Seal is a plain counter of intent; the conversion to a Ratify event lives in the cards and relics that
    // apply it (CardAuthoring.ApplySeal), because a status cannot react to its own first application — the
    // engine deliberately keeps a status' StatusApplied trigger from seeing itself, so "you now hold 3" would
    // be invisible on the application that created the status.
    private static StatusData SealStatus() => Status(
        Seal, "Seal", StatusPolarity.Debuff,
        "At 3 Seal, 3 are spent and it gains 1 Ratified, which stamps today's next box. Excess Seal remains.");

    // "Until the end of the current player turn, each Deed targeting that enemy deals double damage."
    //
    // Per HIT: a multi-hit Deed doubles every blow (user, 2026-10-02 — Ratified was +3, then +5 flat once per
    // Deed, and Seal still trailed Paperwork in the family bench; doubling puts it in the same band). A second
    // Ratify in the same turn is its own event for anything watching, but doubles nothing twice: the modifier
    // scales once while the status is present.
    //
    // The window closes when the PLAYER's turn ends, which no bearer-scoped trigger on an enemy could see.
    // The trigger is therefore scoped to the whole fight and gated on the ending combatant being the applicant.
    public const int RatifyPercent = 200;

    // v2 (bureaucrat_master.md §2.8): Ratified STACKS and STAYS. While it has any, the Bureaucrat's Deeds deal double
    // damage to it; the first turn one of his Deeds hits it, it loses 1 at the end of that turn. A Ratified enemy
    // nobody hits keeps it — and keeps stamping his Seal boxes. The hit is noted on the bearer (a counter holding the
    // round); the player's turn end, which no bearer-scoped trigger on an enemy could see, takes the stack.
    public static CounterId RatifiedHitRound => new("ratified_hit_round");

    // The round, one up, so an unset counter (0) never matches.
    private static ICombatExpression<T, int> RoundStamp<T>() where T : class =>
        new AddExpression<T>(new RoundNumberExpression<T>(), new ConstantExpression<T>(1));

    private static StatusData RatifiedStatus() => Status(
        Ratified, "Ratified", StatusPolarity.Debuff,
        "Your Deeds deal double damage to it. The first turn one of your Deeds hits it, it loses 1 Ratified at the "
        + "end of that turn.",
        passives:
        [
            new PassiveModifierData(PassiveModifierPipeline.DamageReceived,
                PassiveModifierOperation.ScalePercent, RatifyPercent, RestrictDamageKind: DamageKind.Direct,
                RestrictSourceCardTag: CardAuthoring.DeedTag),
        ],
        triggers:
        [
            // A Deed hit it: note the round.
            new StatusTriggerData(
                nameof(TriggerEvent.DamageTaken),
                Serialize(new EffectProgram<DamageReceivedTriggeredEffectContext>(
                    new ConditionalEffectNode<DamageReceivedTriggeredEffectContext>(
                        new TriggerEventSourceCardHasTagExpression<DamageReceivedTriggeredEffectContext>(
                            new TagId(CardAuthoring.DeedTag)),
                        // In a damage-taken trigger the bearer is the event's target (Source is whoever swung).
                        new SetCombatantCounterNode<DamageReceivedTriggeredEffectContext>(
                            CombatantTargetSelectors.EventTarget, RatifiedHitRound,
                            RoundStamp<DamageReceivedTriggeredEffectContext>(), relative: false))))),
            // The player's turn ends: every Ratified enemy hit this round loses one.
            new StatusTriggerData(
                nameof(TriggerEvent.TurnEnded),
                Serialize(new EffectProgram<TurnEndedTriggeredEffectContext>(
                    new ConditionalEffectNode<TurnEndedTriggeredEffectContext>(
                        Wears<TurnEndedTriggeredEffectContext>(CombatantTargetSelectors.Source, ApplicantMarker),
                        new ForEachTargetEffectNode<TurnEndedTriggeredEffectContext>(
                            CombatantTargetSelectors.WithStatus(
                                CombatantTargetSelectors.AllCombatants, new StatusDefinitionId(Ratified)),
                            new ConditionalEffectNode<TurnEndedTriggeredEffectContext>(
                                new ComparisonExpression<TurnEndedTriggeredEffectContext>(
                                    new CombatantCounterExpression<TurnEndedTriggeredEffectContext>(
                                        CombatantTargetSelectors.IterationTarget, RatifiedHitRound),
                                    ComparisonOperator.Equal,
                                    RoundStamp<TurnEndedTriggeredEffectContext>()),
                                new CausalSequenceEffectNode<TurnEndedTriggeredEffectContext>(
                                [
                                    new SetCombatantCounterNode<TurnEndedTriggeredEffectContext>(
                                        CombatantTargetSelectors.IterationTarget, RatifiedHitRound,
                                        new ConstantExpression<TurnEndedTriggeredEffectContext>(0), relative: false),
                                    new ModifyStatusStacksNode<TurnEndedTriggeredEffectContext>(
                                        CombatantTargetSelectors.IterationTarget, new StatusDefinitionId(Ratified),
                                        new ConstantExpression<TurnEndedTriggeredEffectContext>(-1)),
                                ])))))),
                StatusTriggerScope.Anywhere),
        ]);

    private static StatusData ArchivedStatus() =>
        Tally(Archived, "Archived", "How many cards you have Archived this combat.");

    // A plain running count or marker: no rules of its own, only something for other rules to read. Neutral
    // so a cleanse cannot take it and a prohibition does not refuse it.
    private static StatusData Tally(string id, string name, string description) =>
        Status(id, name, StatusPolarity.Neutral, description);

    // ── general ───────────────────────────────────────────────────────────────────────────────────────────

    // "Censure X: when a Status the bearer would not want is applied, prevent up to X stacks and reduce
    // Censure by the number prevented." The whole rule is the engine's prohibition, including the side
    // relativity (debuffs on the player, buffs on an enemy) and the refusal to prevent itself.
    //
    // Neutral polarity on purpose: Censure must not read as a positive Status, or an enemy's Censure would be
    // counted by the cards that pay attention to buffs (Blacklisted) and eaten by a second Censure.
    //
    // …and every refusal on the PLAYER pays 2 Block (user, playtest feedback 2, F/R2: Censure measured 6 per
    // Energy against Paperwork's 10). Only the player: an enemy's Censure refusing a buff pays it nothing.
    public const int CensureBlock = 2;

    private static StatusData CensureStatus() => Status(
        Censure, "Censure", StatusPolarity.Neutral,
        $"Prevents statuses this character would not want, one stack per prevented stack. Each time your Censure " +
        $"prevents a status, gain {CensureBlock} Block at the start of your next turn.",
        prevention: new StatusPreventionData(StatusPreventionScope.UnwantedByBearer));

    // "Next turn, gain N Block" — the Promised Block an upgrade can leave behind (facet E). Paid AFTER the draw,
    // as Ward Wax is, because Block granted at the turn start is swept away before it can be used; then it goes.
    public const string PromisedBlock = "promised_block";

    private static StatusData PromisedBlockStatus() => Status(
        PromisedBlock, "Promised Block", StatusPolarity.Buff,
        "At the start of your next turn, gain this much Block.",
        triggers:
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                new CausalSequenceEffectNode<CardsDrawnTriggeredEffectContext>(
                [
                    new GainBlockNode<CardsDrawnTriggeredEffectContext>(
                        CombatantTargetSelectors.Source, Stacks<CardsDrawnTriggeredEffectContext>(PromisedBlock)),
                    new RemoveStatusNode<CardsDrawnTriggeredEffectContext>(
                        CombatantTargetSelectors.Source, new StatusDefinitionId(PromisedBlock)),
                ])),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // "Lien X: at the end of the holder's turn, remove up to X remaining Block. The holder loses the same
    // amount of HP." Lien built up on an ENEMY stays — it punishes every Block that enemy raises for the rest
    // of the fight (user, 2026-10-02: it used to be reduced by what it took, and Lien came last in the family
    // bench). Lien the player takes on THEMSELVES (Mortgaged Aegis) still pays down: a permanent debt on the
    // player would turn a defensive card into a curse.
    //
    // min(Block, Lien) without a scratch value is the Bookworm problem again: whichever side is removed first
    // changes what the second read sees. Branching on which is smaller keeps every read on a value that has
    // not been touched yet.
    private static StatusData LienStatus() => Status(
        Lien, "Lien", StatusPolarity.Debuff,
        "At the end of its turn, this character loses up to X remaining Block and the same amount of HP. " +
        "Lien on an enemy never decays; on you it is reduced by what it took.",
        triggers: [Trigger(TurnEnded(ResolveLien<TurnEndedTriggeredEffectContext>(
            CombatantTargetSelectors.Source, cap: null)))]);

    // One complete Lien resolution on a holder: take up to `cap` (or all of it) of what the Lien can claim,
    // in Block and the same in HP. Only the player's own Lien is reduced by what it took.
    //
    // The claim is worked out first and written to a counter, because each of the three steps changes a value
    // the next would otherwise read — remove the Block and the claim shrinks under you. The counter is the
    // scratch value the effect language does not otherwise have, and it is what Usurer's Moon reads afterwards.
    public static IEffectNode<TContext> ResolveLien<TContext>(ICombatantTargetSelector holder, int? cap)
        where TContext : class
    {
        ICombatExpression<TContext, int> claim = new MinExpression<TContext>(
            new CombatantDefensivePoolExpression<TContext>(holder, StandardCombatIds.BlockDefensivePool),
            new CombatantStatusStacksExpression<TContext>(holder, new StatusDefinitionId(Lien)));

        if (cap is { } ceiling)
            claim = new MinExpression<TContext>(claim, new ConstantExpression<TContext>(ceiling));

        var taken = new CombatantCounterExpression<TContext>(holder, LienResolvedCounter);

        return new CausalSequenceEffectNode<TContext>(
        [
            new SetCombatantCounterNode<TContext>(holder, LienResolvedCounter, claim, relative: false),
            new ModifyDefensivePoolNode<TContext>(holder, StandardCombatIds.BlockDefensivePool, Negate(taken)),
            HpLoss<TContext>(holder, taken),
            new ConditionalEffectNode<TContext>(
                Wears<TContext>(holder, ApplicantMarker),
                new ModifyStatusStacksNode<TContext>(holder, new StatusDefinitionId(Lien), Negate(taken))),
            // Citation half again (user, 2026-10-02): 1 per 3 Block became 1 per 2; the upgrade's 1 per 2 became
            // 3 per 4.
            UsurersMoonCitation<TContext>(holder, taken, citations: 1, perBlock: 2, moon: UsurersMoon),
            UsurersMoonCitation<TContext>(holder, taken, citations: 3, perBlock: 4, moon: UsurersMoonPlus),

            // Debt Ouroboros: a resolved claim renews itself at half, rounded down, at most 4.
            new ConditionalEffectNode<TContext>(
                new OrExpression<TContext>(
                    Present<TContext>(GeneralWax.DebtOuroboros),
                    Present<TContext>(GeneralWax.DebtOuroboros + "+")),
                new ApplyStatusNode<TContext>(holder, new StatusDefinitionId(Lien),
                    new MinExpression<TContext>(
                        new DivideExpression<TContext>(taken, new ConstantExpression<TContext>(2)),
                        new ConstantExpression<TContext>(4)))),
        ]);
    }

    // "Whenever Lien removes Block from an enemy, apply 1 Citation for every N Block removed, maximum 3 per
    // resolution." Asked inside the resolution, because only the resolution knows how much it took.
    private static IEffectNode<TContext> UsurersMoonCitation<TContext>(
        ICombatantTargetSelector holder, ICombatExpression<TContext, int> taken, int citations, int perBlock, string moon)
        where TContext : class =>
        new ConditionalEffectNode<TContext>(
            new AndExpression<TContext>(
                new ComparisonExpression<TContext>(
                    new CountTargetsExpression<TContext>(
                        CombatantTargetSelectors.WithStatus(
                            CombatantTargetSelectors.AllCombatants, new StatusDefinitionId(moon))),
                    ComparisonOperator.Greater, new ConstantExpression<TContext>(0)),
                // Only what the Lien took off an ENEMY counts; the applicant's own Liens pay nothing.
                new NotExpression<TContext>(
                    new TargetHasStatusExpression<TContext>(holder, new StatusDefinitionId(ApplicantMarker)))),
            new ApplyStatusNode<TContext>(holder, new StatusDefinitionId(Citation),
                new MinExpression<TContext>(
                    new DivideExpression<TContext>(
                        new MultiplyExpression<TContext>(taken, new ConstantExpression<TContext>(citations)),
                        new ConstantExpression<TContext>(perBlock)),
                    new ConstantExpression<TContext>(UsurersMoonMax))));

    public const int UsurersMoonMax = 5;

    // "Citation X: after the holder resolves a NON-DAMAGING action, it loses X HP. Then remove 1 Citation."
    //
    // What counts as damaging is the design's wording and the engine's answer both: at least one ordinary hit
    // landed on the other side, whether or not Block soaked it. Utility, guarding, healing and summoning are
    // not; nor is a status ticking, which is not an action at all. One action asks the question once, however
    // many sub-effects it contained.
    private static StatusData CitationStatus() => Status(
        Citation, "Citation", StatusPolarity.Debuff,
        "After this character takes a non-damaging action, it loses HP equal to its Citation, then loses 1 Citation.",
        triggers:
        [
            Trigger(new EffectProgram<ActionResolvedTriggeredEffectContext>(
                new ConditionalEffectNode<ActionResolvedTriggeredEffectContext>(
                    new NotExpression<ActionResolvedTriggeredEffectContext>(
                        new ActionDealtDamageExpression<ActionResolvedTriggeredEffectContext>()),
                    new CausalSequenceEffectNode<ActionResolvedTriggeredEffectContext>(
                    [
                        HpLoss<ActionResolvedTriggeredEffectContext>(
                            CombatantTargetSelectors.Source, Stacks<ActionResolvedTriggeredEffectContext>(Citation)),

                        // Standing Citation: the first trigger on each enemy every turn costs no stack. Asked
                        // here because only this trigger knows it is about to spend one; the latch is per
                        // bearer, so "each enemy" is per enemy, and it is cleared at that enemy's turn start.
                        new ConditionalEffectNode<ActionResolvedTriggeredEffectContext>(
                            new AndExpression<ActionResolvedTriggeredEffectContext>(
                                new ComparisonExpression<ActionResolvedTriggeredEffectContext>(
                                    new CountTargetsExpression<ActionResolvedTriggeredEffectContext>(
                                        CombatantTargetSelectors.WithStatus(
                                            CombatantTargetSelectors.AllCombatants,
                                            new StatusDefinitionId(StandingCitation))),
                                    ComparisonOperator.Greater,
                                    new ConstantExpression<ActionResolvedTriggeredEffectContext>(0)),
                                new ComparisonExpression<ActionResolvedTriggeredEffectContext>(
                                    new CombatantCounterExpression<ActionResolvedTriggeredEffectContext>(
                                        CombatantTargetSelectors.Source, StandingCitationSpared),
                                    ComparisonOperator.Equal,
                                    new ConstantExpression<ActionResolvedTriggeredEffectContext>(0))),
                            new SetCombatantCounterNode<ActionResolvedTriggeredEffectContext>(
                                CombatantTargetSelectors.Source, StandingCitationSpared,
                                new ConstantExpression<ActionResolvedTriggeredEffectContext>(1), relative: false),
                            @else: Spend<ActionResolvedTriggeredEffectContext>(Citation, 1)),
                    ]))),
                nameof(TriggerEvent.ActionResolved)),

            // The sparing is per turn, per bearer.
            Trigger(new EffectProgram<TurnStartedTriggeredEffectContext>(
                new SetCombatantCounterNode<TurnStartedTriggeredEffectContext>(
                    CombatantTargetSelectors.Source, StandingCitationSpared,
                    new ConstantExpression<TurnStartedTriggeredEffectContext>(0), relative: false)),
                nameof(TriggerEvent.TurnStarted)),
        ]);

    // "Blood Ink X: whenever another Status on the holder loses one or more stacks in a single Status-change
    // event, the holder loses X HP. Then remove 1 Blood Ink."
    //
    // Three separate readings had to be expressible, and all three are now: the event's DELTA (only a loss
    // counts, so the sign matters), WHICH status moved (never its own — an expression, not a filter, because a
    // trigger filter that excluded itself would change every status already authored), and the last-stack
    // case. A status whose final stack is spent raises StatusExpired, not StatusStacksChanged, so both events
    // carry the same body; expiry is unconditionally a loss.
    private static StatusData BloodInkStatus()
    {
        IEffectNode<TContext> Bleed<TContext>(ICombatantTargetSelector holder) where TContext : class =>
            new SequenceEffectNode<TContext>(
            [
                HpLoss<TContext>(holder, StacksOn<TContext>(holder, BloodInk)),
                new ModifyStatusStacksNode<TContext>(holder, new StatusDefinitionId(BloodInk),
                    new ConstantExpression<TContext>(-1)),
            ]);

        return Status(
            BloodInk, "Blood Ink", StatusPolarity.Debuff,
            "Whenever another status on this character loses stacks, it loses HP equal to Blood Ink, then loses " +
            "1 Blood Ink.",
            triggers:
            [
                Trigger(new EffectProgram<StatusStacksChangedTriggeredEffectContext>(
                    new ConditionalEffectNode<StatusStacksChangedTriggeredEffectContext>(
                        new AndExpression<StatusStacksChangedTriggeredEffectContext>(
                            new NotExpression<StatusStacksChangedTriggeredEffectContext>(
                                new TriggerEventStatusIsExpression<StatusStacksChangedTriggeredEffectContext>(
                                    new StatusDefinitionId(BloodInk))),
                            new ComparisonExpression<StatusStacksChangedTriggeredEffectContext>(
                                new EventAmountExpression<StatusStacksChangedTriggeredEffectContext>(),
                                ComparisonOperator.Less,
                                new ConstantExpression<StatusStacksChangedTriggeredEffectContext>(0))),
                        Bleed<StatusStacksChangedTriggeredEffectContext>(CombatantTargetSelectors.Source))),
                    nameof(TriggerEvent.StatusStacksChanged)),

                // The expiry branch has to watch the whole fight. A bearer-scoped StatusExpired trigger asks
                // whether the status that expired IS this one — which is the opposite question: Blood Ink
                // answers every OTHER status running out. So the rule is fight-scoped and re-states its own
                // gate: the combatant it expired on must be wearing Blood Ink.
                new StatusTriggerData(
                    nameof(TriggerEvent.StatusExpired),
                    Serialize(new EffectProgram<StatusExpiredTriggeredEffectContext>(
                        new ConditionalEffectNode<StatusExpiredTriggeredEffectContext>(
                            new AndExpression<StatusExpiredTriggeredEffectContext>(
                                new NotExpression<StatusExpiredTriggeredEffectContext>(
                                    new TriggerEventStatusIsExpression<StatusExpiredTriggeredEffectContext>(
                                        new StatusDefinitionId(BloodInk))),
                                Wears<StatusExpiredTriggeredEffectContext>(
                                    CombatantTargetSelectors.EventTarget, BloodInk)),
                            Bleed<StatusExpiredTriggeredEffectContext>(CombatantTargetSelectors.EventTarget)))),
                    StatusTriggerScope.Anywhere),
            ]);
    }

    // "Ward Wax X: at the start of your turn, gain X Block. After the enemy turn, lose 1 Ward Wax if you took
    // no unblocked Attack damage, or 2 if you took any."
    //
    // "Unblocked Attack damage" is counted on the bearer as it happens — the damage event reports what reached
    // HP, and the ordinary-hit kind is what separates an attack from a Paperwork tick. The count is read and
    // cleared at the END OF THE ROUND, which is the first moment after the enemy turn that every combatant has
    // acted; the accelerated loss therefore happens once per enemy turn however many hits landed.
    private static ICombatExpression<TContext, bool> Votive<TContext>() where TContext : class =>
        new OrExpression<TContext>(
            Present<TContext>(GeneralWax.VotiveCovenant), Present<TContext>(GeneralWax.VotiveCovenant + "+"));

    private static StatusData WardWaxStatus()
    {
        // The wax paying for the enemy turn is a fade like any other, so it asks Act IV's one fading point:
        // a preserved bearer spends an Embalmed instead and keeps the wax.
        IEffectNode<TContext> Decay<TContext>(int amount) where TContext : class =>
            ActFour.Fade<TContext>(CombatantTargetSelectors.IterationTarget, WardWax, amount, negative: false);

        var struck = new CombatantCounterExpression<RoundEndedTriggeredEffectContext>(
            CombatantTargetSelectors.IterationTarget, StruckThisRoundCounter);

        return Status(
            WardWax, "Ward Wax", StatusPolarity.Buff,
            "At the start of your turn, gain Block equal to Ward Wax. After the enemy turn it loses 1 stack, " +
            "or 2 if any attack got through.",
            triggers:
            [
                // AFTER the draw, not at the turn start: a combatant's Block is cleared at its own turn start
                // once its triggers have run, so a guard granted there would be swept away before it could be
                // used. CardsDrawn is the first moment of the turn that survives. (Consequence, recorded in
                // ADAPTATIONS: Ward Wax pays nothing to a bearer that does not draw, which suits a status the
                // design calls player-facing.)
                Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(
                    new CausalSequenceEffectNode<CardsDrawnTriggeredEffectContext>(
                    [
                        new GainBlockNode<CardsDrawnTriggeredEffectContext>(
                            CombatantTargetSelectors.Source, Stacks<CardsDrawnTriggeredEffectContext>(WardWax)),

                        // Candle Cathedral: the wax pays half again, rounded up.
                        Held<CardsDrawnTriggeredEffectContext>(ActIVRites.CandleCathedral,
                            new GainBlockNode<CardsDrawnTriggeredEffectContext>(
                                CombatantTargetSelectors.Source,
                                new DivideExpression<CardsDrawnTriggeredEffectContext>(
                                    new AddExpression<CardsDrawnTriggeredEffectContext>(
                                        Stacks<CardsDrawnTriggeredEffectContext>(WardWax),
                                        new ConstantExpression<CardsDrawnTriggeredEffectContext>(1)),
                                    new ConstantExpression<CardsDrawnTriggeredEffectContext>(2)))),
                    ])),
                    nameof(TriggerEvent.CardsDrawn)),

                // The round is over: pay the decay and forget the round's hits. Scoped to the whole fight,
                // because a round ending is nobody's own event; the loop finds every wearer.
                new StatusTriggerData(
                    nameof(TriggerEvent.RoundEnded),
                    Serialize(new EffectProgram<RoundEndedTriggeredEffectContext>(
                        new ForEachTargetEffectNode<RoundEndedTriggeredEffectContext>(
                            CombatantTargetSelectors.WithStatus(
                                CombatantTargetSelectors.AllCombatants, new StatusDefinitionId(WardWax)),
                            new SequenceEffectNode<RoundEndedTriggeredEffectContext>(
                            [
                                // Struck: 2, or 3 under Votive Covenant — unless the accelerated loss is
                                // suspended, when it is the ordinary 1. Not struck: 1, or none under Votive
                                // Covenant. (Until 2026-10-02 the Covenant was never read here: the card did
                                // nothing at all.)
                                new ConditionalEffectNode<RoundEndedTriggeredEffectContext>(
                                    new ComparisonExpression<RoundEndedTriggeredEffectContext>(
                                        struck, ComparisonOperator.Greater,
                                        new ConstantExpression<RoundEndedTriggeredEffectContext>(0)),
                                    new ConditionalEffectNode<RoundEndedTriggeredEffectContext>(
                                        // Candle Cathedral and Wax Reliquary suspend the accelerated loss.
                                        new OrExpression<RoundEndedTriggeredEffectContext>(
                                            new OrExpression<RoundEndedTriggeredEffectContext>(
                                                Present<RoundEndedTriggeredEffectContext>(ActIVRites.CandleCathedral),
                                                Present<RoundEndedTriggeredEffectContext>(ActIVRites.CandleCathedral + "+")),
                                            Present<RoundEndedTriggeredEffectContext>(GeneralWax.WaxReliquary)),
                                        Decay<RoundEndedTriggeredEffectContext>(1),
                                        new ConditionalEffectNode<RoundEndedTriggeredEffectContext>(
                                            Votive<RoundEndedTriggeredEffectContext>(),
                                            Decay<RoundEndedTriggeredEffectContext>(3),
                                            Decay<RoundEndedTriggeredEffectContext>(2))),
                                    new ConditionalEffectNode<RoundEndedTriggeredEffectContext>(
                                        new NotExpression<RoundEndedTriggeredEffectContext>(
                                            Votive<RoundEndedTriggeredEffectContext>()),
                                        Decay<RoundEndedTriggeredEffectContext>(1))),
                            ])))),
                    StatusTriggerScope.Anywhere),
            ]);
    }

    // The applicant marker: it says which combatant is the player — selectors are structural, so this is the
    // only way a rule can ask "did that happen to the player?" — and it keeps the record of what got through.
    //
    // The record lives here rather than on Ward Wax because several cards ask about the enemy turn just past
    // (Restitution Writ, Blood Testimony, Sealed Mantle) and must be able to ask whether or not the player
    // happens to be wearing anything. Counted as it happens, and rolled over when the round closes so the
    // figure is still there all through the turn that follows.
    private static StatusData ApplicantStatus() => new()
    {
        Id = ApplicantMarker,
        NameKey = "The Applicant",
        DescriptionKey = "You are the one this is all happening to.",
        Polarity = StatusPolarity.Neutral,
        StackingBehavior = StatusStackingBehavior.MergeWithExistingInstance,
        UsesStacks = true,
        Triggers =
        [
            // An ordinary hit that actually cost HP. The RECEIVER, not the source: in a damage event
            // "source" is whoever swung.
            Trigger(new EffectProgram<DamageReceivedTriggeredEffectContext>(
                new ConditionalEffectNode<DamageReceivedTriggeredEffectContext>(
                    new ComparisonExpression<DamageReceivedTriggeredEffectContext>(
                        new EventAmountExpression<DamageReceivedTriggeredEffectContext>(),
                        ComparisonOperator.Greater,
                        new ConstantExpression<DamageReceivedTriggeredEffectContext>(0)),
                    new CausalSequenceEffectNode<DamageReceivedTriggeredEffectContext>(
                    [
                        new SetCombatantCounterNode<DamageReceivedTriggeredEffectContext>(
                            CombatantTargetSelectors.EventTarget, StruckThisRoundCounter,
                            new EventAmountExpression<DamageReceivedTriggeredEffectContext>(), relative: true),
                        GuestRight<DamageReceivedTriggeredEffectContext>(),
                        WaxIndemnity<DamageReceivedTriggeredEffectContext>(),
                    ]))),
                nameof(TriggerEvent.DamageTaken)),

            // Censure's pay (playtest feedback 2, F): each refusal by the player's Censure promises 2 Block for
            // the next turn. Kept HERE, on the one status only the player wears, rather than on Censure: a
            // Censure on an enemy would hear the same refusal and pay it twice.
            new StatusTriggerData(
                nameof(TriggerEvent.StatusApplicationPrevented),
                Serialize(new EffectProgram<StatusApplicationBlockedTriggeredEffectContext>(
                    new ConditionalEffectNode<StatusApplicationBlockedTriggeredEffectContext>(
                        new AndExpression<StatusApplicationBlockedTriggeredEffectContext>(
                            // In a refusal, "source" is the one who refused — the wearer of the Censure.
                            Wears<StatusApplicationBlockedTriggeredEffectContext>(CombatantTargetSelectors.Source, ApplicantMarker),
                            new TriggerEventPreventerIsExpression<StatusApplicationBlockedTriggeredEffectContext>(
                                new StatusDefinitionId(Censure))),
                        new ApplyStatusNode<StatusApplicationBlockedTriggeredEffectContext>(
                            CombatantTargetSelectors.Source, new StatusDefinitionId(PromisedBlock),
                            new ConstantExpression<StatusApplicationBlockedTriggeredEffectContext>(CensureBlock))))),
                StatusTriggerScope.Anywhere),

            // Guest Right's once-per-turn licence.
            Trigger(new EffectProgram<TurnStartedTriggeredEffectContext>(
                new SetCombatantCounterNode<TurnStartedTriggeredEffectContext>(
                    CombatantTargetSelectors.Source, BureaucratHistory.GuestRightUsed,
                    new ConstantExpression<TurnStartedTriggeredEffectContext>(0), relative: false)),
                nameof(TriggerEvent.TurnStarted)),

            // Who struck, and how often they have. Written on the ATTACKER, so "each time this enemy has
            // attacked" is per enemy; the applicant only does the writing, because it is the one status
            // present in every encounter and the record has to exist whether or not a card is asking yet.
            new StatusTriggerData(
                nameof(TriggerEvent.ActionResolved),
                Serialize(new EffectProgram<ActionResolvedTriggeredEffectContext>(
                    new ConditionalEffectNode<ActionResolvedTriggeredEffectContext>(
                        new AndExpression<ActionResolvedTriggeredEffectContext>(
                            new ActionDealtDamageExpression<ActionResolvedTriggeredEffectContext>(),
                            new NotExpression<ActionResolvedTriggeredEffectContext>(
                                new TargetHasStatusExpression<ActionResolvedTriggeredEffectContext>(
                                    CombatantTargetSelectors.Source, new StatusDefinitionId(ApplicantMarker)))),
                        new CausalSequenceEffectNode<ActionResolvedTriggeredEffectContext>(
                        [
                            new SetCombatantCounterNode<ActionResolvedTriggeredEffectContext>(
                                CombatantTargetSelectors.Source, BureaucratHistory.AttacksCounter,
                                new ConstantExpression<ActionResolvedTriggeredEffectContext>(1), relative: true),
                            new ApplyStatusNode<ActionResolvedTriggeredEffectContext>(
                                CombatantTargetSelectors.Source,
                                new StatusDefinitionId(BureaucratHistory.AttackedThisRound),
                                new ConstantExpression<ActionResolvedTriggeredEffectContext>(1)),
                        ])))),
                StatusTriggerScope.Anywhere),

            // The round is over: keep what it did, then start counting again. Fight-scoped, because a round
            // ending is nobody's own event.
            new StatusTriggerData(
                nameof(TriggerEvent.RoundEnded),
                Serialize(new EffectProgram<RoundEndedTriggeredEffectContext>(
                    new ForEachTargetEffectNode<RoundEndedTriggeredEffectContext>(
                        CombatantTargetSelectors.WithStatus(
                            CombatantTargetSelectors.AllCombatants, new StatusDefinitionId(ApplicantMarker)),
                        new CausalSequenceEffectNode<RoundEndedTriggeredEffectContext>(
                        [
                            new SetCombatantCounterNode<RoundEndedTriggeredEffectContext>(
                                CombatantTargetSelectors.IterationTarget, StruckLastRoundCounter,
                                new CombatantCounterExpression<RoundEndedTriggeredEffectContext>(
                                    CombatantTargetSelectors.IterationTarget, StruckThisRoundCounter),
                                relative: false),
                            new SetCombatantCounterNode<RoundEndedTriggeredEffectContext>(
                                CombatantTargetSelectors.IterationTarget, StruckThisRoundCounter,
                                new ConstantExpression<RoundEndedTriggeredEffectContext>(0), relative: false),
                        ])))),
                StatusTriggerScope.Anywhere),

            // …and the same rollover for who attacked: last round's marks are cleared, this round's become
            // last round's. Two passes, because a combatant may be in either set or both.
            new StatusTriggerData(
                nameof(TriggerEvent.RoundEnded),
                Serialize(new EffectProgram<RoundEndedTriggeredEffectContext>(
                    new CausalSequenceEffectNode<RoundEndedTriggeredEffectContext>(
                    [
                        new ForEachTargetEffectNode<RoundEndedTriggeredEffectContext>(
                            CombatantTargetSelectors.WithStatus(CombatantTargetSelectors.AllCombatants,
                                new StatusDefinitionId(BureaucratHistory.AttackedLastRound)),
                            new RemoveStatusNode<RoundEndedTriggeredEffectContext>(
                                CombatantTargetSelectors.IterationTarget,
                                new StatusDefinitionId(BureaucratHistory.AttackedLastRound))),
                        new ForEachTargetEffectNode<RoundEndedTriggeredEffectContext>(
                            CombatantTargetSelectors.WithStatus(CombatantTargetSelectors.AllCombatants,
                                new StatusDefinitionId(BureaucratHistory.AttackedThisRound)),
                            new CausalSequenceEffectNode<RoundEndedTriggeredEffectContext>(
                            [
                                new ApplyStatusNode<RoundEndedTriggeredEffectContext>(
                                    CombatantTargetSelectors.IterationTarget,
                                    new StatusDefinitionId(BureaucratHistory.AttackedLastRound),
                                    new ConstantExpression<RoundEndedTriggeredEffectContext>(1)),
                                new RemoveStatusNode<RoundEndedTriggeredEffectContext>(
                                    CombatantTargetSelectors.IterationTarget,
                                    new StatusDefinitionId(BureaucratHistory.AttackedThisRound)),
                            ])),
                    ]))),
                StatusTriggerScope.Anywhere),

            // The general pool's listeners (GeneralPoolRules): every hero wears this, whoever they are.
            .. GeneralPoolRules.ApplicantTriggers(),
        ],
    };

    // ── shared authoring helpers ──────────────────────────────────────────────────────────────────────────

    // HP loss, not damage: DamageOverTime so no Direct-restricted modifier reshapes it, ignoring Block because
    // every status in this file says it does.
    private static IEffectNode<TContext> HpLoss<TContext>(
        ICombatantTargetSelector who, ICombatExpression<TContext, int> amount) where TContext : class =>
        new DealDamageNode<TContext>(who, amount, ignoresBlock: true, kind: DamageKind.DamageOverTime);

    private static CombatantStatusStacksExpression<TContext> Stacks<TContext>(string statusId)
        where TContext : class =>
        StacksOn<TContext>(CombatantTargetSelectors.Source, statusId);

    private static CombatantStatusStacksExpression<TContext> StacksOn<TContext>(
        ICombatantTargetSelector who, string statusId) where TContext : class =>
        new(who, new StatusDefinitionId(statusId));

    private static ICombatExpression<TContext, int> Negate<TContext>(ICombatExpression<TContext, int> amount)
        where TContext : class =>
        new SubtractExpression<TContext>(new ConstantExpression<TContext>(0), amount);

    private static IEffectNode<TContext> Spend<TContext>(string statusId, int amount) where TContext : class =>
        new ModifyStatusStacksNode<TContext>(
            CombatantTargetSelectors.Source, new StatusDefinitionId(statusId),
            new ConstantExpression<TContext>(-amount));

    private static ICombatExpression<TContext, bool> Wears<TContext>(ICombatantTargetSelector who, string statusId)
        where TContext : class =>
        new TargetHasStatusExpression<TContext>(who, new StatusDefinitionId(statusId));

    private static EffectProgram<TurnEndedTriggeredEffectContext> TurnEnded(
        IEffectNode<TurnEndedTriggeredEffectContext> body) => new(body);

    private static StatusTriggerData Trigger(
        EffectProgram<TurnEndedTriggeredEffectContext> program) =>
        new(nameof(TriggerEvent.TurnEnded), Serialize(program));

    private static StatusTriggerData Trigger<TContext>(EffectProgram<TContext> program, string trigger)
        where TContext : class =>
        new(trigger, Serialize(TheOpeningHand.For(program, trigger)));

    private static JsonElement Serialize<TContext>(EffectProgram<TContext> program) where TContext : class =>
        JsonSerializer.SerializeToElement(program, CombatJson.CreateOptions<TContext>());

    private static StatusData Status(
        string id, string name, StatusPolarity polarity, string description,
        IReadOnlyList<PassiveModifierData>? passives = null,
        IReadOnlyList<StatusTriggerData>? triggers = null,
        StatusPreventionData? prevention = null) => new()
        {
            Id = id,
            NameKey = name,
            DescriptionKey = description,
            Polarity = polarity,
            StackingBehavior = StatusStackingBehavior.MergeWithExistingInstance,
            UsesStacks = true,
            Tags = [],
            PassiveModifiers = passives ?? [],
            Triggers = triggers ?? [],
            Prevention = prevention,
        };
}
