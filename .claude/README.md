# .claude/ — Hackathon-arsenal

Konfiguration och tooling för Claude Code i detta hackaton-repo. Allt här är optimerat för **6 timmars sprint** med en eller flera utvecklare som delar samma `.claude/`-mapp via git.

## Filer och kataloger

| Sökväg | Syfte |
|---|---|
| `settings.json` | Team-delad config — modell, hooks, permissions |
| `agents/` | 5 sub-agenter (planner, architect, implementer, reviewer, researcher) |
| `skills/` | 6 skills — pattern-bibliotek (Clean Arch, CQRS, testing, React, API-types, demo) |
| `commands/` | 7 slash-commands (`/start-hack`, `/design`, `/scaffold`, `/implement`, `/review`, `/demo-prep`, `/push-it`) |
| `scripts/` | 3 hook-skript (`pre-push-gate`, `auto-format`, `post-edit-log`) |
| `logs/` | Edit-log och `last-review-pass.txt` (gitignored) |

## Agents

| Agent | Modell | Tools | Roll |
|---|---|---|---|
| `planner` | opus | Read, Grep, Glob, WebSearch, WebFetch | Tema → 3 idéer → `SPEC.md` |
| `architect` | opus | Read, Grep, Glob | Read-only. Designar Clean Arch + CQRS-strukturen, skriver `ARCHITECTURE.md` |
| `implementer` | sonnet | Read, Edit, Write, Glob, Grep, Bash | Skriver kod + tester, kör build/test |
| `reviewer` | opus | Read, Grep, Glob, Bash | Read-only. Sista grinden före push. Skriver `last-review-pass.txt` |
| `researcher` | sonnet | Read, Grep, Glob, WebSearch, WebFetch | Snabb research (sponsorer, API-docs, paket) |

## Skills

| Skill | När den triggas |
|---|---|
| `dotnet-clean-arch` | Solution-struktur eller projektreferenser ändras |
| `dotnet-cqrs-mediator` | Ny command/query/handler/validator |
| `dotnet-testing-xunit` | Ny test eller test-strategi |
| `react-vite-shadcn-setup` | Frontend scaffolds eller komponenter läggs till |
| `api-contract-typescript-types` | TS-typer behöver speglas från C#-DTOs |
| `demo-polish` | Sista timmen — README, screenshots, pitch |

## Commands (slash)

| Command | Trigger |
|---|---|
| `/start-hack <tema>` | 09:00 — efter tema-deläggning |
| `/design` | Efter idéval |
| `/scaffold` | Efter design |
| `/implement <feature>` | Iterativt under hela dagen |
| `/review` | Var 90:e min, alltid före push |
| `/demo-prep` | ~14:00 |
| `/push-it` | Före `git push` |

## Hooks

| Event | Matcher | Skript | Effekt |
|---|---|---|---|
| `PostToolUse` | `Edit\|Write` | `auto-format.sh` | Tyst dotnet format / prettier |
| `PostToolUse` | `Edit\|Write` | `post-edit-log.sh` | Loggar till `logs/edits.log` |
| `PreToolUse` | `Bash` | `pre-push-gate.sh` | Blockerar push utan färskt review-godkännande (30 min-fönster) |

## Snabbstart imorgon

```bash
cd c:/DOTNET-UTB/Hackathon
claude
```

I första prompten i Claude Code:

```text
/start-hack <tema från arrangörerna>
```

Resten driver agents/skills/commands. Se `HACKATHON-PLAYBOOK.md` för minut-för-minut-flöde.
