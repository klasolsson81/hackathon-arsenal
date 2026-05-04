using Mediator;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Courses.Queries.GetCourseOverview;

public sealed record GetCourseOverviewQuery(Guid CourseId) : IQuery<CourseOverviewDto?>;
