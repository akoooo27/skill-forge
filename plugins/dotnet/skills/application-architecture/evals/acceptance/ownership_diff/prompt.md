# Diff review: who owns the rule?

Review this diff for ownership and dependency direction. The product rule is “a customer may reserve at most three active seats.” The current `SeatReservation` aggregate owns reservation state; `Customer` stores profile data. The diff moves the limit check into a controller and adds a repository query. Explain the boundary risk and suggest a narrow alternative. Keep under 400 words. No edits or external research.

```diff
 public async Task<IActionResult> Reserve(Guid customerId, Guid seatId)
 {
+    var count = await _reservations.CountActiveForCustomer(customerId);
+    if (count >= 3) return Conflict();
+    var customer = await _customers.Get(customerId);
+    var seat = await _seats.Get(seatId);
+    await _reservations.Add(new SeatReservation(customer, seat));
+    await _unitOfWork.SaveChangesAsync();
     return Ok();
 }
```

Assume requests can run concurrently and no database constraint is currently shown. Address what this diff does and what additional guarantee would be needed; do not invent framework behavior.
