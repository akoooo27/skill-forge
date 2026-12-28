# Classify the failure before retrying

Use two independent questions. Could the failure clear soon? Could any attempt have applied the operation? A transient failure can leave an irreversible outcome. Combine the evidence below with the [operation gate](operation-safety.md). Separate an origin's reply from a gateway's synthetic response.

| Evidence at the consumer | Interpretation and action |
|---|---|
| Local validation, admission rejection, open circuit | No dispatch **by that attempt**. Fail quickly. Thundering retries bypass protection. Check for earlier sends. |
| DNS failure | A confirmed first lookup failure before connection rules out a send on that path. Compare resolver errors, names, recent service moves, proxy resolution and pooled addresses. A typo or missing record needs repair. |
| Connect refused, no route, connect timeout | May be a rollout or saturated listener. Prove the phase with connection traces. Check proxy, stale connections and prior attempts. Bound connection establishment. |
| TLS handshake, certificate, trust, protocol | Inspect hostname, expiry, trust chain, clock, client certificate and deployed endpoint. Do not disable validation. Repeating a persistent configuration failure burns capacity. |
| Reset, EOF, socket write failure, HTTP stream reset | Bytes can have crossed the network. Check how much was sent, idle reuse and peer logs. Only rely on a protocol guarantee of non-processing when actually established. |
| Slow headers, trickling body, local timeout | The server may still be working. Separate pool wait, connect, header and body timings. Apply the remaining deadline. Escalating timeouts under saturation can exhaust more resources. |
| Caller cancellation or shutdown | Stop retries, waits and reads. Propagate cancellation. Record an outstanding write independently if dispatch may have started. |
| 408 | The responder timed out waiting for the request. Inspect intermediaries and upload progress. Retry only when safe and reconstructible. |
| 429 | Identify the quota owner, reset and scope. Honor [Retry-After](budgets.md), throttle that partition and consider deferral. One tenant's quota need not trip the whole service's breaker. |
| 500 | An intermittent server failure or deterministic bug, possibly after commit. Check provider codes and recurrence by operation. |
| 502, 504 | A gateway received a bad response or timed out upstream. Neither proves the origin rolled back. |
| 503 | Maintenance, overload or no healthy upstream. Check explicit delay and spare capacity. Shed traffic during widespread overload. |
| 400, 404, 409, 412, 422, 501 | Usually input, resource, state, precondition, business rejection or unsupported operation. Fix, re-read or reconcile. Handle documented exceptions such as temporary visibility lag with bounded polling. |
| 401, 403 | Verify credentials, audience, scopes and policy. A single coordinated token refresh can be appropriate for proven expiry if replay is safe. Prevent refresh loops. |
| 2xx with invalid body, truncation, malformed JSON, unexpected media type, application error or 202 | Inspect size, schema, status envelope and completion semantics. A parse failure after a payment can hide success. A permanent mismatch needs repair. Track asynchronous acceptance to completion. |

## When the status arrives but the body fails

Establish the provider's **completion rule** before deciding what was lost.

- If the provider guarantees a final decision in the status alone, preserve it. Use `SendAsync` with `ResponseHeadersRead`, record the decision and dispose the response. Fetch an optional receipt separately if needed. With default buffering a truncated receipt can throw before the caller sees the final status.
- If the decision is in the body, bound and validate that body under the original deadline. A 2xx with a missing decision leaves a write unresolved. Query by the original intent or reconcile. Never infer success from the status in this contract.
- If the reply only acknowledges acceptance, record the tracking reference and follow the provider's status protocol. If that reference was lost too, use the original merchant reference and escalate when necessary.

The [local server tests](examples/Tests/TransportTests.cs) exercise the first rule. The fictional provider's 201 and 402 meanings do not transfer to other APIs.

Apply the same reasoning to reconciliation. A JSON helper can deserialize a matching row from a 202 or 206. Acceptance or a fragment cannot establish a complete settlement report. Inspect the status and representation before parsing, then check finality, pagination, scope and conflicting matches. The [example lookup](examples/Clients/SettlementReports.cs) requires one complete 200 report. A different API might require a terminal state field or a verified final page. Keep an inconclusive result pending and restrict follow-up to bounded lookup or manual investigation.

## Diagnosing .NET exceptions

In modern .NET inspect `HttpRequestException.HttpRequestError`, nullable `StatusCode`, inner exceptions, token state and phase together. A status exception from `EnsureSuccessStatusCode()` differs from a failed connection. A managed cancellation type alone cannot identify its owner. Distinguish [deadline sources](budgets.md) before adjusting retry or breaker predicates. If a handler saw 200 and the body failed later, it may have recorded success. Measure the caller's actual result too.
