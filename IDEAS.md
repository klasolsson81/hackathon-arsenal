# IDEAS — Hackathon-idébank

> 8 idéer förvalda för Klas's stack (.NET 8 Clean Arch + React/Vite/shadcn) och vinst-optimerade för 6h-hackathon med okänt tema. Sortering: total score (genomförbarhet × story × demo-effekt × wow). Topp-3 markerade med **★**.

> **Hur planner använder den här filen:** läs in alla 8, filtrera mot dagens tema, lyft fram de som passar, fyll på/svara med 3 ranked på `/start-hack`. Om temat tvingar fram en ny idé som inte finns här: invent on the spot men flagga "ej pre-validerad".

---

## ★ 1. ResumeRadar — AI-driven CV-feedback i realtid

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

## ★ 2. StudyBuddy — Pluggkompis med spaced repetition + AI-quiz

**Total score: 21/25**

| Theme fit | Demo wow | Feasibility (4h) | Story | Sponsor |
|---|---|---|---|---|
| 5 | 4 | 4 | 5 | 3 |

**Pitch:** "Klistra in dina föreläsningsanteckningar — få automatiskt genererade flashcards och quiz, schemalagda för imorgon, nästa vecka, om en månad. Du pluggar smartare, inte hårdare."

**Kärnfeature:** Notes-input (textarea) → AI eller regelbaserad nyckelord-extrahering → flashcards genereras → quiz-mode (klicka rätt svar av 4) → spaced-repetition-schemaläggare ("nästa övning: imorgon 16:00").

**Wow-moment:** Anteckningar fyller en sida → klick på "Skapa quiz" → kort flippar fram en åt gången, du svarar, system räknar ut när du ska se kortet igen baserat på SM-2-algoritmen. Synlig "ditt nästa pluggpass: imorgon 16:32" som klimax.

**Sponsor-fit:** EdTech-sponsorer (om sådana finns), Microsoft Learn, Anthropic/OpenAI för quiz-generation.

**Risk:** Medium — quiz-generation måste se intelligent ut. Fallback: pre-seedade exempel-quiz för demo.

**Tech-skiss:** `Note`, `Card`, `Review` entiteter. SM-2-algoritmen i Domain-layer (`Card.NextReview()`). UI: shadcn-baserad flashcard med flip-animation, kalender-vy för schema.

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
- **#1 ResumeRadar** — story (Klas är själv jobbsökare), jury relaterar (alla har sökt jobb), wow är synligt på 5 sekunder, fallback till regelbaserad matcher om AI inte är tillgängligt = lägst risk
- **#2 StudyBuddy** — story (vi är på en utbildningsinstitution), domän som juryn känner, mätbart värde ("plugga 30 % mindre tid")
- **#3 SafeWalk** — högsta wow per minut, två-fönsters-demo är aktiv, story är emotionellt stark

Om temat **starkt** drar mot något specifikt (t.ex. "framtidens vård"), invent on the spot enligt principerna ovan istället för att tvinga in en av dessa.
