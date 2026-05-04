using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Common.Interfaces;

public interface IAiQuizGenerator
{
    Task<GeneratedQuizDto> GenerateQuizAsync(string content, CancellationToken cancellationToken = default);
    Task<string> ExplainAsync(string questionText, string correctAnswer, string wrongAnswer, CancellationToken cancellationToken = default);
    Task<string> GenerateSummaryAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default);
    Task<ConceptExplanationDto> GenerateConceptExplanationAsync(string conceptName, string courseName, string? materialExcerpt, CancellationToken cancellationToken = default);
}
