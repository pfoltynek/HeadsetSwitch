using System.Collections;

namespace HeadsetSwitch;

/// <summary>
/// End-to-end test switches from the environment: isolated settings key and mutex, optional theme override,
/// and (elsewhere) a fake device source with no autostart, tray pin, update or hook side effects.
/// </summary>
internal sealed class TestMode
{
    public const string ShowMenuEventName = TestModeNames.ShowMenuEvent;

    // Release builds ignore the environment, so a stray variable cannot switch a production install to fake devices.
#if DEBUG
    public static TestMode Current { get; } = FromEnvironment(Environment.GetEnvironmentVariables());
#else
    public static TestMode Current { get; } = new();
#endif

    public bool Enabled { get; private init; }
    public AppTheme? ThemeOverride { get; private init; }
    /// <summary>Version of a fake pending update, so the badge, menu item and tooltip can be tested without a release.</summary>
    public string? SimulatedUpdateVersion { get; private init; }
    public string SettingsKey => Enabled ? TestModeNames.SettingsKey : @"Software\HeadsetSwitch";
    public string MutexName => Enabled ? TestModeNames.Mutex : @"Local\HeadsetSwitch.SingleInstance";

    public static TestMode FromEnvironment(IDictionary? env)
    {
        if (Get(env, "HEADSETSWITCH_TEST_MODE") != "1") return new TestMode();
        AppTheme? theme = Get(env, "HEADSETSWITCH_TEST_THEME")?.ToLowerInvariant() switch
        {
            "dark" => AppTheme.Dark,
            "light" => AppTheme.Light,
            _ => null,
        };
        var update = Get(env, "HEADSETSWITCH_TEST_UPDATE")?.Trim();
        return new TestMode { Enabled = true, ThemeOverride = theme, SimulatedUpdateVersion = string.IsNullOrEmpty(update) ? null : update.Length <= 32 ? update : update[..32] };
    }

    private static string? Get(IDictionary? env, string name) => env is not null && env.Contains(name) ? env[name] as string : null;
}

/// <summary>Two in-memory headphones for test mode; connecting just flips the state.</summary>
internal sealed class FakeDeviceSource
{
    private readonly Lock _sync = new();
    private List<BtAudioDevice> _devices =
    [
        new("TEST00000001", "Test Headphones One", true, ["fake1"], false, 80),
        new("TEST00000002", "Test Headphones Two", false, ["fake2"], false, null),
    ];

    public List<BtAudioDevice> GetDevices()
    {
        lock (_sync) return [.. _devices];
    }

    public int Send(BtAudioDevice device, bool connect)
    {
        lock (_sync)
        {
            _devices = [.. _devices.Select(d => d.Key == device.Key ? d with { Connected = connect } : d)];
            return device.FilterIds.Count;
        }
    }
}
