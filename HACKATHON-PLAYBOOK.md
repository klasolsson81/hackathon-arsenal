# HACKATHON-PLAYBOOK

> Stridsplan för **NBI Handelsakademin Göteborg, 2026-05-04, 09:00–15:00**.
> Demo + jury 15:00–15:50.
> 
> Skriven kvällen innan av Klas + Claude. Alla tider är riktmärken — gör det som krävs för att hinna.

## Snabbstart 09:00

```powershell
cd c:\DOTNET-UTB\Hackathon
claude
```

Första prompten i Claude Code:

```
/start-hack <tema från arrangörerna>
```

Resten driver agents/skills/commands. Behöver inget annat verktyg vara öppet — Claude Code, terminal och webbläsare räcker.

---

## Tidslinje (minut för minut)

### 09:00–09:30 — Samling, presentation, tema (30 min)

| Tid | Vad | Verktyg |
|---|---|---|
| 09:00 | Arrangörerna avslöjar tema | Anteckningsblock |
| 09:10 | `/start-hack <tema>` → planner ger 3 idéer | Claude Code |
| 09:20 | Klas väljer idé → planner skriver `SPEC.md` | Claude Code |
| 09:30 | SPEC.md läst igenom + commitad | Terminal |

**Mål:** vid 09:30 finns SPEC.md med pitch + MVP-scope + demo flow + risk register.

**Fail-state:** om planner och Klas inte kommer överens på en idé inom 15 min — välj **★ recommended** och kör. Indecision är dyrare än fel idé.

### 09:30–10:15 — Design + mockup + scaffold (parallellt) (45 min)

| Tid | Vad | Verktyg |
|---|---|---|
| 09:30 | `/design` → architect skriver `SPEC.md` + `ARCHITECTURE.md` | Claude Code |
| 09:45 | ARCHITECTURE.md godkänd av Klas | (manuell läsning) |
| 09:45 | `/mockup` → CC ger Claude Design-prompt | Claude Code |
| 09:46 | Klas öppnar claude.ai/design, klistrar prompt, itererar | Webbläsare |
| 09:46 | PARALLELLT: `/scaffold` körs i CC | Claude Code + terminal |
| 09:55 | Klas exporterar mockup till `docs/design-reference/` | Webbläsare |
| 09:56 | `gh repo create` (privat) + initial commit + push | Terminal |
| 10:05 | Smoke test: `dotnet build` ✓, `npm run dev` ✓, swagger laddar | Browser |
| 10:15 | Allt klart för `/implement` | — |

**Mål:** vid 10:15 finns en grön repo på GitHub med tom-men-fungerande backend + frontend, och en designreferens i `docs/design-reference/` som styr UI-byggandet.

**Fail-state:** om scaffold inte är grön vid 10:15 — stoppa, fixa innan vidare. Ingenting byggs på en trasig grund.

**Parallellitets-not:** SPEC.md → ARCHITECTURE.md är sekventiellt (~15 min). Sedan kör `/mockup` (CC ger prompt på 1 min) och `/scaffold` parallellt — Klas itererar mockupen i webbläsaren medan implementer scaffoldar i CC. Båda är klara ungefär samtidigt vid 09:55–10:00.

### 10:00–11:30 — Core feature implementation (90 min)

| Tid | Vad | Verktyg |
|---|---|---|
| 10:00 | `/implement <första MVP-feature>` | Claude Code |
| 10:30 | Första feature körbar end-to-end | Browser |
| 10:30 | `/review` (avstämning, push-fönster öppnas) | Claude Code |
| 10:30 | `/push-it` med PR-eller-direct-push | Terminal |
| 10:35 | `/implement <andra MVP-feature>` | Claude Code |
| 11:15 | Andra feature körbar | Browser |
| 11:15 | `/implement <tredje MVP-feature>` (om tid) | Claude Code |
| 11:30 | `/review` (status-koll) | Claude Code |

**Mål:** vid 11:30 är minst 2 av 3 MVP-features körbara. Wow-momentet ska vara minst skissat.

**Fail-state:** om vi är efter schema vid 11:30 — cut den tredje MVP-featuren. Se "Cut-strategin" nedan.

### 11:30–11:45 — Avstämning (15 min)

- Kör `/review` om du inte just gjort det
- Bedöm: ligger vi på schema mot 14:00-deadline? Yes/no.
- Om no: vad cuttar vi från MVP? Uppdatera SPEC.md "Out of scope".
- 5 min stretch + vatten + uppdatera mental modell

### 11:45–13:00 — Lunch + ev. continue (75 min)

- Lunch ~30 min
- Resterande 45 min: vidare på MVP-features eller börja på stretch om MVP är klar
- **Inga arkitekturändringar efter lunch.** Bara feature-kod.

### 13:00–14:00 — Slutfeature + polish (60 min)

| Tid | Vad |
|---|---|
| 13:00 | Sista feature OR finputs på wow-moment |
| 13:30 | All MVP-kod körbar end-to-end |
| 13:45 | `/review` — sista pre-demo-review |
| 13:50 | `/push-it` — clean commit på `main` |
| 14:00 | Stop. Inga nya features. |

**Mål:** vid 14:00 är all kod du visar för juryn redan skriven, testad, pushad. Det enda som sker mellan 14:00 och demon är dokumentation, screenshots, pitch-övning.

### 14:00–14:45 — README, screenshots, pitch (45 min)

`/demo-prep` triggar hela polish-flödet:

| Tid | Vad |
|---|---|
| 14:00 | `/demo-prep` startar — implementer skriver README, planner skriver PITCH.md |
| 14:15 | README.md med screenshots klar |
| 14:25 | PITCH.md (3-min) klar — Klas läser igenom |
| 14:30 | Backup-branch `pre-demo-rollback` skapad och pushad |
| 14:30 | Skärm-capture-video av wow-moment med Win+G eller OBS |
| 14:35 | Klas övar pitch en gång framför spegeln |
| 14:40 | Smoke test: stäng allt, starta från noll, kör hela demo-flödet |
| 14:45 | Buffer börjar |

### 14:45–15:00 — Buffer (15 min)

- Inga nya features, inga refactors
- Bara: bug-fix på saker som gör demon ful
- Klas övar pitch en andra gång
- Vatten + toa
- Stäng Slack/Discord/email-notiser
- Gå till demo-platsen i god tid

### 15:00–15:50 — Demo + jury

- Visa, prata inte. Klick → reaktion.
- Säg en konkret siffra eller anekdot
- Avsluta med en tydlig nästa-steg-mening
- Tack.

---

## När-saker-går-fel-protokoll

### "En feature kraschar 30 min före demo"

→ **Cut den ur demo-flödet.** Demonstrera de features som faktiskt fungerar. Ärlighet med juryn ("vi siktade högre, det här hann vi göra fungerande") är bättre än en krasch live.

### "CC fastnar i en loop / svarar långsamt / verkar konfunderad"

→ `/clear`. Starta ny session. Skriv prompten igen, mer specifikt. Nämn vilken agent eller skill du vill ha aktiv.

### "Ett pre-push-gate-block stoppar mig"

→ Hooken kräver `/review` inom 30 min. Kör `/review`. Om reviewer hittar Blockers, fixa dem (eller acceptera Major efter att Klas explicit godkänner). Re-stämpel sen.

### "dotnet build fallerar med error som jag inte förstår"

→ Läs hela felmeddelandet. Sök på första raden i felet. Om fortfarande stuck efter 5 min: kör `/clear` och be implementer från noll: "build fallerar med detta felmeddelande [klistra in], gör en ren analys av rotorsaken".

### "Frontend pratar inte med backend (CORS / port-mismatch)"

→ Verifiera att Vite-proxy i `vite.config.ts` pekar på rätt port (kolla `Properties/launchSettings.json` i Api-projektet). Om CORS-fel: kontrollera `app.UseCors()` i Program.cs efter `app.Build()` men före routes.

### "Vi är två i lag och kör samma .claude/-mapp via git"

→ Ena gör `/implement` på en feature, andra på en annan, var sin branch. Båda kör `/review` på sin branch innan merge. PR för cross-review om tid finns. Pull från main innan ny `/implement`.

### "AI/LLM-feature: API-key fungerar inte"

→ Fallback till regelbaserad version som planerats i IDEAS.md för riskhantering. Demo-data fungerar lika bra som AI-data om du presenterar det rätt: "vi använde regelbaserad demo idag, AI-pluggin är ett tre-radig swap".

### "Min laptop dör / strömmen går / nätet ligger nere"

→ Allt kör localhost. Inget moln. Värsta fall: presentera från video-capture du gjorde 14:30. Det är därför vi gör den.

### "Claude Design är slö / nere"

→ Hoppa till `frontend-design`-skillen alone. Kör `/scaffold` direkt utan att vänta på mockup, låt CC bygga UI utifrån SPEC + `frontend-design`-skillens guidance. Vi förlorar ~2/10 i polish men vinner 10 minuter. Nämn för Klas: "ingen referens skapad — kör frontend-design solo".

---

## Cut-strategin (när vi är efter schema)

Prioriterad cut-ordning, från första-att-cuttas till sista:

1. **Tester på alla utom kritiska handlers** — testpyramid är inte demo-mat
2. **Tredje MVP-feature** — om SPEC.md hade 3, klipp till 2
3. **Stretch-features** — alla, så fort vi är 30 min efter schema
4. **Sekundära skärmar i frontend** — om appen har 4 sidor, demon visar bara 2
5. **Animations / transitions** — funktionalitet före glamour
6. **Wow-moments som inte fungerar** — om wow-momentet är dyrare än 30 min, byt till en "mini-wow"

**Aldrig cuttat (även när tiden är slut):**
- Clean Architecture-struktur — det är 20 min att scaffold:a, det är inte den tid vi sparar
- Wow-momentet helt — har vi ingen wow har vi ingen demo
- Pitch-övning — oövad pitch dödar bra demo

---

## Lag-arbete (om vi är fler än Klas)

- Var sin branch (`feat/<initialer>-<feature>`)
- En designar/architectear, en implementerar parallellt
- Pull från main innan varje `/implement`
- Reviewer kan delas — den som inte skrev featuren reviewar
- Merge-ordning bestäms genom kort talk-out, inte genom CC
- Ena driver demon — den som är bekvämast med pitch

---

## Verktyg du har redo

| Trigger | Action |
|---|---|
| Tema avslöjat | `/start-hack <tema>` |
| Idé vald | (planner skriver SPEC.md automatiskt) |
| SPEC.md klar | `/design` |
| ARCHITECTURE.md klar | `/scaffold` |
| Solution byggd | `/implement <feature>` |
| Före push | `/review` (eller direkt `/push-it` som kör review + push) |
| ~14:00 | `/demo-prep` |

Och under hela dagen, för spontana frågor:
- "Kolla upp X" → researcher-agenten triggas på `WebSearch`-trigger-ord
- "Designa X" → architect (read-only)
- "Skriv X" → implementer
- "Granska X" → reviewer

---

## Mental modell för dagen

> **Klockan är drottningen.** Allt annat är förhandlingsbart.
>
> **Demo > kod.** Juryn ser ett klick, inte en arkitektur.
>
> **Pragmatik > perfektion** — men aldrig pragmatik på arkitektur. Den gränsen rasar inte under tidspress.
>
> **Story > funktion.** En enkel feature med en stark berättelse vinner över en komplex feature utan poäng.
>
> **Skratta åt katastrofer.** Vi är på hackaton. Något kommer gå fel. Det är poängen.
>
> **Estetik bestäms en gång, kl 09:45.** Inte fyra gånger under dagen. Designreferensen är facit.

Lycka till imorgon.
