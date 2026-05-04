using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Courses.Commands.DeleteMaterial;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Domain.Enums;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Application.Tests.Courses;

public class DeleteMaterialHandlerTests
{
    private static AppDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static async Task<(AppDbContext db, Guid courseId, Guid materialId, Guid questionId)> SeedWithMaterialAsync()
    {
        var db = CreateDb();
        var courseId = Guid.NewGuid();
        var materialId = Guid.NewGuid();
        var quizId = Guid.NewGuid();
        var questionId = Guid.NewGuid();
        var attemptId = Guid.NewGuid();

        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });
        db.Materials.Add(new Material { Id = materialId, CourseId = courseId, Type = MaterialType.Text, Content = "Test content", CreatedAt = DateTime.UtcNow });
        db.Quizzes.Add(new Quiz { Id = quizId, CourseId = courseId, MaterialId = materialId, GeneratedAt = DateTime.UtcNow });
        db.Questions.Add(new Question { Id = questionId, QuizId = quizId, Text = "Q?", Options = ["a", "b"], CorrectOptionIndex = 0, Explanation = "" });
        db.Concepts.Add(new Concept { Id = Guid.NewGuid(), CourseId = courseId, Name = "Concept", Description = "Desc" });
        db.Attempts.Add(new Attempt { Id = attemptId, CourseId = courseId, StartedAt = DateTime.UtcNow });
        db.AttemptAnswers.Add(new AttemptAnswer { Id = Guid.NewGuid(), AttemptId = attemptId, QuestionId = questionId, SelectedOptionIndex = 0, IsCorrect = true, AnsweredAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        return (db, courseId, materialId, questionId);
    }

    [Fact]
    public async Task DeleteMaterial_Exists_DeletesAllRelatedEntities()
    {
        var (db, courseId, materialId, _) = await SeedWithMaterialAsync();

        var handler = new DeleteMaterialHandler(db);
        var result = await handler.Handle(new DeleteMaterialCommand(courseId, materialId), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        (await db.Materials.CountAsync()).Should().Be(0);
        (await db.Quizzes.CountAsync()).Should().Be(0);
        (await db.Questions.CountAsync()).Should().Be(0);
        (await db.AttemptAnswers.CountAsync()).Should().Be(0);
        (await db.Concepts.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task DeleteMaterial_NotFound_ReturnsNotFoundError()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var handler = new DeleteMaterialHandler(db);
        var result = await handler.Handle(new DeleteMaterialCommand(courseId, Guid.NewGuid()), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
    }

    [Fact]
    public async Task DeleteMaterial_WrongCourse_ReturnsNotFound()
    {
        var (db, _, materialId, _) = await SeedWithMaterialAsync();
        var otherCourseId = Guid.NewGuid();

        var handler = new DeleteMaterialHandler(db);
        var result = await handler.Handle(new DeleteMaterialCommand(otherCourseId, materialId), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        (await db.Materials.CountAsync()).Should().Be(1);
    }
}
