# Depot admin API

Backend for our own admin web app (the only client today; it is deployed separately from this API).
Routes live under /v1/tenants/{tenantId}/..., ids are short strings, JSON is camelCase.

## Next task: warehouses

Each tenant manages its warehouses in the admin app: list them, look one up, add one, rename one or
change its address or timezone, and remove one that has closed.

A warehouse has a name, a short code (unique within the tenant, for example "BER-1"), a postal address
and an IANA timezone. A tenant can have at most 12 warehouses; this is a hard contractual limit that
the business will not raise. Closed warehouses are gone for good: no one needs to see or restore them.
