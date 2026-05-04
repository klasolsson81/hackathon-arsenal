namespace StudyBuddy.Domain.Entities;

public class Course
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<Material> Materials { get; set; } = [];
    public List<Quiz> Quizzes { get; set; } = [];
    public MasteryScore? MasteryScore { get; set; }
}
