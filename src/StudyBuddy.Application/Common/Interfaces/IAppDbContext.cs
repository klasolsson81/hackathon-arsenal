using Microsoft.EntityFrameworkCore;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<Course> Courses { get; }
    DbSet<Material> Materials { get; }
    DbSet<Concept> Concepts { get; }
    DbSet<Quiz> Quizzes { get; }
    DbSet<Question> Questions { get; }
    DbSet<Attempt> Attempts { get; }
    DbSet<AttemptAnswer> AttemptAnswers { get; }
    DbSet<MasteryScore> MasteryScores { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
