using Mediator;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Attempts.Commands.StartAttempt;

public sealed record StartAttemptCommand(Guid CourseId) : ICommand<Result<AttemptDto>>;
