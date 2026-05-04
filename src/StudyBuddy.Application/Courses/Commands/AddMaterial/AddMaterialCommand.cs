using Mediator;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Enums;

namespace StudyBuddy.Application.Courses.Commands.AddMaterial;

public sealed record AddMaterialCommand(
    Guid CourseId,
    MaterialType Type,
    string Content) : ICommand<Result<MaterialAddedDto>>;
