# Ledger API

Public REST API for our fintech partners (about 40 external integrators). Partners build against the
published OpenAPI document and upgrade on their own schedule, so the v1 contract must stay stable.

Conventions:
- Resource-oriented routes under /v1, string ids ("acc_..."), camelCase JSON.
- Lists use maxPageSize / pageToken / nextPageToken.
- Errors are ProblemDetails with a machine-readable "code" extension.
