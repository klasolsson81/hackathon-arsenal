using StudyBuddy.Domain.Enums;

namespace StudyBuddy.Domain.Entities;

public class Material
{
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }
    public MaterialType Type { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public Course? Course { get; set; }
}
