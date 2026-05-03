---
description: Implementera en feature från SPEC.md — backend + frontend + test
argument-hint: <feature-namn eller beskrivning>
---

Feature: **$ARGUMENTS**

Du ska aktivera `implementer`-subagenten för att implementera featuren.

## Förkrav

- `SPEC.md` och `ARCHITECTURE.md` finns i repo root
- Solution finns (kör `/scaffold` först om inte)
- Om `$ARGUMENTS` är tomt: lista MVP-features kvar från SPEC.md och fråga Klas vilken han vill ta härnäst

## Steg 1 — Aktivera implementer i feature-mode

Delegera till `implementer`-subagenten. Be den följa Mode 2 (/implement) i `agents/implementer.md`:

1. Läs SPEC.md för featuren och ARCHITECTURE.md för var den hör hemma
2. Läs relevant skill:
   - Lägger till command/query/handler? → `.claude/skills/dotnet-cqrs-mediator/SKILL.md`
   - Lägger till test? → `.claude/skills/dotnet-testing-xunit/SKILL.md`
   - Lägger till React-sida? → `.claude/skills/react-vite-shadcn-setup/SKILL.md`
   - Lägger till TS-typ? → `.claude/skills/api-contract-typescript-types/SKILL.md`
3. Implementera i denna ordning (RED → GREEN → REFACTOR där rimligt):
   - Domain (entity / value object om nytt)
   - Application (Command/Query + Handler + Validator + DTO)
   - Api endpoint
   - **Skriv test** för handlern (happy path + minst en validation failure)
   - Kör `dotnet build` + `dotnet test` — grönt innan vi går vidare
   - Frontend: TS-typ → fetch-hook → page/component
   - Smoke test i browser
4. Rapportera enligt mallen i `agents/implementer.md`

## Steg 2 — Spontana code-quality-checks

Innan implementer förklarar sig klar: kontrollera översiktligt:
- Inga `using Microsoft.EntityFrameworkCore;` i Domain eller Application
- Inga `using MediatR;` (vi kör Mediator.SourceGenerator)
- Inga `DateTime.UtcNow` direkt i handler (`IDateTimeProvider` används)
- Test finns för handlern

Om något fallerar: fixa innan klar-rapport.

## Steg 3 — Föreslå nästa

I rapporten: föreslå 1–2 nästa features från SPEC.md baserat på MVP-listan och vad som ger mest demo-värde.

## Begränsningar

- En `/implement`-körning = en feature. Om Klas ber om "alla MVP-features": ta första, kör, rapportera, vänta på "kör nästa".
- Tidsbudget per feature: ~30 min. Om en feature blir större → stoppa och dela upp.
- Skapa INTE nya arkitekturmönster — använd existerande skill. Om skill saknas: säg till Klas, gör inte upp eget.
