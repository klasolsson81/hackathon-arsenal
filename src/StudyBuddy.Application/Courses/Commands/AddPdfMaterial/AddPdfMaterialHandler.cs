using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Domain.Enums;

namespace StudyBuddy.Application.Courses.Commands.AddPdfMaterial;

public sealed class AddPdfMaterialHandler(
    IAppDbContext db,
    IDateTimeProvider time,
    IPdfTextExtractor pdfExtractor)
    : ICommandHandler<AddPdfMaterialCommand, Result<MaterialAddedDto>>
{
    public async ValueTask<Result<MaterialAddedDto>> Handle(AddPdfMaterialCommand command, CancellationToken ct)
    {
        var courseExists = await db.Courses.AnyAsync(c => c.Id == command.CourseId, ct);
        if (!courseExists)
            return Result.Failure<MaterialAddedDto>("NOT_FOUND", $"Course {command.CourseId} not found");

        string extractedText;
        try
        {
            extractedText = await pdfExtractor.ExtractTextAsync(command.PdfStream, ct);
        }
        catch (Exception ex)
        {
            return Result.Failure<MaterialAddedDto>("PDF_ERROR", $"Could not read PDF: {ex.Message}");
        }

        if (string.IsNullOrWhiteSpace(extractedText))
            return Result.Failure<MaterialAddedDto>("PDF_EMPTY", "The PDF contains no extractable text. Try a text-based PDF (not a scanned image).");

        var material = new Material
        {
            Id = Guid.NewGuid(),
            CourseId = command.CourseId,
            Type = MaterialType.PDF,
            Content = extractedText,
            CreatedAt = time.UtcNow
        };
        db.Materials.Add(material);
        await db.SaveChangesAsync(ct);

        return Result.Success(new MaterialAddedDto(material.Id, command.FileName, material.Type.ToString(), extractedText.Length));
    }
}
