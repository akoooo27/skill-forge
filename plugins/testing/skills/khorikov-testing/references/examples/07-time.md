# 07 — Ambient clock vs time passed in as a value

**Contents:** [Scenario](#scenario) · [Low-value test](#low-value-test) · [Diagnosis](#diagnosis) · [Khorikov-style test](#khorikov-style-test) · [Why it is better](#why-it-is-better) · [What to do with each production shape](#what-to-do-with-each-production-shape)

## Scenario

Requirement: *bookings made at least 7 days before the showtime get the early-bird offer.* The class is shown with both shapes: one that reads the system clock, one that receives "now".

```csharp
/// <summary>Early-bird offer: bookings made at least 7 days before the showtime get the offer.</summary>
public static class EarlyBirdOffer
{
    // As found: reads the ambient clock, so the caller cannot choose "now".
    public static bool AppliesTo(DateTimeOffset showtimeStartsAt) =>
        showtimeStartsAt - DateTimeOffset.UtcNow >= TimeSpan.FromDays(7);

    // Time passed in as a plain value.
    public static bool AppliesTo(DateTimeOffset showtimeStartsAt, DateTimeOffset now) =>
        showtimeStartsAt - now >= TimeSpan.FromDays(7);
}
```

## Low-value test

```csharp
public class EarlyBirdOfferTests
{
    [Fact]
    public void AppliesTo_ShowtimeAWeekAway_ReturnsTrue()
    {
        DateTimeOffset showtime = DateTimeOffset.UtcNow.AddDays(7).AddMinutes(1);

        bool applies = EarlyBirdOffer.AppliesTo(showtime);

        applies.ShouldBeTrue();
    }
}
```

## Diagnosis

- **The boundary cannot be tested.** The rule turns at exactly 7 days. The clock moves between the Arrange line and the call, so the test has to stay a minute away from the boundary — the one place where `>=` and `>` differ. A boundary bug survives.
- **Flaky by construction.** The time during Act is not the time during Arrange (ch11 §11.6, p. 271). A reference to the current time is a hidden input (ch6 §6.3.1, p. 130).
- The cause is in production code: the ambient clock (ch11 §11.6.1, pp. 271–272).

## Khorikov-style test

```csharp
public class EarlyBirdOfferTests
{
    [Fact]
    public void A_booking_made_exactly_seven_days_ahead_gets_the_early_bird_offer()
    {
        var showtime = new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero);
        var now = new DateTimeOffset(2027, 3, 7, 18, 30, 0, TimeSpan.Zero);

        bool applies = EarlyBirdOffer.AppliesTo(showtime, now);

        applies.ShouldBeTrue();
    }

    [Fact]
    public void A_booking_made_one_second_inside_seven_days_does_not_get_the_offer()
    {
        var showtime = new DateTimeOffset(2027, 3, 14, 18, 30, 0, TimeSpan.Zero);
        var now = new DateTimeOffset(2027, 3, 7, 18, 30, 1, TimeSpan.Zero);

        bool applies = EarlyBirdOffer.AppliesTo(showtime, now);

        applies.ShouldBeFalse();
    }
}
```

## Why it is better

- "Now" is a literal, so the test is deterministic (the book's point, ch11 §11.6) and can sit exactly on the boundary and one second inside it (choosing both sides of a boundary is beyond the book — `unit-testing.md` §8).
- Output-based, deterministic, two lines of substance.

## What to do with each production shape

- **The method takes `now`** → write the tests above.
- **A handler gets time from an injected service** (`TimeProvider`) and passes the value on → in integration tests register a fixed implementation; assert nothing on it (see `MatineeApi` in `03-managed-dependency.md`).
- **The code reads the ambient clock and offers no other way** → do not change it and do not write clock-relative tests that pretend to cover the boundary. Test what does not depend on the exact instant, state in *Deliberately not tested* that the boundary cannot be tested deterministically, and recommend passing time in as a value (ch11 §11.6.2, pp. 272–273) under *Testability recommendations that need authorization*.
