# Dispatch a van load

One depot accepts dispatch requests for a departure with twelve spaces. The depot must retain each accepted request through a process restart. A courier may accept a collection and lose the response. The caller can wait for confirmation. Reject excess demand immediately.

**Original application of [B6], [B8], [X2], [X3] and [H1]** from the [map](../../source-map.md). The endpoint and worker are adapters. `Ledger` serializes the capacity check, identity check and replacement of a local snapshot. One immutable request row represents the allocation, duplicate record and pending obligation. `Relay` calls an interchangeable courier outside the lock. The courier simulator keeps a separate file. The recovery test throws after provider acceptance, reopens both stores and verifies that the original receipt survives. Repeating the same key with other inputs fails.

## Try it

In this directory run `dotnet test Dispatch.Tests`. For the service, start with a fresh temporary state directory.

```sh
DispatchDirectory="$(mktemp -d)" dotnet run --project Dispatch -- --urls http://127.0.0.1:5087
```

From a second shell send a request and read the outcome after a worker tick.

```sh
curl -i http://127.0.0.1:5087/dispatches -H 'Content-Type: application/json' \
  -d '{"id":"c1591b37-aef6-444f-9f77-49f5f365ba77","crates":7,"destination":"Bay 4"}'
sleep 3
curl http://127.0.0.1:5087/dispatches/c1591b37-aef6-444f-9f77-49f5f365ba77
```

Look for 202 and a non-null receipt on the read. Repeat for the same receipt. Change quantity under that ID for 409, or submit another seven crates under a different ID for 422.

## Limits

The worker retries unresolved timeouts every tick. The tests simulate a transient fault. A real provider needs deadlines, escalation and verified key retention. The example assumes one process, one worker, a filesystem with atomic same-directory replacement, a trusted local caller and a tiny bounded set. Power loss, competing processes, authentication and permanent provider failure are outside the demonstration. A real concurrent deployment needs a transactional store. A synchronous call without pending state would be shorter but could lose the obligation on restart. Separate inbox, outbox and broker infrastructure would add work without improving this single-writer demonstration.
