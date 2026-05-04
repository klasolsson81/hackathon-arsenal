using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using StudyBuddy.Application.Attempts.Commands.ExplainSimple;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Application.Tests.Attempts;

public class ExplainSimpleHandlerTests
{
    private static AppDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static Question MakeQuestion() => new()
    {
        Id = Guid.NewGuid(),
        QuizId = Guid.NewGuid(),
        Text = "Vilket HTTP-verb hämtar data?",
        Options = ["GET", "POST", "PUT", "DELETE"],
        CorrectOptionIndex = 0,
        Explanation = "GET är det verb som används för att hämta resurser."
    };

    [Fact]
    public async Task ExplainSimple_ValidQuestion_ReturnsAiExplanation()
    {
        using var db = CreateDb();
        var q = MakeQuestion();
        db.Questions.Add(q);
        await db.SaveChangesAsync();

        var ai = new Mock<IAiQuizGenerator>();
        ai.Setup(g => g.ExplainAsync("Vilket HTTP-verb hämtar data?", "GET", "POST", It.IsAny<CancellationToken>()))
          .ReturnsAsync("GET används för att hämta data från servern utan sidoeffekter.");

        var handler = new ExplainSimpleHandler(db, ai.Object);
        var result = await handler.Handle(new ExplainSimpleCommand(q.Id, 1), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Explanation.Should().Be("GET används för att hämta data från servern utan sidoeffekter.");
    }

    [Fact]
    public async Task ExplainSimple_QuestionNotFound_ReturnsNotFoundFailure()
    {
        using var db = CreateDb();
        var ai = new Mock<IAiQuizGenerator>();
        var handler = new ExplainSimpleHandler(db, ai.Object);

        var result = await handler.Handle(new ExplainSimpleCommand(Guid.NewGuid(), 1), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        ai.Verify(g => g.ExplainAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExplainSimple_AiThrows_ReturnsFallbackWithOriginalExplanation()
    {
        using var db = CreateDb();
        var q = MakeQuestion();
        db.Questions.Add(q);
        await db.SaveChangesAsync();

        var ai = new Mock<IAiQuizGenerator>();
        ai.Setup(g => g.ExplainAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
          .ThrowsAsync(new HttpRequestException("API unreachable"));

        var handler = new ExplainSimpleHandler(db, ai.Object);
        var result = await handler.Handle(new ExplainSimpleCommand(q.Id, 1), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Explanation.Should().Contain("GET");
        result.Value.Explanation.Should().Contain("GET är det verb som används för att hämta resurser.");
    }

    [Fact]
    public async Task ExplainSimple_OutOfRangeIndex_UsesOkantSvar()
    {
        using var db = CreateDb();
        var q = MakeQuestion();
        db.Questions.Add(q);
        await db.SaveChangesAsync();

        var ai = new Mock<IAiQuizGenerator>();
        ai.Setup(g => g.ExplainAsync(It.IsAny<string>(), "GET", "okänt svar", It.IsAny<CancellationToken>()))
          .ReturnsAsync("Förklaring för okänt svar.");

        var handler = new ExplainSimpleHandler(db, ai.Object);
        var result = await handler.Handle(new ExplainSimpleCommand(q.Id, 99), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        ai.Verify(g => g.ExplainAsync(It.IsAny<string>(), "GET", "okänt svar", It.IsAny<CancellationToken>()), Times.Once);
    }
}
