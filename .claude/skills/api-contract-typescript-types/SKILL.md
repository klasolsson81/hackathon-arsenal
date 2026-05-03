---
name: api-contract-typescript-types
description: >
  Manual hand-mirroring of C# DTOs to TypeScript types for hackathon
  frontend. Use when adding a new DTO on the .NET side and the React app
  needs to consume it. Skips codegen tools (NSwag, OpenAPI generators) on
  purpose — manual mirror is faster on a 6-hour hackathon and the contracts
  are small. Includes zod schemas for the cases where runtime validation
  matters.
---

# API contract: TypeScript types mirroring C# DTOs

## Why manual, not codegen

NSwag and OpenAPI generators work, but during a 6-hour hackathon they cost more than they save:
- ~15 min to set up NSwag config and integrate into build
- Every API change requires re-running codegen
- Generated types are noisy (lots of nullable bonkers, weird date types)
- For ~5–10 DTOs, hand-mirroring takes 30 seconds per type

**Decision:** mirror DTOs by hand into `src/types/api.ts`. If the API contract grows past ~20 types or stabilizes for production, revisit codegen.

## Where types live

```
web/<project>-web/src/types/api.ts     # all DTO mirrors, one file
```

One file is fine for hackathon scale. Split if it grows past ~200 lines.

## Mapping C# → TypeScript

| C# type | TypeScript type |
|---|---|
| `string` | `string` |
| `string?` | `string \| null` (or `string?` if struct context) |
| `int`, `long`, `decimal`, `double` | `number` |
| `bool` | `boolean` |
| `Guid` | `string` (UUID-shaped string) |
| `DateTime`, `DateOnly`, `DateTimeOffset` | `string` (ISO 8601) — convert with `new Date(s)` at use site |
| `TimeSpan` | `string` (`"hh:mm:ss"`) — be explicit on serialization |
| `record class Foo(string Bar)` | `interface Foo { bar: string }` (camelCase!) |
| `enum Status { Active, Archived }` | `type Status = 'Active' \| 'Archived'` (matches default JSON serialization) |
| `IReadOnlyList<T>` / `IEnumerable<T>` | `T[]` |
| `Dictionary<string, T>` | `Record<string, T>` |
| Nullable reference (`Foo?`) | `Foo \| null` |

> **Key gotcha:** ASP.NET Core defaults to `JsonSerializerOptions.Web` which is **camelCase**. Your C# property `Title` becomes JSON `title`. Mirror in TypeScript as `title`, not `Title`.

## Example: mirroring a DTO

C# side (Application/Features/JobAds/DTOs/JobAdDto.cs):
```csharp
public sealed record JobAdDto(
    Guid Id,
    string Title,
    string Company,
    decimal Salary,
    JobAdStatus Status,
    DateTime CreatedAt
);

public enum JobAdStatus
{
    Draft,
    Active,
    Archived
}
```

TypeScript side (web/<project>-web/src/types/api.ts):
```ts
export type JobAdStatus = 'Draft' | 'Active' | 'Archived'

export interface JobAd {
  id: string                // Guid → string
  title: string
  company: string
  salary: number            // decimal → number
  status: JobAdStatus
  createdAt: string         // DateTime → ISO string; convert with new Date(j.createdAt)
}

// Input types for commands — strip server-generated fields
export interface CreateJobAdInput {
  title: string
  company: string
  salary: number
}

export interface UpdateJobAdInput {
  title: string
  company: string
  salary: number
}

// Common API error shape
export interface ApiError {
  code: string
  message: string
}
```

## When to add zod schemas

Default: don't. Hand-mirror types are enough for the common case where the API is your own and you trust it.

**Add zod when:**
- Form input that needs client-side validation (Forms benefit from `zodResolver` with React Hook Form)
- Data parsed from `localStorage` or query params (untrusted source)
- Webhooks or third-party integrations

```ts
import { z } from 'zod'

export const createJobAdSchema = z.object({
  title: z.string().min(1, 'Titel krävs').max(200),
  company: z.string().min(1, 'Företag krävs').max(100),
  salary: z.number().min(0, 'Lön kan inte vara negativ'),
})

export type CreateJobAdInput = z.infer<typeof createJobAdSchema>
```

## Process when adding a new DTO

1. Add the C# DTO in `src/<Project>.Application/Features/<Feature>/DTOs/`
2. Update `src/<Project>.Application/Features/<Feature>/Commands/<Action>/<Action>Handler.cs` to return it (or to project to it)
3. **Immediately** mirror in `web/<project>-web/src/types/api.ts` — don't let the contracts drift
4. If the DTO is for a form input → also add a zod schema
5. Update the relevant TanStack Query hook to use the new type

## Date handling — the one gotcha that breaks demos

Server returns `"2026-05-04T09:30:00Z"`. To display it:
```ts
const formatted = new Date(jobAd.createdAt).toLocaleString('sv-SE', {
  year: 'numeric', month: '2-digit', day: '2-digit',
  hour: '2-digit', minute: '2-digit',
})
// → "2026-05-04 11:30"
```

Don't try to add Day.js or date-fns mid-hackathon unless you already need them. Native Intl works.

## Anti-patterns

- ❌ `any` for API responses ("we'll type it later")
- ❌ Letting C# `PascalCase` and TS `camelCase` drift — it's automatic via ASP.NET Core defaults, but verify on first endpoint
- ❌ Treating `DateTime` as `Date` — it's a string at the wire, parse at use site
- ❌ Mirroring private/internal C# types — only mirror DTOs that cross the API boundary
- ❌ Two sources of truth (one in `types/api.ts`, one inlined in a component)
