# Podpora světlého a tmavého motivu podle systému, menu ve stylu Windows

- **ID:** 025
- **Vytvořeno:** 2026-12-01

## Popis

Aplikace se automaticky přizpůsobí motivu Windows (světlý / tmavý) a přepne se i za běhu, když uživatel motiv změní. Kontextové menu ikony má vypadat co nejvíc jako nativní menu Windows 11 (barvy, zaoblení, odsazení, písmo, zvýraznění položek). Součástí úkolu je vytvoření end-to-end testů UI.

## Akceptační kritéria

- [ ] Motiv se řídí nastavením Windows (`HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize`, `AppsUseLightTheme` / `SystemUsesLightTheme`), výchozí bez ruční volby.
- [ ] Změna motivu ve Windows se projeví bez restartu aplikace (např. `WM_SETTINGCHANGE` / `SystemEvents.UserPreferenceChanged`).
- [ ] Ikona v oznamovací oblasti odpovídá motivu hlavního panelu (`SystemUsesLightTheme`).
- [ ] Kontextové menu v tmavém i světlém motivu odpovídá vzhledu Windows 11: barvy pozadí, textu, zvýraznění a oddělovačů, zaoblené rohy a stín, odsazení a výška položek, Segoe UI, správné škálování při vysokém DPI. Zaškrtnuté položky (jazyk, autostart) a zakázané položky jsou čitelné.
- [ ] Notifikace a případná další okna (chybové hlášky) respektují motiv, pokud to Windows umožňuje.
- [ ] Logika výběru barev a čtení nastavení motivu je pokrytá unit testy (bez sahání na registry: hodnoty se předají).
- [ ] Nový projekt end-to-end testů (např. `tests/HeadsetSwitch.E2ETests`, UI Automation / FlaUI): spustí aplikaci, otevře kontextové menu, ověří položky menu, přepnutí jazyka a přepnutí motivu. Testy nesahají na skutečná sluchátka (testovací režim nebo podvržený zdroj zařízení) a dají se spustit lokálně.
- [ ] E2E testy jsou oddělené od běžných `dotnet test tests/HeadsetSwitch.Tests` a mají vlastní příkaz. V `CLAUDE.md` je popsané, jak a kdy je spouštět. V CI běží jen pokud to jde na runneru GitHub Actions.
- [ ] README.md a README.cz.md zmiňují podporu motivů.

## Poznámky

- Rozhodnout, zda vlastní `ToolStripRenderer` (WinForms `ContextMenuStrip`), nebo nativní Win32 menu (`TrackPopupMenuEx`) s tmavým režimem přes nedokumentované `uxtheme` ordinály (`SetPreferredAppMode`, `AllowDarkModeForWindow`, `FlushMenuThemes`). Nativní menu vypadá jako systémové, ale je interop navíc (`interop-reviewer`, aktualizovat skill `win-audio-interop` nebo založit poznámky).
- Pro E2E testy je potřeba testovací seam pro zdroj zařízení (aby testy nepotřebovaly Bluetooth); upravit pravidlo v `CLAUDE.md` „Testy nesahají na hardware…“ tak, aby se týkalo i E2E.
