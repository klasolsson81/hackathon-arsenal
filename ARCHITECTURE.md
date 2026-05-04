# ARCHITECTURE.md — StudyBuddy v2

> Clean Architecture, CQRS via Mediator.SourceGenerator, EF Core 8 + SQLite, .NET 8

---

## Solution-struktur

```
StudyBuddy.sln
├── src/
│   ├── StudyBuddy.Domain/          (classlib, net8.0)
│   ├── StudyBuddy.Application/     (classlib, net8.0)
│   ├── StudyBuddy.Infrastructure/  (classlib, net8.0)
│   └── StudyBuddy.Api/             (webapi, net8.0)
├── tests/
│   └── StudyBuddy.Application.Tests/ (xunit, net8.0)
└── web/                            (Vite + React + TS — hanteras separat)
```

---

## Lager-regler (icke-förhandlingsbart)

| Lager | Beror på | Får INTE importera |
|---|---|---|
| Domain | ingenting | EF Core, Mediator, ASP.NET |
| Application | Domain, BCL | EF Core, Infrastructure |
| Infrastructure | Application, Domain | ASP.NET (direkt) |
| Api | Application, Infrastructure | Domain direkt (via Application) |

---

## Domain-modell (`src/StudyBuddy.Domain/`)

### Entities

```csharp
Course          { Guid Id, string Name, DateTime CreatedAt }
Material        { Guid Id, Guid CourseId, MaterialType Type, string Content, DateTime CreatedAt }
Concept         { Guid Id, Guid CourseId, string Name, string Description }
Quiz            { Guid Id, Guid CourseId, Guid? MaterialId, DateTime GeneratedAt }
Question        { Guid Id, Guid QuizId, string Text, string[] Options, int CorrectOptionIndex, string Explanation }
Attempt         { Guid Id, Guid CourseId, DateTime StartedAt, DateTime? CompletedAt }
AttemptAnswer   { Guid Id, Guid AttemptId, Guid QuestionId, int SelectedOptionIndex, bool IsCorrect, DateTime AnsweredAt }
MasteryScore    { Guid CourseId (PK), int CorrectCount, int TotalCount, DateTime LastUpdatedAt }
```

### Enum

```csharp
enum MaterialType { Text, PDF }
```

### Domain-beräkning

`MasteryScore.Percentage` → `TotalCount == 0 ? 0 : (double)CorrectCount / TotalCount * 100`

---

## Application-lager (`src/StudyBuddy.Application/`)

### Interface (implementeras av Infrastructure)

```csharp
IAppDbContext   // EF Core DbSets + SaveChangesAsync
IDateTimeProvider // UtcNow
IAiQuizGenerator  // GenerateQuizAsync(string content) → GeneratedQuizDto
```

### DTOs

```
CourseDto           { Guid Id, string Name, double MasteryPercentage, int QuestionCount }
CourseDetailDto     { + List<QuizSummaryDto> Quizzes }
QuestionDto         { Guid Id, string Text, string[] Options, int CorrectOptionIndex, string Explanation }
AttemptDto          { Guid Id, Guid CourseId, List<QuestionDto> Questions }
AnswerResultDto     { bool IsCorrect, string Explanation, double NewMasteryPercentage }
SimpleExplanationDto { string Explanation }
GeneratedQuizDto    { List<ConceptDto> Concepts, List<QuestionDto> Questions }
```

### Commands & Handlers

| Command | Handler | Returnerar |
|---|---|---|
| `CreateCourseCommand { string Name }` | `CreateCourseHandler` | `Result<Guid>` |
| `AddMaterialCommand { Guid CourseId, MaterialType Type, string Content }` | `AddMaterialHandler` | `Result<Guid>` (Quiz Id) |
| `StartAttemptCommand { Guid CourseId }` | `StartAttemptHandler` | `Result<AttemptDto>` |
| `SubmitAnswerCommand { Guid AttemptId, Guid QuestionId, int SelectedOptionIndex }` | `SubmitAnswerHandler` | `Result<AnswerResultDto>` |
| `ExplainSimpleCommand { Guid QuestionId, int SelectedOptionIndex }` | `ExplainSimpleHandler` | `Result<SimpleExplanationDto>` |

### Queries & Handlers

| Query | Handler | Returnerar |
|---|---|---|
| `GetCoursesQuery` | `GetCoursesHandler` | `List<CourseDto>` |
| `GetCourseQuery { Guid Id }` | `GetCourseHandler` | `CourseDetailDto?` |
| `GetAttemptQuery { Guid AttemptId }` | `GetAttemptHandler` | `AttemptDto?` |

---

## Infrastructure-lager (`src/StudyBuddy.Infrastructure/`)

### EF Core

- `AppDbContext : IAppDbContext` — SQLite, `Data Source=app.db`
- Migrations under `Infrastructure/Persistence/Migrations/`
- Seeder: `DbSeeder.SeedAsync()` — skapar demo-kurs "ASP.NET Core Web API" med 8 hårdkodade frågor om inget AI-API finns

### AI

- `AnthropicQuizGenerator : IAiQuizGenerator`
  - POST `https://api.anthropic.com/v1/messages`
  - Modell: `claude-sonnet-4-6`
  - Prompt: system = "Du är en pedagog...", user = materialet
  - Svar: JSON med `{ concepts: [...], questions: [...] }`
  - Retry 1 gång vid parse-fel
- `FallbackQuizGenerator : IAiQuizGenerator`
  - Returnerar hårdkodade frågor (används om API-nyckel saknas)

### DI-registrering (`ServiceCollectionExtensions.cs`)

```csharp
services.AddDbContext<AppDbContext>(...);
services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
services.AddScoped<IDateTimeProvider, SystemDateTimeProvider>();
if (apiKeyConfigured)
    services.AddScoped<IAiQuizGenerator, AnthropicQuizGenerator>();
else
    services.AddScoped<IAiQuizGenerator, FallbackQuizGenerator>();
```

---

## Api-lager (`src/StudyBuddy.Api/`)

### Endpoints (Minimal API)

```
POST   /api/courses                           → CreateCourseCommand
GET    /api/courses                           → GetCoursesQuery
GET    /api/courses/{id}                      → GetCourseQuery
POST   /api/courses/{id}/materials            → AddMaterialCommand
POST   /api/courses/{id}/attempts             → StartAttemptCommand
GET    /api/attempts/{id}                     → GetAttemptQuery
POST   /api/attempts/{attemptId}/answers      → SubmitAnswerCommand
POST   /api/questions/{questionId}/explain    → ExplainSimpleCommand
```

### Program.cs

- `app.UseSwagger` / scalar för dev
- `app.UseCors` (tillåt localhost:5173 från Vite)
- Migrations körs vid startup i dev
- `DbSeeder.SeedAsync()` körs vid startup

---

## Frontend (`web/`) — hanteras av parallell CC

Konsumerar ovanstående endpoints via `fetch`. Nyckel-UI:
- Kurslista med progress-bar per kurs
- Material-input (textarea)
- Quiz-flöde (ett kort i taget, flip-animation)
- Svar-feedback inline
- "Förklara enklare"-knapp vid fel svar

---

## Paket-lista

### Domain
_(inga externa paket)_

### Application
- `Mediator.SourceGenerator` (martinothamar)

### Infrastructure
- `Microsoft.EntityFrameworkCore.Sqlite`
- `Microsoft.EntityFrameworkCore.Design`

### Api
- `Microsoft.EntityFrameworkCore.Tools`
- `Microsoft.AspNetCore.OpenApi`
- `Scalar.AspNetCore`

### Tests
- `xunit`
- `xunit.runner.visualstudio`
- `FluentAssertions`
- `Moq`
- `Microsoft.EntityFrameworkCore.InMemory`
- `Microsoft.NET.Test.Sdk`
- `coverlet.collector`
