# 10 — Communication-based test of domain logic vs an output-based test

**Contents:** [Scenario](#scenario) · [Low-value test](#low-value-test) · [Diagnosis](#diagnosis) · [Khorikov-style test](#khorikov-style-test) · [Why it is better](#why-it-is-better)

## Scenario

Requirement: *a ticket costs 12.00; weekend showings add 2.00; seats in rows A–C add 4.00.* The pricer applies every surcharge. `ISurcharge` has two implementations — a genuine abstraction — and all of it is in-process domain logic.

```csharp
public sealed record TicketRequest(string Row, DayOfWeek Day);

public interface ISurcharge
{
    decimal AmountFor(TicketRequest ticket);
}

public sealed class WeekendSurcharge : ISurcharge
{
    public decimal AmountFor(TicketRequest ticket)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        return ticket.Day is DayOfWeek.Saturday or DayOfWeek.Sunday ? 2.00m : 0m;
    }
}

public sealed class PremiumRowSurcharge : ISurcharge
{
    public decimal AmountFor(TicketRequest ticket)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        return string.CompareOrdinal(ticket.Row, "C") <= 0 ? 4.00m : 0m;
    }
}

/// <summary>A ticket costs the base price plus every surcharge that applies.</summary>
public sealed class TicketPricer(IReadOnlyCollection<ISurcharge> surcharges)
{
    public const decimal BasePrice = 12.00m;

    public decimal PriceFor(TicketRequest ticket) => BasePrice + surcharges.Sum(surcharge => surcharge.AmountFor(ticket));
}
```

## Low-value test

```csharp
public class TicketPricerTests
{
    [Fact]
    public void PriceFor_AsksEverySurchargeForItsAmount()
    {
        var ticket = new TicketRequest("B", DayOfWeek.Saturday);
        ISurcharge weekend = Substitute.For<ISurcharge>();
        weekend.AmountFor(ticket).Returns(2.00m);
        ISurcharge premiumRow = Substitute.For<ISurcharge>();
        premiumRow.AmountFor(ticket).Returns(4.00m);
        var sut = new TicketPricer([weekend, premiumRow]);

        sut.PriceFor(ticket);

        weekend.Received(1).AmountFor(ticket);
        premiumRow.Received(1).AmountFor(ticket);
    }
}
```

## Diagnosis

- **Resistance to refactoring: fails.** The test checks that the pricer asks each surcharge exactly once. That is a conversation between domain classes — an implementation detail (ch5 §5.3.2, pp. 110–111). Skip a surcharge early for a free ticket, cache amounts, or fold the surcharges into a table, and it fails with prices unchanged.
- **Protection against regressions: none.** The price is never looked at. Return the base price, or multiply instead of add, and the test passes. The substitutes are stubs (they return data), and it asserts interactions with them (ch5 §5.1.3, pp. 96–97).
- It is the weakest style used where the strongest one is available: the code has no side effects at all (ch6 §6.2.4, pp. 127–128).

## Khorikov-style test

```csharp
public class TicketPricerTests
{
    [Fact]
    public void A_premium_row_seat_on_a_Saturday_costs_the_base_price_plus_both_surcharges()
    {
        TicketPricer sut = CreatePricer();

        decimal price = sut.PriceFor(new TicketRequest(Row: "B", Day: DayOfWeek.Saturday));

        price.ShouldBe(18.00m);
    }

    [Fact]
    public void A_premium_row_seat_on_a_weekday_carries_only_the_premium_surcharge()
    {
        TicketPricer sut = CreatePricer();

        decimal price = sut.PriceFor(new TicketRequest(Row: "C", Day: DayOfWeek.Tuesday));

        price.ShouldBe(16.00m);
    }

    [Fact]
    public void A_standard_seat_on_a_weekday_costs_the_base_price()
    {
        TicketPricer sut = CreatePricer();

        decimal price = sut.PriceFor(new TicketRequest(Row: "D", Day: DayOfWeek.Tuesday));

        price.ShouldBe(12.00m);
    }

    private static TicketPricer CreatePricer() => new([new WeekendSurcharge(), new PremiumRowSurcharge()]);
}
```

## Why it is better

- Output-based: input in, value out, compared with a literal from the price list (12.00 + 2.00 + 4.00 = 18.00). This style couples to nothing but the method's signature and gives the shortest tests (ch6 §6.2, pp. 124–128).
- The real surcharge rules run, so the tests protect the rules and their combination — the unit of behavior — not one class in isolation (ch2 §2.3.1, p. 34).
- An existing interface is not a reason to mock: `ISurcharge` is in-process, so decision tree 2 says use the real implementations.
