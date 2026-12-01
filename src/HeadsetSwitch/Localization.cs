using System.Globalization;

namespace HeadsetSwitch;

/// <summary>Chooses the UI language (setting "auto" | "en" | "cs") and applies it process-wide.</summary>
internal static class Localization
{
    /// <summary>Raised after <see cref="Apply"/> so the UI can rebuild its texts.</summary>
    public static event Action? Changed;

    // Captured before Apply overrides CurrentUICulture, so "auto" keeps following the OS.
    private static readonly CultureInfo OsCulture = CultureInfo.CurrentUICulture;

    public static CultureInfo ResolveCulture(string? setting, CultureInfo osUiCulture) =>
        setting?.Trim().ToLowerInvariant() switch
        {
            "en" => CultureInfo.GetCultureInfo("en"),
            "cs" => CultureInfo.GetCultureInfo("cs"),
            _ => osUiCulture.TwoLetterISOLanguageName == "cs" ? CultureInfo.GetCultureInfo("cs") : CultureInfo.GetCultureInfo("en"),
        };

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
