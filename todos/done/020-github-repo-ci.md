# GitHub repozitář a vydávání přes GitHub Actions

- **ID:** 020
- **Vytvořeno:** 2026-12-01
- **Dokončeno:** 2026-12-01

## Popis

Veřejný GitHub repozitář a workflow pro build, testy a vydání.

## Akceptační kritéria

- [x] Veřejný repozitář (účet a název určí uživatel, push jen na jeho pokyn).
- [x] Workflow: build a testy na každý push a PR.
- [x] Workflow: při pushnutí tagu `v*` sestaví Velopack balíček a nahraje ho do GitHub Releases.

## Poznámky

`.github/workflows/ci.yml` (push + PR: build Release, testy, concurrency, timeout) a `release.yml` (tag `v*`: testy, pro win-x64 a win-arm64 `vpk download github` → `scripts/pack.ps1` → `vpk upload github --merge` do jednoho release). Workflowy zatím nikdy neběžely. Zbývá: vytvořit veřejný repozitář (účet a název určí uživatel) a push.
- 2026-12-01: vytvořen veřejný repozitář https://github.com/pfoltynek/HeadsetSwitch, pushnuty větve `main` a `headset-switch`. Autor 42 nepushnutých commitů přepsán na `12541813+pfoltynek@users.noreply.github.com` (GitHub blokoval push kvůli soukromí e-mailu); tentýž e-mail nastaven v lokálním `user.email` repozitáře. První běh CI (build + e2e) zelený.
- Zbývá: první vydání přes tag `v*` ověří `release.yml`.
- 2026-12-01: první vydání v1.0.0 (https://github.com/pfoltynek/HeadsetSwitch/releases/tag/v1.0.0) — `release.yml` sestavil a nahrál x64 i ARM64 (Setup.exe, nupkg, Portable.zip). Dva neúspěšné běhy: proměnná prostředí `VERSION=v1.0.0` se v MSBuild propsala jako verze projektu a rozbila NuGet restore; přejmenováno na `RELEASE_TAG` (PR #3, #4). Tag v1.0.0 se během oprav dvakrát přesunul, než release vznikl.
