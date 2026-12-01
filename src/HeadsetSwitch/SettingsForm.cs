namespace HeadsetSwitch;

/// <summary>Settings window. Changes are applied when OK is pressed; Cancel discards them.</summary>
internal sealed class SettingsForm : Form
{
    private static SettingsForm? _instance;

    private readonly ComboBox _devices = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, Enabled = false };
    private readonly CheckBox _autoStart = new() { AutoSize = true, Checked = AppSettings.AutoStart };
    private readonly ComboBox _language = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly Button _ok = new() { AutoSize = true, DialogResult = DialogResult.OK, Enabled = false };
    private readonly Button _cancel = new() { AutoSize = true, DialogResult = DialogResult.Cancel };
    private readonly Label _noHeadphones = new() { AutoSize = true, Visible = false, MaximumSize = new Size(400, 0) };
    private readonly Button _openBluetooth = new() { AutoSize = true, Visible = false };
    private readonly Action? _onSaved;
    private List<BtAudioDevice> _list = [];
    private bool _devicesLoaded;

    private SettingsForm(Action? onSaved, Action? onClosed, bool forceFront)
    {
        _onSaved = onSaved;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = true;
        Padding = new Padding(12);
        AcceptButton = _ok;
        CancelButton = _cancel;
        ShowIcon = false;

        _language.Items.AddRange([Strings.LanguageAuto, "English", "Čeština"]);
        _language.SelectedIndex = SettingsViewModel.LanguageIndex(AppSettings.Language);
        _devices.Items.Add(Strings.SettingsLoading);
        _devices.SelectedIndex = 0;

        Text = Strings.SettingsTitle;
        _autoStart.Text = Strings.SettingsAutoStart;
        _ok.Text = Strings.SettingsOk;
        _cancel.Text = Strings.SettingsCancel;
        _ok.Click += OnOk;
        _noHeadphones.Text = Strings.FirstRunNoHeadphones;
        _openBluetooth.Text = Strings.FirstRunOpenBluetooth;
        _openBluetooth.Click += (_, _) => FirstRun.OpenBluetoothSettings();

        var buttons = new FlowLayoutPanel
        {
            AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, WrapContents = false,
        };
        buttons.Controls.Add(_cancel);
        buttons.Controls.Add(_ok);

        var layout = new TableLayoutPanel { AutoSize = true, ColumnCount = 1, Dock = DockStyle.Fill, MinimumSize = new Size(0, 0) };
        layout.Controls.Add(Label(Strings.SettingsHeadset));
        layout.Controls.Add(_devices);
        layout.Controls.Add(_noHeadphones);
        layout.Controls.Add(_openBluetooth);
        layout.Controls.Add(_autoStart);
        layout.Controls.Add(Label(Strings.SettingsLanguage));
        layout.Controls.Add(_language);
        layout.Controls.Add(buttons);
        _devices.MinimumSize = new Size(Font.Height * 20, 0);
        Controls.Add(layout);

        Shown += async (_, _) => await LoadDevicesAsync();
        if (forceFront)
            Shown += (_, _) =>
            {
                // At sign-in the foreground lock can keep the window behind others.
                TopMost = true;
                TopMost = false;
                Activate();
            };
        FormClosed += (_, _) => { _instance = null; onClosed?.Invoke(); };
    }

    private static Label Label(string text) => new() { Text = text, AutoSize = true, Margin = new Padding(3, 9, 3, 3) };

    /// <summary>Opens the window, or activates the existing one. <paramref name="onSaved"/> runs after OK saved the settings.</summary>
    public static void ShowSingle(Action? onSaved = null, Action? onClosed = null, bool forceFront = false)
    {
        if (_instance is { IsDisposed: false } existing)
        {
            if (existing.WindowState == FormWindowState.Minimized) existing.WindowState = FormWindowState.Normal;
            existing.Activate();
            return;
        }
        _instance = new SettingsForm(onSaved, onClosed, forceFront);
        _instance.Show();
    }

    // Enumeration touches Core Audio and can take a while, so it runs off the UI thread.
    private async Task LoadDevicesAsync()
    {
        try { _list = await Task.Run(BluetoothAudio.GetDevices); }
        catch (Exception ex) { Log.Write($"Settings: enumerating devices failed: {ex.Message}"); _list = []; }
        if (IsDisposed) return;

        _devices.Items.Clear();
        if (_list.Count == 0)
        {
            _noHeadphones.Visible = _openBluetooth.Visible = SettingsViewModel.ShowNoHeadphonesHint(_list);
            _devices.Items.Add(Strings.SettingsNoDevices);
            _devices.SelectedIndex = 0;
        }
        else
        {
            foreach (var d in _list) _devices.Items.Add(d.Name);
            var index = SettingsViewModel.SelectedDeviceIndex(_list, AppSettings.SelectedDevice);
            if (index < 0) index = Math.Max(0, _list.FindIndex(d => d.Connected));
            _devices.SelectedIndex = index;
            _devices.Enabled = true;
        }
        _devicesLoaded = true;
        _ok.Enabled = true;
    }

    private void OnOk(object? sender, EventArgs e)
    {
        try
        {
            if (_devicesLoaded && SettingsViewModel.DeviceKeyAt(_list, _devices.SelectedIndex) is { } key)
                AppSettings.SelectedDevice = key;
            if (_autoStart.Checked != AppSettings.AutoStart) AppSettings.AutoStart = _autoStart.Checked;
            var language = SettingsViewModel.LanguageFromIndex(_language.SelectedIndex);
            if (!string.Equals(language, AppSettings.Language, StringComparison.OrdinalIgnoreCase))
            {
                AppSettings.Language = language;
                Localization.Apply(language);
            }
        }
        catch (Exception ex)
        {
            Log.Write($"Settings: save failed: {ex.Message}");
            DialogResult = DialogResult.None;
            MessageBox.Show(this, string.Format(Strings.SettingsSaveFailed, ex.Message), Strings.SettingsTitle,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        _onSaved?.Invoke();
    }
}
