using RogueDeck.Core.Combat;
using RogueDeck.Scenario.Authoring;
using BnbContent.Converter.Lieutenant;

namespace BnbContent.Converter.Witch;

// THE POT (hedge_witch_master.md v2 §2–§3, §9–§10): what happens when a card lands in it, and the boil.
//
// The cauldron status (WitchKeywords) hears every card that arrives in the pot — moved there by Into the Pot or a
// card, or MADE there (a Morsel) — and runs Entry: what pays per ingredient, then the boil once the pot's places
// reach its capacity. Written once, generic over the two trigger contexts.
//
// Two lessons from building it shape the boil:
//   • Cards that land in ONE step of a card (two Morsels of Bird in the Hand) are heard by two Entry programs that
//     run INTERLEAVED. So the boil is CLAIMED (an atomic latch stamped with the pot's generation): only one boil
//     per pot, and a card that arrived past the places waits in the pot for the next one.
//   • Nothing in the boil keeps a running count across the cards of one loop — the counts a loop writes are
//     settled only after it. The recipe is the FIRST cards of the pot by pile order (a loop with takeFirst marks
//     them), and everything after that is read by counting marks in the next step.
public static class WitchPot
{
    // Per-instance marks on cards in the pot, written as it boils.
    public const string InRecipe = "in_recipe";      // one of the places the Brew is made from
    public const string Boiled = "boiled";           // one of the pot's places (the recipe and False-Bottom's fourth)
    private const string Kept = "kept_in_the_pot";   // stays after the boil (Never Wash the Pot, Yesterday's Jar)
    private const string Carried = "carried_over";    // was kept by the last boil: alone, it never boils the pot again

    public const int Places = 3;

    // Counters on her.
    private static string WeightOf(string family) => "brew_w_" + family[4..];
    private const string WildFamily = "brew_wild_family";
    private const string Generation = "pot_generation";
    private const string BoilLatch = "pot_boil_claimed";

    // ── reads ─────────────────────────────────────────────────────────────────────────────────────────────

    private static ICombatExpression<T, int> InPot<T>(string? tag = null, string? mark = null) where T : class =>
        new CombatantZoneCardCountExpression<T>(N<T>.Self, CardZone.SetAsidePile,
            tag is null ? null : new TagId(tag), mark is null ? null : new TagId(mark));

    // Places taken: every card one, a card that fills two places one more (Knotted Cord; a Morsel with Blood
    // Pudding). The boil decides whether a last double fits; this only asks "is it full yet?".
    public static ICombatExpression<T, int> PlacesTaken<T>() where T : class =>
        N<T>.Plus(N<T>.Plus(InPot<T>(), InPot<T>(WitchCards.FillsTwoTag)),
            new MultiplyExpression<T>(Has<T>(WitchRelics.BloodPudding), InPot<T>(WitchBrews.MorselTag)));

    // How many places the pot has: three; four with False-Bottom Pot; two with Cracked Cauldron.
    public static ICombatExpression<T, int> Capacity<T>() where T : class =>
        N<T>.Minus(N<T>.Plus(N<T>.C(Places), Has<T>(WitchRelics.FalseBottomPot)), Has<T>(WitchRelics.CrackedCauldron));

    // The places the Brew is made from: three, or Cracked Cauldron's two (False-Bottom's fourth gives its gift).
    private static ICombatExpression<T, int> RecipePlaces<T>() where T : class =>
        N<T>.Minus(N<T>.C(Places), Has<T>(WitchRelics.CrackedCauldron));

    private static ICombatExpression<T, int> Has<T>(string status) where T : class =>
        N<T>.Min(N<T>.C(1), N<T>.Stacks(N<T>.Self, status));

    private static ICombatExpression<T, int> Recipe<T>(string? tag) where T : class => InPot<T>(tag, InRecipe);

    // ── a card arrives ────────────────────────────────────────────────────────────────────────────────────

    public static IEffectNode<T> Entry<T>() where T : class
    {
        var self = N<T>.Self;
        var card = new TriggerEventCardInstanceExpression<T>();
        ICombatExpression<T, bool> CardIs(string tag) => new CardInstanceHasTagExpression<T>(card, new TagId(tag));

        var arrives = N<T>.Seq(
            N<T>.If(N<T>.Wears(self, WitchRules.SlowAndSteady), N<T>.Block(self, N<T>.Stacks(self, WitchRules.SlowAndSteady))),
            N<T>.If(N<T>.And(N<T>.Wears(self, WitchRelics.RowanPin), N<T>.Fresh(self, WitchKeywords.RowanPinLatch)),
                N<T>.Block(self, 3)),
            N<T>.If(N<T>.And(CardIs(WitchBrews.MorselTag), N<T>.Wears(self, WitchRelics.BloodPudding)), LoseHp<T>(self, 1)),
            // The claim last: a pot that is not full must not spend it.
            // A full pot boils — and boils again while what waited in it fills it once more: the Morsels of Wild
            // Hunt or Carrion Flight landing in one step can fill it twice or three times over. Each round claims
            // its own generation, so interleaved arrivals never boil one pot twice.
            new RepeatEffectNode<T>(N<T>.C(MaxBoilsAtOnce), N<T>.If(FullAndClaimed<T>(), Boil<T>())));

        return N<T>.If(new TriggerEventCardZoneExpression<T>(CardZone.SetAsidePile), arrives);
    }

    // The most boils one arrival chains (12 Morsels into a pot of three is four).
    private const int MaxBoilsAtOnce = 6;

    // Full with at least one card the last boil did not keep, and this program won the boil (the claim last: a pot
    // that is not full must not spend it). The kept cards alone never boil again — Never Wash the Pot with
    // Yesterday's Jar, or a kept Knotted Cord under Cracked Cauldron, would bottle Brews from nothing.
    private static ICombatExpression<T, bool> FullAndClaimed<T>() where T : class =>
        N<T>.And(N<T>.And(N<T>.Cmp(PlacesTaken<T>(), ComparisonOperator.GreaterOrEqual, Capacity<T>()),
                N<T>.Above(N<T>.Minus(InPot<T>(), InPot<T>(mark: Carried)), N<T>.C(0))),
            new ClaimLatchExpression<T>(N<T>.Self, new CounterId(BoilLatch), N<T>.Plus(N<T>.Counter(N<T>.Self, Generation), N<T>.C(1))));

    // ── the boil ──────────────────────────────────────────────────────────────────────────────────────────

    public static IEffectNode<T> Boil<T>() where T : class
    {
        var self = N<T>.Self;
        var families = WitchCards.Families;
        var card = new IteratedCardExpression<T>();
        IEffectNode<T> MarkFirst(int count, string mark) =>
            new ForEachCardInZoneNode<T>(self, CardZone.SetAsidePile,
                new MarkCardInstanceNode<T>(self, card, new TagId(mark)), takeFirst: count);

        // The first cards by pile order: the recipe's places, and the pot's.
        var mark = N<T>.All(
        [
            .. new[] { 2, 3 }.Select(n => N<T>.If(N<T>.Is(RecipePlaces<T>(), n), MarkFirst(n, InRecipe))),
            .. new[] { 2, 3, 4 }.Select(n => N<T>.If(N<T>.Is(Capacity<T>(), n), MarkFirst(n, Boiled))),
        ]);

        // A double fills two places only while two are free: when the recipe's cards and their doubles would
        // overrun its places, every card counts once.
        var doubles = N<T>.Plus(Recipe<T>(WitchCards.FillsTwoTag),
            new MultiplyExpression<T>(Has<T>(WitchRelics.BloodPudding), Recipe<T>(WitchBrews.MorselTag)));
        var fits = N<T>.Minus(N<T>.C(1), N<T>.Min(N<T>.C(1),
            N<T>.Max(N<T>.C(0), N<T>.Minus(N<T>.Plus(Recipe<T>(null), doubles), RecipePlaces<T>()))));
        ICombatExpression<T, int> DoublesOf(string family) =>
            N<T>.Plus(Recipe<T>(WitchCards.DoubleOf(family)),
                new MultiplyExpression<T>(Has<T>(WitchRelics.BloodPudding), Recipe<T>(WitchBrews.MorselOf(family))));
        var familyless = families.Aggregate(Recipe<T>(null), (left, f) => N<T>.Minus(left, Recipe<T>(f)));

        var weigh = N<T>.All(
        [
            .. families.Select((f, i) => N<T>.Set(self, WeightOf(f),
                N<T>.Plus(N<T>.Plus(Recipe<T>(f), new MultiplyExpression<T>(fits, DoublesOf(f))),
                    Named<T>(i + 1, familyless)))),
        ]);

        // Bone Strainer: with Junk in the recipe, she names the family it counts as — before the weighing.
        var nameTheJunk = N<T>.If(N<T>.And(N<T>.Wears(self, WitchRelics.BoneStrainer), N<T>.Above(familyless, N<T>.C(0))),
            N<T>.Choose([.. families.Select(WitchCards.FamilyName)],
                [.. families.Select((_, i) => N<T>.Set(self, WildFamily, i + 1))]));

        return N<T>.Seq(
            N<T>.Add(self, WitchKeywords.BoilsThisTurn, N<T>.C(1)),
            N<T>.Set(self, WildFamily, 0),
            mark,
            nameTheJunk,
            weigh,
            PickBrew<T>(),
            Riders<T>(),
            Empty<T>(),
            // The next pot may boil again.
            N<T>.Add(self, Generation, N<T>.C(1)),
            // Every Hex bursts, every Misfortune rolls — by mark, so each enemy's own status does it.
            N<T>.Each(WitchKeywords.EnemiesWith(WitchKeywords.Hexed),
                N<T>.Apply(N<T>.It, WitchKeywords.HexBurst, N<T>.Plus(N<T>.C(1), Has<T>(WitchRelics.PassingBell)))),
            N<T>.Each(WitchKeywords.EnemiesWith(WitchKeywords.Misfortune),
                N<T>.If(N<T>.Wears(self, WitchRelics.BlackCatsCollar),
                    N<T>.Apply(N<T>.It, WitchKeywords.LuckRollTwice, 1),
                    N<T>.Apply(N<T>.It, WitchKeywords.LuckRoll, 1))),
            // What answers a boil.
            N<T>.If(N<T>.Wears(self, WitchRelics.GreasyLadle), N<T>.Draw(self, 1)),
            N<T>.If(N<T>.Wears(self, WitchRules.Ironwood), N<T>.Block(self, N<T>.Stacks(self, WitchRules.Ironwood))),
            N<T>.If(N<T>.Wears(self, WitchRules.UnderTheHedge),
                N<T>.Apply(self, Cards.Keywords.WardWax, N<T>.Stacks(self, WitchRules.UnderTheHedge))),
            N<T>.If(N<T>.Wears(self, WitchRelics.MandrakeRoot), N<T>.Seq(HeldEnergy.Hold<T>(1), LoseHp<T>(self, 2))));
    }

    // `amount` when the strainer named family number `n`, else 0.
    private static ICombatExpression<T, int> Named<T>(int n, ICombatExpression<T, int> amount) where T : class =>
        new MultiplyExpression<T>(
            N<T>.Minus(N<T>.C(1), N<T>.Min(N<T>.C(1),
                new AbsExpression<T>(N<T>.Minus(N<T>.Counter(N<T>.Self, WildFamily), N<T>.C(n))))),
            amount);

    private static ICombatExpression<T, int> Weight<T>(string family) where T : class =>
        N<T>.Counter(N<T>.Self, WeightOf(family));

    // Which Brew: Hag Stone's two of a kind, then a Hidden Recipe, then the exact family mix.
    private static IEffectNode<T> PickBrew<T>() where T : class
    {
        var self = N<T>.Self;
        var families = WitchCards.Families;
        IEffectNode<T> Make(string brewId) => new CreateCardInstanceNode<T>(self, new CardDefinitionId(brewId), CardZone.Hand, N<T>.C(1));

        var cases = new List<(ICombatExpression<T, bool> When, IEffectNode<T> Then)>();

        // Hag Stone: two of one family are enough for its Strong Brew.
        foreach (var f in families)
            cases.Add((N<T>.And(N<T>.Wears(self, WitchRelics.HagStone), N<T>.AtLeast(Weight<T>(f), 2)),
                Make(WitchBrews.Strong(f))));

        // A Hidden Recipe: the Rare in the recipe and its families (the Rare's own counted) — three places only.
        foreach (var recipe in WitchHiddenRecipes.All)
        {
            var need = new[] { recipe.RareFamily, recipe.PartnerA, recipe.PartnerB }
                .GroupBy(f => f).Select(g => N<T>.AtLeast(Weight<T>(g.Key), g.Count()));
            var when = need.Aggregate(
                N<T>.And(N<T>.Not(N<T>.Wears(self, WitchRelics.HagStone)),
                    N<T>.And(N<T>.Not(N<T>.Wears(self, WitchRelics.CrackedCauldron)),
                        N<T>.AtLeast(Recipe<T>(WitchCards.Ingredient(recipe.RareId)), 1))),
                (all, term) => N<T>.And(all, term));
            cases.Add((when, Make(recipe.Id)));
        }

        // The exact mix: every weight vector of one to three gifts has its Brew.
        foreach (var mix in WitchBrews.Mixes())
        {
            var when = families
                .Select(f => N<T>.Is(Weight<T>(f), mix.Count(m => m == f)))
                .Aggregate((all, term) => N<T>.And(all, term));
            cases.Add((when, Make(WitchBrews.IdOf(mix))));
        }

        return N<T>.FirstOf(cases);
    }

    // What the pot's own riders pay as it boils: Horn Spoon's Ward Wax (a spoon in the recipe), and False-Bottom
    // Pot's fourth card — boiled, not in the recipe — gives its family's gift at once.
    private static IEffectNode<T> Riders<T>() where T : class
    {
        var self = N<T>.Self;
        var reserveGifts = WitchCards.Families.Select(f =>
            N<T>.If(N<T>.Above(N<T>.Minus(InPot<T>(f, Boiled), Recipe<T>(f)), N<T>.C(0)), GiftNow<T>(f)));
        return N<T>.Seq(
            N<T>.If(N<T>.Above(N<T>.Plus(Recipe<T>(WitchCards.WaxRiderTag), Recipe<T>(WitchCards.WaxRiderMoreTag)), N<T>.C(0)),
                N<T>.Apply(self, Cards.Keywords.WardWax,
                    N<T>.Plus(N<T>.Times(Recipe<T>(WitchCards.WaxRiderTag), WitchCards.WaxRider),
                        N<T>.Times(Recipe<T>(WitchCards.WaxRiderMoreTag), WitchCards.WaxRiderMore)))),
            N<T>.All([.. reserveGifts]));
    }

    // One family's gift, given at once — an enemy part at a random enemy.
    private static IEffectNode<T> GiftNow<T>(string family) where T : class
    {
        var self = N<T>.Self;
        IEffectNode<T> AtRandom(IEffectNode<T> body) =>
            new RandomTargetSelectionNode<T>(CombatantTargetSelectors.AllEnemiesOfSource, N<T>.C(1), body);
        return family switch
        {
            WitchCards.Fang => AtRandom(N<T>.Hit(N<T>.It, N<T>.C(WitchBrews.FangGift))),
            WitchCards.Hex => AtRandom(N<T>.Apply(N<T>.It, WitchKeywords.Hexed, WitchBrews.HexGift)),
            WitchCards.Husk => N<T>.Block(self, WitchBrews.HuskGift),
            WitchCards.Hearth => N<T>.Seq(N<T>.Draw(self, WitchBrews.HearthDraw), Mend<T>(self, N<T>.C(WitchBrews.HearthMend))),
            WitchCards.Fortune => AtRandom(N<T>.Apply(N<T>.It, WitchKeywords.Misfortune, WitchBrews.FortuneGift)),
            _ => throw new ArgumentOutOfRangeException(nameof(family)),
        };
    }

    // Out of the pot: every boiled card but a kept one — a Morsel vanishes, the rest go to the discard pile. A card
    // that arrived past the places stays for the next pot. Every mark comes off.
    private static IEffectNode<T> Empty<T>() where T : class
    {
        var self = N<T>.Self;
        var card = new IteratedCardExpression<T>();
        var kept = new CardInstanceMarkCounterExpression<T>(card, new CounterId(Kept));
        var keepOne = N<T>.Seq(
            new SetCardInstanceMarkCounterNode<T>(self,
                new ChosenCardInZoneExpression<T>(CardZone.SetAsidePile, "keep one in the pot"),
                new CounterId(Kept), N<T>.C(1)),
            N<T>.If(N<T>.Wears(self, WitchRules.NeverWashThePotPlus), N<T>.Draw(self, 1)));
        IEffectNode<T> Unmark(string mark) => new MarkCardInstanceNode<T>(self, card, new TagId(mark), remove: true);

        return N<T>.Seq(
            N<T>.If(N<T>.Or(N<T>.Wears(self, WitchRules.NeverWashThePot), N<T>.Wears(self, WitchRules.NeverWashThePotPlus)), keepOne),
            // Yesterday's Jar keeps the last ingredient: the one whose arrival boiled the pot (kept, it is still in
            // the pot when the same arrival boils it again).
            N<T>.If(N<T>.Wears(self, WitchRelics.YesterdaysJar),
                new SetCardInstanceMarkCounterNode<T>(self, new TriggerEventCardInstanceExpression<T>(),
                    new CounterId(Kept), N<T>.C(1))),
            new ForEachCardInZoneNode<T>(self, CardZone.SetAsidePile,
                N<T>.Seq(
                    N<T>.If(N<T>.And(N<T>.Is(kept, 0), new CardInstanceHasMarkExpression<T>(card, new TagId(Boiled))),
                        N<T>.If(new CardInstanceHasTagExpression<T>(card, new TagId(WitchBrews.MorselTag)),
                            new MoveCardToZoneNode<T>(self, card, CardZone.ExhaustPile),
                            new MoveCardToZoneNode<T>(self, card, CardZone.DiscardPile))),
                    Unmark(Carried),
                    N<T>.If(N<T>.Above(kept, N<T>.C(0)), new MarkCardInstanceNode<T>(self, card, new TagId(Carried))),
                    new SetCardInstanceMarkCounterNode<T>(self, card, new CounterId(Kept), N<T>.C(0)),
                    Unmark(InRecipe),
                    Unmark(Boiled))));
    }

    // ── shared pieces the keywords, cards and relics use ──────────────────────────────────────────────────

    // Pluck: a Morsel of this family is made straight into the pot of `owner` (the Witch).
    public static IEffectNode<T> Pluck<T>(string family, ICombatantTargetSelector owner) where T : class =>
        new CreateCardInstanceNode<T>(owner, new CardDefinitionId(WitchBrews.Morsel(family)), CardZone.SetAsidePile, N<T>.C(1));

    // Mend: heal, never above the HP she began the fight on.
    public static IEffectNode<T> Mend<T>(ICombatantTargetSelector who, ICombatExpression<T, int> amount) where T : class =>
        new HealNode<T>(who, N<T>.Min(amount, LostThisFight<T>(who)));

    private static ICombatExpression<T, int> LostThisFight<T>(ICombatantTargetSelector who) where T : class =>
        N<T>.Max(N<T>.C(0), N<T>.Minus(N<T>.Counter(who, WitchKeywords.CombatStartHp),
            new CombatantCurrentHealthExpression<T>(who)));

    // HP lost, past Block, from no one.
    public static IEffectNode<T> LoseHp<T>(ICombatantTargetSelector who, int amount) where T : class =>
        new DealDamageNode<T>(who, N<T>.C(amount), ignoresBlock: true, kind: DamageKind.DamageOverTime);
}
