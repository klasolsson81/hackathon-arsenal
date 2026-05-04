using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Domain.Enums;

namespace StudyBuddy.Application.Courses.Commands.AddYoutubeMaterial;

public sealed class AddYoutubeMaterialHandler(
    IAppDbContext db,
    IDateTimeProvider time,
    IYoutubeTranscriptFetcher transcriptFetcher)
    : ICommandHandler<AddYoutubeMaterialCommand, Result<MaterialAddedDto>>
{
    public async ValueTask<Result<MaterialAddedDto>> Handle(AddYoutubeMaterialCommand command, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(command.YoutubeUrl))
            return Result.Failure<MaterialAddedDto>("VALIDATION", "YoutubeUrl is required");

        var courseExists = await db.Courses.AnyAsync(c => c.Id == command.CourseId, ct);
        if (!courseExists)
            return Result.Failure<MaterialAddedDto>("NOT_FOUND", $"Course {command.CourseId} not found");

        string? transcript;
        try
        {
            transcript = await transcriptFetcher.FetchTranscriptAsync(command.YoutubeUrl, ct);
        }
        catch (Exception ex)
        {
            return Result.Failure<MaterialAddedDto>("YOUTUBE_ERROR", $"Could not fetch video: {ex.Message}");
        }

        if (transcript is null)
            return Result.Failure<MaterialAddedDto>("NO_CAPTIONS", "This video has no captions. Try a video with subtitles enabled.");

        var material = new Material
        {
            Id = Guid.NewGuid(),
            CourseId = command.CourseId,
            Type = MaterialType.YouTube,
            Content = transcript,
            CreatedAt = time.UtcNow
        };
        db.Materials.Add(material);
        await db.SaveChangesAsync(ct);

        return Result.Success(new MaterialAddedDto(material.Id, command.YoutubeUrl, material.Type.ToString(), transcript.Length));
    }
}
