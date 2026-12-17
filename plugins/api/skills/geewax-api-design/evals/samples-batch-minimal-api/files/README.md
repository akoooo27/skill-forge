# LIMS API (v1)

The laboratory information system's HTTP API. Three internal teams call it, and each deploys on its own schedule:

- the **instrument gateway** (runs on the bench PCs next to the rack scanners),
- the **lab-tech web app**,
- the **reporting service**.

## Conventions

- Ids are server-generated strings: `smp_` plus 10 random base32 characters.
- Samples live under a lab: `/v1/labs/{labId}/samples/{sampleId}`.
- Lists page with `maxPageSize` and `pageToken`; the response has `results` and `nextPageToken` (empty on the last page).
- Updates are `PATCH` with a JSON body where a missing or null property means "leave unchanged".
- Errors are RFC 9457 problem details.
