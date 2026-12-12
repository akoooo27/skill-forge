# .NET stack guide

How the method maps onto xUnit v3, Shouldly, NSubstitute, Testcontainers, WebApplicationFactory and coverlet. Book citations are chapter §section, page. Everything about tools is **beyond the book**.

**Read the stack from the project; do not trust this file for versions or names.** The facts below were verified in December 2026 on .NET SDK 11.0.101 with xunit.v3 4.0.4, Shouldly 4.3.0, NSubstitute 6.2.0, Testcontainers.MsSql 4.17.0, Microsoft.AspNetCore.Mvc.Testing 11.0.1, EF Core 11.0.1 and coverlet.MTP 10.1.1. Tools change: when a command or API here does not behave as described, believe the tool and its `--help`.

## Contents

1. [Read the stack first](#1-read-the-stack-first)
2. [Creating a test project](#2-creating-a-test-project)
3. [Running tests](#3-running-tests)
4. [Analyzer interactions](#4-analyzer-interactions)
5. [xUnit v3](#5-xunit-v3)
6. [Shouldly](#6-shouldly)
7. [NSubstitute and hand-written spies](#7-nsubstitute-and-hand-written-spies)
8. [SQL Server with Testcontainers and EF Core](#8-sql-server-with-testcontainers-and-ef-core)
9. [WebApplicationFactory](#9-webapplicationfactory)
10. [Time, ids, domain events, ErrorOr](#10-time-ids-domain-events-erroror)
11. [Coverage](#11-coverage)
12. [Mutation commands](#12-mutation-commands)

## 1. Read the stack first

Do this in workflow step 4, before writing any test:

1. `Directory.Packages.props` (Central Package Management) or the `.csproj` files → which test packages and versions are declared. Use exactly those. If a package you need is declared, reference it without a version; if it is not declared, adding it is a repository-level decision (ask, or report).
2. If you are about to add or bump a package version, check the current stable one first: `curl -s https://api.nuget.org/v3-flatcontainer/<lowercase-id>/index.json` (the last entry without a `-` suffix) or `dotnet package search <id> --exact-match`. Report outdated declared versions; do not bump them yourself.
3. `Directory.Build.props`, `.editorconfig`, `global.json` → target framework, analyzer mode, warnings-as-errors, which runner `dotnet test` uses.
4. Existing test projects → naming, layout, fixtures, assertion style, how the database is provided. Follow their cosmetics.
5. `dotnet --version`, and for database tests `docker info`.

## 2. Creating a test project

Only when none fits. Keep unit and integration tests in separate projects when the integration tests need a container, so unit tests run without Docker. A minimal xUnit v3 project under Central Package Management:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <IsPackable>false</IsPackable>
    <UseMicrosoftTestingPlatformRunner>true</UseMicrosoftTestingPlatformRunner>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="xunit.v3" />
    <PackageReference Include="Shouldly" />
    <!-- integration test projects add: NSubstitute, Testcontainers.MsSql, Microsoft.AspNetCore.Mvc.Testing -->
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\..\src\<Project>\<Project>.csproj" />
  </ItemGroup>

</Project>
```

- xUnit v3 test projects are executables (`OutputType=Exe`).
- `UseMicrosoftTestingPlatformRunner` makes the executable accept Microsoft.Testing.Platform options (`--filter-class`, `--coverlet`) when run directly. It is a property of your test project, not a repository setting.
- Add the project to the solution (`dotnet sln <file>.slnx add <csproj>`), and say so in the report. If the command complains that the solution already contains a referenced project and writes nothing, add `--include-references false`.
- If the repository has no `.gitignore`, keep build output out of the working tree: pass `--artifacts-path <scratch>/artifacts` to `dotnet build`/`dotnet run`, and mention the missing `.gitignore` in the report.
- Reference only what the tests use. `Microsoft.NET.Test.Sdk` and `coverlet.collector` belong to the VSTest runner and do nothing for xunit.v3 4.x on the .NET 10+ SDK; if the project declares them, mention it in the report.

## 3. Running tests

| Situation | Command |
|---|---|
| Always works for an xunit.v3 project | `dotnet run --project tests/<Project>` |
| Only some tests (with the MTP runner property) | `dotnet run --project tests/<Project> -- --filter-class "<Namespace.Class>"` · `--filter-method "<Namespace.Class.Method>"` · `--filter-namespace "<Namespace>"` |
| Only some tests (without that property: xUnit's native switches) | `dotnet run --project tests/<Project> -- -class "<Namespace.Class>"` · `-method …` · `-namespace …` |
| `global.json` contains `{ "test": { "runner": "Microsoft.Testing.Platform" } }` | `dotnet test --solution <file>.slnx` or `dotnet test --project tests/<Project>`; same `--filter-…` options |
| `dotnet test` fails with "Testing with VSTest target is no longer supported … opt-in to the new dotnet test experience" | The repository has no MTP opt-in. Use `dotnet run --project …`. Adding `global.json` is the developer's decision: recommend it, do not add it unasked |

Run the new tests, then every test project that references code you touched or that shares fixtures with yours. Record each command and its summary line for the report.

## 4. Analyzer interactions

Found by compiling this skill's examples under `AnalysisMode=All`, `TreatWarningsAsErrors=true`, `EnforceCodeStyleInBuild=true` and SonarAnalyzer.CSharp. Check what the project's own build says; the set differs per project.

| Rule | Fires on | What to do |
|---|---|---|
| **CA1707** underscores in identifiers | Every `Fact_like_this` test name | **Needs a decision.** Proposed test-scoped suppression (below). Until authorized: PascalCase sentence names |
| **CA1515** make public types internal | Every public helper type in a test executable: fixtures, base classes, spies, `WebApplicationFactory` subclasses. Test classes must be public (xUnit1000), so types in their signatures must be public too; nesting them trips CA1034 | **Needs a decision.** Proposed test-scoped suppression (below). Until authorized: `[SuppressMessage("Maintainability", "CA1515", Justification = "xUnit requires public test types")]` on each such type |
| **CA1062** validate arguments of public methods | `[Theory]` parameters of reference types (`string`), overrides such as `ConfigureWebHost(IWebHostBuilder builder)` | Prefer value-type theory parameters; in overrides add `ArgumentNullException.ThrowIfNull(builder)`; otherwise propose a test-scoped suppression |
| **xUnit1051** pass a cancellation token | Any awaited call that accepts a `CancellationToken` | Pass `TestContext.Current.CancellationToken` |
| **CA1711** identifier ends in `Collection` | `[CollectionDefinition]` classes named `…Collection` | Name it differently (`DatabaseTestGroup`) |
| **CA2007** `ConfigureAwait` | awaits in tests | Usually already disabled repo-wide; if not, propose a test-scoped suppression |
| **CA1001** type owns disposable fields | A test class holding a `DbContext` or host in a field | A sign of shared constructor state; create it inside the test or a factory method with `await using` |
| **S2699** test has no assertion | Assertion-free tests | Correct: add the assertion the behavior needs |
| **S3011** reflection to bypass accessibility | Reflection on non-public members | Correct: do not do it |
| **S2925** `Thread.Sleep` in tests | Sleeping | Correct: control time as a value |
| **S6966** await the async overload | `Count()` on a `DbSet` in an async test | Use `CountAsync(token)` |
| **CS0618** obsolete API | `new MsSqlBuilder()` | `new MsSqlBuilder("<image>")` |
| **S101 / naming** on EF migrations | Generated migration class names (production side) | Not yours to fix; mention if it blocks the build |

**Proposed suppression, scoped to test projects** — a `.editorconfig` in the directory that contains only test projects:

```ini
# tests/.editorconfig — applies to test projects only
[*.cs]
# Test names are sentences about behavior; underscores separate the words.
dotnet_diagnostic.CA1707.severity = none
# Test executables need public test classes, fixtures and spies.
dotnet_diagnostic.CA1515.severity = none
```

- If the project already has such a file or equivalent settings, follow it.
- If it has none: propose it and ask. If nobody can answer, do not add it; use the per-rule fallback in the table and list the proposal under *Testability recommendations that need authorization*.
- Never change the root `.editorconfig`, `Directory.Build.props`, or add `<NoWarn>` to silence rules; never put `#pragma warning disable` around production-rule violations in tests to make a smell compile.

This skill's examples are written with the suppression in place (underscore names, public helpers). Without it, the same tests are named `SchedulingAShowtimeRaisesOneEventThatDescribesIt`.

## 5. xUnit v3

- `[Fact]` for one fact; `[Theory]` with `[InlineData]` for rows of the same fact. Attribute arguments must be compile-time constants: for `decimal`, dates and other values use separate facts or `[MemberData]` (ch3 §3.5.1, pp. 60–62).
- Async tests return `Task`; pass `TestContext.Current.CancellationToken` to everything that takes a token.
- **Async lifetime:** `IAsyncLifetime` has `ValueTask InitializeAsync()` and (through `IAsyncDisposable`) `ValueTask DisposeAsync()`. On a test class it runs around every test — the place for "clean the database at the start of each test". On a fixture it runs once.
- **Fixtures:** `IClassFixture<T>` shares `T` across one class; `ICollectionFixture<T>` on a `[CollectionDefinition]` class shares it across every class marked `[Collection("name")]`. The book allows a shared fixture when all or almost all tests use it (ch3 §3.3.3, p. 54); this skill limits shared fixtures to infrastructure (container, connection string) and keeps scenario data in factory methods.
- **Serializing database tests:** classes in the same collection never run in parallel with each other; `[CollectionDefinition("Database", DisableParallelization = true)]` also keeps that collection from running alongside others. Put every database test class in it (ch10 §10.3.1, pp. 243–244). Unit test classes stay parallel.
- A fresh instance of the test class is created per test, so instance fields are not shared between tests — but data built in the constructor is still hidden shared setup; use factory methods.
- Do not use `Skip` for a test that exposes a production bug; leave it failing and report it.

## 6. Shouldly

| Need | Write | Note |
|---|---|---|
| Exact value | `price.ShouldBe(9.00m)` | Literal on the right, derived from the requirement |
| Exact collection, in order | `tickets.ShouldBe([a, b])` | Works with value-equal elements |
| Single element, then inspect it | `events.ShouldHaveSingleItem().ShouldBeOfType<ShowtimeScheduledEvent>()` | Asserts count and gives you the item |
| Nothing | `emails.ShouldBeEmpty()` | For "nobody is told" |
| Structural comparison | `actual.ShouldBeEquivalentTo(expected)` | Use instead of adding `Equals` to production types |
| Exception that is the outcome | `Should.Throw<InvalidOperationException>(() => sut.Do())` | For preconditions that guard invariants |
| Result-type failure | `result.FirstError.Code.ShouldBe("Showtime.StartsInThePast")` | Assert *which* error, with a literal code, not just `IsError` |

Avoid `ShouldNotBeNull()` or `IsError.ShouldBeFalse()` as the only assertion of a behavior with a specified outcome; they pass for almost any implementation (ch1 §1.3.3, pp. 12–13).

## 7. NSubstitute and hand-written spies

How the library's features map to the rules in `mocking.md`:

| Rule | NSubstitute |
|---|---|
| Stub a query to an unmanaged dependency | `catalog.GetRuntimeAsync("dune-2", Arg.Any<CancellationToken>()).Returns(TimeSpan.FromMinutes(166));` — and no `Received` on it, ever (ch5 §5.1.3) |
| Mock a command on an unmanaged dependency, exact call and count | `log.Received(1).ShowtimeScheduled("Dune", 2, startsAt);` — exact call and count (ch9 §9.2.3); literals rather than `Arg.Any` (beyond the book) |
| No other calls | `log.ReceivedCalls().Count().ShouldBe(1);` or, when nothing may be sent, `log.ReceivedCalls().ShouldBeEmpty();` |
| Never on in-process or managed dependencies | No `Substitute.For<IRepository>()`, `Substitute.For<DbContext>()`, `Substitute.For<IDomainService>()`; no `Substitute.ForPartsOf<T>()` (ch11 §11.5) |
| A wildcard only for what is not part of the contract | `Arg.Any<CancellationToken>()` is fine; `Arg.Any<string>()` for a message body is not |

At the system edge prefer a hand-written spy (ch9 §9.1.2, pp. 222–224):

```csharp
public sealed class ListingsFeedSpy : IListingsFeed            // IListingsFeed: the adapter the project owns
{
    private readonly List<string> _published = [];

    public Task PublishAsync(string message, CancellationToken cancellationToken)
    {
        _published.Add(message);
        return Task.CompletedTask;
    }

    public ListingsFeedSpy ShouldHavePublished(int numberOfMessages)
    {
        _published.Count.ShouldBe(numberOfMessages);
        return this;
    }

    public ListingsFeedSpy WithShowtimeScheduled(string movieTitle, int auditorium, string startsAtUtc)
    {
        // The agreed format, restated here on purpose instead of calling the production formatter.
        _published.ShouldContain($"SHOWTIME SCHEDULED; Movie: {movieTitle}; Auditorium: {auditorium}; Starts: {startsAtUtc}");
        return this;
    }
}
```

`ILogger<T>` used for diagnostics: pass `NullLogger<T>.Instance` (or let the host supply the real one) and assert nothing.

## 8. SQL Server with Testcontainers and EF Core

One container per test run, data cleaned at the start of each test, a new `DbContext` per test section (ch10 §10.2–10.3, pp. 242–246); schema from the project's migrations (beyond the book, from ch10 §10.1.4, p. 234). Full compiled version: `examples/03-managed-dependency.md`.

```csharp
public sealed class SqlServerFixture : IAsyncLifetime
{
    // Take the image tag from the project (compose file, AppHost, CI) so it matches production's major version.
    private readonly MsSqlContainer _container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    public string ConnectionString => _container.GetConnectionString();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();
        await using MatineeDbContext db = CreateDbContext();
        await db.Database.MigrateAsync();                 // the real migrations, not EnsureCreated
    }

    public ValueTask DisposeAsync() => _container.DisposeAsync();

    public MatineeDbContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<MatineeDbContext>().UseSqlServer(ConnectionString).Options);
}

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class DatabaseTestGroup : ICollectionFixture<SqlServerFixture>
{
    public const string Name = "Database";
}

[Collection(DatabaseTestGroup.Name)]
public abstract class IntegrationTests(SqlServerFixture sqlServer) : IAsyncLifetime
{
    protected SqlServerFixture SqlServer { get; } = sqlServer;

    public async ValueTask InitializeAsync()              // before every test
    {
        await using MatineeDbContext db = SqlServer.CreateDbContext();
        await db.Database.ExecuteSqlRawAsync("DELETE FROM dbo.Showtimes;", TestContext.Current.CancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }
}
```

- The package and its builder type are whatever the project declares (`Testcontainers.MsSql` → `MsSqlBuilder`/`MsSqlContainer`). The parameterless builder constructor is obsolete; pass the image.
- Write the delete script by hand, child tables first; never delete reference data that migrations insert (ch10 §10.3.2, p. 245).
- `EnsureCreated()` skips migrations; use it only when the project has none.
- Do not use `Microsoft.EntityFrameworkCore.InMemory` or SQLite for a SQL Server application (ch10 §10.3.3, p. 246). If Docker is unavailable, report it and write no database tests.
- Arrange through a helper that opens its own context, saves and disposes it; act through the application; assert through another new context with `AsNoTracking()`.
- On Apple Silicon the SQL Server image runs emulated and takes several seconds to start; that is one more reason for one container per run.

## 9. WebApplicationFactory

Use it for the happy-path integration test when the entry point is HTTP (`integration-testing.md` §9). Subclass it so each test builds a host with its own doubles:

```csharp
public sealed class MatineeApi(string connectionString, IListingsFeed listingsFeed, IOperationsLog operationsLog, DateTimeOffset now)
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.UseSetting("ConnectionStrings:Matinee", connectionString);   // managed dependency: the real database
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton(listingsFeed);                             // unmanaged: replaced at the edge
            services.AddSingleton(operationsLog);                            // unmanaged: the log operations staff read
            services.AddSingleton<TimeProvider>(new FixedClock(now));        // time as a fixed value
        });
    }
}
```

- Replace only unmanaged dependencies and non-deterministic inputs. Everything else — handlers, domain model, wrappers that compose messages, EF Core, routing, serialization — stays real.
- `Program` must be visible to the test project. With top-level statements the SDK generates a public `Program`; if the build cannot see it, report it rather than adding `InternalsVisibleTo`.
- Create the factory inside the test (`await using var api = new MatineeApi(…)`) so doubles are never shared between tests.
- Send the request as the client would (JSON as documented), assert the status and body the client relies on, then the database state through a new context, then the spies.

## 10. Time, ids, domain events, ErrorOr

- Domain methods that take `DateTimeOffset now` → pass literals: `new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero)`.
- Handlers that take `TimeProvider` → a fixed subclass in tests: `sealed class FixedClock(DateTimeOffset now) : TimeProvider { public override DateTimeOffset GetUtcNow() => now; }`. It is a stub: no assertions on it. `TimeProvider` is an in-process BCL type, so "mock only types you own" does not apply (ch9 §9.2.4, p. 227).
- Ids: `new Guid("0195a3e0-0000-7000-8000-000000000001")`, not `Guid.NewGuid()`.
- Domain events on an aggregate (`DomainEvents` collection): assert the count and each event's business data. If the event base class stamps `OccurredAt` from the system clock, do not assert that field; note the ambient clock in the report.
- `ErrorOr<T>`: assert `result.Value` for success; for failure assert `result.FirstError.Code` (and `.Type` when the requirement specifies it) against literals. Do not compare against the production error constants.
- Do not make domain events or entities records, or add `Equals`, to simplify assertions. The book would give an inherently value-like type such as a domain event value equality (ch6 §6.2.3; ch7 §7.4.2); that is a production change, so recommend it instead (beyond the book).

## 11. Coverage

Coverage is for finding untested branches, never a target (ch1 §1.3, pp. 8–15; ch4 §4.5.2, p. 90).

- Read which coverage package the project declares. With xunit.v3 on Microsoft.Testing.Platform, `coverlet.collector` (VSTest) does not run; `coverlet.MTP` adds `--coverlet`, `Microsoft.Testing.Extensions.CodeCoverage` adds `--coverage`. If the project declares only `coverlet.collector`, coverage cannot be collected as configured: report that instead of adding a package.
- With `coverlet.MTP` referenced: `dotnet test --solution <file>.slnx --coverlet` (MTP opt-in present) or `dotnet run --project tests/<Project> -- --coverlet` (MTP runner property). Results land in a `TestResults` directory as JSON and Cobertura XML; the overall figure is `line-rate`/`branch-rate` on the root `<coverage>` element. Run `-- --help` for include/exclude filters; without an include filter, referenced libraries are counted too.
- Use the per-class numbers to find uncovered branches in the domain model, classify each with decision tree 1, and write tests only for the ones that deserve them, from the requirement. Report the final figure and what the uncovered remainder consists of.

## 12. Mutation commands

`scripts/mutation.py` needs a command that runs only the targeted tests and exits non-zero on failure:

```bash
python3 <skill-dir>/scripts/mutation.py run --log <scratch>/mutation \
  --file src/Matinee.Scheduling/Showtime.cs \
  --find 'if (startsAt <= now)' --replace 'if (startsAt < now)' \
  --note 'a showtime may not start at the moment it is scheduled' \
  -- dotnet run --project tests/Matinee.Scheduling.Tests -- --filter-class "Matinee.Scheduling.Tests.ShowtimeTests"
```

`dotnet run` rebuilds the mutated project before running. For integration tests the container start dominates; mutate controller behavior sparingly (one or two faults per scenario) and domain rules freely.
