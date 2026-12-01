# Oranžová tečka na ikoně při dostupné aktualizaci

- **ID:** 026
- **Vytvořeno:** 2026-12-01
- **Dokončeno:** 2026-12-01

## Popis

Když je dostupná nová verze, ikona v oznamovací oblasti dostane oranžovou tečku a menu nabídne aktualizaci, podobně jako PowerToys. Tečka nesmí překrýt zobrazení stavu připojení sluchátek (případně baterie); vzhled navrhne agent `ui-designer`.

## Akceptační kritéria

- [x] Po stažení aktualizace se na ikoně objeví oranžová tečka, čitelná při 100–200 % DPI na světlém i tmavém panelu.
- [x] Tečka nepřekrývá indikaci připojení sluchátek ani jiný stav ikony (návrh `ui-designer`, náhled ověřen).
- [x] Menu má nahoře výraznou položku „Aktualizovat na verzi X a restartovat“ , která aktualizaci nainstaluje a aplikaci znovu spustí.
- [x] Bez kliknutí se aktualizace dál nainstaluje při ukončení aplikace; po aktualizaci tečka zmizí.
- [x] Tooltip ikony zmiňuje dostupnou aktualizaci.
- [x] Nové texty ve všech 8 jazycích.
- [x] Logika (kdy tečku zobrazit, text položky) pokrytá unit testy; E2E test ověří položku menu v testovacím režimu (podvržená dostupná aktualizace).

## Poznámky

Navazuje na 018 (automatické aktualizace) a 025 (motivy, E2E). Agent `ui-designer` vytvořen v tomto úkolu.
- Návrh `ui-designer`: tečka vpravo nahoře (6/7/9/11 px při 16/20/24/32), #F26410 na světlém / #FF7D28 na tmavém panelu, stavová tečka zůstává vpravo dole. Náhled: scratchpad `ui-026/sheet2.png`.
- Implementace: `TrayIcons.cs` (`UpdateBadge`, `TrayTooltip`), `Win11MenuRenderer.cs` (`UpdateMenuItem`), `TrayContext.cs`, `UpdateService.cs` (`PendingVersion`, `ApplyUpdatesAndRestart` s návratovou hodnotou, `RepoUrl` = skutečný repozitář), `TestMode` (`HEADSETSWITCH_TEST_UPDATE`). Review: 1 kolo + kontrola oprav, 2 minor opraveny.
- Zbývá: ověřit se skutečnou aktualizací z GitHub Releases (spolu s 018).

- Ověřeno uživatelem 2026-12-01 aktualizací nainstalované 1.0.0 na 1.1.0 (https://github.com/pfoltynek/HeadsetSwitch/releases/tag/v1.1.0): kontrola aktualizací, oranžová tečka a tooltip, položka „Aktualizovat na verzi 1.1.0 a restartovat“, restart do nové verze, ikona zůstala vidět, okno O aplikaci ve verzi 1.1.0.
