The reporting API contract shows the event in its supplied numeric offset and orders each network's events by instant and UUID, with no change in instant-window semantics. Inputs always include a signed offset, may be anywhere in the DateTimeOffset-supported ±14-hour range, and can carry half- or quarter-hour offsets. No IANA zone is present in the signed payload.

The report has these two production reproductions from adjacent devices:
- `2026-11-01T01:20:00-04:00` → `05:20 UTC`
- `2026-11-01T01:20:00-05:00` → `06:20 UTC`

With normalization off, Npgsql 8 rejects nonzero offsets for this column. With normalization on, ingest succeeds and both read back with offset zero. PostgreSQL 16 stores the instant in timestamptz and can render it in a session time zone, which can change per connection. The Npgsql legacy timestamp behavior switch is off. Reports are queried by instant ranges even across repeated local hours.

A short-lived archive of verified signed payloads is keyed by the same event UUID and network ID. Seven years of ledger rows predate the retained archive and have no trustworthy original offset. Data retention requires preserving their exact stored instant, and the API team can add an explicit offset-unavailable indication for older rows. Meter writer instances deploy over a week, and old writers may run after a schema change.
