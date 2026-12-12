# 08 — Method-named test with constructor setup and several acts vs facts, one act, factory method

**Contents:** [Scenario](#scenario) · [Low-value test](#low-value-test) · [Diagnosis](#diagnosis) · [Khorikov-style test](#khorikov-style-test) · [Why it is better](#why-it-is-better)

## Scenario

Domain rules for scheduling (the `Showtime` class is listed in `05-private-methods.md`): a showtime must start in the future; its runtime must be positive; scheduling raises a `ShowtimeScheduledEvent` describing it.

## Low-value test

```csharp
public class ShowtimeTests
{
    private readonly Guid _id = Guid.NewGuid();
    private readonly DateTimeOffset _now = new(2027, 3, 1, 9, 0, 0, TimeSpan.Zero);
    private readonly DateTimeOffset _startsAt = new(2027, 3, 14, 18, 30, 0, TimeSpan.Zero);
    private ErrorOr<Showtime> _result;

    public ShowtimeTests()
    {
        _result = Showtime.Schedule(_id, "Dune", 2, _startsAt, TimeSpan.FromMinutes(155), _now);
    }

    [Fact]
    public void Schedule_Test()
    {
        _result.IsError.ShouldBeFalse();

        _result = Showtime.Schedule(_id, "Dune", 2, _now.AddHours(-1), TimeSpan.FromMinutes(155), _now);
        _result.IsError.ShouldBeTrue();

        _result = Showtime.Schedule(_id, "Dune", 2, _startsAt, TimeSpan.Zero, _now);
        _result.IsError.ShouldBeTrue();
    }
}
```

## Diagnosis

- **Maintainability: poor.** One test performs three acts and checks three unrelated facts; when it fails you do not know which rule broke (ch3 §3.1.2, pp. 43–44). The arrangement lives in the constructor and in fields the test then overwrites, so you must read the whole class to understand one test, and any change to the shared setup changes every test (ch3 §3.3.1–3.3.2, pp. 51–52).
- **Protection against regressions: weak.** `IsError.ShouldBeTrue()` does not say *which* error: swap the two validation errors and it passes. The boundary (`startsAt == now`) is never tried, and the raised event — the thing the outside world is later told — is not checked at all (ch1 §1.3.3, pp. 12–13).
- **Name.** `Schedule_Test` names a method and says nothing about behavior (ch3 §3.4, pp. 54–58).
- `Guid.NewGuid()` for the id: harmless here, but a habit that makes failures unrepeatable (beyond the book — `unit-testing.md` §10).

## Khorikov-style test

```csharp
public class ShowtimeTests
{
    private static readonly DateTimeOffset Now = new(2027, 3, 1, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Scheduling_a_showtime_raises_one_event_that_describes_it()
    {
        var startsAt = new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero);

        ErrorOr<Showtime> result = Schedule(movieTitle: "Dune", auditorium: 2, startsAt: startsAt);

        var scheduled = result.Value.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<ShowtimeScheduledEvent>();
        scheduled.MovieTitle.ShouldBe("Dune");
        scheduled.Auditorium.ShouldBe(2);
        scheduled.StartsAt.ShouldBe(startsAt);
    }

    [Fact]
    public void A_showtime_cannot_start_at_the_very_moment_it_is_scheduled()
    {
        ErrorOr<Showtime> result = Schedule(startsAt: Now);

        result.FirstError.Code.ShouldBe("Showtime.StartsInThePast");
    }

    [Fact]
    public void A_showtime_can_start_one_second_after_it_is_scheduled()
    {
        ErrorOr<Showtime> result = Schedule(startsAt: new DateTimeOffset(2027, 3, 1, 9, 0, 1, TimeSpan.Zero));

        result.Value.StartsAt.ShouldBe(new DateTimeOffset(2027, 3, 1, 9, 0, 1, TimeSpan.Zero));
    }

    [Fact]
    public void A_showtime_needs_a_runtime_longer_than_zero()
    {
        ErrorOr<Showtime> result = Schedule(runtime: TimeSpan.Zero);

        result.FirstError.Code.ShouldBe("Showtime.InvalidRuntime");
    }

    // Private helper with defaults around the one operation under test (Showtime.Schedule):
    // each test names only the attributes its fact depends on.
    private static ErrorOr<Showtime> Schedule(
        string movieTitle = "Dune", int auditorium = 1, DateTimeOffset? startsAt = null, TimeSpan? runtime = null) =>
        Showtime.Schedule(
            new Guid("0195a3e0-0000-7000-8000-000000000001"),
            movieTitle,
            auditorium,
            startsAt ?? new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero),
            runtime ?? TimeSpan.FromMinutes(155),
            Now);
}
```

## Why it is better

- One fact per test, named as a domain expert would say it; one act each; blank lines separate the three sections (ch3 §3.1, §3.4).
- The private helper wraps the one operation under test and takes exactly the attributes a fact depends on, defaulting the rest, so each test shows what matters to it and nothing else (factory methods with defaults: ch3 §3.3.3, pp. 52–53; ch10 §10.4.1, pp. 247–248; a helper around the act: ch10 §10.4.2, pp. 249–250).
- The boundary is tested on both sides; failures are identified by literal error codes, not by comparing to the production constants (ch9 §9.1.2, p. 224).
- The domain event is asserted exactly — one event, with its business data — which checks the decision to notify without any mock (ch7 §7.4.2, pp. 175–178). `ShowtimeScheduledEvent` has no value equality, so its fields are asserted one by one. The book would make a domain event a value object and compare it whole (ch6 §6.2.3, pp. 126–127; ch7 §7.4.2, pp. 176–178); production code is not changed here (beyond the book), so that goes under *Testability recommendations that need authorization*. Its `OccurredAt` comes from the system clock inside the base class and is deliberately not asserted.
