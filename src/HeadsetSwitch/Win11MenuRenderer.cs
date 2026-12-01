using System.Drawing.Drawing2D;

namespace HeadsetSwitch;

/// <summary>Windows 11 style menu: flat, inset rounded highlight, thin separators, check marks in the text color.</summary>
internal sealed class Win11MenuRenderer : ToolStripProfessionalRenderer
{
    private MenuPalette _palette;

    public Win11MenuRenderer(AppTheme theme) : base(new ProfessionalColorTable()) => _palette = MenuPalette.For(theme);

    public void SetTheme(AppTheme theme)
    {
        _palette = MenuPalette.For(theme);
    }

    /// <summary>Gives the items the Windows 11 height; the menu draws no image column, only a check margin.</summary>
    public static void StyleItems(ToolStripItemCollection items, int dpi, Font font)
    {
        var vertical = Math.Max(0, (MenuMetrics.Scale(MenuMetrics.ItemHeight, dpi) - font.Height) / 2 - 2);
        foreach (ToolStripItem item in items)
        {
            if (item is not ToolStripMenuItem menuItem) continue;
            menuItem.Padding = new Padding(menuItem.Padding.Left, vertical, menuItem.Padding.Right, vertical);
            if (menuItem.DropDown is ToolStripDropDownMenu dropDown)
            {
                dropDown.ShowImageMargin = false;
                dropDown.ShowCheckMargin = true;
                dropDown.Font = font;
                StyleItems(dropDown.Items, dpi, font);
            }
        }
    }

    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e) =>
        e.Graphics.Clear(_palette.Background);

    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
    {
        if (e.ToolStrip is not { } strip) return;
        using var pen = new Pen(_palette.Separator);
        e.Graphics.DrawRectangle(pen, 0, 0, strip.Width - 1, strip.Height - 1);
    }

    protected override void OnRenderImageMargin(ToolStripRenderEventArgs e) { }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        var item = e.Item;
        if (!item.Enabled || !(item.Selected || item.Pressed)) return;

        var scale = e.ToolStrip?.DeviceDpi ?? 96;
        var inset = MenuMetrics.Scale(4, scale);
        var bounds = new Rectangle(inset, MenuMetrics.Scale(2, scale), item.Width - 2 * inset, item.Height - 2 * MenuMetrics.Scale(2, scale));
        var radius = MenuMetrics.Scale(MenuMetrics.Radius, scale) * 2;
        using var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90);
        path.AddArc(bounds.Right - radius, bounds.Y, radius, radius, 270, 90);
        path.AddArc(bounds.Right - radius, bounds.Bottom - radius, radius, radius, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - radius, radius, radius, 90, 90);
        path.CloseFigure();
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var brush = new SolidBrush(_palette.Hover);
        e.Graphics.FillPath(brush, path);
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        var color = e.Item.Enabled ? _palette.Text : _palette.DisabledText;
        var font = e.Item is UpdateMenuItem ? SemiboldFont(e.TextFont!) : e.TextFont;
        // WinForms lays the text rectangle out from the font's line height plus padding, which leaves the glyphs
        // a pixel or two off the item's middle. Center over the whole item height instead.
        var bounds = new Rectangle(e.TextRectangle.X, 0, e.TextRectangle.Width, e.Item.Height);
        var flags = (e.TextFormat & ~(TextFormatFlags.Top | TextFormatFlags.Bottom))
                    | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
        TextRenderer.DrawText(e.Graphics, e.Text, font, bounds, color, flags);
    }

    private Font? _semibold;

    private Font SemiboldFont(Font like)
    {
        if (_semibold is null || _semibold.Size != like.Size)
        {
            _semibold?.Dispose();
            _semibold = new Font("Segoe UI Semibold", like.Size, like.Style, like.Unit);
        }
        return _semibold;
    }

    public void Dispose() => _semibold?.Dispose();

    protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
    {
        var r = e.ImageRectangle;
        var s = Math.Min(r.Width, r.Height) / 2f;
        var cx = r.X + r.Width / 2f;
        var cy = r.Y + r.Height / 2f;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(e.Item.Enabled ? _palette.Text : _palette.DisabledText, Math.Max(1.5f, s / 5f));
        e.Graphics.DrawLines(pen, [new PointF(cx - s * 0.45f, cy), new PointF(cx - s * 0.1f, cy + s * 0.35f), new PointF(cx + s * 0.5f, cy - s * 0.35f)]);
    }

    protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
    {
        e.ArrowColor = e.Item?.Enabled == false ? _palette.DisabledText : _palette.Text;
        base.OnRenderArrow(e);
    }

    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
    {
        var y = e.Item.Height / 2;
        var inset = MenuMetrics.Scale(12, (e.ToolStrip?.DeviceDpi ?? 96));
        using var pen = new Pen(_palette.Separator);
        e.Graphics.DrawLine(pen, inset, y, e.Item.Width - inset, y);
    }
}

/// <summary>"Update and restart" entry; the renderer draws it in semibold text.</summary>
internal sealed class UpdateMenuItem(string text, EventHandler onClick) : ToolStripMenuItem(text, null, onClick);
