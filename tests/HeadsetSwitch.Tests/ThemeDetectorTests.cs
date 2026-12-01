using Xunit;
namespace HeadsetSwitch.Tests;

public class ThemeDetectorTests
{
    [Fact] public void FromRegistry_Zero_Dark() => Assert.Equal(AppTheme.Dark, ThemeDetector.FromRegistry(0));
    [Fact] public void FromRegistry_One_Light() => Assert.Equal(AppTheme.Light, ThemeDetector.FromRegistry(1));
    [Fact] public void FromRegistry_Null_Light() => Assert.Equal(AppTheme.Light, ThemeDetector.FromRegistry(null));
    [Fact] public void FromRegistry_String_Light() => Assert.Equal(AppTheme.Light, ThemeDetector.FromRegistry("0"));
    [Fact] public void FromRegistry_ByteArray_Light() => Assert.Equal(AppTheme.Light, ThemeDetector.FromRegistry(new byte[] { 0 }));
    [Fact] public void FromRegistry_OutOfRange_Light() => Assert.Equal(AppTheme.Light, ThemeDetector.FromRegistry(5));
    [Fact] public void FromRegistry_Negative_Light() => Assert.Equal(AppTheme.Light, ThemeDetector.FromRegistry(-1));
    [Fact] public void FromRegistry_LongZero_Light() => Assert.Equal(AppTheme.Light, ThemeDetector.FromRegistry(0L));
    [Fact] public void SystemFromRegistry_Zero_Dark() => Assert.Equal(AppTheme.Dark, ThemeDetector.SystemFromRegistry(0));
    [Fact] public void SystemFromRegistry_One_Light() => Assert.Equal(AppTheme.Light, ThemeDetector.SystemFromRegistry(1));
    [Fact] public void SystemFromRegistry_Null_Light() => Assert.Equal(AppTheme.Light, ThemeDetector.SystemFromRegistry(null));
    [Fact] public void SystemFromRegistry_String_Light() => Assert.Equal(AppTheme.Light, ThemeDetector.SystemFromRegistry("x"));
}
