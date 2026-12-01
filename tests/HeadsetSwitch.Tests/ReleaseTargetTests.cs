using System.Runtime.InteropServices;

namespace HeadsetSwitch.Tests;

public class ReleaseTargetTests
{
    [Theory]
    [InlineData(Architecture.X64, "win-x64")]
    [InlineData(Architecture.Arm64, "win-arm64")]
    public void GetRid_SupportedArchitecture_ReturnsRid(Architecture arch, string rid)
        => Assert.Equal(rid, ReleaseTarget.GetRid(arch));

    [Theory]
    [InlineData(Architecture.X86)]
    [InlineData(Architecture.Arm)]
    public void GetRid_UnsupportedArchitecture_Throws(Architecture arch)
        => Assert.Throws<NotSupportedException>(() => ReleaseTarget.GetRid(arch));

    [Theory]
    [InlineData("win-x64", true)]
    [InlineData("win-arm64", true)]
    [InlineData("WIN-X64", false)]
    [InlineData("linux-x64", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValidRid_Value_Decides(string? rid, bool expected)
        => Assert.Equal(expected, ReleaseTarget.IsValidRid(rid));

    [Fact]
    public void GetChannel_Rid_EqualsRid()
        => Assert.Equal("win-arm64", ReleaseTarget.GetChannel("win-arm64"));

    [Fact]
    public void GetChannel_InvalidRid_Throws()
        => Assert.Throws<ArgumentException>(() => ReleaseTarget.GetChannel("osx-x64"));
}
