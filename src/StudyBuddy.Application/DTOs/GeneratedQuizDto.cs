namespace StudyBuddy.Application.DTOs;

public record GeneratedQuizDto(List<ConceptDto> Concepts, List<QuestionDto> Questions);
public record ConceptDto(string Name, string Description);
public record QuestionDto(Guid Id, string Text, string[] Options, int CorrectOptionIndex, string Explanation, int? ConceptIndex = null);
