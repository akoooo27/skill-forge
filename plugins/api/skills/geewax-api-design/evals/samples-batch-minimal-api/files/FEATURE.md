# LIMS-57: rack check-in from the instrument gateway

When a rack of tubes arrives, the gateway scans it (up to 96 tubes) and today makes one GET per tube, then one
PATCH per tube to set `status` to `received`. On a full rack that is 192 calls and takes too long on the bench
network.

The gateway needs:

1. Fetch all the samples on a rack by id in one call. It maps the results back to rack positions (A1..H12).
2. Mark all the samples on a rack `received` in one call (it may also set `notes` per tube). If any tube on the
   rack fails, for example an unknown id or a sample that is already `discarded`, then **no** tube should change:
   the tech re-scans the whole rack after fixing the problem, so a half-applied rack is worse than nothing.

Add these to the API.
