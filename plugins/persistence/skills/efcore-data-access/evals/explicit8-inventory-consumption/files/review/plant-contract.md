# MFG-471
Production runs SQL Server 2022 at read committed with READ_COMMITTED_SNAPSHOT enabled. This handler uses the default provider execution strategy with no automatic retries. The endpoint derives the plant ID from the authenticated factory identity. Each plant may use the same component ID. The SQL primary key and nonnegative check in the model are already deployed.

Consumption changes one bin row. This command does not create an audit event or an order movement. Missing and insufficient bins intentionally share the same result. Any caller retry after an unknown outcome is outside this change and is a new consumption according to the existing API contract.

Use a bin with 10 units and two independently submitted requests for 7 units each as the review scenario. The other plant's same component ID has 30 units.
