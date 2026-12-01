# Lokalizace aplikace EN / CS

- **ID:** 013
- **Vytvořeno:** 2026-12-01

## Popis

Všechny texty viditelné uživateli (menu, tooltipy, okna, notifikace, chyby) přesunout do resources v angličtině (výchozí) a češtině.

## Akceptační kritéria

- [ ] Texty jsou v `Strings.resx` (EN) a `Strings.cs.resx` (CS), v kódu nezůstal žádný natvrdo.
- [ ] Jazyk se řídí jazykem Windows (čeština → CS, jinak EN).
- [ ] Jazyk jde přepnout v Nastavení (Automaticky / English / Čeština) a uloží se do `HKCU\Software\HeadsetSwitch`.
- [ ] Test, že oba resources mají stejné klíče.

## Poznámky

Předpoklad pro Nastavení, průvodce a instalátor.
