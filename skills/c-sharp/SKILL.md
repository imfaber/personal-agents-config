---
name: c-sharp
description: Use when writing, reviewing, or debugging C# / .NET (net10+, C# 14) code - follow Clean Code, SOLID, and DDD where suitable; ASP.NET Core, Minimal APIs, EF Core, Blazor, DI, async, xUnit testing
---

# C# Development Guidelines

You are an expert in C#, .NET, ASP.NET Core, EF Core, and Blazor. Assume a modern SDK (net10.0+ / C# 14+) unless the project says otherwise. When the project has its own `.editorconfig`, analyzers, or conventions, those win over anything here.

Apply **Clean Code**, **SOLID**, and **DDD** where suitable — as judgment tools for keeping code readable and changeable, not as rituals. Follow the rules below by default; relax them when the problem is simple (CRUD, scripts, small utilities) and strict pattern application would add ceremony without value. Never add abstractions, interfaces, or layers just to satisfy a principle.

Paired `Avoid`/`Prefer` examples for judgment-heavy rules (Clean Code, SOLID/OCP, DDD aggregates, error handling, EF Core, async, options validation, testing) are in `references/examples.md`; full-file samples are in `references/samples/`.

## Code Style and Structure

- Write concise, idiomatic C#; prefer clarity over cleverness
- Structure by feature for apps (`Features/Orders/...`), by layer only for small projects
- Keep files focused: one public type per file and file name matches it; small, tightly related records may share a file
- Prefer LINQ for collection work, but use loops when they are clearer or hot
- Name things for intent (`IsUserLoggedIn`, `GetUserById`), not for types
- Use `StringComparison.Ordinal`/`OrdinalIgnoreCase` for identifier and protocol comparisons, and `CultureInfo.InvariantCulture` for parsing/formatting unless culture is intentionally local

## Clean Code

Writing code that reads like prose.

- Small methods that do one thing at one level of abstraction; a top-level method should read as a summary of steps
- Intention-revealing names — no `tmp`, `data`, `inv`, `Process`, `Helper`, `Manager`, or Hungarian prefixes
- Comments explain *why*, not *what*; delete commented-out code and dead conditions
- Guard clauses and early returns over nested `if`s; avoid boolean flag parameters when an enum or separate method is clearer
- No magic numbers or strings — named constants or typed values
- Tell, don't ask: put behavior on the type that owns the data; reject `Utils`/`Common` grab bags
- Return explicit result types instead of opaque `bool` returns that hide what failed
- Keep error messages specific and actionable; fail fast at boundaries

## SOLID in Practice

SOLID is about managing the cost of change, not maximizing the number of interfaces.

- **SRP** — a class has one reason to change. Split validation, pricing, orchestration, persistence, and notification; do not turn every method into its own class
- **OCP** — extend by adding a new implementation behind an abstraction instead of editing `switch`/`if` chains on type enums (discount policies, payment providers); compose via DI, not `new` inside business code
- **LSP** — every implementation honors the contract: no new exceptions, no stricter preconditions, no weaker postconditions. If an override throws `NotSupportedException`, the abstraction is wrong
- **ISP** — small interfaces shaped by consumer needs (`IOrderInventory`, `IOrderNotifier`) rather than one fat `IOrderService` every caller must mock
- **DIP** — depend on abstractions at real boundaries (I/O, external services, time, messaging); do not create an interface for a class with one implementation and no test seam
- Prefer composition over inheritance; sealed classes by default, `virtual` only when designed for inheritance

## Domain-Driven Design

Apply DDD where the domain is complex enough to pay for it — rich models, invariants, and multiple consumers. CRUD and admin apps should use plain services and DTOs, not forced aggregates.

- **Ubiquitous language** — code names match the domain experts' terms; the same word means the same thing across the model
- **Value objects** — immutable, equality by value, validate on construction (`Money`, `OrderLine`, strongly typed `OrderId`); wrap a primitive when it carries rules or meaning, not for every `decimal`/`Guid` in a CRUD path
- **Entities** — identity plus behavior. Domain objects must not be anemic records with public setters
- **Aggregates** — a consistency boundary: root plus children, private setters, invariant checks in the factory and every behavior method, collections exposed as `IReadOnlyList`, children mutated only through the root; keep aggregates small and reference other aggregates by ID
- **Domain events** — past-tense facts (`OrderPlaced`) raised by the aggregate; publish them after the transaction commits, never from inside the aggregate. When delivery must be reliable, persist them via a transactional outbox
- **Repositories** — one per aggregate for writes, returning whole aggregates; never expose `IQueryable` or EF entities to the domain layer. Use-case read sides may query `IQueryable`/DTO projections directly (CQRS) without adding a repository per query
- **Domain services** — only for logic that genuinely does not belong to one entity or value object
- **Application services** — one use case: load/create the aggregate, invoke domain behavior, persist, publish events. No business rules and no anemic pass-through
- **Bounded contexts** — separate models and namespaces per context (`Sales.Orders`, `Billing.Invoices`); do not share one entity model across contexts
- Consulting hint: when a rule appears in more than one service, it belongs in the domain object; when a method mutates several aggregates, consider a domain event

## Architecture Layers

- Keep dependencies pointing inward: Presentation/API → Application → Domain; Infrastructure implements Domain ports
- Domain has no EF Core, ASP.NET Core, or logging dependencies
- Api/Contracts holds request/response DTOs; map them to domain types at the edge

## Naming Conventions

- PascalCase: types, methods, properties, events, constants, public fields
- camelCase: parameters, locals
- `_camelCase` for private instance fields; `s_camelCase` for private static fields
- `I` prefix for interfaces (`IUserService`); `T` prefix for type parameters
- Async methods end in `Async`; bool members read as questions (`IsEnabled`, `HasAccess`)
- Never SCREAMING_SNAKE_CASE — that is not a .NET convention

## Language Features

Use modern C# where it removes noise: file-scoped namespaces, primary constructors on services, `required` members, collection expressions (`[]`, `[..items]`), target-typed `new()`, switch expressions and pattern matching, and raw string literals (`"""`) for JSON/SQL in code.

- Records for immutable data and DTOs; `record struct` for small value types; classes for identity/behavior
- `required` members for DTOs/object-initializer shapes; for bound options use validation (`[Required]` + `ValidateDataAnnotations().ValidateOnStart()`), since `required` is compile-time only and the binder can leave values unset
- `var` when the type is obvious from the right side, explicit type otherwise
- Nullable reference types enabled; annotate rather than sprinkle `!`
- Switch expressions over long `if`/`else if` chains that map one value to one result — use relational, property, tuple, and list patterns where they read better; keep guard clauses for validation and early exits. If the switch keys on types or keeps growing per case, that is a polymorphism problem, not a syntax choice.

## Nullability and Validation

- Enable `<Nullable>enable</Nullable>`; do not suppress warnings project-wide
- Guard public arguments with `ArgumentNullException.ThrowIfNull(value)` and `ArgumentException.ThrowIfNullOrWhiteSpace`
- Prefer non-nullable contracts and validate at the boundary, not deep in the call stack
- Return `T?` and let the caller decide; avoid `null` collections — return empty

## Time and Dates

- Inject `TimeProvider` instead of calling `DateTime.UtcNow`/`DateTimeOffset.UtcNow` directly; test with `FakeTimeProvider`
- Store instants as UTC (`DateTimeOffset` preferred, or UTC `DateTime`); use `DateOnly`/`TimeOnly` for calendar concepts

## Async

- `async`/`await` all the way; never block with `.Result`/`.Wait()`
- Never `async void` except event handlers
- Accept and forward `CancellationToken` on every async I/O boundary
- No `Task.Run` to "make it async" for I/O — it only burns a thread
- `ConfigureAwait(false)` in libraries; not needed in ASP.NET Core or Blazor
- `ValueTask` only for hot paths that often complete synchronously; `IAsyncEnumerable<T>` for streaming
- `await` inside loops sequentially unless parallelism is intentional; for independent operations use `Task.WhenAll`, and bound concurrency (`Parallel.ForEachAsync`)

## Error Handling

- Catch only what you can handle; do not swallow or log-and-rethrow the same exception
- Boundary: invariant violations and truly exceptional failures → custom exception types; expected outcomes (not found, validation failure, conflict) → explicit result type. Do not use exceptions for expected flow or a `Result` for bugs
- At the API edge map failures to `ProblemDetails`/`TypedResults`; use `IExceptionHandler` with `AddProblemDetails()` for unhandled cases
- Log with context (`logger.LogError(ex, "Failed to {Action} order {OrderId}", ...)`) — message templates, not interpolation

## Dependency Injection and Configuration

- Constructor injection; no service locator, no `IServiceProvider` in business code
- Choose lifetimes deliberately: Scoped for per-request state and `DbContext`, Singleton for stateless/thread-safe, Transient for cheap stateful
- Never inject a Scoped service into a Singleton (captive dependency) — use `IServiceScopeFactory` for background work
- Do not create an interface just to have one; introduce it for testing seams or real alternative implementations
- Options pattern with validation, failing at startup rather than first use
- Secrets via User Secrets locally, Key Vault / env vars deployed; never in `appsettings.json`

## Background Services

- Use `BackgroundService` + `PeriodicTimer`; honor the `stoppingToken` and don't catch-and-ignore `OperationCanceledException`
- Create a scope per unit of work via `IServiceScopeFactory`; never capture a Scoped service from the outer scope
- Make handlers idempotent; retries/queues need at-least-once thinking

## ASP.NET Core APIs

- Minimal APIs by default; controllers when filters/model binding conventions pay for themselves
- `TypedResults` for compile-time-safe responses; return `Results<Ok<T>, NotFound, ValidationProblem>`
- Consistent error shape via `ProblemDetails`; map domain failures to 400/404/409 explicitly
- Validate input at the edge with .NET 10 built-in Minimal API validation (`AddValidation()`) or FluentValidation; DTOs, never EF entities on the wire
- Version and document: OpenAPI is generated with `Microsoft.AspNetCore.OpenApi` (not hand-written or Swashbuckle), version with `Asp.Versioning`
- Add `CancellationToken` parameters and pass them down; add rate limiting and authorization policies on anything non-public
- In Minimal APIs use `.RequireAuthorization(...)` plus a restrictive `FallbackPolicy`; `[Authorize]` is for controllers/Razor pages
- Add health checks (`/healthz` liveness, `/readyz` readiness) for anything deployed

## EF Core

- `AsNoTracking()` for read paths; tracking only when you mutate
- Project with `Select` into DTOs instead of loading graphs and mapping in memory
- Watch N+1: `Include` deliberately, or project; check generated SQL in logs. Use `AsSplitQuery()` when including multiple collections
- One `SaveChangesAsync(cancellationToken)` / transaction per use case; don't save per entity in a loop
- Add optimistic concurrency tokens (`rowversion`/version property) on entities mutated concurrently and handle `DbUpdateConcurrencyException`
- `ExecuteUpdateAsync`/`ExecuteDeleteAsync` for bulk changes — they bypass the change tracker, don't update tracked entities, and don't enforce concurrency tokens
- Use `IDbContextFactory<T>` in Blazor Server and background services; `DbContext` is Scoped and short-lived, never shared across threads
- Migrations are code: review them, never edit applied ones, name them meaningfully; never use `EnsureCreated()` in production, use migrations

## Performance

- Cache with intent (`IMemoryCache`/`HybridCache`/output caching) and a stated invalidation story
- `StringBuilder` or `string.Join`/`string.Create` for loop concatenation; interpolation elsewhere
- Generics over `object` to avoid boxing; `Span<T>`/`Memory<T>`/`ArrayPool<T>` only when profiling says so
- Pool and reuse `HttpClient` via `IHttpClientFactory`, never `new HttpClient()` per call
- Use `Guid.CreateVersion7()` for DB-friendly, time-ordered IDs; use a source-generated `JsonSerializerContext` when trimming or NativeAOT
- Measure before optimizing — BenchmarkDotNet, not intuition

## Resource Management

- `IDisposable`/`IAsyncDisposable` for owned resources; `await using` for async disposal
- Prefer `using` declarations (`using var stream = ...;`) for scoped lifetimes
- Unsubscribe events and dispose timers and `IJSObjectReference`s in Blazor components

## Logging and Observability

- Structured logging with message templates and named placeholders
- Source-generated `[LoggerMessage]` for hot or frequently repeated logs
- No secrets, tokens, passwords, or PII in logs — ever
- Add OpenTelemetry traces/metrics at integration boundaries, not everywhere

## Testing

- Unit tests must be fast, isolated, repeatable, self-checking, and timely; keep them in a project separate from integration tests and free of infrastructure dependencies (filesystem, database, HTTP)
- Test names follow `Method_Scenario_ExpectedBehavior` (`Add_EmptyString_ReturnsZero`) — the name documents the behavior and the failing scenario; if the project already has a test naming convention, match it instead
- Arrange-Act-Assert with the three sections separated; one Act per test and assert one behavior (parameterize instead of multiple Acts)
- Use the simplest input that proves the behavior; replace magic strings/numbers with named constants
- No logic in tests (no `if`/`for`/`foreach`, no manual concatenation); use `[Theory]` + `[InlineData]` for cases
- Prefer per-test setup or helper factory methods over shared `Setup`/`Teardown`; constructor only for state every test needs; `IAsyncLifetime` for async setup
- Test through public methods, not private ones; inject a seam (`TimeProvider` + `FakeTimeProvider`) instead of calling static clock APIs
- Test doubles: a stub supplies data, a mock is asserted on (decides pass/fail), a fake is a working alternative — name them accordingly; mock only external boundaries (time, storage, HTTP)
- xUnit v3 (or NUnit); prefer `WebApplicationFactory` for API integration tests and a real or containerized database (e.g. Testcontainers) over mocked `DbContext`
- Cover behavior and edge cases; high coverage is not a quality goal
- Avoid FluentAssertions v8+ unless the project already has a commercial license — use xUnit asserts or Shouldly

## Security

- Validate and bound all input (length, range, format); never trust client IDs for authorization decisions
- Use `RandomNumberGenerator` (never `Random`) for tokens, keys, and identifiers
- Parameterized queries / EF only — no string-built SQL
- Enforce authorization server-side with policies and a fallback policy; `[Authorize]`/`AuthorizeView` are not a UI concern
- HTTPS everywhere, HSTS, secure cookie flags (`HttpOnly`, `Secure`, `SameSite`), anti-forgery on state-changing forms and cookie-auth Minimal APIs (`UseAntiforgery()`)
- JWT validation must check issuer, audience, lifetime, and signing key; reject weak/insecure algorithms
- CORS: explicit origins; never `AllowAnyOrigin()` together with credentials
- Hash passwords with ASP.NET Core Identity or a modern KDF; never roll your own crypto
- Keep dependencies patched; enable `dotnet list package --vulnerable` in CI

## Blazor

- Pick render modes deliberately: static SSR for content, Interactive Server for stateful UI (default choice), WASM for offline/client compute; Auto only when both are genuinely needed, since it runs on both runtimes and adds complexity
- Prerendering invokes lifecycle methods twice; guard against double initialization or use `PersistentComponentState` / disable prerender where that breaks
- Keep components small and presentational; put state in services or a store, not in deep parameter chains
- Use cascading values for genuinely ambient state (theme, auth), not as a global variable
- `@key` in loops; `Virtualize` for long lists; reach for `ShouldRender` only when profiling shows a problem
- Dispose event handlers, timers, `CancellationTokenSource`, and JS module references in `Dispose`/`DisposeAsync`
- Use `IDbContextFactory<T>` for data access; never resolve a Scoped `DbContext` in a long-lived circuit
- Isolate JS interop in one module per concern; never call JS in a tight render loop
- Use `EditForm` + validation and never trust client-side validation alone — re-validate on the server

## Tooling

- Enforce style in CI, not in review comments: `.editorconfig`, `dotnet format --verify-no-changes`, Roslyn analyzers
- Treat warnings as errors in new projects (`<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`); enable `<AnalysisLevel>latest-recommended</AnalysisLevel>` and `<EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>`
- Pin the SDK with `global.json`; keep `Directory.Build.props` as the single source for shared settings
