---
name: dev-run
description: Stops the running HeadsetSwitch, builds the Debug version, starts it and shows the tail of the log. Use to try a change in the running app; argument `diag` lists devices, `restore` switches back to the installed version.
argument-hint: "[diag | connect | disconnect | restore]"
allowed-tools: PowerShell, Bash
---

Argument: `$ARGUMENTS` (empty = start the tray app).

Paths (from the repository root):
- project: `src/HeadsetSwitch/HeadsetSwitch.csproj`
- Debug exe: `src/HeadsetSwitch/bin/Debug/net11.0-windows10.0.19041.0/HeadsetSwitch.exe`
- installed version: `$env:LOCALAPPDATA\HeadsetSwitch\current\HeadsetSwitch.exe` (Velopack install); if missing, the legacy `$env:LOCALAPPDATA\Programs\HeadsetSwitch\HeadsetSwitch.exe` (`scripts/install.ps1`)
- log: `$env:LOCALAPPDATA\HeadsetSwitch\log.txt`

The app holds the mutex `Local\HeadsetSwitch.SingleInstance`, so a second instance exits silently. Before starting the Debug version always stop the running instance (including the installed one) and tell the user in one sentence.

## Steps (PowerShell)

1. `restore`: `Get-Process HeadsetSwitch -EA SilentlyContinue | Stop-Process -Force`, start the installed version (`Start-Process`, path as above) and stop here.
2. Otherwise stop the running instance:
   `Get-Process HeadsetSwitch -EA SilentlyContinue | Stop-Process -Force; Get-Process HeadsetSwitch -EA SilentlyContinue | Wait-Process -Timeout 10`
3. Build:
   `dotnet build src/HeadsetSwitch/HeadsetSwitch.csproj -c Debug -nologo -v q -clp:NoSummary 2>&1 | Select-String 'error|warning'`
   On errors, list them and stop. Do not start anything.
4. Depending on the argument:
   - empty: remember the log line count, `Start-Process <Debug exe>`, wait 3 s and print only the new log lines.
   - `diag` / `connect` / `disconnect`: it is a WinExe, so stdout works only when redirected:
     `& <Debug exe> --<argument> | Out-String`, print the output and `$LASTEXITCODE` (0 = OK, 1 = failed / timeout, 2 = no device).
     For `connect`/`disconnect` also print the new log lines.
5. Reply: max 10 lines. Build result, what is running (Debug or installed), new log lines or diagnostic output. Remind the user of `/dev-run restore` to go back to the installed version.
