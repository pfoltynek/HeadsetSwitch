# Dialog O aplikaci a licenční podmínky

- **ID:** 027
- **Vytvořeno:** 2026-12-01

## Popis

Aplikace nemá okno „O aplikaci“. Přidat ho do kontextového menu a zajistit, aby distribuce splňovala licenční podmínky všech komponent, které se s aplikací šíří (self-contained .NET runtime a WinForms, Velopack a jeho závislosti, případně další NuGet balíčky). Vydá se až v další verzi po 1.0.0.

## Akceptační kritéria

- [ ] Položka „O aplikaci…“ v kontextovém menu otevře jedno okno (jedna instance) se jménem, verzí, autorem, licencí MIT, odkazem na GitHub repozitář a Releases.
- [ ] Okno respektuje motiv Windows (světlý / tmavý), vysoké DPI, je lokalizované do všech 8 jazyků.
- [ ] Soupis všech komponent šířených v `Setup.exe` / balíčku (z publish výstupu a `project.assets.json`, ne odhadem) s licencí, verzí a copyrightem; testovací závislosti (xUnit, FlaUI) se nešíří a do soupisu nepatří.
- [ ] Texty licencí a upozornění, které licence vyžadují (MIT copyright + text, Apache-2.0 NOTICE, `THIRD-PARTY-NOTICES` .NET runtime), jsou součástí distribuce (soubor vedle exe nebo vložený resource) a v okně O aplikaci jdou zobrazit.
- [ ] Upozornění, že projekt není spojený se společností Apple; AirPods je ochranná známka Apple Inc.
- [ ] `LICENSE` a README.md / README.cz.md odkazují na soupis licencí třetích stran.
- [ ] Unit test: soupis licencí obsahuje každý runtime balíček z `project.assets.json` (aby nový balíček nešel bez licence); E2E test: okno O aplikaci se otevře a ukáže verzi.

## Poznámky

Vydat až ve verzi po 1.0.0 (posloužit může i jako první test automatické aktualizace 1.0.0 → nová verze).
