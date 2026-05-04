using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Courses.Queries.GetCourses;

public sealed class GetCoursesHandler(IAppDbContext db)
    : IQueryHandler<GetCoursesQuery, List<CourseDto>>
{
    public async ValueTask<List<CourseDto>> Handle(GetCoursesQuery query, CancellationToken ct)
    {
        return await db.Courses
            .AsNoTracking()
            .Select(c => new CourseDto(
                c.Id,
                c.Name,
                c.MasteryScore == null ? 0 : (c.MasteryScore.TotalCount == 0 ? 0 : (double)c.MasteryScore.CorrectCount / c.MasteryScore.TotalCount * 100),
                c.Quizzes.SelectMany(q => q.Questions).Count()))
            .ToListAsync(ct);
    }
}
