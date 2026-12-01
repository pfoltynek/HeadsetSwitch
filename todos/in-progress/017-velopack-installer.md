# Instalátor Velopack

- **ID:** 017
- **Vytvořeno:** 2026-12-01

## Popis

Instalátor `Setup.exe` postavený na Velopacku.

## Akceptační kritéria

- [x] Instalace vždy do profilu uživatele (`%LOCALAPPDATA%`), bez admin práv, bez zápisů do `Program Files` / `HKLM`.
- [x] Zástupce v nabídce Start, autostart po přihlášení.
- [x] Čistá odinstalace (aplikace, autostart, volitelně nastavení a log).
- [x] Přechod ze staré instalace přes `install.ps1` (převzetí nastavení, odstranění staré složky).
- [ ] Texty instalátoru, které ovlivníme, jsou EN / CS.

## Poznámky

Závisí na 016. Po instalaci se spustí průvodce (015).

Implementováno (merge `impl/017-velopack-installer`): Velopack 1.2.161 (`InstallHooks.cs`: po instalaci migrace ze staré instalace + autostart, po aktualizaci jen oprava cesty v Run klíči, před odinstalací smazání Run klíče a `HKCU\Software\HeadsetSwitch`), `LegacyInstall.cs`, `ReleaseTarget.cs`, `scripts/pack.ps1 -Version -Rid -OutputDir` (Setup.exe ~66 MB), `vpk` jako lokální nástroj. Zástupce jen v nabídce Start.

Zbývá:
- Ruční ověření `Setup.exe` (instalace, migrace, odinstalace) — zatím nespuštěno, aby se nepřepsala běžící instalace.
- Texty instalátoru: UI Setup.exe od Velopacku je jen anglicky, náš je jen `packTitle` (název produktu). Kritérium EN/CS tedy splnit nejde.
