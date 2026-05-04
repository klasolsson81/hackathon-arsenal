using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Courses.Commands.AddMaterial;

public sealed class AddMaterialHandler(IAppDbContext db, IDateTimeProvider time)
    : ICommandHandler<AddMaterialCommand, Result<MaterialAddedDto>>
{
    public async ValueTask<Result<MaterialAddedDto>> Handle(AddMaterialCommand command, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(command.Content))
            return Result.Failure<MaterialAddedDto>("VALIDATION", "Content is required");

        var courseExists = await db.Courses.AnyAsync(c => c.Id == command.CourseId, ct);
        if (!courseExists)
            return Result.Failure<MaterialAddedDto>("NOT_FOUND", $"Course {command.CourseId} not found");

        var material = new Material
        {
            Id = Guid.NewGuid(),
            CourseId = command.CourseId,
            Type = command.Type,
            Content = command.Content,
            CreatedAt = time.UtcNow
        };

        db.Materials.Add(material);
        await db.SaveChangesAsync(ct);

        return Result.Success(new MaterialAddedDto(material.Id, string.Empty, material.Type.ToString(), command.Content.Length));
    }
}
