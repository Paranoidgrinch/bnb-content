using RogueDeck.Core.Combat;
using RogueDeck.Run;
using RogueDeck.Scenario.Authoring;
using BnbContent.Converter.Cards;

namespace BnbContent.Converter.Relics;

// Shared shape and builders for the final relic pools.
//
// A relic has two faces. Between fights it is a set of RUN programs — gold, healing, upgrades, things that
// happen when a node is entered or a combat resolves. Inside a fight it is a RULE, and the way to put a rule
// into every fight is to hand the player a hidden status when the fight opens: the status carries the rule,
// exactly as a Rite card's status does. So `Combat(...)` takes the same StatusData the card pools build, and
// the relic's run program is just "apply it at the start of every combat".
//
// The pools never mix. Which pool a relic belongs to decides where it can be found, and the design is
// explicit that a Boss or Event relic must never turn up in a shop or a treasure chest.
//
// ELITE and MIMIC are ours, added after the four the master names. An Elite relic belongs to ONE elite
// encounter and is granted for beating it — the same wall as a Boss relic, but one relic instead of a
// forced 1-of-3, because an elite is a body with a lesson rather than an act's final examination. The Mimic
// pool holds a single relic in four grades, one per act, and a later grade replaces the one already held.
public static class RelicAuthoring
{
    public enum Pool { Normal, Shop, Event, Boss, Elite, Mimic }

    public enum Rarity { Common, Uncommon, Rare, Boss, Shop, Event, Elite, Mimic }

    // Who may be offered it. A character's own are only eligible while that character is played.
    public enum Eligibility { General, Bureaucrat, HedgeWitch, Apprentice, Lieutenant, We }

    public sealed record BnbRelic(
        string Id,
        string Name,
        string Text,
        Pool Pool,
        Rarity Rarity = Rarity.Common,
        Eligibility Eligibility = Eligibility.General,
        // What happens the moment it is picked up (gold, healing, a card removed…). The engine has no
        // per-relic pickup hook, so these are bundled into every place that GRANTS the relic.
        IReadOnlyList<IRunEffectRequest>? Pickup = null,
        // What it does between fights.
        IReadOnlyList<ITriggeredRunEffectDefinition>? RunPrograms = null,
        // The rule it puts into every fight, as the status that carries it.
        StatusData? CombatRule = null,
        // Which Act's boss gives it (Boss pool only), for the source index.
        string? Source = null,
        // What is simply TRUE about a shop or a reward while the relic is worn. These are not reactions — the
        // shop asks what the player is carrying as it prices its shelf and stocks it, and a reward asks as it
        // is being built — so a discount cannot miss its moment the way a trigger can.
        IReadOnlyList<ShopPriceRule>? ShopPrices = null,
        IReadOnlyList<ShopStockGrant>? ShopStock = null,
        IReadOnlyList<ShopService>? ShopServices = null,
        IReadOnlyList<ShopCreditSource>? ShopCredit = null,
        IReadOnlyList<ShopDebtTerms>? ShopDebt = null,
        IReadOnlyList<IRewardRule>? RewardRules = null)
    {
        public RelicData Compile() => new()
        {
            Id = Id,
            DisplayName = Name,
            RunPrograms = CombatRule is { } rule
                ? [.. RunPrograms ?? [], Converter.Openings.EveryCombat(
                    new CombatNodeModel("applyStatus", "source", CombatAmountSpec.FromConst(1),
                        StatusId: rule.Id))]
                : RunPrograms ?? [],
            ShopPriceRules = ShopPrices,
            ShopStockGrants = ShopStock,
            ShopServices = ShopServices,
            ShopCreditSources = ShopCredit,
            ShopDebtTerms = ShopDebt,
            RewardRules = RewardRules,
        };
    }

    // ── builders ──────────────────────────────────────────────────────────────────────────────────────────

    public static BnbRelic Normal(
        string id, string name, Rarity rarity, string text,
        Eligibility eligibility = Eligibility.General,
        IReadOnlyList<IRunEffectRequest>? pickup = null,
        IReadOnlyList<ITriggeredRunEffectDefinition>? runPrograms = null,
        StatusData? combatRule = null) =>
        new(id, name, text, Pool.Normal, rarity, eligibility, pickup, runPrograms, combatRule);

    public static BnbRelic Shop(
        string id, string name, string text,
        Eligibility eligibility = Eligibility.General,
        IReadOnlyList<IRunEffectRequest>? pickup = null,
        IReadOnlyList<ITriggeredRunEffectDefinition>? runPrograms = null,
        StatusData? combatRule = null,
        IReadOnlyList<ShopPriceRule>? shopPrices = null,
        IReadOnlyList<ShopStockGrant>? shopStock = null,
        IReadOnlyList<ShopService>? shopServices = null,
        IReadOnlyList<ShopCreditSource>? shopCredit = null,
        IReadOnlyList<ShopDebtTerms>? shopDebt = null,
        IReadOnlyList<IRewardRule>? rewardRules = null) =>
        new(id, name, text, Pool.Shop, Rarity.Shop, eligibility, pickup, runPrograms, combatRule,
            Source: null,
            ShopPrices: shopPrices, ShopStock: shopStock, ShopServices: shopServices,
            ShopCredit: shopCredit, ShopDebt: shopDebt, RewardRules: rewardRules);

    public static BnbRelic Event(
        string id, string name, string source, string text,
        IReadOnlyList<IRunEffectRequest>? pickup = null,
        IReadOnlyList<ITriggeredRunEffectDefinition>? runPrograms = null,
        StatusData? combatRule = null) =>
        new(id, name, text, Pool.Event, Rarity.Event, Eligibility.General, pickup, runPrograms, combatRule,
            Source: source);

    public static BnbRelic Boss(
        string id, string name, string source, string text,
        IReadOnlyList<IRunEffectRequest>? pickup = null,
        IReadOnlyList<ITriggeredRunEffectDefinition>? runPrograms = null,
        StatusData? combatRule = null) =>
        new(id, name, text, Pool.Boss, Rarity.Boss, Eligibility.General, pickup, runPrograms, combatRule,
            Source: source);

    // `source` is the ELITE ENCOUNTER ID this relic is bound to, not prose: the map reads it to build that
    // encounter's own victory reward, so a typo is a conversion error rather than a relic nobody can win.
    public static BnbRelic Elite(
        string id, string name, string source, string text,
        IReadOnlyList<IRunEffectRequest>? pickup = null,
        IReadOnlyList<ITriggeredRunEffectDefinition>? runPrograms = null,
        StatusData? combatRule = null,
        IReadOnlyList<ShopService>? shopServices = null,
        IReadOnlyList<IRewardRule>? rewardRules = null) =>
        new(id, name, text, Pool.Elite, Rarity.Elite, Eligibility.General, pickup, runPrograms, combatRule,
            Source: source, ShopServices: shopServices, RewardRules: rewardRules);

    // `source` is the ACT NUMBER as a string ("1".."4") — which act's mimic hands this grade over.
    public static BnbRelic Mimic(
        string id, string name, string source, string text,
        IReadOnlyList<IRunEffectRequest>? pickup = null,
        IReadOnlyList<ITriggeredRunEffectDefinition>? runPrograms = null,
        StatusData? combatRule = null) =>
        new(id, name, text, Pool.Mimic, Rarity.Mimic, Eligibility.General, pickup, runPrograms, combatRule,
            Source: source);

    // ── run-program shorthands ────────────────────────────────────────────────────────────────────────────

    public static ITriggeredRunEffectDefinition AfterEveryVictory(params IRunEffectRequest[] effects) =>
        RunPrograms.When<CombatResolvedRunEvent>(
            new EventBoolValueExpression(RunEventFields.CombatVictory), effects);

    // "Every victory pays" for a relic that can be WON: the reward is taken before the fight's CombatResolved is
    // heard, so the plain program paid for the very victory that granted the relic (run review 2026-11-25: the
    // Throat Coin's +10 Gold off the Frog that gave it). The pickup marks the relic new (FreshFromThisFight), the
    // next room clears the mark, and a victory pays only without it.
    public static RunFlagId FreshFlag(string relicId) => new($"{relicId}.fresh");

    public static IRunEffectRequest FreshFromThisFight(string relicId) => new SetFlagRunEffect(FreshFlag(relicId), true);

    public static ITriggeredRunEffectDefinition[] AfterEveryVictoryHeld(string relicId, params IRunEffectRequest[] effects) =>
    [
        RunPrograms.On<NodeEnteredRunEvent>([new SetFlagRunEffect(FreshFlag(relicId), false)]),
        RunPrograms.When<CombatResolvedRunEvent>(
            RunExpr.And(new EventBoolValueExpression(RunEventFields.CombatVictory),
                RunExpr.Not(RunExpr.Flag(FreshFlag(relicId)))),
            effects),
    ];

    public static ITriggeredRunEffectDefinition OnPurchase(params IRunEffectRequest[] effects) =>
        RunPrograms.On<ShopItemPurchasedRunEvent>(effects);

    public static ITriggeredRunEffectDefinition OnEveryNode(params IRunEffectRequest[] effects) =>
        RunPrograms.On<NodeEnteredRunEvent>(effects);

    public static IRunEffectRequest Gold(int amount) =>
        new ChangeResourceRunEffect(StandardRunIds.Gold, amount);

    public static IRunEffectRequest Heal(int amount) => new HealRunEffect(amount);

    public static IRunEffectRequest MaxHealth(int amount) => new ChangeMaxHealthRunEffect(amount);

    // ── the combat rule a relic installs ──────────────────────────────────────────────────────────────────

    // A relic's in-combat rule, as the status that carries it. Neutral and unremarkable on purpose: it is the
    // relic being present, not something done to the player, so nothing that cleanses or refuses statuses
    // should touch it.
    public static StatusData Rule(
        string id, string name, string description, IReadOnlyList<StatusTriggerData> triggers,
        IReadOnlyList<PassiveModifierData>? passives = null,
        IReadOnlyList<string>? tags = null) => new()
        {
            Id = id,
            NameKey = name,
            DescriptionKey = description,
            Polarity = StatusPolarity.Neutral,
            StackingBehavior = StatusStackingBehavior.MergeWithExistingInstance,
            UsesStacks = true,
            Tags = tags ?? [],
            PassiveModifiers = passives ?? [],
            Triggers = triggers,
        };
}
