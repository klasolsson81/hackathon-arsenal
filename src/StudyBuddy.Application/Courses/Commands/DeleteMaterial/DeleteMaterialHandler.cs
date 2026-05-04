using Mediator;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common;
using StudyBuddy.Application.Common.Interfaces;

namespace StudyBuddy.Application.Courses.Commands.DeleteMaterial;

public sealed class DeleteMaterialHandler(IAppDbContext db)
    : ICommandHandler<DeleteMaterialCommand, Result<bool>>
{
    public async ValueTask<Result<bool>> Handle(DeleteMaterialCommand command, CancellationToken ct)
    {
        var material = await db.Materials
            .FirstOrDefaultAsync(m => m.Id == command.MaterialId && m.CourseId == command.CourseId, ct);

        if (material is null)
            return Result.Failure<bool>("NOT_FOUND", $"Material {command.MaterialId} not found");

        // 1. Collect IDs for cascade
        var quizIds = await db.Quizzes
            .Where(q => q.MaterialId == command.MaterialId)
            .Select(q => q.Id)
            .ToListAsync(ct);

        var questionIds = await db.Questions
            .Where(q => quizIds.Contains(q.QuizId))
            .Select(q => q.Id)
            .ToListAsync(ct);

        // 2. Delete in FK-safe order: AttemptAnswers → Questions → Quizzes → Concepts → Material
        if (questionIds.Count > 0)
        {
            var answers = await db.AttemptAnswers
                .Where(a => questionIds.Contains(a.QuestionId))
                .ToListAsync(ct);
            db.AttemptAnswers.RemoveRange(answers);

            var questions = await db.Questions
                .Where(q => questionIds.Contains(q.Id))
                .ToListAsync(ct);
            db.Questions.RemoveRange(questions);
        }

        if (quizIds.Count > 0)
        {
            var quizzes = await db.Quizzes
                .Where(q => quizIds.Contains(q.Id))
                .ToListAsync(ct);
            db.Quizzes.RemoveRange(quizzes);
        }

        // Concepts have no MaterialId FK — delete all for course when material is removed
        var concepts = await db.Concepts
            .Where(c => c.CourseId == command.CourseId)
            .ToListAsync(ct);
        db.Concepts.RemoveRange(concepts);

        db.Materials.Remove(material);

        await db.SaveChangesAsync(ct);
        return Result.Success(true);
    }
}
