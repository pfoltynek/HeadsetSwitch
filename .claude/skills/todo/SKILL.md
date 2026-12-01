---
name: todo
description: Edits TODO.md (add, start or finish an item, show status) according to the rules in CLAUDE.md.
argument-hint: "add|backlog|start|done|list <text>"
disable-model-invocation: true
allowed-tools: Read, Edit
---

Command: `$ARGUMENTS`

Work only with `TODO.md`; read nothing else. Sections in this order: `## Done`, `## In progress`, `## Backlog`.

- `add <text>`: append `- [ ] <text>` to the end of `In progress`.
- `backlog <text>`: append `- [ ] <text>` to the end of `Backlog`.
- `start <part of text>`: find the item in `Backlog` and move it to the end of `In progress`.
- `done <part of text>`: find the item in `In progress` (or in `Backlog`), move it to the end of `Done` and change `[ ]` to `[x]`.
- `list` or empty: print `In progress` and `Backlog`, change nothing.

Rephrase the item as one short sentence in Czech (TODO.md is kept in Czech). If `start` or `done` matches several items or none, change nothing and list the candidates.

Reply: one line saying what changed.
