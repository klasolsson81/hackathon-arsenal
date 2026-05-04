using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Exercises.Commands.StartExercise;

public sealed class StartExerciseHandler(
    IAppDbContext db,
    IDateTimeProvider time,
    IAiQuizGenerator ai)
    : ICommandHandler<StartExerciseCommand, Result<ExerciseStartedDto>>
{
    private const int MinExistingQuestions = 3;
    private const int MaxExerciseQuestions = 5;

    public async ValueTask<Result<ExerciseStartedDto>> Handle(StartExerciseCommand command, CancellationToken ct)
    {
        var concept = await db.Concepts
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == command.ConceptId && c.CourseId == command.CourseId, ct);

        if (concept is null)
            return Result.Failure<ExerciseStartedDto>("NOT_FOUND", $"Concept {command.ConceptId} not found in course {command.CourseId}");

        var existingQuestions = await db.Questions
            .AsNoTracking()
            .Where(q => q.ConceptId == command.ConceptId)
            .Take(MaxExerciseQuestions)
            .ToListAsync(ct);

        var quiz = new Quiz
        {
            Id = Guid.NewGuid(),
            CourseId = command.CourseId,
            GeneratedAt = time.UtcNow
        };
        db.Quizzes.Add(quiz);

        if (existingQuestions.Count >= MinExistingQuestions)
        {
            foreach (var q in existingQuestions)
            {
                db.Questions.Add(new Question
                {
                    Id = Guid.NewGuid(),
                    QuizId = quiz.Id,
                    ConceptId = command.ConceptId,
                    Text = q.Text,
                    Options = q.Options,
                    CorrectOptionIndex = q.CorrectOptionIndex,
                    Explanation = q.Explanation
                });
            }
        }
        else
        {
            var materials = await db.Materials
                .AsNoTracking()
                .Where(m => m.CourseId == command.CourseId)
                .ToListAsync(ct);

            if (materials.Count == 0)
                return Result.Failure<ExerciseStartedDto>("NO_MATERIAL", "No material found for this course.");

            var content = $"Fokusera på konceptet: {concept.Name}\n\n{string.Join("\n\n---\n\n", materials.Select(m => m.Content))}";

            GeneratedQuizDto generated;
            try
            {
                generated = await ai.GenerateQuizAsync(content, ct);
            }
            catch (Exception ex)
            {
                return Result.Failure<ExerciseStartedDto>("AI_ERROR", $"Exercise generation failed: {ex.Message}");
            }

            foreach (var q in generated.Questions.Take(MaxExerciseQuestions))
            {
                db.Questions.Add(new Question
                {
                    Id = Guid.NewGuid(),
                    QuizId = quiz.Id,
                    ConceptId = command.ConceptId,
                    Text = q.Text,
                    Options = q.Options,
                    CorrectOptionIndex = q.CorrectOptionIndex,
                    Explanation = q.Explanation
                });
            }
        }

        await db.SaveChangesAsync(ct);

        var questionCount = await db.Questions.CountAsync(q => q.QuizId == quiz.Id, ct);
        return Result.Success(new ExerciseStartedDto(quiz.Id, questionCount, concept.Name));
    }
}
