using System.Diagnostics;
using Velopack;

namespace HeadsetSwitch;

/// <summary>Velopack install/update/uninstall hooks. They run with a short timeout and without UI, so keep them fast.</summary>
internal static class InstallHooks
{
    public static void Run() => VelopackApp.Build()
        .OnAfterInstallFastCallback(_ => Guard("install", OnInstall))
        .OnAfterUpdateFastCallback(_ => Guard("update", AppSettings.RefreshAutoStartPath))
        .OnBeforeUninstallFastCallback(_ => Guard("uninstall", Cleanup))
        .Run();

    private static void Guard(string hook, Action action)
    {
        try { action(); }
        catch (Exception ex) { Log.Write($"Hook {hook}: {ex.GetType().Name} {ex.Message}"); }
    }

    private static void OnInstall()
    {
        var legacyDir = LegacyInstall.GetDirectory(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
        var legacyExists = Directory.Exists(legacyDir);
        var enable = LegacyInstall.ShouldEnableAutoStartOnInstall(legacyExists, AppSettings.AutoStartCommand, legacyDir);

        if (legacyExists) MigrateLegacyInstall(legacyDir);
        // The hooks run from <root>\current\HeadsetSwitch.exe, a path that stays the same across updates.
        if (enable) AppSettings.AutoStart = true;
    }

    private static void Cleanup()
    {
        AppSettings.AutoStart = false;
        AppSettings.DeleteAll();
    }

    private static void MigrateLegacyInstall(string legacyDir)
    {
        foreach (var process in Process.GetProcessesByName("HeadsetSwitch"))
        {
            using (process)
            {
                try
                {
                    if (process.Id == Environment.ProcessId ||
                        !LegacyInstall.IsInLegacyDirectory(process.MainModule?.FileName, legacyDir)) continue;
                    process.Kill();
                    process.WaitForExit(3000);
                }
                catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException)
                {
                    Log.Write($"Legacy install: stopping process {process.Id}: {ex.Message}");
                }
            }
        }

        try { Directory.Delete(legacyDir, recursive: true); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Log.Write($"Legacy install: deleting '{legacyDir}': {ex.Message}");
        }
    }
}
