# Dokumentace nového způsobu instalace a vydávání

- **ID:** 022
- **Vytvořeno:** 2026-12-01
- **Dokončeno:** 2026-12-01

## Popis

Po přechodu na Velopack aktualizovat README (EN i CS), skill `/release` a `CLAUDE.md`.

## Akceptační kritéria

- [x] README popisuje instalaci přes `Setup.exe` a automatické aktualizace.
- [x] `/release` vydává přes tag a GitHub Actions místo `install.ps1`.

## Poznámky

README.md / README.cz.md (nové sekce Settings, Command line and diagnostics, Building from source, poznámka ke SmartScreen), skill `/release` (tag `v*` + GitHub Actions, push jen na pokyn), `/dev-run` (cesta k Velopack instalaci), `docs-sync`, `CLAUDE.md`. Adresa repozitáře v README zatím obecně.
