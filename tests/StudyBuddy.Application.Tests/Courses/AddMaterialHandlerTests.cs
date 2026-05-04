using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.Courses.Commands.AddMaterial;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Domain.Enums;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Application.Tests.Courses;

public class AddMaterialHandlerTests
{
    private static AppDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static Mock<IDateTimeProvider> TimeMock() =>
        new Mock<IDateTimeProvider>().Also(m => m.Setup(t => t.UtcNow).Returns(DateTime.UtcNow));

    private static Mock<IAiQuizGenerator> AiMockWithOneQuestion() =>
        new Mock<IAiQuizGenerator>().Also(m =>
            m.Setup(g => g.GenerateQuizAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
             .ReturnsAsync(new GeneratedQuizDto(
                 [new ConceptDto("HTTP", "HTTP-protokollet")],
                 [new QuestionDto(Guid.NewGuid(), "Vad är GET?", ["Hämta", "Skapa", "Uppdatera", "Radera"], 0, "GET hämtar data.")])));

    [Fact]
    public async Task AddMaterial_ValidContent_CreatesQuizAndQuestions()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Testkurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        await db.SaveChangesAsync();

        var handler = new AddMaterialHandler(db, TimeMock().Object, AiMockWithOneQuestion().Object);
        var command = new AddMaterialCommand(course.Id, MaterialType.Text, "Material om HTTP-metoder");

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBe(Guid.Empty);
        (await db.Materials.CountAsync()).Should().Be(1);
        (await db.Quizzes.CountAsync()).Should().Be(1);
        (await db.Questions.CountAsync()).Should().Be(1);
        (await db.Concepts.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task AddMaterial_SecondMaterial_AddsQuestionsToExistingCourse()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Testkurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        await db.SaveChangesAsync();

        var handler = new AddMaterialHandler(db, TimeMock().Object, AiMockWithOneQuestion().Object);

        await handler.Handle(new AddMaterialCommand(course.Id, MaterialType.Text, "Första materialet"), CancellationToken.None);
        var result = await handler.Handle(new AddMaterialCommand(course.Id, MaterialType.Text, "Andra materialet"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        (await db.Materials.CountAsync()).Should().Be(2);
        (await db.Quizzes.CountAsync()).Should().Be(2);
        (await db.Questions.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task AddMaterial_EmptyContent_ReturnsValidationFailure()
    {
        using var db = CreateDb();
        var ai = new Mock<IAiQuizGenerator>();
        var handler = new AddMaterialHandler(db, TimeMock().Object, ai.Object);

        var result = await handler.Handle(new AddMaterialCommand(Guid.NewGuid(), MaterialType.Text, ""), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("VALIDATION");
        ai.Verify(g => g.GenerateQuizAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AddMaterial_CourseNotFound_ReturnsNotFoundFailure()
    {
        using var db = CreateDb();
        var handler = new AddMaterialHandler(db, TimeMock().Object, AiMockWithOneQuestion().Object);

        var result = await handler.Handle(new AddMaterialCommand(Guid.NewGuid(), MaterialType.Text, "Lite innehåll"), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
    }
}

file static class MockExtensions
{
    public static T Also<T>(this T value, Action<T> configure) { configure(value); return value; }
}
