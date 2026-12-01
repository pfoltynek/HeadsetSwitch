using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using HeadsetSwitch.Interop;
using Microsoft.Win32;

namespace HeadsetSwitch;

internal enum TrayState { NoDevice, Disconnected, Busy, Connected }

/// <summary>Draws the headphone glyph from the Windows icon font, colored for the taskbar theme.</summary>
internal static class TrayIcons
{
    private const string HeadphoneGlyph = "";

    public static bool TaskbarIsLight()
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
        return key?.GetValue("SystemUsesLightTheme") is int v && v != 0;
    }

    public static Dictionary<TrayState, Icon> CreateAll(int size, bool lightTaskbar) =>
        Enum.GetValues<TrayState>().ToDictionary(s => s, s => Create(s, size, lightTaskbar));

    public static Bitmap Render(TrayState state, int size, bool lightTaskbar)
    {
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
        return bitmap;
    }

    private static Icon Create(TrayState state, int size, bool lightTaskbar)
    {
        using var bitmap = Render(state, size, lightTaskbar);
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
