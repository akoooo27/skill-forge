# Workspace API (v1)

Used by our web app and by the public partner SDK (about 120 companies script their workspace with it).
v1 must stay backward compatible.

## Conventions

- Ids are server-generated strings with a type prefix (`usr_`, `team_`).
- Lists page with `maxPageSize` and `pageToken`; responses have `results` and `nextPageToken` (empty on the last page).
- `PATCH` bodies: a missing or null property means "leave unchanged".
- State changes are custom methods with a colon, e.g. `POST /v1/teams/{teamId}:archive`.
- Errors are RFC 9457 problem details.
