using System.Runtime.InteropServices;
using Velopack;
using Velopack.Sources;

namespace HeadsetSwitch;

/// <summary>Background updates from GitHub Releases via Velopack. Never throws; failures are logged.</summary>
internal sealed class UpdateService
{
    private const string RepoUrl = "https://github.com/pfoltynek/HeadsetSwitch";

    public static readonly TimeSpan CheckInterval = TimeSpan.FromHours(24);

    private readonly UpdateGuard _guard = new();
    private readonly UpdateManager _manager;

    public UpdateService()
    {
        var channel = ReleaseTarget.GetChannel(ReleaseTarget.GetRid(RuntimeInformation.ProcessArchitecture));
        // Updates follow the running build, so an emulated x64 build stays on win-x64.
        if (RuntimeInformation.OSArchitecture != RuntimeInformation.ProcessArchitecture)
            Log.Write($"Running {RuntimeInformation.ProcessArchitecture} build on {RuntimeInformation.OSArchitecture} OS; update channel: {channel}.");
        _manager = new UpdateManager(new GithubSource(RepoUrl, null, false), new UpdateOptions { ExplicitChannel = channel });
    }

    /// <summary>Null when a check is already running.</summary>
    public async Task<(UpdateResult Result, string? Version)?> CheckAsync()
    {
        if (!_guard.TryEnter()) return null;
        try
        {
            if (!_manager.IsInstalled) return (UpdateResult.NotInstalled, null);
            var info = await _manager.CheckForUpdatesAsync().ConfigureAwait(false);
            if (info is null)
            {
                RecordCheck();
                return (UpdateResult.UpToDate, null);
            }
            await _manager.DownloadUpdatesAsync(info).ConfigureAwait(false);
            RecordCheck();
            return (UpdateResult.Downloaded, info.TargetFullRelease.Version.ToString());
        }
        catch (Exception ex)
        {
            Log.Write($"Update check failed: {ex.GetType().Name} {ex.Message}");
            return (UpdateResult.Error, null);
        }
        finally { _guard.Exit(); }
    }

    private static void RecordCheck()
    {
        try { AppSettings.LastUpdateCheck = DateTimeOffset.UtcNow; }
        catch (Exception ex) { Log.Write($"LastUpdateCheck write: {ex.Message}"); }
    }

    /// <summary>Version of an update downloaded earlier and waiting for a restart, if any.</summary>
    public string? PendingVersion()
    {
        try { return _manager.IsInstalled ? _manager.UpdatePendingRestart?.Version.ToString() : null; }
        catch (Exception ex) { Log.Write($"Pending update: {ex.GetType().Name} {ex.Message}"); return null; }
    }

    /// <summary>Applies the downloaded update now and restarts the app.</summary>
    public bool ApplyUpdatesAndRestart()
    {
        try
        {
            if (!_manager.IsInstalled || _manager.UpdatePendingRestart is not { } pending) return false;
            _manager.ApplyUpdatesAndRestart(pending);
            return true;
        }
        catch (Exception ex)
        {
            Log.Write($"Apply update and restart: {ex.GetType().Name} {ex.Message}");
            return false;
        }
    }

    /// <summary>Installs a downloaded update after this process exits.</summary>
    public void ApplyOnExit()
    {
        try
        {
            if (_manager.IsInstalled && _manager.UpdatePendingRestart is { } pending)
                _manager.WaitExitThenApplyUpdates(pending, silent: true, restart: false);
        }
        catch (Exception ex) { Log.Write($"Apply update: {ex.GetType().Name} {ex.Message}"); }
    }
}
