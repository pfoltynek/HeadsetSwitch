using System.Globalization;

namespace HeadsetSwitch.Tests;

public class LocalizationTests
{
    [Theory]
    [InlineData("auto", "cs-CZ", "cs")]
    [InlineData("auto", "cs", "cs")]
    [InlineData("auto", "en-US", "en")]
    [InlineData("en", "cs-CZ", "en")]
    [InlineData("cs", "en-US", "cs")]
    [InlineData("cs", "de-DE", "cs")]
    [InlineData("CS", "en-US", "cs")]
    [InlineData(null, "cs-CZ", "cs")]
    [InlineData(null, "de-DE", "de")]
    [InlineData("", "cs-CZ", "cs")]
    [InlineData("fr", "cs-CZ", "fr")]
    [InlineData("sk", "en-US", "sk")]
    [InlineData("de", "en-US", "de")]
    [InlineData("pl", "cs-CZ", "pl")]
    [InlineData("es", "en-US", "es")]
    [InlineData("it", "en-US", "it")]
    [InlineData(" De ", "en-US", "de")]
    [InlineData("auto", "de-DE", "de")]
    [InlineData("auto", "sk-SK", "sk")]
    [InlineData("auto", "pl-PL", "pl")]
    [InlineData("auto", "fr-CA", "fr")]
    [InlineData("auto", "es-MX", "es")]
    [InlineData("auto", "it-IT", "it")]
    [InlineData("auto", "ja-JP", "en")]
    [InlineData("ja", "de-DE", "de")]
    [InlineData("xx", "fr-FR", "fr")]
    [InlineData("garbage", "de-DE", "de")]
    [InlineData("garbage", "ja-JP", "en")]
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

    [Fact]
    public void SupportedLanguages_Always_ListsEightInMenuOrderWithEndonyms()
    {
        var l = Localization.SupportedLanguages.Select(x => (x.Code, x.Endonym)).ToArray();
        Assert.Equal(new[]
        {
            ("en", "English"), ("cs", "Čeština"), ("sk", "Slovenčina"), ("de", "Deutsch"),
            ("pl", "Polski"), ("fr", "Français"), ("es", "Español"), ("it", "Italiano"),
        }, l);
    }
}
