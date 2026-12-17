# Customers API (v1)

Internal service that owns customer records. It is not exposed outside the company network.

## Who calls it

Six internal teams call v1. Each team owns its own repo and release schedule:

| Team | Client | Releases |
|---|---|---|
| Billing | invoice runner (C#) | weekly |
| Support | support console (TypeScript) | daily |
| Mobile | mobile BFF (Kotlin), plus app builds in the stores that cache customer JSON | every two weeks; old app builds stay installed for months |
| Marketing | CRM sync job (Python) | monthly |
| Data | nightly warehouse export, which maps JSON fields to warehouse columns | quarterly schema changes |
| Risk | fraud scoring service (Go) | weekly |

## Conventions

- Routes start with `/v1/`.
- Lists use `maxPageSize` and `pageToken`.
- JSON is camelCase. Enums are serialized as numbers.
