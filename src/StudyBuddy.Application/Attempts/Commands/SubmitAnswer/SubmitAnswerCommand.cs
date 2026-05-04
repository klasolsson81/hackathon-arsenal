using Mediator;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Attempts.Commands.SubmitAnswer;

public sealed record SubmitAnswerCommand(
    Guid AttemptId,
    Guid QuestionId,
    int SelectedOptionIndex) : ICommand<Result<AnswerResultDto>>;
