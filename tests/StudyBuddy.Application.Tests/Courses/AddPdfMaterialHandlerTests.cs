using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.Courses.Commands.AddPdfMaterial;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Application.Tests.Courses;

public class AddPdfMaterialHandlerTests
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

    private static Stream TextToStream(string text) =>
        new MemoryStream(System.Text.Encoding.UTF8.GetBytes(text));

    [Fact]
    public async Task AddPdfMaterial_ValidExtraction_SavesMaterialOnly()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Kurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        await db.SaveChangesAsync();

        var extractorMock = new Mock<IPdfTextExtractor>();
        extractorMock
            .Setup(e => e.ExtractTextAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("Routing i ASP.NET Core mappar inkommande HTTP-requests till endpoints via middleware-pipelinen.");

        var handler = new AddPdfMaterialHandler(db, TimeMock().Object, extractorMock.Object);
        var result = await handler.Handle(new AddPdfMaterialCommand(course.Id, "routing.pdf", TextToStream("dummy")), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.FileName.Should().Be("routing.pdf");
        result.Value.Type.Should().Be("PDF");
        (await db.Materials.CountAsync()).Should().Be(1);
        (await db.Materials.FirstAsync()).Type.Should().Be(StudyBuddy.Domain.Enums.MaterialType.PDF);
        (await db.Quizzes.CountAsync()).Should().Be(0);
        (await db.Questions.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task AddPdfMaterial_EmptyExtraction_ReturnsPdfEmptyError()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Kurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        await db.SaveChangesAsync();

        var extractorMock = new Mock<IPdfTextExtractor>();
        extractorMock
            .Setup(e => e.ExtractTextAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("   ");

        var handler = new AddPdfMaterialHandler(db, TimeMock().Object, extractorMock.Object);
        var result = await handler.Handle(new AddPdfMaterialCommand(course.Id, "scan.pdf", TextToStream("dummy")), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("PDF_EMPTY");
        (await db.Materials.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task AddPdfMaterial_ExtractorThrows_ReturnsPdfError()
    {
        using var db = CreateDb();
        var course = new Course { Id = Guid.NewGuid(), Name = "Kurs", CreatedAt = DateTime.UtcNow };
        db.Courses.Add(course);
        await db.SaveChangesAsync();

        var extractorMock = new Mock<IPdfTextExtractor>();
        extractorMock
            .Setup(e => e.ExtractTextAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Corrupt PDF"));

        var handler = new AddPdfMaterialHandler(db, TimeMock().Object, extractorMock.Object);
        var result = await handler.Handle(new AddPdfMaterialCommand(course.Id, "bad.pdf", TextToStream("dummy")), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("PDF_ERROR");
        result.ErrorMessage.Should().Contain("Corrupt PDF");
    }

    [Fact]
    public async Task AddPdfMaterial_CourseNotFound_ReturnsNotFoundBeforeExtracting()
    {
        using var db = CreateDb();
        var extractorMock = new Mock<IPdfTextExtractor>();

        var handler = new AddPdfMaterialHandler(db, TimeMock().Object, extractorMock.Object);
        var result = await handler.Handle(new AddPdfMaterialCommand(Guid.NewGuid(), "test.pdf", TextToStream("dummy")), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be("NOT_FOUND");
        extractorMock.Verify(e => e.ExtractTextAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
