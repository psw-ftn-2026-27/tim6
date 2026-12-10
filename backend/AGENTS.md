# Backend

Mandatory patterns for `backend/`. The root `AGENTS.md` holds the project context and
the rules that apply to both tiers; this file adds the backend-specific ones. If a
pattern you are about to write is not described here, stop and ask.

## Shape

One deployable ASP.NET Core host. One database. One schema per module. No foreign keys
across schemas. A module refers to another module's data by ID only and resolves it
through that module's public surface, never with a join.

One deliberate exception: Social keeps accepted follows in a Neo4j graph (a follow is a
directed relationship between two user nodes), because queries over the follow network
are graph traversals. Everything else, including pending follow requests, stays in
PostgreSQL. The graph belongs to Social; the platform provides only the infrastructure
(the pinned `Neo4j.Driver`, the `Neo4j` configuration section, the CI service, and
`ReseedGraph` in `Shared.Tests`). Another module that wants a graph raises it with the
platform team first.

```
backend/
  Explorer.slnx                    solution (slnx format)                    [platform]
  Directory.Build.props            net10.0, Nullable, TreatWarningsAsErrors  [platform]
  Directory.Packages.props         central package versions                  [platform]
  Host.Api/                        composition root: program, JWT validation,
                                   exception middleware, OpenAPI + Scalar    [platform]
  Host.Tests/                      ArchUnitNET architecture tests            [platform]
  Shared/
    Shared.Contracts/             inter-module contracts for Shared capabilities [platform]
                                   Jobs/ (IJobScheduler, IJobHandler,
                                   IPeriodicJobHandler, README)
                                   Email/ (IEmailApi, README)
    Shared.Domain/                 Entity, AggregateRoot, PageResult,
                                   DomainException, NotFoundException;
                                   Images/ (Image aggregate); Positions/
                                   (ExplorerPosition aggregate); Jobs/
                                   (ScheduledJob aggregate)                  [platform]
                                   Emails/ (Email aggregate)
    Shared.Application/            image capability: ImageUploading,
                                   ImageReading, port interfaces; position
                                   capability: ExplorerPositioning,
                                   Positions/ repository interfaces; job
                                   capability: JobScheduling, JobRunning,
                                   Jobs/ repository interfaces               [platform]
                                   email capability: EmailSending, Emails/
                                   repository interface
    Shared.Api/                    ClaimsPrincipal.GetUserId(); image
                                   controllers under api/shared/images;
                                   position controller under
                                   api/shared/positions                      [platform]
    Shared.Infrastructure/         AddModuleDbContext (Npgsql, schema-per-
                                   module, per-schema migrations history);
                                   image capability: Persistence/ (schema
                                   `shared`), Images/ (file storage,
                                   Magick.NET processing); position
                                   capability: Persistence/Positions/; job
                                   capability: Persistence/Jobs/, Jobs/
                                   (BackgroundService runner), public
                                   AddJobHandler<THandler>();
                                   AddShared wires both                      [platform]
                                   email capability: Persistence/Emails/,
                                   Emails/ (MailKit SMTP delivery)
    Shared.Tests/                  ExplorerApiFactory (per-assembly test DB,
                                   reseed, graph reseed, test JWTs, job execution off),
                                   WellKnownUsers                            [platform]
    Shared.Images.Tests/           Unit/ and Integration/ for the image
                                   capability                                [platform]
    Shared.Positions.Tests/        Unit/ and Integration/ for the position
                                   capability                                [platform]
    Shared.Notifications.Tests/    Unit/ and Integration/ for the notification
                                   capability                                [platform]
    Shared.Jobs.Tests/             Unit/ and Integration/ for the job
                                   capability                                [platform]
    Shared.Emails.Tests/           Unit/ and Integration/ for the email
                                   capability                                [platform]
  Modules/
    Identity/
      Identity/                    implementation project, platform-owned, see below [platform]
      Identity.Contracts/          inter-module user lookup contract         [platform]
      Identity.Tests/                                                        [platform]
    <Name>/
      <Name>.Api/                  API controllers, speaking Application DTOs
      <Name>.Application/          services, DTOs, mapper profile (AutoMapper), port interfaces
      <Name>.Contracts/            inter-module interface, where modules interact through RPC
      <Name>.Domain/               entities, value objects, domain services, invariants
      <Name>.Infrastructure/       Persistence/ (DbContext, EF config, repositories,
                                   migrations, module initializer), DI. Future non-persistence
                                   adapters (e.g. an external API client) get sibling folders
      <Name>.Tests/                Unit/ and Integration/ folders
```

Shared also holds two platform-owned capabilities with a module's layering: image upload
and the explorer position (one current position per explorer, set and read by the explorer
under `api/shared/positions`). `Shared.Application` is their application layer. Both live
on one `SharedDbContext` on the `shared` schema, with migrations in
`Shared.Infrastructure/Persistence/Migrations/` (`--context SharedDbContext`); image files
are stored in the directory set by `ImageStorage:Directory`. `Host.Api` wires Shared like a
module, with `AddShared` and `AddSharedControllers`. `AddShared` registers what the
capabilities share (the `SharedDbContext`, its initializer and `IUnitOfWork`) and then calls
one internal registration class per capability, `SharedImagesExtensions` and
`SharedPositionsExtensions`; a new capability adds its own class and one call.

The scheduled-job capability registers through `SharedJobsExtensions`. A module schedules,
moves, and cancels a job through `IJobScheduler`, and implements `IJobHandler` (or
`IPeriodicJobHandler`) in its `Application`; it registers the handler with
`services.AddJobHandler<THandler>()` from `Shared.Infrastructure`, called in its own
`AddXxxModule`, so the line naming `IJobHandler` stays in Shared. Jobs are rows on the
`shared` schema, run by a `BackgroundService` one at a time; `Jobs:ExecutionEnabled`
(default `true`) and `Jobs:PollingIntervalSeconds` (default `5`) configure it. The how-to
for module teams is `Shared.Contracts/Jobs/README.md`.
Administrators read jobs by state and retry a failed one-time job under `api/shared/jobs`.
A retry only returns the job to `Scheduled`, so the runner stays the only executor of jobs.

The email capability registers through `SharedEmailsExtensions`. A module sends an email with
`IEmailApi.SendAsync` from `Shared.Contracts/Email`: the recipient's user ID, a template whose
fields are written as `{{field}}`, the field values, and an optional client link path for the
reserved `link` field. Shared stores the email on the `shared` schema and schedules the job
`shared.send-email` for now, so the command does not wait for the mail server. The job's
handler belongs to Shared: it finds the address through `IRecipientAddressLookup` (declared in
`Shared.Application`, implemented in the `Identity` project), fills the template, and hands the
email to the SMTP server through `IEmailDelivery` (MailKit). `Email:SmtpHost`, `Email:SmtpPort`,
`Email:SenderAddress`, and `Email:ClientBaseUrl` configure it; locally and in CI the SMTP server
is Mailpit (SMTP on `1025`, web UI and HTTP API on `8025`). A notification is not also sent by
email: a module that wants both channels calls both. The how-to for module teams is
`Shared.Contracts/Email/README.md`.

Tests live inside the module folder they test, so a team's ownership is one folder. There
is no separate tests tree; the arch tests sit in `Host.Tests` beside the host.

Five source projects per module. That is deliberate: `<Name>.Api` referencing only
`<Name>.Application` means an endpoint physically cannot name the `DbContext`, so the
usual novice shortcut of querying the database straight from an endpoint does not compile.
The compiler enforces the layering instead of a reviewer having to spot it.

## Reference rules

- `Domain` references `Shared.Domain` and nothing else. No EF Core, no ASP.NET.
- `Application` references `Domain`, its own `Contracts`, and `Shared.Contracts`. Never
  `Infrastructure`, never ASP.NET.
- `Contracts` references nothing. Primitives, IDs, and contract types built from them.
- `Api` references `Application` and `Shared.Api`, plus
  `<FrameworkReference Include="Microsoft.AspNetCore.App" />`.
- `Infrastructure` references `Application`, `Domain`, and `Shared.Infrastructure`.
- A module may reference another module's `Contracts` project and nothing else from it.
- Only a module's `Application` project may reference `Shared.Contracts`; no module may
  reference another `Shared` project except `Shared.Domain` where the layer rules allow it.
- No module references the `Identity` implementation project. Other modules carry a
  `UserId` as a plain ID and may reference `Identity.Contracts` when they need the
  user's basic identity data.
- `Host.Api` references every module's `Infrastructure` (for DI) and `Api` (for controller
  discovery), plus the `Identity` project, `Shared.Infrastructure`, and `Shared.Api`.
- The Shared capabilities follow the same rules: `Shared.Contracts` references nothing,
  `Shared.Application` references `Shared.Contracts` and `Shared.Domain`, `Shared.Api`
  references `Shared.Application`, and `Shared.Infrastructure` references
  `Shared.Application` and `Shared.Domain`.
- No module depends on `Shared.Application`, `Shared.Domain.Images`, or
  `Shared.Domain.Positions`. A module stores an image only as its reference string,
  `/api/shared/images/{fileName}`, and receives a position from its own page, which reads
  it from `api/shared/positions`.

Verified by ArchUnitNET in `Host.Tests` and run in CI. If you add a project reference,
expect the arch tests to have an opinion about it.

## Project SDKs and build

Only `Host.Api` uses `Microsoft.NET.Sdk.Web`. Every other project, including `<Name>.Api`,
is a plain `Microsoft.NET.Sdk` class library. `<Name>.Api` gets the ASP.NET types through a
`FrameworkReference`, not a NuGet package, so there is no version to drift.

Central package management: `Directory.Packages.props` pins every version; project files
carry versionless `PackageReference` lines. `Directory.Build.props` turns on nullable
reference types and treats warnings as errors, solution-wide. Both files are
platform-owned.

AutoMapper is pinned to 16.3.0 and runs without a license key; this is a settled
platform decision. Do not change the version or add a license key.

## Identity

Identity is a deliberate exception to the module structure: one platform-owned
implementation project plus the minimal `Identity.Contracts` project that other modules
may reference. Students never modify or reference the implementation project. It holds
ASP.NET Core Identity on the `identity` schema, register/login endpoints issuing JWTs,
the `IIdentityApi` implementation for basic user lookup, and role seeding at startup
(`administrator`, `explorer`); the details live in the project itself.

What matters outside it: token validation is configured in `Host.Api`; role checks are
`[Authorize(Roles = ...)]` attributes on controllers or actions. Controllers read the
caller's ID with `User.GetUserId()` from `Shared.Api` and pass it to application
services as an explicit `Guid userId` parameter. There is no ambient current-user
abstraction. When a module needs the email associated with a stored `UserId`, its server
code calls `IIdentityApi` from `Identity.Contracts`; the contract is not exposed to the
frontend.

Migrations are added with `dotnet ef` (tool manifest in `.config/`), e.g.
`dotnet ef migrations add X --project Modules/Identity/Identity --startup-project Host.Api --context IdentityModuleDbContext`.
`--context` is required because `Host.Api` registers every module's `DbContext`.

## Application layer patterns

**No MediatR. No CQRS in the read-model sense.** What we keep is command/query separation
as a structuring discipline: a method either changes state and returns little, or returns
data and changes nothing. Never both.

The application layer is organized by use case, not as a mirror of the domain. Below the
application layer the code is shaped by data: aggregates own the domain, the persistence,
and the test seeds. From the application layer outward it is shaped by use cases:
application classes, controllers, and integration tests.

Related use cases form a group with its own folder and use-case-named classes:

- `<UseCaseGroup>Service` for commands. Public sealed class, no interface. Constructor
  injects `I<Aggregate>Repository` and `IUnitOfWork`. A command method loads the
  aggregate, calls a method on it, and saves once.
- `<UseCaseGroup>Queries` for reads. Public sealed class, no interface. Constructor
  injects `I<Aggregate>ReadRepository`, plus `I<Aggregate>Repository` when a read needs a
  domain-computed value, plus other modules' contracts when it composes data across
  modules. Returns DTOs, never mutates, never saves (an architecture test forbids a
  `*Queries` class from depending on `IUnitOfWork`).

Exploration, for example, has `TourAuthoring` and `TourBrowsing`. Group names often
start with the aggregate name because use cases cluster around aggregates, but a group
spanning aggregates is named after the use case alone. Controllers only ever inject
these service and queries classes; command/query separation lives one level down, in
the two repository interfaces.

**DTO placement.** A DTO is born in the use-case folder that accepts or returns it and
moves to the aggregate-named folder (`Application/Tours/`, which also holds the two
repository interfaces) only when a second group needs it — the same promotion rule as
for `Shared`, one level down.

Business rules live in the domain, not in the service. A service method that contains an
`if` about business state is a smell; move it into the aggregate.

**Interfaces.** An interface earns its place when it points a dependency arrow backwards,
or when the caller lives in a different module. Otherwise write a sealed class. Do not
create `IOrderService` next to `OrderService`; `Api` already depends on `Application`, so
there is nothing to invert and the interface hides nothing.

Interfaces that do belong, all declared in `Application` and implemented in
`Infrastructure`:

- `I<Aggregate>Repository` for the write side, returning aggregates
- `I<Aggregate>ReadRepository` for the read side, returning DTOs
- `IUnitOfWork`

Plus `I<Name>Api` in `Contracts`, implemented in `Application`.

**Repositories.** One per aggregate root, concrete and named. No `IRepository<T>`, no
`Find(Expression<Func<T, bool>>)`, no `IQueryable` crossing out of `Infrastructure`. Methods
are named after what the module actually needs and return aggregates.

**Unit of work.** `IUnitOfWork` has a single `SaveChangesAsync` method. The module's
`DbContext` implements it, which requires no code because the method is already there.
Commands call it exactly once, at the end. This is the transaction boundary.

**Unit of work with the graph (Social only).** The graph repository keeps the same shape
as any write repository: synchronous `Add` and `Remove` that only record the change. A
`SaveChangesInterceptor` registered on the module's `DbContext` applies the recorded
graph operations, in order, before EF writes to PostgreSQL; the `DbContext` stays the
`IUnitOfWork`, and services do not change. Each graph operation is idempotent (create the
relationship only if it is missing, delete it only if it exists), so a retried command is
safe. All-or-nothing holds only inside PostgreSQL: if the graph write succeeds and the
PostgreSQL write fails, the graph change is not undone. That gap is accepted and covered
by idempotent retries; do not add compensating machinery for it.

**Read side.** `I<Aggregate>ReadRepository` is implemented in `Infrastructure` by
projecting directly to DTOs. Aggregates may also expose side-effect-free
query methods that return values derived from their own state; commands use them as guards,
and a read use case may reuse them instead of duplicating the derivation in SQL.

Deciding how to answer a request, in order:

1. Does it change state? Command: the service loads the aggregate, calls a method on it,
   saves once.
2. Is it a list or view of things to display? Query: project through the read repository.
   Never load aggregates to display them.
3. Is it a derived value one aggregate can answer from its own state? Query: load the
   aggregate through `I<Aggregate>Repository` inside the queries class, call its query
   method, wrap the value in a DTO, and do not save.

The hard rule behind all three: queries never mutate and never call `SaveChangesAsync`.
Do not write a `CanX()` next to every command speculatively; the command throwing is the
check, and the query method appears only when a real read use case asks for it.

A list query whose result can grow unbounded returns `PageResult<T>` from `Shared.Domain`
and takes `page` and `pageSize`, clamped in the queries class; a naturally small list
(an author's own tours) may stay unpaged.

**Fat service guard.** If a service passes roughly seven public methods, raise it: the
use-case group has grown too broad and should split into smaller groups.

## Validation and errors

There is no validation layer at the API. Request binding does type-shape checking and
nothing more; the domain is the sole authority on what valid means. Invariants are
enforced in aggregate constructors and methods, which throw `DomainException` (or
`NotFoundException` where a referenced thing does not exist). One platform-owned
middleware in `Host.Api` maps `DomainException` to 400, `NotFoundException` to 404, and
anything else to a logged 500, all as ProblemDetails. Services and controllers contain no
try/catch and no validation code.

The one exception is `JobRunningService.RunAsync` in Shared: it catches a job handler's
exception and records it as a failed attempt, because a failing handler is an outcome to
store, not an error for a caller. The job runner's loop in `Shared.Infrastructure` likewise
logs an exception and moves on to the next job instead of stopping the host.

## Events

There are none. Modules communicate synchronously through `I<Name>Api` in `Contracts`.
No domain events, no integration events, no in-process bus. If a real cross-module
reaction need appears mid-semester, introducing a bus is a platform-team decision at that
point, not machinery installed in advance.

A contract may expose commands as well as queries. A cross-module command runs in the
callee's own transaction, so there is no atomicity across modules. This is a known and
deliberately accepted trade-off: it keeps inter-module calls on the RPC model students
already know, and the consistency gap is planned course material mid-semester, alongside
distributed transactions. Do not introduce compensating machinery for it.

Scheduled jobs are not events either. A module schedules a job through `IJobScheduler`, and
at the scheduled time Shared calls module code through `IJobHandler` from
`Shared.Contracts/Jobs`, which the module implements in its `Application` and registers with
`AddJobHandler<THandler>()`. The interface reverses the dependency arrow, so Shared knows no
module. A job runs in its own transaction: the handler saves through its module's unit of
work, and Shared records the outcome separately.

SignalR notifications to connected frontend clients are not domain or integration events.
When a feature explicitly requires live updates, its hub belongs to that feature's `Api`
project and its notification port belongs to `Application`. A hub verifies the authenticated
user's access through the module's application query before adding the connection to a
conversation group. A command sends the notification only after `SaveChangesAsync` succeeds;
reconnect recovery still uses an authorized HTTP query, because SignalR delivery is not a
durable message log. The JavaScript client supplies its JWT with `accessTokenFactory`; the
host's bearer authentication accepts the resulting `access_token` query parameter only for
paths below `/hubs`.

## Controllers

Attribute-routed API controllers in `<Name>.Api`, one per use-case group, marked
`[ApiController]` and routed under `api/<name>/...`. Controllers serving the same
aggregate share its route prefix (`TourAuthoringController` and `TourBrowsingController`
both route under `api/exploration/tours`) and must never declare the same verb and
route twice. Each `Api` project exposes one
`Add<Name>Controllers(this IMvcBuilder)` extension that registers its assembly as an
application part; `Host.Api` calls `AddControllers()` once and chains these. Controllers
inject the application service or the queries class directly. An action does exactly three
things: bind the request, call one application method, map the result to an HTTP response.

Actions return `ActionResult<T>`, never bare `IActionResult`: the OpenAPI document is
generated from the action signatures, so an untyped action documents nothing.

Controllers bind and return the module's Application DTOs directly; there is no second
set of request/response types in `Api`. The Application DTO is therefore the wire
contract, and the frontend's mirrored `api/` types change in the same commit when it
changes. An Api-local record
is the exception, introduced only when the wire shape genuinely diverges from the
application shape, and it needs a reason. DTOs never move to `Contracts`, and actions
never return domain entities (the arch tests enforce the latter).

## Visibility

`Contracts` faces other modules, `Api` faces the outside world; keep the two public
surfaces separate. A module's own DTOs never belong in `Contracts` — contract types are
separate, negotiated, and deliberately minimal. A module that receives another module's
contract type maps it into its own Application DTO; a contract type never crosses the
module's HTTP API, so the frontend only ever mirrors the module's own DTOs.

`Infrastructure` types are `internal` except the `AddXxxModule` extension method. The
`DbContext`, repositories, query implementations, and EF configurations are all internal,
with `InternalsVisibleTo` for the module's test project (declared in the `.csproj`).
Domain and Application types are public because sibling projects in the same module need
them.

## Testing

xUnit with FluentAssertions, pinned to FluentAssertions 7 (the last Apache-licensed line;
do not bump to 8 without a licensing discussion). One test project per module with
`Unit/` and `Integration/` folders. Test projects are exempt from the module reference
rules; they may reference `Host.Api`, `Shared.Tests`, and other modules' test projects.

**What gets a test.** Decided before any test is written:
- Domain rules or complex algorithms with few collaborators (aggregates, domain services,
  complex local technical experts): unit tests.
- Coordination of collaborators (application services): integration tests through HTTP,
  never unit tests with mocked repositories.
- Trivial or pass-through code (properties, DTOs, mapping, repositories, unit of work,
  controllers, thin library wrappers): no test of its own.
- A class that both coordinates and holds a rule: move the rule into the domain first.

Each rule is tested once, at the lowest level where it lives. A command's integration
tests cover the success case and one rejection per layer that can reject the request
(authentication, role, application service, domain).

**What a test asserts.** Keep a test only if a plausible code change could break it;
coverage is not a goal. Assert what the caller observes (return value, state, exception
type, status code, body, stored row), never implementation details (exception messages,
private state, call order). Test through the public entry point another layer calls;
objects an aggregate creates and owns are tested through the aggregate.

**Shape.** Names are domain sentences in snake_case, with no class, method, HTTP verb, or
status code. Arrange, Act, and Assert are separated by blank lines, without comments. Act
is one call, or one HTTP request; needing two means the aggregate lacks a method,
otherwise split the test. Repeated unit-test setup goes into a private method of the test
class; variations of primitive inputs use `[Theory]`. Tests share no mutable state.

**Scheduled jobs in tests.** `ExplorerApiFactory` turns job execution off
(`Jobs:ExecutionEnabled` is `false`) for every module's tests; scheduling still works. A test
that needs a job to run calls `JobRunningService.RunAsync` itself.

**Integration tests.** Each concern has one channel. State enters only through seeds,
restored by `Reseed` before every test. The action is the single HTTP request.
Observation goes through `Factory.CreateContext<TContext>()`, read-only, opened in a
`using` where it is needed and never reused across Act. Never prepare state through
another endpoint or by writing through a context.

A module that stores data in the graph also calls `Factory.ReseedGraph(seed)` in its test
base class, next to `Reseed`: it deletes the whole graph and runs the module's seed.
Observation goes through `Factory.GraphDriver`, read-only, like a context. Neo4j Community
has one user database, so tests and local development share the graph; running the
module's tests empties the local development graph.

**Seeds.** `Integration/Seeds/` holds one static class of named instances per aggregate
and a module class gathering them in `All`. Instances are built only through
constructors and domain methods, as linear statements without branching, helpers, or
parameters; the name states the state, and a variation is a new instance. Tests refer to
rows by instance ID. Seed instances belong to integration tests and are never mutated
outside their static constructor.

**Assertions.** Commands: assert the response, then the database. Success requires the
written consequence; a rejection that reached the application layer requires its
absence; authentication and role rejections check only the response. Counts are
relative to a count read in Arrange. Queries: HTTP only, never a literal count; derive
expectations from seed `All`, or assert shape and membership by seeded ID. Read bodies
with the base class's `JsonOptions`.

**Wiring.** One `BaseIntegrationTest.cs` per test project: factory subclass, the
`Integration` collection fixture, and the abstract base class. Integration folders
mirror the application layer's use-case groups, with `<Group>CommandTests` and
`<Group>QueryTests` side by side. Feature-module tests authenticate with
`Factory.CreateClientFor(userId, role)` and `WellKnownUsers`; only `Identity.Tests`
uses the real register and login endpoints.

**Test doubles.** Only for an out-of-process dependency whose effects other systems see
and that has no test instance. Never for the database or the module's own classes.

Architecture tests in `Host.Tests` use ArchUnitNET and encode the reference rules above.
The module list in `BaseArchitectureTests` is the only place they change when a module
is added.

## Conventions

- Each module wires itself through exactly two extensions, both called by `Host.Api` and
  nothing else: `AddXxxModule(IServiceCollection, IConfiguration)` in `Infrastructure`
  (which registers the module's `DbContext` on its own schema via `AddModuleDbContext`)
  and `Add<Name>Controllers(IMvcBuilder)` in `Api`.
- EF mapping configuration is one static class per aggregate, `<Aggregate>Configuration`,
  exposing a `Configure<Aggregates>(this ModelBuilder)` extension and holding one private
  method per mapped type. `OnModelCreating` calls one extension per aggregate; inner
  entities never get a configuration class of their own.
- Aggregates generate their ID in the constructor (`base(Guid.NewGuid())`), never via EF
  value generation; seed data and tests depend on IDs existing before save.
- Connection strings, JWT signing keys and the Neo4j password are never stored in
  `appsettings` files. Local values come from environment variables
  (`ConnectionStrings__Database`, `Jwt__Key`, `Neo4j__Password`), including when Docker
  Compose reads them from the gitignored root `.env` file. The Neo4j address and user for
  native development (`bolt://localhost:7687`, `neo4j`) are not secrets and live in
  `appsettings.Development.json`.
- The OpenAPI document is at `/openapi/v1.json`; Scalar's browsable UI is at `/scalar`
  in development.
- No C# primary constructors. Dependencies are assigned to `readonly` fields in an
  explicitly written constructor, because constructor injection in that form is the
  prior knowledge students arrive with.
- No `CancellationToken` parameters in our own code, and tokens are not forwarded to
  framework calls. They appear only where a framework interface forces them into a
  signature (e.g. `IHostedService`), where they are accepted and ignored.

## Migrations

Each module's migrations live in `<Name>.Infrastructure/Persistence/Migrations/` and are
applied by the module initializer at startup; there is no `database update` step. A
migration and the model snapshot are only ever added and removed through `dotnet ef`
(`--context <Name>DbContext`), never written, edited, or merged by hand. The steps are
in `docs/protocols/migracije-lokalni-rad.md`.

Several branches may change the same module's model at once. Before merging the target
branch into a branch that carries a migration, check whether the target branch received a
migration of the same module in the meantime. If it did, or if a merge reports a conflict
on the snapshot, do not resolve it: follow `docs/protocols/migracije-resavanje-konflikata.md`,
which removes the branch's migration, merges, and regenerates it on top. A snapshot that
merges without a conflict is not evidence that the migrations are compatible. CI rejects a
pull request whose migration was generated without a migration of the same module that is
already on the target branch.

## Still open, ask before choosing

- **Mocking library.** Chosen when the first dependency that warrants a test double
  (see Testing) appears.
