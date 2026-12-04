using BnbContent.Converter.Playtest;
using RogueDeck.Run;

namespace BnbContent.Tests;

// The audit (CONTENT_FIX_PLAN F5) is only worth its report if it measures: these pin the harness to things whose
// answer is known, and prove it flags a text that lies.
public partial class AuditTests
{
    private static RunBlueprint Game => FightProbe.Game;

    [Fact]
    public void Paper_cut_takes_exactly_six_off_the_quiet_dummy_on_the_turn_it_is_played()
    {
        var audit = Audit.AuditCard(Game, "paper_cut");
        Assert.Null(audit.Quiet.Error);
        Assert.Equal(6, audit.QuietBase.AfterPlay.EnemyHp - audit.Quiet.AfterPlay.EnemyHp);
        Assert.DoesNotContain(Audit.Judge(Game, audit, starterFloor: 0), f => f.Severity is "BUG" or "SIDE");
    }

    // The direction: the same fight read against a text that promises more must be flagged.
    [Fact]
    public void A_text_that_promises_more_than_the_card_does_is_a_bug()
    {
        var honest = Audit.AuditCard(Game, "paper_cut");
        var lying = honest with { Text = "Deal 9 damage." };
        Assert.Contains(Audit.Judge(Game, lying, starterFloor: 0), f => f.Severity == "BUG");
    }

    // A relic with a plain opening effect shows it: Binder's Awl opens every fight with a card more (Rootbound
    // Walking Staff did this until 2026-11-20, when its opening went to the road).
    [Fact]
    public void A_relic_s_opening_block_is_seen_by_the_relic_fight()
    {
        var audit = Audit.AuditRelic(Game, "binders_awl");
        Assert.Null(audit.Quiet.Error);
        Assert.Equal(1, audit.Quiet.Start.Hand - audit.QuietBase.Start.Hand);
        Assert.DoesNotContain(Audit.JudgeRelic(Game, audit), f => f.Severity == "UNUSED");
    }

    // ── the three findings the audit made and 2026-09-28 fixed — each pinned so it stays fixed ──────────────

    // "Gain 1 Energy" on a full pool gave nothing: energy was capped at its max. A gain may pass it now.
    [Fact]
    public void Gain_one_energy_on_a_full_pool_is_one_more_energy()
    {
        var audit = Audit.AuditCard(Game, "sanctioned_charm");
        Assert.Null(audit.Quiet.Error);
        Assert.Equal(1, audit.Quiet.AfterPlay.Energy - audit.QuietBase.AfterPlay.Energy + audit.Cost);
    }

}
