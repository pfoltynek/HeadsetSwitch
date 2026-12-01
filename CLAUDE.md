# CLAUDE.md

## Jazyky

- Skilly (`.claude/skills/`) a agenti (`.claude/agents/`) se píšou **anglicky**.
- `README.md` je anglicky, `README.cz.md` česky. Obsah a pořadí sekcí obou souborů se drží stejné a mění se vždy oba najednou (agent `docs-sync`).
- Aplikace je lokalizovaná do **angličtiny (výchozí) a češtiny**. Každý text viditelný uživateli (menu, okna, tooltipy, notifikace, chyby, instalátor) patří do resources v obou jazycích, nikdy ne natvrdo v kódu.
- `TODO.md` a komunikace s uživatelem jsou česky.

## Instalace

- Aplikace se vždy instaluje do profilu uživatele (`%LOCALAPPDATA%`), bez admin práv a bez zápisů do `Program Files` nebo `HKLM`.

## Evidence požadavků (`TODO.md`)

Každý požadavek uživatele na projekt (funkce, oprava, úprava) se zapisuje do `TODO.md` v kořeni repozitáře.

- Soubor má tři sekce **v tomto pořadí**: `## Done`, `## In progress`, `## Backlog`.
- Jedna položka = jeden řádek: `- [ ] stručný popis` (u Done `- [x]`). Popis česky, jednou větou.
- **Nový požadavek**: na začátku práce ho přidej do `In progress`. Pokud se na něm hned nepracuje (uživatel ho zmíní na později), dej ho do `Backlog`.
- **Dokončení**: po dokončení a ověření přesuň položku z `In progress` do `Done` a změň `[ ]` na `[x]`.
- Rozpracované / nedokončené věci nech v `In progress`, nepřesouvej je do `Done`.
- Při začátku práce na položce z `Backlog` ji přesuň do `In progress`.
- Nové položky přidávej na konec příslušné sekce.
- `TODO.md` aktualizuj průběžně ve stejném kroku jako změnu kódu, ne až na konci.

## Subagenti (`.claude/agents/`)

Projekt je malý (~1200 řádků), většinu práce dělej sám. Subagenty používej jen v těchto případech:

| Agent | Model | Kdy |
|---|---|---|
| `build-check` | haiku | po změně `.cs` / `.csproj` — vrátí jen chyby a varování buildu |
| `interop-reviewer` | sonnet | změna v `Interop/` nebo ve volání nativních API (COM, P/Invoke, KS, CfgMgr32) |
| `log-analyst` | haiku | ladění chování u uživatele — shrne `%LOCALAPPDATA%\HeadsetSwitch\log.txt` |
| `docs-sync` | haiku | na konci úkolu, který mění chování viditelné uživateli — sladí README.md a README.cz.md |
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
- `/todo add|backlog|start|done|list …`: úpravy `TODO.md`.
- `/release [major|minor|patch]`: vydání verze. Commit jen po potvrzení, push nikdy bez pokynu.
- `add-headset-support`: postup při nerozpoznaných sluchátkách nebo přidání nové značky či zdroje baterie.

## Testy

- xUnit projekt `tests/HeadsetSwitch.Tests` (`InternalsVisibleTo` v `HeadsetSwitch.csproj`).
- Spuštění: `dotnet test tests/HeadsetSwitch.Tests -nologo -v q`.
- Testy nesahají na hardware, Bluetooth, registry ani síť. Testuje se čistá logika (parsování, výběr zařízení, …).
