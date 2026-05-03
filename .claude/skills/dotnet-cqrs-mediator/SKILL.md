---
name: dotnet-cqrs-mediator
description: >
  CQRS pattern with Mediator.SourceGenerator for hackathon .NET 8 solutions.
  Use when adding a new command, query, handler, validator, or DTO. Covers
  the canonical file layout per command, Result<T> error handling, and
  pipeline behaviors for validation. Use over MediatR — see the licens/perf
  note below.
---

# CQRS via Mediator.SourceGenerator

## Why this library, not MediatR

> **Note för framtida-Klas:** vi bytte från MediatR till `Mediator.SourceGenerator` (Martin Othamar) av två anledningar:
>
> 1. **Licens.** MediatR v12+ är kommersiell — Jimmy Bogard ändrade licensen 2024. Det är inget vi vill brottas med på ett hackaton (eller ens efteråt), inte ens om "vi inte säljer det".
> 2. **Prestanda.** `Mediator.SourceGenerator` använder source generators istället för reflection — handler-dispatch är compile-time, inte runtime. Mätningar visar 50–100× snabbare än MediatR i pipeline-overhead. Märks inte på en demo, men det är gratis.
>
> APIerna är ~95 % identiska. Migrera tillbaka skulle bara orsaka licensbråk för noll gain. **Byt inte tillbaka av reflex.**

## NuGet-paket att installera

```bash
# Application-projektet
dotnet add src/<Project>.Application package Mediator.SourceGenerator
dotnet add src/<Project>.Application package Mediator
dotnet add src/<Project>.Application package FluentValidation

# Api-projektet (DI-binding för Mediator)
dotnet add src/<Project>.Api package Mediator.AspNetCore
```

## Filstruktur per command (canonical)

```
Application/Features/<Feature>/Commands/<Action>/
├── <Action>Command.cs       # Request record + IRequest<Result<T>>
├── <Action>Handler.cs       # ICommandHandler<<Action>Command, Result<T>>
└── <Action>Validator.cs     # AbstractValidator<<Action>Command>
```

Per query: samma struktur under `Queries/<Action>/`.

## Command template

```csharp
// CreateJobAdCommand.cs
namespace <Project>.Application.Features.JobAds.Commands.CreateJobAd;

public sealed record CreateJobAdCommand(
    string Title,
    string Company,
    decimal Salary
) : ICommand<Result<JobAdId>>;
```

```csharp
// CreateJobAdHandler.cs
namespace <Project>.Application.Features.JobAds.Commands.CreateJobAd;

public sealed class CreateJobAdHandler : ICommandHandler<CreateJobAdCommand, Result<JobAdId>>
{
    private readonly IAppDbContext _db;
    private readonly IDateTimeProvider _clock;

    public CreateJobAdHandler(IAppDbContext db, IDateTimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public async ValueTask<Result<JobAdId>> Handle(CreateJobAdCommand cmd, CancellationToken ct)
    {
        var jobAd = JobAd.Create(cmd.Title, cmd.Company, cmd.Salary, _clock.UtcNow);
        _db.JobAds.Add(jobAd);
        await _db.SaveChangesAsync(ct);
        return Result.Success(jobAd.Id);
    }
}
```

```csharp
// CreateJobAdValidator.cs
namespace <Project>.Application.Features.JobAds.Commands.CreateJobAd;

public sealed class CreateJobAdValidator : AbstractValidator<CreateJobAdCommand>
{
    public CreateJobAdValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Company).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Salary).GreaterThanOrEqualTo(0);
    }
}
```

## Query template

```csharp
// GetJobAdByIdQuery.cs
public sealed record GetJobAdByIdQuery(Guid Id) : IQuery<Result<JobAdDto>>;

// GetJobAdByIdHandler.cs
public sealed class GetJobAdByIdHandler : IQueryHandler<GetJobAdByIdQuery, Result<JobAdDto>>
{
    private readonly IAppDbContext _db;
    public GetJobAdByIdHandler(IAppDbContext db) => _db = db;

    public async ValueTask<Result<JobAdDto>> Handle(GetJobAdByIdQuery query, CancellationToken ct)
    {
        var dto = await _db.JobAds
            .AsNoTracking()
            .Where(j => j.Id == query.Id)
            .Select(j => new JobAdDto(j.Id, j.Title, j.Company, j.Salary))
            .FirstOrDefaultAsync(ct);

        return dto is null
            ? Result.Failure<JobAdDto>("NOT_FOUND", $"Annons {query.Id} hittades inte")
            : Result.Success(dto);
    }
}
```

## Result<T> pattern (minimal)

```csharp
// Application/Common/Result.cs
public sealed class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? ErrorCode { get; }
    public string? ErrorMessage { get; }

    private Result(bool ok, T? value, string? code, string? msg)
        => (IsSuccess, Value, ErrorCode, ErrorMessage) = (ok, value, code, msg);

    public static Result<T> Success(T value) => new(true, value, null, null);
    public static Result<T> Failure(string code, string msg) => new(false, default, code, msg);
}

public static class Result
{
    public static Result<T> Success<T>(T value) => Result<T>.Success(value);
    public static Result<T> Failure<T>(string code, string msg) => Result<T>.Failure(code, msg);
}
```

## Validation pipeline behavior

```csharp
// Application/Common/Behaviors/ValidationBehavior.cs
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;
    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators) => _validators = validators;

    public async ValueTask<TResponse> Handle(TRequest message, MessageHandlerDelegate<TRequest, TResponse> next, CancellationToken ct)
    {
        if (!_validators.Any()) return await next(message, ct);
        var ctx = new ValidationContext<TRequest>(message);
        var failures = (await Task.WhenAll(_validators.Select(v => v.ValidateAsync(ctx, ct))))
            .SelectMany(r => r.Errors).Where(e => e is not null).ToList();
        if (failures.Count > 0) throw new ValidationException(failures);
        return await next(message, ct);
    }
}
```

Register in `Application/DependencyInjection.cs`:
```csharp
services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
```

## Endpoint wiring (minimal API)

```csharp
// Api/Endpoints/JobAdsEndpoints.cs
public static class JobAdsEndpoints
{
    public static void MapJobAdsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/jobads").WithTags("JobAds");

        group.MapPost("", async (CreateJobAdCommand cmd, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(cmd, ct);
            return result.IsSuccess
                ? Results.Created($"/api/jobads/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { code = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetJobAdByIdQuery(id), ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound();
        });
    }
}
```

In `Program.cs`: `app.MapJobAdsEndpoints();` (or build a `MapEndpoints()` extension that calls all groups).

## Anti-patterns (CLAUDE.md §5)

- ❌ `using MediatR;` anywhere — vi använder Mediator.SourceGenerator
- ❌ `IRequest<T>` / `IRequestHandler<,>` (MediatR-namn) — använd `ICommand<T>` / `IQuery<T>` / `ICommandHandler<,>`
- ❌ Handler returnerar domain entity — alltid DTO
- ❌ Handler gör 3+ saker — splitta till flera commands
- ❌ Magic strings för status — använd enum eller SmartEnum
- ❌ `DateTime.UtcNow` direkt — alltid via `IDateTimeProvider`

## När du är osäker

Söker du efter "jag har en ny feature, vad är checklistan?":

1. Skapa mappen `Application/Features/<Feature>/Commands/<Action>/`
2. Skapa `<Action>Command.cs`, `<Action>Handler.cs`, `<Action>Validator.cs` enligt mallarna ovan
3. Lägg till DTO i `Application/Features/<Feature>/DTOs/`
4. Lägg till endpoint i `Api/Endpoints/<Feature>Endpoints.cs`
5. Skriv test i `tests/<Project>.UnitTests/Application/<Feature>/<Action>HandlerTests.cs`
6. Kör `dotnet build` + `dotnet test`
