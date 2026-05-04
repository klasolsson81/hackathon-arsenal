using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Attempts.Queries.GetAttempt;

public sealed class GetAttemptHandler(IAppDbContext db)
    : IQueryHandler<GetAttemptQuery, AttemptDto?>
{
    public async ValueTask<AttemptDto?> Handle(GetAttemptQuery query, CancellationToken ct)
    {
        var attempt = await db.Attempts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == query.AttemptId, ct);

        if (attempt is null) return null;

        var questions = await db.Questions
            .AsNoTracking()
            .Where(q => q.Quiz!.CourseId == attempt.CourseId)
            .Select(q => new QuestionDto(q.Id, q.Text, q.Options, q.CorrectOptionIndex, q.Explanation))
            .ToListAsync(ct);

        return new AttemptDto(attempt.Id, attempt.CourseId, questions);
    }
}
