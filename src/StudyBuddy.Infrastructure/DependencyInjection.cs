using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudyBuddy.Application.Common.Interfaces;
using StudyBuddy.Infrastructure.Persistence;
using StudyBuddy.Infrastructure.Services;

namespace StudyBuddy.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlite("Data Source=app.db"));

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();

        var apiKey = config["Anthropic:ApiKey"];
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            services.AddHttpClient<IAiQuizGenerator, AnthropicQuizGenerator>();
        }
        else
        {
            services.AddScoped<IAiQuizGenerator, FallbackQuizGenerator>();
        }

        return services;
    }
}
