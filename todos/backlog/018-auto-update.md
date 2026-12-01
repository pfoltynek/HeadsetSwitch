# Automatické aktualizace z GitHub Releases

- **ID:** 018
- **Vytvořeno:** 2026-12-01

## Popis

Aplikace sama kontroluje a instaluje nové verze přes Velopack z GitHub Releases.

## Akceptační kritéria

- [ ] Kontrola na pozadí po startu a pak periodicky (např. jednou denně), bez blokování UI.
- [ ] Stažení na pozadí, instalace při ukončení / restartu aplikace, uživatel o tom dostane notifikaci.
- [ ] Položka „Zkontrolovat aktualizace“ v kontextovém menu.
- [ ] Bez sítě nebo při chybě se nic nerozbije, chyba se jen zaloguje.

## Poznámky

Závisí na 017 a 020.
