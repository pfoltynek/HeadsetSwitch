---
name: implementation
description: Test-first implementation of a task. Tests (red) → implementation (green) → repeated code review and fixes until the review has no findings. Each phase runs in its own subagent context.
argument-hint: "<task description | task ID from todos/>"
disable-model-invocation: true
allowed-tools: Agent, SendMessage, Bash, Read, Edit
---

Task: `$ARGUMENTS`

You are the orchestrator. You do not write code or tests yourself and you do not read project files. Subagents do the work, each in its own context, and you keep only their short outputs. That keeps the main conversation small and cheap.

## Several tasks at once

When the task lists several IDs (e.g. `013,014,016`), run each in its own git worktree, up to **3 tasks in parallel**:

1. Read the task files and order them into waves by dependencies (`Poznámky: Závisí na …`, or an obvious need such as strings before a settings window). A task starts only when all its dependencies are merged. Tasks in one wave should not edit the same lines heavily; if two would, put them in separate waves.
2. The main working copy must be clean before the first wave (ask the user to commit or let you commit pending work).
3. Per task: `git worktree add ../<repo>-wt/<ID> -b impl/<ID>-<slug> <current branch>`. Run phases 0–4 inside it: every agent prompt starts with "Work only in `<worktree path>`; run all commands from there." `SNAP`, tests and builds run in the worktree. Task files in `todos/` are moved in the main working copy only.
4. Finished task: commit in its worktree on `impl/<ID>-…`, merge it into the current branch in the main working copy (`git merge --no-ff`), resolve trivial conflicts or hand non-trivial ones to the `implementer`, run the tests on the merged result, then `git worktree remove`. Never push. Start the next wave from the merged branch.
5. Tasks that cannot be finished locally (need an account, a decision, hardware) are done as far as possible and stay in `todos/in-progress/` with a note on what is missing.
6. Docs-only or config-only tasks (no testable logic) skip phase 1.
7. Final reply: one line per task, then the shared points needing a decision.

## Single task

`SNAP` = `bash .claude/skills/implementation/snapshot.sh`. It prints the tree hash of the whole working copy without touching the index or any files, so it works with uncommitted work. Diff: `$SNAP diff <base> [--stat] [-- paths]`.

## 0. Preparation

1. If the task is empty or unclear (no verifiable behavior can be derived from it), ask one clarifying question and stop.
2. Write a **spec** (max 10 lines): goal, acceptance criteria as verifiable points, affected files (guess from names; Grep only if it takes 1–2 calls), out of scope. User-visible text must be localized in English and Czech. Pass this spec to every agent instead of the whole task.
3. Create the task file in `todos/in-progress/` with the spec's acceptance criteria, or `git mv` an existing one there from `todos/backlog/` (per `CLAUDE.md`). If the task names an existing ID (e.g. `014`), read that file and build the spec from it.
4. `BASE=$($SNAP)`. Remember the hash.

## 1. Tests (red): `test-writer` agent

Prompt: the spec and "Write failing tests."
- `RED: 0` for testable behavior means the tests do not cover it. Send the agent (SendMessage) one fix request; if that does not help, continue and mention it in the summary.
- If everything falls under `UNTESTED` (pure interop or UI), continue without tests; the reviewer judges it in phase 3.
- `TESTS_SNAP=$($SNAP)`

## 2. Implementation (green): `implementer` agent

Prompt: the spec, the `SEAM:` output of phase 1 and the paths of the new tests.
- Check the tests stayed unchanged: `$SNAP diff $TESTS_SNAP --stat -- tests/` must be empty. If not, send the agent back: "Do not change tests; revert them and report TEST_ISSUE."
- `TEST_ISSUE`: judge it yourself against the spec. If the test is wrong, send `test-writer` (SendMessage) a fix for just that test. Otherwise tell the implementer to fix the code.
- Do not go to review until all `TESTS` pass. After 2 failed attempts stop and report the state to the user.
- `IMPL_SNAP=$($SNAP)`

## 3. Review loop: `code-reviewer` agent

**Round 1**: a new `code-reviewer` agent. Prompt: the spec, the diff command `bash .claude/skills/implementation/snapshot.sh diff <BASE>` and "Review it."
If the diff touches `src/HeadsetSwitch/Interop/` or P/Invoke/COM calls (`$SNAP diff $BASE --stat`), also run `interop-reviewer` **in parallel** with the same diff. Add its findings as `I1…`, `I2…`.

**Repeat** until `FINDINGS: 0`:
1. Send the findings to the implementer via SendMessage (it continues in the same context, so it does not reread files): "Fix the findings: <finding lines>".
2. `PREV=$IMPL_SNAP; IMPL_SNAP=$($SNAP)`
3. Re-review via SendMessage to the same `code-reviewer`: the previous findings, rejected findings with reasons, and the diff command for the fixes `... diff <PREV>`. It reviews only the fixes and new code.

**Safeguards** (against an endless loop and needless cost):
- At most **4 review rounds**. Then stop and list the remaining findings to the user.
- If the same finding (file and problem) comes back a second time after a fix, or the implementer and reviewer keep disagreeing, stop sending it and hand it to the user to decide.
- If after a round only `minor` findings remain and it is round 3 or later, fix them but do not run another re-review.
- If fixes break tests (the implementer reports failures), the loop continues only once the tests are green.

If SendMessage is not available, start a new agent of the same type and pass it the spec, the findings and the diff command.

## 4. Wrap-up

1. Run `dotnet test tests/HeadsetSwitch.Tests -nologo -v q 2>&1 | grep -E "error|Passed!|Failed!"` yourself as the final check.
2. User-visible change (CLI, menu, icons, installation, settings) → `docs-sync` agent.
3. Finished task: tick the met criteria, add `Dokončeno`, `git mv` it to `todos/done/`. An unfinished one stays in `todos/in-progress/`.
4. Do not commit (except the per-task worktree commits in "Several tasks at once").

Reply to the user (max 15 lines, in the user's language):
- what changed (files, 1 line per area)
- tests: number of new tests and result, what stayed untested and why
- review: number of rounds, number of fixed findings by severity, unresolved or rejected findings with reasons
- any points needing a decision
