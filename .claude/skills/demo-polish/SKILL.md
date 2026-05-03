---
name: demo-polish
description: >
  Final-hour hackathon polish — README, screenshots, 3-minute pitch script,
  demo data sanity check, story arc. Use at ~14:00 when core features are
  complete and we're 60 minutes from demo. Output: README.md ready to
  show jury, list of screenshots to take, scripted pitch Klas can read.
  Triggers on /demo-prep, "demo prep", "vi ska göra klart inför demo".
---

# Demo polish — sista timmen före presentation

This is the highest-leverage hour of the hackathon. The product matters; the *story* and *demo flow* decide who wins. A working ugly app with a killer 3-minute story beats a beautiful app that fumbles the demo.

## Sequence (run in order, ~45 minutes total)

### 1. Demo data sanity check (~5 min)

- Open the app fresh (`dotnet run` + `npm run dev`)
- Verify seed data shows up — empty screens kill demos
- Verify the **wow-moment** (from SPEC.md §7) actually wows when you click through it
- If a feature is half-broken: **cut it from the demo flow**. A clean 3-feature demo > a buggy 5-feature one.

### 2. README.md (~10 min)

Write `README.md` at repo root using this template. Jury and onlookers read this when they land on the GitHub repo.

```markdown
# <Project name>

> <One-sentence pitch from SPEC.md.>

![Screenshot](docs/screenshot-hero.png)

## Vad är det här?

<2–3 sentences. The problem you're solving and who it's for. No marketing fluff — be specific. Real users, real situation.>

## Demo (3 min)

1. **<Step 1>** — <what jury sees, what's the click>
2. **<Step 2>** — <next interaction>
3. **<Wow-moment>** — <the climax>

## Tekniskt

- **Backend:** .NET 8, Clean Architecture (Domain / Application / Infrastructure / Api), CQRS via Mediator.SourceGenerator, FluentValidation, EF Core 8 + SQLite
- **Frontend:** React 18 + Vite + TypeScript + Tailwind + shadcn/ui + TanStack Query
- **Tester:** xUnit + FluentAssertions + Moq

## Köra lokalt

```bash
# Backend
cd src/<Project>.Api
dotnet run

# Frontend (i annan terminal)
cd web/<project>-web
npm install
npm run dev
```

API på `http://localhost:5050/swagger`, web på `http://localhost:5173`.

## Hackathon

Byggt på 6 timmar under <hackathon-namn> 2026-05-04 av <namn>. Tema: <tema>.

## Licens

MIT
```

> **Tip:** byt ut `<Project name>` med something memorable — single-word eller två-ords-namn fungerar bäst för demo. "JobMatch" funkar, "Job-Application-Tracking-Platform" gör det inte.

### 3. Screenshots (~10 min)

Ta 3–5 screenshots och spara under `docs/`:
- `docs/screenshot-hero.png` — den mest visuella sidan, används i README header
- `docs/screenshot-flow-1.png` t.o.m. `docs/screenshot-flow-3.png` — demo-flödets steg

Kommandon (Windows):
```bash
# Använd Win+Shift+S för manuell capture, eller installera Playwright och skripta:
# cd web/<project>-web && npx playwright install chromium
# Skapa scripts/screenshot.mjs (se nedan)

mkdir -p docs
```

Snabb Playwright-skript-mall (`web/<project>-web/scripts/screenshot.mjs`):
```js
import { chromium } from 'playwright'

const shots = [
  { url: 'http://localhost:5173/', file: 'docs/screenshot-hero.png' },
  { url: 'http://localhost:5173/<resource>', file: 'docs/screenshot-flow-1.png' },
]

const browser = await chromium.launch()
const page = await browser.newPage({ viewport: { width: 1440, height: 900 } })
for (const { url, file } of shots) {
  await page.goto(url)
  await page.waitForLoadState('networkidle')
  await page.screenshot({ path: `../../${file}`, fullPage: false })
}
await browser.close()
```

Skip Playwright om det blir krångel; Win+Shift+S räcker.

### 4. Pitch-script (3 minuter) — `~10 min att skriva`

Spara som `PITCH.md` (gitignore om du inte vill committa). Klas läser/övar på det tre gånger.

```markdown
# 3-minuters pitch — <Project name>

## 0:00–0:30 — Hooken
> "<Öppningsmening som etablerar problemet på ett relaterbart sätt.>
>  <Konkret exempel — siffra eller anekdot. Ingen 'AI revolutionerar...'-floskel.>
>  Det är där <Project name> kommer in."

## 0:30–1:30 — Demo
> *Klicka:* gå till startsidan
> "Här är <vad>. Som ni ser..."
>
> *Klicka:* trigga huvudfeaturen
> "När jag <handling>, så <reaktion> — i realtid / direkt / utan extra klick."
>
> *Klicka:* visa wow-moment
> "Och det här är där det blir intressant: <wow>."

## 1:30–2:30 — Tekniskt + arkitektur
> "Bakom det här ligger en .NET 8 Clean Architecture-lösning med CQRS via
>  Mediator. Frontend är React + Tailwind. Allt körs lokalt — ni kan dra
>  ner repot och starta det själva på två kommandon.
>  Vi har xx tester på Application-lagret och full lager-isolation.
>  <Eventuellt: AI-feature beskrivs här — vilken modell, var den anropas, varför just där.>"

## 2:30–3:00 — Avslutning + uppmaning
> "Vi byggde det här på 6 timmar. Det är inte komplett, men kärnan funkar
>  och visar konceptet. Med en vecka till skulle vi <ett tydligt nästa steg>.
>  Tack."
```

### 5. Final smoke run (~5 min)

Kör hela demo-flödet en gång till från terminal-start:
1. Stäng allt
2. `cd src/<Project>.Api && dotnet run` (notera porten den startar på)
3. `cd web/<project>-web && npm run dev`
4. Öppna webben, gå igenom 1–2–3-stegen från pitch
5. Notera tider — ska du vara under 3 min? Klipp annars.

### 6. Backup-plan (~5 min)

- **Skapa en backup-branch:** `git checkout -b pre-demo-rollback && git push -u origin pre-demo-rollback`
- **Spela in en 30-sekunders skärm-capture** av wow-momentet (Xbox Game Bar, Win+G, eller OBS) — om något kraschar live, fall back till video
- **Spara skärmdump** av huvud-skärmen i fall webben crashar mid-pitch

## Anti-patterns under sista timmen

- ❌ Lägg till nya features 30 min före demo — det finns ingen tid att fixa det som går sönder
- ❌ Refaktorering — ingen jury bryr sig om koden under demon
- ❌ "Vi behöver bara fixa den här lilla buggen" — varje 'liten' fix är 30 min
- ❌ Försök göra demon på en ny dator / annan miljö — kör på samma laptop du jobbat på hela dagen
- ❌ Slå på "production mode" / `npm run build` precis innan demo — kör dev-mode, det är mer förlåtande
- ❌ Glöm att stänga av notiser (Slack, Discord, email) — peinligt mid-pitch
- ❌ Försök memorera pitchen — läs från PITCH.md är OK och ser proffsigt ut

## Tre saker som vinner demos

1. **Visa, prata inte.** Klick på något → något händer på skärmen.
2. **Säg en konkret siffra eller anekdot.** "Klas använde 9 timmar i veckan att leta jobb" > "många spenderar mycket tid".
3. **Avsluta med en tydlig nästa-steg-mening.** Visar att du tänkt vidare än hacket.
