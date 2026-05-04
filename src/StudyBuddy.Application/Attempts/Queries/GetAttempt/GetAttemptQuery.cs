using Mediator;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Attempts.Queries.GetAttempt;

public sealed record GetAttemptQuery(Guid AttemptId) : IQuery<AttemptDto?>;
