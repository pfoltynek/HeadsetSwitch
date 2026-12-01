---
name: release
description: Releases a new HeadsetSwitch version. Bumps the version in .csproj, moves finished tasks in todos/, syncs both READMEs, and prepares a commit and a tag. GitHub Actions then builds and publishes the release.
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
6. **Optional dry run**: `scripts/pack.ps1 -Version <version>` packs a local installer into `releases/<rid>` (needs the .NET SDK; `releases/` is not committed).
7. **Commit and tag**: show `git diff --stat` and the proposed commit message (English, same style as `git log --oneline -5`) and **wait for confirmation**. Then `git add -A`, commit (with the Co-Authored-By line from the system instructions) and `git tag v<version>`. There is no changelog file; the release notes are the GitHub release.
8. Do **not** push unless the user explicitly asks. Pushing the branch and the tag `v<version>` triggers `.github/workflows/release.yml`: it runs the tests, packs `win-x64` and `win-arm64` with `scripts/pack.ps1` and uploads them (Setup.exe, update packages) to GitHub Releases. Installed apps pick the update up automatically.

Final reply: new version, commit hash, tag and what is newly in Done.
