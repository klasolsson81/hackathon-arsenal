---
description: Kör reviewer-subagenten på senaste ändringarna — open push-fönstret 30 min vid godkänd
---

Du ska aktivera `reviewer`-subagenten för en kvalitetsgranskning.

## Steg 1 — Aktivera reviewer

Delegera till `reviewer`-subagenten. Be den:

1. Läsa `git status` och `git diff` (mot HEAD eller mot main, beroende på var vi är)
2. Köra sex-områdes-scan enligt `agents/reviewer.md`:
   - Area 1: Clean Architecture
   - Area 2: CQRS / Mediator.SourceGenerator
   - Area 3: Test coverage
   - Area 4: Anti-patterns
   - Area 5: Hackathon-specifika risker (CORS, port-mismatch, demo-data)
   - Area 6: Snabb obvious-bug grep
3. Köra `dotnet build` och `dotnet test` för att verifiera grön bygg/test-status
4. Rapportera enligt mallen i `agents/reviewer.md`: status (Godkänd/Major/Blockerad), Blockers, Major, Minor, Bra gjort, Verifiering, Beslut

## Steg 2 — Vid godkännande: uppdatera push-gate

**Endast** om reviewer rapporterar "✓ Godkänd" och det finns 0 Blockers:

```bash
mkdir -p .claude/logs
TS=$(date +%s)
ISO=$(date -u +"%Y-%m-%dT%H:%M:%SZ")
echo "OK $TS $ISO" > .claude/logs/last-review-pass.txt
```

Detta öppnar push-fönstret i 30 minuter (se `pre-push-gate.sh`). Bekräfta till Klas:

```
✓ Godkänd. Push-fönstret öppet i 30 min. Kör /push-it när du är redo att pusha.
```

## Steg 3 — Vid Blockers: rapportera + vänta

Om Blockers finns: rapportera dem konkret med fil:rad + CLAUDE.md-ref. Skriv INTE till `last-review-pass.txt`. Säg till Klas att fixa Blockers och köra `/review` igen.

## Edge case — inga ändringar sedan senaste review

Om `git diff` är tom (eller bara mot reviewers senaste stämpel): re-stämpla utan ny granskning.

```
Inga ändringar sedan senaste review. Push-fönstret förnyat i 30 min.
```

## Begränsningar

- Reviewer skriver INTE kod — bara rapporter. Fixar delegeras till implementer i separat /implement-körning.
- Om `dotnet test` fallerar: alltid Blocker, oavsett orsak. Stäng push-gate.
- Om Klas argumenterar mot en Blocker: reviewer förklarar CLAUDE.md-referensen en gång till. Om Klas insisterar — det är hans projekt — uppdatera bedömningen till Major och öppna gate. Logga att han accepterade risken i rapporten.
