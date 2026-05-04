using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Courses.Commands.AddMaterial;

public sealed class AddMaterialHandler(
    IAppDbContext db,
    IDateTimeProvider time,
    IAiQuizGenerator aiQuizGenerator)
    : ICommandHandler<AddMaterialCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(AddMaterialCommand command, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(command.Content))
            return Result.Failure<Guid>("VALIDATION", "Content is required");

        var courseExists = await db.Courses.AnyAsync(c => c.Id == command.CourseId, ct);
        if (!courseExists)
            return Result.Failure<Guid>("NOT_FOUND", $"Course {command.CourseId} not found");

        var material = new Material
        {
            Id = Guid.NewGuid(),
            CourseId = command.CourseId,
            Type = command.Type,
            Content = command.Content,
            CreatedAt = time.UtcNow
        };

        db.Materials.Add(material);

        GeneratedQuizDto generated;
        try
        {
            generated = await aiQuizGenerator.GenerateQuizAsync(command.Content, ct);
        }
        catch (Exception ex)
        {
            return Result.Failure<Guid>("AI_ERROR", $"Quiz generation failed: {ex.Message}");
        }

        var quiz = new Quiz
        {
            Id = Guid.NewGuid(),
            CourseId = command.CourseId,
            MaterialId = material.Id,
            GeneratedAt = time.UtcNow
        };

        db.Quizzes.Add(quiz);

        foreach (var q in generated.Questions)
        {
            var question = new Question
            {
                Id = Guid.NewGuid(),
                QuizId = quiz.Id,
                Text = q.Text,
                Options = q.Options,
                CorrectOptionIndex = q.CorrectOptionIndex,
                Explanation = q.Explanation
            };
            db.Questions.Add(question);
        }

        foreach (var c in generated.Concepts)
        {
            var concept = new Concept
            {
                Id = Guid.NewGuid(),
                CourseId = command.CourseId,
                Name = c.Name,
                Description = c.Description
            };
            db.Concepts.Add(concept);
        }

        await db.SaveChangesAsync(ct);
        return Result.Success(quiz.Id);
    }
}
