using Microsoft.Win32;

namespace AirPodOnOff;

/// <summary>Per-user settings in HKCU (no admin rights needed).</summary>
internal static class AppSettings
{
    private const string SettingsKey = @"Software\AirPodOnOff";
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string RunValue = "AirPodOnOff";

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
            if (value) key.SetValue(RunValue, $"\"{Environment.ProcessPath}\"");
            else key.DeleteValue(RunValue, false);
        }
    }

    /// <summary>Keeps the Run entry pointing at the current exe if the app was moved.</summary>
    public static void RefreshAutoStartPath()
    {
        if (AutoStart) AutoStart = true;
    }
}
