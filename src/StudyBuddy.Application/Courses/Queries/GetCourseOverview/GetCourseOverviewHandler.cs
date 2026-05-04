using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.Courses.Queries.GetCourseConcepts;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Courses.Queries.GetCourseOverview;

public sealed class GetCourseOverviewHandler(
    IAppDbContext db,
    IMediator mediator,
    IAiQuizGenerator ai,
    IMemoryCache cache)
    : IQueryHandler<GetCourseOverviewQuery, CourseOverviewDto?>
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(5);

    public async ValueTask<CourseOverviewDto?> Handle(GetCourseOverviewQuery query, CancellationToken ct)
    {
        var course = await db.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == query.CourseId, ct);
        if (course is null)
            return null;

        var cacheKey = $"overview:{query.CourseId}";
        if (cache.TryGetValue(cacheKey, out CourseOverviewDto? cached))
            return cached;

        var concepts = await mediator.Send(new GetCourseConceptsQuery(query.CourseId), ct);
        var tested = concepts.Where(c => c.MasteryPercent.HasValue).ToList();

        var weakest = tested.MinBy(c => c.MasteryPercent);
        var strongest = tested.MaxBy(c => c.MasteryPercent);

        string? summary = null;
        string? recommendation = null;

        var materials = await db.Materials
            .AsNoTracking()
            .Where(m => m.CourseId == query.CourseId)
            .ToListAsync(ct);

        if (materials.Count > 0)
        {
            try
            {
                var conceptSummary = tested.Count > 0
                    ? string.Join(", ", tested.Select(c => $"{c.Name} ({c.MasteryPercent:F0}%)"))
                    : "inga testade ännu";

                var systemPrompt = "Du är en studiecoach som ger korta, motiverande sammanfattningar på svenska. Svara ALLTID med JSON och ingenting annat.";
                var userPrompt = $$$"""
                    Kurs: {{{course.Name}}}
                    Antal material: {{{materials.Count}}}
                    Konceptmastery: {{{conceptSummary}}}

                    Svara EXAKT med detta JSON:
                    {{"summary": "1-2 meningar om kursens status", "recommendation": "1 konkret rekommendation vad studenten bör fokusera på"}}
                    """;

                var json = await ai.GenerateSummaryAsync(systemPrompt, userPrompt, ct);
                using var doc = JsonDocument.Parse(json);
                summary = doc.RootElement.TryGetProperty("summary", out var s) ? s.GetString() : null;
                recommendation = doc.RootElement.TryGetProperty("recommendation", out var r) ? r.GetString() : null;
            }
            catch
            {
                // AI unavailable — overview still returned without text
            }
        }

        var result = new CourseOverviewDto(
            summary,
            weakest?.Name,
            weakest?.MasteryPercent,
            strongest?.Name,
            strongest?.MasteryPercent,
            recommendation);

        cache.Set(cacheKey, result, CacheTtl);
        return result;
    }
}
