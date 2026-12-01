namespace HeadsetSwitch.Tests;

public class LegacyInstallTests
{
    private const string Root = @"C:\Users\u\AppData\Local";
    private const string Dir = @"C:\Users\u\AppData\Local\Programs\HeadsetSwitch";

    [Fact]
    public void GetDirectory_FromLocalAppData_ReturnsProgramsHeadsetSwitch()
        => Assert.Equal(Dir, LegacyInstall.GetDirectory(Root));

    [Fact]
    public void GetDirectory_TrailingSeparator_IsNormalized()
        => Assert.Equal(Dir, LegacyInstall.GetDirectory(Root + @"\"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void GetDirectory_EmptyRoot_Throws(string? root)
        => Assert.ThrowsAny<ArgumentException>(() => LegacyInstall.GetDirectory(root!));

    [Theory]
    [InlineData(Dir, true)]
    [InlineData(Dir + @"\", true)]
    [InlineData(@"c:\users\U\appdata\local\programs\headsetswitch", true)]
    [InlineData(Dir + @"\HeadsetSwitch.exe", true)]
    [InlineData(Dir + @"\sub\x.dll", true)]
    [InlineData(Dir + @"2\HeadsetSwitch.exe", false)]
    [InlineData(@"C:\Users\u\AppData\Local\HeadsetSwitch\current\HeadsetSwitch.exe", false)]
    [InlineData(@"C:\Users\u\AppData\Local\Programs", false)]
    [InlineData(Dir + @"\..\..\HeadsetSwitch\current\a.exe", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsInLegacyDirectory_Path_Decides(string? path, bool expected)
        => Assert.Equal(expected, LegacyInstall.IsInLegacyDirectory(path, Dir));

    private const string Q = "\"";
    private const string NewExe = @"C:\Users\u\AppData\Local\HeadsetSwitch\current\HeadsetSwitch.exe";

    [Theory]
    [InlineData(Q + Dir + @"\HeadsetSwitch.exe" + Q, true)]
    [InlineData(Dir + @"\HeadsetSwitch.exe", true)]
    [InlineData(Q + Dir + @"\HeadsetSwitch.exe" + Q + " --tray", true)]
    [InlineData(Q + @"c:\users\u\appdata\local\programs\headsetswitch\headsetswitch.exe" + Q, true)]
    [InlineData(Q + NewExe + Q, false)]
    [InlineData(Q + Dir + @"2\HeadsetSwitch.exe" + Q, false)]
    [InlineData(Q, false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void ShouldRewriteRunValue_Value_Decides(string? value, bool expected)
        => Assert.Equal(expected, LegacyInstall.ShouldRewriteRunValue(value, Dir));

    [Theory]
    [InlineData(true, Q + Dir + @"\HeadsetSwitch.exe" + Q, true)]
    [InlineData(true, null, false)]
    [InlineData(true, Q + NewExe + Q, true)]
    [InlineData(true, "", false)]
    [InlineData(false, null, true)]
    [InlineData(false, Q + NewExe + Q, true)]
    [InlineData(false, Q + Dir + @"\HeadsetSwitch.exe" + Q, true)]
    [InlineData(false, "", true)]
    [InlineData(false, Q + @"D:\Dev\Build\HeadsetSwitch.exe" + Q, true)]
    [InlineData(true, Q + @"D:\Dev\Build\HeadsetSwitch.exe" + Q, true)]
    public void ShouldEnableAutoStartOnInstall_State_Decides(bool legacyExists, string? runValue, bool expected)
        => Assert.Equal(expected, LegacyInstall.ShouldEnableAutoStartOnInstall(legacyExists, runValue, Dir));
}
