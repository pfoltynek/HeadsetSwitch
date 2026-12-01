using System.Diagnostics;
using Microsoft.Win32;

namespace HeadsetSwitch;

internal sealed class TrayContext : ApplicationContext
{
    private static readonly TimeSpan PendingTimeout = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan BatteryMaxAge = TimeSpan.FromMinutes(2);
    private const int IdlePollMs = 30_000;
    private const int BusyPollMs = 1_000;

    private readonly ContextMenuStrip _menu = new();
    private readonly SynchronizationContext _ui;
    private readonly NotifyIcon _tray;
    private readonly System.Windows.Forms.Timer _poll = new() { Interval = IdlePollMs };
    private readonly System.Windows.Forms.Timer _debounce = new() { Interval = 400 };
    private readonly AudioDeviceWatcher? _audioWatcher;
    private readonly AppleBatteryWatcher _batteryWatcher = new();
    private Dictionary<TrayState, Icon> _icons;

    private List<BtAudioDevice> _devices = [];
    private BtAudioDevice? _current;
    private AppleBattery? _battery;
    private bool? _pendingTarget;
    private DateTime _pendingSince;
    private bool _refreshRunning;
    private bool _refreshQueued;
    private bool _trayPinned;

    public TrayContext()
    {
        // Creating _menu (a Control) installed the WinForms synchronization context.
        _ui = SynchronizationContext.Current ?? new WindowsFormsSynchronizationContext();
        _icons = CreateIcons();

        _tray = new NotifyIcon
        {
            Icon = _icons[TrayState.Disconnected],
            Text = "HeadsetSwitch",
            ContextMenuStrip = _menu,
            Visible = true,
        };
        _tray.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left) _ = SetConnectionAsync(null);
        };
        _menu.Opening += (_, _) => BuildMenu();

        _poll.Tick += (_, _) => { PinTrayIcon(); _ = RefreshAsync(); };
        _debounce.Tick += (_, _) => { _debounce.Stop(); _ = RefreshAsync(); };
        _poll.Start();

        try
        {
            _audioWatcher = new AudioDeviceWatcher();
            _audioWatcher.Changed += () => _ui.Post(_ => { _debounce.Stop(); _debounce.Start(); }, null);
        }
        catch (Exception ex)
        {
            Log.Write($"Audio watcher unavailable, polling only: {ex.Message}");
        }

        _batteryWatcher.Updated += battery => _ui.Post(_ => { _battery = battery; UpdateTray(); }, null);
        SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
        AppSettings.RefreshAutoStartPath();
        PinTrayIcon();

        _ = RefreshAsync();
    }

    private void PinTrayIcon()
    {
        if (_trayPinned) return;
        try { _trayPinned = AppSettings.TryPinTrayIconOnce(); }
        catch (Exception ex) { _trayPinned = true; Log.Write($"Pin tray icon: {ex.Message}"); }
    }

    private async Task RefreshAsync()
    {
        if (_refreshRunning) { _refreshQueued = true; return; }
        _refreshRunning = true;
        try
        {
            do
            {
                _refreshQueued = false;
                try
                {
                    _devices = await Task.Run(BluetoothAudio.GetDevices);
                }
                catch (Exception ex)
                {
                    Log.Write($"Refresh failed: {ex}");
                    _devices = [];
                }
                _current = SelectDevice(_devices);
                CheckPending();
                UpdateBatteryWatcher();
                UpdateTray();
            } while (_refreshQueued);
        }
        finally
        {
            _refreshRunning = false;
        }
    }

    internal static BtAudioDevice? SelectDevice(List<BtAudioDevice> devices)
    {
        // The saved value is the Bluetooth address; older versions saved the device name.
        var selected = AppSettings.SelectedDevice;
        return devices.FirstOrDefault(d => string.Equals(d.Key, selected, StringComparison.OrdinalIgnoreCase))
            ?? devices.FirstOrDefault(d => string.Equals(d.Name, selected, StringComparison.OrdinalIgnoreCase))
            ?? devices.FirstOrDefault(d => d.Connected)
            ?? devices.FirstOrDefault();
    }

    /// <param name="target">true = connect, false = disconnect, null = toggle.</param>
    private async Task SetConnectionAsync(bool? target)
    {
        if (_pendingTarget is not null) return;

        var device = _current;
        if (device is null)
        {
            Notify("Žádná Bluetooth sluchátka", "Nejdřív spáruj sluchátka v Nastavení → Bluetooth a zařízení.", ToolTipIcon.Warning);
            return;
        }

        var connect = target ?? !device.Connected;
        if (connect == device.Connected) return;

        _pendingTarget = connect;
        _pendingSince = DateTime.Now;
        _poll.Interval = BusyPollMs;
        UpdateTray();

        var accepted = await Task.Run(() => BluetoothAudio.Send(device, connect));
        if (accepted == 0)
        {
            EndPending();
            Notify(device.Name, connect ? "Windows odmítl připojení." : "Windows odmítl odpojení.", ToolTipIcon.Error);
        }
        await RefreshAsync();
    }

    private void CheckPending()
    {
        if (_pendingTarget is not bool target) return;

        if (_current?.Connected == target)
        {
            EndPending();
        }
        else if (DateTime.Now - _pendingSince > PendingTimeout)
        {
            EndPending();
            if (target)
                Notify(_current?.Name ?? "Sluchátka",
                    _current?.IsApple == true
                        ? "Nepodařilo se připojit. Jsou sluchátka vyndaná z pouzdra a nejsou připojená k jinému zařízení?"
                        : "Nepodařilo se připojit. Jsou sluchátka zapnutá, v dosahu a nejsou připojená k jinému zařízení?",
                    ToolTipIcon.Warning);
        }
    }

    private void EndPending()
    {
        _pendingTarget = null;
        _poll.Interval = IdlePollMs;
    }

    private void UpdateBatteryWatcher()
    {
        // Apple headphones advertise per-bud and case levels over BLE; others only report one level to Windows.
        if (_current is { Connected: true, IsApple: true })
        {
            _batteryWatcher.Start();
        }
        else
        {
            _batteryWatcher.Stop();
            _battery = null;
        }
    }

    private string? BatteryText()
    {
        if (_current?.Connected != true) return null;
        if (_battery is not null && DateTime.Now - _battery.Timestamp < BatteryMaxAge) return _battery.ToString();
        return _current.Battery is { } level ? $"Baterie {level} %" : null;
    }

    private TrayState CurrentState() =>
        _current is null ? TrayState.NoDevice
        : _pendingTarget is not null ? TrayState.Busy
        : _current.Connected ? TrayState.Connected
        : TrayState.Disconnected;

    private string StatusText() => CurrentState() switch
    {
        TrayState.NoDevice => "žádné spárované zařízení",
        TrayState.Busy => _pendingTarget == true ? "připojuji…" : "odpojuji…",
        TrayState.Connected => "připojeno",
        _ => "odpojeno",
    };

    private void UpdateTray()
    {
        _tray.Icon = _icons[CurrentState()];

        var text = $"{_current?.Name ?? "HeadsetSwitch"} – {StatusText()}";
        if (BatteryText() is { } battery) text += $"\n{battery}";
        _tray.Text = text.Length <= 127 ? text : text[..127];
    }

    private void BuildMenu()
    {
        foreach (ToolStripItem item in _menu.Items.Cast<ToolStripItem>().ToList()) item.Dispose();
        _menu.Items.Clear();

        _menu.Items.Add(new ToolStripMenuItem($"{_current?.Name ?? "HeadsetSwitch"} – {StatusText()}") { Enabled = false });
        if (BatteryText() is { } battery)
            _menu.Items.Add(new ToolStripMenuItem(battery) { Enabled = false });
        _menu.Items.Add(new ToolStripSeparator());

        var connected = _current?.Connected == true;
        var action = new ToolStripMenuItem(connected ? "Odpojit" : "Připojit", null, (_, _) => _ = SetConnectionAsync(!connected))
        {
            Enabled = _current is not null && _pendingTarget is null,
        };
        action.Font = new Font(action.Font, FontStyle.Bold);
        _menu.Items.Add(action);

        var devicesMenu = new ToolStripMenuItem("Zařízení") { Enabled = _devices.Count > 0 };
        foreach (var device in _devices)
        {
            var d = device;
            var label = d.Connected ? $"{d.Name} (připojeno)" : d.Name;
            devicesMenu.DropDownItems.Add(new ToolStripMenuItem(label, null, (_, _) =>
            {
                AppSettings.SelectedDevice = d.Key;
                _current = d;
                UpdateBatteryWatcher();
                UpdateTray();
            })
            { Checked = d.Key == _current?.Key });
        }
        _menu.Items.Add(devicesMenu);

        _menu.Items.Add(new ToolStripMenuItem("Nastavení Bluetooth…", null, (_, _) => OpenUri("ms-settings:bluetooth")));
        _menu.Items.Add(new ToolStripSeparator());

        _menu.Items.Add(new ToolStripMenuItem("Spouštět po přihlášení", null, (_, _) =>
        {
            try { AppSettings.AutoStart = !AppSettings.AutoStart; }
            catch (Exception ex) { Notify("Automatické spouštění", ex.Message, ToolTipIcon.Error); }
        })
        { Checked = AppSettings.AutoStart });

        _menu.Items.Add(new ToolStripMenuItem("Ukončit", null, (_, _) => ExitThread()));

        _ = RefreshAsync();
    }

    private static void OpenUri(string uri)
    {
        try { Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true }); }
        catch (Exception ex) { Log.Write($"Open {uri}: {ex.Message}"); }
    }

    private void Notify(string title, string text, ToolTipIcon icon)
    {
        Log.Write($"{title}: {text}");
        _tray.ShowBalloonTip(5000, title, text, icon);
    }

    private Dictionary<TrayState, Icon> CreateIcons() =>
        TrayIcons.CreateAll(SystemInformation.SmallIconSize.Width, TrayIcons.TaskbarIsLight());

    private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        if (e.Category is not (UserPreferenceCategory.General or UserPreferenceCategory.VisualStyle or UserPreferenceCategory.Color))
            return;
        _ui.Post(_ =>
        {
            var old = _icons;
            _icons = CreateIcons();
            UpdateTray();
            foreach (var icon in old.Values) icon.Dispose();
        }, null);
    }

    protected override void ExitThreadCore()
    {
        SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
        _poll.Stop();
        _debounce.Stop();
        _audioWatcher?.Dispose();
        _batteryWatcher.Dispose();
        _tray.Visible = false;
        _tray.Dispose();
        _menu.Dispose();
        foreach (var icon in _icons.Values) icon.Dispose();
        base.ExitThreadCore();
    }
}
