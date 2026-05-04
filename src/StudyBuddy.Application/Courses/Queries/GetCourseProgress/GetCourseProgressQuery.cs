using Mediator;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Courses.Queries.GetCourseProgress;

public sealed record GetCourseProgressQuery(Guid CourseId) : IQuery<CourseProgressDto?>;
