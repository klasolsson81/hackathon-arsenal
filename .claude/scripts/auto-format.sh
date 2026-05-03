#!/usr/bin/env bash
# auto-format.sh — PostToolUse hook on Edit|Write
#
# Tyst auto-format efter varje filändring. Aldrig blockerar — exit 0 alltid.
#   - .cs / .csproj  → dotnet format (om en .sln finns i repo)
#   - .ts/.tsx/.js/.jsx/.json/.css → prettier (om prettier finns i node_modules)
#
# Stdin-JSON: {"tool_name": "Edit", "tool_input": {"file_path": "..."}}

set -u

TOOL_INPUT="${CLAUDE_TOOL_INPUT:-$(cat)}"
FILE=$(echo "$TOOL_INPUT" | jq -r '.tool_input.file_path // .file_path // empty' 2>/dev/null)

if [ -z "$FILE" ]; then
    exit 0
fi

# C# / .NET
if [[ "$FILE" == *.cs || "$FILE" == *.csproj ]]; then
    SLN=$(find . -maxdepth 3 -name "*.sln" 2>/dev/null | head -1)
    if [ -n "$SLN" ]; then
        # --include kräver relativ path från solution-rot. Best-effort: kör format på filen.
        dotnet format --include "$FILE" >/dev/null 2>&1 || true
    fi
    exit 0
fi

# TypeScript / JS / JSON / CSS
if [[ "$FILE" =~ \.(ts|tsx|js|jsx|json|css|html|md)$ ]]; then
    # Hitta närmaste node_modules uppåt från filen
    DIR=$(dirname "$FILE")
    while [ "$DIR" != "/" ] && [ "$DIR" != "." ]; do
        if [ -x "$DIR/node_modules/.bin/prettier" ]; then
            "$DIR/node_modules/.bin/prettier" --write --log-level silent "$FILE" >/dev/null 2>&1 || true
            break
        fi
        DIR=$(dirname "$DIR")
    done
    exit 0
fi

exit 0
