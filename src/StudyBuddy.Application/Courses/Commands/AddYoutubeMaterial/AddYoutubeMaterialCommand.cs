using Mediator;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Courses.Commands.AddYoutubeMaterial;

public sealed record AddYoutubeMaterialCommand(Guid CourseId, string YoutubeUrl) : ICommand<Result<MaterialAddedDto>>;
