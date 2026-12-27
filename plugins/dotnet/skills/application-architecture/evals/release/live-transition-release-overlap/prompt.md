# Case: Live transition — two side effects under release overlap

Write a plan of no more than 400 words for a live transition. State the order of operations, safety gates, rollback or forward-recovery behavior, and the evidence needed to advance. Use only the supplied facts; do not assume a maintenance window or additional capacity.

**Situation**
A .NET service currently writes account status to a single SQL table and emits a nightly CSV to a partner. The target design moves status ownership to a new `Accounts` service and changes the partner feed to a signed JSON endpoint. Production must keep accepting account updates throughout the transition. The current release is already in production; one more normal release is scheduled in 48 hours, and the partner can accept either feed format for at most 30 minutes during a mutually scheduled overlap. The partner has not yet confirmed a specific overlap time. A downstream reconciliation job reads the SQL table directly today and has no replacement contract.

**Constraints and evidence**
- SQL writes and HTTP delivery are separate side effects; neither system participates in a shared transaction.
- A repeated update with the same account ID and version is safe at the target service. The partner endpoint accepts an idempotency key.
- CSV generation has no replay facility today. The partner retains received files for 30 days.
- No load or rollback drill has been run for the target service.

Describe a transition that handles both the ownership move and partner format change. Explicitly identify what blocks the cutover and how the direct-table reader is dealt with.
