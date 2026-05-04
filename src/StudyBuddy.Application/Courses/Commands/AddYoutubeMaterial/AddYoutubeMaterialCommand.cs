using Mediator;
using StudyBuddy.Application.Common;

namespace StudyBuddy.Application.Courses.Commands.AddYoutubeMaterial;

public sealed record AddYoutubeMaterialCommand(Guid CourseId, string YoutubeUrl) : ICommand<Result<Guid>>;
