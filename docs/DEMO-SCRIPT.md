# StudyBuddy v2 — Demo Script (juryn, 3 min)

**Total tid:** 2 min 40 sek (20 sek buffer till 3 min)
**Förberedelse:** Chrome fullskärm, notifikationer av, Slack stängt, Scalar-docs-flik öppen som backup.
**Reset görs INNAN juryn sätter sig** — se steg 0.

---

## Pitch-anteckningar (memorera dessa)

Öppning (sägs medan sidan laddas):
> "Jag heter Klas. Jag är 44 och omskolar mig till .NET-utvecklare här på NBI.
> Varje vecka får jag nytt material från Learnpoint — PDF:er, videos, GitHub-repos — spritt överallt.
> Jag vet inte vad jag faktiskt kan inför tentan.
> Det här är verktyget jag önskade att jag haft dag ett."

Kärndemo:
- Under materialsteg: *"Klipper och klistrar ur Learnpoint — precis som jag gör varje vecka."*
- Under AI-väntan: *"Åtta sekunder."* — tyst, låt animationen tala.
- Vid felsvaret: *"Det där förstod jag inte. Men nu fattar jag varför."*
- Vid stats-strip: *"Exakt vad jag ska repetera ikväll."*
- Vid readiness-badge: *"Det är det här som är poängen — du VET när du är redo."*

Avslutning (sägs medan kurslistan visas):
> "Som körkortsteorin — du kör teoriprov tills du klarar det.
> Precis det här är, fast för det vi lär oss i klassrummet.
> Nästa steg: PDF-upload direkt från Learnpoint, video-transkribering för föreläsningar, och en lärar-vy så lärarna ser vilka koncept hela klassen fastnar på.
> Jag byggde det jag själv behövde. Tack."

---

## Steg-för-steg

### 0. Reset — görs INNAN juryn sätter sig (0 sek, ej under demo)
- **Åtgärd:** Öppna Scalar-docs (`http://localhost:5000/scalar/v1`), kör `POST /api/demo/reset`
- **Resultat:** Ren DB. Den seedade kursen "ASP.NET Core Web API" finns — med mastery 85% och streak 6 (= "redo för tentan").
- **Verifiera:** Gå till appen, se att kurslistan visar exakt en kurs med grön "Redo"-badge.

---

### 1. Öppningsreplik + startsida (0:00–0:20) — 20 sek
- **Vad:** Kurslistan visas. En kurs: "ASP.NET Core Web API" med grön "Redo"-badge och 85% mastery.
- **Säg:** Öppningsrepliken ovan medan sidan laddas.
- **Klick:** Inga — låt sidan vara bakgrund.

---

### 2. Skapa ny kurs (0:20–0:32) — 12 sek
- **Klick:** "Ny kurs" (eller "+ Lägg till kurs")
- **Skriv:** `React med TypeScript`
- **Klick:** "Skapa"
- **Resultat:** Ny kurs skapad, navigerar in i kursvyn. Progress-bar: 0%.
- **Säg:** *"Veckans kurs är inlagd."*

---

### 3. Lägg till material — klistra in text (0:32–0:50) — 18 sek
- **Klick:** "Lägg till material" → Text-fliken är aktiv
- **Klistra in** (förbered i clipboard):
  ```
  useEffect är en React Hook som hanterar sidoeffekter i funktionskomponenter.
  Den körs efter att komponenten renderats och kan användas för datahämtning,
  prenumerationer och DOM-manipulationer. useEffect tar två argument: en callback-
  funktion och en dependency array. Om dependency array är tom körs effekten bara
  en gång vid mount. Om den utelämnas körs effekten efter varje render. Cleanup-
  funktionen som returneras från callback körs vid unmount eller innan nästa effekt.
  Vanliga misstag: att glömma städa upp event listeners, eller att skapa oändliga
  render-loopar genom att uppdatera state som är listad som dependency.
  ```
- **Klick:** "Generera quiz"
- **Säg:** *"Klipper och klistrar ur Learnpoint — precis som jag gör varje vecka."*

---

### 4. AI genererar quiz (0:50–0:58) — 8 sek
- **Vad:** Laddningsindikator → frågor flippar upp (5–8 stycken)
- **Säg:** *"Åtta sekunder."* — tyst, låt animationen tala.
- **Visar:** "8 frågor genererade" (eller antal frågor i quizlistan)

---

### 5. Starta quiz (0:58–1:05) — 7 sek
- **Klick:** "Starta quiz"
- **Resultat:** Fråga 1 visas med 4 svarsalternativ. Progress-bar: 0%.
- **Säg:** *"Dags att testa vad jag faktiskt kan."*

---

### 6. Fråga 1 — rätt svar (1:05–1:18) — 13 sek
- **Klick:** Rätt svarsalternativ
- **Resultat:** Grön feedback. Förklaring visas. Progress-bar hoppar till ~33%.
- **Säg:** *"Det visste jag. Progress-baren rör sig."*

---

### 7. Fråga 2 — fel svar + "Förklara enklare" (1:18–1:42) — 24 sek
- **Klick:** Fel svarsalternativ (välj medvetet fel)
- **Resultat:** Röd feedback. Rätt svar markeras. Förklaring visas.
- **Klick:** "Förklara enklare"-knappen
- **Resultat:** AI genererar kortare, enklare förklaring inline (3–5 sek)
- **Säg:** *"Det där förstod jag inte. Men nu fattar jag varför jag hade fel."*

---

### 8. Fråga 3 — rätt svar (1:42–1:55) — 13 sek
- **Klick:** Rätt svarsalternativ
- **Resultat:** Grön feedback. Progress-bar: ~67%.
- **Säg:** *"Exakt vad jag ska repetera ikväll."*

---

### 9. Tillbaka till Mina kurser (1:55–2:02) — 7 sek
- **Klick:** Tillbaka-knapp eller "Mina kurser" i navigationen
- **Klick:** Avbryt quiz (om dialogen visas — bekräfta avbryt)
- **Resultat:** Kurslistan visas.

---

### 10. Stats-strip / uppdaterade siffror (2:02–2:12) — 10 sek
- **Vad:** React-kursen visar uppdaterad progress (2/3 rätt, ~67% mastery, status: "fortsätt plugga")
- **Säg:** *"Exakt vad som fattas — inte en känsla, ett tal."*
- **Peka på:** Progress-baren och mastery-siffran på React-kursen.

---

### 11. ASP.NET-kursen — "Redo för tentan"-badge (2:12–2:28) — 16 sek
- **Peka på:** "ASP.NET Core Web API" med grön "Redo"-badge och 85% mastery.
- **Säg:** *"Det är det här som är poängen — du VET när du är redo."*
- **Klick:** Klicka in på ASP.NET-kursen
- **Resultat:** Detaljvy med readiness-verdict: "Redo" + streak-räknare + "85% mastery".

---

### 12. Avslutningsreplik (2:28–2:45) — 17 sek
- **Vad:** Stå kvar på completion-vyn eller navigera tillbaka till kurslistan.
- **Säg:** Avslutningsrepliken ovan (körkortsliknelsen + roadmap + tack).

---

## Tidssummering

| Steg | Beskrivning | Tid |
|---|---|---|
| 0 | Reset (förhandlat) | — |
| 1 | Öppningsreplik + startsida | 0:00–0:20 |
| 2 | Skapa kurs | 0:20–0:32 |
| 3 | Lägg till material | 0:32–0:50 |
| 4 | AI genererar | 0:50–0:58 |
| 5 | Starta quiz | 0:58–1:05 |
| 6 | Fråga 1 — rätt | 1:05–1:18 |
| 7 | Fråga 2 — fel + förklara | 1:18–1:42 |
| 8 | Fråga 3 — rätt | 1:42–1:55 |
| 9 | Tillbaka till kurslistan | 1:55–2:02 |
| 10 | Stats-strip | 2:02–2:12 |
| 11 | ASP.NET badge + detaljvy | 2:12–2:28 |
| 12 | Avslutningsreplik | 2:28–2:45 |
| **Total** | | **2:45** |

---

## Säkerhetsnät

| Problem | Åtgärd |
|---|---|
| AI svarar inte / timeout | Fortsätt — FallbackQuizGenerator ger 8 frågor automatiskt. Säg ingenting om fördröjningen. |
| "Förklara enklare" tar >5 sek | Klicka bort förklaringen och gå vidare till nästa fråga. Hoppa meningen om förklaring. |
| React-kursen skapas inte (nätverksfel) | Hoppa steg 2–10. Gå direkt till ASP.NET-kursen. Säg: "Vi kör på den här kursen istället." |
| Progress-baren uppdateras inte | Refresha sidan — state ligger i DB, inga data förloras. |
| Sidan kraschar helt | Kör `POST /api/demo/reset` via Scalar-docs-fliken. Gå till ASP.NET-kursen direkt, starta quiz därifrån. |
| Allt kraschar | Öppna backup-inspelning. Presentera API-dokumentationen i Scalar-docs och förklara arkitekturen istället. |
| Animationer hackar | Byt till Scalar-docs. Kör `POST /api/courses/{id}/attempts` live i UI:t och visa JSON-svaret direkt — "koden bakom". |

**Nödscript om du bara kan visa ASP.NET-kursen:**
1. Visa kurslistan med "Redo"-badge — 10 sek
2. Klicka in, visa readiness-verdict — 10 sek
3. Förklara arkitekturen muntligt: Clean Architecture, 4 lager, AI-pipeline — 40 sek
4. Avslutningsreplik — 20 sek

---

## Förberedelser innan demo

- [ ] `POST /api/demo/reset` körts via Scalar-docs
- [ ] Verifiera: kurslistan visar ASP.NET-kursen med grön badge
- [ ] Clipboard förberett med useEffect-texten ovan
- [ ] Chrome fullskärm, zoom 100–110%
- [ ] Scalar-docs öppen i annan flik
- [ ] Notifikationer av (Windows + Chrome)
- [ ] Slack/Teams stängt
- [ ] Öppningsreplik övad minst en gång högt
- [ ] Avslutningsreplik övad (körkortsliknelsen + roadmap)
