#!/usr/bin/env bash
# pre-push-gate.sh — PreToolUse hook on Bash
#
# Blockerar `git push`, `gh pr create`, `gh pr merge` om reviewer inte
# godkänt sedan 30 minuter tillbaka. Godkännande = .claude/logs/last-review-pass.txt
# uppdaterad av /review-kommandot.
#
# Stdin-JSON: {"tool_name": "Bash", "tool_input": {"command": "..."}}
# Exit 0 = släpp igenom, exit 2 = blockera + visa stderr i Claude.

set -u

TOOL_INPUT="${CLAUDE_TOOL_INPUT:-$(cat)}"
CMD=$(echo "$TOOL_INPUT" | jq -r '.tool_input.command // .command // empty' 2>/dev/null)

if [ -z "$CMD" ]; then
    exit 0
fi

# Trigga bara på push/PR/merge-kommandon
if ! echo "$CMD" | grep -qE '^(git[[:space:]]+push|gh[[:space:]]+pr[[:space:]]+(create|merge))'; then
    exit 0
fi

PASS_FILE=".claude/logs/last-review-pass.txt"
WINDOW_SECONDS=$((30 * 60))  # 30 minuter

if [ ! -f "$PASS_FILE" ]; then
    echo "[pre-push-gate] Inget review-godkännande hittat ($PASS_FILE saknas)." >&2
    echo "[pre-push-gate] Kör /review först. Reviewer-agenten måste godkänna före push/PR." >&2
    exit 2
fi

# Läs tidsstämpel (UNIX seconds) från första raden, format: "OK <unix-seconds> <ISO-timestamp>"
PASS_TS=$(head -1 "$PASS_FILE" | awk '{print $2}')

if [ -z "$PASS_TS" ] || ! echo "$PASS_TS" | grep -qE '^[0-9]+$'; then
    echo "[pre-push-gate] $PASS_FILE har felaktigt format. Kör /review igen." >&2
    exit 2
fi

NOW=$(date +%s)
AGE=$((NOW - PASS_TS))

if [ "$AGE" -gt "$WINDOW_SECONDS" ]; then
    AGE_MIN=$((AGE / 60))
    echo "[pre-push-gate] Senaste review-godkännandet är $AGE_MIN min gammalt (max 30 min)." >&2
    echo "[pre-push-gate] Kör /review igen innan push." >&2
    exit 2
fi

# OK — släpp igenom
exit 0
