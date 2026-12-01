namespace HeadsetSwitch.Tests;

// Proposed API (see SEAM):
//   record NotifyIconEntry(string Id, string? ExecutablePath, int? IsPromoted);
//   record PromotionDecision(string? TargetId, int? Value);   // TargetId null = our entry not found yet (retry)
//   static class TrayPromotion {
//     PromotionDecision Decide(IReadOnlyList<NotifyIconEntry> entries, string exePath, string localAppData);
//     string? NormalizePath(string? path, string localAppData);
//   }
public class TrayPromotionTests
{
    private const string Local = @"C:\Users\u\AppData\Local";
    private const string Guid = "{F1B32785-6FBA-4FCF-9D55-7B8E7F157091}";
    private const string NewExe = Local + @"\HeadsetSwitch\current\HeadsetSwitch.exe";
    private const string OldExe = Local + @"\Programs\HeadsetSwitch\HeadsetSwitch.exe";

    private static PromotionDecision Decide(params NotifyIconEntry[] e) => TrayPromotion.Decide(e, NewExe, Local);

    [Fact]
    public void Decide_NoEntries_NoTarget()
        => Assert.Null(Decide().TargetId);

    [Fact]
    public void Decide_OnlyForeignEntries_NoTarget()
        => Assert.Null(Decide(new NotifyIconEntry("1", @"C:\Other\app.exe", 1)).TargetId);

    [Fact]
    public void Decide_FreshInstall_PromotesOurEntryTo1()
    {
        var d = Decide(new NotifyIconEntry("a", @"C:\Other\app.exe", 0), new("b", NewExe, null));
        Assert.Equal("b", d.TargetId);
        Assert.Equal(1, d.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void Decide_UpdateWithOlderEntry_CopiesPreviousChoice(int previous)
    {
        var d = Decide(new NotifyIconEntry("old", OldExe, previous), new("new", NewExe, null));
        Assert.Equal("new", d.TargetId);
        Assert.Equal(previous, d.Value);
    }

    [Fact]
    public void Decide_OlderEntryWithoutIsPromoted_IsIgnoredAndPromotes()
    {
        var d = Decide(new NotifyIconEntry("old", OldExe, null), new("new", NewExe, null));
        Assert.Equal("new", d.TargetId);
        Assert.Equal(1, d.Value);
    }

    [Fact]
    public void Decide_OurEntryAlreadyHasValue_DoesNotWrite()
    {
        var d = Decide(new NotifyIconEntry("new", NewExe, 0), new("old", OldExe, 1));
        Assert.Null(d.Value);
    }

    [Fact]
    public void Decide_OtherAppNamedDifferently_IsNotTreatedAsPrevious()
    {
        var d = Decide(new NotifyIconEntry("x", Local + @"\Foo\NotHeadsetSwitch.exe", 0), new("new", NewExe, null));
        Assert.Equal(1, d.Value);
    }

    [Fact]
    public void Decide_KnownFolderGuidPath_MatchesOurExe()
    {
        var d = Decide(new NotifyIconEntry("k", Guid + @"\HeadsetSwitch\current\HeadsetSwitch.exe", null));
        Assert.Equal("k", d.TargetId);
    }

    [Fact]
    public void Decide_KnownFolderGuidOldEntry_CountsAsPrevious()
    {
        var d = Decide(new NotifyIconEntry("old", Guid + @"\Programs\HeadsetSwitch\HeadsetSwitch.exe", 0), new("new", NewExe, null));
        Assert.Equal(0, d.Value);
    }

    [Fact]
    public void Decide_PathCaseDiffers_Matches()
    {
        var d = Decide(new NotifyIconEntry("k", NewExe.ToUpperInvariant(), null));
        Assert.Equal("k", d.TargetId);
    }

    [Fact]
    public void Decide_NullPathEntries_AreSkipped()
    {
        var d = Decide(new NotifyIconEntry("n", null, 1), new("new", NewExe, null));
        Assert.Equal("new", d.TargetId);
    }

    [Fact]
    public void Decide_NullEntriesList_Throws()
        => Assert.Throws<ArgumentNullException>(() => TrayPromotion.Decide(null!, NewExe, Local));

    [Fact]
    public void NormalizePath_GuidPrefix_ExpandsToLocalAppData()
        => Assert.Equal(OldExe, TrayPromotion.NormalizePath(Guid + @"\Programs\HeadsetSwitch\HeadsetSwitch.exe", Local));

    [Fact]
    public void NormalizePath_PlainPath_Unchanged()
        => Assert.Equal(@"D:\x\a.exe", TrayPromotion.NormalizePath(@"D:\x\a.exe", Local));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void NormalizePath_EmptyInput_ReturnsNull(string? p)
        => Assert.Null(TrayPromotion.NormalizePath(p, Local));

    private const string T1A = Local + @"\HeadsetSwitch\app-1\HeadsetSwitch.exe";
    private const string T1B = Local + @"\HeadsetSwitch\app-2\HeadsetSwitch.exe";

    [Fact]
    public void Decide_Tier1BeatsLegacyTier2()
    {
        var d = Decide(new NotifyIconEntry("leg", OldExe, 0), new NotifyIconEntry("v", T1A, 1), new NotifyIconEntry("new", NewExe, null));
        Assert.Equal(1, d.Value);
    }

    [Fact]
    public void Decide_WithinTier_SmallestPathWins()
    {
        var d = Decide(new NotifyIconEntry("b", T1B, 1), new NotifyIconEntry("a", T1A, 0), new NotifyIconEntry("new", NewExe, null));
        Assert.Equal(0, d.Value);
    }

    [Fact]
    public void Decide_EntryOutsideKnownLocations_IsIgnored()
    {
        var d = Decide(new NotifyIconEntry("dev", @"D:\dev\HeadsetSwitch.exe", 0), new NotifyIconEntry("new", NewExe, null));
        Assert.Equal(1, d.Value);
    }

    [Fact]
    public void Decide_Tier1EntryWithoutValue_FallsThroughToLegacy()
    {
        var d = Decide(new NotifyIconEntry("v", T1A, null), new NotifyIconEntry("leg", OldExe, 0), new NotifyIconEntry("new", NewExe, null));
        Assert.Equal(0, d.Value);
    }

    [Fact]
    public void Decide_GuidPrefixedLegacyPath_CountsAsLegacy()
    {
        var d = Decide(new NotifyIconEntry("leg", Guid + @"\Programs\HeadsetSwitch\HeadsetSwitch.exe", 0), new NotifyIconEntry("new", NewExe, null));
        Assert.Equal(0, d.Value);
    }
}
