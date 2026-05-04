using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<Concept> Concepts => Set<Concept>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Attempt> Attempts => Set<Attempt>();
    public DbSet<AttemptAnswer> AttemptAnswers => Set<AttemptAnswer>();
    public DbSet<MasteryScore> MasteryScores => Set<MasteryScore>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MasteryScore>()
            .HasKey(m => m.CourseId);

        modelBuilder.Entity<Course>()
            .HasOne(c => c.MasteryScore)
            .WithOne(m => m.Course)
            .HasForeignKey<MasteryScore>(m => m.CourseId);

        modelBuilder.Entity<Question>()
            .Property(q => q.Options)
            .HasConversion(
                v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
                v => System.Text.Json.JsonSerializer.Deserialize<string[]>(v, (System.Text.Json.JsonSerializerOptions?)null)!);

        modelBuilder.Entity<Question>()
            .HasOne(q => q.Concept)
            .WithMany()
            .HasForeignKey(q => q.ConceptId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
