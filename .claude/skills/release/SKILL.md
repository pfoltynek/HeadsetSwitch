---
name: release
description: Releases a new HeadsetSwitch version. Bumps the version in .csproj, builds and installs, moves finished tasks in todos/, syncs both READMEs, and prepares a commit and a tag.
argument-hint: "[major|minor|patch]  (default patch)"
disable-model-invocation: true
allowed-tools: Read, Edit, Bash, PowerShell, Agent
---

Release type: `$ARGUMENTS` (empty = `patch`).

1. **Check**: `git status --short`. If nothing changed or is uncommitted since the last tag (`git describe --tags --abbrev=0`, if any), say so and stop.
2. **Build and tests**: run the `build-check` subagent, then `dotnet test tests/HeadsetSwitch.Tests -nologo -v q 2>&1 | grep -E "error|Passed!|Failed!"`. On failure stop and list the errors.
3. **Version**: bump `<Version>` in `src/HeadsetSwitch/HeadsetSwitch.csproj` according to the type (semver, reset the lower parts).
4. **README**: run the `docs-sync` subagent (it updates `README.md` and `README.cz.md`).
5. **Tasks**: for tasks in `todos/in-progress/` completed by this release, tick the criteria, add `Dokončeno` and the version to Poznámky, and `git mv` them to `todos/done/`. Ask the user about unclear ones; do not guess.
6. **Install**: `powershell -ExecutionPolicy Bypass -File scripts/install.ps1` (stops the running instance, publishes and starts the new one). Report failure and stop.
7. **Commit and tag**: show `git diff --stat` and the proposed commit message (English, same style as `git log --oneline -5`) and **wait for confirmation**. Then `git add -A`, commit (with the Co-Authored-By line from the system instructions) and `git tag v<version>`.
8. Do **not** push unless the user explicitly asks.

Final reply: new version, commit hash, tag and what is newly in Done.
