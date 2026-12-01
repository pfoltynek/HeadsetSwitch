namespace HeadsetSwitch;

/// <summary>Pure mapping logic of the Settings window (kept free of WinForms so it can be tested).</summary>
internal static class SettingsViewModel
{
    public static readonly IReadOnlyList<string> LanguageCodes = ["auto", "en", "cs"];

    public static int LanguageIndex(string? code)
    {
        for (var i = 0; i < LanguageCodes.Count; i++)
            if (string.Equals(LanguageCodes[i], code, StringComparison.OrdinalIgnoreCase)) return i;
        return 0;
    }

    public static string LanguageFromIndex(int index) =>
        index >= 0 && index < LanguageCodes.Count ? LanguageCodes[index] : LanguageCodes[0];

    public static int SelectedDeviceIndex(IReadOnlyList<BtAudioDevice> devices, string? storedKey)
    {
        if (string.IsNullOrEmpty(storedKey)) return -1;
        for (var i = 0; i < devices.Count; i++)
            if (string.Equals(devices[i].Key, storedKey, StringComparison.OrdinalIgnoreCase)) return i;
        return -1;
    }

    public static string? DeviceKeyAt(IReadOnlyList<BtAudioDevice> devices, int index) =>
        index >= 0 && index < devices.Count ? devices[index].Key : null;

    public static bool ShowNoHeadphonesHint(IReadOnlyList<BtAudioDevice>? devices) => devices is null || devices.Count == 0;

    /// <summary>Run-key value; quoted like scripts/install.ps1 does.</summary>
    public static string BuildRunCommand(string exePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(exePath);
        return $"\"{exePath}\"";
    }
}
