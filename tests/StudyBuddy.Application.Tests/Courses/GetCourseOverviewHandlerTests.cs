using FluentAssertions;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Moq;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.Courses.Queries.GetCourseConcepts;
using StudyBuddy.Application.Courses.Queries.GetCourseOverview;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Domain.Enums;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Application.Tests.Courses;

public class GetCourseOverviewHandlerTests
{
    private static AppDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static IMemoryCache CreateCache() =>
        new MemoryCache(Options.Create(new MemoryCacheOptions()));

    [Fact]
    public async Task GetCourseOverview_CourseNotFound_ReturnsNull()
    {
        using var db = CreateDb();
        var mediatorMock = new Mock<IMediator>();
        var aiMock = new Mock<IAiQuizGenerator>();
        using var cache = CreateCache();

        var handler = new GetCourseOverviewHandler(db, mediatorMock.Object, aiMock.Object, cache);
        var result = await handler.Handle(new GetCourseOverviewQuery(Guid.NewGuid()), CancellationToken.None);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetCourseOverview_CourseWithNoMaterial_ReturnsDtoWithNullSummary()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Tom kurs", CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var mediatorMock = new Mock<IMediator>();
        mediatorMock
            .Setup(m => m.Send(It.IsAny<GetCourseConceptsQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ConceptMasteryDto>());

        var aiMock = new Mock<IAiQuizGenerator>();
        using var cache = CreateCache();

        var handler = new GetCourseOverviewHandler(db, mediatorMock.Object, aiMock.Object, cache);
        var result = await handler.Handle(new GetCourseOverviewQuery(courseId), CancellationToken.None);

        result.Should().NotBeNull();
        result!.Summary.Should().BeNull();
        result.WeakestConceptName.Should().BeNull();
        aiMock.Verify(a => a.GenerateSummaryAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetCourseOverview_AiFailure_ReturnsFallbackDtoWithNullSummary()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });
        db.Materials.Add(new Material { Id = Guid.NewGuid(), CourseId = courseId, Type = MaterialType.Text, Content = "text", CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var mediatorMock = new Mock<IMediator>();
        mediatorMock
            .Setup(m => m.Send(It.IsAny<GetCourseConceptsQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ConceptMasteryDto>());

        var aiMock = new Mock<IAiQuizGenerator>();
        aiMock
            .Setup(a => a.GenerateSummaryAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("Anthropic unreachable"));

        using var cache = CreateCache();

        var handler = new GetCourseOverviewHandler(db, mediatorMock.Object, aiMock.Object, cache);
        var result = await handler.Handle(new GetCourseOverviewQuery(courseId), CancellationToken.None);

        result.Should().NotBeNull();
        result!.Summary.Should().BeNull();
    }

    [Fact]
    public async Task GetCourseOverview_WithConceptsAndAi_ReturnsWeakestAndStrongest()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });
        db.Materials.Add(new Material { Id = Guid.NewGuid(), CourseId = courseId, Type = MaterialType.Text, Content = "text", CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var concepts = new List<ConceptMasteryDto>
        {
            new(Guid.NewGuid(), "Routing", 3, 1, 4, 25.0, "weak"),
            new(Guid.NewGuid(), "DI", 3, 4, 4, 100.0, "strong")
        };

        var mediatorMock = new Mock<IMediator>();
        mediatorMock
            .Setup(m => m.Send(It.IsAny<GetCourseConceptsQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(concepts);

        var aiMock = new Mock<IAiQuizGenerator>();
        aiMock
            .Setup(a => a.GenerateSummaryAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("{\"summary\": \"Bra jobbat!\", \"recommendation\": \"Fokusera på Routing\"}");

        using var cache = CreateCache();

        var handler = new GetCourseOverviewHandler(db, mediatorMock.Object, aiMock.Object, cache);
        var result = await handler.Handle(new GetCourseOverviewQuery(courseId), CancellationToken.None);

        result!.WeakestConceptName.Should().Be("Routing");
        result.WeakestConceptMastery.Should().Be(25.0);
        result.StrongestConceptName.Should().Be("DI");
        result.Summary.Should().Be("Bra jobbat!");
        result.Recommendation.Should().Be("Fokusera på Routing");
    }
}
