# Projects API (v1)

Public API for partner integrations. About 25 integrators (time trackers, invoicing tools, BI connectors) have
called v1 since March 2024 using their own HTTP clients. Our own web app uses v1 too.

## Compatibility policy

v1 gets no breaking changes. Anything breaking goes into a v2, announced at least 12 months before v1 is turned off.

## Conventions

- Ids are server-generated strings: `prj_` plus 12 random characters.
- Lists page with `maxPageSize` (default 25, max 200) and `pageToken`; the response has `results` and
  `nextPageToken`, which is empty on the last page. Tokens are opaque and expire after an hour.
- `PATCH` takes a JSON body where a missing or null property means "leave unchanged".
- `POST /v1/projects` accepts an optional `requestId`; a retry with the same id returns the project created the first time.
- Errors are RFC 9457 problem details.

## Deleting projects

`DELETE /v1/projects/{projectId}` permanently removes the project and returns `204`. Several integrators call it
when one of their customers asks for their data to be erased.
