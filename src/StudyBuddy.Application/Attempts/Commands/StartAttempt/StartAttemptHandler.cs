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

        var latestQuiz = await db.Quizzes
            .Where(q => q.CourseId == command.CourseId)
            .OrderByDescending(q => q.GeneratedAt)
            .FirstOrDefaultAsync(ct);

        if (latestQuiz is null)
            return Result.Failure<AttemptDto>("NO_QUIZ", "No quiz available for this course. Generate a quiz first.");

        var questions = await db.Questions
            .AsNoTracking()
            .Where(q => q.QuizId == latestQuiz.Id)
            .ToListAsync(ct);

        if (questions.Count == 0)
            return Result.Failure<AttemptDto>("NO_QUESTIONS", "This quiz has no questions.");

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
