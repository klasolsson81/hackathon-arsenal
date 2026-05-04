using Mediator;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Courses.Commands.AddGithubMaterial;

public sealed record AddGithubMaterialCommand(Guid CourseId, string RepoUrl) : ICommand<Result<MaterialAddedDto>>;
