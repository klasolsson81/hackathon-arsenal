using Mediator;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Courses.Queries.GetCourse;

public sealed record GetCourseQuery(Guid Id) : IQuery<CourseDetailDto?>;
