using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Courses.Queries.GetCourseConcepts;

public sealed class GetCourseConceptsHandler(IAppDbContext db)
    : IQueryHandler<GetCourseConceptsQuery, List<ConceptMasteryDto>>
{
    public async ValueTask<List<ConceptMasteryDto>> Handle(GetCourseConceptsQuery query, CancellationToken ct)
    {
        var concepts = await db.Concepts
            .AsNoTracking()
            .Where(c => c.CourseId == query.CourseId)
            .ToListAsync(ct);

        if (concepts.Count == 0)
            return [];

        var conceptIds = concepts.Select(c => c.Id).ToHashSet();

        var questionsByConceptId = await db.Questions
            .AsNoTracking()
            .Where(q => q.ConceptId != null && conceptIds.Contains(q.ConceptId.Value))
            .GroupBy(q => q.ConceptId!.Value)
            .Select(g => new { ConceptId = g.Key, Count = g.Count(), QuestionIds = g.Select(q => q.Id).ToList() })
            .ToListAsync(ct);

        var allQuestionIds = questionsByConceptId.SelectMany(g => g.QuestionIds).ToHashSet();

        var answerStats = await db.AttemptAnswers
            .AsNoTracking()
            .Where(aa => allQuestionIds.Contains(aa.QuestionId))
            .GroupBy(aa => aa.QuestionId)
            .Select(g => new { QuestionId = g.Key, Total = g.Count(), Correct = g.Count(a => a.IsCorrect) })
            .ToListAsync(ct);

        var answersByQuestion = answerStats.ToDictionary(a => a.QuestionId);

        var result = new List<ConceptMasteryDto>();
        foreach (var concept in concepts)
        {
            var qGroup = questionsByConceptId.FirstOrDefault(g => g.ConceptId == concept.Id);
            var questionCount = qGroup?.Count ?? 0;
            var totalAnswers = 0;
            var correctAnswers = 0;

            if (qGroup is not null)
            {
                foreach (var qId in qGroup.QuestionIds)
                {
                    if (answersByQuestion.TryGetValue(qId, out var stats))
                    {
                        totalAnswers += stats.Total;
                        correctAnswers += stats.Correct;
                    }
                }
            }

            double? masteryPercent = totalAnswers > 0
                ? Math.Round((double)correctAnswers / totalAnswers * 100, 1)
                : null;

            var status = masteryPercent switch
            {
                null => "untested",
                < 50 => "weak",
                < 80 => "ok",
                _ => "strong"
            };

            result.Add(new ConceptMasteryDto(
                concept.Id,
                concept.Name,
                questionCount,
                correctAnswers,
                totalAnswers,
                masteryPercent,
                status));
        }

        return result;
    }
}
