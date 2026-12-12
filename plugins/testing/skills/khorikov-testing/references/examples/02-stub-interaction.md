# 02 — Asserting an interaction with a stub vs asserting the outcome

**Contents:** [Scenario](#scenario) · [Low-value test](#low-value-test) · [Diagnosis](#diagnosis) · [Khorikov-style test](#khorikov-style-test) · [Why it is better](#why-it-is-better)

## Scenario

When a showtime is planned, the auditorium is blocked for the movie's runtime plus 20 minutes of cleaning. The runtime comes from the distributor's catalog — an external system the application only reads from. `IMovieCatalog` is the project's own adapter for it.

```csharp
/// <summary>Our adapter over the distributor's movie catalog API (an external system we only read from).</summary>
public interface IMovieCatalog
{
    Task<TimeSpan> GetRuntimeAsync(string movieId, CancellationToken cancellationToken);
}

public sealed record ShowtimeSlot(string MovieId, DateTimeOffset StartsAt, DateTimeOffset AuditoriumFreeAt);

public sealed class ShowtimePlanner(IMovieCatalog catalog)
{
    private static readonly TimeSpan Cleaning = TimeSpan.FromMinutes(20);

    public async Task<ShowtimeSlot> PlanAsync(string movieId, DateTimeOffset startsAt, CancellationToken cancellationToken)
    {
        TimeSpan runtime = await catalog.GetRuntimeAsync(movieId, cancellationToken);

        return new ShowtimeSlot(movieId, startsAt, startsAt + runtime + Cleaning);
    }
}
```

## Low-value test

```csharp
public class ShowtimePlannerTests
{
    [Fact]
    public async Task PlanAsync_CallsCatalogOnce()
    {
        IMovieCatalog catalog = Substitute.For<IMovieCatalog>();
        catalog.GetRuntimeAsync("dune-2", Arg.Any<CancellationToken>()).Returns(TimeSpan.FromMinutes(166));
        var sut = new ShowtimePlanner(catalog);

        ShowtimeSlot slot = await sut.PlanAsync(
            "dune-2", new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero), TestContext.Current.CancellationToken);

        slot.ShouldNotBeNull();
        await catalog.Received(1).GetRuntimeAsync("dune-2", Arg.Any<CancellationToken>());
    }
}
```

## Diagnosis

- **Resistance to refactoring: fails.** `GetRuntimeAsync` is a query; the catalog double is a stub. Asserting that it was called once pins a step on the way to the result: cache the runtime, or look it up twice, and the test fails with the behavior intact. "Never assert interactions with stubs" (ch5 §5.1.3, pp. 96–97).
- **Protection against regressions: close to none.** `ShouldNotBeNull` passes whatever `AuditoriumFreeAt` contains; forget the cleaning time and it stays green (ch1 §1.3.3, pp. 12–13).

## Khorikov-style test

```csharp
public class ShowtimePlannerTests
{
    [Fact]
    public async Task The_auditorium_is_free_again_after_the_runtime_plus_twenty_minutes_of_cleaning()
    {
        IMovieCatalog catalog = CatalogWhereRuntimeIs("dune-2", minutes: 166);
        var sut = new ShowtimePlanner(catalog);

        ShowtimeSlot slot = await sut.PlanAsync(
            "dune-2", new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero), TestContext.Current.CancellationToken);

        slot.AuditoriumFreeAt.ShouldBe(new DateTimeOffset(2027, 3, 14, 21, 36, 0, TimeSpan.Zero));
    }

    // A stub: it feeds input to the SUT. Nothing is ever asserted on it.
    private static IMovieCatalog CatalogWhereRuntimeIs(string movieId, int minutes)
    {
        IMovieCatalog catalog = Substitute.For<IMovieCatalog>();
        catalog.GetRuntimeAsync(movieId, Arg.Any<CancellationToken>()).Returns(TimeSpan.FromMinutes(minutes));
        return catalog;
    }
}
```

## Why it is better

- The catalog is still replaced — it is an unmanaged dependency, read-only, behind a type the project owns — but only to feed input. Nothing is asserted on it.
- The assertion is the outcome with a literal worked out from the rule: 18:30 + 166 minutes + 20 minutes = 21:36.
- `ShowtimePlanner` mixes a rule (the cleaning time) with a call to an out-of-process dependency — overcomplicated code in miniature; the book would have a controller fetch the runtime and pass it to the rule as a value (ch6 §6.5.1, pp. 147–148). You do not refactor it: test it through its public method with the unmanaged query stubbed at the owned adapter (decision tree 2 step 4a), and recommend the split.
- With its only out-of-process dependency stubbed the test is fast and isolated — a unit test by definition (ch8 §8.1.1, p. 187).
