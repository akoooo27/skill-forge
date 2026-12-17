# Agreements API

Stores customer agreements (contract terms) while lawyers negotiate them.

Clients:
- The legal team's web app (ours, deployed separately from this API).
- SignFlow, an external e-signature provider. Their integration reads agreements through this API and
  is updated by their team on their own schedule.

Conventions: routes under /v1, string ids ("agr_..."), camelCase JSON, lists use
maxPageSize / pageToken / nextPageToken, updates are PATCH with nullable fields (null = unchanged).
