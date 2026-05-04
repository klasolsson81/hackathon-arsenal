# IDEAS — Hackathon-idébank

> 8 idéer förvalda för Klas's stack (.NET 8 Clean Arch + React/Vite/shadcn) och vinst-optimerade för 6h-hackathon med okänt tema. Sortering: total score (genomförbarhet × story × demo-effekt × wow). Topp-3 markerade med **★**.

> **Hur planner använder den här filen:** läs in alla 8, filtrera mot dagens tema, lyft fram de som passar, fyll på/svara med 3 ranked på `/start-hack`. Om temat tvingar fram en ny idé som inte finns här: invent on the spot men flagga "ej pre-validerad".

---

## ★ 1. StudyBuddy v2 — AI-genererad pluggplan och quiz från ditt kursmaterial

**Total score: 23/25**

| Theme fit | Demo wow | Feasibility (4h) | Story | Sponsor |
|---|---|---|---|---|
| 5 | 5 | 4 | 5 | 4 |

**Pitch:** "Jag är 44, omskolar mig till .NET-utvecklare. Varje vecka kommer material från Learnpoint — PDF:er, videos, YouTube-länkar, GitHub-repos — spritt överallt. Jag vet inte vad jag faktiskt kan inför tentan. StudyBuddy tar allt mitt material, sammanställer det per kurs, och ger mig en konkret pluggplan med quiz tills jag kan stoffet. Som körkortsteorin — du vet exakt när du är redo."

**Story-vinkel:** Klas är användaren. Inte "vi byggde åt studenter", utan "jag byggde det jag själv behöver". Det här är pitchens guldnyckel — en 44-åring som omskolar sig och bygger exakt det verktyg han saknar. Juryn kan inte ifrågasätta relevansen.

**MVP (måste vara klart, prioriterad ordning):**
1. Text/PDF-input → AI extraherar nyckelkoncept → genererar 5–10 quiz-frågor (90 min)
2. Quiz-flödet med direkt feedback per fråga (60 min)
3. Progress-bar per "kurs" — visar "du kan X% av materialet" (30 min)
4. Inkrementellt material — lägg till mer PDF/text till befintlig kurs (45 min)
5. "Förklara enklare"-knapp på fel-svar (30 min)

**Stretch (om tid finns, prioriterad ordning):**
6. Slutbetyg / "redo för tentan"-vy med streak och stats (30 min)
7. YouTube-länk → hämta transcript via youtube-transcript-api → samma pipeline (90 min)
8. GitHub repo-länk → klon README + .md-filer → samma pipeline (60 min)
9. Video-upload → Whisper-transkribering → samma pipeline (3h+, riktig stretch)

> **Disciplinregel:** Prioriterad ordning är låst. Fastnar man 30 min på en feature → hoppa till nästa. Aldrig "bara 10 min till". Klockan är drottningen.

**Wow-moment:** Klistra in en sida text → 8 sekunder senare flippar första quiz-kortet upp → svara → progress-bar fyller 12% → "Nästa kapitel: imorgon kl 16:00 enligt SM-2"

**Tech-skiss:**
- Domain: `Course`, `Material` (typ: PDF/Text/YouTube/GitHub/Video), `Concept`, `Quiz`, `Question`, `Attempt`, `MasteryScore`
- AI-call: Anthropic eller OpenAI för concept-extraction + quiz-generation
- Fallback om AI-API saknas: hårdkodade quiz för en seedad demo-kurs (kallas "demokurs: ASP.NET Core Web API" — pre-laddad i seedern)
- Frontend: shadcn-baserad. Quiz-kort med flip-animation. Progress-bar prominent uppe.

**Risk:** Medium. AI-quality på quiz-generation bär halva demon. Pre-seeda en demo-kurs som backup.

---

## ★ 2. ResumeRadar — AI-driven CV-feedback i realtid

**Total score: 22/25**

| Theme fit | Demo wow | Feasibility (4h) | Story | Sponsor |
|---|---|---|---|---|
| 4 | 5 | 5 | 5 | 3 |

**Pitch:** "Klistra in ditt CV, välj jobbannons från en lista, få konkret förbättringsfeedback på 5 sekunder med utvalda meningar markerade och nya förslag genererade."

**Kärnfeature:** Drag-and-drop CV (PDF text-extract eller plain text) + jobbannons från seedade exempel → AI-call (om tillgängligt) eller regelbaserad matcher → diff-visualisering med röd/grön för "ta bort / lägg till".

**Wow-moment:** Live diff på CV-textet medan AI strömmar förslag. Visualisering där matched skills lyser upp i grönt och saknade skills i rött bredvid jobbannonsen.

**Sponsor-fit:** Vilket AI-API som helst (OpenAI, Anthropic, lokal Ollama om internet är svajigt). Stark passform mot rekryterings-/HR-sponsor.

**Risk:** Låg — fallback till regelbaserad matcher utan AI om API-key saknas/är svår att skaffa.

**Tech-skiss:** `Resume`, `JobAd`, `MatchAnalysis` entiteter. Endpoints: POST `/api/resumes`, POST `/api/match`. UI: 2-kolumns layout, vänster CV-textarea, höger jobbannons + match-resultat med animerad reveal.

---

## ★ 3. SafeWalk — Kompis-tracking på spårbar promenad hem

**Total score: 20/25**

| Theme fit | Demo wow | Feasibility (4h) | Story | Sponsor |
|---|---|---|---|---|
| 4 | 5 | 4 | 5 | 2 |

**Pitch:** "Du går hem från en kvällsfest. Du startar en SafeWalk: din kompis ser din position i realtid på en karta. När du kommer hem trycker du 'Hemma' — annars går larmet efter 30 minuter."

**Kärnfeature:** Browser-Geolocation API → SignalR hub som broadcastar position till "watchers" → Leaflet-karta med live-marker → "panic"-knapp + "hemma säkert"-knapp + auto-timeout.

**Wow-moment:** Två fönster sida-vid-sida i demon: vänster = "walker" (Klas), höger = "watcher" (jurymedlem). Klas flyttar musen över en simulerad karta → markern på höger sida följer i realtid. Klas trycker "panic" → larm-animation på höger sida.

**Sponsor-fit:** Säkerhets-/välmående-sponsorer. Demo-vänligt budskap som juryn relaterar till.

**Risk:** Medium — SignalR + Leaflet på 4h kräver disciplin. Geolocation kan fakeas i demo med klick på karta.

**Tech-skiss:** `Walk`, `WalkUpdate`, `Watcher` entiteter. SignalR `WalkHub`. Leaflet med custom markers. .NET-bakänden hanterar bara persistens + broadcast — själva real-time:n är SignalR-magi.

---

## 4. PocketCommittee — AI-driven beslutsstöd

**Total score: 19/25**

| Theme fit | Demo wow | Feasibility (4h) | Story | Sponsor |
|---|---|---|---|---|
| 4 | 4 | 4 | 4 | 3 |

**Pitch:** "Du står inför ett livsval. Beskriv det. Få fyra AI-personas argumentera olika perspektiv — Pragmatikern, Drömmaren, Riskvärderaren, Långsiktstänkaren — och se sammanfattningen av deras 'omröstning'."

**Kärnfeature:** Textarea för dilemma → POST → AI genererar 4 svar med olika "system prompts" → presenterar dem som chatt-bubblor från fyra avatarer → slutsats: "3 av 4 rekommenderar X".

**Wow-moment:** Visualization med 4 cards som streamar svar parallellt. Animering där varje persona "tänker..." → svaret tonar in.

**Sponsor-fit:** AI-sponsorer.

**Risk:** Medium-Hög — kvaliteten på AI-svaren bär hela demon. Behöver bra system prompts.

**Tech-skiss:** En endpoint, fyra parallella AI-anrop, streamad respons. Domain är minimal — det här är 80% prompt engineering.

---

## 5. LokalLänken — Samarbetstavla för bostadsområde

**Total score: 18/25**

| Theme fit | Demo wow | Feasibility (4h) | Story | Sponsor |
|---|---|---|---|---|
| 5 | 3 | 5 | 4 | 1 |

**Pitch:** "Anslagstavlan för ditt kvarter, digitalt. 'Lånar du min borr i 30 min?', 'Behöver hjälp med att flytta soffa', 'Har en burktomat över'. Geo-baserad inom 500 m, ingen central kontroll, kvarteret hjälper kvarteret."

**Kärnfeature:** Posts feed med kategori (lån/byte/hjälp/info), avstånd från användare visas, kommentarer på inlägg.

**Wow-moment:** Karta-vy där alla aktiva poster visas som pins — klicka pin för att se post. Filter på avstånd-slider (500m / 1km / 2km).

**Sponsor-fit:** Lokala sponsorer, hållbarhets-sponsorer.

**Risk:** Låg — CRUD med karta är välkänt. Mindre wow per minut än andra.

**Tech-skiss:** `Post`, `Comment`, geo-fält (lat/lng). Leaflet för karta. Klassisk feed-app med twist via geo-filter.

---

## 6. CodeReviewBuddy — Statisk kodanalys-kompanjon

**Total score: 18/25**

| Theme fit | Demo wow | Feasibility (4h) | Story | Sponsor |
|---|---|---|---|---|
| 3 | 4 | 4 | 4 | 3 |

**Pitch:** "Klistra in din kod, få omedelbar review med kommentarer på rad — code smells, säkerhetsrisker, prestandaval — som om en senior kollega satt bredvid dig."

**Kärnfeature:** Code editor (Monaco) i UI → POST kod till backend → AI-call med "you are a senior code reviewer"-prompt → JSON med {line, severity, message} → render som GitHub-style review-comments inline.

**Wow-moment:** Klistra in en buggig 30-radig funktion → 5 sekunder senare har 6 rader gula/röda markeringar med tooltips som förklarar problemet.

**Sponsor-fit:** AI-sponsorer, dev-tool-sponsorer (JetBrains, GitHub).

**Risk:** Medium — kvalitet på review beror på AI. Fallback: regex-baserade rules för common smells.

**Tech-skiss:** Monaco-editor i React. Backend-handler tar string + language → returnerar `Review[]`. AI eller regelbaserad.

---

## 7. EkoSpegeln — Carbon footprint-tracker för dagens val

**Total score: 17/25**

| Theme fit | Demo wow | Feasibility (4h) | Story | Sponsor |
|---|---|---|---|---|
| 5 | 3 | 5 | 3 | 1 |

**Pitch:** "Logga vad du köpt, ätit, transporterat dig med — se din CO2 för dagen, veckan, månaden. Få en personlig insikt ('din pendling = X% av din total') och en spelifierad utmaning."

**Kärnfeature:** Quick-add knappar (köpt kaffe, åkt bil 5 km, ät vegetarisk middag) → inläggning i logg → daglig sammanställning + jämförelse med snitt.

**Wow-moment:** Stacked bar-chart som visar dagens CO2-fördelning per kategori, med animation när nytt val läggs till. Streaks ("3 dagar i rad under 5 kg CO2").

**Sponsor-fit:** Hållbarhets-sponsorer. Stark om temat är miljö.

**Risk:** Låg — datamodellen är trivial, visualisering är där tiden går.

**Tech-skiss:** `EmissionEntry`, `EmissionCategory` med fast factor-tabell. Recharts för visualisering. Seedade kategorier med svenska namn.

---

## 8. PulsBoard — Realtids-omröstning för möten

**Total score: 17/25**

| Theme fit | Demo wow | Feasibility (4h) | Story | Sponsor |
|---|---|---|---|---|
| 3 | 5 | 4 | 3 | 2 |

**Pitch:** "Som ett möte? Skapa en puls-fråga, dela QR-kod, alla i rummet svarar i realtid på sin telefon. Resultatet uppdateras live på storskärmen. Du ser varje röst landa, en efter en."

**Kärnfeature:** Skapa fråga (multiple choice, slider eller free text) → QR-kod → mobilvy där deltagare röstar → SignalR-broadcast till storskärmsvy med live-bar-chart.

**Wow-moment:** Två fönster i demon. Klas öppnar QR på sitt webbläsarfönster, scannar med telefon, röstar — bar-chart hoppar i realtid på det första fönstret. Juryn kan testa själva med sin telefon!

**Sponsor-fit:** Mötes-/produktivitetssponsorer.

**Risk:** Medium — SignalR + QR-generation. QR kan vara hardcoded i demo.

**Tech-skiss:** `Poll`, `Choice`, `Vote` entiteter. SignalR `PollHub`. `qrcode`-paket (npm) för QR. Recharts eller hand-rullad SVG för bar-chart.

---

## Hur jag valde och rangordnade

**Filtreringskriterier:**
- Bygger på den valda stacken utan exotiska beroenden — inga 3D-engines, inga ML-modeller som måste tränas, ingen native mobilkod
- Wow-momentet är **interaktivt** — juryn kan klicka, inte bara titta
- AI-feature där den är meningsfull (#1, #4, #6), inte påklistrad
- Realtid där den driver wow (#3, #8) via SignalR
- Story-styrka — "vi byggde X för Y som tjänar Z" snarare än "vi byggde en cool demo"

**Anti-patterns medvetet undvikna:**
- "AI todo-list" — för generic
- Idéer som kräver tredjepartsdata med osäker/långsam tillgänglighet
- Idéer där demon är "titta på den här rapporten" — passiva demos vinner inte
- Idéer som behöver autentisering för att vara meningsfulla — auth är timer-sänka

**Top-3-resonemanget:**
- **#1 StudyBuddy v2** — story-vinkeln (Klas är själv användaren — 44, omskolar sig, känner problemet i magen) gör pitchen omöjlig att fejka — det märks. Juryn på NBI Handelsakademin förstår omedelbart värdet. AI-quiz-pipeline är konkret och imponerande på 8 sekunder.
- **#2 ResumeRadar** — story (Klas är själv jobbsökare), jury relaterar (alla har sökt jobb), wow är synligt på 5 sekunder, fallback till regelbaserad matcher om AI inte är tillgängligt = lägst risk
- **#3 SafeWalk** — högsta wow per minut, två-fönsters-demo är aktiv, story är emotionellt stark

> **Anpassningsnot:** StudyBuddy fungerar för många teman: utbildning, livslångt lärande, framtidens arbete, AI för gott, tillgänglighet, produktivitet. Om temat är t.ex. "klimat" eller "vård" — pivot till ResumeRadar eller SafeWalk istället. Ingen idé tvingas in.

Om temat **starkt** drar mot något specifikt (t.ex. "framtidens vård"), invent on the spot enligt principerna ovan istället för att tvinga in en av dessa.
