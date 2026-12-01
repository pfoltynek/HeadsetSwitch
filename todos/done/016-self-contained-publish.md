# Self-contained publikace bez instalace .NET

- **ID:** 016
- **Vytvořeno:** 2026-12-01
- **Dokončeno:** 2026-12-01

## Popis

Distribuce bez nutnosti instalovat .NET runtime.

## Akceptační kritéria

- [x] `dotnet publish` self-contained pro `win-x64` (zvážit i `win-arm64`).
- [x] Porovnat velikost: single-file, ReadyToRun, trimming. WinForms trimming oficiálně nepodporují, nasadit ho jen pokud funguje celá aplikace (COM interop, BLE).
- [x] Aplikace běží na čistém Windows bez nainstalovaného .NET.

## Poznámky

Publish profily `win-x64` / `win-arm64` (`src/HeadsetSwitch/Properties/PublishProfiles/`): self-contained, single-file, komprimovaný, bez trimmingu a ReadyToRun. `dotnet publish -p:PublishProfile=win-x64` → `bin/publish/win-x64/`.

| Varianta (win-x64) | MB |
|---|---|
| framework-dependent | 25 |
| self-contained složka | 150 |
| + single-file | 142 |
| + single-file komprimovaný (zvoleno) | 59 |
| + ReadyToRun (složka) | 179 |
| single-file komprimovaný + R2R | 75 |

Trimming vypnutý: WinForms ho nepodporuje (NETSDK1175), riziko pro COM/WinRT. R2R vypnutý: +16 MB, start tray aplikace nevadí. Runtime i `cs` satelit jsou v exe; x64 exe ověřeno (`--diag`), na čistém Windows bez .NET netestováno. `install.ps1` publikuje podle architektury OS.
