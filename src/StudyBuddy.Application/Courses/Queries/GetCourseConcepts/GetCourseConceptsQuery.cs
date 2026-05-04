using Mediator;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Courses.Queries.GetCourseConcepts;

public sealed record GetCourseConceptsQuery(Guid CourseId) : IQuery<List<ConceptMasteryDto>>;
