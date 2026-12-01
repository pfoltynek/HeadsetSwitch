---
name: add-headset-support
description: Procedure for when HeadsetSwitch does not recognize particular headphones, or when adding a new brand or a new battery source (vendor BLE advertisement, another Bluetooth stack/driver). Use when the user reports "my headphones are not listed / do not connect / show no battery".
argument-hint: "<headphone name or problem description>"
---

Headphones / problem: `$ARGUMENTS`

Load the `win-audio-interop` skill first; it says where things are in the code.

## 1. Diagnosis (no code changes)

1. `/dev-run diag` lists endpoints and devices. For these headphones find out:
   - are they listed at all? (`[BT/HP]` = Bluetooth + headphones)
   - `formFactor`, `state`, `filter=` (which driver: `bthenum`, `bthhfenum`, `intcbttopo` or another), `address`
2. By symptom:
   | Symptom | Where to fix |
   |---|---|
   | `BT` missing | `AudioEndpointInfo.IsBluetooth`, a new driver substring in the filter id |
   | `HP` missing | FormFactor is not 3/5; extend `IsHeadphones` only with verified values |
   | two entries instead of one | `address` missing: the regex in `BluetoothNode` or the parent walk depth |
   | connect fails | the log (`log-analyst` subagent), HRESULT from `KsProperty` |
   | no battery | Windows does not get it (HFP), or a new source is needed (step 2) |
3. Summarize the findings for the user and propose the change. **Wait for approval before changing interop code.**

## 2. Implementation

Prefer `/implementation` with a spec built from the diagnosis. Guidelines:
- Keep changes in the existing files: detection in `BluetoothAudio.cs`, PnP in `BluetoothNode.cs`, P/Invoke and COM only in `Interop/`.
- Put new values (GUIDs, substrings, vendor ids) into named constants with a comment saying where they come from.
- Log every new path that can fail via `Log.Write` (HRESULT in hex and the filter id).
- Battery from another vendor's BLE advertisement: a new parser and watcher modeled on `AppleBattery.cs` / `AppleBatteryWatcher` (passive scanning, company id filter, RSSI threshold), wired in `TrayContext.cs` only for that vendor's devices.
- Existing behavior for AirPods and other headphones must not regress.

## 3. Verification

1. `build-check` subagent and tests.
2. If `Interop/` or native API calls changed, the `interop-reviewer` subagent.
3. `/dev-run diag`, `/dev-run connect`, `/dev-run disconnect` with the user's headphones. Only the user has them, so ask for confirmation.
4. Add the new values to `win-audio-interop`, run `docs-sync` for the READMEs and record the task in `todos/` (see `/todo`).
