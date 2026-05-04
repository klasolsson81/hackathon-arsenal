using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Infrastructure.Services;

public class AnthropicQuizGenerator(HttpClient httpClient, IConfiguration config) : IAiQuizGenerator
{
    private const string ApiUrl = "https://api.anthropic.com/v1/messages";
    private string Model => config["Anthropic:Model"] ?? "claude-sonnet-4-6";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public async Task<GeneratedQuizDto> GenerateQuizAsync(string content, CancellationToken cancellationToken = default)
    {
        var apiKey = config["Anthropic:ApiKey"]
            ?? throw new InvalidOperationException("Anthropic:ApiKey is not configured");

        var prompt = BuildPrompt(content);
        var requestBody = new
        {
            model = Model,
            max_tokens = 2048,
            system = "Du är en pedagog som skapar quiz-frågor på svenska. Du svarar ALLTID med JSON och ingenting annat.",
            messages = new[]
            {
                new { role = "user", content = prompt }
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl);
        request.Headers.Add("x-api-key", apiKey);
        request.Headers.Add("anthropic-version", "2023-06-01");
        request.Content = new StringContent(
            JsonSerializer.Serialize(requestBody, JsonOptions),
            Encoding.UTF8,
            "application/json");

        var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        return ParseResponse(responseJson);
    }

    private static string BuildPrompt(string content) =>
        $$"""
        Analysera följande kursmaterial och skapa quiz-frågor.

        Material:
        {{content}}

        Svara EXAKT med följande JSON-format (inga andra tecken):
        {
          "concepts": [
            {"name": "Konceptnamn", "description": "Kort beskrivning"}
          ],
          "questions": [
            {
              "text": "Frågetext",
              "options": ["Alt 1", "Alt 2", "Alt 3", "Alt 4"],
              "correctOptionIndex": 0,
              "explanation": "Förklaring varför svaret är rätt",
              "conceptIndex": 0
            }
          ]
        }

        Krav:
        - Skapa 5-8 frågor
        - Varje fråga har exakt 4 svarsalternativ
        - correctOptionIndex är 0-baserat index (0-3)
        - conceptIndex är index i concepts-arrayen (0-baserat) som frågan tillhör
        - Frågor och svar på svenska
        - Fokusera på de viktigaste koncepten i materialet
        """;

    public async Task<string> ExplainAsync(string questionText, string correctAnswer, string wrongAnswer, CancellationToken cancellationToken = default)
    {
        var apiKey = config["Anthropic:ApiKey"]
            ?? throw new InvalidOperationException("Anthropic:ApiKey is not configured");

        var requestBody = new
        {
            model = Model,
            max_tokens = 256,
            system = "Du är en hjälpsam lärare. Förklara kort och enkelt på svenska. Svara med ren text, ingen JSON.",
            messages = new[]
            {
                new { role = "user", content = $"Fråga: {questionText}\nRätt svar: {correctAnswer}\nStudenten svarade: {wrongAnswer}\n\nFörklara varför '{correctAnswer}' är rätt på ett enkelt och pedagogiskt sätt (max 3 meningar)." }
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl);
        request.Headers.Add("x-api-key", apiKey);
        request.Headers.Add("anthropic-version", "2023-06-01");
        request.Content = new StringContent(
            JsonSerializer.Serialize(requestBody, JsonOptions),
            Encoding.UTF8,
            "application/json");

        var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        using var doc = JsonDocument.Parse(responseJson);
        return doc.RootElement
            .GetProperty("content")[0]
            .GetProperty("text")
            .GetString() ?? $"Rätt svar är: {correctAnswer}.";
    }

    public async Task<string> GenerateSummaryAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
    {
        var apiKey = config["Anthropic:ApiKey"]
            ?? throw new InvalidOperationException("Anthropic:ApiKey is not configured");

        var requestBody = new
        {
            model = Model,
            max_tokens = 512,
            system = systemPrompt,
            messages = new[]
            {
                new { role = "user", content = userPrompt }
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl);
        request.Headers.Add("x-api-key", apiKey);
        request.Headers.Add("anthropic-version", "2023-06-01");
        request.Content = new StringContent(
            JsonSerializer.Serialize(requestBody, JsonOptions),
            Encoding.UTF8,
            "application/json");

        var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        using var doc = JsonDocument.Parse(responseJson);
        var text = doc.RootElement
            .GetProperty("content")[0]
            .GetProperty("text")
            .GetString() ?? "";

        var trimmed = text.Trim();
        if (trimmed.StartsWith("```json")) trimmed = trimmed[7..];
        if (trimmed.StartsWith("```")) trimmed = trimmed[3..];
        if (trimmed.EndsWith("```")) trimmed = trimmed[..^3];
        return trimmed.Trim();
    }

    public async Task<ConceptExplanationDto> GenerateConceptExplanationAsync(string conceptName, string courseName, string? materialExcerpt, CancellationToken cancellationToken = default)
    {
        var apiKey = config["Anthropic:ApiKey"]
            ?? throw new InvalidOperationException("Anthropic:ApiKey is not configured");

        var userContent = $"Område: {conceptName}. Kursnamn: {courseName}.";
        if (!string.IsNullOrWhiteSpace(materialExcerpt))
            userContent += $" Materialinnehåll (utdrag): {materialExcerpt}";

        var requestBody = new
        {
            model = Model,
            max_tokens = 1024,
            system = "Du är en pedagogisk lärare. Förklara konceptet enkelt och konkret för en student. Svara på svenska. Returnera JSON: { \"explanation\": string (200-400 ord), \"keyPoints\": string[] (3-6 punkter) }. Svara ALLTID med JSON och ingenting annat.",
            messages = new[]
            {
                new { role = "user", content = userContent }
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl);
        request.Headers.Add("x-api-key", apiKey);
        request.Headers.Add("anthropic-version", "2023-06-01");
        request.Content = new StringContent(
            JsonSerializer.Serialize(requestBody, JsonOptions),
            Encoding.UTF8,
            "application/json");

        var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        using var doc = JsonDocument.Parse(responseJson);
        var text = doc.RootElement
            .GetProperty("content")[0]
            .GetProperty("text")
            .GetString() ?? "";

        var trimmed = text.Trim();
        if (trimmed.StartsWith("```json")) trimmed = trimmed[7..];
        if (trimmed.StartsWith("```")) trimmed = trimmed[3..];
        if (trimmed.EndsWith("```")) trimmed = trimmed[..^3];
        trimmed = trimmed.Trim();

        using var parsed = JsonDocument.Parse(trimmed);
        var root = parsed.RootElement;

        var explanation = root.TryGetProperty("explanation", out var expEl) ? expEl.GetString() : null;
        string[]? keyPoints = null;
        if (root.TryGetProperty("keyPoints", out var kpEl) && kpEl.ValueKind == JsonValueKind.Array)
            keyPoints = kpEl.EnumerateArray().Select(e => e.GetString() ?? "").ToArray();

        return new ConceptExplanationDto(explanation, keyPoints);
    }

    private static GeneratedQuizDto ParseResponse(string responseJson)
    {
        using var doc = JsonDocument.Parse(responseJson);
        var root = doc.RootElement;

        var textContent = root
            .GetProperty("content")[0]
            .GetProperty("text")
            .GetString() ?? throw new InvalidOperationException("No text in response");

        // Strip markdown code blocks if present
        var json = textContent.Trim();
        if (json.StartsWith("```json")) json = json[7..];
        if (json.StartsWith("```")) json = json[3..];
        if (json.EndsWith("```")) json = json[..^3];
        json = json.Trim();

        using var quizDoc = JsonDocument.Parse(json);
        var quizRoot = quizDoc.RootElement;

        var concepts = new List<ConceptDto>();
        if (quizRoot.TryGetProperty("concepts", out var conceptsEl))
        {
            foreach (var c in conceptsEl.EnumerateArray())
            {
                concepts.Add(new ConceptDto(
                    c.GetProperty("name").GetString() ?? "",
                    c.GetProperty("description").GetString() ?? ""));
            }
        }

        var questions = new List<QuestionDto>();
        if (quizRoot.TryGetProperty("questions", out var questionsEl))
        {
            foreach (var q in questionsEl.EnumerateArray())
            {
                var optionsEl = q.GetProperty("options");
                var options = optionsEl.EnumerateArray()
                    .Select(o => o.GetString() ?? "")
                    .ToArray();

                int? conceptIndex = null;
                if (q.TryGetProperty("conceptIndex", out var ciEl) && ciEl.ValueKind == JsonValueKind.Number)
                    conceptIndex = ciEl.GetInt32();

                questions.Add(new QuestionDto(
                    Guid.NewGuid(),
                    q.GetProperty("text").GetString() ?? "",
                    options,
                    q.GetProperty("correctOptionIndex").GetInt32(),
                    q.GetProperty("explanation").GetString() ?? "",
                    conceptIndex));
            }
        }

        return new GeneratedQuizDto(concepts, questions);
    }
}
