namespace StudyBuddy.Application.DTOs;

public record AnswerResultDto(bool IsCorrect, string Explanation, double NewMasteryPercentage);
