using Mediator;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Courses.Queries.GetCourseMaterials;

public sealed record GetCourseMaterialsQuery(Guid CourseId) : IQuery<List<MaterialSummaryDto>>;
