using RogueDeck.Core.Combat;
using RogueDeck.Sandbox.Composition;
using RogueDeck.Scenario.Authoring;
using static BnbContent.Converter.Lieutenant.Statuses;
using CD = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.CardsDrawnTriggeredEffectContext>;
using DN = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.CombatantDownedTriggeredEffectContext>;
using DR = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.DamageReceivedTriggeredEffectContext>;
using SL = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.SegmentMomentTriggeredEffectContext>;
using TE = BnbContent.Converter.Lieutenant.N<RogueDeck.Core.Combat.TurnEndedTriggeredEffectContext>;

namespace BnbContent.Converter.We;

// The statuses his Rites leave on him (we_master.md §4). A Rite's card installs its status; a Rite whose upgrade
// changes a number installs its "+" status instead, and every rule counts its own stacks, so a second copy works
// twice. Feed-side rites (Full Belly, Insatiable, Vein of the World) and the bat count (Thousand Wings) are read where
// a Feed or a count happens (WeKeywords); Dense Swarm is kept in step with his bats by the bats status.
public static class WeRites
{
    public const string FullBelly = "we_rite_full_belly";
    public const string FullBellyPlus = "we_rite_full_belly+";
    public const string RedHarvest = "we_rite_red_harvest";
    public const string RedHarvestPlus = "we_rite_red_harvest+";
    public const string Insatiable = "we_rite_insatiable";
    public const string VeinOfTheWorld = "we_rite_vein_of_the_world";
    public const string VeinOfTheWorldPlus = "we_rite_vein_of_the_world+";
    public const string DenseSwarm = "we_rite_dense_swarm";
    public const string DenseSwarmPlus = "we_rite_dense_swarm+";
    public const string DenseBonus = "we_dense_bonus";
    public const string ManyEyes = "we_rite_many_eyes";
    public const string ManyEyesPlus = "we_rite_many_eyes+";
    public const string ThousandWings = "we_rite_thousand_wings";
    public const string ThousandWingsPlus = "we_rite_thousand_wings+";
    public const string SwarmOfTheDeadGod = "we_rite_swarm_of_the_dead_god";
    public const string SwarmOfTheDeadGodPlus = "we_rite_swarm_of_the_dead_god+";
    public const string FiredClay = "we_rite_fired_clay";
    public const string FiredClayPlus = "we_rite_fired_clay+";
    public const string MartyrsDue = "we_rite_martyrs_due";
    public const string MartyrsDuePlus = "we_rite_martyrs_due+";
    public const string SlaughteredGod = "we_rite_the_slaughtered_god";
    public const string SlaughteredGodPlus = "we_rite_the_slaughtered_god+";
    public const string HeartDrum = "we_rite_heart_drum";
    public const string HeartDrumPlus = "we_rite_heart_drum+";
    public const string HeartDrumDrawn = "we_heart_drum_drawn";
    public const string StrikeAgainstTheGods = "we_rite_strike_against_the_gods";
    public const string LentToTheClay = "we_rite_lent_to_the_clay";
    public const string LentToTheClayPlus = "we_rite_lent_to_the_clay+";
    public const string RestlessDead = "we_rite_restless_dead";
    public const string RestlessDeadPlus = "we_rite_restless_dead+";
    public const string GhostInTheClay = "we_rite_the_ghost_in_the_clay";
    public const string GhostInTheClayPlus = "we_rite_the_ghost_in_the_clay+";
    public const string HouseOfDust = "we_rite_house_of_dust";
    public const string HouseOfDustPlus = "we_rite_house_of_dust+";
    public const string ClothedLikeBirds = "we_rite_clothed_like_birds";
    public const string ClothedLikeBirdsPlus = "we_rite_clothed_like_birds+";
    public const string GhostRemains = "we_rite_the_ghost_remains";

    private static ICombatantTargetSelector Self => CombatantTargetSelectors.Source;
    private static ICombatantTargetSelector Hurt => WeKeywords.Hurt;
    private static ICombatantTargetSelector It => CombatantTargetSelectors.IterationTarget;
    private static ICombatantTargetSelector Enemies => CombatantTargetSelectors.AllEnemiesOfSource;

    private static StatusData Rite(string id, string name, string description,
        IReadOnlyList<StatusTriggerData>? triggers = null, IReadOnlyList<PassiveModifierData>? passives = null) =>
        Status(id, name, StatusPolarity.Buff, description, triggers: triggers, passives: passives);

    private static ICombatExpression<T, int> Living<T>() where T : class => new SegmentsValueExpression<T>(SegmentField.Living);
    private static ICombatExpression<T, int> Missing<T>() where T : class => new SegmentsValueExpression<T>(SegmentField.Missing);

    // "Cards that count your bats count 2 more" (Thousand Wings) for a rule's own count.
    private static ICombatExpression<T, int> BatsCounted<T>() where T : class =>
        new AddExpression<T>(Living<T>(), new AddExpression<T>(
            new MultiplyExpression<T>(new CombatantStatusStacksExpression<T>(Self, new StatusDefinitionId(ThousandWings)), new ConstantExpression<T>(2)),
            new MultiplyExpression<T>(new CombatantStatusStacksExpression<T>(Self, new StatusDefinitionId(ThousandWingsPlus)), new ConstantExpression<T>(3))));

    private static IEffectNode<T> RandomEnemyHit<T>(ICombatExpression<T, int> amount) where T : class =>
        new RandomTargetSelectionNode<T>(Enemies, new ConstantExpression<T>(1), new DealDamageNode<T>(It, amount));

    // "Whenever you lose HP on your turn": a blow or a price that took HP while it is his turn.
    private static StatusTriggerData OnLostHpOnMyTurn(Func<IEffectNode<DamageReceivedTriggeredEffectContext>> body) =>
        On(TriggerEvent.DamageTaken, DR.If(
            DR.And(DR.AtLeast(DR.Counter(Hurt, WeKeywords.MyTurn), 1), DR.AtLeast(DR.Amount, 1)), body()));

    // ── Feed ─────────────────────────────────────────────────────────────────────────────────────────────────

    private static StatusData RedHarvestRite(string id, int feed) => Rite(id, "Red Harvest",
        $"Whenever an enemy dies, Feed {feed}.",
        triggers:
        [
            On(TriggerEvent.Downed, DN.If(
                DN.Not(DN.Wears(CombatantTargetSelectors.FirstTarget(CombatantTargetSelectors.SourceIncludingDowned),
                    Cards.Keywords.ApplicantMarker)),
                new RepeatEffectNode<CombatantDownedTriggeredEffectContext>(
                    new CombatantStatusStacksExpression<CombatantDownedTriggeredEffectContext>(WeKeywords.Him, new StatusDefinitionId(id)),
                    WeKeywords.FeedRule<CombatantDownedTriggeredEffectContext>(WeKeywords.Him, DN.C(feed)))),
                StatusTriggerScope.Anywhere),
        ]);

    // ── Swarm ────────────────────────────────────────────────────────────────────────────────────────────────

    // Dense Swarm's bonus while no bat is missing, carried by a status the bats keep in step (DenseBonus).
    public static IEffectNode<T> SyncDense<T>() where T : class
    {
        var bonus = new AddExpression<T>(
            new MultiplyExpression<T>(new CombatantStatusStacksExpression<T>(Self, new StatusDefinitionId(DenseSwarm)), new ConstantExpression<T>(2)),
            new MultiplyExpression<T>(new CombatantStatusStacksExpression<T>(Self, new StatusDefinitionId(DenseSwarmPlus)), new ConstantExpression<T>(3)));
        return new CausalSequenceEffectNode<T>(
        [
            new RemoveStatusNode<T>(Self, new StatusDefinitionId(DenseBonus)),
            new ConditionalEffectNode<T>(
                new AndExpression<T>(
                    new ComparisonExpression<T>(Missing<T>(), ComparisonOperator.Equal, new ConstantExpression<T>(0)),
                    new ComparisonExpression<T>(bonus, ComparisonOperator.Greater, new ConstantExpression<T>(0))),
                new ApplyStatusNode<T>(Self, new StatusDefinitionId(DenseBonus), bonus)),
        ]);
    }

    private static StatusData DenseBonusStatus() => Status(DenseBonus, "Dense Swarm", StatusPolarity.Buff,
        "While no bat is missing, your attacks deal this much more damage.",
        passives:
        [
            new PassiveModifierData(PassiveModifierPipeline.DamageDealt, PassiveModifierOperation.AddPerStack, 1,
                RestrictSourceCardTag: Cards.CardAuthoring.DeedTag),
        ]);

    private static StatusData DenseSwarmRite(string id, int bonus) => Rite(id, "Dense Swarm",
        $"While no bat is missing, your attacks deal {bonus} more damage.",
        triggers:
        [
            On(TriggerEvent.SegmentLost, SyncDense<SegmentMomentTriggeredEffectContext>()),
            On(TriggerEvent.SegmentRestored, SyncDense<SegmentMomentTriggeredEffectContext>()),
        ]);

    private static StatusData ManyEyesRite(string id, int block) => Rite(id, "Many Eyes",
        block == 0
            ? "At the start of your turn, if no bat is missing, draw 1 card."
            : $"At the start of your turn, if no bat is missing, draw 1 card and gain {block} Block.",
        triggers:
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(CD.If(
                CD.Is(Missing<CardsDrawnTriggeredEffectContext>(), 0),
                new RepeatEffectNode<CardsDrawnTriggeredEffectContext>(CD.Stacks(Self, id),
                    block == 0 ? CD.Draw(Self, 1) : CD.Seq(CD.Draw(Self, 1), CD.Block(Self, block))))),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    private static StatusData SwarmOfTheDeadGodRite(string id, bool block) => Rite(id, "Swarm of the Dead God",
        block
            ? "At the end of your turn, deal 1 damage to ALL enemies once for each bat, and gain 1 Block for each bat."
            : "At the end of your turn, deal 1 damage to ALL enemies once for each bat.",
        triggers:
        [
            On(TriggerEvent.TurnEnded, new RepeatEffectNode<TurnEndedTriggeredEffectContext>(TE.Stacks(Self, id), TE.Seq(
                new RepeatEffectNode<TurnEndedTriggeredEffectContext>(BatsCounted<TurnEndedTriggeredEffectContext>(),
                    TE.Each(Enemies, TE.Hit(It, TE.C(1)))),
                block ? TE.Block(Self, BatsCounted<TurnEndedTriggeredEffectContext>()) : TE.Nothing))),
        ]);

    // ── Clay ─────────────────────────────────────────────────────────────────────────────────────────────────

    private static StatusData FiredClayRite(string id, int block) => Rite(id, "Fired Clay",
        $"Whenever you lose HP on your turn, gain {block} Block.",
        triggers: [OnLostHpOnMyTurn(() => DR.Block(Hurt, DR.Times(DR.Stacks(Hurt, id), block)))]);

    private static StatusData MartyrsDueRite(string id, int damage) => Rite(id, "Martyr's Due",
        $"Whenever you lose HP on your turn, deal {damage} damage to a random enemy.",
        triggers:
        [
            OnLostHpOnMyTurn(() => new RepeatEffectNode<DamageReceivedTriggeredEffectContext>(DR.Stacks(Hurt, id),
                RandomEnemyHit(DR.C(damage)))),
        ]);

    private static StatusData SlaughteredGodRite(string id, bool draw) => Rite(id, "The Slaughtered God",
        draw
            ? "At the start of your turn, lose 3 HP, gain 1 Energy and draw 1 card."
            : "At the start of your turn, lose 3 HP and gain 1 Energy.",
        triggers:
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(new RepeatEffectNode<CardsDrawnTriggeredEffectContext>(
                CD.Stacks(Self, id), CD.Seq(
                    new DealDamageNode<CardsDrawnTriggeredEffectContext>(Self,
                        CD.Max(CD.C(0), CD.Minus(CD.C(3), CD.Stacks(Self, WeRelics.PottersWheel))),
                        ignoresBlock: true, kind: DamageKind.Cost),
                    CD.GainEnergy(Self, 1),
                    draw ? CD.Draw(Self, 1) : CD.Nothing))),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    private static StatusData HeartDrumRite(string id, int most) => Rite(id, "Heart Drum",
        $"Whenever you lose HP on your turn, draw 1 card (at most {most} each turn).",
        triggers:
        [
            OnLostHpOnMyTurn(() => DR.If(DR.Cmp(DR.Counter(Hurt, HeartDrumDrawn), ComparisonOperator.Less, DR.C(most)),
                DR.Seq(DR.Add(Hurt, HeartDrumDrawn, DR.C(1)), DR.Draw(Hurt, 1)))),
            On(TriggerEvent.TurnEnded, TE.Set(Self, HeartDrumDrawn, 0)),
        ]);

    private static StatusData StrikeAgainstTheGodsRite() => Rite(StrikeAgainstTheGods, "Strike Against the Gods",
        "Cards that make you lose HP cost 1 less.",
        passives:
        [
            new PassiveModifierData(PassiveModifierPipeline.CardCost, PassiveModifierOperation.AddPerStack, -1,
                RestrictDamageKind: null, RestrictSourceCardTag: WeKeywords.BloodPriceTag),
        ]);

    private static StatusData LentToTheClayRite(string id, int extra) => Rite(id, "Lent to the Clay",
        extra == 0
            ? "At the start of your turn, Feed the HP you lost during your last turn."
            : $"At the start of your turn, Feed the HP you lost during your last turn, plus {extra}.",
        triggers:
        [
            Trigger(new EffectProgram<CardsDrawnTriggeredEffectContext>(new RepeatEffectNode<CardsDrawnTriggeredEffectContext>(
                CD.Stacks(Self, id), CD.If(CD.AtLeast(CD.Counter(Self, WeKeywords.LostLastTurn), 1),
                    WeKeywords.FeedRule<CardsDrawnTriggeredEffectContext>(Self,
                        CD.Plus(CD.Counter(Self, WeKeywords.LostLastTurn), CD.C(extra)))))),
                nameof(TriggerEvent.CardsDrawn)),
        ]);

    // ── Shades ───────────────────────────────────────────────────────────────────────────────────────────────

    private static StatusData RestlessDeadRite(string id, int damage) => Rite(id, "Restless Dead",
        $"Whenever a bat dies, deal {damage} damage to ALL enemies.",
        triggers:
        [
            On(TriggerEvent.SegmentLost, new RepeatEffectNode<SegmentMomentTriggeredEffectContext>(
                SL.Times(SL.Stacks(Self, id), 1),
                SL.Each(Enemies, SL.Hit(It, SL.Times(SL.Amount, damage))))),
        ]);

    private static StatusData GhostInTheClayRite(string id, int block) => Rite(id, "The Ghost in the Clay",
        $"At the end of your turn, spend 1 Shade to gain {block} Block.",
        triggers:
        [
            On(TriggerEvent.TurnEnded, new RepeatEffectNode<TurnEndedTriggeredEffectContext>(TE.Stacks(Self, id),
                TE.If(TE.AtLeast(TE.Stacks(Self, WeKeywords.Shades), 1),
                    TE.Seq(TE.Adjust(Self, WeKeywords.Shades, TE.C(-1)), TE.Block(Self, block))))),
        ]);

    private static StatusData HouseOfDustRite(string id, int block) => Rite(id, "House of Dust",
        block == 0
            ? "Whenever a bat dies, gain 1 more Shade and draw 1 card."
            : $"Whenever a bat dies, gain 1 more Shade, draw 1 card and gain {block} Block.",
        triggers:
        [
            On(TriggerEvent.SegmentLost, new RepeatEffectNode<SegmentMomentTriggeredEffectContext>(
                SL.Times(SL.Stacks(Self, id), 1),
                new RepeatEffectNode<SegmentMomentTriggeredEffectContext>(SL.Amount, SL.Seq(
                    SL.Apply(Self, WeKeywords.Shades, 1),
                    SL.Draw(Self, 1),
                    block == 0 ? SL.Nothing : SL.Block(Self, block))))),
        ]);

    private static StatusData ClothedLikeBirdsRite(string id, int damage) => Rite(id, "Clothed Like Birds",
        $"At the end of your turn, deal {damage} damage to a random enemy for each missing bat.",
        triggers:
        [
            On(TriggerEvent.TurnEnded, new RepeatEffectNode<TurnEndedTriggeredEffectContext>(TE.Stacks(Self, id),
                new RepeatEffectNode<TurnEndedTriggeredEffectContext>(Missing<TurnEndedTriggeredEffectContext>(),
                    RandomEnemyHit(TE.C(damage))))),
        ]);

    private static StatusData GhostRemainsRite() => Rite(GhostRemains, "The Ghost Remains",
        "Dead bats still count for your draw.",
        passives:
        [
            new PassiveModifierData(PassiveModifierPipeline.TurnStartDraw, PassiveModifierOperation.AddFlat, 0,
                Priority: 0, RestrictDamageKind: null, SegmentMagnitude: SegmentMagnitude.SegmentMissing),
        ]);

    public static IReadOnlyList<StatusData> All() =>
    [
        Rite(FullBelly, "Full Belly", "Whenever you Feed at full HP, gain 2 Block."),
        Rite(FullBellyPlus, "Full Belly", "Whenever you Feed at full HP, gain 3 Block."),
        RedHarvestRite(RedHarvest, 5),
        RedHarvestRite(RedHarvestPlus, 8),
        Rite(Insatiable, "Insatiable", "Your Feed heals 1 more."),
        Rite(VeinOfTheWorld, "Vein of the World", "Whenever you Feed, deal that much damage to a random enemy."),
        Rite(VeinOfTheWorldPlus, "Vein of the World", "Whenever you Feed, deal that much damage to ALL enemies."),
        DenseSwarmRite(DenseSwarm, 2),
        DenseSwarmRite(DenseSwarmPlus, 3),
        DenseBonusStatus(),
        ManyEyesRite(ManyEyes, 0),
        ManyEyesRite(ManyEyesPlus, 3),
        Rite(ThousandWings, "Thousand Wings", "Cards that count your bats count 2 more."),
        Rite(ThousandWingsPlus, "Thousand Wings", "Cards that count your bats count 3 more."),
        SwarmOfTheDeadGodRite(SwarmOfTheDeadGod, block: false),
        SwarmOfTheDeadGodRite(SwarmOfTheDeadGodPlus, block: true),
        FiredClayRite(FiredClay, 2),
        FiredClayRite(FiredClayPlus, 3),
        MartyrsDueRite(MartyrsDue, 3),
        MartyrsDueRite(MartyrsDuePlus, 5),
        SlaughteredGodRite(SlaughteredGod, draw: false),
        SlaughteredGodRite(SlaughteredGodPlus, draw: true),
        HeartDrumRite(HeartDrum, 3),
        HeartDrumRite(HeartDrumPlus, 4),
        StrikeAgainstTheGodsRite(),
        LentToTheClayRite(LentToTheClay, 0),
        LentToTheClayRite(LentToTheClayPlus, 3),
        RestlessDeadRite(RestlessDead, 4),
        RestlessDeadRite(RestlessDeadPlus, 6),
        GhostInTheClayRite(GhostInTheClay, 8),
        GhostInTheClayRite(GhostInTheClayPlus, 11),
        HouseOfDustRite(HouseOfDust, 0),
        HouseOfDustRite(HouseOfDustPlus, 3),
        ClothedLikeBirdsRite(ClothedLikeBirds, 3),
        ClothedLikeBirdsRite(ClothedLikeBirdsPlus, 4),
        GhostRemainsRite(),
    ];
}
