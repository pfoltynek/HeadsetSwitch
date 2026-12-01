# Dialog O aplikaci a licenční podmínky

- **ID:** 027
- **Vytvořeno:** 2026-12-01
- **Dokončeno:** 2026-12-01

## Popis

Aplikace nemá okno „O aplikaci“. Přidat ho do kontextového menu a zajistit, aby distribuce splňovala licenční podmínky všech komponent, které se s aplikací šíří (self-contained .NET runtime a WinForms, Velopack a jeho závislosti, případně další NuGet balíčky). Vydá se až v další verzi po 1.0.0.

## Akceptační kritéria

- [x] Položka „O aplikaci…“ v kontextovém menu otevře jedno okno (jedna instance) se jménem, verzí, autorem, licencí MIT, odkazem na GitHub repozitář a Releases.
- [x] Okno respektuje motiv Windows (světlý / tmavý), vysoké DPI, je lokalizované do všech 8 jazyků.
- [x] Soupis všech komponent šířených v `Setup.exe` / balíčku (z publish výstupu a `project.assets.json`, ne odhadem) s licencí, verzí a copyrightem; testovací závislosti (xUnit, FlaUI) se nešíří a do soupisu nepatří.
- [x] Texty licencí a upozornění, které licence vyžadují (MIT copyright + text, Apache-2.0 NOTICE, `THIRD-PARTY-NOTICES` .NET runtime), jsou součástí distribuce (soubor vedle exe nebo vložený resource) a v okně O aplikaci jdou zobrazit.
- [x] Upozornění, že projekt není spojený se společností Apple; AirPods je ochranná známka Apple Inc.
- [x] (`LICENSE` ponechán jako čistý MIT kvůli rozpoznání licence na GitHubu) README.md / README.cz.md odkazují na soupis licencí třetích stran.
- [x] Unit test: soupis licencí obsahuje každý runtime balíček z `project.assets.json` (aby nový balíček nešel bez licence); E2E test: okno O aplikaci se otevře a ukáže verzi.

## Poznámky

Vydat až ve verzi po 1.0.0 (posloužit může i jako první test automatické aktualizace 1.0.0 → nová verze).
- Implementace: `AboutForm.cs` (jedna instance, tmavé záhlaví přes DWM, motiv, DPI, 8 jazyků), `AppInfo.cs`, `ThirdPartyNotices.cs`; `THIRD-PARTY-NOTICES.md` (Velopack 1.2.161, nativní binárky Velopacku, .NET Runtime a Windows Forms 11.0.0), `THIRD-PARTY-NOTICES-VELOPACK.txt` (225 Rust crates z Velopack 1.2.161, cargo-about; MIT, Unicode-3.0, ISC, Apache-2.0, BSD-3-Clause, CDLA-Permissive-2.0, Zlib, bez copyleftu), `THIRD-PARTY-NOTICES-DOTNET.txt` (notices runtime 11.0.0); vše vložené do exe a zobrazitelné v okně. Postup pro přegenerování: `scripts/third-party-notices/README.md` (nutné při změně verze Velopacku).
- Review: 3 kola, opraveno 2× major (chybějící licence Rust crates ve Velopacku) a 6× minor.
- Zbývá: vizuální kontrola okna uživatelem (světlý / tmavý motiv).

- Ověřeno uživatelem 2026-12-01 aktualizací nainstalované 1.0.0 na 1.1.0 (https://github.com/pfoltynek/HeadsetSwitch/releases/tag/v1.1.0): kontrola aktualizací, oranžová tečka a tooltip, položka „Aktualizovat na verzi 1.1.0 a restartovat“, restart do nové verze, ikona zůstala vidět, okno O aplikaci ve verzi 1.1.0.
