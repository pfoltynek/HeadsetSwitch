namespace HeadsetSwitch.Tests;

public class FirstRunTests
{
    [Fact]
    public void ShouldShow_NoDeviceNotDoneTrayMode_ReturnsTrue() =>
        Assert.True(FirstRun.ShouldShow(null, false, false));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ShouldShow_BlankDevice_TreatedAsNoDevice(string dev) =>
        Assert.True(FirstRun.ShouldShow(dev, false, false));

    [Fact]
    public void ShouldShow_DeviceStored_ReturnsFalse() =>
        Assert.False(FirstRun.ShouldShow("dev-1", false, false));

    [Fact]
    public void ShouldShow_AlreadyShownAndNoDevice_ReturnsFalse() =>
        Assert.False(FirstRun.ShouldShow(null, true, false));

    [Fact]
    public void ShouldShow_CliInvocation_ReturnsFalse() =>
        Assert.False(FirstRun.ShouldShow(null, false, true));

    [Fact]
    public void ShouldShow_DeviceStoredAndDone_ReturnsFalse() =>
        Assert.False(FirstRun.ShouldShow("dev-1", true, true));
}
