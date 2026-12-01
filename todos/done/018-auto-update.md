# Automatické aktualizace z GitHub Releases

- **ID:** 018
- **Vytvořeno:** 2026-12-01
- **Dokončeno:** 2026-12-01

## Popis

Aplikace sama kontroluje a instaluje nové verze přes Velopack z GitHub Releases.

## Akceptační kritéria

- [x] Kontrola na pozadí po startu a pak periodicky (např. jednou denně), bez blokování UI.
- [x] Stažení na pozadí, instalace při ukončení / restartu aplikace, uživatel o tom dostane notifikaci.
- [x] Položka „Zkontrolovat aktualizace“ v kontextovém menu.
- [x] Bez sítě nebo při chybě se nic nerozbije, chyba se jen zaloguje.

## Poznámky

Závisí na 017 a 020.

Implementováno (merge `impl/018-auto-update`): `UpdateService.cs` (Velopack `UpdateManager` + `GithubSource`, kanál = RID), `UpdateSupport.cs` (`UpdateSchedule`, `UpdateGuard`, `UpdateMessages`), kontrola 1 min po startu a pak po 24 h (`LastUpdateCheck` v HKCU), položka menu, balóny EN/CS. Aktualizace se nainstaluje při ukončení aplikace (bez restartu).

Zbývá:
- Doplnit skutečnou adresu repozitáře do konstanty `RepoUrl` v `UpdateService.cs` (teď `OWNER`).
- Ověřit proti skutečnému release na GitHubu (závisí na 020).

- Ověřeno uživatelem 2026-12-01 aktualizací nainstalované 1.0.0 na 1.1.0 (https://github.com/pfoltynek/HeadsetSwitch/releases/tag/v1.1.0): kontrola aktualizací, oranžová tečka a tooltip, položka „Aktualizovat na verzi 1.1.0 a restartovat“, restart do nové verze, ikona zůstala vidět, okno O aplikaci ve verzi 1.1.0.
