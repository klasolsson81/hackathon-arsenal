using Mediator;
using StudyBuddy.Application.Common;

namespace StudyBuddy.Application.Courses.Commands.DeleteMaterial;

public sealed record DeleteMaterialCommand(Guid CourseId, Guid MaterialId) : ICommand<Result<bool>>;
