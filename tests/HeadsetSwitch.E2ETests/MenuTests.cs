using System.Drawing;
using System.Drawing.Imaging;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.Patterns;

namespace HeadsetSwitch.E2ETests;

// One app instance at a time (single-instance mutex, one menu on screen).
[Collection("E2E")]
public class MenuTests
{
    private static AutomationElement Item(AppSession app, string name) =>
        AppSession.WaitFor(() => app.AllItems().FirstOrDefault(i => (i.Name ?? "") == name), $"menu item '{name}'");

    private static void Expand(AutomationElement item)
    {
        if (item.Patterns.ExpandCollapse.IsSupported) item.Patterns.ExpandCollapse.Pattern.Expand();
        else Mouse.MoveTo(item.GetClickablePoint());
    }

    /// <summary>The submenu popup is a separate top-level window; returns the item names that appear in it after the expand.</summary>
    private static string[] SubmenuItems(AppSession app, AutomationElement parent, string expectedFirst)
    {
        return AppSession.WaitFor(() =>
        {
            var names = AppSession.Names(app.AllItems());
            if (names.Contains(expectedFirst)) return names;
            Expand(parent); // retried: the popup may not have been ready for the first request
            return null;
        }, $"submenu with '{expectedFirst}'");
    }

    [Fact]
    public void Menu_ListsFakeDevicesAndNineLanguages()
    {
        using var app = AppSession.Start();
        var menu = app.OpenMenu();

        var devices = Item(app, "Devices");
        var names = SubmenuItems(app, devices, "Test Headphones Two");
        Assert.Contains(names, n => n.Contains("Test Headphones One"));
        Assert.Contains("Test Headphones Two", names);

        var language = Item(app, "Language");
        var langNames = SubmenuItems(app, language, "Deutsch");
        string[] expected = ["Automatic", "English", "Čeština", "Slovenčina", "Deutsch", "Polski", "Français", "Español", "Italiano"];
        Assert.Equal(expected, expected.Where(langNames.Contains));
    }

    [Fact]
    public void Language_SwitchToGerman_ChangesMenuText()
    {
        using var app = AppSession.Start();
        var menu = app.OpenMenu();
        Assert.Contains("Exit", AppSession.Names(app.Items(menu)));

        var language = Item(app, "Language");
        SubmenuItems(app, language, "Deutsch");
        Item(app, "Deutsch").Patterns.Invoke.Pattern.Invoke();

        var reopened = AppSession.WaitFor(() =>
        {
            var m = app.OpenMenuIfClosed();
            return m is not null && !AppSession.Names(app.Items(m)).Contains("Exit") ? m : null;
        }, "German menu");
        var german = AppSession.Names(app.Items(reopened));
        Assert.DoesNotContain("Language", german);
        Assert.DoesNotContain("Exit", german);
    }

    [Theory]
    [InlineData("dark")]
    [InlineData("light")]
    public void Theme_Override_ChangesMenuBackground(string theme)
    {
        using var app = AppSession.Start(theme);
        var menu = app.OpenMenu();
        // The first item is the disabled status line, so it is never highlighted whatever the cursor does.
        var status = app.Items(menu).First();
        var rect = status.BoundingRectangle;
        var point = new Point(rect.Right - 8, rect.Top + rect.Height / 2);
        Thread.Sleep(300);

        var color = Capture(point);
        var luminance = (0.299 * color.R + 0.587 * color.G + 0.114 * color.B);
        if (theme == "dark") Assert.True(luminance < 100, $"expected dark background, got {color}");
        else Assert.True(luminance > 200, $"expected light background, got {color}");
    }

    [Fact]
    public void Menu_PendingUpdate_FirstItemOffersUpdate()
    {
        using var app = AppSession.Start(updateVersion: "9.9.9");
        var menu = app.OpenMenu();
        Assert.Contains("9.9.9", app.Items(menu).First().Name);
    }

    [Fact]
    public void Menu_NoPendingUpdate_NoUpdateItem()
    {
        using var app = AppSession.Start();
        var menu = app.OpenMenu();
        Assert.DoesNotContain(AppSession.Names(app.Items(menu)), n => n.Contains("9.9.9"));
    }

    [Fact]
    public void About_Click_ShowsWindowWithVersionAndMit()
    {
        using var app = AppSession.Start();
        app.OpenMenu();
        Item(app, "About HeadsetSwitch…").Patterns.Invoke.Pattern.Invoke();

        var window = AppSession.WaitFor(() => app.FramedWindows().FirstOrDefault(w =>
            w.FindAllDescendants().Any(e => (e.Name ?? "").Contains("MIT"))), "About window");

        var texts = window.FindAllDescendants().Select(e => e.Name ?? "").Where(t => t.Length > 0).ToArray();
        Assert.Contains(texts, t => System.Text.RegularExpressions.Regex.IsMatch(t, @"\d+\.\d+\.\d+"));
        Assert.DoesNotContain(texts, t => System.Text.RegularExpressions.Regex.IsMatch(t, @"\d+\.\d+\.\d+\+"));

        // The Close button must close the modeless window (regression: it only set DialogResult).
        window.FindAllDescendants().First(e => e.Name == "Close").Patterns.Invoke.Pattern.Invoke();
        AppSession.WaitFor(() => app.FramedWindows().Any() ? null : "closed", "About window closed");
    }

    private static Color Capture(Point p)
    {
        using var bmp = new Bitmap(1, 1, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp)) g.CopyFromScreen(p, Point.Empty, new Size(1, 1));
        return bmp.GetPixel(0, 0);
    }
}
