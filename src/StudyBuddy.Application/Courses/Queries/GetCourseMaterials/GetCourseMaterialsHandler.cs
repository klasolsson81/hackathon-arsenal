using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Enums;

namespace StudyBuddy.Application.Courses.Queries.GetCourseMaterials;

public sealed class GetCourseMaterialsHandler(IAppDbContext db)
    : IQueryHandler<GetCourseMaterialsQuery, List<MaterialSummaryDto>>
{
    public async ValueTask<List<MaterialSummaryDto>> Handle(GetCourseMaterialsQuery query, CancellationToken ct)
    {
        var materials = await db.Materials
            .Where(m => m.CourseId == query.CourseId)
            .OrderByDescending(m => m.CreatedAt)
            .AsNoTracking()
            .ToListAsync(ct);

        var quizzes = await db.Quizzes
            .Where(q => q.CourseId == query.CourseId && q.MaterialId.HasValue)
            .Select(q => new { q.Id, MaterialId = q.MaterialId!.Value })
            .ToListAsync(ct);

        var quizIds = quizzes.Select(q => q.Id).ToList();

        var questionCountsByQuiz = await db.Questions
            .Where(q => quizIds.Contains(q.QuizId))
            .GroupBy(q => q.QuizId)
            .Select(g => new { QuizId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.QuizId, x => x.Count, ct);

        var countByMaterial = quizzes
            .GroupBy(q => q.MaterialId)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(q => questionCountsByQuiz.GetValueOrDefault(q.Id, 0)));

        return materials
            .Select(m => new MaterialSummaryDto(
                m.Id,
                DeriveFileName(m.Type, m.Content),
                m.Type.ToString(),
                m.CreatedAt,
                countByMaterial.GetValueOrDefault(m.Id, 0)))
            .ToList();
    }

    private static string DeriveFileName(MaterialType type, string content) => type switch
    {
        MaterialType.PDF => "PDF document",
        MaterialType.YouTube => "YouTube video",
        MaterialType.GitHub => "GitHub repository",
        _ => content.Length > 60 ? content[..60].TrimEnd() + "..." : content.Trim()
    };
}
