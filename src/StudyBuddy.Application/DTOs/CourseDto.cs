namespace StudyBuddy.Application.DTOs;

public record CourseDto(Guid Id, string Name, double MasteryPercentage, int QuestionCount);

public record QuizSummaryDto(Guid Id, DateTime GeneratedAt, int QuestionCount);

public record CourseDetailDto(
    Guid Id,
    string Name,
    double MasteryPercentage,
    int QuestionCount,
    List<QuizSummaryDto> Quizzes);
