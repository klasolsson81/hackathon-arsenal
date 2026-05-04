using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Quizzes.Commands.GenerateQuiz;

public sealed class GenerateQuizHandler(
    IAppDbContext db,
    IDateTimeProvider time,
    IAiQuizGenerator aiQuizGenerator)
    : ICommandHandler<GenerateQuizCommand, Result<QuizGeneratedDto>>
{
    public async ValueTask<Result<QuizGeneratedDto>> Handle(GenerateQuizCommand command, CancellationToken ct)
    {
        var courseExists = await db.Courses.AnyAsync(c => c.Id == command.CourseId, ct);
        if (!courseExists)
            return Result.Failure<QuizGeneratedDto>("NOT_FOUND", $"Course {command.CourseId} not found");

        var materialsQuery = db.Materials.Where(m => m.CourseId == command.CourseId);
        if (command.MaterialIds is { Count: > 0 })
            materialsQuery = materialsQuery.Where(m => command.MaterialIds.Contains(m.Id));

        var materials = await materialsQuery.AsNoTracking().ToListAsync(ct);
        if (materials.Count == 0)
            return Result.Failure<QuizGeneratedDto>("NO_MATERIAL", "No material found for this course. Add some material first.");

        var concatenatedContent = string.Join("\n\n---\n\n", materials.Select(m => m.Content));

        GeneratedQuizDto generated;
        try
        {
            generated = await aiQuizGenerator.GenerateQuizAsync(concatenatedContent, ct);
        }
        catch (Exception ex)
        {
            return Result.Failure<QuizGeneratedDto>("AI_ERROR", $"Quiz generation failed: {ex.Message}");
        }

        var quiz = new Quiz
        {
            Id = Guid.NewGuid(),
            CourseId = command.CourseId,
            GeneratedAt = time.UtcNow
        };
        db.Quizzes.Add(quiz);

        foreach (var q in generated.Questions)
        {
            db.Questions.Add(new Question
            {
                Id = Guid.NewGuid(),
                QuizId = quiz.Id,
                Text = q.Text,
                Options = q.Options,
                CorrectOptionIndex = q.CorrectOptionIndex,
                Explanation = q.Explanation
            });
        }

        foreach (var c in generated.Concepts)
        {
            db.Concepts.Add(new Concept
            {
                Id = Guid.NewGuid(),
                CourseId = command.CourseId,
                Name = c.Name,
                Description = c.Description
            });
        }

        await db.SaveChangesAsync(ct);
        return Result.Success(new QuizGeneratedDto(quiz.Id, generated.Questions.Count));
    }
}
