using System.Diagnostics;
using System.Reflection;
using HeadsetSwitch.Interop;
using Microsoft.Win32;

namespace HeadsetSwitch;

/// <summary>About window: version, license, links and the third-party notices (expandable).</summary>
internal sealed class AboutForm : Form
{
    private const string HomepageUrl = "https://github.com/pfoltynek/HeadsetSwitch";
    private const string ReleasesUrl = "https://github.com/pfoltynek/HeadsetSwitch/releases";

    private readonly TableLayoutPanel _layout = new()
    {
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        ColumnCount = 1,
        AccessibleName = Strings.AboutTitle,
        Dock = DockStyle.Fill,
        Padding = new Padding(16),
    };
    private Bitmap? _iconBitmap;
    private Font? _titleFont;
    private readonly List<Label> _labels = [];
    private readonly List<LinkLabel> _links = [];
    private readonly Button _noticesButton = new() { AutoSize = true, Text = Strings.AboutThirdParty };
    private readonly Button _closeButton = new() { AutoSize = true, Text = Strings.AboutClose };
    private readonly TextBox _notices = new()
    {
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Both,
        WordWrap = false,
        Font = new Font(FontFamily.GenericMonospace, 9f),
        Visible = false,
        Dock = DockStyle.Fill,
    };

    public AboutForm()
    {
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Text = Strings.AboutTitle;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterScreen;
        // The window is modeless (Show, not ShowDialog), so a button DialogResult would not close it.
        // Esc and Enter go through Accept/CancelButton to this click handler.
        _closeButton.Click += (_, _) => Close();
        AcceptButton = _closeButton;
        CancelButton = _closeButton;
        try { if (Environment.ProcessPath is { } exe) Icon = Icon.ExtractAssociatedIcon(exe); }
        catch (Exception ex) { Log.Write($"About icon: {ex.Message}"); }

        BuildLayout();
        Controls.Add(_layout);
        ApplyTheme();
        SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
    }

    private void BuildLayout()
    {
        var header = new TableLayoutPanel { AccessibleName = "HeadsetSwitch", AutoSize = true, ColumnCount = 2, Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, 0, 12) };
        if (Icon is not null)
            header.Controls.Add(new PictureBox { AccessibleName = "HeadsetSwitch", Image = _iconBitmap = new Icon(Icon, 48, 48).ToBitmap(), SizeMode = PictureBoxSizeMode.AutoSize, Margin = new Padding(0, 0, 12, 0) });
        var title = new TableLayoutPanel { AccessibleName = "HeadsetSwitch", AutoSize = true, ColumnCount = 1, Anchor = AnchorStyles.Left };
        var name = Wrapped("HeadsetSwitch");
        name.Font = _titleFont = new Font(Font.FontFamily, 14f, FontStyle.Bold);
        title.Controls.Add(name);
        title.Controls.Add(Wrapped(AppInfo.Version));
        header.Controls.Add(title);
        _layout.Controls.Add(header);

        var assembly = typeof(AboutForm).Assembly;
        _layout.Controls.Add(Wrapped(assembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright ?? ""));
        _layout.Controls.Add(Wrapped(Strings.AboutLicense));
        _layout.Controls.Add(Link(Strings.AboutHomepage, HomepageUrl));
        _layout.Controls.Add(Link(Strings.AboutReleases, ReleasesUrl));
        var disclaimer = Wrapped(Strings.AboutDisclaimer);
        disclaimer.Margin = new Padding(0, 12, 0, 12);
        _layout.Controls.Add(disclaimer);

        var buttons = new FlowLayoutPanel { AccessibleName = Strings.AboutTitle, AutoSize = true, Anchor = AnchorStyles.Right, WrapContents = false };
        _noticesButton.Click += (_, _) => ToggleNotices();
        buttons.Controls.Add(_noticesButton);
        buttons.Controls.Add(_closeButton);
        _layout.Controls.Add(buttons);
        _layout.Controls.Add(_notices);
    }

    private Label Wrapped(string text)
    {
        var label = new Label { AutoSize = true, Text = text, Margin = new Padding(0, 0, 0, 4), MaximumSize = new Size(LogicalToDeviceUnits(420), 0) };
        _labels.Add(label);
        return label;
    }

    private LinkLabel Link(string text, string url)
    {
        var link = new LinkLabel { AutoSize = true, Text = text, Margin = new Padding(0, 0, 0, 4) };
        link.LinkClicked += (_, _) => OpenUrl(url);
        _links.Add(link);
        return link;
    }

    private void ToggleNotices()
    {
        if (!_notices.Visible)
        {
            if (_notices.TextLength == 0) _notices.Text = ThirdPartyNotices.FullText.ReplaceLineEndings("\r\n");
            _notices.Size = new Size(LogicalToDeviceUnits(520), LogicalToDeviceUnits(260));
            _notices.Margin = new Padding(0, 12, 0, 0);
            _notices.Dock = DockStyle.None;
            _notices.Select(0, 0);
        }
        _notices.Visible = !_notices.Visible;
    }

    private static void OpenUrl(string url)
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch (Exception ex) { Log.Write($"Open {url}: {ex.Message}"); }
    }

    private void ApplyTheme()
    {
        var theme = ThemeDetector.Apps();
        var palette = MenuPalette.For(theme);
        BackColor = palette.Background;
        ForeColor = palette.Text;
        foreach (var label in _labels) label.ForeColor = palette.Text;
        foreach (var link in _links)
        {
            link.LinkColor = theme == AppTheme.Dark ? Color.FromArgb(120, 180, 255) : Color.FromArgb(0, 102, 204);
            link.ActiveLinkColor = link.LinkColor;
        }
        foreach (var button in new[] { _noticesButton, _closeButton })
        {
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = palette.Hover;
            button.ForeColor = palette.Text;
            button.FlatAppearance.BorderColor = palette.Separator;
        }
        _notices.BackColor = palette.Background;
        _notices.ForeColor = palette.Text;
        if (IsHandleCreated) Dwm.StyleWindow(Handle, theme == AppTheme.Dark);
    }


    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Dwm.StyleWindow(Handle, ThemeDetector.Apps() == AppTheme.Dark);
    }

    private void OnUserPreferenceChanged(object? sender, UserPreferenceChangedEventArgs e)
    {
        if (e.Category is not (UserPreferenceCategory.General or UserPreferenceCategory.Color)) return;
        try { BeginInvoke(() => { if (!IsDisposed) ApplyTheme(); }); }
        catch (InvalidOperationException) { } // handle gone: the window is closing
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
            _iconBitmap?.Dispose();
            _titleFont?.Dispose();
            _notices.Font.Dispose();
        }
        base.Dispose(disposing);
    }
}

