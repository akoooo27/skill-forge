# Find the failure stage

Record the effective version, profile, endpoint, mode and overrides. Separate **handler attempts** from broker delivery count, client retries, sender retries, scheduled messages and operator replays. A timeout after an external call is an unknown outcome.

## Before the handler

- No local route or unexpected remote request? Inspect [discovery and routing](dispatch.md). A successful publish may have no destination.
- No broker acceptance? Inspect outgoing records, connectivity, topology, authorization, confirms, unbound routes, sender retry and circuit state. A handler exception rule cannot repair a publish that never arrived.
- Broker delivery with zero handler calls? Check wire type name, alias, version, content type, headers, serializer, payload reference, expiry and receiver logs. On 7.4.3 an **unknown name** normally logs and discards. Check custom missing-handler actions and `opts.UnknownMessageBehavior = UnknownMessageBehavior.DeadLetterQueue;` for future messages. Verify a real destination before relying on that opt-in. Changing it cannot restore discarded work.
- Missing type information or malformed known JSON can enter the failure path before handler attempts. In a 7.4.3 receive probe both moved to error handling at attempt zero. A decode failure and a known contract without a handler require separate evidence. Quarantine safely and test the original redacted wire shape in isolation.

## During handling

Inspect the generated chain and rule registrations in order, including handler-specific rules, attributes, broad matches, global policies and middleware. For queued execution, applicable local rules precede inherited rules. A matching rule that exhausts its slots normally selects error handling. Do not add up all matching policies. A transport action can decline an envelope. Check for application catches and `OnException` hooks that swallow failures before policies. A successful `OnCommitFailed` hook can complete the message with compensating work and no dead letter (sagas and actors from 7.4.1). Check terminal exceptions, discard rules, saga compensation and any extra fault publications.

A 7.4.3 example inside the options callback, with `using Wolverine.ErrorHandling;`

```csharp
opts.Policies.OnException<TransientInventoryException>()
    .RetryWithCooldown(TimeSpan.FromMilliseconds(100),
                       TimeSpan.FromMilliseconds(200));
opts.Policies.OnException<InvalidInventoryException>().MoveToErrorQueue();
```

For an ordinary queued handler that keeps throwing the first exception, expect calls 1, 2 and 3, then the error path. The second exception parks immediately. A generic unconfigured exception in a clean host failed once. Verify the actual policy and transport. Do not infer three retries from a default maximum property.

| Action | Operational consequence |
|---|---|
| `RetryTimes(2)` | Two further immediate calls. Limit to short transient faults. |
| `RetryWithCooldown(...)` | Inline delay per slot holds execution capacity and can exceed the caller or broker deadline. |
| `ScheduleRetry(...)` | Defer to a later execution. Inspect scheduling owner, due time, poll lag, persistence and ordering. |
| Requeue or pause | Check transport support, delivery identity, lock or visibility, attempt accounting and other messages affected. Requeue can create a hot loop. |
| Discard or move to error queue | A discard is terminal. A move is only recoverable if a surviving copy exists. Inspect failed moves too. |

Local **InvokeAsync** normally applies immediate and cooldown retries and lets the final exception reach the caller. It does not automatically turn a request into delayed work or a durable dead letter. In 7.4.3 the inline search can skip a non-inline rule and find a later retry. Explicit custom actions and HTTP error mapping need separate inspection. A queued failure can instead exhaust its policy and go to the [endpoint's destination](recovery.md).

## After the handler

Verify persistence, outgoing flush, response serialization and acknowledgement independently. Record effects per attempt, including those outside the transaction. A retried chain can repeat earlier work. Avoid stacking retry layers. Bound total elapsed time and concurrency, pause or isolate a failing dependency and alert on oldest pending age, error rate, exhausted attempts and stalled listeners. Inspect exception headers and fault events for sensitive information before exposing them.

[Evidence and official guides](sources.md#failure-and-recovery)
