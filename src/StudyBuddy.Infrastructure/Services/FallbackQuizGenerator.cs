using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Infrastructure.Services;

public class FallbackQuizGenerator : IAiQuizGenerator
{
    public Task<GeneratedQuizDto> GenerateQuizAsync(string content, CancellationToken cancellationToken = default)
    {
        var concepts = new List<ConceptDto>
        {
            new("HTTP Methods", "GET, POST, PUT, PATCH, DELETE and their semantics"),
            new("Status Codes", "2xx success, 4xx client errors, 5xx server errors"),
            new("Routing", "Attribute routing and conventional routing in ASP.NET Core"),
            new("Middleware", "Pipeline pattern for handling HTTP requests and responses"),
            new("Dependency Injection", "IoC container and service lifetimes in ASP.NET Core")
        };

        var questions = new List<QuestionDto>
        {
            new(Guid.NewGuid(), "Vilket HTTP-verb används normalt för att skapa en ny resurs?",
                ["GET", "POST", "PUT", "DELETE"], 1,
                "POST används för att skapa nya resurser. Servern bestämmer URI för den nya resursen.", 0),

            new(Guid.NewGuid(), "Vad returnerar en lyckad GET-förfrågan mot en resurs?",
                ["201 Created", "204 No Content", "200 OK", "302 Found"], 2,
                "200 OK är standardsvaret för en lyckad GET-förfrågan som returnerar data.", 1),

            new(Guid.NewGuid(), "Vilket attribut markerar en metod som hanterar HTTP GET-anrop?",
                ["[Route]", "[HttpGet]", "[FromQuery]", "[ApiController]"], 1,
                "[HttpGet] dekorerar en action-metod och berättar för ramverket att svara på GET-anrop.", 2),

            new(Guid.NewGuid(), "Vad är syftet med [ApiController]-attributet?",
                ["Aktiverar Swagger", "Aktiverar automatisk modellvalidering och bindning", "Registrerar i DI", "Lägger till CORS"], 1,
                "[ApiController] aktiverar bl.a. automatisk 400-svar vid modellvalideringsfel.", 2),

            new(Guid.NewGuid(), "Vilket statuskod indikerar att en resurs inte hittades?",
                ["400 Bad Request", "401 Unauthorized", "403 Forbidden", "404 Not Found"], 3,
                "404 Not Found betyder att servern inte kan hitta den efterfrågade resursen.", 1),

            new(Guid.NewGuid(), "Vad är middleware i ASP.NET Core?",
                ["Databashanterare", "Pipeline-komponenter för requests/responses", "Controller-typ", "Konfigurationsfil"], 1,
                "Middleware är komponenter som kedjas i en pipeline för att hantera HTTP-förfrågningar.", 3),

            new(Guid.NewGuid(), "Vilket HTTP-verb används för att helt ersätta en befintlig resurs?",
                ["POST", "PATCH", "PUT", "GET"], 2,
                "PUT ersätter hela resursen. PATCH används för partiella uppdateringar.", 0),

            new(Guid.NewGuid(), "Vad är skillnaden mellan AddScoped och AddSingleton i DI?",
                ["Ingen skillnad", "Scoped skapas per request, Singleton skapas en gång", "Scoped är snabbare", "Singleton kräver interface"], 1,
                "Scoped-tjänster skapas en gång per HTTP-request. Singleton-tjänster skapas en gång per applikationsstart.", 4)
        };

        return Task.FromResult(new GeneratedQuizDto(concepts, questions));
    }

    public Task<string> ExplainAsync(string questionText, string correctAnswer, string wrongAnswer, CancellationToken cancellationToken = default)
        => Task.FromResult($"Rätt svar är \"{correctAnswer}\". Ditt svar \"{wrongAnswer}\" var inte korrekt för den här frågan.");

    public Task<string> GenerateSummaryAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
        => Task.FromResult("{\"summary\": null, \"recommendation\": null}");

    public Task<ConceptExplanationDto> GenerateConceptExplanationAsync(string conceptName, string courseName, string? materialExcerpt, CancellationToken cancellationToken = default)
        => Task.FromResult(new ConceptExplanationDto(null, null));
}
