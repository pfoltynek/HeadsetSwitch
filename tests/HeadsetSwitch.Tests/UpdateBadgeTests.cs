using System.Drawing;
using Xunit;
namespace HeadsetSwitch.Tests;

public class UpdateBadgeTests
{
    [Theory]
    [InlineData(16, 6)] [InlineData(20, 7)] [InlineData(24, 9)] [InlineData(32, 11)]
    [InlineData(1, 6)] [InlineData(0, 6)] [InlineData(-5, 6)]
    public void Diameter_Size_MatchesSpecWithMinimum(int size, int expected)
        => Assert.Equal(expected, UpdateBadge.Diameter(size));

    [Theory]
    [InlineData(16)] [InlineData(20)] [InlineData(24)] [InlineData(32)] [InlineData(48)]
    public void Bounds_Size_TopRightCorner(int size)
    {
        var d = UpdateBadge.Diameter(size);
        Assert.Equal(new Rectangle(size - d, 0, d, d), UpdateBadge.Bounds(size));
    }

    [Fact]
    public void Color_LightTaskbar_DarkerOrange()
        => Assert.Equal(Color.FromArgb(255, 0xF2, 0x64, 0x10), UpdateBadge.Color(AppTheme.Light));

    [Fact]
    public void Color_DarkTaskbar_LighterOrange()
        => Assert.Equal(Color.FromArgb(255, 0xFF, 0x7D, 0x28), UpdateBadge.Color(AppTheme.Dark));

    [Theory]
    [InlineData(TrayState.Connected)] [InlineData(TrayState.Disconnected)]
    [InlineData(TrayState.Busy)] [InlineData(TrayState.NoDevice)]
    public void Render_UpdateAvailable_OrangeFullOpacityAtBadgeCenter(TrayState state)
    {
        using var bmp = TrayIcons.Render(state, AppTheme.Dark, 32, updateAvailable: true);
        var r = UpdateBadge.Bounds(32);
        var p = bmp.GetPixel(r.X + r.Width / 2, r.Y + r.Height / 2);
        Assert.Equal(255, p.A);
        Assert.True(p.R > 220 && p.G is > 90 and < 160 && p.B < 80, $"not orange: {p}");
    }

    [Fact]
    public void Render_NoUpdate_NoOrangeAtBadgeCenter()
    {
        using var bmp = TrayIcons.Render(TrayState.Connected, AppTheme.Dark, 32, updateAvailable: false);
        var r = UpdateBadge.Bounds(32);
        var p = bmp.GetPixel(r.X + r.Width / 2, r.Y + r.Height / 2);
        Assert.False(p.A == 255 && p.R > 220 && p.G is > 90 and < 160 && p.B < 80, $"unexpected orange: {p}");
    }

    [Fact]
    public void Render_UpdateAvailable_StatusDotStaysBottomRight()
    {
        using var bmp = TrayIcons.Render(TrayState.Connected, AppTheme.Light, 32, updateAvailable: true);
        var p = bmp.GetPixel(29, 29);
        Assert.True(p.G > p.R && p.A > 200, $"expected green status dot: {p}");
    }
}
