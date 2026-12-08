#!/usr/bin/env bash
# Compile check for a Unity project, for super-board's verify_commands.
# Opens the project in Unity batchmode and quits. Exit 0 = scripts compile;
# non-zero = compile errors or a failed run. Prints only the result line and
# the compiler error lines, not the full Unity log.
#
# Usage: unity-verify.sh [projectPath]   (default: current directory)
# Env:   UNITY_EDITOR  path to Unity.exe (default: the version in ProjectVersion.txt
#                      under D:/Unity/Hub/Editor)
#
# A worktree without a Library folder triggers a full import (2-6 minutes);
# callers should allow at least 10 minutes before timing out.
set -u

PROJ="$(cd "${1:-.}" 2>/dev/null && pwd)" || { echo "unity-verify: project not found: ${1:-.}" >&2; exit 2; }
VERSION="$(sed -n 's/^m_EditorVersion: //p' "$PROJ/ProjectSettings/ProjectVersion.txt" | tr -d '\r')"
UNITY="${UNITY_EDITOR:-/d/Unity/Hub/Editor/$VERSION/Editor/Unity.exe}"
[ -x "$UNITY" ] || { echo "unity-verify: Unity $VERSION not found at $UNITY (set UNITY_EDITOR)" >&2; exit 2; }

mkdir -p "$PROJ/Logs"
LOG="$PROJ/Logs/unity-verify.log"
start=$(date +%s)
"$UNITY" -batchmode -nographics -quit -projectPath "$(cygpath -w "$PROJ")" -logFile "$(cygpath -w "$LOG")" >/dev/null 2>&1
rc=$?
echo "unity-verify: exit=$rc seconds=$(( $(date +%s) - start )) log=Logs/unity-verify.log"
grep -E "error CS[0-9]+|Scripts have compiler errors|Aborting batchmode" "$LOG" | sort -u | head -20
exit $rc
