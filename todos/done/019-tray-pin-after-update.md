# Připnutí ikony po instalaci a aktualizaci

- **ID:** 019
- **Vytvořeno:** 2026-12-01
- **Dokončeno:** 2026-12-01

## Popis

Ikona se připne do oznamovací oblasti jednou i po instalaci a aktualizaci přes Velopack (jiná cesta k exe). Ruční schování uživatelem se dál respektuje.

## Akceptační kritéria

- [x] Po instalaci přes Velopack je ikona vidět vedle hodin. (ověřeno uživatelem 2026-12-01)
- [x] Po aktualizaci zůstane ikona vidět (nebo schovaná, pokud ji uživatel schoval).

## Poznámky

Implementováno (merge `impl/019-tray-pin`): `TrayPromotion.cs` (`Decide`, `NormalizePath` s KNOWNFOLDERID prefixem). Když náš záznam v `NotifyIconSettings` nemá `IsPromoted`, převezme se hodnota ze staršího záznamu HeadsetSwitch v instalační složce (Velopack, pak stará `Programs\HeadsetSwitch`), jinak se připne (1). Vývojové buildy jinde se ignorují. Globální příznak „připnuto jednou“ zrušen.

Zbývá: ruční ověření po skutečné instalaci a aktualizaci přes Velopack.

- Ověřeno uživatelem 2026-12-01 aktualizací nainstalované 1.0.0 na 1.1.0 (https://github.com/pfoltynek/HeadsetSwitch/releases/tag/v1.1.0): kontrola aktualizací, oranžová tečka a tooltip, položka „Aktualizovat na verzi 1.1.0 a restartovat“, restart do nové verze, ikona zůstala vidět, okno O aplikaci ve verzi 1.1.0.
