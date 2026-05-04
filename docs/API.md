# StudyBuddy v2 — API Reference

Base URL (dev): `http://localhost:5000`
Interactive docs: `http://localhost:5000/scalar/v1`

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
Add plain text (or PDF-extracted text) as material. Triggers AI quiz generation.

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
{ "quizId": "a1b2c3..." }
```

**Errors**
| Code | Meaning |
|---|---|
| `VALIDATION` | Content is empty |
| `NOT_FOUND` | Course does not exist |
| `AI_ERROR` | AI generation failed or timed out (fallback: re-try or check API key) |

---

### POST /api/courses/{id}/materials/youtube
Fetch a YouTube video transcript and generate quiz questions from it.

**Body**
```json
{ "youtubeUrl": "https://www.youtube.com/watch?v=dQw4w9WgXcQ" }
```

**Response 201**
```json
{ "quizId": "a1b2c3..." }
```

**Errors**
| Code | Meaning |
|---|---|
| `VALIDATION` | URL is empty |
| `NOT_FOUND` | Course does not exist |
| `NO_CAPTIONS` | Video has no subtitles/captions — try a video with CC enabled |
| `YOUTUBE_ERROR` | Could not fetch video (private, deleted, or network error) |
| `AI_ERROR` | AI generation failed or timed out |

---

### POST /api/courses/{id}/materials/github
Fetch README and root-level `.md` files from a GitHub repo and generate quiz questions.

**Body**
```json
{ "repoUrl": "https://github.com/dotnet/aspnetcore" }
```

**Response 201**
```json
{ "quizId": "a1b2c3..." }
```

**Errors**
| Code | Meaning |
|---|---|
| `VALIDATION` | URL is empty |
| `NOT_FOUND` | Course does not exist |
| `NO_CONTENT` | Repo has no README or Markdown files |
| `GITHUB_ERROR` | Repo not found, private, or network error (anonymous rate limit: 60 req/h) |
| `AI_ERROR` | AI generation failed or timed out |

---

### POST /api/courses/{id}/attempts
Start a new quiz session for a course. Returns all questions for the course.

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
| `NO_QUESTIONS` | Course exists but has no questions yet — add material first |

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
| `0` | Text | Plain text or PDF-extracted text |
| `1` | PDF | Reserved (use type 0 with extracted text for now) |
| `2` | YouTube | Transcript fetched via YoutubeExplode |
| `3` | GitHub | README + .md files fetched via GitHub REST API |
