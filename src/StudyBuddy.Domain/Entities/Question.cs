namespace StudyBuddy.Domain.Entities;

public class Question
{
    public Guid Id { get; set; }
    public Guid QuizId { get; set; }
    public Guid? ConceptId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string[] Options { get; set; } = [];
    public int CorrectOptionIndex { get; set; }
    public string Explanation { get; set; } = string.Empty;
    public Quiz? Quiz { get; set; }
    public Concept? Concept { get; set; }
}
