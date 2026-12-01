using System.Globalization;
using System.Resources;

namespace HeadsetSwitch;

/// <summary>Typed accessor for Strings.resx (English) / Strings.cs.resx (Czech).</summary>
internal static class Strings
{
    private static readonly ResourceManager Manager = new("HeadsetSwitch.Strings", typeof(Strings).Assembly);

    /// <summary>Culture used for lookups; set by <see cref="Localization.Apply"/>.</summary>
    public static CultureInfo? Culture { get; set; }

    private static string Get(string name) => Manager.GetString(name, Culture) ?? name;

    public static string NoDeviceTitle => Get("NoDeviceTitle");
    public static string NoDeviceText => Get("NoDeviceText");
    public static string ConnectRejected => Get("ConnectRejected");
    public static string DisconnectRejected => Get("DisconnectRejected");
    public static string DefaultDeviceName => Get("DefaultDeviceName");
    public static string ConnectFailedApple => Get("ConnectFailedApple");
    public static string ConnectFailedGeneric => Get("ConnectFailedGeneric");
    public static string Battery => Get("Battery");
    public static string StatusNoDevice => Get("StatusNoDevice");
    public static string StatusConnecting => Get("StatusConnecting");
    public static string StatusDisconnecting => Get("StatusDisconnecting");
    public static string StatusConnected => Get("StatusConnected");
    public static string StatusDisconnected => Get("StatusDisconnected");
    public static string MenuDisconnect => Get("MenuDisconnect");
    public static string MenuConnect => Get("MenuConnect");
    public static string MenuDevices => Get("MenuDevices");
    public static string DeviceConnectedSuffix => Get("DeviceConnectedSuffix");
    public static string MenuBluetoothSettings => Get("MenuBluetoothSettings");
    public static string MenuAutoStart => Get("MenuAutoStart");
    public static string MenuExit => Get("MenuExit");
    public static string AutoStartTitle => Get("AutoStartTitle");
    public static string BatteryLeft => Get("BatteryLeft");
    public static string BatteryRight => Get("BatteryRight");
    public static string BatteryCase => Get("BatteryCase");
    public static string CliNoDevice => Get("CliNoDevice");
    public static string CliAlreadyConnected => Get("CliAlreadyConnected");
    public static string CliAlreadyDisconnected => Get("CliAlreadyDisconnected");
    public static string CliReconnectAccepted => Get("CliReconnectAccepted");
    public static string CliDisconnectAccepted => Get("CliDisconnectAccepted");
    public static string CliDoneConnected => Get("CliDoneConnected");
    public static string CliDoneDisconnected => Get("CliDoneDisconnected");
    public static string CliTimeout => Get("CliTimeout");
    public static string MenuSettings => Get("MenuSettings");
    public static string SettingsTitle => Get("SettingsTitle");
    public static string SettingsHeadset => Get("SettingsHeadset");
    public static string SettingsLoading => Get("SettingsLoading");
    public static string SettingsNoDevices => Get("SettingsNoDevices");
    public static string SettingsAutoStart => Get("SettingsAutoStart");
    public static string SettingsLanguage => Get("SettingsLanguage");
    public static string FirstRunNoHeadphones => Get("FirstRunNoHeadphones");
    public static string FirstRunOpenBluetooth => Get("FirstRunOpenBluetooth");
    public static string LanguageAuto => Get("LanguageAuto");
    public static string SettingsOk => Get("SettingsOk");
    public static string SettingsCancel => Get("SettingsCancel");
    public static string SettingsSaveFailed => Get("SettingsSaveFailed");
    public static string MenuCheckUpdates => Get("MenuCheckUpdates");
    public static string UpdateInProgress => Get("UpdateInProgress");
    public static string UpdateTitle => Get("UpdateTitle");
    public static string UpdateUpToDate => Get("UpdateUpToDate");
    public static string UpdateDownloaded => Get("UpdateDownloaded");
    public static string UpdateError => Get("UpdateError");
    public static string UpdateNotInstalled => Get("UpdateNotInstalled");
    public static string UpdateMessage(UpdateResult result) => Get(UpdateMessages.ResourceKey(result));
}
