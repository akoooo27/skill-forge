# 12 — Asserting the current (buggy) output vs asserting the requirement and reporting the mismatch

**Contents:** [Scenario](#scenario) · [Low-value test](#low-value-test) · [Diagnosis](#diagnosis) · [Khorikov-style tests](#khorikov-style-tests) · [Suspected production bugs](#suspected-production-bugs) · [Why it is better](#why-it-is-better) · [If no requirement covers the case](#if-no-requirement-covers-the-case)

The reporting procedure in this example is **beyond the book**: Khorikov says expected values must not come from the system under test (ch11 §11.3, pp. 264–266) and that tests are written black-box from requirements (ch4 §4.5.2, pp. 89–90); what to do when a requirement-based test then fails is this skill's rule, derived from protection against regressions and from the developer's instruction not to change production code.

## Scenario

Price list: *children under 12 pay the child price (8.00); everyone else pays 12.00.*

```csharp
/// <summary>Price list rule: children under 12 pay the child price.</summary>
public static class TicketPrices
{
    public const decimal Adult = 12.00m;
    public const decimal Child = 8.00m;

    public static decimal PriceForAge(int age) => age <= 12 ? Child : Adult;
}
```

## Low-value test

```csharp
public class TicketPricesTests
{
    // Written by running the code and copying what it returned.
    [Fact]
    public void PriceForAge_Age12_ReturnsChildPrice()
    {
        decimal price = TicketPrices.PriceForAge(12);

        price.ShouldBe(8.00m);
    }
}
```

## Diagnosis

- **Protection against regressions: negative.** The test was derived from the code, so it certifies the defect: a twelve-year-old is not "under 12". It will fail on the day someone fixes the bug and pass until then.
- It usually arrives one of two ways: the expected value was copied from a first run, or a correct test failed and its expectation was edited to make it green. Both replace the requirement with the implementation as the source of truth.

## Khorikov-style tests

```csharp
public class TicketPricesTests
{
    [Fact]
    public void An_eleven_year_old_pays_the_child_price()
    {
        decimal price = TicketPrices.PriceForAge(11);

        price.ShouldBe(8.00m);
    }

    // Requirement (price list): "children under 12 pay the child price", so a twelve-year-old is an adult.
    // This test fails against the current code, which returns 8.00. It stays as written; the mismatch is reported.
    [Fact]
    public void A_twelve_year_old_pays_the_adult_price()
    {
        decimal price = TicketPrices.PriceForAge(12);

        price.ShouldBe(12.00m);
    }
}
```

The second test **fails** against the current code. It stays exactly as written — not skipped, not loosened — and production code is not touched. The report carries the finding:

```markdown
## Suspected production bugs
1. **A twelve-year-old is charged the child price.**
   - Requirement: price list — "children under 12 pay the child price" (docs/price-list.md).
   - Expected: `PriceForAge(12)` = 12.00. Actual: 8.00.
   - Failing test: `TicketPricesTests.A_twelve_year_old_pays_the_adult_price`.
   - Likely cause: `age <= 12` in `TicketPrices.PriceForAge`; proposed fix `age < 12`. Not applied.
   - Whether to fix the code, change the rule, or skip the test meanwhile is your decision.
```

## Why it is better

- The expected values come from the requirement, on both sides of the boundary (11 and 12; testing both sides is beyond the book — `unit-testing.md` §8).
- The suite now says something true: the system does not do what the price list says.
- The developer keeps the decisions that are theirs: fix the code, correct the requirement, or quarantine the test.

## If no requirement covers the case

Had the price list said nothing about twelve-year-olds, there would be no bug to report and no value to assert. List the question under *Ambiguous requirements* ("Is a twelve-year-old a child? The code says yes."). Only if a safety net is needed before someone changes the code, add a test named and reported as a characterization test — never an ordinary-looking one.
