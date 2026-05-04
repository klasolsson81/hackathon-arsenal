namespace StudyBuddy.Domain.Entities;

public class Quiz
{
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }
    public Guid? MaterialId { get; set; }
    public DateTime GeneratedAt { get; set; }
    public Course? Course { get; set; }
    public List<Question> Questions { get; set; } = [];
}
