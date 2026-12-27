# Equipment rentals example

The sample models individually identified equipment units, half-open rental periods, a quote, a deposit charge, and a booking lifecycle. The rules and code are original. The decisions below apply concepts in the [source map](../../source-map.md).

## Decisions

- **B2** keeps allocation, overlap rules, and booking status together around rental behavior. Equipment allocation is per physical unit, so two non-overlapping bookings can use the same unit.
- **B3** treats a booking as the aggregate for one unit and one rental period. The booking owns its state transitions and payment idempotency key.
- **B6** keeps the availability check and reservation write inside one store operation protected by a lock. Payment is outside this local critical section because it is an external side effect.
- **B8** keys payment effects by booking ID and request replays by client request ID. Repeating a charge after an ambiguous reply returns the first result and does not create another effect.
- **X2** is covered by a two-party barrier test that races overlapping bookings for one unit. It asserts one winner and one unavailable result.
- **G3** places booking, recovery, and cancellation writes in explicit application use cases. The host composes those use cases with the store and payment adapter.
- **H1** keeps the domain and ports in `Rentals.Core`. The in-memory store and payment simulator implement those ports, while the console host is the composition root.

The host references Core. The store and payment simulator live in the host assembly. A concrete gateway in Core would couple the rules to a replaceable provider. For a single synchronous local payment workflow the extra port and assembly could cost more than they save.

## Rules in the sample

Rental periods include the start date and exclude the end date. A three day rental from April 10 to April 13 costs three daily rates. The deposit is the configured fraction of rental charge rounded upward to the nearest cent. The sample charges the deposit only.

A reservation blocks the unit while payment is pending or confirmed. A decline frees the unit. An ambiguous payment reply leaves the booking pending and keeps its allocation until recovery checks the same payment key. Cancellation is allowed only while confirmed and at least two calendar days before the start. Cancellation releases the unit. The example does not implement a deposit refund, late return, partial equipment quantities, or maintenance downtime.

The store lock makes check and write atomic only inside this single process. It is not a cross-process or distributed lock and is not a durable transaction. A production implementation needs a database transaction or a conditional write with a uniqueness/exclusion constraint for the unit and time interval. Payment and booking persistence still need an explicit recovery design, such as a durable outbox or reconciliation job. The simulator records the payment effect and can intentionally lose its reply to exercise recovery. It is not a real payment provider.

## Run it

From this directory run

```sh
dotnet run --project Rentals.Host/Rentals.Host.csproj
dotnet test Rentals.Tests/Rentals.Tests.csproj
```

The tests cover pricing, adjacent and overlapping periods, a synchronized allocation race, duplicate request semantics, idempotency key reuse with mismatched input, ambiguous payment recovery, declined payment, and cancellation timing and release.
