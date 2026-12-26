# Incident procedure for a failed message

Begin read-only. Leave listeners and queue contents unchanged. For a triage-only request give evidence and decision gates, omit mutation commands. State what is known, what is still at risk and the smallest observation that would resolve it. If a side effect may already have succeeded, reconcile it with the system of record before considering another attempt.

## Reconstruct one timeline

1. Record producer, service version, tenant, UTC range, business operation, envelope ID, correlation and causation, contract alias and original destination. Follow the producer commit, pending outgoing row, broker confirmation, actual binding and receiving endpoint. Keep bodies, credentials, exception text and stack traces out of tickets.
2. Verify **two separate settings** on the deployed endpoint, even when the incident report names a mode. Confirm the listener mode (inline, buffered or durable) against actual acknowledgment timing. Check dead-letter storage independently for the intended failure destination. Trace the effective [failure policy](failures.md), attempts, rejection or requeue, inbox commit, handler writes, cascades and external acceptance.
3. Locate the surviving copy. Check broker ready, in-flight, delayed, lock and dead-letter state alongside incoming, outgoing, scheduled, handled, archived and replayable records. Include other tenant databases, schemas and old deployment instances. Check move failures, expiry and cleanup. A missing row, a handled inbox entry or a drained queue alone cannot prove business success.

## Which destination?

Inspect the endpoint's effective `DeadLetterStorage` or diagnostic descriptor where available. `Durable` points to Wolverine storage, `Native` to the broker, and `NativeWithRecovery` indicates a bridge. For a bridge, verify coverage, forwarding and the final stored record **by envelope ID**. Starting a recovery listener can consume existing backlog. A buffered native move can fall back to the database after failed sends, or discard without a store. A durable dead-letter interceptor or write failure can schedule the original body for execution again. Check for automatic re-execution before intervening.

| Path | Evidence to seek |
|---|---|
| Local durable or database destination | Correct store and schema, usually a `wolverine_dead_letters` table for relational stores. Inspect ID, receive URI, tenant, failure time, replay and archive status. A null store is no recovery plan. |
| RabbitMQ | Check queue arguments, policies, DLX bindings, vhost and actual DLQ. Inline rejection can yield broker death headers. A durable inbox can still use a **native** DLQ via a new publish. Verify delivery mode, surviving body, queue durability and restart behavior separately. A durable queue can lose a transient copy. |
| Azure Service Bus | Inspect the source queue or subscription dead-letter subqueue versus a separately configured managed queue for buffered or durable processing. Check lock loss, delivery count, reason and recovery coverage. |
| SQS | Check source visibility and redrive policy as well as Wolverine's copy/delete path. Near the size limit a copy can have `dead-letter-body-dropped`. Do not replay a missing payload. |
| Log or stream transport | Inspect topic, partition, group, committed offset, retry topics and broker retention. Resetting a cursor can repeat unrelated successful work. |

In a 7.4.3 RabbitMQ classic-queue test a durable-inbox failure produced a delivery-mode-1 native copy that vanished across broker restart. The inline rejected persistent original survived. A separate listener with native dead lettering disabled and working PostgreSQL storage retained its failures in the database. A recovery listener sharing the inbox store consumed two native letters but wrote only the inline ID. The durable-inbox ID already had a Handled row, despite a recovery log. Check every target ID before trusting the bridge. These are configuration-specific observations. Test the intended topology before changing production declarations.

## Choose the recovery source

**For normal failure handling and replay**, test the retained message in its existing store. Verify that it survives restart, correct the fault in isolation and check one business effect after replay. Skip backup procedures for this path.

**Only when a retention change would leave a backup as the sole recovery source**, require proof of independent recovery. A configured dead-letter exchange alone cannot establish a second copy. Check [transfer failures](delivery.md) and settlement. In isolation, fail a known message, preserve the proposed copy and make the original store unavailable. Restore and replay that same ID from the copy alone in a compatible clean host. Reconcile prior effects and verify one business result and an untouched control. Keep the original retention until the replacement covers the longest correction delay plus recovery time, including payload references, keys and metadata.

## Inspect without mutating

For a **known** ID that should still be unmarked on 7.4.3 use the appropriate `IMessageStore` and its `DeadLetters`. This fragment assumes a verified single-tenant store and a cancellation token.

```csharp
using Wolverine.Persistence.Durability.DeadLetterManagement;

if (id == Guid.Empty) throw new ArgumentException(nameof(id));
var selection = new DeadLetterEnvelopeQuery(new[] { id }) { PageNumber = 1, Replayable = false };
var page = await store.DeadLetters.QueryAsync(selection, ct);
if (page.TotalCount != 1 || page.Envelopes.Single().Id != id)
    throw new InvalidOperationException("Unexpected selection");
```

Compare the replay ID and destination with existing inbox identity and retention. A reused ID may be suppressed while a new ID can bypass suppression. Test that behavior without changing IDs to force delivery. Check stored endpoint, actual tenant ownership, archive and replay status separately. `TenantId` can select a database and can be ignored by a single-database store. It is **not authorization**. Verify provider capabilities. For group diagnosis distinguish sent time from failure time. Check `RangeOn` and `FailedAt` support, including old rows. V7 normally expires newly persisted dead letters after ten days unless overridden, including by a delivery deadline. Check actual expiry, restored defaults, archive retention and cleanup jobs. Monitor time left to investigate.

## Decide whether an effect can run again

Reconcile each effect with its system of record. Use the tenant and business operation key across all attempts, including new envelope IDs.

| Observed outcome | Permitted next step |
|---|---|
| Accepted | Preserve the effect. Recover only missing work through a path proven to skip it. |
| Pending, ambiguous or conflicting | Hold. Resolve the uncertainty with the provider before another submission. |
| Definitively absent | Rule out in-flight and competing attempts. Even a first successful retry can lose its reply. Require duplicate protection before recovery. |

For **any** path that can charge, notify or otherwise repeat a side effect, verify [atomic deduplication](consistency.md#duplicate-and-recovery-tests) for concurrent submissions, lost replies and the entire recovery window. If the original key has expired, stop until a safe alternative is proven.

## Gate every mutation

For incident answers include the actual mode, policy and acknowledgment, committed effects, where the copy lives, who authorizes intervention and what gets audited. Prefer the decision over an inventory of APIs.

- Prove the fix in isolation. Replay the same operation twice and count business effects independently. Test a lost response after the first acceptance.
- Obtain explicit authorization for environment, operation, store or queue, tenant, **nonempty exact IDs**, expected count and stop conditions. Capture an access-controlled audit record and recovery plan. Re-read immediately before acting. Reject ambiguous scope, changed counts, concurrent recovery, expired payload references or missing bodies. **An empty ID filter can match everything. Paging limits reads, not mutations.**
- Only for an approved Wolverine-store canary, use the version's supported operation such as `ReplayMatchingAsync` with the verified selection. Check the affected count if reported. Marking a record merely makes it eligible for the durability agent. Observe pickup, retries, final business effect and disposition of untouched records. A replay can reset attempts. For a native broker prove the selected method can isolate that exact ID without consuming other records. Otherwise stop.
- Stop on count mismatch, repeated fault, saturation, unexpected routing or duplicate effect. Audit the authorization, exact selection, action, counts and outcome. Decide separately on any further batch. Editing with `EditAndReplayAsync` also requests replay. Explicit IDs can include archived records even for discard. Verify the archive scope. Restore, discard, purge and retention changes each need separate authorization. Do not use an unfiltered CLI action, ad hoc SQL update or public admin endpoint as a shortcut.

[Evidence and official guides](sources.md#failure-and-recovery)
