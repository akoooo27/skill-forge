A tool library requires renewals to extend an open, unexpired loan by exactly seven days from its current due instant. At now == due_at renewal is already forbidden. A loan can be renewed at most once, even when two service instances receive the request simultaneously. Returning a loan and renewing it must be serialized against the same stored loan row. The database supports row locks and conditional atomic updates. All instants are UTC. Review this pseudocode and show a corrected write path.

loan = db.get(loan_id)
if now > loan.due_at or loan.renewals > 1: reject()
loan.due_at = now + days(7)
loan.renewals += 1
db.save(loan)
