The reviewer proposes either removing the explicit snapshot transaction because READ_COMMITTED_SNAPSHOT is ON,
or changing AsSplitQuery to AsSingleQuery and removing the transaction entirely.

SQL Server 2019 has ALLOW_SNAPSHOT_ISOLATION ON and READ_COMMITTED_SNAPSHOT ON.
The EF provider is configured with EnableRetryOnFailure. Return data only after the transaction callback
succeeds. The DbContext comes from a request factory and is neither shared nor used for writes.
The contract is one internally consistent database view per page. Each page may reflect a fresh view.
Pages are keyed by their last account PK and omit accounts added behind the cursor by design.
The read service runs at 120 concurrent exports. Total reader peak working-set ceiling is 2.0 GB.
Current validated fixture uses 300 accounts per page where high-fanout accounts have 140 invoices and 130
credits, each modeled as siblings, and some pages are mostly high-fanout. At p99 the current service is under
its latency SLO and below the working-set ceiling. AsSingleQuery with the given Includes was measured in the
same fixture at 3.4 GB and crossed the latency SLO. The index on child AccountId is already present.
Changing the output contract or replacing the projection is outside the current review request.
