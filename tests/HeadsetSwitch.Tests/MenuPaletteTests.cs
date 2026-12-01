using System;
using System.Drawing;
using Xunit;
namespace HeadsetSwitch.Tests;

public class MenuPaletteTests
{
    private static double Lin(byte c) { var s = c / 255.0; return s <= 0.03928 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4); }
    private static double Lum(Color c) => 0.2126 * Lin(c.R) + 0.7152 * Lin(c.G) + 0.0722 * Lin(c.B);
    private static double Ratio(Color a, Color b) { var x = Lum(a); var y = Lum(b); return (Math.Max(x, y) + 0.05) / (Math.Min(x, y) + 0.05); }

    public static TheoryData<AppTheme> Themes => new() { AppTheme.Light, AppTheme.Dark };

    [Theory, MemberData(nameof(Themes))]
    public void For_Theme_TextContrastAtLeast7(AppTheme t)
    { var p = MenuPalette.For(t); Assert.True(Ratio(p.Text, p.Background) >= 7); }

    [Theory, MemberData(nameof(Themes))]
    public void For_Theme_DisabledTextContrastBetween3AndText(AppTheme t)
    {
        var p = MenuPalette.For(t);
        var d = Ratio(p.DisabledText, p.Background);
        Assert.True(d >= 3);
        Assert.True(d < Ratio(p.Text, p.Background));
    }

    [Theory, MemberData(nameof(Themes))]
    public void For_Theme_HoverDistinctButSubtle(AppTheme t)
    {
        var p = MenuPalette.For(t);
        Assert.NotEqual(p.Background.ToArgb(), p.Hover.ToArgb());
        Assert.True(Ratio(p.Hover, p.Background) < 1.5);
    }

    [Theory, MemberData(nameof(Themes))]
    public void For_Theme_SeparatorDiffersFromBackground(AppTheme t)
    { var p = MenuPalette.For(t); Assert.NotEqual(p.Background.ToArgb(), p.Separator.ToArgb()); }

    [Theory, MemberData(nameof(Themes))]
    public void For_Theme_ColorsAreOpaque(AppTheme t)
    { var p = MenuPalette.For(t); Assert.All(new[] { p.Background, p.Text, p.DisabledText, p.Hover, p.Separator }, c => Assert.Equal(255, c.A)); }

    [Fact]
    public void For_DarkVsLight_DarkBackgroundDarker()
    { Assert.True(Lum(MenuPalette.For(AppTheme.Dark).Background) < Lum(MenuPalette.For(AppTheme.Light).Background)); }

    [Fact]
    public void For_DarkVsLight_PalettesDiffer()
    {
        var l = MenuPalette.For(AppTheme.Light); var d = MenuPalette.For(AppTheme.Dark);
        Assert.NotEqual(l.Background.ToArgb(), d.Background.ToArgb());
        Assert.NotEqual(l.Text.ToArgb(), d.Text.ToArgb());
    }

    [Fact]
    public void For_UndefinedEnumValue_FallsBackToLight()
    {
        var p = MenuPalette.For((AppTheme)99);
        Assert.Equal(MenuPalette.For(AppTheme.Light).Background.ToArgb(), p.Background.ToArgb());
    }
}
