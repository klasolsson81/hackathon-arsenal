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
    IGithubContentFetcher githubFetcher)
    : ICommandHandler<AddGithubMaterialCommand, Result<MaterialAddedDto>>
{
    public async ValueTask<Result<MaterialAddedDto>> Handle(AddGithubMaterialCommand command, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(command.RepoUrl))
            return Result.Failure<MaterialAddedDto>("VALIDATION", "RepoUrl is required");

        var courseExists = await db.Courses.AnyAsync(c => c.Id == command.CourseId, ct);
        if (!courseExists)
            return Result.Failure<MaterialAddedDto>("NOT_FOUND", $"Course {command.CourseId} not found");

        string content;
        try
        {
            content = await githubFetcher.FetchContentAsync(command.RepoUrl, ct);
        }
        catch (Exception ex)
        {
            return Result.Failure<MaterialAddedDto>("GITHUB_ERROR", $"Could not fetch repository: {ex.Message}");
        }

        if (string.IsNullOrWhiteSpace(content))
            return Result.Failure<MaterialAddedDto>("NO_CONTENT", "This repository has no README or Markdown files.");

        var material = new Material
        {
            Id = Guid.NewGuid(),
            CourseId = command.CourseId,
            Type = MaterialType.GitHub,
            Content = content,
            CreatedAt = time.UtcNow
        };
        db.Materials.Add(material);
        await db.SaveChangesAsync(ct);

        return Result.Success(new MaterialAddedDto(material.Id, command.RepoUrl, material.Type.ToString(), content.Length));
    }
}
