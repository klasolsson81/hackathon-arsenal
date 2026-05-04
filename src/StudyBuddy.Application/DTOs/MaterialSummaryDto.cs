namespace StudyBuddy.Application.DTOs;

public record MaterialSummaryDto(
    Guid Id,
    string FileName,
    string MaterialType,
    DateTime CreatedAt,
    int QuestionCount);
