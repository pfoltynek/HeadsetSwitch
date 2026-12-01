namespace HeadsetSwitch.Tests;

public class FirstRunUiTests
{
    [Fact]
    public void BluetoothSettingsUri_Always_IsMsSettingsBluetooth() =>
        Assert.Equal("ms-settings:bluetooth", FirstRun.BluetoothSettingsUri);
}
