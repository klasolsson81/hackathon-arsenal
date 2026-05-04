namespace StudyBuddy.Application.DTOs;

public record ConceptDetailDto(
    Guid Id,
    string Name,
    string? Explanation,
    string[]? KeyPoints,
    List<ConceptMaterialDto> Materials,
    ConceptMasteryDetailDto Mastery);

public record ConceptMaterialDto(
    Guid Id,
    string FileName,
    string MaterialType,
    DateTime CreatedAt);

public record ConceptMasteryDetailDto(
    int QuestionCount,
    int CorrectAnswers,
    int TotalAnswers,
    double MasteryPercent,
    string Status);
