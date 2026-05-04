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
            : "okänt svar";
        var correctOption = question.Options[question.CorrectOptionIndex];

        try
        {
            var explanation = await aiGenerator.ExplainAsync(question.Text, correctOption, selectedOption, ct);
            return Result.Success(new SimpleExplanationDto(explanation));
        }
        catch
        {
            return Result.Success(new SimpleExplanationDto($"Rätt svar: {correctOption}. {question.Explanation}"));
        }
    }
}
