using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Courses.Queries.GetCourseProgress;

public sealed class GetCourseProgressHandler(IAppDbContext db)
    : IQueryHandler<GetCourseProgressQuery, CourseProgressDto?>
{
    public async ValueTask<CourseProgressDto?> Handle(GetCourseProgressQuery query, CancellationToken ct)
    {
        var courseExists = await db.Courses.AnyAsync(c => c.Id == query.CourseId, ct);
        if (!courseExists)
            return null;

        var mastery = await db.MasteryScores
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CourseId == query.CourseId, ct);

        var totalQuestions = await db.Questions
            .Where(q => db.Quizzes.Any(qz => qz.Id == q.QuizId && qz.CourseId == query.CourseId))
            .CountAsync(ct);

        var attempted = mastery?.TotalCount ?? 0;
        var correct = mastery?.CorrectCount ?? 0;
        var masteryPercent = mastery?.Percentage ?? 0.0;

        var last10 = await db.AttemptAnswers
            .Join(db.Attempts, aa => aa.AttemptId, a => a.Id,
                (aa, a) => new { aa.IsCorrect, aa.AnsweredAt, a.CourseId })
            .Where(x => x.CourseId == query.CourseId)
            .OrderByDescending(x => x.AnsweredAt)
            .Take(10)
            .Select(x => x.IsCorrect)
            .ToListAsync(ct);

        var streak = 0;
        foreach (var isCorrect in last10)
        {
            if (isCorrect) streak++;
            else break;
        }

        var readiness = masteryPercent > 80 && streak > 5 ? "redo" : "fortsätt plugga";

        return new CourseProgressDto(totalQuestions, attempted, correct, masteryPercent, streak, readiness);
    }
}
