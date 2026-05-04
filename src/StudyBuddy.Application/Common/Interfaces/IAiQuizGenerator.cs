using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Common.Interfaces;

public interface IAiQuizGenerator
{
    Task<GeneratedQuizDto> GenerateQuizAsync(string content, CancellationToken cancellationToken = default);
}
