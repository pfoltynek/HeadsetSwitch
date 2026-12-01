using System.Diagnostics;

namespace HeadsetSwitch;

/// <summary>First-run wizard logic: when to force the Settings window open.</summary>
internal static class FirstRun
{
    public const string BluetoothSettingsUri = "ms-settings:bluetooth";

    public static bool ShouldShow(string? selectedDevice, bool firstRunDone, bool isCliInvocation) =>
        !isCliInvocation && !firstRunDone && string.IsNullOrWhiteSpace(selectedDevice);

    public static void OpenBluetoothSettings()
    {
        try { Process.Start(new ProcessStartInfo(BluetoothSettingsUri) { UseShellExecute = true }); }
        catch (Exception ex) { Log.Write($"Open {BluetoothSettingsUri}: {ex.Message}"); }
    }
}
