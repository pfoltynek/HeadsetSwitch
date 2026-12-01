# Instalátor Velopack

- **ID:** 017
- **Vytvořeno:** 2026-12-01

## Popis

Instalátor `Setup.exe` postavený na Velopacku.

## Akceptační kritéria

- [ ] Instalace vždy do profilu uživatele (`%LOCALAPPDATA%`), bez admin práv, bez zápisů do `Program Files` / `HKLM`.
- [ ] Zástupce v nabídce Start, autostart po přihlášení.
- [ ] Čistá odinstalace (aplikace, autostart, volitelně nastavení a log).
- [ ] Přechod ze staré instalace přes `install.ps1` (převzetí nastavení, odstranění staré složky).
- [ ] Texty instalátoru, které ovlivníme, jsou EN / CS.

## Poznámky

Závisí na 016. Po instalaci se spustí průvodce (015).
