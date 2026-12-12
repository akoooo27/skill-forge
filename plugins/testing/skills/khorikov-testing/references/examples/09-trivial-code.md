# 09 — Testing a DTO and a pass-through mapper vs deciding not to

**Contents:** [Scenario](#scenario) · [Low-value test](#low-value-test) · [Diagnosis](#diagnosis) · [Khorikov-style: no test, and a recorded decision](#khorikov-style-no-test-and-a-recorded-decision) · [Deliberately not tested](#deliberately-not-tested) · [When a mapper does deserve tests](#when-a-mapper-does-deserve-tests)

## Scenario

The request and response contracts of the scheduling endpoint, and the mapper between the aggregate and the response.

```csharp
public sealed record ScheduleShowtimeRequest(string MovieTitle, int Auditorium, DateTimeOffset StartsAt, int RuntimeMinutes);

public sealed record ShowtimeResponse(Guid Id, string MovieTitle, int Auditorium, DateTimeOffset StartsAt, DateTimeOffset EndsAt);

public static class ShowtimeMapper
{
    public static ShowtimeResponse ToResponse(Showtime showtime)
    {
        ArgumentNullException.ThrowIfNull(showtime);

        return new ShowtimeResponse(showtime.Id, showtime.MovieTitle, showtime.Auditorium, showtime.StartsAt, showtime.EndsAt);
    }
}
```

## Low-value test

```csharp
public class ShowtimeResponseTests
{
    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var id = new Guid("0195a3e0-0000-7000-8000-000000000001");
        var startsAt = new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero);
        var endsAt = new DateTimeOffset(2027, 3, 14, 21, 25, 0, TimeSpan.Zero);

        var response = new ShowtimeResponse(id, "Dune", 2, startsAt, endsAt);

        response.Id.ShouldBe(id);
        response.MovieTitle.ShouldBe("Dune");
        response.Auditorium.ShouldBe(2);
        response.StartsAt.ShouldBe(startsAt);
        response.EndsAt.ShouldBe(endsAt);
    }

    [Fact]
    public void ScheduleShowtimeRequest_Constructor_SetsAllProperties()
    {
        var startsAt = new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero);

        var request = new ScheduleShowtimeRequest("Dune", 2, startsAt, 155);

        request.MovieTitle.ShouldBe("Dune");
        request.Auditorium.ShouldBe(2);
        request.StartsAt.ShouldBe(startsAt);
        request.RuntimeMinutes.ShouldBe(155);
    }
}
```

## Diagnosis

- **Protection against regressions: none.** Records with positional properties contain no decisions; the compiler generates them. A test that sets a property and reads it back cannot find a bug because there is no room for one (ch4 §4.4.3, p. 82). In the four-types-of-code map this is trivial code: low complexity, no domain significance, no collaborators (ch7 §7.1.1, pp. 153–154).
- **Cost: real.** Every added or renamed field means editing these tests. Value near zero times any cost is a loss (ch4 §4.4, p. 80).
- A mapper test of the same kind (`ToResponse_MapsAllFields`) would repeat the mapping line by line — the implementation restated as assertions.
- They inflate coverage, which is exactly why they get written (ch1 §1.3.4, p. 15).

## Khorikov-style: no test, and a recorded decision

Write nothing for these types. The mapping is still protected: the happy-path integration test in `03-managed-dependency.md` goes through the endpoint and asserts the fields of the response body from the client's side.

In the report:

```markdown
## Deliberately not tested
- `ScheduleShowtimeRequest`, `ShowtimeResponse` — positional records with no logic (trivial code).
- `ShowtimeMapper.ToResponse` — pass-through mapping with no decisions; exercised by
  `Scheduling_a_showtime_stores_it_announces_it_to_partners_and_records_it_for_operations`.
- `Program.cs` service registration and route mapping — framework wiring; exercised by the same test.
```

## When a mapper does deserve tests

If the mapping contains decisions — explicit ones (a status derived from several fields, rounding, a format other systems parse) or implicit ones (casts, indexing or parsing of raw data; ch7 §7.2.5 sidebar, p. 164) — it is no longer trivial: classify it with decision tree 1 and test the decisions with output-based unit tests.
