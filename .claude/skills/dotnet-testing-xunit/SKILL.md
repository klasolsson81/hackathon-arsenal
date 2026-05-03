---
name: dotnet-testing-xunit
description: >
  xUnit + FluentAssertions + Moq testing patterns for hackathon .NET 8
  Application and Domain layers. Use when writing a new test, deciding
  what to test, or fixing flaky tests. Covers handler unit tests with
  faked DbContext, domain invariant tests, and the AAA structure.
  Hackathon scope: Application handlers + Domain — no integration tests
  on endpoints unless time allows.
---

# Testing — xUnit + FluentAssertions + Moq

## NuGet packages

```bash
# Already added by `dotnet new xunit`:
# - xunit, xunit.runner.visualstudio, Microsoft.NET.Test.Sdk

# Add to UnitTests project:
dotnet add tests/<Project>.UnitTests package FluentAssertions
dotnet add tests/<Project>.UnitTests package Moq
dotnet add tests/<Project>.UnitTests package Microsoft.EntityFrameworkCore.InMemory
```

## What to test (and what to skip during hackathon)

| Layer | Test? | Why |
|---|---|---|
| Domain entity invariants | **Yes** — high ROI | Cheap to write, catches refactoring breakage instantly |
| Application handler happy path | **Yes** — high ROI | Single most useful test type. Run on every change. |
| Application handler validation failure | **Yes — at least one** | Confirms validator wires through |
| FluentValidation rules | Skip (covered indirectly by handler test with validation) |
| API endpoints (controllers/minimal API) | Skip unless time allows | Smoke-test in browser instead |
| Frontend components | Skip on hackathon | Not the bottleneck |

**Rule of thumb:** if writing a test takes >5 min and the code it covers is already exercised by another test, skip it.

## File layout

```
tests/<Project>.UnitTests/
├── Domain/
│   └── <Aggregate>/
│       └── <Aggregate>Tests.cs           # invariants, state transitions
└── Application/
    └── <Feature>/
        └── <Action>HandlerTests.cs       # one file per command/query
```

## Test naming

`<MethodOrClass>_<Scenario>_<Expected>`

Examples:
- `CreateJobAdHandler_ValidInput_ReturnsId`
- `JobAd_Create_ThrowsWhenTitleEmpty`
- `GetJobAdByIdHandler_NonexistentId_ReturnsNotFound`

## Domain test template (no DbContext needed)

```csharp
using FluentAssertions;
using Xunit;

namespace <Project>.UnitTests.Domain.JobAds;

public class JobAdTests
{
    [Fact]
    public void Create_ValidInput_ReturnsJobAd()
    {
        var jobAd = JobAd.Create("Senior dev", "Spotify", 65000, DateTime.UtcNow);

        jobAd.Title.Should().Be("Senior dev");
        jobAd.Company.Should().Be("Spotify");
        jobAd.Salary.Should().Be(65000);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_InvalidTitle_Throws(string? title)
    {
        Action act = () => JobAd.Create(title!, "Spotify", 65000, DateTime.UtcNow);

        act.Should().Throw<DomainException>()
            .WithMessage("*title*");
    }
}
```

## Handler test template (faked DbContext via in-memory provider)

For hackathon speed, EF Core InMemory provider is fine. (Not for production, but it's a hackathon — Testcontainers is overkill.)

```csharp
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace <Project>.UnitTests.Application.JobAds;

public class CreateJobAdHandlerTests
{
    private static AppDbContext NewDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task Handle_ValidCommand_PersistsAndReturnsId()
    {
        // Arrange
        var db = NewDb();
        var clock = new Mock<IDateTimeProvider>();
        clock.Setup(c => c.UtcNow).Returns(new DateTime(2026, 5, 4, 9, 0, 0, DateTimeKind.Utc));

        var sut = new CreateJobAdHandler(db, clock.Object);
        var cmd = new CreateJobAdCommand("Senior dev", "Spotify", 65000m);

        // Act
        var result = await sut.Handle(cmd, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBe(Guid.Empty);
        var saved = await db.JobAds.FirstOrDefaultAsync(j => j.Id == result.Value);
        saved.Should().NotBeNull();
        saved!.Title.Should().Be("Senior dev");
    }

    [Fact]
    public async Task Handle_NegativeSalary_ThrowsValidation()
    {
        var db = NewDb();
        var clock = new Mock<IDateTimeProvider>();
        var validator = new CreateJobAdValidator();

        var sut = new CreateJobAdHandler(db, clock.Object);
        var cmd = new CreateJobAdCommand("Senior dev", "Spotify", -100m);

        var validation = await validator.ValidateAsync(cmd);

        validation.IsValid.Should().BeFalse();
        validation.Errors.Should().Contain(e => e.PropertyName == "Salary");
    }
}
```

## AAA structure

```csharp
// Arrange — set up dependencies, inputs, mocks
var sut = ...;
var cmd = new CreateJobAdCommand(...);

// Act — single call to the system under test
var result = await sut.Handle(cmd, CancellationToken.None);

// Assert — explicit, one block, no surprise side-effect checks
result.IsSuccess.Should().BeTrue();
```

Comments `// Arrange`, `// Act`, `// Assert` are encouraged for readability.

## Mocking patterns

```csharp
// IDateTimeProvider — fake time
var clock = new Mock<IDateTimeProvider>();
clock.Setup(c => c.UtcNow).Returns(DateTime.UtcNow);

// Verify a method was called
clock.Verify(c => c.UtcNow, Times.Once);

// Verify a method was NOT called
mock.Verify(m => m.Something(), Times.Never);
```

## Anti-patterns

- ❌ Test using `DateTime.UtcNow` directly — non-deterministic. Use injected `IDateTimeProvider`.
- ❌ Test asserting on `.Message.Contains("text")` — fragile to copy changes.
- ❌ One huge test that arranges 5 things and asserts 8 — split into focused tests.
- ❌ Snapshot tests for hackathon UI — too brittle, too slow.
- ❌ Sleep/Wait/Thread.Sleep in tests.
- ❌ Tests that depend on test execution order.
- ❌ Reusing one DbContext across multiple tests in the same class — each test gets `Guid.NewGuid()` as DB name.

## Running tests

```bash
# All tests
dotnet test

# Filter by class
dotnet test --filter "FullyQualifiedName~CreateJobAdHandler"

# Watch mode (re-run on change)
dotnet watch test
```

## When tests fail mid-hackathon

1. **Read the failure message in full** — don't guess
2. **Decide:** is the test wrong, or the code wrong?
3. Fix one of them. **Don't change both at the same time.**
4. Re-run. If still failing → read again, don't try the same thing twice.
