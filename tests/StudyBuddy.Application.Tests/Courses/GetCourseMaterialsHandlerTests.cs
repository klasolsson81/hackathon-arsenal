using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Courses.Queries.GetCourseMaterials;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Domain.Enums;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Application.Tests.Courses;

public class GetCourseMaterialsHandlerTests
{
    private static AppDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    [Fact]
    public async Task GetCourseMaterials_WithMaterials_ReturnsListWithQuestionCounts()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });

        var mat1 = new Material { Id = Guid.NewGuid(), CourseId = courseId, Type = MaterialType.Text, Content = "Routing content", CreatedAt = DateTime.UtcNow };
        var mat2 = new Material { Id = Guid.NewGuid(), CourseId = courseId, Type = MaterialType.PDF, Content = "PDF text", CreatedAt = DateTime.UtcNow.AddMinutes(-5) };
        db.Materials.AddRange(mat1, mat2);

        var quiz1 = new Quiz { Id = Guid.NewGuid(), CourseId = courseId, MaterialId = mat1.Id, GeneratedAt = DateTime.UtcNow };
        var quiz2 = new Quiz { Id = Guid.NewGuid(), CourseId = courseId, MaterialId = mat2.Id, GeneratedAt = DateTime.UtcNow };
        db.Quizzes.AddRange(quiz1, quiz2);

        db.Questions.AddRange(
            new Question { Id = Guid.NewGuid(), QuizId = quiz1.Id, Text = "Q1", Options = ["a", "b"], CorrectOptionIndex = 0, Explanation = "" },
            new Question { Id = Guid.NewGuid(), QuizId = quiz1.Id, Text = "Q2", Options = ["a", "b"], CorrectOptionIndex = 0, Explanation = "" },
            new Question { Id = Guid.NewGuid(), QuizId = quiz2.Id, Text = "Q3", Options = ["a", "b"], CorrectOptionIndex = 0, Explanation = "" }
        );
        await db.SaveChangesAsync();

        var handler = new GetCourseMaterialsHandler(db);
        var result = await handler.Handle(new GetCourseMaterialsQuery(courseId), CancellationToken.None);

        result.Should().HaveCount(2);
        result.First(m => m.Id == mat1.Id).QuestionCount.Should().Be(2);
        result.First(m => m.Id == mat2.Id).QuestionCount.Should().Be(1);
        result.First(m => m.Id == mat2.Id).MaterialType.Should().Be("PDF");
        result.First(m => m.Id == mat2.Id).FileName.Should().Be("PDF document");
    }

    [Fact]
    public async Task GetCourseMaterials_NoMaterials_ReturnsEmptyList()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Tom kurs", CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var handler = new GetCourseMaterialsHandler(db);
        var result = await handler.Handle(new GetCourseMaterialsQuery(courseId), CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetCourseMaterials_TwoCourses_ReturnsOnlyOwnMaterials()
    {
        using var db = CreateDb();
        var courseA = Guid.NewGuid();
        var courseB = Guid.NewGuid();
        db.Courses.AddRange(
            new Course { Id = courseA, Name = "A", CreatedAt = DateTime.UtcNow },
            new Course { Id = courseB, Name = "B", CreatedAt = DateTime.UtcNow });

        db.Materials.AddRange(
            new Material { Id = Guid.NewGuid(), CourseId = courseA, Type = MaterialType.Text, Content = "A content", CreatedAt = DateTime.UtcNow },
            new Material { Id = Guid.NewGuid(), CourseId = courseB, Type = MaterialType.Text, Content = "B content", CreatedAt = DateTime.UtcNow }
        );
        await db.SaveChangesAsync();

        var handler = new GetCourseMaterialsHandler(db);
        var result = await handler.Handle(new GetCourseMaterialsQuery(courseA), CancellationToken.None);

        result.Should().HaveCount(1);
        result.Single().FileName.Should().Contain("A content");
    }
}
