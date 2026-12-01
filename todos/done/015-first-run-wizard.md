# Průvodce prvním spuštěním

- **ID:** 015
- **Vytvořeno:** 2026-12-01
- **Dokončeno:** 2026-12-01

## Popis

Po instalaci se, pokud ještě nejsou vybraná sluchátka, otevře Nastavení s výběrem sluchátek. Nahrazuje stránku instalátoru, kterou Velopack nemá.

## Akceptační kritéria

- [x] Při prvním spuštění bez uloženého výběru se otevře Nastavení s výběrem sluchátek.
- [x] Když nejsou spárovaná žádná sluchátka, okno nabídne otevřít Nastavení Bluetooth ve Windows.
- [x] Při dalších spuštěních se průvodce neotevírá.

## Poznámky

`FirstRun.cs` (`ShouldShow`), `AppSettings.FirstRunDone` (nastaví se při zavření okna OK i Cancel), výzva bez sluchátek + tlačítko `ms-settings:bluetooth` v `SettingsForm`. Okno se při prvním spuštění vynutí do popředí. Bez tlačítka Obnovit (po spárování je potřeba okno otevřít znovu). Ručně v běžící aplikaci neověřeno.
