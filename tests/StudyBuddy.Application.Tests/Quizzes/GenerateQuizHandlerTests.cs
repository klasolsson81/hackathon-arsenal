using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Application.Quizzes.Commands.GenerateQuiz;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Application.Tests.Quizzes;

public class GenerateQuizHandlerTests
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

    private static Mock<IAiQuizGenerator> AiMockWithTwoQuestions() =>
        new Mock<IAiQuizGenerator>().Also(m =>
            m.Setup(g => g.GenerateQuizAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
             .ReturnsAsync(new GeneratedQuizDto(
                 [new ConceptDto("HTTP", "HTTP-protokollet"), new ConceptDto("REST", "REST-arkitektur")],
                 [
                     new QuestionDto(Guid.NewGuid(), "Vad är GET?", ["Hämta", "Skapa", "Uppdatera", "Radera"], 0, "GET hämtar data."),
                     new QuestionDto(Guid.NewGuid(), "Vad är POST?", ["Hämta", "Skapa", "Uppdatera", "Radera"], 1, "POST skapar resurser.")
                 ])));

    [Fact]
    public async Task GenerateQuiz_AllMaterials_CreatesQuizWithQuestions()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Kurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        db.Materials.Add(new Material { Id = Guid.NewGuid(), CourseId = course.Id, Type = StudyBuddy.Domain.Enums.MaterialType.Text, Content = "HTTP är ett protokoll.", CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var handler = new GenerateQuizHandler(db, TimeMock().Object, AiMockWithTwoQuestions().Object);
        var result = await handler.Handle(new GenerateQuizCommand(course.Id, null), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.QuizId.Should().NotBe(Guid.Empty);
        result.Value.QuestionCount.Should().Be(2);
        (await db.Quizzes.CountAsync()).Should().Be(1);
        (await db.Questions.CountAsync()).Should().Be(2);
        (await db.Concepts.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task GenerateQuiz_SpecificMaterialIds_OnlyUsesSelectedMaterials()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Kurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        var mat1 = new Material { Id = Guid.NewGuid(), CourseId = course.Id, Type = StudyBuddy.Domain.Enums.MaterialType.Text, Content = "HTTP-material", CreatedAt = DateTime.UtcNow };
        var mat2 = new Material { Id = Guid.NewGuid(), CourseId = course.Id, Type = StudyBuddy.Domain.Enums.MaterialType.Text, Content = "DI-material", CreatedAt = DateTime.UtcNow };
        db.Materials.AddRange(mat1, mat2);
        await db.SaveChangesAsync();

        string? capturedContent = null;
        var aiMock = new Mock<IAiQuizGenerator>();
        aiMock.Setup(g => g.GenerateQuizAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
              .Callback<string, CancellationToken>((c, _) => capturedContent = c)
              .ReturnsAsync(new GeneratedQuizDto([], [new QuestionDto(Guid.NewGuid(), "Q?", ["A", "B", "C", "D"], 0, "Exp.")]));

        var handler = new GenerateQuizHandler(db, TimeMock().Object, aiMock.Object);
        var result = await handler.Handle(new GenerateQuizCommand(course.Id, [mat1.Id]), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        capturedContent.Should().Contain("HTTP-material");
        capturedContent.Should().NotContain("DI-material");
    }

    [Fact]
    public async Task GenerateQuiz_MultipleMaterials_ConcatenatesContent()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Kurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        db.Materials.AddRange(
            new Material { Id = Guid.NewGuid(), CourseId = course.Id, Type = StudyBuddy.Domain.Enums.MaterialType.Text, Content = "Del ett", CreatedAt = DateTime.UtcNow },
            new Material { Id = Guid.NewGuid(), CourseId = course.Id, Type = StudyBuddy.Domain.Enums.MaterialType.Text, Content = "Del två", CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        string? capturedContent = null;
        var aiMock = new Mock<IAiQuizGenerator>();
        aiMock.Setup(g => g.GenerateQuizAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
              .Callback<string, CancellationToken>((c, _) => capturedContent = c)
              .ReturnsAsync(new GeneratedQuizDto([], []));

        var handler = new GenerateQuizHandler(db, TimeMock().Object, aiMock.Object);
        await handler.Handle(new GenerateQuizCommand(course.Id, null), CancellationToken.None);

        capturedContent.Should().Contain("Del ett");
        capturedContent.Should().Contain("Del två");
        capturedContent.Should().Contain("---");
    }

    [Fact]
    public async Task GenerateQuiz_NoMaterial_ReturnsNoMaterialError()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Tom kurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        await db.SaveChangesAsync();

        var handler = new GenerateQuizHandler(db, TimeMock().Object, new Mock<IAiQuizGenerator>().Object);
        var result = await handler.Handle(new GenerateQuizCommand(course.Id, null), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NO_MATERIAL");
    }

    [Fact]
    public async Task GenerateQuiz_CourseNotFound_ReturnsNotFoundError()
    {
        using var db = CreateDb();
        var handler = new GenerateQuizHandler(db, TimeMock().Object, new Mock<IAiQuizGenerator>().Object);

        var result = await handler.Handle(new GenerateQuizCommand(Guid.NewGuid(), null), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
    }

    [Fact]
    public async Task GenerateQuiz_AiThrows_ReturnsAiError()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Kurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        db.Materials.Add(new Material { Id = Guid.NewGuid(), CourseId = course.Id, Type = StudyBuddy.Domain.Enums.MaterialType.Text, Content = "Innehåll", CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var aiMock = new Mock<IAiQuizGenerator>();
        aiMock.Setup(g => g.GenerateQuizAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
              .ThrowsAsync(new HttpRequestException("AI service unavailable"));

        var handler = new GenerateQuizHandler(db, TimeMock().Object, aiMock.Object);
        var result = await handler.Handle(new GenerateQuizCommand(course.Id, null), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("AI_ERROR");
        result.ErrorMessage.Should().Contain("AI service unavailable");
        (await db.Quizzes.CountAsync()).Should().Be(0);
    }
}

file static class GenerateQuizMockExtensions
{
    public static T Also<T>(this T value, Action<T> configure) { configure(value); return value; }
}
