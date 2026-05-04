using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Courses.Queries.GetCourse;

public sealed class GetCourseHandler(IAppDbContext db)
    : IQueryHandler<GetCourseQuery, CourseDetailDto?>
{
    public async ValueTask<CourseDetailDto?> Handle(GetCourseQuery query, CancellationToken ct)
    {
        var course = await db.Courses
            .AsNoTracking()
            .Include(c => c.MasteryScore)
            .Include(c => c.Quizzes)
                .ThenInclude(q => q.Questions)
            .FirstOrDefaultAsync(c => c.Id == query.Id, ct);

        if (course is null) return null;

        var mastery = course.MasteryScore;
        var masteryPct = mastery is null ? 0
            : mastery.TotalCount == 0 ? 0
            : (double)mastery.CorrectCount / mastery.TotalCount * 100;

        var quizSummaries = course.Quizzes
            .Select(q => new QuizSummaryDto(q.Id, q.GeneratedAt, q.Questions.Count))
            .ToList();

        var totalQuestions = course.Quizzes.Sum(q => q.Questions.Count);

        return new CourseDetailDto(
            course.Id,
            course.Name,
            masteryPct,
            totalQuestions,
            quizSummaries);
    }
}
