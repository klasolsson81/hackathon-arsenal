namespace StudyBuddy.Domain.Entities;

public class Concept
{
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Course? Course { get; set; }
}
