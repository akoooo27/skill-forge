# Can the operation be repeated?

Start at the last irreversible effect. Draw two histories that look identical to the client. In one the network drops a charge before it arrives. In the other the processor settles it and drops the reply. Both can end in the same exception. A new submission fixes only the first history and can double the second. Identify what evidence separates them.

## Method semantics and provider behavior

HTTP **safe** means the requested semantics are read-only. Logging can still happen. **Idempotent** means multiple identical requests have the same intended effect as one. Responses can differ. A method can be idempotent and unsafe. **Business idempotency** includes the effects that matter to the application, such as a single debit, hold or notification. A provider can implement that through a state transition or through **deduplication**, recognizing repeated attempts at one intent. **Duplicate tolerance** accepts a cost, for example an extra cache warm-up. It needs explicit business approval.

| Method | HTTP starting point | Consumer check |
|---|---|---|
| GET, HEAD | Safe and idempotent | Confirm genuine reads. A legacy GET that triggers a transfer needs write safeguards. Discard partial results before restarting a read. |
| PUT | Idempotent replacement, unsafe | Repeating a known representation might overwrite a newer version or fire a webhook twice. Preserve preconditions. Inspect a 412 after a lost reply. |
| DELETE | Idempotent removal, unsafe | A later 404 may be consistent with success. Check identity reuse, audit side effects, refunds and whether absence proves the required outcome. |
| POST | No general idempotency guarantee | Separate query-like POSTs from creates, sends and charges. Require evidence for repeatability. |
| PATCH | No general idempotency guarantee | Setting an absolute field differs from incrementing or appending. Check version guards, history and side effects. |

[RFC 9110 §§9.2.1–2 and PATCH](source-map.md#protocol) establish the starting point. A client **should not** auto-retry a non-idempotent method without knowledge of idempotent semantics or evidence the first application never happened. Proxies have a stricter prohibition. HTTP also advises against automatically retrying a failed automatic retry. Start with zero or one retry. Justify departures explicitly against provider rules, reliability gain, extra load and time.

## Decision table

Every repeat also requires replayable content, useful remaining time, spare capacity and a transient condition. Consider **all previous attempts**, including proxies and worker replays.

| Operation and observation | Evidence | Permitted next action |
|---|---|---|
| Catalog GET, intermittent 503 | Real read, no body, capacity available | One delayed retry if allowed. Respect any server delay. Then return unavailable or approved stale data. |
| Create order, connection failure | Trace proves no send on any path, no earlier ambiguous attempt | A fresh bounded send may be safe once the transport problem clears. A generic exception is insufficient evidence. |
| Charge or refund, timeout, 502, reset or corrupt receipt | No documented duplicate protection | Stop. Keep pending confirmation and reconcile by the original reference. Never infer decline. |
| Same charge, lost reply | Provider atomically coalesces this exact key and payload in the same scope, still within retention | Query first if useful, or repeat with the same key under the contract. Stop on conflict, in-progress, expiry or exhaustion. |
| Reserve stock by increment, timeout | Version precondition prevents a second increment but a competing writer can also change version | Read reservation by intent. A version mismatch alone cannot identify the winner. |
| Send notification, provider accepted but receipt missing | No deduplication, recipients could act twice | Check delivery status. Resend only under an explicit duplicate-tolerance policy. Distinguish acceptance from delivery. |
| Upload, transient error | One-shot body or bytes already emitted to a caller | Stop transparent replay. Use a documented resumable protocol or reconstruct safely from a bounded source. |
| Any operation, definite validation failure or caller cancellation | More attempts cannot repair the input or serve this caller | Return the error or propagate cancellation. Preserve unresolved writes for independent follow-up. |

## Stable identity across real failure boundaries

1. **Before I/O**, allocate one opaque ID for the intent. Persist the provider key, merchant reference, operation, merchant/account, target, immutable payload or reconstruction data and conservative replay cutoff with the pending record. Protect these as business data. Two equal refunds can be distinct intents. A body hash, trace ID, process-local counter or new GUID per send cannot identify the intent reliably.
2. Prove the contract. Check the exact header or body field, required formatting, scope across accounts, operations and regions, retention origin and resets, and what a duplicate returns. Does it cache errors, serialize concurrent requests or return an in-progress response? What if a provider crashes between the effect and recording the key? A header accepted or echoed by an API proves nothing about duplicate protection.
3. Claim dispatch atomically so concurrent workers and redeliveries converge. After a crash either side of send, recover the **same** record. Persist the observed failure class separately from the business result. A pending row, elapsed lease or dead worker cannot distinguish a lost reply from a conflict, receipt failure or provider still processing. Default to lookup. If the contract permits a particular failure to trigger replay, require its durable evidence and consume that permission atomically with the next claim. See the [restart exercise](examples/Drills.md#restart-a-payment-worker). A local lock, outbox or message inbox alone cannot close the gap between remote commit and local recording. Require the provider to cover overlapping attempts, including a slow original, before allowing ambiguous replay.
4. Reuse key and business bytes across transport retries, manual recovery and process restarts. Regenerate expiring credentials according to the signing contract. If the provider compares bytes, persist the permitted request bytes before dispatch. A new serializer can change ordering, whitespace or defaults without changing the intended amount. Verify integrity and agreement with the stored intent before claiming a replay. If exact recovery is impossible, use lookup only. Never mint a new key just to clear a conflict.
5. Suppose the key lasts 24 hours from first use and a job can reappear in 36 hours. Persist a conservative cutoff before dispatch with margin for clock skew, transit and processing. Require the **next attempt** to finish inside it. At 36 hours only reconcile. Never assume a hit extends retention. Keep local records through the full recovery horizon.
6. **Resolve** via authoritative lookup, verified callback or settlement report matched on reference, merchant, amount and currency. A stale duplicate receipt may confirm the original operation without describing today's state. A recent 404 on an eventually consistent index cannot exclude an in-flight write. Require definitive evidence of non-application before a new unprotected submission. On uncertainty, hold fulfillment, present pending confirmation, assign an owner, bound polling and escalate aged cases to manual review. Apply final transitions once. Do not automatically refund an unverified charge.

Treat the [lookup response](failures.md#when-the-status-arrives-but-the-body-fails) as a second contract. Verify authority, finality, completeness and identity before releasing goods. If recovery data cannot be retained safely, use an approved tokenized representation or prohibit replay. Never store credentials or raw card data in a retry journal.

A cache of **completed** requests may leave a gap while the first is in flight. Worker death cannot rule out that remote work. Freeze further sends, even with a live key, if the provider cannot coalesce overlapping requests. Persist the switch to reconciliation before starting the lookup.

A regional outage does not widen a key's scope. If the original region timed out after a possible commit, a second region with independent deduplication can execute the same key again. A lagging negative lookup there cannot clear the original intent. Hold it pending, reconcile against the original authority and permit keyed replay only inside the proven scope and remaining window.

For the two charge paths see [Payments.cs](examples/Clients/Payments.cs) and [the commit-before-loss tests](examples/Tests/PaymentTests.cs). The [restart drill](examples/Drills.md#restart-a-payment-worker) exercises the same consumer with a durable claim. For transport evidence see [failure classification](failures.md).
