using Mediator;
using StudyBuddy.Application.Attempts.Commands.ExplainSimple;
using StudyBuddy.Application.Attempts.Commands.SubmitAnswer;
using StudyBuddy.Application.Attempts.Queries.GetAttempt;

namespace StudyBuddy.Api.Endpoints;

public static class AttemptEndpoints
{
    public static void MapAttemptEndpoints(this WebApplication app)
    {
        var attemptsGroup = app.MapGroup("/api/attempts").WithTags("Attempts");

        attemptsGroup.MapGet("{id:guid}", async (Guid id, IMediator mediator, CancellationToken ct) =>
        {
            var attempt = await mediator.Send(new GetAttemptQuery(id), ct);
            return attempt is null ? Results.NotFound() : Results.Ok(attempt);
        });

        attemptsGroup.MapPost("{attemptId:guid}/answers", async (
            Guid attemptId,
            SubmitAnswerRequest request,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var command = new SubmitAnswerCommand(attemptId, request.QuestionId, request.SelectedOptionIndex);
            var result = await mediator.Send(command, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { code = result.ErrorCode, message = result.ErrorMessage });
        });

        var questionsGroup = app.MapGroup("/api/questions").WithTags("Questions");

        questionsGroup.MapPost("{questionId:guid}/explain", async (
            Guid questionId,
            ExplainRequest request,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var command = new ExplainSimpleCommand(questionId, request.SelectedOptionIndex);
            var result = await mediator.Send(command, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { code = result.ErrorCode, message = result.ErrorMessage });
        });
    }
}

public record SubmitAnswerRequest(Guid QuestionId, int SelectedOptionIndex);
public record ExplainRequest(int SelectedOptionIndex);
