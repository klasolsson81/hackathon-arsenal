using Mediator;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Courses.Queries.GetConceptDetail;

public sealed record GetConceptDetailQuery(Guid CourseId, Guid ConceptId) : IQuery<ConceptDetailDto?>;
