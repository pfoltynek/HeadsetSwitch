namespace HeadsetSwitch.Tests;

public class AppInfoTests
{
    [Theory]
    [InlineData("1.0.0+abc123", "1.0.0")]
    [InlineData("1.2.3", "1.2.3")]
    [InlineData("1.0.0-beta.1+abc.def", "1.0.0-beta.1")]
    [InlineData("1.0.0+a+b", "1.0.0")]
    [InlineData("1.0.0+", "1.0.0")]
    public void DisplayVersion_Metadata_IsStripped(string input, string expected) =>
        Assert.Equal(expected, AppInfo.DisplayVersion(input));

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void DisplayVersion_EmptyOrNull_DoesNotThrowAndHasNoPlus(string? input)
    {
        var result = AppInfo.DisplayVersion(input!);
        Assert.NotNull(result);
        Assert.DoesNotContain("+", result);
    }
}
