---
name: wolverinefx
description: Use for WolverineFx .NET integration, code review and incidents, including design questions from supplied snippets. Covers handler discovery, middleware, authorization, Wolverine.Http, generated code, sagas, transports, retries, dead letters and duplicate effects. Check provider atomicity and key retention before claiming retry safety. Skip these files entirely for generic messaging, unrelated .NET tasks and other frameworks.
---

# WolverineFx

Confirm scope from the request or application. Installed skills, their examples and search hits inside them do not identify the application's stack. Keep framework-neutral explanations free of Wolverine-specific advice.

Answer the operation the developer asked about. For a specific defect, give the cause, smallest fix and a direct check. Stop there. Keep unrelated setup, optional dependencies and hypothetical follow-on faults out of the answer. For an incident locate the message and any committed effects before proposing a change. Keep reviews read-only unless asked to implement.

## Find the boundary

1. Read applicable project instructions. Identify the executable host, target framework and **resolved** Wolverine packages, including extensions. Check SDK pins, central versions, locks and project references. A version in a shared props file alone proves neither installation nor use.
2. Follow one actual request or message from entry point through dispatch, validation, authorization, handler discovery, DI scope and persistence to its observable effect. Inspect tests, analyzer rules, conditional publish targets, deployment profile and startup wiring. Stop investigating when the evidence answers the question.
3. Name the completion condition. Before acknowledging or advancing a checkpoint, prove the required effect or durable handoff. Check both loss and duplication. Compare the actual caller identity and middleware on each entry path. Preserve the existing architecture. Say when a direct call or existing dispatcher already meets the need.
4. Match guidance to the installed version. Examples here target **7.4.3**. For another version, a disagreement or an unfamiliar feature use [source and version checks](references/sources.md). Start with one official page or a matching section of the LLM guide. Never assume the current website describes an older binary.

## Read by task

Open one reference first. Read another only for an unresolved dependency or a distinct part of the request.

| Need | Reference |
|---|---|
| Package selection, compatibility or a less common integration | [Package families](references/packages.md) |
| New host, existing architecture, shared kernel, worker, DI or Aspire | [Integration](references/integration.md) |
| Commands, queries, routing, missing handlers, validation or cascades | [Dispatch](references/dispatch.md) |
| Razor Pages, controllers, Wolverine HTTP, gRPC or identity flows | [Request boundaries](references/requests.md) |
| Local queues, brokers, wire formats, concurrency or backpressure | [Delivery](references/delivery.md) |
| EF Core, transaction ownership, inbox, outbox or duplicates | [Consistency](references/consistency.md) |
| Marten, other stores, sagas, scheduling or tenancy | [State and time](references/state.md) |
| Exceptions, attempts, cooldown, poison messages or send failures | [Failure policies](references/failures.md) |
| Locate, inspect, retain or recover a dead letter | [Incident procedure](references/recovery.md) |
| Code generation, startup, upgrades, testing or production diagnostics | [Build and operate](references/operations.md) |

## Deliver and verify

Implement one slice in the existing host or infrastructure extension. Preserve conditional builds, public type rules, scoped DI and migration conventions. Before injecting a dependency into a handler, check [generated access and factories](references/dispatch.md#generated-dependencies). When the choice is open, compare reliability, compatibility, maintenance, testability and cost. Name the deciding constraint.

For code changes, establish the baseline, build the affected host and run the relevant tests. Exercise the real dispatch path in isolation. Check response, business state and message disposition separately. For durability, inject failure at commit and delivery boundaries, restart against retained state and check for duplicates. Distinguish observed behavior from expected behavior and list any checks still blocked.

Use synthetic payloads and isolated dependencies. Never infer exactly-once effects from delivery. An external idempotency key alone proves nothing about concurrency, scope or retention. Verify the provider's contract across the entire retry window, including lost responses, or reconcile before retrying. Require explicit scoped authorization before replay, deletion, provisioning or any other live mutation. If the original effect is uncertain, keep recovery read-only.
