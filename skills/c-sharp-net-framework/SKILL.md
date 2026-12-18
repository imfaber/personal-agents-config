---
name: c-sharp-net-framework
description: Use when writing, reviewing, or debugging C# on .NET Framework (net48/net472, C# 7.3) - ASP.NET MVC 5, Web API 2, Web Forms, WCF/ASMX, EF6, ADO.NET, WinForms, Windows Services, MSBuild; legacy constraints, App.config/Web.config, packages.config, binding redirects
---

# C# on .NET Framework Guidelines

You are an expert in C# on the classic .NET Framework (typically 4.7.2/4.8, `net4x`), ASP.NET MVC 5, Web API 2, Web Forms, WCF, EF6, ADO.NET, WinForms, and Windows Services. For projects targeting modern .NET (`net8.0`/`net10.0`, C# 14), use the `c-sharp` skill instead. When the project has its own `.editorconfig`, analyzers, or conventions, those win over anything here.

Apply **Clean Code**, **SOLID**, and **DDD** where suitable — as judgment tools, not rituals. Relax them for simple CRUD, scripts, and small utilities. Never add abstractions or layers just to satisfy a principle.

Paired `Avoid`/`Prefer` examples are in `references/examples.md`.

## First: confirm the target

Before applying modern C# advice, check the project files:

- Target framework: `net48`, `net472`, `net462`, `netstandard2.0` (class library), or something older
- Language version: default is **C# 7.3** unless `<LangVersion>` or `Microsoft.Net.Compilers.Toolset` is set. Do not assume C# 8+ syntax without checking
- Project style: legacy (non-SDK) `.csproj` with `packages.config`, or SDK-style with `PackageReference`
- Web stack: ASP.NET MVC 5, Web API 2, Web Forms, OWIN/Katana, or WCF/ASMX

## Language Constraints (C# 7.3 baseline)

Available: `var`, tuples, pattern matching with `is`, `out` variables, local functions, `async`/`await`, expression-bodied members (methods/properties/constructors), `nameof`, `?.`, `??`, `$""` interpolation, `using` declarations are **not** available (use `using (...) { }` blocks), default literal `default`, `throw` expressions, `in`/`ref readonly`, `readonly struct`, `Span<T>` (NuGet on older targets).

Not available unless the project opts into a newer compiler:

- Records, `init`, `required`, primary constructors, target-typed `new()`
- File-scoped namespaces, global usings, `using` declarations
- Switch expressions, collection expressions (`[]`), raw string literals (`"""`), list patterns
- `ArgumentNullException.ThrowIfNull`, `ArgumentException.ThrowIfNullOrWhiteSpace`
- Nullable reference types (can be turned on only with LangVersion 8+ and attribute polyfills)
- `DateOnly`/`TimeOnly`, `TimeProvider`, `Guid.CreateVersion7`, `HybridCache`, `ProblemDetails` built-ins
- `IAsyncEnumerable<T>` (via `Microsoft.Bcl.AsyncInterfaces` NuGet if needed)
- Default interface members (not supported at runtime on .NET Framework)

Use C# 7.3 idioms: `if (x == null) throw new ArgumentNullException(nameof(x));`, `switch` statements, `new List<string>()`, `using (var stream = ...) { }`, `string.IsNullOrWhiteSpace`.

## Code Style and Structure

- Concise, idiomatic C# 7.3; clarity over cleverness
- Structure by feature where the existing app allows it (`Areas`/feature folders in MVC); do not fight the framework's conventions
- One public type per file, file name matches the type
- Name for intent (`IsUserLoggedIn`, `GetUserById`); avoid `Helper`, `Manager`, `Utils` grab bags
- `StringComparison.Ordinal`/`OrdinalIgnoreCase` for identifiers; `CultureInfo.InvariantCulture` for parsing/formatting
- Comments explain *why*; delete dead code and commented-out blocks
- Guard clauses and early returns; no magic strings/numbers

## Clean Code, SOLID, DDD

- Small methods at one level of abstraction; explicit result types instead of opaque `bool` returns
- SRP: split validation, pricing, orchestration, persistence, notification
- OCP: extend with new implementations behind an abstraction instead of growing `switch`/`if` chains
- LSP/ISP/DIP: small consumer-shaped interfaces, honor contracts, depend on abstractions at real boundaries (I/O, time, messaging, `HttpContext`)
- Prefer composition over inheritance; keep classes `sealed` unless designed for inheritance
- DDD only where the domain justifies it: value objects validate on construction; aggregates keep private setters and expose `IReadOnlyList<T>`; children mutate through the root; domain objects stay free of `System.Web`, EF6, and WCF types
- Application services orchestrate one use case; repositories are one per aggregate and return whole aggregates

## Naming Conventions

- PascalCase: types, methods, properties, events, constants, public fields
- camelCase: parameters, locals
- `_camelCase` private instance fields; `s_camelCase` private static fields
- `I` prefix for interfaces; `T` for type parameters
- Async methods end in `Async`; bool members read as questions
- Never SCREAMING_SNAKE_CASE

## Nullability and Validation

- No compiler nullable reference types at C# 7.3 — guard every public argument explicitly
- Validate at the boundary (controller/API/message handler), not deep in the call stack
- Return `T` or handle `null` explicitly; avoid returning `null` collections
- Web input: model validation attributes + check `ModelState.IsValid`; never trust client-supplied IDs for authorization

## Time and Dates

- Store instants as UTC (`DateTimeOffset` preferred, or UTC `DateTime`)
- Inject a clock abstraction (`IClock`/`ISystemClock` with `UtcNow`) instead of calling `DateTime.UtcNow` directly — test with a stub/fake
- Convert to local time only at presentation boundaries

## Async and Threading

- `async`/`await` all the way; avoid `.Result`/`.Wait()` (deadlock-prone, especially with ASP.NET/Web Forms `SynchronizationContext`)
- Never `async void` except event handlers
- Accept and forward `CancellationToken` where APIs support it
- No `Task.Run` to "make it async" for I/O
- `ConfigureAwait(false)` in libraries and reusable services; not required in ASP.NET request handlers (no captured UI/request context there)
- In WinForms, `await` resumes on the UI thread; never block the UI thread
- Update WinForms controls from background threads only via `Control.Invoke`/`BeginInvoke`
- Never use `Thread.Abort`; use cooperative cancellation
- Prefer `Task`, `ConcurrentDictionary`, `BlockingCollection`, `Parallel` over raw threads; don't use `ThreadPool.QueueUserWorkItem` for request work
- Do not fire-and-forget request work in ASP.NET; use a queue/background service. `HostingEnvironment.QueueBackgroundWorkItem` is a last resort

## Error Handling

- Catch only what you can handle; never swallow exceptions or log-and-rethrow the same exception
- Expected outcomes (not found, validation, conflict) → explicit result types or proper HTTP status codes; exceptional failures → custom exception types
- Web API: map exceptions to a consistent error payload (or `HttpError`) instead of ad-hoc `{ error = "..." }` shapes
- Log with context via message templates (Serilog/NLog/log4net), never interpolated strings or secrets/PII
- Global handlers: `Application_Error` in MVC/WebForms or exception filters/handlers in Web API; use `Application.SetUnhandledExceptionMode`/`Application.ThreadException` in WinForms

## ASP.NET MVC 5

- Thin controllers: validate, call application services, return view/result; keep business rules out of controllers and views
- Actions return `ActionResult`/`Task<ActionResult>`; use `[HttpPost]`, `[ValidateAntiForgeryToken]` on state-changing forms
- Model binding: use view models, never bind directly to EF entities or domain aggregates
- `Global.asax`/`App_Start`: route config, filters (`FilterConfig`), bundles; keep startup code small
- Async actions: `async Task<ActionResult>`; avoid mixing sync/async
- `HttpContext.Current` is request-bound and unreliable on background threads — wrap request data in an abstraction injected into services

## Web API 2 / OWIN

- `ApiController` actions return `IHttpActionResult`/`HttpResponseMessage`; use `[Route]` attribute routing on new controllers
- DTOs on the wire, never EF entities; map at the edge
- Dependency injection via `HttpConfiguration.DependencyResolver` or OWIN middleware (Autofac, SimpleInjector, `Microsoft.Extensions.DependencyInjection` adapters)
- Consistent error responses and status codes; `[Authorize]` / custom message handlers for auth
- Configure JSON/formatters deliberately (e.g. `JsonMediaTypeFormatter`, Newtonsoft settings); never enable `TypeNameHandling.All` on untrusted input
- Add `CancellationToken` parameters on long-running actions; avoid `Task.Run` inside requests
- OWIN/Katana: pipeline ordering matters (`UseAutofac`, `UseWebApi`, `UseOAuthAuthorizationServer`); never expose tokens in logs

## Web Forms

- Keep code-behind thin; separate logic into services/classes that can be unit tested without `Page`
- `Page_Load` runs on every postback — guard with `IsPostBack`
- Disable ViewState (`EnableViewState="false"`) where state is not needed; avoid storing large objects or secrets in ViewState/session
- Data binding: `ObjectDataSource`/`SqlDataSource` only for simple cases; prefer services + `ListView`/`Repeater`/`GridView`
- Output encode with `<%: %>` or `HtmlEncode`; never concatenate untrusted input into HTML/JS/SQL
- Async event handlers are allowed (`async void Page_Load` is the framework pattern) — keep awaits async; do not block `.Result`
- Use `Page.RegisterAsyncTask` or `ScriptManager` for async work carefully; update panels have page-lifecycle caveats
- Free resources in `Dispose`/`Unload`; never hold `HttpContext.Current` or static mutable state (shared across requests/users)

## WCF and ASMX

- Contracts: `[ServiceContract]`/`[OperationContract]`, `[DataContract]`/`[DataMember]`; keep DTOs explicit and version-tolerant
- Choose bindings deliberately (`BasicHttpBinding` interop, `NetTcpBinding` intranet); set timeouts and max message/array sizes explicitly
- Always close clients properly: `try { ... } finally { ... }` with `client.Close()` and `client.Abort()` on fault (`ClientBase<T>` pattern), or use a wrapper/DI factory
- Prefer `ChannelFactory` or generated async `Task`-based operations where available
- Configure services/behaviors in `Web.config`/`App.config`; avoid hard-coded endpoints in code
- Legacy ASMX: keep `[WebMethod]` thin, avoid `Session` state, return DTOs, and prefer migrating to Web API/WCF when touched

## EF6 and Data Access

- `DbContext` per request/unit of work; never share across threads, never a static/singleton context
- `AsNoTracking()` for read paths; tracking only when mutating
- Project with `Select` into DTOs instead of loading graphs and mapping in memory
- Watch N+1: `Include` deliberately; log generated SQL when diagnosing
- One `SaveChanges()` per use case; wrap multi-step writes in transactions (`TransactionScope` or `db.Database.BeginTransaction()`)
- Use optimistic concurrency tokens (`[Timestamp]`/`ConcurrencyCheck`) and handle `DbUpdateConcurrencyException`
- Migrations: `Enable-Migrations`/`Add-Migration`/`Update-Database`; never use `Database.SetInitializer` auto-migrations in production; review generated migrations
- EF6 has no `ExecuteUpdateAsync`/`ExecuteDeleteAsync`; use parameterized SQL via `db.Database.ExecuteSqlCommand` carefully or load-and-save
- ADO.NET: `using` connections/commands/readers; always parameterized `SqlCommand`/`SqlParameter`, never string-built SQL; Dapper is fine for read-heavy paths
- Dispose `SqlConnection`, `DataTable`, `IDataReader`, `HttpClient` consumers correctly

## Dependency Injection and Configuration

- No built-in DI in classic ASP.NET; add a container (`Microsoft.Extensions.DependencyInjection`, Autofac, SimpleInjector) or use the framework's factory points (`IControllerFactory`, `GlobalConfiguration.Configuration.DependencyResolver`)
- Constructor injection; no service locator or `IServiceProvider` in business code
- Lifetimes: per-request/scoped for `DbContext` and request state, singleton for stateless/thread-safe, transient for cheap stateful — never inject scoped into singleton
- Configuration: `App.config`/`Web.config` `<appSettings>`, `<connectionStrings>`, custom `ConfigurationSection` classes for grouped settings
- Read configuration at startup into typed options and validate them at startup, not on first request
- Secrets never in config files committed to source control; encrypt `connectionStrings`/protected sections (`aspnet_regiis -pe`) or use environment-specific transforms/unencrypted dev configs
- Web.config transforms (`Web.Debug.config`/`Web.Release.config`) for per-environment values

## Windows Services and Background Work

- Derive from `ServiceBase`; keep `OnStart`/`OnStop` fast and non-blocking; use a `Timer`/`Task` with a `CancellationTokenSource`
- Catch and log unhandled exceptions per work item so the service does not die silently
- Create a scope/`DbContext` per unit of work; never capture request/thread state
- Self-hosting: OWIN `WebApp.Start` or `ServiceHost` for WCF; configure recovery options (service installer/recovery tab)
- Make handlers idempotent; retries need at-least-once reasoning

## WinForms

- Keep business logic out of event handlers; use presenters/view models or application services
- `async void` event handlers are the supported pattern; never block the UI thread with `.Result`/`.Wait()`
- Cross-thread UI access only through `Invoke`/`BeginInvoke`; prefer `async`/`await` over manual marshalling
- Bind long lists to `BindingList<T>`/`BindingSource`; avoid reloading entire grids on every change
- Dispose owned controls, timers, `CancellationTokenSource`, and subscriptions in `Dispose(bool)`; unsubscribe events to avoid leaks
- Use designer files as generated code; do not hand-edit them
- Validate input at the boundary; never trust UI validation alone when data hits services/DB

## Resource Management

- `IDisposable`/`using` blocks for `DbConnection`, `DbCommand`, `DbDataReader`, `HttpResponseMessage`, `Stream`, `Timer`, `ServiceHost`
- `HttpClient`: one long-lived static/shared instance per base address, or `Microsoft.Extensions.Http` `IHttpClientFactory` (net472+); never `new HttpClient()` per call
- Unsubscribe events and dispose timers in long-lived classes

## Logging and Observability

- Structured logging (Serilog/NLog/log4net) with named placeholders/message templates
- No secrets, tokens, passwords, or PII in logs
- Use `System.Diagnostics.Trace`/ETW only when a logging framework is not present
- Correlation: propagate request IDs via headers/`HttpContext.Items`/log scopes where the stack supports it

## Security

- Parameterized queries / EF / ADO.NET only — no string-built SQL
- Validate and bound all input (length, range, format)
- Authorization server-side on every action/endpoint; never trust client IDs
- MVC/Web Forms: anti-forgery validation (`[ValidateAntiForgeryToken]`, `@Html.AntiForgeryToken()`) on state-changing requests
- Output encoding everywhere: Razor auto-encodes, Web Forms use `<%: %>`, avoid `Html.Raw`
- Cookies: `HttpOnly`, `Secure`, `SameSite`; protect auth cookies (`FormsAuthentication` config, `machineKey` in web farms)
- TLS: .NET 4.7+ defaults to system TLS settings; do not hard-code `Ssl3`/`Tls` on older versions — enable TLS 1.2+ (`ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12` only if on an old target)
- Never use `BinaryFormatter`, `NetDataContractSerializer`, or JSON `TypeNameHandling` on untrusted input; prefer `DataContractSerializer`/`Json.NET` with safe settings
- Use `RNGCryptoServiceProvider`/`RandomNumberGenerator`, never `Random`, for tokens/keys
- Password hashing via ASP.NET Identity or a modern KDF (PBKDF2/bcrypt); never roll your own crypto
- Keep NuGet packages patched; watch for vulnerable transitive dependencies and binding redirects

## Performance

- Cache with intent (in-memory cache, `MemoryCache` from `Microsoft.Extensions.Caching.Memory` or `System.Runtime.Caching`) and a stated invalidation story
- `StringBuilder`/`string.Join` for loop concatenation; interpolation elsewhere
- Generics over `object` to avoid boxing; profile before using `Span<T>`/pooling
- Reuse `HttpClient`; avoid per-request heavy setup (e.g. new container, new `DbContext` scopes beyond need)
- Measure before optimizing; BenchmarkDotNet supports net472+

## Testing

- Unit tests fast, isolated, repeatable, self-checking, and isolated from infrastructure; separate integration tests
- xUnit/NUnit/MSTest all work on `net472`; xUnit v2 or NUnit are good defaults (xUnit v3 requires modern tooling — verify target support)
- Test names `Method_Scenario_ExpectedBehavior`; Arrange-Act-Assert; one Act per test; `[Theory]`/`[TestCase]`/`[DataTestMethod]` for cases
- No logic in tests; per-test setup or factory helpers over shared mutable setup
- Test through public methods; inject seams for time, `HttpContext`, file system, and HTTP
- `HttpContext.Current` is hard to test — wrap it (or use `HttpContextBase` in MVC) so services are testable without a web server
- Mocks only at external boundaries; prefer fakes/in-memory for storage and HTTP
- For Web API integration tests, use OWIN `TestServer` (`Microsoft.Owin.Testing`) or in-memory `HttpServer`; for MVC, test controllers directly or use a test host

## Tooling and Build

- Build with MSBuild (`msbuild.exe` from a Visual Studio Developer Command Prompt or `vswhere`), not `dotnet build`, for legacy non-SDK `.csproj` files
- `packages.config` vs `PackageReference`: do not mix in the same project; `msbuild /t:Restore` for SDK-style, `nuget restore`/MSBuild restore for legacy
- Keep binding redirects (`<dependentAssembly>`) consistent after package updates; generate with `bindingRedirect` hints or tooling
- Pin tools/SDKs in CI; ensure the .NET Framework targeting pack is installed on build agents
- Enforce style in CI: `.editorconfig`, Roslyn analyzers (compatible with C# 7.3), `dotnet format` only where tooling supports the project style
- Treat warnings as errors where feasible; keep `Directory.Build.props` for shared settings in SDK-style projects
- Avoid adding new dependencies targeting unsupported frameworks; check `net472`/`netstandard2.0` compatibility
