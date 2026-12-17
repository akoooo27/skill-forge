# Billing API (v1)

Callers: the finance web app (deployed with its own release train) and two accounting-software partners who
integrate against v1. v1 stays backward compatible.

## Conventions

- Ids are server-generated strings (`inv_...`).
- Amounts are integers in minor units (cents) next to an ISO 4217 `currency`.
- Lists page with `maxPageSize` and `pageToken`; responses have `results` and `nextPageToken`.
- `PATCH` bodies: a missing or null property means "leave unchanged".
- Errors are RFC 9457 problem details.
- Our generated client libraries retry automatically on timeouts and 5xx responses.
