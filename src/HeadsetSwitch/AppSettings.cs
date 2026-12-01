using Microsoft.Win32;

namespace HeadsetSwitch;

/// <summary>Per-user settings in HKCU (no admin rights needed).</summary>
internal static class AppSettings
{
    private const string SettingsKey = @"Software\HeadsetSwitch";
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string RunValue = "HeadsetSwitch";

    public static string? SelectedDevice
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(SettingsKey);
            return key?.GetValue("SelectedDevice") as string;
        }
        set
        {
            using var key = Registry.CurrentUser.CreateSubKey(SettingsKey);
            if (value is null) key.DeleteValue("SelectedDevice", false);
            else key.SetValue("SelectedDevice", value);
        }
    }

    public static DateTimeOffset? LastUpdateCheck
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(SettingsKey);
            return key?.GetValue("LastUpdateCheck") is string s &&
                DateTimeOffset.TryParse(s, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.RoundtripKind, out var t) ? t : null;
        }
        set
        {
            using var key = Registry.CurrentUser.CreateSubKey(SettingsKey);
            key.SetValue("LastUpdateCheck", value?.ToString("O", System.Globalization.CultureInfo.InvariantCulture) ?? "");
        }
    }

    public static bool FirstRunDone
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(SettingsKey);
            return key?.GetValue("FirstRunDone") is int done && done != 0;
        }
        set
        {
            using var key = Registry.CurrentUser.CreateSubKey(SettingsKey);
            key.SetValue("FirstRunDone", value ? 1 : 0, RegistryValueKind.DWord);
        }
    }

    /// <summary>"auto" (default), "en" or "cs".</summary>
    public static string Language
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(SettingsKey);
            return key?.GetValue("Language") as string ?? "auto";
        }
        set
        {
            using var key = Registry.CurrentUser.CreateSubKey(SettingsKey);
            key.SetValue("Language", value);
        }
    }

    public static bool AutoStart
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(RunValue) is string;
        }
        set
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKey);
            if (!value) key.DeleteValue(RunValue, false);
            else if (Environment.ProcessPath is { } exe) key.SetValue(RunValue, SettingsViewModel.BuildRunCommand(exe));
        }
    }

    /// <summary>Raw Run value (the launch command) or null when autostart is off.</summary>
    public static string? AutoStartCommand
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(RunValue) as string;
        }
    }

    /// <summary>Removes all app settings (uninstall).</summary>
    public static void DeleteAll() => Registry.CurrentUser.DeleteSubKeyTree(SettingsKey, throwOnMissingSubKey: false);

    /// <summary>
    /// Shows the tray icon next to the clock instead of the ^ overflow, once per install,
    /// so a later manual unpin by the user is respected. Explorer creates the
    /// NotifyIconSettings entry some time after the icon first appears, so callers retry.
    /// </summary>
    /// <returns>true when done (now or earlier).</returns>
    public static bool TryPinTrayIconOnce()
    {
        using var settings = Registry.CurrentUser.CreateSubKey(SettingsKey);
        if (settings.GetValue("TrayPinned") is int pinned && pinned != 0) return true;

        using var root = Registry.CurrentUser.OpenSubKey(@"Control Panel\NotifyIconSettings");
        if (root is null) return false;

        foreach (var name in root.GetSubKeyNames())
        {
            using var entry = root.OpenSubKey(name, writable: true);
            if (entry?.GetValue("ExecutablePath") is not string path ||
                !string.Equals(path, Environment.ProcessPath, StringComparison.OrdinalIgnoreCase))
                continue;

            entry.SetValue("IsPromoted", 1, RegistryValueKind.DWord);
            settings.SetValue("TrayPinned", 1, RegistryValueKind.DWord);
            return true;
        }
        return false;
    }

    /// <summary>Keeps the Run entry pointing at the current exe if the app was moved.</summary>
    public static void RefreshAutoStartPath()
    {
        if (AutoStart) AutoStart = true;
    }
}
