# TODO

Požadavky na projekt seřazené podle stavu. Formát a pravidla viz `CLAUDE.md`.

## Done

- [x] Tray aplikace pro připojení / odpojení AirPods
- [x] Přepínače příkazové řádky `--connect` / `--disconnect`
- [x] README: postup instalace / aktualizace a přepínače CLI
- [x] Skripty `install.ps1` / `uninstall.ps1`; aplikace si sama připíná ikonu v oznamovací oblasti
- [x] Přejmenování na HeadsetSwitch a podpora libovolných Bluetooth sluchátek (nejen AirPods)
- [x] Evidence požadavků v `TODO.md` a pravidlo pro Claude v `CLAUDE.md`
- [x] Subagenti pro projekt (`build-check`, `interop-reviewer`, `log-analyst`, `docs-sync`)
- [x] Projektové skilly (`dev-run`, `win-audio-interop`, `todo`, `release`, `add-headset-support`)
- [x] Testovací projekt `tests/HeadsetSwitch.Tests` (xUnit) a příkaz `/implementation` (testy → implementace → review smyčka)
- [x] Licence MIT (`LICENSE`, metadata v `.csproj`, odkaz v README)
- [x] Skilly a agenti v angličtině, README anglicky (`README.md`) a česky (`README.cz.md`)

## In progress

## Backlog

- [ ] Lokalizace aplikace EN (výchozí) / CS: texty menu, oken a notifikací do resources (`.resx`), jazyk podle Windows s možností přepnout v Nastavení.
- [ ] Okno Nastavení (z kontextového menu ikony): výběr sluchátek, na která se kliknutím na ikonu připojuje (při více spárovaných), a volba spouštění po přihlášení.
- [ ] Průvodce prvním spuštěním: po instalaci otevře Nastavení s výběrem sluchátek, pokud ještě nejsou vybraná.
- [ ] Self-contained publikace (bez instalace .NET), single-file, porovnat velikost s trimmingem a ReadyToRun.
- [ ] Instalátor Velopack: `Setup.exe` vždy do profilu uživatele (`%LOCALAPPDATA%`) bez admin práv, lokalizovaný EN/CS, zástupce, autostart, čistá odinstalace, přechod ze starého `install.ps1`.
- [ ] Automatické aktualizace přes Velopack z GitHub Releases: kontrola na pozadí, instalace při ukončení / restartu, položka „Zkontrolovat aktualizace“ v menu.
- [ ] Připnutí ikony v oznamovací oblasti jednou i po instalaci a aktualizaci přes Velopack (nová cesta k exe), ruční schování dál respektovat.
- [ ] Veřejný GitHub repozitář a workflow GitHub Actions: build, testy a vydání Velopack balíčku do Releases při pushnutí tagu `v*`.
- [ ] Rozhodnout podepisování kódu (bez podpisu hlásí SmartScreen u `Setup.exe` varování).
- [ ] Aktualizovat README (EN i CS), `/release` skill a `CLAUDE.md` na nový způsob instalace a vydávání.
