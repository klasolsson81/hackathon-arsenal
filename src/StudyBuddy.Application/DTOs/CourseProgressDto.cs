namespace StudyBuddy.Application.DTOs;

public record CourseProgressDto(
    int TotalQuestions,
    int Attempted,
    int Correct,
    double MasteryPercent,
    int Streak,
    string Readiness);
