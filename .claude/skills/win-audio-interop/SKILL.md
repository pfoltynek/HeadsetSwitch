---
name: win-audio-interop
description: Reference for the native APIs HeadsetSwitch uses (Core Audio IMMDevice/IDeviceTopology, IKsControl with KSPROPERTY_ONESHOT_RECONNECT/DISCONNECT, CfgMgr32 and the Bluetooth PnP tree, battery DEVPKEY, Apple BLE proximity pairing). Load before editing BluetoothAudio.cs, BluetoothNode.cs, AppleBattery.cs, AudioDeviceWatcher.cs or Interop/, and before searching docs for these APIs.
---

The code is the source of truth. This file holds the values and relationships that would otherwise have to be looked up again. When you change the code, update this file too.

## Connect chain (BluetoothAudio.cs)

`IMMDeviceEnumerator.EnumAudioEndpoints(All, mask 0xF)` → for each endpoint
`IMMDevice.Activate(IDeviceTopology)` → `GetConnector(0)` → `GetConnectedTo` → `(IPart).GetTopologyObject` → `GetDeviceId` = **filter id** (the KS filter of a Bluetooth profile).
Connect: `enumerator.GetDevice(filterId)` → `Activate(IKsControl, CLSCTX_ALL 0x17)` → `KsProperty` with the header:

| | value |
|---|---|
| Set `KSPROPSETID_BtAudio` | `7FA06C40-B8F6-4C7E-8556-E8C33A12E54D` |
| Id | `0` = ONESHOT_RECONNECT, `1` = ONESHOT_DISCONNECT |
| Flags | `KSPROPERTY_TYPE_GET` (0x1), data `NULL`, length 0 |

It is sent to **every** profile of the device (A2DP and HFP). Success = HRESULT ≥ 0. No admin rights needed.

## Property keys

| Key | GUID, pid | Type |
|---|---|---|
| PKEY_Device_FriendlyName | `A45C254E-DF1C-4EFD-8020-67D146A850E0`, 14 | VT_LPWSTR (31) |
| PKEY_DeviceInterface_FriendlyName | `026E516E-B814-414B-83CD-856D6FEF4822`, 2 | VT_LPWSTR |
| PKEY_AudioEndpoint_FormFactor | `1DA5D803-D492-4EDD-8C23-E0C0FFEE7F0E`, 0 | VT_UI4 (19) |
| DEVPKEY_Bluetooth_Battery | `104EA319-6EE2-4701-BD47-8DDBF425BBE5`, 2 | DEVPROP_TYPE_BYTE (3), 0–100 |

FormFactor: 1 Speakers, 3 Headphones, 5 Headset, 6 Handset. The app takes 3 and 5.
Endpoint state: 1 = ACTIVE (connected). Disconnected headphones have the endpoint in UNPLUGGED/NOTPRESENT.

## Filter id and the PnP tree (BluetoothNode.cs)

- Bluetooth is recognized by a substring of the filter id: `bthenum` (A2DP), `bthhfenum` (HFP), `intcbttopo` (Intel audio offload).
- Format: `{2}.\\?\bthenum#{guid}_vid&0001004c_pid&2027#8&…&f8d3f071133d_c00000000#{iface guid}\src`
  → instance id = the part between `\\?\` and the last `#{`, with `#` replaced by `\`.
- Address: `&([0-9A-F]{12})_C[0-9A-F]+$` in the instance id. For HFP it is only in the parent (`BTHHFENUM\BTHHFPAUDIO\…` → the parent is the Hands-Free AG service node), so the walk goes up to 2 levels (`CM_Get_Parent`).
- Vendor: `_VID&ssssvvvv`, where source `0001` = Bluetooth SIG company id (Apple `004C`), `0002` = USB vendor id (Apple `05AC`).
- `CM_Locate_DevNodeW` with `CM_LOCATE_DEVNODE_PHANTOM` (0x1), because a disconnected device may not be "present".
- The battery from `DEVPKEY_Bluetooth_Battery` is on the HFP node and valid only while connected. It is the same value as in Settings.
- Profiles of one device are grouped by address, or, if it is unknown, by the name without the ` Hands-Free…` / ` Stereo` suffix.

## Apple BLE proximity pairing (AppleBattery.cs)

`BluetoothLEAdvertisementWatcher` (Passive), manufacturer data filter on company id `0x004C`, minimum RSSI −75 dBm.
Data without the company id: length 27, `d[0]=0x07` (type), `d[1]=0x19` (length).
- `flipped = (d[5] & 0x20) == 0`; `d[6]` high/low nibble = left/right (swapped by `flipped`)
- `d[7] & 0x0F` = case, `d[7] >> 4` = charging bits (0b001/0b010 the pods by `flipped`, 0b100 the case)
- nibble 0–10 → ×10 %, 15 = unknown
- with several AirPods nearby the strongest signal wins (15 s window, 10 dB hysteresis)

## DWM window styling (Interop/Dwm.cs, tray menu)

`DwmSetWindowAttribute(HWND, DWORD attr, ref int value, sizeof(int))` from `dwmapi.dll`, returns HRESULT; needs a created handle (apply on `HandleCreated` and again on `Opened`).
- `DWMWA_USE_IMMERSIVE_DARK_MODE` = 20 (19 on Windows 10 1809–1903, not supported by the app: minimum 10.0.19041).
- `DWMWA_WINDOW_CORNER_PREFERENCE` = 33: `DWMWCP_DEFAULT`=0, `DONOTROUND`=1, `ROUND`=2, `ROUNDSMALL`=3. Windows 11 only; Windows 10 returns `E_INVALIDARG`, ignore it.
- Theme source: `HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize` `AppsUseLightTheme` (apps/menu), `SystemUsesLightTheme` (taskbar/tray icon); DWORD 0 = dark.

## Pitfalls

- COM interfaces in `Interop/CoreAudio.cs` must declare **all methods in vtable order**, even the unused ones. A missing method shifts calls onto another method and the result is a crash or a meaningless HRESULT.
- `[PreserveSig]` everywhere and check `hr < 0`. The exception is `IMMNotificationClient`: its callbacks arrive on an **MTA thread**, so reach the UI via `Control.Invoke`/`SynchronizationContext`.
- `PropVariantClear` after every `GetValue`.
- `Main` is `[STAThread]`. Use Core Audio objects on the thread that created them.
- The app is a WinExe, so `--diag`/`--connect` print to stdout only when redirected (`| Out-String`).
- The KS reconnect only "asks". The actual state change arrives asynchronously (watch the endpoint state; the CLI waits up to 15 s).
- Bluetooth speakers have FormFactor Speakers and are intentionally hidden, except when there are no headphones at all.
