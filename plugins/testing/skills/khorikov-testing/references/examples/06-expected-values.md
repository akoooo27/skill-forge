# 06 — Expected value from the production formula vs a literal from the requirement

**Contents:** [Scenario](#scenario) · [Low-value test](#low-value-test) · [Diagnosis](#diagnosis) · [Khorikov-style test](#khorikov-style-test) · [Why it is better](#why-it-is-better)

## Scenario

Requirement: *orders of 8 or more tickets get 15% off; totals are rounded to the nearest cent, halves rounded up.*

```csharp
/// <summary>
/// Group discount: orders of 8 or more tickets get 15% off.
/// Totals are rounded to the nearest cent, halves rounded up.
/// </summary>
public static class OrderPricing
{
    public static decimal TotalFor(int ticketCount, decimal unitPrice)
    {
        decimal subtotal = ticketCount * unitPrice;
        decimal discountRate = ticketCount >= 8 ? 0.15m : 0m;

        return Math.Round(subtotal * (1 - discountRate), 2, MidpointRounding.AwayFromZero);
    }
}
```

## Low-value test

```csharp
public class OrderPricingTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(20)]
    public void TotalFor_ReturnsCorrectTotal(int ticketCount)
    {
        decimal unitPrice = 12.00m;
        decimal subtotal = ticketCount * unitPrice;
        decimal discountRate = ticketCount >= 8 ? 0.15m : 0m;
        decimal expected = Math.Round(subtotal * (1 - discountRate), 2, MidpointRounding.AwayFromZero);

        decimal total = OrderPricing.TotalFor(ticketCount, unitPrice);

        total.ShouldBe(expected);
    }
}
```

## Diagnosis

- **Protection against regressions: none where it matters.** The test repeats the production algorithm. If the algorithm is wrong (`> 8`, 0.25, wrong rounding mode) and someone "fixes the test" by copying the new formula — which is what happens to such tests — both agree and the test passes. This is leaking domain knowledge into the test (ch11 §11.3, pp. 264–266).
- **Resistance to refactoring: poor.** The test is a second copy of the implementation; it cannot tell a legitimate failure from a false alarm.
- The data rows never hit a half-cent case, so the rounding rule is not tested at all, and one generic name hides four different facts (ch3 §3.5, pp. 58–60).

## Khorikov-style test

```csharp
public class OrderPricingTests
{
    [Fact]
    public void Seven_tickets_cost_seven_times_the_ticket_price()
    {
        decimal total = OrderPricing.TotalFor(ticketCount: 7, unitPrice: 12.00m);

        total.ShouldBe(84.00m);
    }

    [Fact]
    public void An_order_of_exactly_eight_tickets_gets_fifteen_percent_off()
    {
        decimal total = OrderPricing.TotalFor(ticketCount: 8, unitPrice: 12.00m);

        total.ShouldBe(81.60m);
    }

    [Fact]
    public void A_discounted_total_that_ends_in_half_a_cent_is_rounded_up()
    {
        decimal total = OrderPricing.TotalFor(ticketCount: 9, unitPrice: 10.10m);

        total.ShouldBe(77.27m);
    }
}
```

## Why it is better

- Each expected value is worked out by hand from the requirement and written as a literal: 7 × 12.00 = 84.00; 8 × 12.00 = 96.00, less 15% = 81.60; 9 × 10.10 = 90.90, less 15% = 77.265 → 77.27.
- The boundary is tested on both sides (7 and 8), and the rounding rule has its own case chosen to land on half a cent.
- The names say which rule each test protects. A parameterized test would also do for the two boundary rows; the rounding case deserves its own name.
