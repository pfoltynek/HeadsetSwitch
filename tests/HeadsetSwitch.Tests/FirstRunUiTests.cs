namespace HeadsetSwitch.Tests;

public class FirstRunUiTests
{
    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    [InlineData(5, false)]
    public void ShowNoHeadphonesHint_PairedCount_ShownOnlyWhenEmpty(int count, bool expected)
    {
        var list = Enumerable.Range(0, count)
            .Select(i => new BtAudioDevice("k" + i, "n", false, Array.Empty<string>(), false, null)).ToList();
        Assert.Equal(expected, SettingsViewModel.ShowNoHeadphonesHint(list));
    }

    [Fact]
    public void ShowNoHeadphonesHint_Null_ReturnsTrue() =>
        Assert.True(SettingsViewModel.ShowNoHeadphonesHint(null));

    [Fact]
    public void BluetoothSettingsUri_Always_IsMsSettingsBluetooth() =>
        Assert.Equal("ms-settings:bluetooth", FirstRun.BluetoothSettingsUri);

    [Theory]
    [InlineData("FirstRunNoHeadphones")]
    [InlineData("FirstRunOpenBluetooth")]
    public void Strings_FirstRunText_ExistsAndNotEmpty(string name)
    {
        var p = typeof(Strings).GetProperty(name);
        Assert.NotNull(p);
        Assert.False(string.IsNullOrWhiteSpace((string?)p!.GetValue(null)));
    }
}
