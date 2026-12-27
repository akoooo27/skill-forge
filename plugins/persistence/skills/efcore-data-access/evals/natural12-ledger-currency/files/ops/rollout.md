SQL Server 2022, 90 million LedgerEntry rows, with inserts continuously from the API and settlement worker.
Both currently omit CurrencyCode. The worker deploy can trail the API deploy by four days, and either
process may roll back to its pre-release binary within 24 hours of its own deploy. The business cannot
pause posting. Planned schema operations must be tested against production scale with lock monitoring.

A settlement route's currency is immutable. A currency change creates a new route with a different ID.
Historical rows reference the route used when booked. The ledger audit prohibits guessing a currency or
changing an existing booked amount. The release adds currency to ledger API reads as well as writes.
For a short transition the API is allowed to derive the displayed value from the settlement route.
