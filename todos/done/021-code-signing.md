# Rozhodnout podepisování kódu

- **ID:** 021
- **Vytvořeno:** 2026-12-01
- **Dokončeno:** 2026-12-01

## Popis

Bez podpisu hlásí SmartScreen u `Setup.exe` varování. Rozhodnout, jestli a čím podepisovat (např. Azure Trusted Signing, certifikát OV).

## Akceptační kritéria

- [x] Rozhodnutí zapsané v tomto souboru, případně napojené na workflow vydání.

## Rozhodnutí (2026-12-01)

**Zatím nepodepisovat.** `Setup.exe` zůstává nepodepsaný; varování SmartScreen („Další informace → Přesto spustit“) je popsané v README.

Zvážené možnosti:
- **Azure Artifact Signing** (dříve Trusted Signing, ~9,99 USD/měsíc): pro jednotlivce jen v USA a Kanadě, pro jednotlivce v ČR nedostupné.
- **SignPath Foundation**: zdarma pro open source (MIT, veřejný repozitář, automatický build v GitHub Actions splňujeme), ale vydavatelem je „SignPath Foundation“, nutná přihláška a schválení, povinná zmínka v releasech.
- **Vlastní OV certifikát** (např. Certum Open Source pro jednotlivce, nebo OV v cloudovém HSM): placený ročně; OV ani EV dnes neodstraní varování SmartScreen okamžitě, reputace se buduje postupně.

Velopack podepisuje přes `vpk pack --signParams` / `--signTemplate` (podepíše i své `Update.exe` a Setup), takže pozdější napojení je jen úprava `scripts/pack.ps1` a `release.yml`.
