# Lokalizace aplikace EN / CS

- **ID:** 013
- **Vytvořeno:** 2026-12-01
- **Dokončeno:** 2026-12-01

## Popis

Všechny texty viditelné uživateli (menu, tooltipy, okna, notifikace, chyby) přesunout do resources v angličtině (výchozí) a češtině.

## Akceptační kritéria

- [x] Texty jsou v `Strings.resx` (EN) a `Strings.cs.resx` (CS), v kódu nezůstal žádný natvrdo.
- [x] Jazyk se řídí jazykem Windows (čeština → CS, jinak EN).
- [x] Jazyk jde přepnout v Nastavení (Automaticky / English / Čeština) a uloží se do `HKCU\Software\HeadsetSwitch`.
- [x] Test, že oba resources mají stejné klíče.

## Poznámky

Předpoklad pro Nastavení, průvodce a instalátor.

Implementováno: `Strings.resx`/`Strings.cs.resx`, `Strings.cs`, `Localization.cs` (`ResolveCulture`, `Apply`, událost `Changed`), `AppSettings.Language`. Volba v okně Nastavení je součástí 014 (API `Localization.Apply`). Výpis `--diag` záměrně nelokalizován (technický). Branch `impl/013-localization`.
