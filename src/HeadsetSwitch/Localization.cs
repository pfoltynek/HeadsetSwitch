using System.Globalization;

namespace HeadsetSwitch;

/// <summary>Chooses the UI language (setting "auto" or a supported language code) and applies it process-wide.</summary>
internal static class Localization
{
    /// <summary>Raised after <see cref="Apply"/> so the UI can rebuild its texts.</summary>
    public static event Action? Changed;

    // Captured before Apply overrides CurrentUICulture, so "auto" keeps following the OS.
    private static readonly CultureInfo OsCulture = CultureInfo.CurrentUICulture;

    public sealed record Language(string Code, string Endonym);

    /// <summary>Languages in menu order; English is the neutral resource, the rest are satellite assemblies.</summary>
    public static readonly IReadOnlyList<Language> SupportedLanguages =
    [
        new("en", "English"), new("cs", "Čeština"), new("sk", "Slovenčina"), new("de", "Deutsch"),
        new("pl", "Polski"), new("fr", "Français"), new("es", "Español"), new("it", "Italiano"),
    ];

    private static bool IsSupported(string? code) => SupportedLanguages.Any(l => l.Code == code);

    public static CultureInfo ResolveCulture(string? setting, CultureInfo osUiCulture)
    {
        var code = setting?.Trim().ToLowerInvariant();
        if (!IsSupported(code)) code = osUiCulture.TwoLetterISOLanguageName;
        return CultureInfo.GetCultureInfo(IsSupported(code) ? code! : "en");
    }

    /// <summary>Applies the language setting; null reads it from <see cref="AppSettings.Language"/>.</summary>
    public static void Apply(string? setting = null)
    {
        string? value;
        try { value = setting ?? AppSettings.Language; }
        catch (Exception ex) { Log.Write($"Read language setting: {ex.Message}"); value = null; }

        var culture = ResolveCulture(value, OsCulture);
        Strings.Culture = culture;
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        Changed?.Invoke();
    }
}
