using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Courses.Queries.GetCourseProgress;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Application.Tests.Courses;

public class GetCourseProgressHandlerTests
{
    private static AppDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static async Task<(AppDbContext db, Course course, Quiz quiz)> SeedCourseWithQuizAsync()
    {
        var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Testkurs", CreatedAt = DateTime.UtcNow };
        var quiz = new Quiz { Id = Guid.NewGuid(), CourseId = course.Id, GeneratedAt = DateTime.UtcNow };
        var question = new Question
        {
            Id = Guid.NewGuid(), QuizId = quiz.Id,
            Text = "Fråga?", Options = ["A", "B", "C", "D"],
            CorrectOptionIndex = 0, Explanation = "A är rätt."
        };
        db.Courses.Add(course);
        db.Quizzes.Add(quiz);
        db.Questions.Add(question);
        await db.SaveChangesAsync();
        return (db, course, quiz);
    }

    private static async Task AddAnswersAsync(AppDbContext db, Guid courseId, bool[] correctnessSequence)
    {
        var attempt = new Attempt { Id = Guid.NewGuid(), CourseId = courseId, StartedAt = DateTime.UtcNow };
        db.Attempts.Add(attempt);

        var mastery = await db.MasteryScores.FirstOrDefaultAsync(m => m.CourseId == courseId);
        if (mastery is null)
        {
            mastery = new MasteryScore { CourseId = courseId };
            db.MasteryScores.Add(mastery);
        }

        var baseTime = DateTime.UtcNow.AddMinutes(-correctnessSequence.Length);
        for (var i = 0; i < correctnessSequence.Length; i++)
        {
            db.AttemptAnswers.Add(new AttemptAnswer
            {
                Id = Guid.NewGuid(), AttemptId = attempt.Id,
                QuestionId = Guid.NewGuid(),
                SelectedOptionIndex = 0, IsCorrect = correctnessSequence[i],
                AnsweredAt = baseTime.AddMinutes(i)
            });
            mastery.TotalCount++;
            if (correctnessSequence[i]) mastery.CorrectCount++;
        }

        mastery.LastUpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task GetProgress_NoAttempts_ReturnsZerosAndFortsattPlugga()
    {
        var (db, course, _) = await SeedCourseWithQuizAsync();
        var handler = new GetCourseProgressHandler(db);

        var result = await handler.Handle(new GetCourseProgressQuery(course.Id), CancellationToken.None);

        result.Should().NotBeNull();
        result!.TotalQuestions.Should().Be(1);
        result.Attempted.Should().Be(0);
        result.Correct.Should().Be(0);
        result.MasteryPercent.Should().Be(0);
        result.Streak.Should().Be(0);
        result.Readiness.Should().Be("fortsätt plugga");
    }

    [Fact]
    public async Task GetProgress_SixCorrectInARow_StreakIsSixAndReadyIfMasteryHigh()
    {
        var (db, course, _) = await SeedCourseWithQuizAsync();
        // 9 correct out of 10 total = 90% mastery, last 6 correct in a row
        await AddAnswersAsync(db, course.Id, [true, true, true, true, false, true, true, true, true, true, true]);
        var handler = new GetCourseProgressHandler(db);

        var result = await handler.Handle(new GetCourseProgressQuery(course.Id), CancellationToken.None);

        result!.Streak.Should().Be(6);
        result.MasteryPercent.Should().BeGreaterThan(80);
        result.Readiness.Should().Be("redo");
    }

    [Fact]
    public async Task GetProgress_ThreeCorrectThenWrong_StreakIsThree()
    {
        var (db, course, _) = await SeedCourseWithQuizAsync();
        // last 4 answers (newest first after ORDER BY DESC): true, true, true, false
        await AddAnswersAsync(db, course.Id, [false, true, true, true]);
        var handler = new GetCourseProgressHandler(db);

        var result = await handler.Handle(new GetCourseProgressQuery(course.Id), CancellationToken.None);

        result!.Streak.Should().Be(3);
        result.Readiness.Should().Be("fortsätt plugga");
    }

    [Fact]
    public async Task GetProgress_MasteryHighButStreakLow_NotReady()
    {
        var (db, course, _) = await SeedCourseWithQuizAsync();
        // 9/10 correct = 90% mastery, but streak breaks after 3
        await AddAnswersAsync(db, course.Id, [true, true, true, true, true, true, false, true, true, true]);
        var handler = new GetCourseProgressHandler(db);

        var result = await handler.Handle(new GetCourseProgressQuery(course.Id), CancellationToken.None);

        result!.MasteryPercent.Should().BeGreaterThan(80);
        result.Streak.Should().BeLessThanOrEqualTo(5);
        result.Readiness.Should().Be("fortsätt plugga");
    }

    [Fact]
    public async Task GetProgress_CourseNotFound_ReturnsNull()
    {
        var db = CreateDb();
        var handler = new GetCourseProgressHandler(db);

        var result = await handler.Handle(new GetCourseProgressQuery(Guid.NewGuid()), CancellationToken.None);

        result.Should().BeNull();
    }
}
