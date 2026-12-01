namespace HeadsetSwitch;

/// <summary>One subkey of HKCU\Control Panel\NotifyIconSettings.</summary>
internal record NotifyIconEntry(string Id, string? ExecutablePath, int? IsPromoted);

/// <summary>TargetId null = our entry does not exist yet (retry); Value null = nothing to write.</summary>
internal record PromotionDecision(string? TargetId, int? Value);

/// <summary>Decides the IsPromoted value of our tray icon entry (pure logic, no registry access).</summary>
internal static class TrayPromotion
{
    private const string LocalAppDataGuid = "{F1B32785-6FBA-4FCF-9D55-7B8E7F157091}";
    private const string ExeName = "HeadsetSwitch.exe";

    /// <summary>
    /// Our entry (same normalized path, case-insensitive) with a value: no write. Without a value it gets
    /// the value of a previous HeadsetSwitch.exe entry that has one and lives under a known install location:
    /// first &lt;localAppData&gt;\HeadsetSwitch\ (Velopack), else &lt;localAppData&gt;\Programs\HeadsetSwitch\ (legacy);
    /// within one location the smallest path wins. Entries elsewhere (dev/worktree builds) are ignored.
    /// No such entry: 1. No entry of ours: TargetId null (retry).
    /// </summary>
    public static PromotionDecision Decide(IReadOnlyList<NotifyIconEntry> entries, string exePath, string localAppData)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var ours = NormalizePath(exePath, localAppData);

        NotifyIconEntry? target = null;
        NotifyIconEntry? previous = null;
        string? previousPath = null;
        var previousRank = 0;
        foreach (var e in entries)
        {
            var path = NormalizePath(e.ExecutablePath, localAppData);
            if (path is null) continue;

            if (string.Equals(path, ours, StringComparison.OrdinalIgnoreCase))
            {
                if (e.IsPromoted is not null) return new PromotionDecision(e.Id, null);
                target ??= e;
            }
            else if (e.IsPromoted is not null &&
                     string.Equals(Path.GetFileName(path), ExeName, StringComparison.OrdinalIgnoreCase) &&
                     InstallRank(path, localAppData) is { } rank &&
                     (previous is null || rank < previousRank ||
                      (rank == previousRank && string.Compare(path, previousPath, StringComparison.OrdinalIgnoreCase) < 0)))
            {
                previous = e;
                previousPath = path;
                previousRank = rank;
            }
        }

        return target is null
            ? new PromotionDecision(null, null)
            : new PromotionDecision(target.Id, previous?.IsPromoted ?? 1);
    }

    private static int? InstallRank(string path, string localAppData)
    {
        var root = localAppData.TrimEnd('\\') + '\\';
        if (path.StartsWith(root + @"Programs\HeadsetSwitch\", StringComparison.OrdinalIgnoreCase)) return 1;
        if (path.StartsWith(root + @"HeadsetSwitch\", StringComparison.OrdinalIgnoreCase)) return 0;
        return null;
    }

    /// <summary>Explorer may store the path with the LocalAppData known-folder GUID instead of the real folder.</summary>
    public static string? NormalizePath(string? path, string localAppData)
    {
        if (string.IsNullOrEmpty(path)) return null;
        if (path.StartsWith(LocalAppDataGuid, StringComparison.OrdinalIgnoreCase) &&
            (path.Length == LocalAppDataGuid.Length || path[LocalAppDataGuid.Length] is '\\' or '/'))
            return localAppData.TrimEnd('\\') + path[LocalAppDataGuid.Length..];
        return path;
    }
}
