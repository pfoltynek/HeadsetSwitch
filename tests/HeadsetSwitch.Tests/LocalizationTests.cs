using System.Globalization;

namespace HeadsetSwitch.Tests;

public class LocalizationTests
{
    [Theory]
    [InlineData("auto", "cs-CZ", "cs")]
    [InlineData("auto", "cs", "cs")]
    [InlineData("auto", "en-US", "en")]
    [InlineData("auto", "de-DE", "en")]
    [InlineData("en", "cs-CZ", "en")]
    [InlineData("cs", "en-US", "cs")]
    [InlineData("cs", "de-DE", "cs")]
    [InlineData("CS", "en-US", "cs")]
    [InlineData(null, "cs-CZ", "cs")]
    [InlineData(null, "de-DE", "en")]
    [InlineData("", "cs-CZ", "cs")]
    [InlineData("fr", "cs-CZ", "cs")]
    [InlineData("garbage", "de-DE", "en")]
    public void ResolveCulture_Setting_ReturnsExpectedLanguage(string? setting, string os, string expected)
    {
        var result = Localization.ResolveCulture(setting, CultureInfo.GetCultureInfo(os));
        Assert.Equal(expected, result.TwoLetterISOLanguageName);
    }

    [Fact]
    public void ResolveCulture_InvariantOsCulture_ReturnsEnglish()
    {
        var result = Localization.ResolveCulture("auto", CultureInfo.InvariantCulture);
        Assert.Equal("en", result.TwoLetterISOLanguageName);
    }
}
