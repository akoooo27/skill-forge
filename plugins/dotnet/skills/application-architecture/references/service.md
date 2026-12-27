# Inside one independently deployed service

**Direct support** [B1] [B5] [B6] [B8] [H1] [X3] [X4]. Preserve ownership behind stable interfaces, bound retries, distinguish transient failure and design for repeated effects. An event can carry a useful fact or force a callback. Both payload size and dependency cost matter.

## Derived message handling

Start at the **first** boundary that can repeat. If the client retries the original request, it may allocate a different local ID before the worker ever runs. In that case bind a client-stable business key to the original intent under a uniqueness constraint at acceptance. If none exists, explain the missing contract. Reuse the committed outcome on replay. If the only repeated work is dispatch, scope the fix to that dispatch. Leave optional effects out of the durable path unless loss matters. Validate amounts before arithmetic. A negative decrement can add stock even under a correct concurrency predicate.

For one pending action per object, first consider claiming the existing pending row. It can serve as the durable obligation if it retains the original inputs. Add a separate delivery record only when needed, for example when editing the object would lose a committed payload or more than one independent action must survive.

Draw the smallest path that can honor the delivery contract. For a simple consumer this might be `broker adapter → apply allocation → local table`. A second transport can call the same operation. Keep acknowledgement objects, HTTP status codes and vendor retry exceptions at the edges. Translate to business outcomes. Do not copy every upstream model into the rule. Check which fields are authoritative, when a change takes effect and what older events mean.

1. **Admit.** Check envelope, tenant, contract version, identity and permitted transition. Identify the logical operation separately from a transport attempt. If two messages can mean one purchase, a message ID alone is insufficient. Define how long replays are possible and retain the identity through that window.
2. **Decide and commit.** In the same local transaction as the business effect, claim the scoped operation key under a unique constraint, bind it to normalized intent and store the outcome. On a competing insert, roll back the loser and read the committed winner. Return the prior outcome on equivalent replay. Reject or quarantine conflicting reuse. Check versions or sequence if ordering matters. Dedupe alone will not reject a stale update with a new ID.
3. **Acknowledge.** Only after a durable outcome or recoverable obligation exists. Acknowledge a duplicate only when its disposition is known. Route malformed or permanently rejected work according to the caller contract. A crash after commit can still lead to redelivery. Verify restart against the real persistence mechanism.
4. **Cross an external boundary.** If losing a follow-up matters, persist pending work in the same commit. A worker claims bounded work, opens a scope per unit when using scoped dependencies, calls with a stable provider key and records confirmation. Multiple workers need exclusive claims with recovery from abandoned claims or safe equivalent retries. A timeout after submission is unknown. Look up the result or repeat only under a verified idempotency contract. If neither exists, stop automatic submission and reconcile.
5. **Operate the outcome.** Show pending versus complete to the caller. Limit retry time and attempts against a deadline. Keep unresolved items inspectable with owner, operation identity, age, last failure and a safe replay path. Test restart before and after submission, concurrent duplicates, permanent refusal and a lost acknowledgement. An alert without a way to resolve the work leaves the workflow incomplete.

When moving from another sender, follow the [exclusive routing sequence](migration.md#move-an-external-effect). For each durable identity check who is allowed to send during the switch and rollback. Worker deduplication alone leaves the previous path exposed.

### Shutdown with work in flight

Stop accepting work on host cancellation. For a cancellable job, link its deadline to the host stopping token and pass the linked token to every cancellable operation. Treat interruption after sending as an unknown outcome. Preserve the operation identity on redelivery. Never acknowledge incomplete work as successful.

Bound transient retries by count and elapsed time. Include the next delay, call, persistence and acknowledgement in the remaining lease budget. Renew while ownership is valid or defer to another delivery before exceeding that budget. On permanent refusal or exhaustion record the reason and follow the queue's terminal policy. A failed attempt that still requires recovery needs an owner.

### Verify each independent change

In a proposal with multiple changes, give each its own acceptance check and allow time for both. A database upgrade rehearsal cannot test delivery. Delay the provider beyond the client timeout, let it accept the original request, lose the reply and start recovery. Verify the caller's immediate result, the unresolved state, the identity on each retry and the actual number of downstream effects after restart. When the provider cannot supply evidence of an outcome, verify that the work stays visible without blind resubmission.

### Recovery when the caller cannot observe the outcome

Use a transition table for integrations that need operator recovery. Adapt the states to the adapter contract and persist the difference between work never sent and work that may already have taken effect.

| Observation | Durable outcome | Next allowed action |
|---|---|---|
| Intent committed | Ready | Claim and mark in flight before sending. |
| Reply missing or in-flight claim expired | Unknown | Reconcile by stable identity. Repeat only under verified replay protection. |
| Processing confirmed | Waiting with status locator | Poll safely. Map final success and refusal below. If tracking expires unresolved, reconcile. |
| Confirmed success | Complete with receipt | No resubmission. Record late conflicting evidence for review. |
| Confirmed refusal without effect | Rejected with reason | Correct under the provider's rules and preserve attempt history. |
| Safe retries exhausted | Needs attention | Owner reconciles against provider evidence before further changes. |

Give a concrete schedule. For example, retry after 5, 15 and 40 seconds, for 60 seconds of waiting plus four bounded calls. Respect a longer server delay, then check the remaining budget before sending. Persist the key with the first intent. Start its lifetime at the earliest possible acceptance. A corrected business action requires authorization from its owner. State a specific alert threshold and the action it triggers.

Choose an explicit attempt or age limit within the safe window. For example, if protection lasts a week and manual review needs two days, stop automatic submission by day five at the latest. Leave additional margin for closed hours and in-flight work. Check the deadline again after backoff. State the assumed time origin and adjust the limit to actual availability.

When planning a live rollout of a new external effect, start with a limited set of real requests after testing recovery with a controlled adapter. Trace operation ID, attempt key, submission time, provider receipt and final state together. Measure oldest unresolved age and count conflicts between receipts. Set an alert threshold early enough for a named owner to act before the safe retry window ends. Stop claiming new work on missing receipts or unexplained duplicates, preserve pending work and reconcile with the provider. Expand only after the owner can account for the original batch. If a value needs correction, distinguish changed intent from a retry of the first request.

For focused code reviews, stop at the smallest change that restores the contract. If safe automatic replay and status lookup already cover the documented failures, a manual recovery process needs a separate reason.

Treat a retry deadline as a business decision. Stop automatic attempts early enough for the owner to investigate before protection expires. Show the operator the original intent, all attempts and receipts, and a way to record a verified outcome. A changed payload must not silently become a second business action. For a confirmed refusal, check whether correction under the same identity is supported. If a new attempt key is necessary, require evidence that the prior attempt had no effect and link both attempts to the original action. Escalate unresolved cases without resubmission.

## Test a proposed boundary before committing to a provider

Use a controlled adapter and a real local store to test assumptions. Keep the provider checks separate. These are original experiments for the derived workflow.

| Experiment | Expected local evidence | Still verify with the provider |
|---|---|---|
| Release two consumers together on the same intent. Delay the winner and expire its claim. | One durable obligation. A late worker cannot overwrite the new owner's result. No independent second effect. | Scope and retention of keys under genuinely simultaneous calls, including distinct transport deliveries. |
| Have the adapter record an effect then drop its reply. Stop the worker before the local completion write. Reopen the store and redeliver. | The same receipt is recovered without a second effect, or work remains visibly unresolved without a blind retry. | Lookup consistency, safe retry window and what a missing result actually means. |
| Commit locally then stop before acknowledgement. Deliver the same intent again and then reuse the key with a different payload. | The first replay returns the recorded outcome. Changed intent is rejected without altering it. | Ack deadline, redelivery and poison-message disposition. |

If the entire effect fits one conditional update and replay is harmless, keep it synchronous and omit outbox, separate inbox and worker. Transport isolation alone doesn't require four projects. [Dispatch](examples/Dispatch/Guide.md) uses one application assembly and a single-writer file store for a bounded batch.
