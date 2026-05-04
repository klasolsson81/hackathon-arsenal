using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Attempts.Commands.StartAttempt;

public sealed class StartAttemptHandler(IAppDbContext db, IDateTimeProvider time)
    : ICommandHandler<StartAttemptCommand, Result<AttemptDto>>
{
    public async ValueTask<Result<AttemptDto>> Handle(StartAttemptCommand command, CancellationToken ct)
    {
        var courseExists = await db.Courses.AnyAsync(c => c.Id == command.CourseId, ct);
        if (!courseExists)
            return Result.Failure<AttemptDto>("NOT_FOUND", $"Course {command.CourseId} not found");

        var questions = await db.Questions
            .AsNoTracking()
            .Where(q => q.Quiz!.CourseId == command.CourseId)
            .ToListAsync(ct);

        if (questions.Count == 0)
            return Result.Failure<AttemptDto>("NO_QUESTIONS", "This course has no questions yet. Add some material first.");

        var attempt = new Attempt
        {
            Id = Guid.NewGuid(),
            CourseId = command.CourseId,
            StartedAt = time.UtcNow
        };

        db.Attempts.Add(attempt);
        await db.SaveChangesAsync(ct);

        var questionDtos = questions
            .Select(q => new QuestionDto(q.Id, q.Text, q.Options, q.CorrectOptionIndex, q.Explanation))
            .ToList();

        return Result.Success(new AttemptDto(attempt.Id, attempt.CourseId, questionDtos));
    }
}
