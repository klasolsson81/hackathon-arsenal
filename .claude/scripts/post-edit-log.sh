#!/usr/bin/env bash
# post-edit-log.sh — PostToolUse audit-log
#
# Loggar varje Edit/Write till .claude/logs/edits.log med tidsstämpel + filnamn.
# Hjälper för efter-hacket-analys ("vad gjorde vi mellan 11:00 och 12:00?").
# Aldrig blockerar — exit 0 alltid.

set -u

TOOL_INPUT="${CLAUDE_TOOL_INPUT:-$(cat)}"
FILE=$(echo "$TOOL_INPUT" | jq -r '.tool_input.file_path // .file_path // empty' 2>/dev/null)
TOOL=$(echo "$TOOL_INPUT" | jq -r '.tool_name // empty' 2>/dev/null)

if [ -z "$FILE" ]; then
    exit 0
fi

mkdir -p .claude/logs
TS=$(date -u +"%Y-%m-%dT%H:%M:%SZ")
echo "$TS  $TOOL  $FILE" >> .claude/logs/edits.log

exit 0
