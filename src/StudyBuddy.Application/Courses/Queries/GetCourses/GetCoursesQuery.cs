using Mediator;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Courses.Queries.GetCourses;

public sealed record GetCoursesQuery : IQuery<List<CourseDto>>;
