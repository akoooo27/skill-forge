# 03 — In-memory database and mocks vs real SQL Server through the in-process host

**Contents:** [Scenario](#scenario) · [Low-value test](#low-value-test) · [Diagnosis](#diagnosis) · [Khorikov-style tests](#khorikov-style-tests) · [Why it is better](#why-it-is-better)

## Scenario

`POST /showtimes` schedules a showtime. Rules: it must start in the future; two showtimes cannot overlap in the same auditorium (the auditorium stays occupied for the runtime plus 20 minutes of cleaning); partners are told through the listings feed in an agreed text format; operations staff get a log entry for every scheduled showtime.

- The Matinee database is used by this service only → **managed**.
- The listings feed (`IListingsFeed`, the project's adapter) is read by partners → **unmanaged**.
- The operations log (`IOperationsLog`) is read by staff → **unmanaged**, a business requirement.

The handler is a controller: it orchestrates, and it makes one decision that needs stored data (the overlap check).

```csharp
public sealed partial class ScheduleShowtimeHandler(
    MatineeDbContext db,
    IShowtimeAnnouncer announcer,
    IOperationsLog operationsLog,
    TimeProvider timeProvider,
    ILogger<ScheduleShowtimeHandler> logger)
{
    public async Task<ErrorOr<ShowtimeResponse>> HandleAsync(ScheduleShowtimeRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        LogScheduling(request.MovieTitle, request.Auditorium);

        ErrorOr<Showtime> scheduled = Showtime.Schedule(
            Guid.CreateVersion7(),
            request.MovieTitle,
            request.Auditorium,
            request.StartsAt,
            TimeSpan.FromMinutes(request.RuntimeMinutes),
            timeProvider.GetUtcNow());

        if (scheduled.IsError)
        {
            return scheduled.Errors;
        }

        Showtime showtime = scheduled.Value;

        bool auditoriumBusy = await db.Showtimes.AnyAsync(
            other => other.Auditorium == showtime.Auditorium
                && other.StartsAt < showtime.EndsAt
                && showtime.StartsAt < other.EndsAt,
            cancellationToken);

        if (auditoriumBusy)
        {
            return ShowtimeErrors.AuditoriumBusy;
        }

        db.Showtimes.Add(showtime);
        await db.SaveChangesAsync(cancellationToken);

        foreach (ShowtimeScheduledEvent scheduledEvent in showtime.DomainEvents.OfType<ShowtimeScheduledEvent>())
        {
            await announcer.AnnounceAsync(scheduledEvent, cancellationToken);
            operationsLog.ShowtimeScheduled(scheduledEvent.MovieTitle, scheduledEvent.Auditorium, scheduledEvent.StartsAt);
        }

        showtime.ClearDomainEvents();

        return ShowtimeMapper.ToResponse(showtime);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Scheduling {MovieTitle} in auditorium {Auditorium}")]
    private partial void LogScheduling(string movieTitle, int auditorium);
}
```

## Low-value test

```csharp
public sealed class ScheduleShowtimeHandlerTests : IDisposable
{
    private readonly MatineeDbContext _db;
    private readonly ScheduleShowtimeHandler _handler;

    public ScheduleShowtimeHandlerTests()
    {
        _db = new MatineeDbContext(
            new DbContextOptionsBuilder<MatineeDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        _handler = new ScheduleShowtimeHandler(
            _db,
            Substitute.For<IShowtimeAnnouncer>(),
            Substitute.For<IOperationsLog>(),
            TimeProvider.System,
            NullLogger<ScheduleShowtimeHandler>.Instance);
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_SavesShowtime()
    {
        var request = new ScheduleShowtimeRequest("Dune", 2, DateTimeOffset.UtcNow.AddDays(3), 155);

        var result = await _handler.HandleAsync(request, TestContext.Current.CancellationToken);

        result.IsError.ShouldBeFalse();
        (await _db.Showtimes.CountAsync(TestContext.Current.CancellationToken)).ShouldBe(1);
    }

    public void Dispose() => _db.Dispose();
}
```

## Diagnosis

- **Protection against regressions: poor.** The EF Core InMemory provider is not SQL Server: no migrations, no real SQL translation of the overlap query, no constraints, no column types. Tests on it give false negatives and false positives (ch10 §10.3.3, p. 246). The announcer and the operations log are substitutes nobody looks at, so two of the three outcomes are unchecked.
- **One `DbContext` for everything.** The assertion reads through the context the handler wrote with, so it can be answered from the change tracker rather than the database (ch10 §10.2.2, pp. 242–243).
- **Non-deterministic.** `TimeProvider.System` and `DateTimeOffset.UtcNow` (ch11 §11.6, pp. 271–273).
- **Structure.** The system under test and its dependencies live in constructor-initialized fields (ch3 §3.3, pp. 50–52); the name is a method name.
- Replacing a managed dependency at all is the root mistake (ch8 §8.2.1–8.2.3, pp. 190–193).

## Khorikov-style tests

Shared infrastructure first: one SQL Server container per run with the schema from the project's migrations; a base class that cleans data at the start of every test; all database tests in one non-parallel group.

```csharp
/// <summary>
/// One real SQL Server for the whole test run, with the schema created by the project's own migrations.
/// </summary>
public sealed class SqlServerFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    public string ConnectionString => _container.GetConnectionString();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();

        await using MatineeDbContext db = CreateDbContext();
        await db.Database.MigrateAsync();
    }

    public ValueTask DisposeAsync() => _container.DisposeAsync();

    /// <summary>A fresh unit of work. Arrange, act and assert each get their own.</summary>
    public MatineeDbContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<MatineeDbContext>().UseSqlServer(ConnectionString).Options);
}

/// <summary>Every database test joins this collection, so database tests never run in parallel.</summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class DatabaseTestGroup : ICollectionFixture<SqlServerFixture>
{
    public const string Name = "Database";
}
```

```csharp
/// <summary>Base class for database tests. It holds only what every such test needs: the cleanup.</summary>
[Collection(DatabaseTestGroup.Name)]
public abstract class IntegrationTests(SqlServerFixture sqlServer) : IAsyncLifetime
{
    protected SqlServerFixture SqlServer { get; } = sqlServer;

    /// <summary>
    /// Runs before each test. Cleaning at the start means a crashed or aborted run cannot poison the next one.
    /// Delete in foreign-key order; never delete reference data.
    /// </summary>
    public async ValueTask InitializeAsync()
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

The application hosted in-process, with only the unmanaged dependencies and the clock replaced:

```csharp
/// <summary>
/// The real application, hosted in-process. Managed dependency (the database): real.
/// Unmanaged dependencies (partner listings feed, operations log): replaced. Time: a fixed value.
/// </summary>
public sealed class MatineeApi(
    string connectionString, IListingsFeed listingsFeed, IOperationsLog operationsLog, DateTimeOffset now)
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.UseSetting("ConnectionStrings:Matinee", connectionString);
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton(listingsFeed);
            services.AddSingleton(operationsLog);
            services.AddSingleton<TimeProvider>(new FixedClock(now));
        });
    }
}

public sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
```

The tests — the longest happy path, and the one rule that only the controller can decide, on both sides of its boundary:

```csharp
public class SchedulingAShowtimeTests(SqlServerFixture sqlServer) : IntegrationTests(sqlServer)
{
    private static readonly DateTimeOffset Now = new(2027, 3, 1, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Scheduling_a_showtime_stores_it_announces_it_to_partners_and_records_it_for_operations()
    {
        // Arrange
        var listingsFeed = new ListingsFeedSpy();
        IOperationsLog operationsLog = Substitute.For<IOperationsLog>();
        await using var api = new MatineeApi(SqlServer.ConnectionString, listingsFeed, operationsLog, Now);
        using HttpClient client = api.CreateClient();

        // Act
        using HttpResponseMessage response = await client.PostAsJsonAsync(
            "/showtimes",
            new { movieTitle = "Dune", auditorium = 2, startsAt = "2027-03-14T18:30:00Z", runtimeMinutes = 155 },
            TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
        body.GetProperty("movieTitle").GetString().ShouldBe("Dune");
        body.GetProperty("auditorium").GetInt32().ShouldBe(2);
        body.GetProperty("startsAt").GetDateTimeOffset().ShouldBe(new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero));
        body.GetProperty("endsAt").GetDateTimeOffset().ShouldBe(new DateTimeOffset(2027, 3, 14, 21, 25, 0, TimeSpan.Zero));

        Showtime stored = (await QueryShowtimes()).ShouldHaveSingleItem();
        stored.MovieTitle.ShouldBe("Dune");
        stored.Auditorium.ShouldBe(2);
        stored.StartsAt.ShouldBe(new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero));
        stored.EndsAt.ShouldBe(new DateTimeOffset(2027, 3, 14, 21, 25, 0, TimeSpan.Zero));

        listingsFeed
            .ShouldHavePublished(1)
            .WithShowtimeScheduled("Dune", auditorium: 2, startsAtUtc: "2027-03-14T18:30Z");

        operationsLog.Received(1).ShowtimeScheduled("Dune", 2, new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero));
        operationsLog.ReceivedCalls().Count().ShouldBe(1);
    }

    [Fact]
    public async Task A_showtime_that_overlaps_another_one_in_the_same_auditorium_is_rejected_and_nobody_is_told()
    {
        // Arrange: Dune occupies auditorium 2 until 21:25 (18:30 + 155 minutes + 20 minutes of cleaning).
        await GivenShowtime("Dune", auditorium: 2, startsAt: new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero), runtimeMinutes: 155);
        var listingsFeed = new ListingsFeedSpy();
        IOperationsLog operationsLog = Substitute.For<IOperationsLog>();
        await using var api = new MatineeApi(SqlServer.ConnectionString, listingsFeed, operationsLog, Now);
        using HttpClient client = api.CreateClient();

        // Act
        using HttpResponseMessage response = await client.PostAsJsonAsync(
            "/showtimes",
            new { movieTitle = "Oppenheimer", auditorium = 2, startsAt = "2027-03-14T21:00:00Z", runtimeMinutes = 180 },
            TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await QueryShowtimes()).ShouldHaveSingleItem().MovieTitle.ShouldBe("Dune");
        listingsFeed.ShouldHavePublished(0);
        operationsLog.ReceivedCalls().ShouldBeEmpty();
    }

    [Fact]
    public async Task A_showtime_may_start_at_the_moment_the_auditorium_becomes_free()
    {
        // Arrange: Dune occupies auditorium 2 until 21:25.
        await GivenShowtime("Dune", auditorium: 2, startsAt: new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero), runtimeMinutes: 155);
        await using var api = new MatineeApi(SqlServer.ConnectionString, new ListingsFeedSpy(), Substitute.For<IOperationsLog>(), Now);
        using HttpClient client = api.CreateClient();

        // Act
        using HttpResponseMessage response = await client.PostAsJsonAsync(
            "/showtimes",
            new { movieTitle = "Oppenheimer", auditorium = 2, startsAt = "2027-03-14T21:25:00Z", runtimeMinutes = 180 },
            TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        (await QueryShowtimes()).Select(showtime => showtime.MovieTitle).ShouldBe(["Dune", "Oppenheimer"], ignoreOrder: true);
    }

    // Arrange helper with its own unit of work. The test states every attribute it depends on.
    private async Task GivenShowtime(string movieTitle, int auditorium, DateTimeOffset startsAt, int runtimeMinutes)
    {
        ErrorOr<Showtime> showtime = Showtime.Schedule(
            new Guid("0195a3e0-0000-7000-8000-000000000001"), movieTitle, auditorium, startsAt, TimeSpan.FromMinutes(runtimeMinutes), Now);

        await using MatineeDbContext db = SqlServer.CreateDbContext();
        db.Showtimes.Add(showtime.Value);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    // Assert helper with its own unit of work: reads what is really in the database, not what a tracked entity says.
    private async Task<List<Showtime>> QueryShowtimes()
    {
        await using MatineeDbContext db = SqlServer.CreateDbContext();
        return await db.Showtimes.AsNoTracking().ToListAsync(TestContext.Current.CancellationToken);
    }
}
```

## Why it is better

- **One happy-path test passes through every out-of-process dependency** — database, listings feed, operations log — and checks each outcome (ch8 §8.1.3, p. 188). The domain rules (start in the future, positive runtime) are unit tested in `08-anatomy.md`; they are not repeated here.
- **The overlap rule is here because unit tests cannot reach it**: the decision needs rows in the database (ch7 §7.5, pp. 178–179). It is tested where it rejects (a start inside the occupied time) and at the first instant it accepts (a start exactly when the auditorium becomes free), and it proves the query translates to real SQL.
- **Real SQL Server** (ch10 §10.3.3, p. 246) **with the schema from the project's migrations** (beyond the book, from ch10 §10.1.4, p. 234), **cleanup at the start** (ch10 §10.3.2, pp. 244–245), **sequential** (ch10 §10.3.1, pp. 243–244).
- **Separate units of work**: `GivenShowtime` arranges with its own context, the application acts with its own, `QueryShowtimes` asserts with a third and `AsNoTracking` (ch10 §10.2.2, pp. 242–243).
- **Deterministic**: fixed clock and literal instants (ch11 §11.6); the arranged showtime has a literal id (beyond the book). The handler generates the new showtime's id itself (`Guid.CreateVersion7()`), a hidden input: the tests never assert that value, and the report would note it.
- **The response body is asserted from the client's side** (field names and values as JSON), so the mapper and serialization are tested, not merely exercised.
- Going through HTTP adds routing, binding and serialization to what is protected (beyond the book — `integration-testing.md` §9).

If Docker is not available, do not fall back to the low-value version: report it, and deliver the unit tests only.
