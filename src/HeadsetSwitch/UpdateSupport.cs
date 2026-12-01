namespace HeadsetSwitch;

internal enum UpdateResult { UpToDate, Downloaded, Error, NotInstalled }

internal static class UpdateMessages
{
    public static string ResourceKey(UpdateResult result) => result switch
    {
        UpdateResult.UpToDate => "UpdateUpToDate",
        UpdateResult.Downloaded => "UpdateDownloaded",
        UpdateResult.Error => "UpdateError",
        UpdateResult.NotInstalled => "UpdateNotInstalled",
        _ => throw new ArgumentOutOfRangeException(nameof(result), result, null),
    };
}

internal static class UpdateSchedule
{
    /// <summary>A last check in the future (clock change, corrupt value) counts as due.</summary>
    public static bool IsDue(DateTimeOffset? lastCheck, DateTimeOffset now, TimeSpan interval) =>
        lastCheck is not { } last || last > now || now - last >= interval;
}

/// <summary>Allows only one update check at a time.</summary>
internal sealed class UpdateGuard
{
    private int _running;

    public bool TryEnter() => Interlocked.CompareExchange(ref _running, 1, 0) == 0;

    public void Exit() => Volatile.Write(ref _running, 0);
}
