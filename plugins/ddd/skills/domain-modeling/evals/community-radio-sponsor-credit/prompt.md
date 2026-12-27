A community radio station's sponsorship model mutates a slot when it is cancelled. If a booked slot is cancelled more than 24 hours before its scheduled UTC instant, the station owes a credit equal to the price captured at booking. Exactly 24 hours before the slot, or any later time, earns no credit. Refund credit is recorded in a local ledger and there is no external payment or delivery. The original booking price and scheduled time remain reportable after cancellation. Existing cancelled records may be read with unambiguous previously issued credits from that ledger. A repeat request returns the recorded result even when retried after the cutoff. Assume requests may race. Propose a refactor, with compact pseudocode if helpful, and explain how reads of older cancellations fit.

```text
cancel(booking, now):
    booking.status = 'cancelled'
    if booking.airAt - now >= hours(24):
        account.credit(booking.sponsorId, currentRate(booking.slotType))
        booking.price = 0
    booking.airAt = null
    save(booking)
```

Answer in at most 360 words.
