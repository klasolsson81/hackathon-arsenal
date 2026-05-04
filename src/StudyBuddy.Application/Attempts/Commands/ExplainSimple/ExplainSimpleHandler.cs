using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Attempts.Commands.ExplainSimple;

public sealed class ExplainSimpleHandler(IAppDbContext db, IAiQuizGenerator aiGenerator)
    : ICommandHandler<ExplainSimpleCommand, Result<SimpleExplanationDto>>
{
    public async ValueTask<Result<SimpleExplanationDto>> Handle(ExplainSimpleCommand command, CancellationToken ct)
    {
        var question = await db.Questions
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.Id == command.QuestionId, ct);

        if (question is null)
            return Result.Failure<SimpleExplanationDto>("NOT_FOUND", $"Question {command.QuestionId} not found");

        var selectedOption = command.SelectedOptionIndex >= 0 && command.SelectedOptionIndex < question.Options.Length
            ? question.Options[command.SelectedOptionIndex]
            : "unknown";
        var correctOption = question.Options[question.CorrectOptionIndex];

        var prompt = $"Explain in simple terms why '{correctOption}' is the correct answer to: '{question.Text}'. The user answered '{selectedOption}'. Keep it brief and easy to understand.";

        try
        {
            var result = await aiGenerator.GenerateQuizAsync(prompt, ct);
            var explanation = result.Questions.FirstOrDefault()?.Explanation
                ?? $"The correct answer is '{correctOption}'. {question.Explanation}";
            return Result.Success(new SimpleExplanationDto(explanation));
        }
        catch
        {
            var fallback = $"The correct answer is '{correctOption}'. {question.Explanation}";
            return Result.Success(new SimpleExplanationDto(fallback));
        }
    }
}
