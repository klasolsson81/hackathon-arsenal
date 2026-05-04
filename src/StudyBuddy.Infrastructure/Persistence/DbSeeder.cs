using Microsoft.EntityFrameworkCore;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Courses.AnyAsync())
            return;

        // NET25GB — Systemutvecklare inriktning .NET, NBI Handelsakademin
        var courses = new List<Course>
        {
            new() { Id = Guid.NewGuid(), Name = "Introduktion till systemutveckling", CreatedAt = new DateTime(2025, 8, 25, 0, 0, 0, DateTimeKind.Utc) },
            new() { Id = Guid.NewGuid(), Name = "Objektorienterad programmering, grund", CreatedAt = new DateTime(2025, 9, 22, 0, 0, 0, DateTimeKind.Utc) },
            new() { Id = Guid.NewGuid(), Name = "Databaser", CreatedAt = new DateTime(2025, 12, 15, 0, 0, 0, DateTimeKind.Utc) },
            new() { Id = Guid.NewGuid(), Name = "Objektorienterad analys", CreatedAt = new DateTime(2026, 2, 9, 0, 0, 0, DateTimeKind.Utc) },
            new() { Id = Guid.NewGuid(), Name = "Objektorienterad design", CreatedAt = new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc) },
        };

        // Demo-kursen: Webbapplikationer — pågående, har quiz
        var webCourseId = Guid.NewGuid();
        var webCourse = new Course
        {
            Id = webCourseId,
            Name = "Webbapplikationer",
            CreatedAt = new DateTime(2026, 3, 23, 0, 0, 0, DateTimeKind.Utc)
        };

        var kommandeKurs = new Course
        {
            Id = Guid.NewGuid(),
            Name = "Objektorienterad programmering, avancerad",
            CreatedAt = new DateTime(2026, 11, 9, 0, 0, 0, DateTimeKind.Utc)
        };

        var quizId = Guid.NewGuid();
        var quiz = new Quiz
        {
            Id = quizId,
            CourseId = webCourseId,
            GeneratedAt = new DateTime(2026, 3, 23, 0, 0, 0, DateTimeKind.Utc)
        };

        var questions = new List<Question>
        {
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Vilket HTTP-verb används normalt för att skapa en ny resurs i ett REST API?",
                Options = ["GET", "POST", "PUT", "DELETE"],
                CorrectOptionIndex = 1,
                Explanation = "POST används för att skapa nya resurser. Servern bestämmer URI för den nya resursen och returnerar 201 Created."
            },
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Vad är syftet med JWT (JSON Web Token) i en webbapplikation?",
                Options = [
                    "Komprimera JSON-data för snabbare överföring",
                    "Kryptera databastransaktioner",
                    "Autentisera och auktorisera användare utan server-side sessions",
                    "Validera HTML-formulärdata på klientsidan"
                ],
                CorrectOptionIndex = 2,
                Explanation = "JWT används för stateless autentisering. Tokenen innehåller claims om användaren och signeras kryptografiskt — servern behöver inte lagra session-state."
            },
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Vad gör [ApiController]-attributet i ASP.NET Core?",
                Options = [
                    "Det aktiverar Swagger-dokumentation automatiskt",
                    "Det aktiverar automatisk modellvalidering och binding från request body",
                    "Det registrerar controllern i DI-containern",
                    "Det lägger till CORS-headers på alla svar"
                ],
                CorrectOptionIndex = 1,
                Explanation = "[ApiController] aktiverar bl.a. automatisk 400-svar vid modellvalideringsfel, binding source inference och ProblemDetails-svar."
            },
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Vilket HTTP-statuskod returneras när en resurs skapas framgångsrikt?",
                Options = ["200 OK", "201 Created", "204 No Content", "202 Accepted"],
                CorrectOptionIndex = 1,
                Explanation = "201 Created indikerar att en ny resurs skapades. Svaret bör inkludera en Location-header med URI till den nya resursen."
            },
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Vad är Dependency Injection (DI) i ASP.NET Core?",
                Options = [
                    "En teknik för att kompilera kod vid körning",
                    "Ett designmönster där beroenden injiceras utifrån istället för att skapas internt",
                    "En metod för att kryptera HTTP-trafik",
                    "Ett verktyg för att generera API-dokumentation"
                ],
                CorrectOptionIndex = 1,
                Explanation = "DI är ett designmönster (Inversion of Control) där beroenden registreras i en container och injiceras via konstruktorn. Ger bättre testbarhet och löst kopplad kod."
            },
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Vad är middleware i ASP.NET Core?",
                Options = [
                    "En klass som hanterar databasanslutningar",
                    "Komponenter som kedjas i en pipeline och hanterar requests och responses",
                    "En typ av controller för interna API-anrop",
                    "En konfigurationsfil för appsettings"
                ],
                CorrectOptionIndex = 1,
                Explanation = "Middleware är komponenter som kedjas i en pipeline via Use/Run/Map. Varje komponent kan bearbeta requesten, anropa nästa komponent, och sedan bearbeta svaret på väg tillbaka."
            },
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Vilket HTTP-verb används för att delvis uppdatera en befintlig resurs?",
                Options = ["POST", "PUT", "PATCH", "UPDATE"],
                CorrectOptionIndex = 2,
                Explanation = "PATCH används för partiella uppdateringar — bara de fält som skickas ändras. PUT ersätter hela resursen. UPDATE är inte ett HTTP-verb."
            },
            new()
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                Text = "Hur registrerar man en tjänst med scoped livstid i ASP.NET Core DI?",
                Options = [
                    "services.AddTransient<IMyService, MyService>()",
                    "services.AddSingleton<IMyService, MyService>()",
                    "services.AddScoped<IMyService, MyService>()",
                    "services.AddInstance<IMyService, MyService>()"
                ],
                CorrectOptionIndex = 2,
                Explanation = "AddScoped skapar en ny instans per HTTP-request. AddTransient skapar en ny instans varje gång. AddSingleton skapar en instans för hela appens livstid."
            }
        };

        db.Courses.AddRange(courses);
        db.Courses.Add(webCourse);
        db.Courses.Add(kommandeKurs);
        db.Quizzes.Add(quiz);
        db.Questions.AddRange(questions);
        await db.SaveChangesAsync();
    }
}
