using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using HeadsetSwitch.Interop;

namespace HeadsetSwitch;

public enum TrayState { NoDevice, Disconnected, Busy, Connected }

/// <summary>Draws the headphone glyph from the Windows icon font, colored for the taskbar theme.</summary>
internal static class TrayIcons
{
    private const string HeadphoneGlyph = "";

    public static bool TaskbarIsLight()
    {
        return ThemeDetector.System() == AppTheme.Light;
    }

    public static Dictionary<(TrayState, bool), Icon> CreateAll(int size, AppTheme taskbar) =>
        Enum.GetValues<TrayState>().SelectMany(s => new[] { false, true }.Select(u => (s, u)))
            .ToDictionary(k => k, k => Create(k.s, size, taskbar, k.u));

    public static Bitmap Render(TrayState state, AppTheme taskbar, int size, bool updateAvailable = false)
    {
        var lightTaskbar = taskbar == AppTheme.Light;
        var foreground = lightTaskbar ? Color.FromArgb(28, 28, 28) : Color.White;
        var dimmed = lightTaskbar ? Color.FromArgb(150, 28, 28, 28) : Color.FromArgb(140, 255, 255, 255);

        var bitmap = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        using (var font = new Font(IconFontName(), size * 0.82f, GraphicsUnit.Pixel))
        using (var brush = new SolidBrush(state == TrayState.Connected ? foreground : dimmed))
        using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
        {
            g.DrawString(HeadphoneGlyph, font, brush, new RectangleF(0, 0, size, size), format);
        }

        Color? badge = state switch
        {
            TrayState.Connected => Color.FromArgb(16, 185, 80),
            TrayState.Busy => Color.FromArgb(245, 158, 11),
            TrayState.NoDevice => Color.FromArgb(220, 60, 60),
            _ => null,
        };
        if (badge is Color c)
        {
            var d = size * 0.42f;
            var rect = new RectangleF(size - d, size - d, d - 0.5f, d - 0.5f);
            using var brush = new SolidBrush(c);
            g.FillEllipse(brush, rect);
        }
        if (updateAvailable)
        {
            using var brush = new SolidBrush(UpdateBadge.Color(taskbar));
            g.FillEllipse(brush, UpdateBadge.Bounds(size));
        }
        return bitmap;
    }

    private static Icon Create(TrayState state, int size, AppTheme taskbar, bool updateAvailable)
    {
        using var bitmap = Render(state, taskbar, size, updateAvailable);
        var handle = bitmap.GetHicon();
        try
        {
            using var temp = Icon.FromHandle(handle);
            return (Icon)temp.Clone();
        }
        finally
        {
            NativeMethods.DestroyIcon(handle);
        }
    }

    private static string? _fontName;

    private static string IconFontName()
    {
        if (_fontName is not null) return _fontName;
        using var fonts = new InstalledFontCollection();
        _fontName = fonts.Families.Any(f => f.Name == "Segoe Fluent Icons") ? "Segoe Fluent Icons" : "Segoe MDL2 Assets";
        return _fontName;
    }
}

/// <summary>Orange "update ready" dot in the top-right corner of the tray icon.</summary>
internal static class UpdateBadge
{
    public static int Diameter(int size) => Math.Max(6, (int)Math.Ceiling(size * 0.34));

    public static Rectangle Bounds(int size)
    {
        var d = Diameter(size);
        return new Rectangle(size - d, 0, d, d);
    }

    public static Color Color(AppTheme taskbar) =>
        taskbar == AppTheme.Dark ? System.Drawing.Color.FromArgb(0xFF, 0x7D, 0x28) : System.Drawing.Color.FromArgb(0xF2, 0x64, 0x10);
}

/// <summary>Builds the tray tooltip, which Windows limits to 127 characters; the status is truncated before the update line.</summary>
internal static class TrayTooltip
{
    public static string Compose(string status, string? updateLine, int max = 127)
    {
        if (string.IsNullOrEmpty(updateLine)) return status.Length <= max ? status : status[..max];
        if (updateLine.Length >= max) return updateLine[..max]; // last resort: the update line alone fills the limit
        var room = Math.Max(0, max - updateLine.Length - 1);
        return (status.Length <= room ? status : status[..room]) + "\n" + updateLine;
    }
}
