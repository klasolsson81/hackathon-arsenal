using Microsoft.EntityFrameworkCore;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Api.Endpoints;

public static class DemoEndpoints
{
    public static void MapDemoEndpoints(this WebApplication app)
    {
        app.MapPost("/api/demo/reset", async (AppDbContext db) =>
        {
            // Delete in FK-safe order
            await db.AttemptAnswers.ExecuteDeleteAsync();
            await db.Attempts.ExecuteDeleteAsync();
            await db.MasteryScores.ExecuteDeleteAsync();
            await db.Questions.ExecuteDeleteAsync();
            await db.Quizzes.ExecuteDeleteAsync();
            await db.Concepts.ExecuteDeleteAsync();
            await db.Materials.ExecuteDeleteAsync();
            await db.Courses.ExecuteDeleteAsync();

            await DbSeeder.SeedAsync(db);

            return Results.Ok(new { message = "Demo reset complete. Seed data restored." });
        })
        .WithTags("Demo")
        .WithSummary("Reset DB and restore demo seed data");
    }
}
