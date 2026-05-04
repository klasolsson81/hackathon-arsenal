using StudyBuddy.Application.Common.Interfaces;

namespace StudyBuddy.Infrastructure.Services;

public class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
