using BnbContent.Converter;
using BnbContent.Converter.Lieutenant;
using BnbContent.Converter.Relics;
using BnbContent.Converter.Zauberlehrling;

namespace BnbContent.Tests;

// The Lieutenant's card progression (META_PROGRESSION_PLAN.md §1): the start set and the twelve boosters hold
// every card of her reward pool and every relic of hers, each exactly once, and a start of 30 cards and 10 relics.
public class ProgressionTests
{
    private static readonly Progression.Definition Lt = Progression.Lieutenant;

    [Fact]
    public void The_start_and_the_boosters_hold_every_card_of_her_pool_exactly_once()
    {
        var pool = LieutenantCards.Commons().Concat(LieutenantCards.Uncommons()).Concat(LieutenantCards.Rares())
            .Select(c => c.Id).Where(id => !id.EndsWith('+')).Order().ToList();
        var listed = Lt.StartCards.Concat(Lt.Boosters.SelectMany(b => b.Cards)).ToList();

        Assert.Equal(listed.Count, listed.Distinct().Count());
        Assert.Equal(pool, listed.Order().ToList());
        Assert.Equal(30, Lt.StartCards.Count);
    }

    [Fact]
    public void The_start_and_the_boosters_hold_every_relic_of_hers_exactly_once()
    {
        var hers = LieutenantRelics.All().Select(r => r.Id).Order().ToList();
        var listed = Lt.StartRelics.Concat(Lt.Boosters.SelectMany(b => b.Relics)).ToList();

        Assert.Equal(listed.Count, listed.Distinct().Count());
        Assert.Equal(hers, listed.Order().ToList());
        Assert.Equal(10, Lt.StartRelics.Count);
    }

    [Fact]
    public void Twelve_boosters_one_per_level_from_two_to_thirteen()
    {
        Assert.Equal(Enumerable.Range(2, 12), Lt.Boosters.Select(b => b.Level));
        Assert.Equal(12, Lt.LevelCosts.Count);
        Assert.Equal(30, Lt.LevelCosts[0]);
    }

    [Fact]
    public void The_modifier_relics_are_never_offered_anywhere()
    {
        foreach (var pool in Enum.GetValues<RelicAuthoring.Pool>().Where(p => p != RelicAuthoring.Pool.Event))
            Assert.DoesNotContain(FinalRelics.Pool(pool, RelicAuthoring.Eligibility.Lieutenant), r => r.Id.StartsWith(ModifierRelics.Prefix, StringComparison.Ordinal));
    }

    // The rebuilt Apprentice on the same pattern: 30 cards (the 6 Rares of Act I among them) and 10 relics to start.
    private static readonly Progression.Definition Zl = Progression.Apprentice;

    [Fact]
    public void His_start_and_boosters_hold_every_card_and_relic_of_his_exactly_once()
    {
        var pool = ZlCards.Commons().Concat(ZlCards.Uncommons()).Concat(ZlCards.Rares())
            .Select(c => c.Id).Where(id => !id.EndsWith('+')).Order().ToList();
        var listed = Zl.StartCards.Concat(Zl.Boosters.SelectMany(b => b.Cards)).ToList();
        Assert.Equal(listed.Count, listed.Distinct().Count());
        Assert.Equal(pool, listed.Order().ToList());
        Assert.Equal(30, Zl.StartCards.Count);

        var relics = ZlRelics.All().Select(r => r.Id).Order().ToList();
        var listedRelics = Zl.StartRelics.Concat(Zl.Boosters.SelectMany(b => b.Relics)).ToList();
        Assert.Equal(listedRelics.Count, listedRelics.Distinct().Count());
        Assert.Equal(relics, listedRelics.Order().ToList());
        Assert.Equal(10, Zl.StartRelics.Count);
        Assert.Equal(Enumerable.Range(2, 12), Zl.Boosters.Select(b => b.Level));
    }

    // Every card he starts with can be offered in Act I.
    [Fact]
    public void His_start_cards_are_all_offered_in_act_one()
    {
        var actOne = ZlCards.RewardPool(1).Select(c => c.Id).ToHashSet();
        Assert.All(Zl.StartCards, id => Assert.Contains(id, actOne));
    }

    [Fact]
    public void The_game_document_carries_both_progressions()
    {
        Assert.Contains(Progression.All, d => d.Character == ZlCharacter.Id);
        Assert.Contains(Progression.All, d => d.Character == "lieutenant");
    }
    // The rebuilt Bureaucrat on the same pattern: 30 cards and his 4 Common forms to start, every form and card once.
    private static readonly Progression.Definition Bu = Progression.Bureaucrat;

    [Fact]
    public void The_bureaucrats_start_and_boosters_hold_every_card_form_and_relic_of_his_exactly_once()
    {
        var pool = BnbContent.Converter.Bureaucrat.BuCards.RewardPool(5).Select(c => c.Id).Order().ToList();
        var listed = Bu.StartCards.Concat(Bu.Boosters.SelectMany(b => b.Cards)).ToList();
        Assert.Equal(listed.Count, listed.Distinct().Count());
        Assert.Equal(pool, listed.Order().ToList());
        Assert.Equal(34, Bu.StartCards.Count);

        var relics = BnbContent.Converter.Bureaucrat.BuRelics.All().Select(r => r.Id).Order().ToList();
        var listedRelics = Bu.StartRelics.Concat(Bu.Boosters.SelectMany(b => b.Relics)).ToList();
        Assert.Equal(listedRelics.Count, listedRelics.Distinct().Count());
        Assert.Equal(relics, listedRelics.Order().ToList());
        Assert.Equal(9, Bu.StartRelics.Count);
        Assert.Equal(Enumerable.Range(2, 12), Bu.Boosters.Select(b => b.Level));
        var actOne = BnbContent.Converter.Bureaucrat.BuCards.RewardPool(1).Select(c => c.Id).ToHashSet();
        Assert.All(Bu.StartCards, id => Assert.Contains(id, actOne));
        Assert.Contains(Progression.All, d => d.Character == "bureaucrat");
    }
}
