namespace HeadsetSwitch;

/// <summary>The pre-Velopack install made by scripts\install.ps1 (%LOCALAPPDATA%\Programs\HeadsetSwitch).</summary>
internal static class LegacyInstall
{
    public static string GetDirectory(string localAppData)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(localAppData);
        return Path.Combine(localAppData, "Programs", "HeadsetSwitch");
    }

    /// <summary>True when <paramref name="path"/> is the directory itself or inside it (after resolving "..").</summary>
    public static bool IsInLegacyDirectory(string? path, string legacyDir)
    {
        if (string.IsNullOrWhiteSpace(path)) return false;
        try
        {
            var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(legacyDir));
            var full = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
            return full.Equals(root, StringComparison.OrdinalIgnoreCase)
                || full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
        }
        catch (ArgumentException)
        {
            return false;
        }
        catch (NotSupportedException)
        {
            return false;
        }
    }

    /// <summary>True when the Run value launches an exe from the legacy directory.</summary>
    public static bool ShouldRewriteRunValue(string? runValue, string legacyDir)
    {
        if (string.IsNullOrWhiteSpace(runValue)) return false;
        var value = runValue.Trim();
        if (value[0] == '"')
        {
            var end = value.IndexOf('"', 1);
            if (end < 0) return false;
            value = value[1..end];
        }
        return IsInLegacyDirectory(value, legacyDir);
    }

    /// <summary>
    /// Whether the install hook should write the Run value (pointing it to the installed exe). Autostart that is on
    /// (any non-blank Run value, e.g. a dev build or the legacy install) is kept on and redirected to the installed
    /// exe. With no value: a fresh install turns autostart on; a migrated legacy install keeps it off, as it was.
    /// </summary>
    public static bool ShouldEnableAutoStartOnInstall(bool legacyDirExists, string? runValue, string legacyDir) =>
        !string.IsNullOrWhiteSpace(runValue) || !legacyDirExists;
}
