# HeadsetSwitch

**English** | [Čeština](README.cz.md)

A small Windows tray app (next to the clock) that connects or disconnects paired Bluetooth headphones (AirPods, Logitech, Sony, Jabra, Bose…) with one click and shows their state in its icon.

| Icon | State |
|---|---|
| headphones + green dot | connected |
| grey headphones | disconnected |
| amber dot (bottom-right) | connecting / disconnecting |
| red dot | no paired Bluetooth headphones |
| orange dot top-right | update downloaded and ready |

## Usage

- **Left click**: connect / disconnect
- **Right click**: menu with state, battery, *Devices* (headphone selection), *Bluetooth settings…*, *Language*, *Start at sign-in*, *Check for updates* and *Exit*; when an update is ready, its first item is *Update to version X and restart*

When several headphones are paired, the last selected one is used, otherwise the one currently connected, otherwise the first in the list.

The menu and tray icon follow the Windows light / dark theme and switch when it changes. Message boxes (e.g. update errors) stay in the system style.

The *Language* submenu offers *Automatic* (the Windows language if the app supports it, otherwise English), English, Čeština, Slovenčina, Deutsch, Polski, Français, Español and Italiano.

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

Supported: Windows 10/11 on x64 and ARM64 (native builds, no emulation). Download the installer for your system from the [Releases page](https://github.com/pfoltynek/HeadsetSwitch/releases) and run it: `HeadsetSwitch-win-x64-Setup.exe` (x64) or `HeadsetSwitch-win-arm64-Setup.exe` (ARM64). To find your architecture, open Settings → System → About → System type. Each architecture is updated only from its own release files. It installs for the current user only into `%LOCALAPPDATA%\HeadsetSwitch`, needs no admin rights and no installed .NET. It adds a Start menu shortcut and enables start at sign-in. `Setup.exe` is not code-signed yet, so Windows SmartScreen may warn: click *More info* → *Run anyway*.

- **First run**: a notification asks you to choose the headphones in the tray menu *Devices*. If none are paired, click it to open the Windows Bluetooth settings.
- **Updates**: the app checks for a new version shortly after start and then daily, downloads it in the background and installs it when the app exits. A ready update shows as an orange dot on the icon and in the tooltip; *Update to version X and restart* installs it at once. You can also use *Check for updates* in the tray menu.
- **Uninstall**: Windows Settings → Apps → HeadsetSwitch. This also removes autostart and the app settings.
- **Upgrading from `install.ps1`**: running `Setup.exe` removes the old install in `%LOCALAPPDATA%\Programs\HeadsetSwitch` (stopping its running instance) and keeps your selected headphones and autostart choice.

## Command line and diagnostics

From the command line (e.g. for a shortcut or a hotkey): `HeadsetSwitch.exe --connect` / `--disconnect`.

Diagnostics (lists audio endpoints, Bluetooth addresses, battery and detected headphones):

```powershell
& "$env:LOCALAPPDATA\HeadsetSwitch\current\HeadsetSwitch.exe" --diag | Out-String
```

## Building from source

Requires the .NET 11 SDK. Self-contained single-file build for one platform:

```powershell
dotnet publish src/HeadsetSwitch -p:PublishProfile=win-x64    # or win-arm64
```

Installer and update packages (Velopack, output in `releases\<rid>`):

```powershell
scripts\pack.ps1 -Version 1.0.0 [-Rid win-x64|win-arm64]
```

For development you can still build and install straight from the sources (to `%LOCALAPPDATA%\Programs\HeadsetSwitch`, with autostart; options `-NoAutoStart`, `-NoStart`, `-InstallDir`), and remove it again:

```powershell
powershell -ExecutionPolicy Bypass -File scripts\install.ps1
powershell -ExecutionPolicy Bypass -File scripts\uninstall.ps1   # -KeepSettings keeps settings and log
```

Releases are built by GitHub Actions from a `v<version>` tag.

## License

[MIT](LICENSE). Licenses of the bundled third-party components are listed in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) and in the tray menu under **About HeadsetSwitch…**.
