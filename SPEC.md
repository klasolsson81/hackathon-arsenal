# SPEC.md — StudyBuddy v2

> Skapad: 2026-05-04 09:00
> Hackathon: NBI Handelsakademin Göteborg

---

## Pitch

"Jag är 44, omskolar mig till .NET-utvecklare. Varje vecka kommer material från Learnpoint — PDF:er, text, GitHub-repos — spritt överallt. Jag vet inte vad jag faktiskt kan inför tentan. StudyBuddy tar allt mitt material, sammanställer det per kurs, och ger mig en konkret pluggplan med quiz tills jag kan stoffet. Som körkortsteorin — du vet exakt när du är redo."

**Story-vinkel:** Klas är användaren. Inte "vi byggde åt studenter" — "jag byggde det jag själv behöver."

---

## Demo flow (vad juryn ser)

1. Startsida: en kurs listad — "ASP.NET Core Web API" (pre-seedad, 0% mastery)
2. Klas klistrar in en sida text från kursmaterialet → klickar "Generera quiz"
3. 8 sekunder: AI extraherar nyckelkoncept → 8 quiz-frågor genereras
4. Quiz-flöde: en fråga i taget, fyra svarsalternativ, direkt feedback (rätt/fel + förklaring)
5. Progress-bar uppdateras per svar: "Du kan 38% av materialet"
6. Klas svarar fel på en fråga → "Förklara enklare"-knapp → enklare förklaring dyker upp
7. Kurssidan visar nu uppdaterad mastery-procent

**Total demon-tid: ~3 minuter**

---

## MVP-features (i prioriterad ordning, alla ska vara klara)

### MVP-1: Material-input + AI quiz-generation (90 min)
- Användaren kan skapa en kurs (namn)
- Användaren kan lägga till material (plain text, ev. PDF-text-extract)
- Backend anropar AI (Anthropic claude-sonnet-4-6 primärt, OpenAI gpt-4o-mini fallback)
- AI returnerar: lista med nyckelkoncept + 5–10 quiz-frågor (multiple choice, 4 alternativ, rätt svar, förklaring)
- Quiz sparas i databasen kopplat till kursen

**Fallback om inget AI-API:** hårdkodade quiz för demo-kursen "ASP.NET Core Web API" seedas i databasen vid startup.

### MVP-2: Quiz-flöde med feedback (60 min)
- Användaren startar ett quiz-session för en kurs
- En fråga visas i taget med 4 svarsalternativ
- Direkt feedback per svar: rätt/fel + förklaringstext
- Session sparas (Attempt + svar)
- Resultat-vy efter sista frågan: X/Y rätt

### MVP-3: Progress-bar per kurs (30 min)
- MasteryScore beräknas per kurs: `rätt svar totalt / totalt antal svar × 100`
- Visas på kurssidan och i quiz-flödet
- Uppdateras direkt efter varje quiz-session

### MVP-4: Inkrementellt material (45 min)
- Användaren kan lägga till fler material-bitar till en befintlig kurs
- Varje tillägg triggar AI-anrop som genererar ytterligare frågor och lägger till dem
- Befintliga frågor rörs inte

### MVP-5: "Förklara enklare"-knapp (30 min)
- På fel-svar visas "Förklara enklare"-knapp
- Klick → nytt AI-anrop med kontext (fråga + rätt svar + användarens svar) → enklare förklaring
- Svaret visas inline under originalförklaringen

---

## Out of scope (Stretch — listas men byggs inte)

6. Slutbetyg / "redo för tentan"-vy med streak och stats
7. YouTube-länk → transcript via youtube-transcript-api → samma pipeline
8. GitHub repo-länk → README + .md-filer → samma pipeline
9. Video-upload → Whisper-transkribering → samma pipeline

---

## Tech stack

- **Backend:** .NET 8, Clean Architecture (Domain / Application / Infrastructure / Api)
- **CQRS:** Mediator.SourceGenerator
- **Validering:** FluentValidation
- **ORM:** EF Core 8, SQLite (`Data Source=app.db`)
- **AI:** Anthropic SDK (claude-sonnet-4-6) — fallback: seedad demo-data
- **Frontend:** React + Vite + TypeScript + Tailwind + shadcn/ui + TanStack Query
- **Tester:** xUnit + FluentAssertions + Moq

---

## Datamodell (översikt)

```
Course          { Id, Name, CreatedAt }
Material        { Id, CourseId, Type (Text/PDF), Content, CreatedAt }
Concept         { Id, CourseId, Name, Description }
Quiz            { Id, CourseId, MaterialId?, GeneratedAt }
Question        { Id, QuizId, Text, Options (JSON), CorrectOptionIndex, Explanation }
Attempt         { Id, CourseId, StartedAt, CompletedAt? }
AttemptAnswer   { Id, AttemptId, QuestionId, SelectedOptionIndex, IsCorrect, AnsweredAt }
MasteryScore    { CourseId (PK), CorrectCount, TotalCount, LastUpdatedAt }
```

---

## Disciplinregel

> Prioriterad ordning är låst. Fastnar man 30 min på en feature → hoppa till nästa. Aldrig "bara 10 min till". Klockan är drottningen.

---

## Risk-register

| Risk | Sannolikhet | Mitigation |
|---|---|---|
| AI-API ej tillgänglig | Medium | Seedad demo-kurs med hårdkodade quiz |
| AI-svar felformaterat (ej JSON) | Medium | Retry + explicit JSON-schema i prompt |
| PDF-extraktion svår | Låg | MVP accepterar plain text; PDF = stretch |
| Tidsbrist | Hög | Cut i prioriterad ordning: MVP-5 → MVP-4 → MVP-3 |
