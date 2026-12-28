---
name: dotnet-http-resilience
description: Use when building, reviewing, testing or diagnosing outbound .NET or C# HTTP calls. Covers HttpClient, IHttpClientFactory, AddStandardResilienceHandler, Polly, Aspire defaults, SDK retries, 429 Retry-After, 503, timeout budgets, circuit breakers, HTTP/2 queueing and stalled ResponseHeadersRead downloads. Use for lost payment replies and duplicate writes. Skip inbound API design and message redelivery alone.
---

# .NET HTTP resilience

Lead with what the caller can safely do next. **A retry that returns 200 can still charge twice.** Trace one operation across attempts and restarts. Use the smallest sufficient protection, including a single timeout or no change.

## Decide before configuring

1. What can commit before a reply is lost? Identify final evidence for both submission and lookup. A pending report cannot confirm settlement, even with a matching reference. If a write may have committed, keep it **unknown**, block fresh submission and identify who reconciles it.
2. Require proof of repeatability and replayable content across retries, restarts and upgrades. Check identity, payload, scope across regions, concurrency and remaining retention. A client-generated header alone proves nothing. Persist the evidence permitting recovery separately from the pending outcome.
3. Trace registration, SDK, intermediaries and workflow. Classify the failure, multiply attempts across owners and check spare capacity. Count admission, delays, body processing and local work against the remaining deadline. Stop when another useful attempt cannot fit. For streaming, bound the queue and hold capacity through disposal.
4. Specify exhaustion behavior and a signal or fault test that would disprove the recommendation.

Inspect code, configuration, contracts, telemetry and tests first. Ask only about gaps that change the decision. State assumptions and the safe interim action.

## Match the task

- **Design** — Explain the operation, failure, duplicate risk, time and load arithmetic, decision, alternative, recovery and signals.
- **Implement** — Check target framework, resolved packages, inherited handlers, identity and cancellation. Preserve host conventions. Build and test the narrowest change. Report verification gaps.
- **Review** — Stay read-only. Rank evidenced findings by impact with location, trigger, consequence, correction and test. Preserve adequate protections.
- **Troubleshoot** — Keep production read-only unless explicitly authorized. Distinguish observations from hypotheses. Give a competing explanation, discriminating check and recovery signal.

## Read only what the task needs

| Question | Guide |
|---|---|
| Could a write repeat or a response be lost? | [Safety and identity](references/operation-safety.md) · [Failures](references/failures.md) |
| Can another attempt fit? Who owns it? | [Deadlines and retry budgets](references/budgets.md) |
| Which client, SDK, handler order, reload or version? | [.NET implementation](references/dotnet.md) · [Lifetime and streaming](references/lifetime.md) |
| How to isolate, break, degrade or hedge? | [Containment](references/containment.md) |
| How to diagnose, measure or review? | [Operations](references/operations.md) |
| How to test restarts, scale-out or interrupted transfers? | [Testing](references/testing.md) · [Examples](references/examples/Guide.md) · [Drills](references/examples/Drills.md) |
| What supports a claim? | [Source map](references/source-map.md) |

Solve the consumer side. Name guarantees needed from adjacent systems. Leave provider contracts to `api:geewax-api-design`, topology to `architecture:system-design`, application structure to `dotnet:application-architecture`, message delivery to `messaging:wolverinefx` and general test design to `testing:khorikov-testing`. No companion skill is required.
