using System.Diagnostics;
using HeadsetSwitch.Interop;
using Microsoft.Win32;

namespace HeadsetSwitch;

internal sealed class TrayContext : ApplicationContext
{
    private static readonly TimeSpan PendingTimeout = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan BatteryMaxAge = TimeSpan.FromMinutes(2);
    private const int IdlePollMs = 30_000;
    private const int BusyPollMs = 1_000;

    private readonly ContextMenuStrip _menu = new();
    private AboutForm? _about;
    private readonly SynchronizationContext _ui;
    private readonly NotifyIcon _tray;
    private readonly System.Windows.Forms.Timer _poll = new() { Interval = IdlePollMs };
    private readonly System.Windows.Forms.Timer _debounce = new() { Interval = 400 };
    private readonly AudioDeviceWatcher? _audioWatcher;
    private readonly AppleBatteryWatcher _batteryWatcher = new();
    private Dictionary<(TrayState, bool), Icon> _icons;
    private string? _pendingUpdate = TestMode.Current.SimulatedUpdateVersion;
    private readonly FakeDeviceSource? _fakeDevices = TestMode.Current.Enabled ? new() : null;
    private readonly Win11MenuRenderer _renderer = new(ThemeDetector.Apps());
    private readonly Font _menuFont = new("Segoe UI", 9f);
    private AppTheme _menuTheme = ThemeDetector.Apps();
    private RegisteredWaitHandle? _showMenuWait;
    private EventWaitHandle? _showMenuEvent;

    private List<BtAudioDevice> _devices = [];
    private BtAudioDevice? _current;
    private AppleBattery? _battery;
    private bool? _pendingTarget;
    private DateTime _pendingSince;
    private bool _refreshRunning;
    private bool _refreshQueued;
    private readonly TaskCompletionSource _firstRefresh = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private bool _trayPinned;
    private bool _balloonOpensBluetooth;
    private bool _firstRunHintPending = true;
    private readonly UpdateService? _updates = TestMode.Current.Enabled ? null : new(); // Velopack needs its hooks, which test mode skips
    private readonly System.Windows.Forms.Timer _updateTimer = new() { Interval = 60_000 };

    public TrayContext()
    {
        // Creating _menu (a Control) installed the WinForms synchronization context.
        _ui = SynchronizationContext.Current ?? new WindowsFormsSynchronizationContext();
        _icons = CreateIcons();
        _pendingUpdate ??= _updates?.PendingVersion();

        _tray = new NotifyIcon
        {
            Icon = _icons[(TrayState.Disconnected, _pendingUpdate is not null)],
            Text = "HeadsetSwitch",
            ContextMenuStrip = _menu,
            Visible = true,
        };
        _tray.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left) _ = SetConnectionAsync(null);
        };
        _menu.Font = _menuFont;
        ToolStripManager.Renderer = _renderer; // root menu and all submenus
        _menu.Opening += (_, _) => BuildMenu();
        _menu.Opened += OnDropDownOpened;
        _menu.HandleCreated += OnDropDownOpened;
        ListenForTestShowMenu();

        _poll.Tick += (_, _) => { PinTrayIcon(); _ = RefreshAsync(); };
        _debounce.Tick += (_, _) => { _debounce.Stop(); _ = RefreshAsync(); };
        _poll.Start();
        Localization.Changed += OnLanguageChanged;

        if (_fakeDevices is null) try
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

        _updateTimer.Tick += (_, _) =>
        {
            _updateTimer.Interval = (int)UpdateService.CheckInterval.TotalMilliseconds;
            if (UpdateSchedule.IsDue(SafeLastUpdateCheck(), DateTimeOffset.UtcNow, UpdateService.CheckInterval))
                _ = CheckUpdatesAsync(manual: false);
        };
        if (!TestMode.Current.Enabled) _updateTimer.Start();

        _tray.BalloonTipClicked += (_, _) =>
        {
            if (_balloonOpensBluetooth) FirstRun.OpenBluetoothSettings();
        };
        _tray.BalloonTipClosed += (_, _) => _balloonOpensBluetooth = false;

        _ = RefreshAsync();
    }

    private static DateTimeOffset? SafeLastUpdateCheck()
    {
        try { return AppSettings.LastUpdateCheck; }
        catch (Exception ex) { Log.Write($"LastUpdateCheck: {ex.Message}"); return null; }
    }

    private async Task CheckUpdatesAsync(bool manual)
    {
        if (_updates is null) return;
        try
        {
            var outcome = await Task.Run(_updates.CheckAsync);
            if (outcome is not var (result, version))
            {
                if (manual) Notify(Strings.UpdateTitle, Strings.UpdateInProgress, ToolTipIcon.Info);
                return;
            }
            if (result == UpdateResult.Downloaded)
            {
                _pendingUpdate = version;
                UpdateTray();
                Notify(Strings.UpdateTitle, string.Format(Strings.UpdateMessage(result), version), ToolTipIcon.Info);
            }
            else if (manual)
                Notify(Strings.UpdateTitle, Strings.UpdateMessage(result), result == UpdateResult.Error ? ToolTipIcon.Error : ToolTipIcon.Info);
        }
        catch (Exception ex) { Log.Write($"Update check: {ex.GetType().Name} {ex.Message}"); }
    }

    private void ApplyUpdateAndRestart()
    {
        Log.Write($"Update to {_pendingUpdate} and restart requested.");
        if (TestMode.Current.Enabled) return;
        if (_updates is null) return;
        // The process is about to be replaced; hide the icon first so no ghost icon stays in the tray.
        _tray.Visible = false;
        if (_updates.ApplyUpdatesAndRestart()) return;
        _tray.Visible = true;
        _pendingUpdate = null;
        UpdateTray();
        Notify(Strings.UpdateTitle, Strings.UpdateApplyFailed, ToolTipIcon.Error);
    }

    private void ShowFirstRunHint()
    {
        try
        {
            var action = FirstRun.Decide(AppSettings.SelectedDevice, AppSettings.FirstRunDone, isCli: false, _devices.Count);
            if (action == FirstRunAction.None) return;
            if (action == FirstRunAction.PairHint)
            {
                Notify("HeadsetSwitch", Strings.FirstRunPairHint, ToolTipIcon.Info);
                _balloonOpensBluetooth = true;
            }
            else Notify("HeadsetSwitch", Strings.FirstRunChooseHint, ToolTipIcon.Info);
            AppSettings.FirstRunDone = true;
        }
        catch (Exception ex) { Log.Write($"First run hint: {ex.Message}"); }
    }

    private void OnLanguageChanged() => _ui.Post(_ => UpdateTray(), null); // the menu is rebuilt on every Opening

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
                var enumerated = true;
                try
                {
                    _devices = await Task.Run(() => _fakeDevices?.GetDevices() ?? BluetoothAudio.GetDevices());
                }
                catch (Exception ex)
                {
                    Log.Write($"Refresh failed: {ex}");
                    _devices = [];
                    enumerated = false;
                }
                _current = SelectDevice(_devices);
                CheckPending();
                UpdateBatteryWatcher();
                UpdateTray();
                if (enumerated && _firstRunHintPending) { _firstRunHintPending = false; ShowFirstRunHint(); }
            } while (_refreshQueued);
        }
        finally
        {
            _refreshRunning = false;
            _firstRefresh.TrySetResult();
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
            Notify(Strings.NoDeviceTitle, Strings.NoDeviceText, ToolTipIcon.Warning);
            return;
        }

        var connect = target ?? !device.Connected;
        if (connect == device.Connected) return;

        _pendingTarget = connect;
        _pendingSince = DateTime.Now;
        _poll.Interval = BusyPollMs;
        UpdateTray();

        var accepted = await Task.Run(() => _fakeDevices?.Send(device, connect) ?? BluetoothAudio.Send(device, connect));
        if (accepted == 0)
        {
            EndPending();
            Notify(device.Name, connect ? Strings.ConnectRejected : Strings.DisconnectRejected, ToolTipIcon.Error);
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
                Notify(_current?.Name ?? Strings.DefaultDeviceName,
                    _current?.IsApple == true
                        ? Strings.ConnectFailedApple
                        : Strings.ConnectFailedGeneric,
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
        return _current.Battery is { } level ? string.Format(Strings.Battery, level) : null;
    }

    private TrayState CurrentState() =>
        _current is null ? TrayState.NoDevice
        : _pendingTarget is not null ? TrayState.Busy
        : _current.Connected ? TrayState.Connected
        : TrayState.Disconnected;

    private string StatusText() => CurrentState() switch
    {
        TrayState.NoDevice => Strings.StatusNoDevice,
        TrayState.Busy => _pendingTarget == true ? Strings.StatusConnecting : Strings.StatusDisconnecting,
        TrayState.Connected => Strings.StatusConnected,
        _ => Strings.StatusDisconnected,
    };

    private void UpdateTray()
    {
        _tray.Icon = _icons[(CurrentState(), _pendingUpdate is not null)];

        var text = $"{_current?.Name ?? "HeadsetSwitch"} – {StatusText()}";
        if (BatteryText() is { } battery) text += $"\n{battery}";
        _tray.Text = TrayTooltip.Compose(text, _pendingUpdate is { } v ? string.Format(Strings.TrayUpdateReady, v) : null);
    }

    private void BuildMenu()
    {
        foreach (ToolStripItem item in _menu.Items.Cast<ToolStripItem>().ToList()) item.Dispose();
        _menu.Items.Clear();

        if (_pendingUpdate is { } update)
        {
            _menu.Items.Add(new UpdateMenuItem(string.Format(Strings.MenuUpdateRestart, update), (_, _) => ApplyUpdateAndRestart()));
            _menu.Items.Add(new ToolStripSeparator());
        }
        _menu.Items.Add(new ToolStripMenuItem($"{_current?.Name ?? "HeadsetSwitch"} – {StatusText()}") { Enabled = false });
        if (BatteryText() is { } battery)
            _menu.Items.Add(new ToolStripMenuItem(battery) { Enabled = false });
        _menu.Items.Add(new ToolStripSeparator());

        var connected = _current?.Connected == true;
        var action = new ToolStripMenuItem(connected ? Strings.MenuDisconnect : Strings.MenuConnect, null, (_, _) => _ = SetConnectionAsync(!connected))
        {
            Enabled = _current is not null && _pendingTarget is null,
        };
        action.Font = new Font(action.Font, FontStyle.Bold);
        _menu.Items.Add(action);

        var devicesMenu = new ToolStripMenuItem(Strings.MenuDevices) { Enabled = _devices.Count > 0 };
        foreach (var device in _devices)
        {
            var d = device;
            var label = d.Connected ? string.Format(Strings.DeviceConnectedSuffix, d.Name) : d.Name;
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

        _menu.Items.Add(new ToolStripMenuItem(Strings.MenuBluetoothSettings, null, (_, _) => OpenUri("ms-settings:bluetooth")));
        _menu.Items.Add(new ToolStripSeparator());

        _menu.Items.Add(BuildLanguageMenu());
        _menu.Items.Add(new ToolStripMenuItem(Strings.MenuAutoStart, null, (_, _) =>
        {
            try { AppSettings.AutoStart = !AppSettings.AutoStart; }
            catch (Exception ex) { Notify(Strings.AutoStartTitle, ex.Message, ToolTipIcon.Error); }
        })
        { Checked = AppSettings.AutoStart });

        _menu.Items.Add(new ToolStripMenuItem(Strings.MenuCheckUpdates, null, (_, _) => _ = CheckUpdatesAsync(manual: true)));
        _menu.Items.Add(new ToolStripMenuItem(Strings.MenuAbout, null, (_, _) => ShowAbout()));
        _menu.Items.Add(new ToolStripMenuItem(Strings.MenuExit, null, (_, _) => ExitThread()));

        StyleMenu();
        _ = RefreshAsync();
    }

    private void StyleMenu()
    {
        _menu.ShowImageMargin = false;
        _menu.ShowCheckMargin = true;
        Win11MenuRenderer.StyleItems(_menu.Items, _menu.DeviceDpi, _menuFont);
        foreach (var item in _menu.Items.OfType<ToolStripMenuItem>())
        {
            item.DropDown.Opened += OnDropDownOpened;
            item.DropDown.HandleCreated += OnDropDownOpened;
        }
    }

    private void ShowAbout()
    {
        if (_about is { IsDisposed: false })
        {
            _about.Activate();
            return;
        }
        _about = new AboutForm();
        _about.Show();
        _about.Activate();
    }

    // Dark/rounded window chrome is a per-window attribute: set when the handle is created (before the popup is
    // visible) and again on Opened in case the theme changed since.
    private void OnDropDownOpened(object? sender, EventArgs e)
    {
        if (sender is ToolStripDropDown { IsHandleCreated: true } dropDown)
            Dwm.StyleWindow(dropDown.Handle, _menuTheme == AppTheme.Dark);
    }

    /// <summary>Test mode only: lets the E2E tests open the menu without clicking the notification area.</summary>
    private void ListenForTestShowMenu()
    {
        if (!TestMode.Current.Enabled) return;
        _showMenuEvent = new EventWaitHandle(false, EventResetMode.AutoReset, TestMode.ShowMenuEventName);
        _showMenuWait = ThreadPool.RegisterWaitForSingleObject(_showMenuEvent,
            (_, _) => _ui.Post(async _ => await ShowMenuForTest(), null), null, Timeout.Infinite, executeOnlyOnce: false);
    }

    // Waits for the first device refresh: a menu shown before it has no devices and is not rebuilt while open.
    private async Task ShowMenuForTest()
    {
        await _firstRefresh.Task;
        var area = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 800, 600);
        BuildMenu(); // an empty dropdown does not show
        _menu.Show(new Point(area.Right - 20, area.Bottom - 20));
        User32.SetForegroundWindow(_menu.Handle);
    }

    private static ToolStripMenuItem BuildLanguageMenu()
    {
        string? stored;
        try { stored = AppSettings.Language?.Trim().ToLowerInvariant(); }
        catch (Exception ex) { Log.Write($"Read language setting: {ex.Message}"); stored = null; }
        var explicitCode = Localization.SupportedLanguages.Any(l => l.Code == stored) ? stored : null;

        var menu = new ToolStripMenuItem(Strings.MenuLanguage);
        menu.DropDownItems.Add(LanguageItem(Strings.LanguageAuto, "auto", explicitCode is null));
        foreach (var language in Localization.SupportedLanguages)
            menu.DropDownItems.Add(LanguageItem(language.Endonym, language.Code, language.Code == explicitCode));
        return menu;
    }

    private static ToolStripMenuItem LanguageItem(string text, string code, bool isChecked) =>
        new(text, null, (_, _) =>
        {
            try { AppSettings.Language = code; }
            catch (Exception ex) { Log.Write($"Save language setting: {ex.Message}"); }
            Localization.Apply(code);
        })
        { Checked = isChecked, CheckOnClick = false };

    private static void OpenUri(string uri)
    {
        try { Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true }); }
        catch (Exception ex) { Log.Write($"Open {uri}: {ex.Message}"); }
    }

    private void Notify(string title, string text, ToolTipIcon icon)
    {
        Log.Write($"{title}: {text}");
        _balloonOpensBluetooth = false;
        _tray.ShowBalloonTip(5000, title, text, icon);
    }

    private static Dictionary<(TrayState, bool), Icon> CreateIcons() =>
        TrayIcons.CreateAll(SystemInformation.SmallIconSize.Width, ThemeDetector.System());

    private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        if (e.Category is not (UserPreferenceCategory.General or UserPreferenceCategory.VisualStyle or UserPreferenceCategory.Color))
            return;
        _ui.Post(_ =>
        {
            _menuTheme = ThemeDetector.Apps();
            _renderer.SetTheme(_menuTheme);
            _menu.Invalidate();
            var old = _icons;
            _icons = CreateIcons();
            UpdateTray();
            foreach (var icon in old.Values) icon.Dispose();
        }, null);
    }

    protected override void ExitThreadCore()
    {
        SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
        Localization.Changed -= OnLanguageChanged;
        _poll.Stop();
        _debounce.Stop();
        _updateTimer.Stop();
        _updateTimer.Dispose();
        _updates?.ApplyOnExit();
        _showMenuWait?.Unregister(null);
        _showMenuEvent?.Dispose();
        _audioWatcher?.Dispose();
        _batteryWatcher.Dispose();
        _tray.Visible = false;
        _tray.Dispose();
        _menu.Dispose();
        _menuFont.Dispose();
        _renderer.Dispose();
        foreach (var icon in _icons.Values) icon.Dispose();
        base.ExitThreadCore();
    }
}
