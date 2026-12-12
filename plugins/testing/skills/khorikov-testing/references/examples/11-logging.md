# 11 — Verifying diagnostic logging vs testing a log entry the business requires

**Contents:** [Scenario](#scenario) · [Low-value test](#low-value-test) · [Diagnosis](#diagnosis) · [Khorikov-style tests](#khorikov-style-tests) · [Why it is better](#why-it-is-better)

## Scenario

Same use case as `03-managed-dependency.md`. The handler writes two kinds of log:

- `ILogger<ScheduleShowtimeHandler>` — "Scheduling {MovieTitle} in auditorium {Auditorium}". Developers read it. **Diagnostic logging.**
- `IOperationsLog.ShowtimeScheduled(...)` — required by the business: operations staff must see every scheduled showtime. **Support logging**, with a dedicated type that names each required entry.

```csharp
/// <summary>The log that cinema operations staff read. Every entry here is a business requirement.</summary>
public interface IOperationsLog
{
    void ShowtimeScheduled(string movieTitle, int auditorium, DateTimeOffset startsAt);
}

public sealed partial class OperationsLog(ILogger<OperationsLog> logger) : IOperationsLog
{
    public void ShowtimeScheduled(string movieTitle, int auditorium, DateTimeOffset startsAt) =>
        LogShowtimeScheduled(movieTitle, auditorium, startsAt);

    [LoggerMessage(Level = LogLevel.Information, Message = "Showtime scheduled: {MovieTitle}, auditorium {Auditorium}, starts {StartsAt}")]
    private partial void LogShowtimeScheduled(string movieTitle, int auditorium, DateTimeOffset startsAt);
}
```

## Low-value test

```csharp
public class ScheduleShowtimeHandlerTests(SqlServerFixture sqlServer) : IntegrationTests(sqlServer)
{
    [Fact]
    public async Task HandleAsync_ValidRequest_LogsInformation()
    {
        ILogger<ScheduleShowtimeHandler> logger = Substitute.For<ILogger<ScheduleShowtimeHandler>>();
        logger.IsEnabled(LogLevel.Information).Returns(true);
        await using MatineeDbContext db = SqlServer.CreateDbContext();
        var sut = new ScheduleShowtimeHandler(
            db,
            Substitute.For<IShowtimeAnnouncer>(),
            Substitute.For<IOperationsLog>(),
            new FixedClock(new DateTimeOffset(2027, 3, 1, 9, 0, 0, TimeSpan.Zero)),
            logger);

        await sut.HandleAsync(
            new ScheduleShowtimeRequest("Dune", 2, new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero), 155),
            TestContext.Current.CancellationToken);

        logger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == nameof(ILogger.Log)).ShouldBe(1);
    }
}
```

## Diagnosis

- **Resistance to refactoring: fails.** Diagnostic logging is an implementation detail: nobody outside the development team observes it. Reword the message, change its level, add or remove a log line and this test fails with behavior unchanged (ch8 §8.6.1, pp. 205–206).
- **Protection against regressions: none for the requirement.** The entry the business actually asked for, `IOperationsLog.ShowtimeScheduled`, is a substitute nobody checks.
- The test is also tied to the logging library's internals (`IsEnabled`, the `Log` method name).

## Khorikov-style tests

Ask who reads the entry (ch8 §8.6.1, p. 206). Developers only → do not test it; pass a null logger or let the host supply one. Anyone else → it is observable behavior on an unmanaged dependency; test it like any other.

In the single happy-path integration test (`03-managed-dependency.md`), `IOperationsLog` is replaced by a mock and verified with exact arguments and an exact count:

```csharp
operationsLog.Received(1).ShowtimeScheduled("Dune", 2, new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero));
operationsLog.ReceivedCalls().Count().ShouldBe(1);
```

and on the rejection path: `operationsLog.ReceivedCalls().ShouldBeEmpty();`

The decision to record anything at all is made by the domain model as an event, unit tested in `08-anatomy.md` (`Scheduling_a_showtime_raises_one_event_that_describes_it`).

## Why it is better

- It verifies the entry the business requires, with the data staff rely on, exactly once, and that nothing is logged for a rejected request (ch8 §8.6.2, pp. 207–211; ch9 §9.2.3, p. 226).
- The mock sits on `IOperationsLog`, not on the generic logger underneath: for a log read by people the exact text is not a contract, so the domain-level type is far enough (ch9 §9.1.3, pp. 224–225).
- Diagnostic logging can change freely without touching a test.

**Beyond the book** (the book's answer is a dedicated domain logger, ch8 §8.6.2, p. 207; under this skill's rules you recommend it instead of adding it): if business-required entries are written straight through `ILogger` with no dedicated type, do not introduce one. Do not assert on `ILogger` either — it is a type the project does not own (decision tree 2 step 4c). Report that the required entry cannot be verified as the code stands, and recommend a dedicated logger type.
