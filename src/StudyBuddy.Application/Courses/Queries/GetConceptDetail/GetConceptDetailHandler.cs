using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Enums;

namespace StudyBuddy.Application.Courses.Queries.GetConceptDetail;

public sealed class GetConceptDetailHandler(
    IAppDbContext db,
    IAiQuizGenerator ai,
    IMemoryCache cache)
    : IQueryHandler<GetConceptDetailQuery, ConceptDetailDto?>
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(10);

    public async ValueTask<ConceptDetailDto?> Handle(GetConceptDetailQuery query, CancellationToken ct)
    {
        var concept = await db.Concepts
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == query.ConceptId && c.CourseId == query.CourseId, ct);

        if (concept is null)
            return null;

        var course = await db.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == query.CourseId, ct);

        if (course is null)
            return null;

        var questionIds = await db.Questions
            .AsNoTracking()
            .Where(q => q.ConceptId == concept.Id)
            .Select(q => q.Id)
            .ToListAsync(ct);

        var questionCount = questionIds.Count;

        int totalAnswers = 0;
        int correctAnswers = 0;

        if (questionIds.Count > 0)
        {
            var answerStats = await db.AttemptAnswers
                .AsNoTracking()
                .Where(aa => questionIds.Contains(aa.QuestionId))
                .GroupBy(aa => aa.QuestionId)
                .Select(g => new { Total = g.Count(), Correct = g.Count(a => a.IsCorrect) })
                .ToListAsync(ct);

            foreach (var s in answerStats)
            {
                totalAnswers += s.Total;
                correctAnswers += s.Correct;
            }
        }

        double masteryPercent = totalAnswers > 0
            ? Math.Round((double)correctAnswers / totalAnswers * 100, 1)
            : 0;

        var status = totalAnswers == 0 ? "untested" : masteryPercent switch
        {
            < 50 => "weak",
            < 80 => "ok",
            _ => "strong"
        };

        var mastery = new ConceptMasteryDetailDto(questionCount, correctAnswers, totalAnswers, masteryPercent, status);

        var materials = await GetMaterialsForConceptAsync(query.ConceptId, query.CourseId, ct);

        var cacheKey = $"concept-detail:{query.ConceptId}";
        if (cache.TryGetValue(cacheKey, out (string? explanation, string[]? keyPoints) cachedAi))
        {
            return new ConceptDetailDto(concept.Id, concept.Name, cachedAi.explanation, cachedAi.keyPoints, materials, mastery);
        }

        string? explanation = null;
        string[]? keyPoints = null;

        try
        {
            var excerpt = materials.Count > 0
                ? await GetMaterialExcerptAsync(materials[0].Id, ct)
                : null;

            var aiResult = await ai.GenerateConceptExplanationAsync(concept.Name, course.Name, excerpt, ct);
            explanation = aiResult.Explanation;
            keyPoints = aiResult.KeyPoints;
        }
        catch
        {
            // AI unavailable — return fallback without explanation
        }

        cache.Set(cacheKey, (explanation, keyPoints), CacheTtl);

        return new ConceptDetailDto(concept.Id, concept.Name, explanation, keyPoints, materials, mastery);
    }

    private async Task<List<ConceptMaterialDto>> GetMaterialsForConceptAsync(Guid conceptId, Guid courseId, CancellationToken ct)
    {
        var materialIds = await db.Questions
            .AsNoTracking()
            .Where(q => q.ConceptId == conceptId)
            .Join(db.Quizzes.AsNoTracking().Where(qz => qz.MaterialId.HasValue),
                  q => q.QuizId,
                  qz => qz.Id,
                  (q, qz) => qz.MaterialId!.Value)
            .Distinct()
            .ToListAsync(ct);

        if (materialIds.Count == 0)
            return [];

        var materials = await db.Materials
            .AsNoTracking()
            .Where(m => materialIds.Contains(m.Id) && m.CourseId == courseId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync(ct);

        return materials
            .Select(m => new ConceptMaterialDto(
                m.Id,
                DeriveFileName(m.Type, m.Content),
                m.Type.ToString(),
                m.CreatedAt))
            .ToList();
    }

    private async Task<string?> GetMaterialExcerptAsync(Guid materialId, CancellationToken ct)
    {
        var content = await db.Materials
            .AsNoTracking()
            .Where(m => m.Id == materialId)
            .Select(m => m.Content)
            .FirstOrDefaultAsync(ct);

        if (content is null) return null;
        return content.Length > 1000 ? content[..1000] : content;
    }

    private static string DeriveFileName(MaterialType type, string content) => type switch
    {
        MaterialType.PDF => "PDF document",
        MaterialType.YouTube => "YouTube video",
        MaterialType.GitHub => "GitHub repository",
        _ => content.Length > 60 ? content[..60].TrimEnd() + "..." : content.Trim()
    };
}
