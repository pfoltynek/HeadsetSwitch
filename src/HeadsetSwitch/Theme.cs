using Microsoft.Win32;

namespace HeadsetSwitch;

public enum AppTheme { Light, Dark }

/// <summary>Reads the Windows light/dark setting (apps for the menu, system for the taskbar/tray).</summary>
internal static class ThemeDetector
{
    private const string PersonalizeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

    // Only an explicit 0 means dark; a missing or unexpected value keeps the Windows default (light).
    public static AppTheme FromRegistry(object? value) => value is 0 ? AppTheme.Dark : AppTheme.Light;

    public static AppTheme SystemFromRegistry(object? value) => FromRegistry(value);

    public static AppTheme Apps() => TestMode.Current.ThemeOverride ?? FromRegistry(Read("AppsUseLightTheme"));

    public static AppTheme System() => TestMode.Current.ThemeOverride ?? SystemFromRegistry(Read("SystemUsesLightTheme"));

    private static object? Read(string name)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(PersonalizeKey);
            return key?.GetValue(name);
        }
        catch (Exception ex)
        {
            Log.Write($"Read theme setting {name}: {ex.Message}");
            return null;
        }
    }
}

internal sealed record MenuPalette(Color Background, Color Text, Color DisabledText, Color Hover, Color Separator)
{
    private static readonly MenuPalette LightPalette = new(
        Color.FromArgb(251, 251, 251), Color.FromArgb(26, 26, 26), Color.FromArgb(133, 133, 133),
        Color.FromArgb(237, 237, 237), Color.FromArgb(224, 224, 224));

    private static readonly MenuPalette DarkPalette = new(
        Color.FromArgb(44, 44, 44), Color.FromArgb(255, 255, 255), Color.FromArgb(140, 140, 140),
        Color.FromArgb(61, 61, 61), Color.FromArgb(69, 69, 69));

    public static MenuPalette For(AppTheme theme) => theme == AppTheme.Dark ? DarkPalette : LightPalette;
}

internal static class MenuMetrics
{
    public const int ItemHeight = 32;
    public const int Radius = 4;

    /// <summary>Scales logical pixels to the given DPI; a non-positive DPI leaves the value unchanged.</summary>
    public static int Scale(int logicalPx, int dpi) =>
        dpi <= 0 ? logicalPx : (int)Math.Round(logicalPx * dpi / 96.0, MidpointRounding.AwayFromZero);
}
