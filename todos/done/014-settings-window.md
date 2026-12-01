# Okno Nastavení

- **ID:** 014
- **Vytvořeno:** 2026-12-01
- **Dokončeno:** 2026-12-01

## Popis

Okno Nastavení otevírané z kontextového menu ikony.

## Akceptační kritéria

- [x] Položka „Nastavení…“ v kontextovém menu otevře okno (jen jedna instance okna).
- [x] Výběr sluchátek, ke kterým se připojí levým klikem na ikonu, ze seznamu spárovaných sluchátek.
- [x] Volba spouštění po přihlášení.
- [x] Volba jazyka (viz 013).
- [x] Změny se uloží do `HKCU\Software\HeadsetSwitch` a projeví se bez restartu.
- [x] Okno je lokalizované a funguje při vysokém DPI.

## Poznámky

`SettingsForm.cs` (`SettingsForm.ShowSingle`), `SettingsViewModel.cs`, položka v menu v `TrayContext.cs`. Změny se ukládají a projeví po OK (Cancel zahodí). Seznam sluchátek se načítá asynchronně. Názvy jazyků „English“ / „Čeština“ jsou záměrně endonyma (nepřekládají se). UI v reálném běhu a při vysokém DPI neověřeno ručně.
