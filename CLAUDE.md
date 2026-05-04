# CLAUDE.md — Hackathon-arsenal

Konfigurationsfilen för Claude Code i detta hackaton-repo. Läs den vid varje invocation innan du föreslår eller skriver kod.

> **Spec under hacket:** `SPEC.md` (skapas av `/design`)
> **Arkitektur under hacket:** `ARCHITECTURE.md` (skapas av `/design`)
> **Stridsplan:** `HACKATHON-PLAYBOOK.md`
> **Idébank:** `IDEAS.md`

---

## 1. Projektets identitet (WHAT)

Ett 6-timmars hackaton (09:00–15:00) på NBI Handelsakademin Göteborg. Tema okänt fram till start. Ägare: **Klas Olsson**, .NET-student, fullstack. Mål: **vinna**.

Allt i `.claude/` är optimerat för att gå från "tema bekantgjort" till "första commit" på under 30 minuter, och från "tom mapp" till "demo-redo produkt" på under 6 timmar.

## 2. Tech stack (verifierad 2026-05-03)

- **Backend:** .NET 8 LTS (TargetFramework `net8.0` — den maskinen kör 10.0.202 SDK men vi siktar på net8 för stabilitet och paketkompatibilitet)
- **Pattern:** Clean Architecture (Domain / Application / Infrastructure / Api)
- **CQRS:** `Mediator.SourceGenerator` (Martin Othamar) — *inte* MediatR. Se `.claude/skills/dotnet-cqrs-mediator/SKILL.md` för motivering.
- **Validering:** FluentValidation
- **ORM:** EF Core 8 mot SQLite (`Data Source=app.db`). TODO: byte till SQL Server LocalDB är trivialt — samma EF-modell, byt provider + connection string. Se `ARCHITECTURE.md` när den finns.
- **Tester:** xUnit + FluentAssertions + Moq
- **Frontend:** React + Vite + TypeScript + Tailwind + ShadcnUI + TanStack Query
- **Paketmanager FE:** `npm`
- **VCS:** Git, `gh` CLI för GitHub
- **Localhost only.** Ingen deploy.

## 3. Arkitekturregler (WHY)

### 3.1 Clean Architecture är icke-förhandlingsbart

- **Domain** beror på **ingenting** externt — inga `Microsoft.EntityFrameworkCore`-imports, inga Mediator-imports, inga ASP.NET-imports
- **Application** beror på Domain + .NET BCL. Definierar interfaces (`IAppDbContext`, `IDateTimeProvider`) som Infrastructure implementerar
- **Infrastructure** implementerar Application-interfaces, innehåller EF Core-konfig och externa klienter
- **Api** beror på Application + Infrastructure (DI-komposition + endpoints), ingen affärslogik

Om du importerar `Microsoft.EntityFrameworkCore` i Domain eller Application → **stoppa, tänk om**.

### 3.2 CQRS via Mediator.SourceGenerator

- Commands returnerar `Result<T>` där `T` är det som ändrats (id, dto)
- Queries returnerar DTOs direkt — inga domänobjekt ut genom Application-gränsen
- En handler gör en sak. Komplexa flöden komponeras av flera commands.

### 3.3 SOLID + DRY + SoC

Standard. Inga kompromisser för "snabbt och fult" på arkitektur-nivå — pragmatism gäller på *implementation*-nivå (skipa overengineering, inte skipa lager).

## 4. Workflow (HOW)

### 4.1 Plan first, then code

1. `/start-hack <tema>` → planner ger 3 idéer från `IDEAS.md` filtrerat på temat
2. `/design` → architect skapar `SPEC.md` + `ARCHITECTURE.md`
3. `/scaffold` → implementer kör `dotnet new` + `npm create vite` + `gh repo create`
4. `/implement <feature>` → iterativt, RED→GREEN→REFACTOR där rimligt
5. `/review` → reviewer (read-only) godkänner före push
6. `/push-it` → reviewer-grind + interaktiv `git push` / `gh pr create`
7. `/demo-prep` → README + screenshots + 3-min pitch-script

### 4.2 Test-strategi

- **Application-handlers:** unit tests för happy path + minst ett valideringsfall
- **Domain:** unit tests för invarianter
- **Controllers / endpoints:** ej testade enskilt — täcks av integrationstester *om tid finns*
- **Hackathon-pragmatism:** demo-cykeln går först. Om en test-skrivning kostar >15 min för marginell täckning, skipa den och prioritera nästa feature. Tester är skydd mot regressioner — skriv dem för det som faktiskt regresserar.

### 4.3 Hackathon-pragmatism: shipping > perfection

Bygg för att fungera under demon, inte för att leva i 5 år. Konkret betyder det:

- Hardcoded sample-data i seedern är OK
- Inga loggning-pipelines, inga health-checks, inga metrics
- Auth: hoppa eller stub:a (en enda `current-user`-stub räcker)
- Felhantering: 4 explicit-mappade fel räcker, resten → 500
- Migrationer: en initial migration. Schemaändringar = drop-and-recreate fram till lunch.

### 4.4 När en feature kraschar 30 min före demo

Cut den. Demo det som funkar. Gör backup-grenen `pre-demo-rollback`.

## 5. Anti-patterns (gör aldrig)

- ❌ Repository pattern ovanpå EF Core — använd `IAppDbContext` direkt
- ❌ AutoMapper över Domain-gränsen — skriv mappningar explicit
- ❌ `DateTime.Now` / `DateTime.UtcNow` direkt — `IDateTimeProvider` injiceras (eller skipa-och-kommentera om det är pragmatik-val)
- ❌ Magic strings för status — enums eller SmartEnum
- ❌ Generiska `Service`-suffix-klasser — namnge efter vad de *gör*
- ❌ `dynamic` i C#
- ❌ `any` i TypeScript
- ❌ `localStorage` för tokens
- ❌ `console.log` i production-kod (ok i dev under hackaton)
- ❌ Catch-all `try/catch` utan handling
- ❌ Hårdkodade secrets i appsettings.json (vi har inga secrets på localhost — om det kommer in en, flagga direkt)

## 6. Kommunikation

- Svar på svenska där det är användarvänd text. Tekniska termer + kod på engelska.
- Koncis, direkt ton. Inga emojis i UI-copy. Inga utropstecken i copy.
- Allt som ska klistras till Klas levereras i markdown code blocks.
- Inga interaktiva dialog-element — Klas kör Auto mode och vill se kod, inte progress-spinners.

## 7. Gates (deterministiskt enforcat via hooks)

- **PostToolUse(Edit|Write)** → `auto-format.sh` (dotnet format / prettier, tyst)
- **PreToolUse(Bash)** → `pre-push-gate.sh` blockerar `git push*`/`gh pr create*`/`gh pr merge*` om `.claude/logs/last-review-pass.txt` saknas eller är äldre än 30 min. Lösning: kör `/review` först.

## 7.1 Hook-fallback om hooks inte fyrar (VS Code extension issue)

Hooks fyrar deterministiskt när Claude Code körs i terminal (inkl. VS Codes integrerade terminal via Ctrl+`). Det finns ett känt issue där hooks INTE fyrar när Claude Code körs via VS Code sidofönster-extension.

**Rekommendation:** Kör `claude` i VS Codes integrerade terminal, inte i extension-sidopanelen. Då fungerar både diff-vyn och hooks.

**Om hooks ändå inte fyrar (du ser ingen auto-format-aktivitet på Edit/Write):**
- Auto-format ersätts av: kör `dotnet format` och `npm run format` manuellt före commit (eller låt implementer-agenten göra det som sista steg)
- Pre-push-gate ersätts av: använd ALLTID `/push-it` slash-command, aldrig rå `git push` eller `gh pr create`. /push-it kör reviewer-agenten explicit.

Klas's disciplin imorgon: alltid `/push-it`, aldrig `git push` direkt — oavsett om hooks fyrar eller inte. Hooks är safety-net, /push-it är primärgrind.

## 8. Filer som CC ska be om bekräftelse innan ändring

- `CLAUDE.md` (denna fil)
- `SPEC.md`, `ARCHITECTURE.md` (under hacket)

(Konfigurerat i `.claude/settings.json` `permissions.ask`.)

---

**Slut på CLAUDE.md.** Praktisk stridsplan i `HACKATHON-PLAYBOOK.md`. Idébank i `IDEAS.md`.
