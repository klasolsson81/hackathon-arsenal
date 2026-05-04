using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Moq;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.Courses.Queries.GetConceptDetail;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Domain.Enums;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Application.Tests.Courses;

public class GetConceptDetailHandlerTests
{
    private static AppDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static IMemoryCache CreateCache() =>
        new MemoryCache(Options.Create(new MemoryCacheOptions()));

    [Fact]
    public async Task GetConceptDetail_ConceptNotInCourse_ReturnsNull()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        var otherCourseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });
        db.Courses.Add(new Course { Id = otherCourseId, Name = "Annan kurs", CreatedAt = DateTime.UtcNow });

        var concept = new Concept { Id = Guid.NewGuid(), CourseId = otherCourseId, Name = "JWT", Description = "" };
        db.Concepts.Add(concept);
        await db.SaveChangesAsync();

        var aiMock = new Mock<IAiQuizGenerator>();
        using var cache = CreateCache();

        var handler = new GetConceptDetailHandler(db, aiMock.Object, cache);
        var result = await handler.Handle(new GetConceptDetailQuery(courseId, concept.Id), CancellationToken.None);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetConceptDetail_HappyPath_ReturnsDtoWithAiExplanation()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Security Kurs", CreatedAt = DateTime.UtcNow });

        var concept = new Concept { Id = Guid.NewGuid(), CourseId = courseId, Name = "JWT & Autentisering", Description = "" };
        db.Concepts.Add(concept);

        var quiz = new Quiz { Id = Guid.NewGuid(), CourseId = courseId, GeneratedAt = DateTime.UtcNow };
        db.Quizzes.Add(quiz);

        var q1 = new Question { Id = Guid.NewGuid(), QuizId = quiz.Id, ConceptId = concept.Id, Text = "Q1", Options = ["a", "b"], CorrectOptionIndex = 0, Explanation = "" };
        var q2 = new Question { Id = Guid.NewGuid(), QuizId = quiz.Id, ConceptId = concept.Id, Text = "Q2", Options = ["a", "b"], CorrectOptionIndex = 0, Explanation = "" };
        db.Questions.AddRange(q1, q2);

        var attempt = new Attempt { Id = Guid.NewGuid(), CourseId = courseId, StartedAt = DateTime.UtcNow };
        db.Attempts.Add(attempt);
        db.AttemptAnswers.AddRange(
            new AttemptAnswer { Id = Guid.NewGuid(), AttemptId = attempt.Id, QuestionId = q1.Id, IsCorrect = true, AnsweredAt = DateTime.UtcNow },
            new AttemptAnswer { Id = Guid.NewGuid(), AttemptId = attempt.Id, QuestionId = q2.Id, IsCorrect = false, AnsweredAt = DateTime.UtcNow },
            new AttemptAnswer { Id = Guid.NewGuid(), AttemptId = attempt.Id, QuestionId = q2.Id, IsCorrect = true, AnsweredAt = DateTime.UtcNow }
        );
        await db.SaveChangesAsync();

        var aiMock = new Mock<IAiQuizGenerator>();
        aiMock
            .Setup(a => a.GenerateConceptExplanationAsync("JWT & Autentisering", "Security Kurs", It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConceptExplanationDto("JWT är en standard...", ["Tre delar: header, payload, signature", "Stateless"]));

        using var cache = CreateCache();

        var handler = new GetConceptDetailHandler(db, aiMock.Object, cache);
        var result = await handler.Handle(new GetConceptDetailQuery(courseId, concept.Id), CancellationToken.None);

        result.Should().NotBeNull();
        result!.Id.Should().Be(concept.Id);
        result.Name.Should().Be("JWT & Autentisering");
        result.Explanation.Should().Be("JWT är en standard...");
        result.KeyPoints.Should().HaveCount(2);
        result.Mastery.QuestionCount.Should().Be(2);
        result.Mastery.TotalAnswers.Should().Be(3);
        result.Mastery.CorrectAnswers.Should().Be(2);
        result.Mastery.MasteryPercent.Should().BeApproximately(66.7, 0.1);
        result.Mastery.Status.Should().Be("ok");
    }

    [Fact]
    public async Task GetConceptDetail_AiFailure_ReturnsFallbackWithNullExplanation()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });

        var concept = new Concept { Id = Guid.NewGuid(), CourseId = courseId, Name = "Middleware", Description = "" };
        db.Concepts.Add(concept);
        await db.SaveChangesAsync();

        var aiMock = new Mock<IAiQuizGenerator>();
        aiMock
            .Setup(a => a.GenerateConceptExplanationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException("Anthropic unreachable"));

        using var cache = CreateCache();

        var handler = new GetConceptDetailHandler(db, aiMock.Object, cache);
        var result = await handler.Handle(new GetConceptDetailQuery(courseId, concept.Id), CancellationToken.None);

        result.Should().NotBeNull();
        result!.Explanation.Should().BeNull();
        result.KeyPoints.Should().BeNull();
        result.Name.Should().Be("Middleware");
        result.Mastery.Status.Should().Be("untested");
    }

    [Fact]
    public async Task GetConceptDetail_SecondCall_ReturnsCachedData()
    {
        using var db = CreateDb();
        var courseId = Guid.NewGuid();
        db.Courses.Add(new Course { Id = courseId, Name = "Kurs", CreatedAt = DateTime.UtcNow });

        var concept = new Concept { Id = Guid.NewGuid(), CourseId = courseId, Name = "Routing", Description = "" };
        db.Concepts.Add(concept);
        await db.SaveChangesAsync();

        var callCount = 0;
        var aiMock = new Mock<IAiQuizGenerator>();
        aiMock
            .Setup(a => a.GenerateConceptExplanationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() =>
            {
                callCount++;
                return new ConceptExplanationDto("Routing förklarar...", ["Konventionell routing", "Attribute routing"]);
            });

        using var cache = CreateCache();
        var handler = new GetConceptDetailHandler(db, aiMock.Object, cache);
        var query = new GetConceptDetailQuery(courseId, concept.Id);

        await handler.Handle(query, CancellationToken.None);
        await handler.Handle(query, CancellationToken.None);

        callCount.Should().Be(1);
    }
}
