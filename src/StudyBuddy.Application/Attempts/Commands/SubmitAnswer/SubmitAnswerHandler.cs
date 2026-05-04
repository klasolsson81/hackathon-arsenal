using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Attempts.Commands.SubmitAnswer;

public sealed class SubmitAnswerHandler(IAppDbContext db, IDateTimeProvider time)
    : ICommandHandler<SubmitAnswerCommand, Result<AnswerResultDto>>
{
    public async ValueTask<Result<AnswerResultDto>> Handle(SubmitAnswerCommand command, CancellationToken ct)
    {
        var attempt = await db.Attempts
            .FirstOrDefaultAsync(a => a.Id == command.AttemptId, ct);

        if (attempt is null)
            return Result.Failure<AnswerResultDto>("NOT_FOUND", $"Attempt {command.AttemptId} not found");

        var alreadyAnswered = await db.AttemptAnswers
            .AnyAsync(a => a.AttemptId == command.AttemptId && a.QuestionId == command.QuestionId, ct);
        if (alreadyAnswered)
            return Result.Failure<AnswerResultDto>("DUPLICATE", "This question has already been answered in this attempt");

        var question = await db.Questions
            .FirstOrDefaultAsync(q => q.Id == command.QuestionId, ct);

        if (question is null)
            return Result.Failure<AnswerResultDto>("NOT_FOUND", $"Question {command.QuestionId} not found");

        var isCorrect = question.CorrectOptionIndex == command.SelectedOptionIndex;

        var answer = new AttemptAnswer
        {
            Id = Guid.NewGuid(),
            AttemptId = command.AttemptId,
            QuestionId = command.QuestionId,
            SelectedOptionIndex = command.SelectedOptionIndex,
            IsCorrect = isCorrect,
            AnsweredAt = time.UtcNow
        };

        db.AttemptAnswers.Add(answer);

        // Upsert MasteryScore
        var masteryScore = await db.MasteryScores
            .FirstOrDefaultAsync(m => m.CourseId == attempt.CourseId, ct);

        if (masteryScore is null)
        {
            masteryScore = new MasteryScore
            {
                CourseId = attempt.CourseId,
                CorrectCount = isCorrect ? 1 : 0,
                TotalCount = 1,
                LastUpdatedAt = time.UtcNow
            };
            db.MasteryScores.Add(masteryScore);
        }
        else
        {
            masteryScore.CorrectCount += isCorrect ? 1 : 0;
            masteryScore.TotalCount += 1;
            masteryScore.LastUpdatedAt = time.UtcNow;
        }

        await db.SaveChangesAsync(ct);

        var newMasteryPct = masteryScore.TotalCount == 0
            ? 0
            : (double)masteryScore.CorrectCount / masteryScore.TotalCount * 100;

        return Result.Success(new AnswerResultDto(isCorrect, question.Explanation, newMasteryPct));
    }
}
