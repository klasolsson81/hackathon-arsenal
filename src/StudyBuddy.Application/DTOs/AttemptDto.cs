namespace StudyBuddy.Application.DTOs;

public record AttemptDto(Guid Id, Guid CourseId, List<QuestionDto> Questions);
