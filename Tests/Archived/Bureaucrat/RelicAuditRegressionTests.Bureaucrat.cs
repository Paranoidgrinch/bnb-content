using System.Text.RegularExpressions;
using BnbContent.Converter;
using BnbContent.Converter.Playtest;

namespace BnbContent.Tests;

// The shelved Bureaucrat's part of this class (Converter/Archived.cs, 2026-12-04).
public partial class RelicAuditRegressionTests
{
    [Fact]
    public void The_concordance_medallion_copies_your_filing_to_the_other_enemies_and_never_to_you()
    {
        var did = Did("concordance_medallion");
        Assert.True(Times(did, "enemy status paperwork") + Times(did, "enemy status doubt") > 0, did);
        Assert.Equal(0, Times(did, "hero status"));
    }
}
