# Self-contained publikace bez instalace .NET

- **ID:** 016
- **Vytvořeno:** 2026-12-01

## Popis

Distribuce bez nutnosti instalovat .NET runtime.

## Akceptační kritéria

- [ ] `dotnet publish` self-contained pro `win-x64` (zvážit i `win-arm64`).
- [ ] Porovnat velikost: single-file, ReadyToRun, trimming. WinForms trimming oficiálně nepodporují, nasadit ho jen pokud funguje celá aplikace (COM interop, BLE).
- [ ] Aplikace běží na čistém Windows bez nainstalovaného .NET.
