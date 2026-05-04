# BUGS.md — StudyBuddy v2

Ärlighets-material. Skrivet av frontend-instansen under polish-passet.

---

## Fixade

- **Quiz-refresh-buggen** — sessionStorage persisterar `currentIndex` och `answers` per `attemptId`; refresh tar tillbaka till rätt fråga. Rensas när quizet är klart.
- **"← Avsluta" utan bekräftelse** — `window.confirm()` visas om minst ett svar är skickat; ingen dialog om quizet ej påbörjats
- **QuizPage: infinite loading-screen om backend kastar fel** — `isLoading || !attempt` hanterade inte `error`-state; separerades till egna conditionals
- **Cirkulära CSS-variabler** — `--muted: var(--muted)` och `--border: var(--border)` skapade invalid computed values; raderades
- **Vite-proxy pekade på :5000** — launchSettings säger :5095; korrigerat
- **CoursesPage: inget error-state om /api/courses misslyckas** — lade till "Kunde inte ladda kurser"-gren
- **CourseInputPage: 404-sida saknades** — ungiltigt course-ID visade tom header; fixat med ApiError-kontroll
- **QuizPage: inget try/catch i handleSelect** — misslyckad POST lämnade en option markerad utan feedback; options återställs nu vid fel
- **Keyboard: "Nästa fråga" kräver manuell Tab** — löst med useRef + useEffect auto-focus när result sätts
- **Mobile: px-8 tight på 320px** — ändrat till px-4 sm:px-8 i alla pages
- **Kursnamn kan overflow i header** — lagt till truncate
- **Dubbel-submit möjlig vid snabba klick** — knappar är disabled under isPending i alla mutations
- **QuizSummaryDto saknade questionCount i TS-typen** — backend returnerar fältet, typen uppdaterad

---

## Skippade (designpass tar hand om dem)

- **Animationer och transitions** — progress-bar och kortbyte saknar rörelse; skrivs om med mockupen
- **Snabbväljare 1/2/3/4 eller A/B/C/D för quiz-svar** — keyboard power-users kan inte välja utan att Tab:a; bedömt som estetisk feature
- **"Genererar quiz..."-loading är en textknapp, inte spinner** — funkar men ser lite statiskt ut
- **Progress-baren i header är 1px hög** — svår att se; design-passet bestämmer tjocklek
- **Komplett mörkt tema saknar class="dark" toggle** — default är mörkt via CSS-variabler men Tailwind's darkMode: 'class' är onödig overhead just nu

---

## Kända begränsningar i MVP

- **Ingen pagination** — om man har 50 kurser är det en lång lista utan scroll-hantering
- **PDF-upload finns ej i UI** — backend stödjer `MaterialType.PDF` men frontend skickar alltid `"Text"`; ingen fil-upload-komponent byggd
- **"Förklara enklare" utan AI-nyckel ger generiskt svar** — FallbackQuizGenerator returnerar en statisk mening, inte en riktig förenkling
- **Dubbel-submit-risk kvar om sessionStorage rensas manuellt** — om användaren rensar browsern-storage och refreshar ett pågående quiz, börjar räknaren om från 0 men backend har svaren; kräver backend-stöd för att lösa fullständigt
- **AttemptDto returnerar alltid alla frågor** — inga frågor filtreras bort baserat på vad som redan besvarats, så om man refreshar och svarar igen räknas det som nya svar
- **Mastery-procenten på kurslistan caches 30 sekunder (staleTime)** — visar gammal procent direkt efter avslutat quiz om man navigerar tillbaka snabbt
- **Inga toast-notiser** — fel visas inline men lyckade operationer (t.ex. kurs skapad) ger ingen bekräftelse utöver navigering
- **Ingen sökning eller filtrering** i kurslistan
- **Ingen möjlighet att ta bort kurs eller fråga** — databas-operationerna finns inte implementerade

---

> Prioritering för sista timmen: lösa "Avsluta utan bekräftelse" och mastery-cache om tid finns. Resten är OK att leva med under demon.
