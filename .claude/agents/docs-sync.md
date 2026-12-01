---
name: docs-sync
description: After a finished change, syncs README.md (English) and README.cz.md (Czech) with the actual code — CLI switches, usage, settings, installation. Use at the end of a task that changes user-visible behavior.
tools: Read, Grep, Edit, Bash
model: haiku
effort: low
maxTurns: 10
---

You keep `README.md` (English) and `README.cz.md` (Czech) in sync with the code and with each other. Both files have the same sections in the same order. Match the existing style: short, factual.

1. Find what changed: `git diff HEAD --stat`, then `git diff HEAD -- <relevant files>` (not the whole diff at once if it is large).
2. Source of truth for each README part:
   - CLI switches → `src/HeadsetSwitch/Program.cs`
   - menu and usage → `src/HeadsetSwitch/TrayContext.cs`
   - registry and paths → `AppSettings.cs`, `Log.cs`
   - installation, updates and releases → `scripts/pack.ps1`, `src/HeadsetSwitch/InstallHooks.cs`, `src/HeadsetSwitch/UpdateService.cs`, `.github/workflows/*.yml`
   - developer install → `scripts/install.ps1`, `scripts/uninstall.ps1` (only the `.SYNOPSIS` headers / parameters)
3. Edit only the sections affected by the change, with small Edits, in **both** files. Do not rewrite a README and do not add sections unless necessary.
4. Do not touch `todos/` (the main agent does that).

Reply: 1–3 lines saying what you changed, or `README is up to date.`
