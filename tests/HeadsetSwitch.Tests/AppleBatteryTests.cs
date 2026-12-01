namespace HeadsetSwitch.Tests;

public class AppleBatteryTests
{
    private static byte[] Advertisement(byte status = 0x20, byte pods = 0x78, byte caseAndCharging = 0x15)
    {
        var d = new byte[27];
        d[0] = 0x07;
        d[1] = 0x19;
        d[5] = status;
        d[6] = pods;
        d[7] = caseAndCharging;
        return d;
    }

    [Fact]
    public void Parse_DecodesLevelsAndCharging()
    {
        // status bit 0x20 set = not flipped: left = low nibble, right = high nibble.
        var battery = AppleBattery.Parse(Advertisement(), -50, DateTime.Now);

        Assert.NotNull(battery);
        Assert.Equal(80, battery.Left);
        Assert.Equal(70, battery.Right);
        Assert.Equal(50, battery.Case);
        Assert.True(battery.LeftCharging);   // charging bits 0b001 = left when not flipped
        Assert.False(battery.RightCharging);
        Assert.False(battery.CaseCharging);
    }

    [Fact]
    public void Parse_UnknownNibbleIsNull()
    {
        var battery = AppleBattery.Parse(Advertisement(pods: 0xF5, caseAndCharging: 0x0F), -50, DateTime.Now);

        Assert.NotNull(battery);
        Assert.Null(battery.Case);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(26)]
    [InlineData(28)]
    public void Parse_RejectsWrongLength(int length)
    {
        Assert.Null(AppleBattery.Parse(new byte[length], -50, DateTime.Now));
    }

    [Fact]
    public void Parse_RejectsOtherMessageType()
    {
        var d = Advertisement();
        d[0] = 0x10;
        Assert.Null(AppleBattery.Parse(d, -50, DateTime.Now));
    }
}
