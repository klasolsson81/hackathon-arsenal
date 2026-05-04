# StudyBuddy v2 — API Reference

Base URL (dev): `http://localhost:5095`
Interactive docs: `http://localhost:5095/scalar/v1`

All responses are JSON. Errors follow `{ "code": "ERROR_CODE", "message": "Human-readable message" }`.

---

## Courses

### GET /api/courses
List all courses with mastery percentage and question count.

**Response 200**
```json
[
  {
    "id": "3fa85f64-...",
    "name": "ASP.NET Core Web API",
    "masteryPercentage": 72.5,
    "questionCount": 8
  }
]
```

---

### GET /api/courses/{id}
Get a single course with full quiz breakdown.

**Response 200**
```json
{
  "id": "3fa85f64-...",
  "name": "ASP.NET Core Web API",
  "masteryPercentage": 72.5,
  "questionCount": 8,
  "quizzes": [
    { "id": "a1b2c3...", "generatedAt": "2026-05-04T09:15:00Z", "questionCount": 8 }
  ]
}
```

**Response 404** — course not found

---

### POST /api/courses
Create a new course.

**Body**
```json
{ "name": "React Fundamentals" }
```

**Response 201**
```json
{ "id": "3fa85f64-..." }
```

**Errors**
| Code | Meaning |
|---|---|
| `VALIDATION` | Name is empty or whitespace |

---

### POST /api/courses/{id}/materials
Add plain text as material. Stores content in DB only — does not trigger AI.

**Body**
```json
{
  "type": 0,
  "content": "Middleware är komponenter som bildar en pipeline och hanterar HTTP-requests..."
}
```

`type`: `0` = Text, `1` = PDF, `2` = YouTube, `3` = GitHub

**Response 201**
```json
{ "materialId": "a1b2c3..." }
```

**Errors**
| Code | Meaning |
|---|---|
| `VALIDATION` | Content is empty |
| `NOT_FOUND` | Course does not exist |

---

### POST /api/courses/{id}/materials/youtube
Fetch a YouTube video transcript and store as material. Does not trigger AI.

**Body**
```json
{ "youtubeUrl": "https://www.youtube.com/watch?v=dQw4w9WgXcQ" }
```

**Response 201**
```json
{ "materialId": "a1b2c3..." }
```

**Errors**
| Code | Meaning |
|---|---|
| `VALIDATION` | URL is empty |
| `NOT_FOUND` | Course does not exist |
| `NO_CAPTIONS` | Video has no subtitles/captions — try a video with CC enabled |
| `YOUTUBE_ERROR` | Could not fetch video (private, deleted, or network error) |

---

### POST /api/courses/{id}/materials/github
Fetch README and root-level `.md` files from a GitHub repo and store as material. Does not trigger AI.

**Body**
```json
{ "repoUrl": "https://github.com/dotnet/aspnetcore" }
```

**Response 201**
```json
{ "materialId": "a1b2c3..." }
```

**Errors**
| Code | Meaning |
|---|---|
| `VALIDATION` | URL is empty |
| `NOT_FOUND` | Course does not exist |
| `NO_CONTENT` | Repo has no README or Markdown files |
| `GITHUB_ERROR` | Repo not found, private, or network error (anonymous rate limit: 60 req/h) |

---

### POST /api/courses/{id}/materials/pdf
Upload a PDF file. Extracts text and stores as material. Does not trigger AI.

Accepts `multipart/form-data`. Field name: `file`.

Content-Type validation: accepts `application/pdf`, `application/octet-stream`, or any content-type if filename ends with `.pdf`.

**Response 201**
```json
{ "materialId": "a1b2c3..." }
```

**Errors**
| Code | Meaning |
|---|---|
| `PDF_TOO_LARGE` | File exceeds 10 MB |
| `VALIDATION` | Filename missing or not a PDF |
| `NOT_FOUND` | Course does not exist |
| `PDF_EMPTY` | PDF contains no extractable text (scanned image PDF) |
| `PDF_ERROR` | Could not read PDF file |

---

### GET /api/courses/{id}/materials
List all materials added to a course.

**Response 200**
```json
[
  {
    "id": "mat-guid...",
    "fileName": "PDF document",
    "materialType": "PDF",
    "createdAt": "2026-05-04T10:00:00Z",
    "questionCount": 0
  }
]
```

Note: `questionCount` reflects questions from quizzes linked to this specific material (legacy). For quizzes generated via `POST /quizzes`, use `GET /courses/{id}` to see total question count.

---

### DELETE /api/courses/{id}/materials/{materialId}
Delete a material from a course.

**Response 204** — deleted

**Response 404** — material not found for this course

---

### POST /api/courses/{id}/quizzes
Generate a quiz from the course's materials using AI. This is the explicit AI-generation step.

**Body** (optional)
```json
{ "materialIds": ["guid-1", "guid-2"] }
```

Omit body or set `materialIds` to null/empty to generate from **all** materials in the course.

**Response 201**
```json
{ "quizId": "quiz-guid...", "questionCount": 8 }
```

Takes 10–20 seconds. Generates questions and concepts from concatenated material content.

**Errors**
| Code | Meaning |
|---|---|
| `NOT_FOUND` | Course does not exist |
| `NO_MATERIAL` | Course has no material — add material first |
| `AI_ERROR` | AI generation failed or timed out (check API key) |

---

### POST /api/courses/{id}/attempts
Start a new quiz session for a course. Uses the most recently generated quiz.

**Body** — none

**Response 201**
```json
{
  "id": "attempt-guid...",
  "courseId": "course-guid...",
  "questions": [
    {
      "id": "question-guid...",
      "text": "Vilket HTTP-verb används för att skapa en ny resurs?",
      "options": ["GET", "POST", "PUT", "DELETE"],
      "correctOptionIndex": 1,
      "explanation": "POST används för att skapa nya resurser..."
    }
  ]
}
```

**Errors**
| Code | Meaning |
|---|---|
| `NOT_FOUND` | Course does not exist |
| `NO_QUIZ` | No quiz generated yet — call `POST /quizzes` first |
| `NO_QUESTIONS` | Quiz exists but has no questions |

---

### GET /api/courses/{id}/concepts
List all concepts for a course with per-concept mastery stats.

**Response 200**
```json
[
  {
    "id": "concept-guid...",
    "name": "Dependency Injection",
    "questionCount": 3,
    "correctAnswers": 7,
    "totalAnswers": 10,
    "masteryPercent": 70.0,
    "status": "ok"
  }
]
```

`status` — `"untested"` (never answered), `"weak"` (< 50 %), `"ok"` (50–79 %), `"strong"` (≥ 80 %).  
Returns empty list if no concepts exist (no quiz generated yet).

---

### GET /api/courses/{id}/concepts/{conceptId}
Get detailed info about a single concept: AI-generated explanation, key points, linked materials, and mastery stats.  
AI response is cached per `conceptId` for 10 minutes.

**Response 200**
```json
{
  "id": "concept-guid...",
  "name": "JWT & Autentisering",
  "explanation": "JWT (JSON Web Token) är en standard för...",
  "keyPoints": [
    "Tre delar: header, payload, signature",
    "Stateless authentication",
    "Signeras med en hemlig nyckel eller asymmetriskt nyckelpar"
  ],
  "materials": [
    {
      "id": "mat-guid...",
      "fileName": "PDF document",
      "materialType": "PDF",
      "createdAt": "2026-05-04T10:00:00Z"
    }
  ],
  "mastery": {
    "questionCount": 6,
    "correctAnswers": 2,
    "totalAnswers": 6,
    "masteryPercent": 33.3,
    "status": "weak"
  }
}
```

`explanation` / `keyPoints` — may be `null` if AI is unavailable.  
`materials` — only materials linked via quizzes that generated questions for this concept (may be empty).  
`mastery.status` — `"untested"` (no answers yet), `"weak"` (< 50 %), `"ok"` (50–79 %), `"strong"` (≥ 80 %).

**Response 404**
```json
{ "code": "NOT_FOUND", "message": "Concept not found in this course." }
```

---

### GET /api/courses/{id}/overview
AI-generated course overview with weakest/strongest concept and a study recommendation.  
Response is cached per courseId for 5 minutes.

**Response 200**
```json
{
  "summary": "Du har goda kunskaper om HTTP men behöver träna mer på Middleware.",
  "weakestConceptName": "Middleware",
  "weakestConceptMastery": 28.5,
  "strongestConceptName": "Dependency Injection",
  "strongestConceptMastery": 95.0,
  "recommendation": "Fokusera på Middleware — börja med ett riktat övningstillfälle."
}
```

`summary`, `recommendation` — may be `null` if AI is unavailable or course has no material.  
`weakestConceptName` / `strongestConceptName` — may be `null` if no concepts have been tested.

**Response 404** — course not found

---

### POST /api/courses/{id}/exercises
Start a targeted exercise on a specific concept. Reuses ≥ 3 existing questions for that concept,  
or calls AI to generate new ones if fewer than 3 exist.

**Body**
```json
{ "conceptId": "concept-guid..." }
```

**Response 201**
```json
{
  "quizId": "quiz-guid...",
  "questionCount": 5,
  "conceptName": "Middleware"
}
```

Use the returned `quizId` to start an attempt: `POST /api/courses/{id}/attempts` will use the latest quiz.

**Errors**
| Code | Meaning |
|---|---|
| `NOT_FOUND` | Concept not found in this course |
| `NO_MATERIAL` | No material available to generate questions from |
| `AI_ERROR` | AI generation failed |

---

### GET /api/courses/{id}/progress
Get detailed progress stats for a course.

**Response 200**
```json
{
  "totalQuestions": 8,
  "attempted": 15,
  "correct": 12,
  "masteryPercent": 80.0,
  "streak": 6,
  "readiness": "redo"
}
```

`streak` — consecutive correct answers in the last 10 answers (newest first).
`readiness` — `"redo"` if `masteryPercent > 80` AND `streak > 5`, otherwise `"fortsätt plugga"`.

**Response 404** — course not found

---

## Attempts

### GET /api/attempts/{id}
Get an attempt with its full question list.

**Response 200**
```json
{
  "id": "attempt-guid...",
  "courseId": "course-guid...",
  "questions": [ /* same shape as StartAttempt */ ]
}
```

**Response 404** — attempt not found

---

### POST /api/attempts/{attemptId}/answers
Submit an answer for one question in an attempt. Updates mastery score.

**Body**
```json
{
  "questionId": "question-guid...",
  "selectedOptionIndex": 1
}
```

**Response 200**
```json
{
  "isCorrect": true,
  "explanation": "POST används för att skapa nya resurser. Servern bestämmer URI för den nya resursen.",
  "newMasteryPercentage": 75.0
}
```

**Errors**
| Code | Meaning |
|---|---|
| `NOT_FOUND` | Attempt or question not found |
| `DUPLICATE` | This question was already answered in this attempt |

---

## Questions

### POST /api/questions/{questionId}/explain
Get a simpler AI-generated explanation for a wrong answer.

**Body**
```json
{ "selectedOptionIndex": 2 }
```

**Response 200**
```json
{
  "explanation": "GET används för att hämta data från servern utan sidoeffekter..."
}
```

Falls back to the stored explanation if AI is unavailable — never returns an error for a found question.

**Response 404** — question not found

---

## Demo

### POST /api/demo/reset
Wipe all data and restore the seed demo course ("ASP.NET Core Web API", 8 questions).

**Body** — none

**Response 200**
```json
{ "message": "Demo reset complete. Seed data restored." }
```

Use this between jury demos to start clean. Safe to call multiple times.

---

## Typical flow (new architecture)

1. `POST /api/courses` — create course
2. `POST /api/courses/{id}/materials` (or `/pdf`, `/youtube`, `/github`) — add material (fast, < 2 s)
3. `POST /api/courses/{id}/quizzes` — generate quiz from material (10–20 s, AI call)
4. `POST /api/courses/{id}/attempts` — start attempt on latest quiz
5. `POST /api/attempts/{id}/answers` — submit answers
6. Repeat step 3–5 as needed

**Concept-based study flow**

1. `GET /api/courses/{id}/concepts` — see mastery per concept
2. `GET /api/courses/{id}/concepts/{conceptId}` — read AI explanation + key points before practicing
3. `GET /api/courses/{id}/overview` — get AI-generated study summary and recommendation
4. `POST /api/courses/{id}/exercises` — start targeted exercise on a specific concept
5. `POST /api/courses/{id}/attempts` — start attempt on the newly created exercise quiz
6. `POST /api/attempts/{id}/answers` — submit answers

---

## Error format

All `4xx` errors return:
```json
{
  "code": "ERROR_CODE",
  "message": "Human-readable description in English"
}
```

## MaterialType enum

| Value | Name | Source |
|---|---|---|
| `0` | Text | Plain text |
| `1` | PDF | PDF upload (text extracted) |
| `2` | YouTube | Transcript fetched via YoutubeExplode |
| `3` | GitHub | README + .md files fetched via GitHub REST API |
