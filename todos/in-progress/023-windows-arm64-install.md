# Podpora instalace na Windows ARM64

- **ID:** 023
- **Vytvořeno:** 2026-12-01

## Popis

Aplikace se má dát nainstalovat a spustit nativně na Windows ARM64 (např. Snapdragon notebooky), ne jen přes emulaci x64. Publish profil `win-arm64` už existuje (016) a `install.ps1` vybírá RID podle architektury OS, chybí ale instalátor, vydávání a ověření na reálném zařízení.

## Akceptační kritéria

- [x] Velopack instalátor (017) se sestavuje i pro `win-arm64` (samostatný kanál/balíček, aby aktualizace nemíchaly architektury).
- [x] GitHub Actions (020) sestaví a nahraje do Releases balíčky pro `win-x64` i `win-arm64`.
- [x] Na ARM64 Windows se instaluje nativní `win-arm64` build (ne x64 v emulaci); `install.ps1` i Setup.exe.
- [ ] Ověřeno na reálném ARM64 zařízení: tray, připojení / odpojení sluchátek (KS, CfgMgr32), baterie přes BLE, `--diag`.
- [x] README.md a README.cz.md uvádějí podporované architektury a který soubor stáhnout.

## Poznámky

Závisí na 016 (hotovo), 017 a 020. Interop (COM, P/Invoke) je architekturně nezávislý, ale na ARM64 ho nikdy nikdo nespustil — případné problémy předat `interop-reviewer`.

Stav 2026-12-01: `pack.ps1 -Rid win-arm64` ověřen lokálně (Setup.exe 62 MB, exe je nativní ARM64, PE 0xAA64, kanál `win-arm64`). Kanál aktualizací se řídí `ProcessArchitecture`; x64 build v emulaci na ARM64 se jen zaloguje. `ci.yml` nově publikuje i win-arm64. `release.yml` už balil obě architektury. Interop review bez nálezů (obě platformy 64bit, stejné layouty). README uvádí architektury a názvy Setup souborů.

Zbývá: ověření na reálném ARM64 zařízení. Workflowy zatím na GitHubu neběžely.
