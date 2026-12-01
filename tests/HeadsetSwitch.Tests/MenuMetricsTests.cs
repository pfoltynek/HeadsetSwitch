using Xunit;
namespace HeadsetSwitch.Tests;

public class MenuMetricsTests
{
    [Theory]
    [InlineData(32, 96, 32)]
    [InlineData(32, 144, 48)]
    [InlineData(32, 192, 64)]
    [InlineData(0, 144, 0)]
    [InlineData(11, 120, 14)]   // 13.75 -> 14
    [InlineData(1, 120, 1)]     // 1.25 -> 1
    public void Scale_Dpi_RoundsToNearest(int px, int dpi, int expected)
        => Assert.Equal(expected, MenuMetrics.Scale(px, dpi));

    [Theory]
    [InlineData(0)]
    [InlineData(-96)]
    public void Scale_NonPositiveDpi_ReturnsInputUnchanged(int dpi)
        => Assert.Equal(20, MenuMetrics.Scale(20, dpi));

    [Fact]
    public void Scale_SmallValueHighDpi_ScalesUp()
        => Assert.Equal(2, MenuMetrics.Scale(1, 192));
}
