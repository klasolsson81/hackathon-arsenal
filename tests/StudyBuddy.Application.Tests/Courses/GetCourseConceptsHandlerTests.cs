using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Courses.Queries.GetCourseConcepts;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Application.Tests.Courses;

public class GetCourseConceptsHandlerTests
{
    private static AppDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    [Fact]
    public async Task GetCourseConcepts_NoConcepts_ReturnsEmptyList()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var handler = new GetCourseConceptsHandler(db);
        var result = await handler.Handle(new GetCourseConceptsQuery(courseId), CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetCourseConcepts_WithUnansweredQuestions_ReturnsUntestedStatus()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });

        var concept = new Concept { Id = Guid.NewGuid(), CourseId = courseId, Name = "HTTP Methods", Description = "HTTP verb semantics" };
        db.Concepts.Add(concept);

        var quiz = new Quiz { Id = Guid.NewGuid(), CourseId = courseId, GeneratedAt = DateTime.UtcNow };
        db.Quizzes.Add(quiz);
        db.Questions.Add(new Question
        {
            Id = Guid.NewGuid(), QuizId = quiz.Id, ConceptId = concept.Id,
            Text = "Q1", Options = ["a", "b", "c", "d"], CorrectOptionIndex = 0, Explanation = ""
        });
        await db.SaveChangesAsync();

        var handler = new GetCourseConceptsHandler(db);
        var result = await handler.Handle(new GetCourseConceptsQuery(courseId), CancellationToken.None);

        result.Should().HaveCount(1);
        var dto = result.Single();
        dto.Name.Should().Be("HTTP Methods");
        dto.QuestionCount.Should().Be(1);
        dto.TotalAnswers.Should().Be(0);
        dto.MasteryPercent.Should().BeNull();
        dto.Status.Should().Be("untested");
    }

    [Fact]
    public async Task GetCourseConcepts_With80PercentCorrect_ReturnsStrongStatus()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });

        var concept = new Concept { Id = Guid.NewGuid(), CourseId = courseId, Name = "DI", Description = "" };
        db.Concepts.Add(concept);

        var quiz = new Quiz { Id = Guid.NewGuid(), CourseId = courseId, GeneratedAt = DateTime.UtcNow };
        db.Quizzes.Add(quiz);

        var q1 = new Question { Id = Guid.NewGuid(), QuizId = quiz.Id, ConceptId = concept.Id, Text = "Q1", Options = ["a"], CorrectOptionIndex = 0, Explanation = "" };
        var q2 = new Question { Id = Guid.NewGuid(), QuizId = quiz.Id, ConceptId = concept.Id, Text = "Q2", Options = ["a"], CorrectOptionIndex = 0, Explanation = "" };
        db.Questions.AddRange(q1, q2);

        var attempt = new Attempt { Id = Guid.NewGuid(), CourseId = courseId, StartedAt = DateTime.UtcNow };
        db.Attempts.Add(attempt);
        db.AttemptAnswers.AddRange(
            new AttemptAnswer { Id = Guid.NewGuid(), AttemptId = attempt.Id, QuestionId = q1.Id, SelectedOptionIndex = 0, IsCorrect = true, AnsweredAt = DateTime.UtcNow },
            new AttemptAnswer { Id = Guid.NewGuid(), AttemptId = attempt.Id, QuestionId = q1.Id, SelectedOptionIndex = 0, IsCorrect = true, AnsweredAt = DateTime.UtcNow },
            new AttemptAnswer { Id = Guid.NewGuid(), AttemptId = attempt.Id, QuestionId = q1.Id, SelectedOptionIndex = 0, IsCorrect = true, AnsweredAt = DateTime.UtcNow },
            new AttemptAnswer { Id = Guid.NewGuid(), AttemptId = attempt.Id, QuestionId = q1.Id, SelectedOptionIndex = 0, IsCorrect = true, AnsweredAt = DateTime.UtcNow },
            new AttemptAnswer { Id = Guid.NewGuid(), AttemptId = attempt.Id, QuestionId = q2.Id, SelectedOptionIndex = 1, IsCorrect = false, AnsweredAt = DateTime.UtcNow }
        );
        await db.SaveChangesAsync();

        var handler = new GetCourseConceptsHandler(db);
        var result = await handler.Handle(new GetCourseConceptsQuery(courseId), CancellationToken.None);

        var dto = result.Single();
        dto.MasteryPercent.Should().Be(80.0);
        dto.Status.Should().Be("strong");
    }

    [Fact]
    public async Task GetCourseConcepts_WithBelow50Percent_ReturnsWeakStatus()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });

        var concept = new Concept { Id = Guid.NewGuid(), CourseId = courseId, Name = "Middleware", Description = "" };
        db.Concepts.Add(concept);

        var quiz = new Quiz { Id = Guid.NewGuid(), CourseId = courseId, GeneratedAt = DateTime.UtcNow };
        db.Quizzes.Add(quiz);
        var q1 = new Question { Id = Guid.NewGuid(), QuizId = quiz.Id, ConceptId = concept.Id, Text = "Q", Options = ["a"], CorrectOptionIndex = 0, Explanation = "" };
        db.Questions.Add(q1);

        var attempt = new Attempt { Id = Guid.NewGuid(), CourseId = courseId, StartedAt = DateTime.UtcNow };
        db.Attempts.Add(attempt);
        db.AttemptAnswers.AddRange(
            new AttemptAnswer { Id = Guid.NewGuid(), AttemptId = attempt.Id, QuestionId = q1.Id, IsCorrect = false, AnsweredAt = DateTime.UtcNow },
            new AttemptAnswer { Id = Guid.NewGuid(), AttemptId = attempt.Id, QuestionId = q1.Id, IsCorrect = false, AnsweredAt = DateTime.UtcNow },
            new AttemptAnswer { Id = Guid.NewGuid(), AttemptId = attempt.Id, QuestionId = q1.Id, IsCorrect = true, AnsweredAt = DateTime.UtcNow }
        );
        await db.SaveChangesAsync();

        var handler = new GetCourseConceptsHandler(db);
        var result = await handler.Handle(new GetCourseConceptsQuery(courseId), CancellationToken.None);

        result.Single().Status.Should().Be("weak");
    }
}
