# HeadsetSwitch

**English** | [Čeština](README.cz.md)

A small Windows tray app (next to the clock) that connects or disconnects paired Bluetooth headphones (AirPods, Logitech, Sony, Jabra, Bose…) with one click and shows their state in its icon.

| Icon | State |
|---|---|
| headphones + green dot | connected |
| grey headphones | disconnected |
| orange dot | connecting / disconnecting |
| red dot | no paired Bluetooth headphones |

## Usage

- **Left click**: connect / disconnect
- **Right click**: menu with state, battery, headphone selection, *Start at sign-in* and *Exit*

When several headphones are paired, the last selected one is used, otherwise the one currently connected, otherwise the first in the list.

## How it works

- Connecting uses the same mechanism as the *Connect* button in Windows Settings: the `KSPROPERTY_ONESHOT_RECONNECT` / `DISCONNECT` KS property on the Bluetooth audio filter (via Core Audio `IDeviceTopology` → `IKsControl`). **No admin rights needed.**
- Only headphones and headsets are listed (by the audio output type Windows reports as *Headphones* / *Headset*). Bluetooth speakers are not shown. The profiles of one device (A2DP stereo and Hands-Free) are merged by Bluetooth address.
- The state is tracked via `IMMNotificationClient` (immediately) and every 30 s as a fallback.
- Battery:
  - for all headphones that report it to Windows (over the Hands-Free profile, the same value as in Settings), a single percentage is shown,
  - for Apple headphones (AirPods, Beats) also L / R / case from BLE advertisements (Apple proximity pairing, 10 % steps). It is approximate and shown only for connected headphones taken out of the case.
- Settings are stored in `HKCU\Software\HeadsetSwitch`, autostart in `HKCU\...\CurrentVersion\Run`. The log is in `%LOCALAPPDATA%\HeadsetSwitch\log.txt`.

The headphones must be **paired once** in Settings → Bluetooth & devices. The app only connects them, it does not pair.

Limitation: headphones connected only over Bluetooth LE Audio (without classic A2DP/Hands-Free) are not supported yet.

## Installation

Requires the .NET 11 SDK (or newer). No admin rights are needed, everything is installed for the current user only.

```powershell
powershell -ExecutionPolicy Bypass -File scripts\install.ps1
```

The script:

1. checks the .NET SDK,
2. stops a running instance,
3. removes the old version named *AirPodOnOff* if installed (keeping the selected headphones),
4. builds the app into `%LOCALAPPDATA%\Programs\HeadsetSwitch`,
5. enables start at sign-in,
6. starts the app. It pins its icon next to the clock once, so it is not hidden under the **^** arrow.

Run the same command to **update** the app to the current sources.

Options: `-NoAutoStart` (no autostart), `-NoStart` (install only), `-InstallDir <path>`.

### Uninstall

```powershell
powershell -ExecutionPolicy Bypass -File scripts\uninstall.ps1
```

Removes the app, autostart, settings and log. With `-KeepSettings` the settings and log are kept.

### Manual build

```powershell
dotnet publish src/HeadsetSwitch -c Release -o "$env:LOCALAPPDATA\Programs\HeadsetSwitch"
```

From the command line (e.g. for a shortcut or a hotkey): `HeadsetSwitch.exe --connect` / `--disconnect`.

Diagnostics (lists audio endpoints, Bluetooth addresses, battery and detected headphones):

```powershell
& "$env:LOCALAPPDATA\Programs\HeadsetSwitch\HeadsetSwitch.exe" --diag | Out-String
```

## License

[MIT](LICENSE)
