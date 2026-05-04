namespace StudyBuddy.Application.DTOs;

public record ConceptMasteryDto(
    Guid Id,
    string Name,
    int QuestionCount,
    int CorrectAnswers,
    int TotalAnswers,
    double? MasteryPercent,
    string Status);
