# 05 — Testing a private method through reflection vs testing the behavior it produces

**Contents:** [Scenario](#scenario) · [Low-value test](#low-value-test) · [Diagnosis](#diagnosis) · [Khorikov-style test](#khorikov-style-test) · [Why it is better](#why-it-is-better) · [When the private logic is too complex for this](#when-the-private-logic-is-too-complex-for-this)

## Scenario

A scheduled showtime occupies its auditorium until the movie ends and 20 minutes of cleaning are over. `Showtime` computes that in a private helper and exposes the result as `EndsAt`.

```csharp
public sealed class Showtime : EntityBase<Guid>, IAggregateRoot
{
    private static readonly TimeSpan Cleaning = TimeSpan.FromMinutes(20);

    private Showtime(Guid id, string movieTitle, int auditorium, DateTimeOffset startsAt, DateTimeOffset endsAt)
    {
        Id = id;
        MovieTitle = movieTitle;
        Auditorium = auditorium;
        StartsAt = startsAt;
        EndsAt = endsAt;
    }

    public string MovieTitle { get; private set; }

    public int Auditorium { get; private set; }

    public DateTimeOffset StartsAt { get; private set; }

    /// <summary>When the auditorium is free again: the end of the movie plus cleaning.</summary>
    public DateTimeOffset EndsAt { get; private set; }

    public static ErrorOr<Showtime> Schedule(
        Guid id, string movieTitle, int auditorium, DateTimeOffset startsAt, TimeSpan runtime, DateTimeOffset now)
    {
        if (startsAt <= now)
        {
            return ShowtimeErrors.StartsInThePast;
        }

        if (runtime <= TimeSpan.Zero)
        {
            return ShowtimeErrors.InvalidRuntime;
        }

        Showtime showtime = new(id, movieTitle, auditorium, startsAt, EndWithCleaning(startsAt, runtime));
        showtime.RegisterDomainEvent(new ShowtimeScheduledEvent(id, movieTitle, auditorium, startsAt));

        return showtime;
    }

    private static DateTimeOffset EndWithCleaning(DateTimeOffset startsAt, TimeSpan runtime) => startsAt + runtime + Cleaning;
}
```

## Low-value test

```csharp
public class ShowtimeTests
{
    [Fact]
    public void EndWithCleaning_AddsRuntimeAndCleaning()
    {
#pragma warning disable S3011 // Sonar flags this line on its own: reflection is used to get around accessibility.
        MethodInfo endWithCleaning = typeof(Showtime).GetMethod("EndWithCleaning", BindingFlags.NonPublic | BindingFlags.Static)!;
#pragma warning restore S3011
        var startsAt = new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero);

        object? endsAt = endWithCleaning.Invoke(null, [startsAt, TimeSpan.FromMinutes(155)]);

        endsAt.ShouldBe(new DateTimeOffset(2027, 3, 14, 21, 25, 0, TimeSpan.Zero));
    }
}
```

## Diagnosis

- **Resistance to refactoring: fails.** The test names a private method. Rename it, inline it, or move the cleaning time into a policy object and the test breaks at run time although `EndsAt` is unchanged. Private methods are implementation details; reaching them gives the test privileges production code does not have (ch11 §11.1.1, p. 260).
- The analyzers agree: Sonar S3011 rejects the reflection call, so the test only builds with a suppression.
- Exposing the method (`internal` plus `InternalsVisibleTo`, or `public`) would be the same mistake in another form, with a production change on top (ch11 §11.2, pp. 263–264).

## Khorikov-style test

```csharp
public class ShowtimeTests
{
    [Fact]
    public void The_auditorium_stays_occupied_for_the_runtime_plus_twenty_minutes_of_cleaning()
    {
        var startsAt = new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero);
        var now = new DateTimeOffset(2027, 3, 1, 9, 0, 0, TimeSpan.Zero);

        ErrorOr<Showtime> showtime = Showtime.Schedule(
            new Guid("0195a3e0-0000-7000-8000-000000000001"), "Dune", auditorium: 2, startsAt, TimeSpan.FromMinutes(155), now);

        showtime.Value.EndsAt.ShouldBe(new DateTimeOffset(2027, 3, 14, 21, 25, 0, TimeSpan.Zero));
    }
}
```

## Why it is better

- It states the rule the business cares about and checks it through `Schedule` and `EndsAt` — exactly what production code uses.
- The helper is covered completely by this one test; no behavior is lost.

## When the private logic is too complex for this

If a private method holds logic that cannot be covered well through the public operation that uses it, the book's answer is that an abstraction is missing: extract the logic into its own class and test that class directly (ch11 §11.1.2, pp. 260–261). Under this skill's rules you do not extract it. Cover what is reachable through the public behavior and put the extraction under *Testability recommendations that need authorization*, saying which tests it would enable. If the uncovered private code turns out to be unreachable from any public operation, report it as dead code.
