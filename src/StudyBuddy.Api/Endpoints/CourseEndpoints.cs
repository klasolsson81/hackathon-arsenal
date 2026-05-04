using Mediator;
using StudyBuddy.Application.Courses.Commands.AddMaterial;
using StudyBuddy.Application.Courses.Commands.AddPdfMaterial;
using StudyBuddy.Application.Courses.Commands.CreateCourse;
using StudyBuddy.Application.Courses.Commands.DeleteMaterial;
using StudyBuddy.Application.Courses.Queries.GetCourse;
using StudyBuddy.Application.Courses.Queries.GetCourses;
using StudyBuddy.Application.Courses.Queries.GetCourseProgress;
using StudyBuddy.Application.Courses.Queries.GetCourseMaterials;
using StudyBuddy.Application.Courses.Queries.GetCourseConcepts;
using StudyBuddy.Application.Courses.Queries.GetCourseOverview;
using StudyBuddy.Application.Courses.Queries.GetConceptDetail;
using StudyBuddy.Application.Attempts.Commands.StartAttempt;
using StudyBuddy.Application.Courses.Commands.AddYoutubeMaterial;
using StudyBuddy.Application.Courses.Commands.AddGithubMaterial;
using StudyBuddy.Application.Quizzes.Commands.GenerateQuiz;
using StudyBuddy.Application.Exercises.Commands.StartExercise;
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
                ? Results.Created($"/api/courses/{id}/materials/{result.Value!.MaterialId}", new { materialId = result.Value.MaterialId })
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

        group.MapGet("{id:guid}/materials", async (Guid id, IMediator mediator, CancellationToken ct) =>
        {
            var materials = await mediator.Send(new GetCourseMaterialsQuery(id), ct);
            return Results.Ok(materials);
        });

        group.MapDelete("{id:guid}/materials/{materialId:guid}", async (
            Guid id,
            Guid materialId,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var result = await mediator.Send(new DeleteMaterialCommand(id, materialId), ct);
            return result.IsSuccess
                ? Results.NoContent()
                : Results.NotFound(new { code = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("{id:guid}/materials/youtube", async (
            Guid id,
            AddYoutubeRequest request,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var result = await mediator.Send(new AddYoutubeMaterialCommand(id, request.YoutubeUrl), ct);
            return result.IsSuccess
                ? Results.Created($"/api/courses/{id}/materials/{result.Value!.MaterialId}", new { materialId = result.Value.MaterialId })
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
                ? Results.Created($"/api/courses/{id}/materials/{result.Value!.MaterialId}", new { materialId = result.Value.MaterialId })
                : Results.BadRequest(new { code = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("{id:guid}/materials/pdf", async (
            Guid id,
            IFormFile file,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var validationError = ValidatePdfFile(file);
            if (validationError is not null) return validationError;

            using var stream = file.OpenReadStream();
            var result = await mediator.Send(new AddPdfMaterialCommand(id, file.FileName ?? string.Empty, stream), ct);
            return result.IsSuccess
                ? Results.Created($"/api/courses/{id}/materials/{result.Value!.MaterialId}", new { materialId = result.Value.MaterialId })
                : Results.BadRequest(new { code = result.ErrorCode, message = result.ErrorMessage });
        }).DisableAntiforgery();

        group.MapPost("{id:guid}/quizzes", async (
            Guid id,
            GenerateQuizRequest? request,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var command = new GenerateQuizCommand(id, request?.MaterialIds);
            var result = await mediator.Send(command, ct);
            return result.IsSuccess
                ? Results.Created($"/api/courses/{id}/quizzes/{result.Value!.QuizId}", new { quizId = result.Value.QuizId, questionCount = result.Value.QuestionCount })
                : Results.BadRequest(new { code = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapGet("{id:guid}/concepts", async (Guid id, IMediator mediator, CancellationToken ct) =>
        {
            var concepts = await mediator.Send(new GetCourseConceptsQuery(id), ct);
            return Results.Ok(concepts);
        });

        group.MapGet("{id:guid}/overview", async (Guid id, IMediator mediator, CancellationToken ct) =>
        {
            var overview = await mediator.Send(new GetCourseOverviewQuery(id), ct);
            return overview is null ? Results.NotFound() : Results.Ok(overview);
        });

        group.MapGet("{id:guid}/concepts/{conceptId:guid}", async (Guid id, Guid conceptId, IMediator mediator, CancellationToken ct) =>
        {
            var detail = await mediator.Send(new GetConceptDetailQuery(id, conceptId), ct);
            return detail is null
                ? Results.NotFound(new { code = "NOT_FOUND", message = "Concept not found in this course." })
                : Results.Ok(detail);
        });

        group.MapPost("{id:guid}/exercises", async (
            Guid id,
            StartExerciseRequest request,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var result = await mediator.Send(new StartExerciseCommand(id, request.ConceptId), ct);
            return result.IsSuccess
                ? Results.Created($"/api/attempts/{result.Value!.QuizId}", result.Value)
                : Results.BadRequest(new { code = result.ErrorCode, message = result.ErrorMessage });
        });
    }

    public static IResult? ValidatePdfFile(IFormFile file)
    {
        const long maxBytes = 10 * 1024 * 1024;
        if (file.Length > maxBytes)
            return Results.BadRequest(new { code = "PDF_TOO_LARGE", message = "File exceeds the 10 MB limit." });

        if (string.IsNullOrEmpty(file.FileName))
            return Results.BadRequest(new { code = "VALIDATION", message = "File must have a name." });

        var isPdfContentType = string.Equals(file.ContentType, "application/pdf", StringComparison.OrdinalIgnoreCase)
            || string.Equals(file.ContentType, "application/octet-stream", StringComparison.OrdinalIgnoreCase);
        var hasPdfExtension = file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);

        if (!isPdfContentType && !hasPdfExtension)
            return Results.BadRequest(new { code = "VALIDATION", message = "File must be a PDF (.pdf extension required)." });

        return null;
    }
}

public record AddMaterialRequest(MaterialType Type, string Content);
public record AddYoutubeRequest(string YoutubeUrl);
public record AddGithubRequest(string RepoUrl);
public record GenerateQuizRequest(List<Guid>? MaterialIds);
public record StartExerciseRequest(Guid ConceptId);
