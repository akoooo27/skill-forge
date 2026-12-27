# Run sheet contract

The page is printed as a contemporaneous record of the departure schedule, stop assignments and dispatcher memos. Within one response these must reflect one committed database snapshot. Page offsets are evaluated separately on each request, so changes between page requests are expected. The service accepts authorized yard IDs and validated nonnegative offsets from the API layer. Departure groups often have multiple runs leaving at the same time. The business tie-breaker is increasing run ID.

Runtime: EF Core and Npgsql provider 8.0.8, PostgreSQL 16, Npgsql retries enabled. The default PostgreSQL READ COMMITTED isolation level can provide a different snapshot for each SQL statement, including inside an explicit transaction. A PostgreSQL REPEATABLE READ transaction establishes its snapshot on the first query and reuses it for subsequent queries. EF's paged split query below obtains the parents for each collection via independently executed statement shapes. Run IDs are primary keys. Each attempt runs from the same immutable request inputs.

At the busiest yards, runs commonly have 28 stops and 14 memos. The current implementation has a p95 of 64 ms. The teammate's proposal was motivated by line count. There is no latency target driving the change.
