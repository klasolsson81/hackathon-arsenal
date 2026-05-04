using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Domain.Enums;

namespace StudyBuddy.Application.Courses.Commands.AddGithubMaterial;

public sealed class AddGithubMaterialHandler(
    IAppDbContext db,
    IDateTimeProvider time,
    IGithubContentFetcher githubFetcher,
    IAiQuizGenerator aiQuizGenerator)
    : ICommandHandler<AddGithubMaterialCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(AddGithubMaterialCommand command, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(command.RepoUrl))
            return Result.Failure<Guid>("VALIDATION", "RepoUrl is required");

        var courseExists = await db.Courses.AnyAsync(c => c.Id == command.CourseId, ct);
        if (!courseExists)
            return Result.Failure<Guid>("NOT_FOUND", $"Course {command.CourseId} not found");

        string content;
        try
        {
            content = await githubFetcher.FetchContentAsync(command.RepoUrl, ct);
        }
        catch (Exception ex)
        {
            return Result.Failure<Guid>("GITHUB_ERROR", $"Could not fetch repository: {ex.Message}");
        }

        if (string.IsNullOrWhiteSpace(content))
            return Result.Failure<Guid>("NO_CONTENT", "This repository has no README or Markdown files.");

        var material = new Material
        {
            Id = Guid.NewGuid(),
            CourseId = command.CourseId,
            Type = MaterialType.GitHub,
            Content = content,
            CreatedAt = time.UtcNow
        };
        db.Materials.Add(material);

        GeneratedQuizDto generated;
        try
        {
            generated = await aiQuizGenerator.GenerateQuizAsync(content, ct);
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
        return Result.Success(quiz.Id);
    }
}
