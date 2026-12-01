# Jazyk v kontextovém menu místo okna Nastavení, 8 jazyků

- **ID:** 024
- **Vytvořeno:** 2026-12-01
- **Dokončeno:** 2026-12-01

## Popis

Kontextové menu ikony už umí výběr sluchátek, autostart i otevření Bluetooth nastavení, okno Nastavení (014) proto zrušit. Volba jazyka se přesune do podmenu „Jazyk“. Průvodce prvním spuštěním (015) místo okna ukáže notifikaci. Aplikace se lokalizuje do 8 jazyků.

## Akceptační kritéria

- [x] Okno Nastavení a položka „Nastavení…“ v menu jsou odstraněny.
- [x] Podmenu „Jazyk“: Automaticky + English, Čeština, Slovenčina, Deutsch, Polski, Français, Español, Italiano; aktuální volba je zaškrtnutá, změna se uloží do `HKCU\Software\HeadsetSwitch` a projeví hned.
- [x] Resources pro en (výchozí), cs, sk, de, pl, fr, es, it se stejnými klíči a zástupnými symboly (test).
- [x] Automatický jazyk: jazyk Windows, pokud je podporovaný, jinak angličtina (test).
- [x] První spuštění bez vybraných sluchátek: notifikace s návodem (vybrat v menu ikony); bez spárovaných sluchátek otevře klik na notifikaci Bluetooth nastavení Windows. Jen jednou.
- [x] README.md a README.cz.md aktualizované.

## Poznámky

Nahrazuje UI z 014 a 015. Překlady (kromě CS) nejsou zkontrolované rodilým mluvčím.

Implementováno: `SettingsForm.cs` smazán (smazání omylem spadlo už do commitu 023), podmenu Jazyk v `TrayContext.cs`, `Localization.SupportedLanguages`, `Strings.{cs,sk,de,pl,fr,es,it}.resx`, `FirstRun.Decide` (notifikace, jen po úspěšném načtení zařízení). Review: 1 major + 2 minor opraveno.
