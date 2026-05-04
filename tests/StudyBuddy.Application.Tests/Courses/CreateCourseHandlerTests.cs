using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.Courses.Commands.CreateCourse;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Application.Tests.Courses;

public class CreateCourseHandlerTests
{
    private static AppDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static Mock<IDateTimeProvider> CreateTimeMock(DateTime utcNow)
    {
        var mock = new Mock<IDateTimeProvider>();
        mock.Setup(t => t.UtcNow).Returns(utcNow);
        return mock;
    }

    [Fact]
    public async Task CreateCourseHandler_ValidName_ReturnsSuccessWithId()
    {
        // Arrange
        using var db = CreateInMemoryDb();
        var now = new DateTime(2026, 5, 4, 9, 0, 0, DateTimeKind.Utc);
        var timeMock = CreateTimeMock(now);
        var handler = new CreateCourseHandler(db, timeMock.Object);
        var command = new CreateCourseCommand("ASP.NET Core Web API");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBe(Guid.Empty);

        var course = await db.Courses.FindAsync(result.Value);
        course.Should().NotBeNull();
        course!.Name.Should().Be("ASP.NET Core Web API");
        course.CreatedAt.Should().Be(now);
    }

    [Fact]
    public async Task CreateCourseHandler_EmptyName_ReturnsFailure()
    {
        // Arrange
        using var db = CreateInMemoryDb();
        var timeMock = CreateTimeMock(DateTime.UtcNow);
        var handler = new CreateCourseHandler(db, timeMock.Object);
        var command = new CreateCourseCommand("");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("VALIDATION");
        result.Value.Should().Be(Guid.Empty);
    }

    [Fact]
    public async Task CreateCourseHandler_WhitespaceName_ReturnsFailure()
    {
        // Arrange
        using var db = CreateInMemoryDb();
        var timeMock = CreateTimeMock(DateTime.UtcNow);
        var handler = new CreateCourseHandler(db, timeMock.Object);
        var command = new CreateCourseCommand("   ");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("VALIDATION");
    }

    [Fact]
    public async Task CreateCourseHandler_TrimsName_StoresCleanName()
    {
        // Arrange
        using var db = CreateInMemoryDb();
        var timeMock = CreateTimeMock(DateTime.UtcNow);
        var handler = new CreateCourseHandler(db, timeMock.Object);
        var command = new CreateCourseCommand("  React Basics  ");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var course = await db.Courses.FindAsync(result.Value);
        course!.Name.Should().Be("React Basics");
    }
}
