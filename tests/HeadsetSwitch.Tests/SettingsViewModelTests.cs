namespace HeadsetSwitch.Tests;

public class SettingsViewModelTests
{
    private static BtAudioDevice Dev(string key) =>
        new(key, key, false, Array.Empty<string>(), false, null);

    [Fact]
    public void LanguageCodes_Always_AutoEnCsInOrder() =>
        Assert.Equal(new[] { "auto", "en", "cs" }, SettingsViewModel.LanguageCodes);

    [Theory]
    [InlineData("auto", 0)]
    [InlineData("en", 1)]
    [InlineData("cs", 2)]
    [InlineData("CS", 2)]
    [InlineData(null, 0)]
    [InlineData("", 0)]
    [InlineData("fr", 0)]
    public void LanguageIndex_StoredValue_MapsToOptionOrAutoForUnknown(string? stored, int expected) =>
        Assert.Equal(expected, SettingsViewModel.LanguageIndex(stored));

    [Theory]
    [InlineData(0, "auto")]
    [InlineData(1, "en")]
    [InlineData(2, "cs")]
    [InlineData(-1, "auto")]
    [InlineData(3, "auto")]
    public void LanguageFromIndex_Index_MapsToCodeOrAutoWhenOutOfRange(int index, string expected) =>
        Assert.Equal(expected, SettingsViewModel.LanguageFromIndex(index));

    [Fact]
    public void SelectedDeviceIndex_StoredKeyStillPaired_ReturnsItsIndex()
    {
        var list = new[] { Dev("a"), Dev("b"), Dev("c") };
        Assert.Equal(1, SettingsViewModel.SelectedDeviceIndex(list, "b"));
    }

    [Theory]
    [InlineData("gone")]
    [InlineData(null)]
    [InlineData("")]
    public void SelectedDeviceIndex_StoredKeyMissingOrNull_ReturnsMinusOne(string? stored) =>
        Assert.Equal(-1, SettingsViewModel.SelectedDeviceIndex(new[] { Dev("a") }, stored));

    [Fact]
    public void SelectedDeviceIndex_EmptyList_ReturnsMinusOne() =>
        Assert.Equal(-1, SettingsViewModel.SelectedDeviceIndex(Array.Empty<BtAudioDevice>(), "a"));

    [Theory]
    [InlineData(0, "a")]
    [InlineData(1, "b")]
    [InlineData(-1, null)]
    [InlineData(2, null)]
    public void DeviceKeyAt_Index_ReturnsKeyOrNullWhenOutOfRange(int index, string? expected) =>
        Assert.Equal(expected, SettingsViewModel.DeviceKeyAt(new[] { Dev("a"), Dev("b") }, index));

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
