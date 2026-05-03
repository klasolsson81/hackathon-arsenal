# Hackathon-arsenal

Återanvändbar Claude Code-uppsättning för 6-timmars hackaton med .NET 8 + React-stack. Den här repo:n är **inte** själva hackathon-projektet — den är *startramen*. Imorgon, när temat avslöjas, kommer SPEC.md, ARCHITECTURE.md, src/ och web/ att skapas av kommandona under [`.claude/commands/`](.claude/commands/).

## Förkrav (verifierade 2026-05-03)

| Verktyg | Version |
|---|---|
| .NET SDK | 10.0.202 (siktar på `net8.0` TFM) |
| Node | v24.11.1 |
| npm | 11.6.2 |
| gh CLI | 2.87.3, inloggad som `klasolsson81` |
| git | 2.51.0 |
| Claude Code | 2.1.117 |
| bash | 5.2.37 (Git Bash) — för hooks |

## Snabbstart hackathon-dagen

```powershell
cd c:\DOTNET-UTB\Hackathon
claude
```

Kör i Claude Code:
```
/start-hack <tema från arrangörerna>
```

## Klona och kör på ny dator

Krav — verifiera på maskinen innan klonning:

| Verktyg | Min version | Verifiera med |
|---|---|---|
| .NET SDK | 8.0+ | `dotnet --version` |
| Node.js | 20+ | `node --version` |
| npm | 10+ | `npm --version` |
| gh CLI (autentiserad) | 2.40+ | `gh auth status` |
| git | 2.40+ | `git --version` |
| Claude Code | 2.0+ | `claude --version` |
| bash (Git Bash på Windows) | 5.0+ | `bash --version` |

Klona och kom igång:

```powershell
gh repo clone klasolsson81/<REPO-NAMN>
cd <REPO-NAMN>
# Git Bash:
chmod +x .claude/scripts/*.sh
claude
```

I Claude Code, verifiera setupen:

```
/agents       # Lista alla 5 agents
/hooks        # Lista alla 2 hooks
```

### Som teamkamrat (inte Klas)

Du är collaborator men kan inte pusha direkt till `main`. Workflow:

1. Skapa branch: `git checkout -b feat/<initialer>-<feature>`
2. Implementera, kör `/review` lokalt
3. Pusha branch: `git push -u origin feat/...`
4. `gh pr create --base main` — Klas reviewar och merger

## Filer

| Fil/mapp | Syfte |
|---|---|
| [`CLAUDE.md`](CLAUDE.md) | Instruktionsfil för CC — stack, arkitekturregler, anti-patterns, workflow |
| [`HACKATHON-PLAYBOOK.md`](HACKATHON-PLAYBOOK.md) | Stridsplan minut-för-minut för 09:00–15:00 |
| [`IDEAS.md`](IDEAS.md) | 8 förvalda hackathon-idéer, ranked, redo att triggas av planner |
| [`.claude/`](.claude/) | Konfiguration, agents, skills, commands, hooks |
| [`.claude/README.md`](.claude/README.md) | Manifest över .claude/-strukturen |

## Vad finns i `.claude/`

- **5 agents** — planner, architect, implementer, reviewer (read-only), researcher
- **8 skills** — Clean Arch, CQRS+Mediator, xUnit-testing, React/Vite/shadcn-setup, TS-types, demo-polish, frontend-design (officiell), claude-design-bridge
- **8 slash-commands** — `/start-hack`, `/design`, `/mockup`, `/scaffold`, `/implement`, `/review`, `/demo-prep`, `/push-it`
- **2 hooks** — auto-format på Edit/Write, push-gate som kräver färskt review-godkännande (30 min)

Allt ligger committed i `.claude/`. Klona repo, kör `claude`, du är igång.

## Tech stack vi siktar på

- **Backend:** .NET 8 LTS + Clean Architecture (Domain / Application / Infrastructure / Api)
- **CQRS:** Mediator.SourceGenerator (inte MediatR — licensskäl, se `.claude/skills/dotnet-cqrs-mediator/SKILL.md`)
- **Validering:** FluentValidation
- **ORM:** EF Core 8 + SQLite
- **Tester:** xUnit + FluentAssertions + Moq
- **Frontend:** Vite + React + TypeScript + Tailwind + shadcn/ui + TanStack Query

Localhost only, ingen deploy.

## Licens

MIT
