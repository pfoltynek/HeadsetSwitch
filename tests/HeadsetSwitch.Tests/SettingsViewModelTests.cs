namespace HeadsetSwitch.Tests;

public class SettingsViewModelTests
{
    [Fact]
    public void BuildRunCommand_PathWithSpaces_IsQuoted() =>
        Assert.Equal("\"" + @"C:\Users\A B\HeadsetSwitch.exe" + "\"",
            SettingsViewModel.BuildRunCommand(@"C:\Users\A B\HeadsetSwitch.exe"));

    [Fact]
    public void BuildRunCommand_PlainPath_IsQuotedLikeInstallScript() =>
        Assert.Equal("\"" + @"C:\x\HeadsetSwitch.exe" + "\"", SettingsViewModel.BuildRunCommand(@"C:\x\HeadsetSwitch.exe"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void BuildRunCommand_NullOrBlankPath_Throws(string? path) =>
        Assert.ThrowsAny<ArgumentException>(() => SettingsViewModel.BuildRunCommand(path!));
}
