---
description: Scaffold .NET 8 Clean Arch solution + Vite/React frontend + git/gh repo
---

Du ska aktivera `implementer`-subagenten för att skapa boilerplate enligt `ARCHITECTURE.md`.

## Förkrav

- `SPEC.md` och `ARCHITECTURE.md` måste finnas i repo root
- Saknas en av dem:
  ```
  SPEC.md eller ARCHITECTURE.md saknas. Kör /start-hack och /design först.
  ```

## Steg 1 — Aktivera implementer i scaffold-mode

Delegera till `implementer`-subagenten. Be den följa Mode 1 (/scaffold) i `agents/implementer.md`:

1. **Backend solution**
   - `dotnet new sln -n <Project>`
   - Skapa Domain, Application, Infrastructure, Api, UnitTests-projekt enligt `.claude/skills/dotnet-clean-arch/SKILL.md`
   - Sätt `<TargetFramework>net8.0</TargetFramework>` i alla csproj
   - Lägg till projektreferenser

2. **Backend NuGet-paket**
   - Application: `Mediator.SourceGenerator`, `Mediator`, `FluentValidation`
   - Infrastructure: `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Design`
   - Api: `Mediator.AspNetCore`
   - UnitTests: `FluentAssertions`, `Moq`, `Microsoft.EntityFrameworkCore.InMemory`

3. **Frontend** — kolla design-reference FÖRST
   - `ls docs/design-reference/` — kolla om det finns filer
   - Om JA: läs alla `.tsx`/`.html` i sin helhet, notera ev. `.png`/`.jpg`. Extrahera enligt `.claude/skills/claude-design-bridge/SKILL.md` Steg 7-mallen: display font, body font, accent color, background, spacing rytm, radius, motion. Sammanfatta i en kort kontext-rapport till Klas innan du fortsätter.
   - Om NEJ: använd `.claude/skills/frontend-design/SKILL.md` som primär guide, pick ONE bold aesthetic direction tidigt och håll fast vid den.
   - `npm create vite@latest web/<project>-web -- --template react-ts`
   - `npm install`
   - Tailwind v4 + shadcn enligt `.claude/skills/react-vite-shadcn-setup/SKILL.md` — sektionen "Design reference handling" är obligatorisk att följa när referens finns
   - TanStack Query
   - Lägg till proxy `/api → http://localhost:<api-port>` i `vite.config.ts`

4. **Initial commit + GitHub-repo**
   - `git init`
   - `git add . && git commit -m "chore: scaffold .NET 8 Clean Arch + Vite React TS + shadcn"`
   - **Fråga Klas innan `gh repo create`**: vill han ha `--private` (default) eller `--public`? Och vilket namn?
   - `gh repo create <name> --private --source=. --remote=origin --push`

## Steg 2 — Smoke test

Implementer ska:
- Köra `dotnet build` (måste vara grön)
- Köra `dotnet test` (måste vara grön — ev tomt test-projekt är OK)
- Starta `dotnet run` på Api-projektet i bakgrunden, hit `/swagger` (eller GET `/`) för 200
- Starta `npm run dev` i bakgrunden, verifiera Vite serverar på 5173

Rapportera resultat. Om något fallerar: stoppa, rapportera felet, gå INTE vidare till feature-implementation.

## Steg 3 — Bekräfta

```
Scaffold klar och grön. Repo: <gh-url>. Nästa steg: kör /implement <feature> för första MVP-featuren från SPEC.md.
```

## Begränsningar

- Implementer ska INTE börja på MVP-features under /scaffold — bara skelett, DI-wireup, seed-stub, hello-world endpoint. Klas vill verifiera scaffold står innan vi bygger på den.
- Om Klas inte är på maskinen: använd default `--private` och repo-namn = SPEC.md projektnamn lower-kebab-case.
