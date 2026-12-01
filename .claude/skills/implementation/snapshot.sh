#!/usr/bin/env bash
# Prints a git tree hash of the whole working tree (tracked + untracked, .gitignore respected).
# Does not touch the real index, HEAD or any files, so it is safe with uncommitted work.
# Usage: snapshot.sh                                  -> tree hash
#        snapshot.sh diff BASE [options] [-- paths]   -> diff from BASE snapshot to the current tree
set -euo pipefail
cd "$(git rev-parse --show-toplevel)"
tmp="$(mktemp)"
trap 'rm -f "$tmp"' EXIT
cp "$(git rev-parse --git-dir)/index" "$tmp" 2>/dev/null || true
GIT_INDEX_FILE="$tmp" git -c core.safecrlf=false add -A 2>/dev/null
tree="$(GIT_INDEX_FILE="$tmp" git write-tree)"
if [[ "${1:-}" == "diff" ]]; then
  base="${2:?base snapshot required}"; shift 2
  opts=(); paths=()
  while (($#)); do
    if [[ "$1" == "--" ]]; then shift; paths=("$@"); break; fi
    opts+=("$1"); shift
  done
  git diff "${opts[@]}" "$base" "$tree" -- "${paths[@]}"
else
  echo "$tree"
fi
