using Mediator;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Attempts.Commands.ExplainSimple;

public sealed record ExplainSimpleCommand(
    Guid QuestionId,
    int SelectedOptionIndex) : ICommand<Result<SimpleExplanationDto>>;
