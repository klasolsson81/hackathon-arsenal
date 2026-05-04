using Mediator;
using StudyBuddy.Application.Common;

namespace StudyBuddy.Application.Courses.Commands.CreateCourse;

public sealed record CreateCourseCommand(string Name) : ICommand<Result<Guid>>;
