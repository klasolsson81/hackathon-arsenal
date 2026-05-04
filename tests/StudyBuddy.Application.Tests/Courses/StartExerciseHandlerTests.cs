using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Application.Exercises.Commands.StartExercise;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Domain.Enums;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Application.Tests.Courses;

public class StartExerciseHandlerTests
{
    private static AppDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static IDateTimeProvider FakeTime()
    {
        var m = new Mock<IDateTimeProvider>();
        m.Setup(t => t.UtcNow).Returns(DateTime.UtcNow);
        return m.Object;
    }

    [Fact]
    public async Task StartExercise_ConceptNotFound_ReturnsFailure()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var handler = new StartExerciseHandler(db, FakeTime(), new Mock<IAiQuizGenerator>().Object);
        var result = await handler.Handle(new StartExerciseCommand(courseId, Guid.NewGuid()), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
    }

    [Fact]
    public async Task StartExercise_NoMaterialAndFewQuestions_ReturnsNoMaterialFailure()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });

        var concept = new Concept { Id = Guid.NewGuid(), CourseId = courseId, Name = "HTTP Methods", Description = "" };
        db.Concepts.Add(concept);

        // Only 1 question — below threshold of 3
        var quiz = new Quiz { Id = Guid.NewGuid(), CourseId = courseId, GeneratedAt = DateTime.UtcNow };
        db.Quizzes.Add(quiz);
        db.Questions.Add(new Question { Id = Guid.NewGuid(), QuizId = quiz.Id, ConceptId = concept.Id, Text = "Q1", Options = ["a"], CorrectOptionIndex = 0, Explanation = "" });
        await db.SaveChangesAsync();

        var handler = new StartExerciseHandler(db, FakeTime(), new Mock<IAiQuizGenerator>().Object);
        var result = await handler.Handle(new StartExerciseCommand(courseId, concept.Id), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NO_MATERIAL");
    }

    [Fact]
    public async Task StartExercise_WithThreeExistingQuestions_ReusesQuestionsAndSucceeds()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });

        var concept = new Concept { Id = Guid.NewGuid(), CourseId = courseId, Name = "DI", Description = "" };
        db.Concepts.Add(concept);

        var quiz = new Quiz { Id = Guid.NewGuid(), CourseId = courseId, GeneratedAt = DateTime.UtcNow };
        db.Quizzes.Add(quiz);
        for (var i = 0; i < 3; i++)
            db.Questions.Add(new Question { Id = Guid.NewGuid(), QuizId = quiz.Id, ConceptId = concept.Id, Text = $"Q{i}", Options = ["a", "b", "c", "d"], CorrectOptionIndex = 0, Explanation = "" });
        await db.SaveChangesAsync();

        var aiMock = new Mock<IAiQuizGenerator>();
        var handler = new StartExerciseHandler(db, FakeTime(), aiMock.Object);
        var result = await handler.Handle(new StartExerciseCommand(courseId, concept.Id), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.ConceptName.Should().Be("DI");
        result.Value.QuestionCount.Should().Be(3);
        aiMock.Verify(a => a.GenerateQuizAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task StartExercise_WithMaterialButNoExistingQuestions_CallsAiAndSucceeds()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });
        db.Materials.Add(new Material { Id = Guid.NewGuid(), CourseId = courseId, Type = MaterialType.Text, Content = "ASP.NET Core DI content", CreatedAt = DateTime.UtcNow });

        var concept = new Concept { Id = Guid.NewGuid(), CourseId = courseId, Name = "DI", Description = "" };
        db.Concepts.Add(concept);
        await db.SaveChangesAsync();

        var aiMock = new Mock<IAiQuizGenerator>();
        aiMock.Setup(a => a.GenerateQuizAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GeneratedQuizDto(
                [],
                [new QuestionDto(Guid.NewGuid(), "Vad är DI?", ["a", "b", "c", "d"], 0, "IoC container")]));

        var handler = new StartExerciseHandler(db, FakeTime(), aiMock.Object);
        var result = await handler.Handle(new StartExerciseCommand(courseId, concept.Id), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.QuestionCount.Should().Be(1);
        aiMock.Verify(a => a.GenerateQuizAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
