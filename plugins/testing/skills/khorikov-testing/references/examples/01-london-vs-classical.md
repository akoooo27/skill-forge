# 01 — London-style over-mocking vs a classical test

**Contents:** [Scenario](#scenario) · [Low-value test](#low-value-test) · [Diagnosis](#diagnosis) · [Khorikov-style test](#khorikov-style-test) · [Why it is better](#why-it-is-better)

## Scenario

The ticket counter sells seats for a movie. A sale holds the seats in the seat map and issues one ticket per seat; if any seat is already taken, nothing is sold. `SeatMap` is an in-process, mutable collaborator of `TicketCounter`. (`ISeatMap` has one implementation and exists only so tests can replace it — ch8 §8.4.3, pp. 199–200.)

```csharp
public readonly record struct SeatNumber(string Row, int Number);

public sealed record Ticket(string MovieTitle, SeatNumber Seat);

public interface ISeatMap
{
    bool AreFree(IReadOnlyCollection<SeatNumber> seats);

    void Hold(IReadOnlyCollection<SeatNumber> seats);
}

public sealed class SeatMap : ISeatMap
{
    private readonly HashSet<SeatNumber> _held = [];

    public bool AreFree(IReadOnlyCollection<SeatNumber> seats) => !seats.Any(_held.Contains);

    public void Hold(IReadOnlyCollection<SeatNumber> seats) => _held.UnionWith(seats);

    public bool IsHeld(SeatNumber seat) => _held.Contains(seat);
}

public sealed class TicketCounter(string movieTitle)
{
    public static readonly Error SeatTaken = Error.Conflict("Seating.SeatTaken", "At least one seat is already taken.");

    public ErrorOr<IReadOnlyList<Ticket>> Sell(ISeatMap seatMap, IReadOnlyCollection<SeatNumber> seats)
    {
        ArgumentNullException.ThrowIfNull(seatMap);
        ArgumentNullException.ThrowIfNull(seats);

        if (!seatMap.AreFree(seats))
        {
            return SeatTaken;
        }

        seatMap.Hold(seats);
        return seats.Select(seat => new Ticket(movieTitle, seat)).ToList();
    }
}
```

## Low-value test

```csharp
public class TicketCounterTests
{
    [Fact]
    public void Sell_WhenSeatsAreFree_HoldsSeats()
    {
        SeatNumber[] seats = [new("A", 1), new("A", 2)];
        ISeatMap seatMap = Substitute.For<ISeatMap>();
        seatMap.AreFree(seats).Returns(true);
        var sut = new TicketCounter("Dune");

        var result = sut.Sell(seatMap, seats);

        result.IsError.ShouldBeFalse();
        seatMap.Received(1).AreFree(seats);
        seatMap.Received(1).Hold(seats);
    }
}
```

## Diagnosis

- **Resistance to refactoring: fails.** The test dictates *how* the counter works: that it calls `AreFree` once and then `Hold` once. Merge the two into one `TryHold`, or check seats one by one, and the test goes red although every sale still behaves the same. Calls between classes inside the application are implementation details (ch5 §5.3.2–5.3.3, pp. 110–114); isolating the class from its collaborators is the London school's choice and the source of this coupling (ch2 §2.3.4, p. 37).
- **Protection against regressions: weak.** `SeatMap` never runs, the tickets are never checked, and the name says "holds seats" while nothing proves a seat is held.
- It is also a test double with verified calls in a test of domain logic (ch9 §9.2.1, p. 225), and the name embeds the method (ch3 §3.4, pp. 54–58).

## Khorikov-style test

```csharp
public class TicketCounterTests
{
    [Fact]
    public void Selling_free_seats_issues_one_ticket_per_seat_and_holds_the_seats()
    {
        var seatMap = new SeatMap();
        var sut = new TicketCounter("Dune");

        ErrorOr<IReadOnlyList<Ticket>> result = sut.Sell(seatMap, [new SeatNumber("A", 1), new SeatNumber("A", 2)]);

        result.Value.ShouldBe([new Ticket("Dune", new SeatNumber("A", 1)), new Ticket("Dune", new SeatNumber("A", 2))]);
        seatMap.IsHeld(new SeatNumber("A", 1)).ShouldBeTrue();
        seatMap.IsHeld(new SeatNumber("A", 2)).ShouldBeTrue();
    }

    [Fact]
    public void A_sale_that_includes_a_taken_seat_is_rejected_and_holds_nothing()
    {
        SeatMap seatMap = SeatMapWithHeldSeats(new SeatNumber("A", 1));
        var sut = new TicketCounter("Dune");

        ErrorOr<IReadOnlyList<Ticket>> result = sut.Sell(seatMap, [new SeatNumber("A", 1), new SeatNumber("A", 2)]);

        result.FirstError.Code.ShouldBe("Seating.SeatTaken");
        seatMap.IsHeld(new SeatNumber("A", 2)).ShouldBeFalse();
    }

    private static SeatMap SeatMapWithHeldSeats(params SeatNumber[] seats)
    {
        var seatMap = new SeatMap();
        seatMap.Hold(seats);
        return seatMap;
    }
}
```

## Why it is better

- The real `SeatMap` takes part, so the unit of behavior "selling seats" is tested, however many classes implement it (ch2 §2.3.1, p. 34).
- Assertions are on what the client of these classes can observe: the tickets returned and whether a seat is held. Any refactoring that keeps those true keeps the tests green.
- The rejection test names *which* error with a literal code and shows that nothing was held — the invariant, not the call sequence.
- The pre-held seat comes from a private factory method that says what it sets up (ch3 §3.3.3, pp. 52–53).

In a review, also report `ISeatMap`: an interface with a single implementation on a domain class. Do not remove it yourself.
