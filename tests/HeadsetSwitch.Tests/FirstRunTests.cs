namespace HeadsetSwitch.Tests;

public class FirstRunTests
{
    [Fact]
    public void Decide_NoDevicePairedExist_ReturnsChooseHint() =>
        Assert.Equal(FirstRunAction.ChooseHint, FirstRun.Decide(null, false, false, 2));

    [Fact]
    public void Decide_NoDeviceNonePaired_ReturnsPairHint() =>
        Assert.Equal(FirstRunAction.PairHint, FirstRun.Decide(null, false, false, 0));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Decide_BlankDevice_TreatedAsNoDevice(string dev) =>
        Assert.Equal(FirstRunAction.ChooseHint, FirstRun.Decide(dev, false, false, 1));

    [Fact]
    public void Decide_NegativePairedCount_ReturnsPairHint() =>
        Assert.Equal(FirstRunAction.PairHint, FirstRun.Decide(null, false, false, -1));

    [Fact]
    public void Decide_DeviceStored_ReturnsNone() =>
        Assert.Equal(FirstRunAction.None, FirstRun.Decide("dev-1", false, false, 3));

    [Fact]
    public void Decide_AlreadyDone_ReturnsNone() =>
        Assert.Equal(FirstRunAction.None, FirstRun.Decide(null, true, false, 3));

    [Fact]
    public void Decide_CliInvocation_ReturnsNone() =>
        Assert.Equal(FirstRunAction.None, FirstRun.Decide(null, false, true, 0));

    [Fact]
    public void Decide_DeviceStoredAndDoneCli_ReturnsNone() =>
        Assert.Equal(FirstRunAction.None, FirstRun.Decide("dev-1", true, true, 0));
}
