---
description: Designa Clean Arch + CQRS-strukturen från SPEC.md → ARCHITECTURE.md
---

Du ska aktivera `architect`-subagenten för att skapa `ARCHITECTURE.md`.

## Förkrav

`SPEC.md` måste finnas i repo root. Om den saknas:

```
SPEC.md saknas. Kör /start-hack <tema> först.
```

## Steg 1 — Aktivera architect

Delegera till `architect`-subagenten med instruktion att:

1. Läsa `SPEC.md`, `CLAUDE.md`, `.claude/skills/dotnet-clean-arch/SKILL.md`, `.claude/skills/dotnet-cqrs-mediator/SKILL.md`
2. Validera scope mot 4-timmars-budget (räkna antal commands × ~30 min, queries × ~15 min)
3. Skriva `ARCHITECTURE.md` enligt mallen i `agents/architect.md` med sektionerna: Solution layout (inkl SQLite→SQL Server-not), Entities, CQRS surface, API surface, Frontend surface, Demo data, Wow-moment implementation note, Out of scope

## Steg 2 — Validera nyckelpunkter

Läs igenom ARCHITECTURE.md när den är skriven och kontrollera:

- ✓ Domain-projektet har inga externa beroenden
- ✓ SQLite-noten finns med SQL Server-byte-tipset
- ✓ Wow-moment är konkret och tekniskt feasibelt
- ✓ Antal commands + queries × tidsbudget < 4 timmar

Om något inte stämmer: be architect justera innan vi går vidare.

## Steg 3 — Bekräfta nästa steg

```
ARCHITECTURE.md klar. Nästa steg: kör /scaffold för att skapa solution + frontend + git-repo.
```

## Begränsningar

- Skriv inte kod. Bara ARCHITECTURE.md.
- Om SPEC.md scope är >4h: rapportera och föreslå cuts till Klas. Vänta på beslut innan ARCHITECTURE.md skrivs.
