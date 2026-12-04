using BnbContent.Converter.Playtest;
using RogueDeck.Run;

namespace BnbContent.Tests;

// The shelved Bureaucrat's part of this class (Converter/Archived.cs, 2026-12-04).
public partial class AuditTests
{
    // Dubious Authority beside Strong Binder: the attack is blocked entirely and the Doubt is still spent by it —
    // so the Paperwork must come. It did not while the rule asked for damage dealt.
    [Fact]
    public void Dubious_authority_answers_an_attack_the_hero_blocked_entirely()
    {
        var striker = Audit.Dummy(Game, strikes: true, energy: 6);
        string[] deck = ["strong_binder", "dubious_authority", "paper_cut", "paper_cut", "paper_cut"];
        var trace = Audit.Fight(Game, striker, deck, null, Audit.Plays("strong_binder", "dubious_authority"));
        Assert.Null(trace.Error);

        var afterTheBlow = trace.Snaps[2];
        Assert.Equal(trace.Snaps[0].HeroHp, afterTheBlow.HeroHp); // blocked: no health lost
        Assert.True(afterTheBlow.EnemyStatuses.GetValueOrDefault(Converter.Cards.Keywords.Paperwork) >= 2,
            "the Doubt was spent on a blocked attack and Dubious Authority filed nothing");
    }

    // Paperwork ticks at the end of every enemy turn and never decays: the whole reason the audit watches rounds.
    [Fact]
    public void Permit_a38_s_paperwork_takes_five_on_each_enemy_turn_it_is_watched()
    {
        var audit = Audit.AuditCard(Game, "permit_a38");
        var lost = audit.Quiet.Snaps.Zip(audit.QuietBase.Snaps, (with, without) => without.EnemyHp - with.EnemyHp).ToList();
        // start of turn 1, after the play, then the start of turns 2, 3, 4, 5.
        Assert.Equal([0, 0, 5, 10, 15, 20], lost);
    }
}
