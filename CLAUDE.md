# CLAUDE.md

## Jazyky

- Skilly (`.claude/skills/`) a agenti (`.claude/agents/`) se píšou **anglicky**.
- `README.md` je anglicky, `README.cz.md` česky. Obsah a pořadí sekcí obou souborů se drží stejné a mění se vždy oba najednou (agent `docs-sync`).
- Aplikace je lokalizovaná do **osmi jazyků**: angličtiny (výchozí), češtiny, slovenštiny, němčiny, polštiny, francouzštiny, španělštiny a italštiny. Každý text viditelný uživateli (menu, okna, tooltipy, notifikace, chyby, instalátor) patří do resources v obou jazycích, nikdy ne natvrdo v kódu.
- Úkoly v `todos/` a komunikace s uživatelem jsou česky.

## Instalace

- Aplikace se vždy instaluje do profilu uživatele (`%LOCALAPPDATA%`), bez admin práv a bez zápisů do `Program Files` nebo `HKLM`.
- Koncoví uživatelé používají `Setup.exe` (Velopack, `scripts/pack.ps1`) z GitHub Releases; vydání sestavuje GitHub Actions (`release.yml`) po pushi tagu `v<verze>`. `scripts/install.ps1` zůstává jen jako vývojářská instalace ze zdrojů.

## Evidence požadavků (`todos/`)

Každý požadavek uživatele na projekt (funkce, oprava, úprava) je jeden soubor `todos/<stav>/<ID>-<slug>.md`. Stav určuje adresář:

| Adresář | Stav |
|---|---|
| `todos/backlog/` | zadáno, zatím se na tom nepracuje |
| `todos/in-progress/` | rozpracováno |
| `todos/done/` | dokončeno a ověřeno |

- **ID** je třímístné pořadové číslo (`023`), vždy o jedna vyšší než nejvyšší ID ve všech třech adresářích. Při přesunu se nemění. `slug` je krátký anglický kebab-case.
- **Obsah souboru** (česky):
  ```markdown
  # <název úkolu>

  - **ID:** 023
  - **Vytvořeno:** RRRR-MM-DD
  - **Dokončeno:** RRRR-MM-DD        (jen v done/)

  ## Popis
  ## Akceptační kritéria             (ověřitelné body - [ ] / - [x])
  ## Poznámky                        (volitelně: závislosti, rozhodnutí, commity)
  ```
- **Nový požadavek**: založ soubor v `in-progress/`, když se na něm hned pracuje, jinak v `backlog/`.
- **Začátek práce**: `git mv` z `backlog/` do `in-progress/`.
- **Dokončení**: po ověření zaškrtni splněná kritéria, doplň `Dokončeno` (a případně commit do Poznámek) a `git mv` do `done/`. Nedokončené zůstává v `in-progress/`.
- Stav aktualizuj průběžně ve stejném kroku jako změnu kódu, ne až na konci.
- Pro práci s úkoly je skill `/todo`.

## Subagenti (`.claude/agents/`)

Projekt je malý (~1200 řádků), většinu práce dělej sám. Subagenty používej jen v těchto případech:

| Agent | Model | Kdy |
|---|---|---|
| `build-check` | haiku | po změně `.cs` / `.csproj` — vrátí jen chyby a varování buildu |
| `interop-reviewer` | sonnet | změna v `Interop/` nebo ve volání nativních API (COM, P/Invoke, KS, CfgMgr32) |
| `log-analyst` | haiku | ladění chování u uživatele — shrne `%LOCALAPPDATA%\HeadsetSwitch\log.txt` |
| `docs-sync` | haiku | na konci úkolu, který mění chování viditelné uživateli — sladí README.md a README.cz.md |
| `ui-designer` | sonnet | změna vzhledu (ikona v liště a její stavy, překryvy, menu, notifikace) — před implementací navrhne vzhled, vyrenderuje náhledy a vrátí specifikaci; kód needituje |
| `test-writer` | sonnet | jen v `/implementation`, fáze testů (red) |
| `implementer` | sonnet | jen v `/implementation`, implementace a opravy nálezů |
| `code-reviewer` | sonnet | jen v `/implementation`, review smyčka |

Pravidla pro šetření tokenů:
- Nedeleguj, co zvládneš pár voláními nástrojů (jeden soubor, jeden grep).
- Agentovi předej konkrétní soubory / symboly, ne „projdi projekt“.
- Výstup agenta neověřuj opakováním stejné práce.
- `interop-reviewer` nespouštěj na změny bez nativního kódu.

## Skilly (`.claude/skills/`)

- `/implementation <úkol>`: test-first postup (testy → implementace → review, dokud jsou nálezy, max 4 kola), každá fáze ve vlastním subagentovi. Používej pro netriviální změny kódu.
- `/dev-run [diag|connect|disconnect|restore]`: sestaví a spustí Debug verzi (ukončí běžící instanci), ukáže nové řádky logu.
- `win-audio-interop`: referenční hodnoty a pasti nativních API. Načti před úpravou interop kódu místo hledání dokumentace. Po změně GUID nebo konstant ho aktualizuj.
- `/todo add|backlog|start|done|list …`: založení a přesuny úkolů v `todos/`.
- `/release [major|minor|patch]`: vydání verze (verze v csproj, commit a tag `v<verze>`; balíčky pak sestaví GitHub Actions). Commit jen po potvrzení, push nikdy bez pokynu.
- `add-headset-support`: postup při nerozpoznaných sluchátkách nebo přidání nové značky či zdroje baterie.

## Testy

- xUnit projekt `tests/HeadsetSwitch.Tests` (`InternalsVisibleTo` v `HeadsetSwitch.csproj`).
- Spuštění: `dotnet test tests/HeadsetSwitch.Tests -nologo -v q`.
- Unit testy nesahají na hardware, Bluetooth, registry ani síť. Testuje se čistá logika (parsování, výběr zařízení, …).
- E2E testy `tests/HeadsetSwitch.E2ETests` (xUnit + FlaUI.UIA3): `dotnet test tests/HeadsetSwitch.E2ETests -nologo -v q`. Spusť je po změně UI / menu / motivu. Aplikaci spouštějí v testovacím režimu (`HEADSETSWITCH_TEST_MODE=1`) s falešným zdrojem zařízení a izolovaným klíčem `HKCU\Software\HeadsetSwitch.Test`, takže nesahají na skutečná sluchátka ani skutečná nastavení. Na chvíli ukážou menu na obrazovce; vyžadují interaktivní plochu. Pokud běží Debug instance z `/dev-run`, je `HeadsetSwitch.exe` zamčený a build E2E selže.
- E2E nejsou součástí `dotnet test tests/HeadsetSwitch.Tests`. V CI běží v samostatném jobu s `continue-on-error`.
