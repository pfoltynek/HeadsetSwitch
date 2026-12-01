using System.Collections;
using System.Collections.Generic;
using Xunit;
namespace HeadsetSwitch.Tests;

public class TestModeTests
{
    private static TestMode Of(params (string k, string v)[] kv)
    {
        var d = new Hashtable();
        foreach (var (k, v) in kv) d[k] = v;
        return TestMode.FromEnvironment(d);
    }

    [Fact] public void FromEnvironment_Empty_Disabled() => Assert.False(Of().Enabled);
    [Fact] public void FromEnvironment_ModeOne_Enabled() => Assert.True(Of(("HEADSETSWITCH_TEST_MODE", "1")).Enabled);
    [Theory]
    [InlineData("0")] [InlineData("")] [InlineData("true")] [InlineData("2")]
    public void FromEnvironment_ModeOther_Disabled(string v) => Assert.False(Of(("HEADSETSWITCH_TEST_MODE", v)).Enabled);

    [Fact]
    public void FromEnvironment_NullDictionary_Disabled()
        => Assert.False(TestMode.FromEnvironment(null!).Enabled);

    [Theory]
    [InlineData("dark", AppTheme.Dark)] [InlineData("DARK", AppTheme.Dark)]
    [InlineData("Light", AppTheme.Light)] [InlineData("light", AppTheme.Light)]
    public void FromEnvironment_ThemeOverride_Parsed(string v, AppTheme t)
        => Assert.Equal(t, Of(("HEADSETSWITCH_TEST_MODE", "1"), ("HEADSETSWITCH_TEST_THEME", v)).ThemeOverride);

    [Theory]
    [InlineData("blue")] [InlineData("")] [InlineData("0")] [InlineData(" dark ")]
    public void FromEnvironment_ThemeInvalid_NoOverride(string v)
        => Assert.Null(Of(("HEADSETSWITCH_TEST_MODE", "1"), ("HEADSETSWITCH_TEST_THEME", v)).ThemeOverride);

    [Fact]
    public void FromEnvironment_ThemeWithoutTestMode_Ignored()
        => Assert.Null(Of(("HEADSETSWITCH_TEST_THEME", "dark")).ThemeOverride);

    [Fact]
    public void SettingsKey_Disabled_Production()
        => Assert.Equal(@"Software\HeadsetSwitch", Of().SettingsKey);

    [Fact]
    public void SettingsKey_Enabled_TestKey()
        => Assert.Equal(@"Software\HeadsetSwitch.Test", Of(("HEADSETSWITCH_TEST_MODE", "1")).SettingsKey);

    [Fact]
    public void MutexName_Enabled_DiffersFromProduction()
    {
        var prod = Of().MutexName;
        Assert.Equal(@"Local\HeadsetSwitch.SingleInstance", prod);
        Assert.NotEqual(prod, Of(("HEADSETSWITCH_TEST_MODE", "1")).MutexName);
    }

    [Fact]
    public void SimulatedUpdateVersion_TestModeAndValue_Parsed()
        => Assert.Equal("9.9.9", Of(("HEADSETSWITCH_TEST_MODE", "1"), ("HEADSETSWITCH_TEST_UPDATE", "9.9.9")).SimulatedUpdateVersion);

    [Theory]
    [InlineData("")] [InlineData("   ")]
    public void SimulatedUpdateVersion_EmptyOrBlank_Null(string v)
        => Assert.Null(Of(("HEADSETSWITCH_TEST_MODE", "1"), ("HEADSETSWITCH_TEST_UPDATE", v)).SimulatedUpdateVersion);

    [Fact]
    public void SimulatedUpdateVersion_WithoutTestMode_Null()
        => Assert.Null(Of(("HEADSETSWITCH_TEST_UPDATE", "9.9.9")).SimulatedUpdateVersion);

    [Fact]
    public void SimulatedUpdateVersion_NotSet_Null()
        => Assert.Null(Of(("HEADSETSWITCH_TEST_MODE", "1")).SimulatedUpdateVersion);
}
