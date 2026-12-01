using System.Diagnostics;

namespace HeadsetSwitch;

internal enum FirstRunAction { None, ChooseHint, PairHint }

/// <summary>First-run logic: which hint balloon (if any) to show after the first device enumeration.</summary>
internal static class FirstRun
{
    public const string BluetoothSettingsUri = "ms-settings:bluetooth";

    public static FirstRunAction Decide(string? selectedDevice, bool firstRunDone, bool isCli, int pairedCount)
    {
        if (isCli || firstRunDone || !string.IsNullOrWhiteSpace(selectedDevice)) return FirstRunAction.None;
        return pairedCount > 0 ? FirstRunAction.ChooseHint : FirstRunAction.PairHint;
    }

    public static void OpenBluetoothSettings()
    {
        try { Process.Start(new ProcessStartInfo(BluetoothSettingsUri) { UseShellExecute = true }); }
        catch (Exception ex) { Log.Write($"Open {BluetoothSettingsUri}: {ex.Message}"); }
    }
}
