using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.Courses.Commands.AddGithubMaterial;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Domain.Enums;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Application.Tests.Courses;

public class AddGithubMaterialHandlerTests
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

    private static Mock<IAiQuizGenerator> AiMock()
    {
        var m = new Mock<IAiQuizGenerator>();
        m.Setup(g => g.GenerateQuizAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
         .ReturnsAsync(new GeneratedQuizDto(
             [new ConceptDto("DI", "Dependency Injection")],
             [new QuestionDto(Guid.NewGuid(), "Vad är DI?", ["IoC", "ORM", "API", "SDK"], 0, "DI är Inversion of Control.")]));
        return m;
    }

    [Fact]
    public async Task AddGithubMaterial_ValidRepoWithContent_CreatesQuizAndSetsTypeGitHub()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Dotnet-kurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        await db.SaveChangesAsync();

        var fetcherMock = new Mock<IGithubContentFetcher>();
        fetcherMock
            .Setup(f => f.FetchContentAsync("https://github.com/dotnet/aspnetcore", It.IsAny<CancellationToken>()))
            .ReturnsAsync("# ASP.NET Core\nThis repository contains ASP.NET Core source code.");

        var handler = new AddGithubMaterialHandler(db, TimeMock().Object, fetcherMock.Object, AiMock().Object);
        var result = await handler.Handle(new AddGithubMaterialCommand(course.Id, "https://github.com/dotnet/aspnetcore"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        var material = await db.Materials.FirstAsync();
        material.Type.Should().Be(MaterialType.GitHub);
        (await db.Quizzes.CountAsync()).Should().Be(1);
        (await db.Questions.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task AddGithubMaterial_EmptyContent_ReturnsNoContentError()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Kurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        await db.SaveChangesAsync();

        var fetcherMock = new Mock<IGithubContentFetcher>();
        fetcherMock
            .Setup(f => f.FetchContentAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("");

        var handler = new AddGithubMaterialHandler(db, TimeMock().Object, fetcherMock.Object, AiMock().Object);
        var result = await handler.Handle(new AddGithubMaterialCommand(course.Id, "https://github.com/owner/empty-repo"), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NO_CONTENT");
        (await db.Materials.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task AddGithubMaterial_FetcherThrows_ReturnsGithubError()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Kurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        await db.SaveChangesAsync();

        var fetcherMock = new Mock<IGithubContentFetcher>();
        fetcherMock
            .Setup(f => f.FetchContentAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("404 Not Found"));

        var handler = new AddGithubMaterialHandler(db, TimeMock().Object, fetcherMock.Object, AiMock().Object);
        var result = await handler.Handle(new AddGithubMaterialCommand(course.Id, "https://github.com/owner/nonexistent"), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("GITHUB_ERROR");
        result.ErrorMessage.Should().Contain("404");
    }

    [Fact]
    public async Task AddGithubMaterial_CourseNotFound_ReturnsNotFoundWithoutCallingFetcher()
    {
        using var db = CreateDb();
        var fetcherMock = new Mock<IGithubContentFetcher>();

        var handler = new AddGithubMaterialHandler(db, TimeMock().Object, fetcherMock.Object, AiMock().Object);
        var result = await handler.Handle(new AddGithubMaterialCommand(Guid.NewGuid(), "https://github.com/owner/repo"), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        fetcherMock.Verify(f => f.FetchContentAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
