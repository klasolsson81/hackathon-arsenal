namespace StudyBuddy.Application.DTOs;

public record CourseOverviewDto(
    string? Summary,
    string? WeakestConceptName,
    double? WeakestConceptMastery,
    string? StrongestConceptName,
    double? StrongestConceptMastery,
    string? Recommendation);
