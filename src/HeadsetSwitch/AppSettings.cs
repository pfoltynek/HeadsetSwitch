using Microsoft.Win32;

namespace HeadsetSwitch;

/// <summary>Per-user settings in HKCU (no admin rights needed).</summary>
internal static class AppSettings
{
    private static string SettingsKey => TestMode.Current.SettingsKey;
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

    /// <summary>"auto" (default) or a code from Localization.SupportedLanguages.</summary>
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

    // Test mode must not touch the real Run key.
    private static bool _testAutoStart;

    public static bool AutoStart
    {
        get
        {
            if (TestMode.Current.Enabled) return _testAutoStart;
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(RunValue) is string;
        }
        set
        {
            if (TestMode.Current.Enabled) { _testAutoStart = value; return; }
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
            if (TestMode.Current.Enabled) return null;
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(RunValue) as string;
        }
    }

    /// <summary>Removes all app settings (uninstall).</summary>
    public static void DeleteAll() => Registry.CurrentUser.DeleteSubKeyTree(SettingsKey, throwOnMissingSubKey: false);

    /// <summary>
    /// Shows the tray icon next to the clock instead of the ^ overflow, but only when our
    /// NotifyIconSettings entry has no IsPromoted yet (a manual hide is respected; a new entry
    /// after an update inherits the choice from the previous one). Explorer creates the entry
    /// some time after the icon first appears, so callers retry until this returns true.
    /// </summary>
    /// <returns>true when our entry was found and is settled.</returns>
    public static bool TryPinTrayIconOnce()
    {
        if (TestMode.Current.Enabled || Environment.ProcessPath is not { } exe) return true;

        using var root = Registry.CurrentUser.OpenSubKey(@"Control Panel\NotifyIconSettings");
        if (root is null) return false;

        var entries = new List<NotifyIconEntry>();
        foreach (var name in root.GetSubKeyNames())
        {
            using var entry = root.OpenSubKey(name);
            if (entry is null) continue;
            entries.Add(new NotifyIconEntry(name,
                entry.GetValue("ExecutablePath") as string,
                entry.GetValue("IsPromoted") as int?));
        }

        var decision = TrayPromotion.Decide(entries, exe,
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
        if (decision.TargetId is null) return false;
        if (decision.Value is not { } value) return true;

        using var target = root.OpenSubKey(decision.TargetId, writable: true);
        target?.SetValue("IsPromoted", value, RegistryValueKind.DWord);
        return true;
    }

    /// <summary>Keeps the Run entry pointing at the current exe if the app was moved.</summary>
    public static void RefreshAutoStartPath()
    {
        if (AutoStart) AutoStart = true;
    }
}
