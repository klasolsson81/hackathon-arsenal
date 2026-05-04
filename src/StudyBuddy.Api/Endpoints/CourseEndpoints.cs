using Mediator;
using StudyBuddy.Application.Courses.Commands.AddMaterial;
using StudyBuddy.Application.Courses.Commands.CreateCourse;
using StudyBuddy.Application.Courses.Queries.GetCourse;
using StudyBuddy.Application.Courses.Queries.GetCourses;
using StudyBuddy.Application.Courses.Queries.GetCourseProgress;
using StudyBuddy.Application.Attempts.Commands.StartAttempt;
using StudyBuddy.Application.Courses.Commands.AddYoutubeMaterial;
using StudyBuddy.Application.Courses.Commands.AddGithubMaterial;
using StudyBuddy.Domain.Enums;

namespace StudyBuddy.Api.Endpoints;

public static class CourseEndpoints
{
    public static void MapCourseEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/courses").WithTags("Courses");

        group.MapGet("", async (IMediator mediator, CancellationToken ct) =>
        {
            var courses = await mediator.Send(new GetCoursesQuery(), ct);
            return Results.Ok(courses);
        });

        group.MapGet("{id:guid}", async (Guid id, IMediator mediator, CancellationToken ct) =>
        {
            var course = await mediator.Send(new GetCourseQuery(id), ct);
            return course is null ? Results.NotFound() : Results.Ok(course);
        });

        group.MapPost("", async (CreateCourseCommand command, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(command, ct);
            return result.IsSuccess
                ? Results.Created($"/api/courses/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { code = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("{id:guid}/materials", async (
            Guid id,
            AddMaterialRequest request,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var command = new AddMaterialCommand(id, request.Type, request.Content);
            var result = await mediator.Send(command, ct);
            return result.IsSuccess
                ? Results.Created($"/api/courses/{id}", new { quizId = result.Value })
                : Results.BadRequest(new { code = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("{id:guid}/attempts", async (Guid id, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new StartAttemptCommand(id), ct);
            return result.IsSuccess
                ? Results.Created($"/api/attempts/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { code = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapGet("{id:guid}/progress", async (Guid id, IMediator mediator, CancellationToken ct) =>
        {
            var progress = await mediator.Send(new GetCourseProgressQuery(id), ct);
            return progress is null ? Results.NotFound() : Results.Ok(progress);
        });

        group.MapPost("{id:guid}/materials/youtube", async (
            Guid id,
            AddYoutubeRequest request,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var result = await mediator.Send(new AddYoutubeMaterialCommand(id, request.YoutubeUrl), ct);
            return result.IsSuccess
                ? Results.Created($"/api/courses/{id}", new { quizId = result.Value })
                : Results.BadRequest(new { code = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("{id:guid}/materials/github", async (
            Guid id,
            AddGithubRequest request,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var result = await mediator.Send(new AddGithubMaterialCommand(id, request.RepoUrl), ct);
            return result.IsSuccess
                ? Results.Created($"/api/courses/{id}", new { quizId = result.Value })
                : Results.BadRequest(new { code = result.ErrorCode, message = result.ErrorMessage });
        });
    }
}

public record AddMaterialRequest(MaterialType Type, string Content);
public record AddYoutubeRequest(string YoutubeUrl);
public record AddGithubRequest(string RepoUrl);
