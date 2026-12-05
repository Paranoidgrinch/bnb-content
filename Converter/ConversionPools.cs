using RogueDeck.Core.Combat;
using RogueDeck.Run;

using BnbContent.Converter.Relics;
using static BnbContent.Converter.Relics.RelicAuthoring;

namespace BnbContent.Converter;

// The shared random pools every mapper draws offers from: the card-reward pool, the transform pool (the same
// cards), and the four pools a shop asks for by name.
//
// The reward pool is the FINAL Bureaucrat pool, gated by Act as the design sheet gates it: reaching Act N
// makes every card gated at N or earlier offerable. Starters and Junk are never offered. Rarity weighting is
// a balance question and is deliberately still flat — see the design's deferred balance pass.
//
// There is one instance PER ACT, and every offer an act makes — its fights' card rewards, its shop's shelves,
// its treasure rooms, the events that belong to it — is built from that act's pool. An Act-II fight handing
// out Act-I commons would make the archives read like the city.
public sealed class ConversionPools
{
    public required int Act { get; init; }

    public required IReadOnlyList<Cards.CardAuthoring.BnbCard> RewardCards { get; init; }
    // The four pools a SHOP asks for by name (BnB_Run_Systems_Master §4.2/§4.3). A shop does not draw from
    // "the cards" and "the relics" — it fills three General slots, four Character slots, two Shop-relic slots
    // and two Normal-relic slots, each from its own pool. Kept apart here because the moment they are one bag
    // the shelf can no longer be the shape the design fixed.
    public required IReadOnlyList<Cards.CardAuthoring.BnbCard> GeneralCards { get; init; }
    public required IReadOnlyList<Cards.CardAuthoring.BnbCard> CharacterCards { get; init; }

    // THE HEDGE WITCH'S POOLS, beside the Bureaucrat's (plan W4): her own cards and the general ones, and her
    // character shelf. Every offer this class builds is written FOR one character ("for:<id>", Core 13c0696), so
    // each draws only from its own entries, weighted for itself — and the Bureaucrat's entries, their weights and
    // their order are exactly what they were before she existed, which keeps his draws byte-identical.
    public required IReadOnlyList<Cards.CardAuthoring.BnbCard> WitchRewardCards { get; init; }
    public required IReadOnlyList<Cards.CardAuthoring.BnbCard> WitchCharacterCards { get; init; }

    // …and THE SORCERER'S APPRENTICE'S, the same way, after hers: his own cards beside the general ones, his shelf.
    public required IReadOnlyList<Cards.CardAuthoring.BnbCard> ApprenticeRewardCards { get; init; }
    public required IReadOnlyList<Cards.CardAuthoring.BnbCard> ApprenticeCharacterCards { get; init; }

    // …and THE LIEUTENANT'S, after his.
    public required IReadOnlyList<Cards.CardAuthoring.BnbCard> LieutenantRewardCards { get; init; }
    public required IReadOnlyList<Cards.CardAuthoring.BnbCard> LieutenantCharacterCards { get; init; }

    // …and WÊ'S, after hers.
    public required IReadOnlyList<Cards.CardAuthoring.BnbCard> WeRewardCards { get; init; }
    public required IReadOnlyList<Cards.CardAuthoring.BnbCard> WeCharacterCards { get; init; }

    public const string BureaucratId = "bureaucrat";

    // A stall's requirement for a relic that is one character's own; null for one everybody may have.
    public static IRunExpression<bool>? OnlyFor(BnbRelic relic) => relic.Eligibility switch
    {
        Eligibility.Bureaucrat => RunExpr.CharacterIs(BureaucratId),
        Eligibility.HedgeWitch => RunExpr.CharacterIs(Witch.WitchCharacter.Id),
        Eligibility.Apprentice => RunExpr.CharacterIs(Apprentice.ApprenticeCharacter.Id),
        Eligibility.Lieutenant => RunExpr.CharacterIs(Lieutenant.LieutenantCharacter.Id),
        Eligibility.We => RunExpr.CharacterIs(We.WeCharacter.Id),
        _ => null,
    };

    // Dice of her own for anything dealt at CONVERSION time (a shelf, a market's stalls): the build's shared dice
    // stay exactly where the Bureaucrat's content left them. Seeded from the place's name with a fixed hash —
    // string.GetHashCode differs from process to process, and the document must not.
    public static Random WitchDice(string where)
    {
        var hash = 2166136261u;
        foreach (var c in where)
            hash = (hash ^ c) * 16777619u;
        return new Random((int)(hash & 0x7FFFFFFF));
    }
    // His own dice, apart from hers and the build's: nothing either of them is dealt moves because he exists.
    public static Random ApprenticeDice(string where) => WitchDice("apprentice:" + where);
    // Hers, apart from all three.
    public static Random LieutenantDice(string where) => WitchDice("lieutenant:" + where);
    // His, apart from all four.
    public static Random WeDice(string where) => WitchDice("we:" + where);

    public static string For(string characterId) => CharacterContent.ForPrefix + characterId;
    public required IReadOnlyList<BnbRelic> ShopRelicStock { get; init; }
    public required IReadOnlyList<BnbRelic> NormalRelicStock { get; init; }

    // Her relic stocks: the general ones and her own (Eligibility.HedgeWitch).
    public required IReadOnlyList<BnbRelic> WitchShopRelicStock { get; init; }
    public required IReadOnlyList<BnbRelic> WitchNormalRelicStock { get; init; }

    // His relic stocks: the general ones and his own (Eligibility.Apprentice).
    public required IReadOnlyList<BnbRelic> ApprenticeShopRelicStock { get; init; }
    public required IReadOnlyList<BnbRelic> ApprenticeNormalRelicStock { get; init; }

    // Her relic stocks: the general ones and her own (Eligibility.Lieutenant).
    public required IReadOnlyList<BnbRelic> LieutenantShopRelicStock { get; init; }
    public required IReadOnlyList<BnbRelic> LieutenantNormalRelicStock { get; init; }

    // His relic stocks: the general ones and his own (Eligibility.We).
    public required IReadOnlyList<BnbRelic> WeShopRelicStock { get; init; }
    public required IReadOnlyList<BnbRelic> WeNormalRelicStock { get; init; }

    public static ConversionPools Build(int act) => new()
    {
        Act = act,
        RewardCards = Cards.FinalCards.RewardPool(act),
        // RewardPool reads FinalCards.All, which holds the rebuilt Bureaucrat's cards and forms while the old pool is
        // shelved (Archived.Bureaucrat).
        GeneralCards = Cards.FinalCards.GeneralPool(act),
        CharacterCards = Cards.FinalCards.CharacterPool(act),
        WitchRewardCards = [.. Witch.WitchCards.RewardPool(act), .. Cards.FinalCards.GeneralPool(act)],
        WitchCharacterCards = Witch.WitchCards.RewardPool(act),
        // Empty while he is shelved (Archived): no reward, shop, stall or transform offers him anything.
        // While he is shelved (Archived) the rebuilt Apprentice (Zauberlehrling/) holds his place under his id.
        ApprenticeRewardCards = [.. Archived.WithApprentice(() => Apprentice.ApprenticeCards.RewardPool(act).Concat(Cards.FinalCards.GeneralPool(act))),
            .. Archived.WithZauberlehrling(() => Zauberlehrling.ZlCards.RewardPool(act).Concat(Cards.FinalCards.GeneralPool(act)))],
        ApprenticeCharacterCards = [.. Archived.WithApprentice(() => Apprentice.ApprenticeCards.RewardPool(act)),
            .. Archived.WithZauberlehrling(() => Zauberlehrling.ZlCards.RewardPool(act))],
        LieutenantRewardCards = [.. Lieutenant.LieutenantCards.RewardPool(act), .. Cards.FinalCards.GeneralPool(act)],
        LieutenantCharacterCards = Lieutenant.LieutenantCards.RewardPool(act),
        WeRewardCards = [.. We.WeCards.RewardPool(act), .. Cards.FinalCards.GeneralPool(act)],
        WeCharacterCards = We.WeCards.RewardPool(act),
        // The final relic pools, gated by who is being played. Neither can hold an Event or a Boss relic —
        // those are separate pools by construction (RelicAuthoring.Pool), which is how §2.5/§2.6 keeps them
        // out of a shop rather than by a filter that could be forgotten.
        ShopRelicStock = FinalRelics.Pool(Pool.Shop),
        NormalRelicStock = FinalRelics.Pool(Pool.Normal),
        WitchShopRelicStock = FinalRelics.Pool(Pool.Shop, Eligibility.HedgeWitch),
        WitchNormalRelicStock = FinalRelics.Pool(Pool.Normal, Eligibility.HedgeWitch),
        // His own relics leave FinalRelics while he is shelved, so the rebuilt one finds the general ones here.
        ApprenticeShopRelicStock = FinalRelics.Pool(Pool.Shop, Eligibility.Apprentice),
        ApprenticeNormalRelicStock = FinalRelics.Pool(Pool.Normal, Eligibility.Apprentice),
        LieutenantShopRelicStock = FinalRelics.Pool(Pool.Shop, Eligibility.Lieutenant),
        LieutenantNormalRelicStock = FinalRelics.Pool(Pool.Normal, Eligibility.Lieutenant),
        WeShopRelicStock = FinalRelics.Pool(Pool.Shop, Eligibility.We),
        WeNormalRelicStock = FinalRelics.Pool(Pool.Normal, Eligibility.We),
    };

    // One final relic's grant: the relic, plus whatever it does the moment it is taken. The engine has no
    // per-relic pickup hook, so every place that hands one over carries them — a shelf included.
    public static IReadOnlyList<IRunEffectRequest> Grant(BnbRelic relic) =>
        [new AddRelicByIdRunEffect(new RelicId(relic.Id)), .. relic.Pickup ?? []];

    public static RewardOffer CardOffer(
        Cards.CardAuthoring.BnbCard card, IReadOnlyList<string>? tags = null, string? forCharacter = null) => new(
        $"card-{card.Id}",
        [
            new AddCardToDeckRunEffect(new CardDefinitionId(card.Id)),
            // The card the deck just gained is the one the offer is about — the tag rides along with the take,
            // so a declined offer writes nothing.
            .. (tags ?? []).Select(tag => (IRunEffectRequest)new TagCardsRunEffect(
                RunSelectors.LastAddedCard, new RunCardTagId(tag), true)),
        ],
        Tags: forCharacter is null ? null : [For(forCharacter)]);

    // Post-fight card reward: 3 pool cards on the ACT'S rarity curve, pick 1.
    //
    // It was a uniform draw until 2026-09-10 — its own comment said "uniform weight in Act 1" — so an Act-I
    // reward was as likely to hand over a Rare as a Common, and an Act-IV one no likelier to. Acts have GATES
    // (which cards enter the pool at all); what they did not have was a CURVE. Same table as the relics use,
    // and the same trick for applying it: each entry of a rarity is weighted by that rarity's share times the
    // size of every other class in the draw, so the class odds hold however many cards sit in each class.
    public IRewardSource CardRewardSource(int count = 3, int? upgradedPercent = null) =>
        new PoolRewardSource(new RunPool<RewardOffer>(
            [
                .. CurveEntries(RewardCards, BureaucratId), .. CurveEntries(WitchRewardCards, Witch.WitchCharacter.Id),
                .. CurveEntries(ApprenticeRewardCards, Apprentice.ApprenticeCharacter.Id),
                .. CurveEntries(LieutenantRewardCards, Lieutenant.LieutenantCharacter.Id),
                .. CurveEntries(WeRewardCards, We.WeCharacter.Id),
            ]),
            count) { UpgradeChancePercent = upgradedPercent ?? UpgradedShare };

    // AN ELITE'S CARDS ARE SPOILS (user, playtest 3, E1: "card belohnungen nach elites fühlen sich nicht sehr
    // besonders an"): five to choose from instead of three, and every one of them already improved.
    public const int EliteCardOffers = 5;
    public IRewardSource EliteCardRewardSource() => CardRewardSource(EliteCardOffers, upgradedPercent: 100);

    // THE GENERAL CARDS' SHARE OF A REWARD (sharpening pass 2026-10-21). They used to sit in the same rarity
    // classes as a character's own cards, and since there are no general Commons and the late acts' character
    // shelves are short, they made up 45–60 % of what an Act-IV reward offered (the Witch's 60 %). The user's
    // rule: a slot is general with the chance p = general / (general + own) of the act's pool, and every general
    // slot halves the chance for the next one. A pool draws its three offers at once and knows nothing of
    // slots, so the rule is kept as its average: the general cards together take the share of each draw that
    // the halving rule hands out over three slots — about a quarter in Act I, a third in Act IV, for everyone.
    // Within each side the act's rarity curve and the act curve hold as before.
    public static double GeneralSlotShare(int general, int own)
    {
        if (general == 0) return 0;
        if (own == 0) return 1;
        var p = (double)general / (general + own);
        double Expected(int slot, double chance) =>
            slot == 3 ? 0 : chance * (1 + Expected(slot + 1, chance / 2)) + (1 - chance) * Expected(slot + 1, chance);
        return Expected(0, p) / 3;
    }

    private List<RunPool<RewardOffer>.Entry> CurveEntries(
        IReadOnlyList<Cards.CardAuthoring.BnbCard> pool, string forCharacter)
    {
        var generalIds = GeneralCards.Select(c => c.Id).ToHashSet();
        var general = pool.Where(c => generalIds.Contains(c.Id)).ToList();
        var own = pool.Where(c => !generalIds.Contains(c.Id)).ToList();
        var share = GeneralSlotShare(general.Count, own.Count);
        return
        [
            .. CurveEntries(own, forCharacter, 1 - share),
            .. CurveEntries(general, forCharacter, share),
        ];
    }

    private List<RunPool<RewardOffer>.Entry> CurveEntries(
        IReadOnlyList<Cards.CardAuthoring.BnbCard> pool, string forCharacter, double sideShare)
    {
        if (pool.Count == 0 || sideShare <= 0)
            return [];
        var (common, uncommon, rare) = RarityCurve[Math.Clamp(Act, 1, 5)];
        // Both sides draw on the act's own rarity curve. (Until the general pool was rebuilt on 2026-11-08 it had
        // no Commons, and their share went to its Uncommons.)
        var shares = new Dictionary<string, int> { ["common"] = common, ["uncommon"] = uncommon, ["rare"] = rare };
        // Anything the pool holds that carries an unknown rarity still has to be offerable, or a card would fall
        // out of the game by being labelled wrongly. It draws in the Common class.
        string ClassOf(Cards.CardAuthoring.BnbCard card) => shares.ContainsKey(card.Rarity) ? card.Rarity : "common";
        var classes = pool.GroupBy(ClassOf).Where(g => shares[g.Key] > 0).ToList();
        if (classes.Count == 0)
            throw new ConversionException($"act {Act} card pool", "holds no card of any known rarity");

        // TWO CURVES, BOTH EXACT. P(card) = P(its rarity) × P(its act | that rarity) / (cards in that cell): the
        // rarity odds are the act's rarity curve whatever the pool holds, and within a rarity the act odds are
        // ActShare's — so a pool that grows by one card changes nobody else's class odds.
        var total = classes.Sum(g => shares[g.Key]);
        var entries = new List<RunPool<RewardOffer>.Entry>();
        foreach (var rarityClass in classes)
            foreach (var (card, chance) in WithinClass(rarityClass.ToList()))
                entries.Add(new RunPool<RewardOffer>.Entry(
                    CardOffer(card, forCharacter: forCharacter),
                    Weight(sideShare * shares[rarityClass.Key] / total * chance)));
        return entries;
    }

    // How often a reward card turns up already improved (playtest feedback 2, C4): Act I 10 %, II 20 %, III 30 %,
    // IV 40 % — and Act V, which pays no card rewards of its own, as IV.
    public int UpgradedShare => Math.Clamp(Act, 1, 4) * 10;

    // A reward drawn from ONE rarity — "a Rare Card Reward", "choose 1 of 3 Uncommon cards". The archives' doors
    // ask for these by name, and a uniform draw from the whole act pool would quietly hand out commons instead.
    // `tags` are run card tags written on whatever the player takes, so an offer can BE the thing the event
    // promised ("choose one of three, and it starts the next fight in a Reservation") without a second prompt
    // that could land on the wrong card if the reward is declined. The act curve holds here too.
    public IRewardSource CardRewardSource(string rarity, int count = 3, IReadOnlyList<string>? tags = null)
    {
        List<RunPool<RewardOffer>.Entry> Of(IReadOnlyList<Cards.CardAuthoring.BnbCard> pool, string forCharacter)
        {
            var eligible = pool.Where(c => c.Rarity == rarity).ToList();
            // A shelf without that rarity yet offers the next one down. Only the rebuilt Apprentice's can be such
            // a shelf, while his Uncommons and Rares are still to be built (ZAUBERLEHRLING_PLAN step 4); every
            // other pool holds all three, so nothing else changes.
            foreach (var lower in new[] { "rare", "uncommon", "common" }.SkipWhile(r => r != rarity).Skip(1))
                if (eligible.Count == 0)
                    eligible = pool.Where(c => c.Rarity == lower).ToList();
            if (eligible.Count == 0)
                throw new ConversionException($"act {Act} card pool", $"holds no '{rarity}' card to offer");
            return [.. WithinClass(eligible).Select(p =>
                new RunPool<RewardOffer>.Entry(CardOffer(p.Card, tags, forCharacter), Weight(p.Chance)))];
        }
        return new PoolRewardSource(
            new RunPool<RewardOffer>(
            [
                .. Of(RewardCards, BureaucratId), .. Of(WitchRewardCards, Witch.WitchCharacter.Id),
                .. Of(ApprenticeRewardCards, Apprentice.ApprenticeCharacter.Id),
                .. Of(LieutenantRewardCards, Lieutenant.LieutenantCharacter.Id),
                .. Of(WeRewardCards, We.WeCharacter.Id),
            ]),
            count) { UpgradeChancePercent = UpgradedShare };
    }

    // ── the act curve: older cards, rarer the further you go ─────────────────────────────────────────────────
    //
    // The pool is cumulative by design — reaching Act N makes every card gated at N or earlier offerable — and the
    // design adds (the user, 2026-09-26): an earlier act's cards "can still come, but the chance keeps shrinking
    // the further you get". So the act a card was gated at is a CLASS, like its rarity: the current act's cards
    // take a fixed share of every draw, and what is left goes to the older acts, each one half of the act after
    // it. Both readings of "shrinking" hold: all older cards together 50 % → 40 % → 30 % from Act II to IV, and
    // Act I's own 50 % → ~13 % → ~4 %. These are balance numbers, the kind a balance pass is expected to move.
    public static readonly IReadOnlyDictionary<int, int> CurrentActShare = new Dictionary<int, int>
    {
        [1] = 100,
        [2] = 50,
        [3] = 60,
        [4] = 70,
        [5] = 70,
    };

    // The share of a draw that goes to cards gated `age` acts back, among the ages actually present.
    public static double ActShare(int act, int age, IReadOnlyCollection<int> agesPresent)
    {
        var current = CurrentActShare[Math.Clamp(act, 1, 5)] / 100.0;
        var older = agesPresent.Where(a => a > 0).ToList();
        if (!agesPresent.Contains(0))
            current = 0;
        var olderTotal = older.Sum(a => Math.Pow(0.5, a - 1));
        var remainder = older.Count == 0 ? 0 : 1 - current;
        return age == 0
            ? (older.Count == 0 ? 1 : current)
            : remainder * Math.Pow(0.5, age - 1) / olderTotal;
    }

    // Each card of a class with the chance it is drawn within that class: its act's share, split evenly over
    // the cards of that act.
    private IEnumerable<(Cards.CardAuthoring.BnbCard Card, double Chance)> WithinClass(
        IReadOnlyList<Cards.CardAuthoring.BnbCard> cards)
    {
        var byAge = cards.GroupBy(c => Math.Max(0, Act - c.Act)).ToList();
        var ages = byAge.Select(g => g.Key).ToList();
        foreach (var group in byAge)
        {
            var share = ActShare(Act, group.Key, ages);
            foreach (var card in group)
                yield return (card, share / group.Count());
        }
    }

    // A pool weight is an integer; a chance is a fraction. A million steps keeps every card above zero.
    private static int Weight(double chance) => Math.Max(1, (int)Math.Round(chance * 1_000_000));

    // The same curve for a shelf that is dealt rather than drawn (a shop's stock): each card's weight.
    public double ShelfWeight(Cards.CardAuthoring.BnbCard card, IReadOnlyList<Cards.CardAuthoring.BnbCard> shelf)
    {
        var ages = shelf.Select(c => Math.Max(0, Act - c.Act)).Distinct().ToList();
        var age = Math.Max(0, Act - card.Act);
        return ActShare(Act, age, ages) / shelf.Count(c => Math.Max(0, Act - c.Act) == age);
    }

    // ── the act's rarity curve ────────────────────────────────────────────────────────────────────────────

    // WHAT AN ACT IS LIKELY TO HAND YOU, as one table for cards and relics alike. Until 2026-09-10 there was
    // no such curve anywhere in this game: acts have GATES (which cards and relics may appear at all) and
    // within a gated pool every entry was equally likely — the card reward's own comment said so outright,
    // "uniform weight in Act 1". The design deferred the numbers (BnB_Run_Systems_Master §"card reward rarity
    // probabilities" sits under the balance variables), so these are the user's, ratified 2026-09-10, and
    // they are the kind of number a balance pass is expected to move.
    //
    // The shares are per-CLASS odds, not per-entry weights: NormalRelicOfRarity turns them into weights that
    // hold whatever number of relics happens to sit in each class, and CardRewardSource does the same for
    // cards. That is what keeps the curve honest as pools grow.
    public static readonly IReadOnlyDictionary<int, (int Common, int Uncommon, int Rare)> RarityCurve =
        new Dictionary<int, (int, int, int)>
        {
            [1] = (65, 30, 5),
            [2] = (45, 40, 15),
            [3] = (30, 45, 25),
            [4] = (20, 45, 35),
            // Act V hands out no cards and no relics; the entry exists so a lookup cannot throw on the way
            // to a gauntlet that asks for neither.
            [5] = (20, 45, 35),
        };

    public (Relics.RelicAuthoring.Rarity Rarity, int Share)[] ActCurve()
    {
        var (common, uncommon, rare) = RarityCurve[Math.Clamp(Act, 1, 5)];
        // Fully qualified: `Relics` is a PROPERTY on this class (the ported list), and inside a method body
        // it shadows the namespace of the same name.
        return
        [
            (BnbContent.Converter.Relics.RelicAuthoring.Rarity.Common, common),
            (BnbContent.Converter.Relics.RelicAuthoring.Rarity.Uncommon, uncommon),
            (BnbContent.Converter.Relics.RelicAuthoring.Rarity.Rare, rare),
        ];
    }

    // A Normal relic drawn on the ACT'S curve — what a treasure chest and a standard relic reward hand over.
    public IRewardSource NormalRelicOnTheCurve(string where) => NormalRelicOfRarity(where, ActCurve());

    // What a SHOP-LIKE EVENT may stock: "eligible Normal or Shop Relics under standard Shop eligibility,
    // Event and Boss relics excluded" (master §1, and §Shop Relics names the three markets by name — the
    // Licensed Vendor, the Conceptual Toll, the Travelling Chandler). Until 2026-09-10 all three read
    // `Relics`, which is the PORTED v2 list, so the only relics ever sold at a fair were demo material.
    public IReadOnlyList<Relics.RelicAuthoring.BnbRelic> MarketRelicStock =>
        [.. NormalRelicStock, .. ShopRelicStock];

    // "A random eligible Common / Uncommon / Rare NORMAL relic", which is the Labyrinth's doors' own
    // wording — the Normal pool, not the event-exclusive one, gated by rarity. `mix` is the design's odds
    // between rarities ("60% Uncommon / 40% Rare"): each entry of a rarity is weighted by that rarity's
    // share times the SIZE of every other rarity in the draw, so the class odds are what the design wrote
    // however many relics happen to sit in each class.
    public IRewardSource NormalRelicOfRarity(string where, params (Relics.RelicAuthoring.Rarity Rarity, int Share)[] mix)
    {
        ArgumentNullException.ThrowIfNull(mix);
        // Each character's entries, written for it — his exactly as they were before she existed.
        return new PoolRewardSource(new RunPool<RewardOffer>(
        [
            .. RelicEntries(where, mix, NormalRelicStock, BureaucratId),
            .. RelicEntries(where, mix, WitchNormalRelicStock, Witch.WitchCharacter.Id),
            .. RelicEntries(where, mix, ApprenticeNormalRelicStock, Apprentice.ApprenticeCharacter.Id),
            .. RelicEntries(where, mix, LieutenantNormalRelicStock, Lieutenant.LieutenantCharacter.Id),
            .. RelicEntries(where, mix, WeNormalRelicStock, We.WeCharacter.Id),
        ]), 1);
    }

    private static List<RunPool<RewardOffer>.Entry> RelicEntries(
        string where, (Relics.RelicAuthoring.Rarity Rarity, int Share)[] mix,
        IReadOnlyList<BnbRelic> stock, string forCharacter)
    {
        var classes = mix
            .Select(m => (m.Share, Relics: stock.Where(r => r.Rarity == m.Rarity).ToList()))
            .ToList();
        foreach (var (_, relics) in classes)
            if (relics.Count == 0)
                throw new ConversionException(where, "the normal relic pool holds no relic of a named rarity");

        var entries = new List<RunPool<RewardOffer>.Entry>();
        foreach (var (share, relics) in classes)
        {
            var others = classes.Where(c => !ReferenceEquals(c.Relics, relics))
                .Aggregate(1, (product, c) => product * c.Relics.Count);
            foreach (var relic in relics)
                entries.Add(new RunPool<RewardOffer>.Entry(
                    new RewardOffer($"relic-{relic.Id}", [.. Grant(relic)], Tags: [For(forCharacter)]), share * others));
        }
        return entries;
    }

    // Transform target pool: any reward-pool card (uniform), as the original draws its replacement
    // from the card-reward chooser.
    // Her cards come after his: what is not a character's own is filtered out before the draw (CharacterContent),
    // so each draws from the general cards and its own.
    public RunPool<CardDefinitionId> TransformPool() => new(
        [.. RewardCards.Concat(WitchCharacterCards).Concat(ApprenticeCharacterCards).Concat(LieutenantCharacterCards)
            .Concat(WeCharacterCards)
            .Select(c => new RunPool<CardDefinitionId>.Entry(new CardDefinitionId(c.Id), 1))]);
}
