using Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace StudyBuddy.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediator(opt => opt.ServiceLifetime = ServiceLifetime.Scoped);
        services.AddMemoryCache();
        return services;
    }
}
