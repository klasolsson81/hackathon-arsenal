---
name: dotnet-clean-arch
description: >
  Clean Architecture layer rules and project structure for .NET 8 hackathon
  solutions. Use when scaffolding a new solution, adding a new project,
  modifying project references, or whenever a layer-boundary question comes
  up (can X import Y?). Defines what each layer can and cannot depend on,
  the canonical folder structure, and how to wire DI without leaking
  Infrastructure into Application.
---

# Clean Architecture — .NET 8 hackathon edition

This is a pattern reference, not a tutorial. Use it as the source of truth when implementer or architect makes layer decisions.

## Layer rules (non-negotiable)

| Layer | Depends on | Forbidden imports |
|---|---|---|
| **Domain** | Nothing external (just .NET BCL) | `Microsoft.EntityFrameworkCore.*`, `Mediator.*`, `Microsoft.AspNetCore.*`, any external SDK |
| **Application** | Domain + .NET BCL | `Microsoft.EntityFrameworkCore.*` (ALL of EF Core), HttpClient direct, file system direct |
| **Infrastructure** | Application + Domain + any 3rd-party | (nothing forbidden — this is the dirty layer) |
| **Api** | Application + Infrastructure (DI composition only) | Business logic of any kind in endpoints |

If you find yourself writing `using Microsoft.EntityFrameworkCore;` in a file under `src/<Project>.Domain/` or `src/<Project>.Application/` — **stop, go back, fix the design**. The fix is one of:

- Define an interface in Application (e.g. `IAppDbContext`) and let Infrastructure implement it
- Move the EF-touching code to Infrastructure
- If it's a query helper, put it in `Infrastructure/Queries/<Feature>Queries.cs` and inject it via interface

## Canonical folder structure

```
<root>/
├── src/
│   ├── <Project>.Domain/
│   │   ├── <Aggregate>/                 # one folder per aggregate root
│   │   │   ├── <Aggregate>.cs           # the entity
│   │   │   ├── <Aggregate>Id.cs         # strongly-typed ID (record struct)
│   │   │   ├── Events/                  # domain events for this aggregate
│   │   │   └── Exceptions/              # invariant-violation exceptions
│   │   ├── Common/                      # base classes (IAggregateRoot, IDomainEvent)
│   │   └── ValueObjects/                # cross-aggregate value objects
│   │
│   ├── <Project>.Application/
│   │   ├── Common/
│   │   │   ├── Behaviors/               # ValidationBehavior etc.
│   │   │   ├── Interfaces/              # IAppDbContext, IDateTimeProvider
│   │   │   └── Result.cs                # Result<T> pattern
│   │   ├── Features/
│   │   │   └── <Feature>/
│   │   │       ├── Commands/
│   │   │       │   └── <Action>/         # one folder per command
│   │   │       │       ├── <Action>Command.cs
│   │   │       │       ├── <Action>Handler.cs
│   │   │       │       └── <Action>Validator.cs
│   │   │       ├── Queries/
│   │   │       │   └── <Action>/
│   │   │       │       ├── <Action>Query.cs
│   │   │       │       └── <Action>Handler.cs
│   │   │       └── DTOs/
│   │   └── DependencyInjection.cs       # AddApplication() extension
│   │
│   ├── <Project>.Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── AppDbContext.cs          # implements IAppDbContext
│   │   │   ├── Configurations/          # one per aggregate
│   │   │   └── Seed.cs                  # demo data seeder
│   │   ├── Time/
│   │   │   └── SystemDateTimeProvider.cs
│   │   └── DependencyInjection.cs       # AddInfrastructure(connectionString)
│   │
│   └── <Project>.Api/
│       ├── Endpoints/                   # minimal API endpoint groups
│       │   └── <Feature>Endpoints.cs
│       ├── appsettings.json
│       └── Program.cs                   # composition root
│
├── tests/
│   └── <Project>.UnitTests/
│       ├── Domain/
│       └── Application/
│
└── web/
    └── <project>-web/                   # Vite+React+TS+Tailwind+shadcn
```

## Project references (write into csproj)

```xml
<!-- Application.csproj -->
<ItemGroup>
  <ProjectReference Include="..\<Project>.Domain\<Project>.Domain.csproj" />
</ItemGroup>

<!-- Infrastructure.csproj -->
<ItemGroup>
  <ProjectReference Include="..\<Project>.Application\<Project>.Application.csproj" />
  <ProjectReference Include="..\<Project>.Domain\<Project>.Domain.csproj" />
</ItemGroup>

<!-- Api.csproj -->
<ItemGroup>
  <ProjectReference Include="..\<Project>.Application\<Project>.Application.csproj" />
  <ProjectReference Include="..\<Project>.Infrastructure\<Project>.Infrastructure.csproj" />
</ItemGroup>

<!-- UnitTests.csproj -->
<ItemGroup>
  <ProjectReference Include="..\..\src\<Project>.Domain\<Project>.Domain.csproj" />
  <ProjectReference Include="..\..\src\<Project>.Application\<Project>.Application.csproj" />
</ItemGroup>
```

## DI composition pattern

`Application/DependencyInjection.cs`:
```csharp
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediator(opt => opt.ServiceLifetime = ServiceLifetime.Scoped);
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        return services;
    }
}
```

`Infrastructure/DependencyInjection.cs`:
```csharp
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(opt => opt.UseSqlite(connectionString));
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        return services;
    }
}
```

`Api/Program.cs`:
```csharp
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Default") ?? "Data Source=app.db";
builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins("http://localhost:5173")
    .AllowAnyHeader()
    .AllowAnyMethod()));
var app = builder.Build();
app.UseCors();
app.MapEndpoints();   // extension that registers all endpoint groups
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    Seed.Run(db);
}
app.Run();
```

## Hackathon shortcuts that are still OK

- `EnsureCreated()` instead of migrations — fine for hackathon
- One `AppDbContext` for everything (no bounded contexts)
- Skip `IUnitOfWork` abstraction — call `_db.SaveChangesAsync()` directly in handlers
- Skip Repository pattern — query `_db.JobAds` directly in handlers (per CLAUDE.md §5)

## Hackathon shortcuts that are NOT OK

- ❌ Skip the layer split "to save time" — the cost is paid back the moment you have 3+ entities
- ❌ Put DbContext in Application — it leaks EF concerns to handlers and breaks tests
- ❌ Reference Infrastructure from Application — circular concept, breaks the model
- ❌ Inline business logic in API endpoints — handlers exist for a reason
