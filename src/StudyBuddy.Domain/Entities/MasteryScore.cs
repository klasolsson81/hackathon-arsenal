namespace StudyBuddy.Domain.Entities;

public class MasteryScore
{
    public Guid CourseId { get; set; }
    public int CorrectCount { get; set; }
    public int TotalCount { get; set; }
    public DateTime LastUpdatedAt { get; set; }
    public Course? Course { get; set; }

    public double Percentage => TotalCount == 0 ? 0 : (double)CorrectCount / TotalCount * 100;
}
