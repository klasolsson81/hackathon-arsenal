namespace StudyBuddy.Domain.Entities;

public class Attempt
{
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public Course? Course { get; set; }
    public List<AttemptAnswer> Answers { get; set; } = [];
}
