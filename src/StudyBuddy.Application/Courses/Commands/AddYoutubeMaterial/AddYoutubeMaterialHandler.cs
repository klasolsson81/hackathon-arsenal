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
    IYoutubeTranscriptFetcher transcriptFetcher,
    IAiQuizGenerator aiQuizGenerator)
    : ICommandHandler<AddYoutubeMaterialCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(AddYoutubeMaterialCommand command, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(command.YoutubeUrl))
            return Result.Failure<Guid>("VALIDATION", "YoutubeUrl is required");

        var courseExists = await db.Courses.AnyAsync(c => c.Id == command.CourseId, ct);
        if (!courseExists)
            return Result.Failure<Guid>("NOT_FOUND", $"Course {command.CourseId} not found");

        string? transcript;
        try
        {
            transcript = await transcriptFetcher.FetchTranscriptAsync(command.YoutubeUrl, ct);
        }
        catch (Exception ex)
        {
            return Result.Failure<Guid>("YOUTUBE_ERROR", $"Could not fetch video: {ex.Message}");
        }

        if (transcript is null)
            return Result.Failure<Guid>("NO_CAPTIONS", "This video has no captions. Try a video with subtitles enabled.");

        var material = new Material
        {
            Id = Guid.NewGuid(),
            CourseId = command.CourseId,
            Type = MaterialType.YouTube,
            Content = transcript,
            CreatedAt = time.UtcNow
        };
        db.Materials.Add(material);

        GeneratedQuizDto generated;
        try
        {
            generated = await aiQuizGenerator.GenerateQuizAsync(transcript, ct);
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
