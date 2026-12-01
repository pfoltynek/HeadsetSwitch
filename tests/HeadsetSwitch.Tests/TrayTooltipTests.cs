using Xunit;
namespace HeadsetSwitch.Tests;

public class TrayTooltipTests
{
    [Fact]
    public void Compose_NoUpdateLine_StatusOnly() => Assert.Equal("status", TrayTooltip.Compose("status", null));

    [Fact]
    public void Compose_EmptyUpdateLine_StatusOnly() => Assert.Equal("status", TrayTooltip.Compose("status", ""));

    [Fact]
    public void Compose_UpdateLine_SecondLine()
        => Assert.Equal("status\nUpdate 1.2 ready", TrayTooltip.Compose("status", "Update 1.2 ready"));

    [Fact]
    public void Compose_TooLong_TruncatesStatusKeepsUpdateLine()
    {
        var result = TrayTooltip.Compose(new string('s', 300), "Update 1.2 ready");
        Assert.True(result.Length <= 127);
        Assert.EndsWith("\nUpdate 1.2 ready", result);
        Assert.StartsWith("sss", result);
    }

    [Fact]
    public void Compose_ExactlyAtLimit_NotTruncated()
    {
        var update = "Update 1.2 ready";
        var status = new string('s', 127 - update.Length - 1);
        Assert.Equal(status + "\n" + update, TrayTooltip.Compose(status, update));
    }

    [Fact]
    public void Compose_NoUpdateTooLong_StatusTruncatedToMax()
        => Assert.Equal(127, TrayTooltip.Compose(new string('s', 500), null).Length);

    [Theory]
    [InlineData(200, 127)] [InlineData(127, 127)] [InlineData(126, 127)] [InlineData(500, 20)]
    public void Compose_UpdateLineAtOrOverMax_NeverExceedsMax(int updateLength, int max)
    {
        var result = TrayTooltip.Compose("status", new string('u', updateLength), max);
        Assert.True(result.Length <= max, $"length {result.Length} > {max}");
    }

    [Fact]
    public void Compose_BothVeryLong_NeverExceedsMax()
        => Assert.True(TrayTooltip.Compose(new string('s', 300), new string('u', 300)).Length <= 127);

    [Fact]
    public void Compose_CustomMax_Respected()
        => Assert.True(TrayTooltip.Compose(new string('s', 100), "U", 20).Length <= 20);
}
