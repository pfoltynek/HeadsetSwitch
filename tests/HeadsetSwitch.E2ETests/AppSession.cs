using System.Diagnostics;
using System.Management;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.UIA3;
using Microsoft.Win32;

namespace HeadsetSwitch.E2ETests;

/// <summary>Runs HeadsetSwitch in test mode (fake devices, isolated settings key) and drives its tray menu via UI Automation.</summary>
public sealed class AppSession : IDisposable
{
    private const string TestKey = HeadsetSwitch.TestModeNames.SettingsKey;
    private const string ShowMenuEvent = HeadsetSwitch.TestModeNames.ShowMenuEvent;

    private const string Marker = "--e2e";

    private readonly Process _process;
    private readonly UIA3Automation _automation = new();

    private AppSession(Process process) => _process = process;

    public static AppSession Start(string? theme = null, string language = "en", string? updateVersion = null)
    {
        StopLeftovers();
        ResetSettings();
        using (var key = Registry.CurrentUser.CreateSubKey(TestKey))
        {
            key.SetValue("Language", language);
            key.SetValue("FirstRunDone", 1, RegistryValueKind.DWord); // no balloon in the way
        }

        var info = new ProcessStartInfo(FindExe()) { UseShellExecute = false };
        info.ArgumentList.Add(Marker); // lets StopLeftovers recognize test instances by command line
        info.Environment["HEADSETSWITCH_TEST_MODE"] = "1";
        if (theme is not null) info.Environment["HEADSETSWITCH_TEST_THEME"] = theme;
        if (updateVersion is not null) info.Environment["HEADSETSWITCH_TEST_UPDATE"] = updateVersion;
        var process = Process.Start(info) ?? throw new InvalidOperationException("App did not start.");
        return new AppSession(process);
    }

    public static void ResetSettings() => Registry.CurrentUser.DeleteSubKeyTree(TestKey, throwOnMissingSubKey: false);

    // The app's exe of the same configuration and TFM as this test run (test mode exists only in Debug builds).
    private static string FindExe()
    {
        var baseDir = new DirectoryInfo(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar));
        var tfm = baseDir.Name;
        var configuration = baseDir.Parent!.Name;
        var dir = baseDir;
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "src", "HeadsetSwitch"))) dir = dir.Parent;
        Assert.NotNull(dir);
        var exe = Path.Combine(dir.FullName, "src", "HeadsetSwitch", "bin", configuration, tfm, "HeadsetSwitch.exe");
        return File.Exists(exe) ? exe : throw new FileNotFoundException($"{exe} not found; build src/HeadsetSwitch first.");
    }

    /// <summary>Kills test instances (started with the marker argument) left over from an earlier crashed run.</summary>
    private static void StopLeftovers()
    {
        using var searcher = new ManagementObjectSearcher("SELECT ProcessId, CommandLine FROM Win32_Process WHERE Name = 'HeadsetSwitch.exe'");
        foreach (var entry in searcher.Get().Cast<ManagementObject>())
        {
            using (entry)
            {
                if (entry["CommandLine"] is not string commandLine || !commandLine.Contains(Marker)) continue;
                try
                {
                    using var p = Process.GetProcessById((int)(uint)entry["ProcessId"]);
                    p.Kill(entireProcessTree: true);
                    p.WaitForExit(5000);
                }
                catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or System.ComponentModel.Win32Exception) { }
            }
        }
    }

    /// <summary>Signals the app to pop up its menu and returns the menu window.</summary>
    public AutomationElement OpenMenu()
    {
        using var handle = WaitFor(() => EventWaitHandle.TryOpenExisting(ShowMenuEvent, out var h) ? h : null, "app startup");
        handle.Set();
        return WaitFor(FindMenu, "menu window");
    }

    /// <summary>Signals the app once and returns the menu if it shows; null otherwise (caller polls).</summary>
    public AutomationElement? OpenMenuIfClosed()
    {
        if (FindMenu() is { } open) return open;
        if (EventWaitHandle.TryOpenExisting(ShowMenuEvent, out var h)) using (h) h.Set();
        Thread.Sleep(500);
        return FindMenu();
    }

    public AutomationElement? FindMenu()
    {
        var desktop = _automation.GetDesktop();
        var cf = _automation.ConditionFactory;
        return desktop.FindAllChildren(cf.ByProcessId(_process.Id))
            .FirstOrDefault(w => IsTrayMenu(w));
    }

    /// <summary>A popup menu window: has menu items and no title bar (framed windows such as About expose only a system menu).</summary>
    private bool IsTrayMenu(AutomationElement w)
    {
        var cf = _automation.ConditionFactory;
        return w.FindFirstDescendant(cf.ByControlType(ControlType.TitleBar)) is null
            && w.FindFirstDescendant(cf.ByControlType(ControlType.MenuItem)) is not null;
    }

    /// <summary>Framed top-level windows of the app (have a title bar), e.g. the About dialog.</summary>
    public AutomationElement[] FramedWindows() =>
        Windows().Where(w => w.FindFirstDescendant(_automation.ConditionFactory.ByControlType(ControlType.TitleBar)) is not null).ToArray();

    /// <summary>Menu items of every window of the app (root menu and open submenu popups).</summary>
    public AutomationElement[] AllItems()
    {
        var cf = _automation.ConditionFactory;
        return _automation.GetDesktop().FindAllChildren(cf.ByProcessId(_process.Id))
            .Where(IsTrayMenu)
            .SelectMany(w => w.FindAllDescendants(cf.ByControlType(ControlType.MenuItem))).ToArray();
    }

    /// <summary>Top-level windows of the app process.</summary>
    public AutomationElement[] Windows() =>
        _automation.GetDesktop().FindAllChildren(_automation.ConditionFactory.ByProcessId(_process.Id));

    public AutomationElement[] Items(AutomationElement window) =>
        window.FindAllDescendants(_automation.ConditionFactory.ByControlType(ControlType.MenuItem));

    public static string[] Names(IEnumerable<AutomationElement> items) => items.Select(i => i.Name ?? "").ToArray();

    public static T WaitFor<T>(Func<T?> probe, string what, int timeoutMs = 15_000) where T : class
    {
        var deadline = Environment.TickCount64 + timeoutMs;
        while (true)
        {
            T? value = null;
            try { value = probe(); } catch (Exception ex) when (ex is not Xunit.Sdk.XunitException) { }
            if (value is not null) return value;
            if (Environment.TickCount64 > deadline) throw new TimeoutException($"Timed out waiting for {what}.");
            Thread.Sleep(100);
        }
    }

    public void Dispose()
    {
        try { if (!_process.HasExited) _process.Kill(entireProcessTree: true); _process.WaitForExit(5000); }
        catch (InvalidOperationException) { }
        _process.Dispose();
        _automation.Dispose();
        ResetSettings();
    }
}
