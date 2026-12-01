---
name: todo
description: Manages task files in todos/ (backlog, in-progress, done) according to the rules in CLAUDE.md — create, start, finish, list.
argument-hint: "add|backlog|start|done|list <text or ID>"
disable-model-invocation: true
allowed-tools: Bash, Read, Write, Edit
---

Command: `$ARGUMENTS`

Tasks are files `todos/<state>/<ID>-<slug>.md`, state = `backlog`, `in-progress` or `done`. Work only inside `todos/`; read nothing else. Task files are written in Czech. The file format is in `CLAUDE.md` (section "Evidence požadavků").

Next ID: `ls todos/*/ | grep -oE '^[0-9]{3}' | sort -n | tail -1`, plus 1, zero-padded to 3 digits.

- `add <text>`: create a new task file in `todos/in-progress/`.
- `backlog <text>`: create a new task file in `todos/backlog/`.
  For both: a short Czech title, a Czech description, verifiable acceptance criteria derived from the text (`- [ ]`), today's date in `Vytvořeno`, an English kebab-case slug.
- `start <ID or part of title>`: `git mv` the task from `backlog/` to `in-progress/`.
- `done <ID or part of title>`: tick the criteria that are met (ask about the ones you cannot tell), add `- **Dokončeno:** <today>` under `Vytvořeno` and `git mv` it to `done/`.
- `list` or empty: print `in-progress` and `backlog` as `ID  title` (from the first line of each file, `head -1`), change nothing.

Match by ID first, then by title (`grep -l -i` on the first lines). If it matches several tasks or none, change nothing and list the candidates.

Reply: one line saying what changed (ID, title, new state).
