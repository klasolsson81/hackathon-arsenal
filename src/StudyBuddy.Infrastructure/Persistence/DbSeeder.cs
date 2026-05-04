using Microsoft.EntityFrameworkCore;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Courses.AnyAsync())
            return;

        var courseId = Guid.NewGuid();
        var quizId = Guid.NewGuid();

        var course = new Course
        {
            Id = courseId,
            Name = "ASP.NET Core Web API",
            CreatedAt = DateTime.UtcNow
        };

        var quiz = new Quiz
        {
            Id = quizId,
            CourseId = courseId,
            GeneratedAt = DateTime.UtcNow
        };

        var questions = new List<Question>
        {
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Vilket HTTP-verb används normalt för att skapa en ny resurs?",
                Options = ["GET", "POST", "PUT", "DELETE"],
                CorrectOptionIndex = 1,
                Explanation = "POST används för att skapa nya resurser. Servern bestämmer URI för den nya resursen."
            },
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Vad returnerar en lyckad GET-förfrågan mot en resurs?",
                Options = ["201 Created", "204 No Content", "200 OK", "302 Found"],
                CorrectOptionIndex = 2,
                Explanation = "200 OK är standardsvaret för en lyckad GET-förfrågan som returnerar data."
            },
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Vilket attribut markerar en metod som hanterar HTTP GET-anrop i en controller?",
                Options = ["[Route]", "[HttpGet]", "[FromQuery]", "[ApiController]"],
                CorrectOptionIndex = 1,
                Explanation = "[HttpGet] dekorerar en action-metod och berättar för ASP.NET Core att den ska svara på GET-anrop."
            },
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Vad är syftet med [ApiController]-attributet?",
                Options = [
                    "Det aktiverar Swagger-dokumentation",
                    "Det aktiverar automatisk modellvalidering och bindning",
                    "Det registrerar controllern i DI-containern",
                    "Det lägger till CORS-stöd"
                ],
                CorrectOptionIndex = 1,
                Explanation = "[ApiController] aktiverar bl.a. automatisk 400-svar vid modellvalideringsfel och bindning från request body."
            },
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Vilket HTTP-statuskod indikerar att en resurs inte hittades?",
                Options = ["400 Bad Request", "401 Unauthorized", "403 Forbidden", "404 Not Found"],
                CorrectOptionIndex = 3,
                Explanation = "404 Not Found betyder att servern inte kan hitta den efterfrågade resursen."
            },
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Vad är middleware i ASP.NET Core?",
                Options = [
                    "En klass som hanterar databasanslutningar",
                    "Komponenter som bildar en pipeline och hanterar requests och responses",
                    "En typ av controller för API-endpoints",
                    "En konfigurationsfil för appsettings"
                ],
                CorrectOptionIndex = 1,
                Explanation = "Middleware är komponenter som kedjas samman i en pipeline. Varje komponent kan bearbeta en request, anropa nästa komponent och sedan bearbeta responsen."
            },
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Vad gör Dependency Injection (DI) i ASP.NET Core?",
                Options = [
                    "Det kompilerar kod till IL",
                    "Det möjliggör löst kopplad kod genom att injicera beroenden",
                    "Det hanterar HTTP-sessioner",
                    "Det krypterar databastrafik"
                ],
                CorrectOptionIndex = 1,
                Explanation = "DI möjliggör att beroenden injiceras i klasser istället för att skapas direkt, vilket ger bättre testbarhet och löst kopplad kod."
            },
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Vilket HTTP-verb används för att helt ersätta en befintlig resurs?",
                Options = ["POST", "PATCH", "PUT", "GET"],
                CorrectOptionIndex = 2,
                Explanation = "PUT ersätter hela resursen med den nya representationen. PATCH används för partiella uppdateringar."
            }
        };

        db.Courses.Add(course);
        db.Quizzes.Add(quiz);
        db.Questions.AddRange(questions);
        await db.SaveChangesAsync();
    }
}
