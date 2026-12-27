A merchant with 780,000 payouts has 3.1 million delivery attempts. The first request takes
26 seconds or times out. The captured SQL has MerchantId in its WHERE and a LEFT JOIN to
delivery_attempt, with no completion-time predicates or LIMIT.

In a captured page, the last two rows are payout 6802 and 6801 with the exact same timestamp
as payout 6800. Payout 6800 has two successful attempts. Page one uses the final row timestamp
as its outgoing cursor. Page two fails to return payout 6800. Timestamps are persisted to
microsecond precision and exact values are available in the API encoder.

Contract: merchant identity is authenticated, date inputs are UTC and use [from, to), there
are at most 100 delivered payouts per page, at least one successful attempt marks delivery,
and each payout appears once. Newest completion time first, with higher payout IDs first for
ties. Cursor tokens are opaque and may be revised this release. Support can ask clients with
old tokens to restart paging. Incident reproduction uses a static dataset.
