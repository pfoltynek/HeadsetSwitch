namespace HeadsetSwitch;

/// <summary>Names shared by the app's test mode and the E2E project (which links this file).</summary>
internal static class TestModeNames
{
    public const string SettingsKey = @"Software\HeadsetSwitch.Test";
    public const string Mutex = @"Local\HeadsetSwitch.Test.SingleInstance";
    public const string ShowMenuEvent = @"Local\HeadsetSwitch.Test.ShowMenu";
}
