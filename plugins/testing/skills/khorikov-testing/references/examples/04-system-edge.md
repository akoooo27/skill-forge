# 04 — Mocking a domain-level wrapper vs a spy at the system edge

**Contents:** [Scenario](#scenario) · [Low-value test](#low-value-test) · [Diagnosis](#diagnosis) · [Khorikov-style test](#khorikov-style-test) · [Why it is better](#why-it-is-better)

## Scenario

Same use case as `03-managed-dependency.md`. Two types sit between the handler and the partner listings service: `ShowtimeAnnouncer` composes the message (domain-level wrapper, behind `IShowtimeAnnouncer`), and `IListingsFeed` is the project's adapter over the HTTP call — the last type the project owns, i.e. the system edge.

```csharp
/// <summary>Our adapter over the partner listings service. Partners parse the text they receive.</summary>
public interface IListingsFeed
{
    Task PublishAsync(string message, CancellationToken cancellationToken);
}

public sealed class HttpListingsFeed(HttpClient httpClient) : IListingsFeed
{
    public async Task PublishAsync(string message, CancellationToken cancellationToken)
    {
        using StringContent content = new(message);
        using HttpResponseMessage response = await httpClient.PostAsync(new Uri("feed", UriKind.Relative), content, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}

public interface IShowtimeAnnouncer
{
    Task AnnounceAsync(ShowtimeScheduledEvent scheduled, CancellationToken cancellationToken);
}

public sealed class ShowtimeAnnouncer(IListingsFeed feed) : IShowtimeAnnouncer
{
    public Task AnnounceAsync(ShowtimeScheduledEvent scheduled, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(scheduled);

        string message = string.Create(
            CultureInfo.InvariantCulture,
            $"SHOWTIME SCHEDULED; Movie: {scheduled.MovieTitle}; Auditorium: {scheduled.Auditorium}; Starts: {scheduled.StartsAt.UtcDateTime:yyyy-MM-ddTHH:mm}Z");

        return feed.PublishAsync(message, cancellationToken);
    }
}
```

## Low-value test

```csharp
public class ScheduleShowtimeHandlerTests(SqlServerFixture sqlServer) : IntegrationTests(sqlServer)
{
    [Fact]
    public async Task HandleAsync_ValidRequest_AnnouncesShowtime()
    {
        IShowtimeAnnouncer announcer = Substitute.For<IShowtimeAnnouncer>();
        await using MatineeDbContext db = SqlServer.CreateDbContext();
        var sut = new ScheduleShowtimeHandler(
            db,
            announcer,
            Substitute.For<IOperationsLog>(),
            new FixedClock(new DateTimeOffset(2027, 3, 1, 9, 0, 0, TimeSpan.Zero)),
            NullLogger<ScheduleShowtimeHandler>.Instance);

        await sut.HandleAsync(
            new ScheduleShowtimeRequest("Dune", 2, new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero), 155),
            TestContext.Current.CancellationToken);

        await announcer.Received().AnnounceAsync(Arg.Any<ShowtimeScheduledEvent>(), Arg.Any<CancellationToken>());
    }
}
```

## Diagnosis

- **Protection against regressions: weak.** The double replaces `IShowtimeAnnouncer`, so the code that builds the message never runs. Change the agreed format, the date layout or the auditorium field and this test stays green while partners break (ch9 §9.1.1, pp. 219–222).
- **No contract check.** `Received()` without a count accepts two or twenty announcements; `Arg.Any` accepts any content. Compatibility has to hold in both directions: nothing missing, nothing extra (ch9 §9.2.3, p. 226).
- **Resistance to refactoring: poor.** The assertion is on a call between two classes of the application. Partners receive text, not calls to `IShowtimeAnnouncer` (ch9 §9.1.1, p. 222).

## Khorikov-style test

The spy, hand-written, at the edge:

```csharp
/// <summary>
/// A handwritten spy at the system edge: the last type we own before the partner listings service.
/// It records what would have gone over the wire and states the agreed message format in its own words,
/// so a change to the production formatter cannot silently change the expectation too.
/// </summary>
public sealed class ListingsFeedSpy : IListingsFeed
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
        _published.ShouldContain($"SHOWTIME SCHEDULED; Movie: {movieTitle}; Auditorium: {auditorium}; Starts: {startsAtUtc}");
        return this;
    }
}
```

Its use — an excerpt of the single happy-path integration test from `03-managed-dependency.md` (do not write a separate integration test per dependency):

```csharp
listingsFeed
    .ShouldHavePublished(1)
    .WithShowtimeScheduled("Dune", auditorium: 2, startsAtUtc: "2027-03-14T18:30Z");
```

and on the rejection path: `listingsFeed.ShouldHavePublished(0);`

## Why it is better

- The real `ShowtimeAnnouncer` runs; the assertion is on the exact text that would leave the system, and on exactly one message (ch9 §9.1.1–9.1.2, pp. 219–224).
- The spy states the agreed format with its own literal instead of reusing the production formatter, so a change to the formatter cannot change the expectation with it: the test is an independent checkpoint (ch9 §9.1.2, p. 224).
- Refactor the announcer freely — rename it, inline it, drop its interface — and the test stays green as long as partners get the same message.

In a review, note that `IShowtimeAnnouncer` is an interface with a single implementation that nothing needs to mock (ch8 §8.4, pp. 197–199). Report it; do not remove it.
