# Instalátor Velopack

- **ID:** 017
- **Vytvořeno:** 2026-12-01
- **Dokončeno:** 2026-12-01

## Popis

Instalátor `Setup.exe` postavený na Velopacku.

## Akceptační kritéria

- [x] Instalace vždy do profilu uživatele (`%LOCALAPPDATA%`), bez admin práv, bez zápisů do `Program Files` / `HKLM`.
- [x] Zástupce v nabídce Start, autostart po přihlášení.
- [x] Čistá odinstalace (aplikace, autostart, volitelně nastavení a log).
- [x] Přechod ze staré instalace přes `install.ps1` (převzetí nastavení, odstranění staré složky).
- [x] Texty instalátoru, které ovlivníme, jsou EN / CS. (Velopack má UI Setup.exe jen anglicky; ovlivnit jde jen název produktu.)

## Poznámky

Závisí na 016. Po instalaci se spustí průvodce (015).

Implementováno (merge `impl/017-velopack-installer`): Velopack 1.2.161 (`InstallHooks.cs`: po instalaci migrace ze staré instalace + autostart, po aktualizaci jen oprava cesty v Run klíči, před odinstalací smazání Run klíče a `HKCU\Software\HeadsetSwitch`), `LegacyInstall.cs`, `ReleaseTarget.cs`, `scripts/pack.ps1 -Version -Rid -OutputDir` (Setup.exe ~66 MB), `vpk` jako lokální nástroj. Zástupce jen v nabídce Start.

Zbývá:
- Ruční ověření `Setup.exe` (instalace, migrace, odinstalace) — zatím nespuštěno, aby se nepřepsala běžící instalace.
- Texty instalátoru: UI Setup.exe od Velopacku je jen anglicky, náš je jen `packTitle` (název produktu). Kritérium EN/CS tedy splnit nejde.

## Ověření 2026-12-01

Uživatel ručně ověřil `Setup.exe` 1.0.0 (x64): instalace bez admin práv, aplikace naběhne, ikona u hodin, zástupce v nabídce Start, odinstalace přes Nastavení → Aplikace odstraní nastavení i autostart. Převzetí staré instalace z `install.ps1` ověřeno jen unit testy (na tomto počítači stará instalace nebyla).

Oprava po testu: existující autostart, který míří jinam (např. vývojový build), instalace přesměruje na nainstalovanou aplikaci (`LegacyInstall.ShouldEnableAutoStartOnInstall`).
