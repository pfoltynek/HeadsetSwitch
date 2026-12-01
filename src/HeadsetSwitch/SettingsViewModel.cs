namespace HeadsetSwitch;

/// <summary>Auto-start Run-key helpers (kept free of registry access so they can be tested).</summary>
internal static class SettingsViewModel
{
    /// <summary>Run-key value; quoted like scripts/install.ps1 does.</summary>
    public static string BuildRunCommand(string exePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(exePath);
        return $"\"{exePath}\"";
    }
}
