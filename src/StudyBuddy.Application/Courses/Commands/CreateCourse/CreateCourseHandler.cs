using Mediator;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Courses.Commands.CreateCourse;

public sealed class CreateCourseHandler(IAppDbContext db, IDateTimeProvider time)
    : ICommandHandler<CreateCourseCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateCourseCommand command, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(command.Name))
            return Result.Failure<Guid>("VALIDATION", "Name is required");

        var course = new Course
        {
            Id = Guid.NewGuid(),
            Name = command.Name.Trim(),
            CreatedAt = time.UtcNow
        };

        db.Courses.Add(course);
        await db.SaveChangesAsync(ct);
        return Result.Success(course.Id);
    }
}
