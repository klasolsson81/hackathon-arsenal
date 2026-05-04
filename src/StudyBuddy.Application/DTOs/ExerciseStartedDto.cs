namespace StudyBuddy.Application.DTOs;

public record ExerciseStartedDto(Guid QuizId, int QuestionCount, string ConceptName);
