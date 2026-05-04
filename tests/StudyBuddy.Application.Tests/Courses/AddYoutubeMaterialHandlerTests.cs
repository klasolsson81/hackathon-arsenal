using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.Courses.Commands.AddYoutubeMaterial;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Application.Tests.Courses;

public class AddYoutubeMaterialHandlerTests
{
    private static AppDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static Mock<IDateTimeProvider> TimeMock()
    {
        var m = new Mock<IDateTimeProvider>();
        m.Setup(t => t.UtcNow).Returns(DateTime.UtcNow);
        return m;
    }

    [Fact]
    public async Task AddYoutubeMaterial_ValidUrlWithCaptions_SavesMaterialOnly()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Dotnet-kurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        await db.SaveChangesAsync();

        var transcriptMock = new Mock<IYoutubeTranscriptFetcher>();
        transcriptMock
            .Setup(f => f.FetchTranscriptAsync("https://youtube.com/watch?v=abc123", It.IsAny<CancellationToken>()))
            .ReturnsAsync("In this video we discuss ASP.NET Core middleware pipeline concepts.");

        var handler = new AddYoutubeMaterialHandler(db, TimeMock().Object, transcriptMock.Object);
        var result = await handler.Handle(new AddYoutubeMaterialCommand(course.Id, "https://youtube.com/watch?v=abc123"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.FileName.Should().Be("https://youtube.com/watch?v=abc123");
        result.Value.Type.Should().Be("YouTube");
        (await db.Materials.CountAsync()).Should().Be(1);
        (await db.Materials.FirstAsync()).Type.Should().Be(StudyBuddy.Domain.Enums.MaterialType.YouTube);
        (await db.Quizzes.CountAsync()).Should().Be(0);
        (await db.Questions.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task AddYoutubeMaterial_NoCaptions_ReturnsNoCaptionsError()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Kurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        await db.SaveChangesAsync();

        var transcriptMock = new Mock<IYoutubeTranscriptFetcher>();
        transcriptMock
            .Setup(f => f.FetchTranscriptAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string?)null);

        var handler = new AddYoutubeMaterialHandler(db, TimeMock().Object, transcriptMock.Object);
        var result = await handler.Handle(new AddYoutubeMaterialCommand(course.Id, "https://youtube.com/watch?v=nocaptions"), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NO_CAPTIONS");
        result.ErrorMessage.Should().Contain("captions");
        (await db.Materials.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task AddYoutubeMaterial_FetcherThrows_ReturnsYoutubeError()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Kurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        await db.SaveChangesAsync();

        var transcriptMock = new Mock<IYoutubeTranscriptFetcher>();
        transcriptMock
            .Setup(f => f.FetchTranscriptAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("Video not found"));

        var handler = new AddYoutubeMaterialHandler(db, TimeMock().Object, transcriptMock.Object);
        var result = await handler.Handle(new AddYoutubeMaterialCommand(course.Id, "https://youtube.com/watch?v=bad"), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("YOUTUBE_ERROR");
    }

    [Fact]
    public async Task AddYoutubeMaterial_CourseNotFound_ReturnsNotFoundBeforeFetching()
    {
        using var db = CreateDb();
        var transcriptMock = new Mock<IYoutubeTranscriptFetcher>();

        var handler = new AddYoutubeMaterialHandler(db, TimeMock().Object, transcriptMock.Object);
        var result = await handler.Handle(new AddYoutubeMaterialCommand(Guid.NewGuid(), "https://youtube.com/watch?v=abc"), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        transcriptMock.Verify(f => f.FetchTranscriptAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
