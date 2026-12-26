---
name: wolverinefx
description: Use when the request or affected .NET project identifies WolverineFx, Wolverine.Http or Wolverine as the library under review. Skip this directory entirely for framework-neutral messaging (queues, pub/sub, fanout, competing consumers), EF Core mapping and unrelated frameworks.
---

# WolverineFx

Use the request or the executable project's dependencies to establish scope. Installed examples and search hits in this directory do not establish that an app uses Wolverine.

- **Feasibility** — Give the verdict, the binding constraint and what stays in place. If asked for a first slice, name one suitable operation and its prerequisite. End there.
- **Defect** — Connect the observation to the cause, give the smallest change and show a check that fails before and passes after. End with that check.
- **Incident** — Locate the message and committed effects. State what remains unknown and what evidence permits the next action. Keep reviews and triage read-only.
- **Implementation** — Read project instructions. Trace one path in the executable host. Preserve its architecture, public API, caller identity, validation, DI scope and conditional builds. Reuse an existing dispatcher or direct call when it already meets the requirement.

## Choose the first reference

Start with one guide. Read the relevant section, then decide if a specific question remains. Skip unrelated guides even if they mention the same package.

| Task | Guide |
|---|---|
| Package selection or framework compatibility | [Compatibility](references/packages.md) |
| New host, worker, Aspire or existing architecture | [Integration](references/integration.md) |
| Missing handler, invocation, routing, middleware or DI | [Dispatch](references/dispatch.md) |
| HTTP return types, Razor Pages, identity or gRPC | [Requests](references/requests.md) |
| Wolverine listener, transport or local endpoint configuration | [Delivery](references/delivery.md) |
| Wolverine EF Core transactions, inbox, outbox and duplicates | [Transactions and external effects](references/consistency.md) |
| Sagas, schedules, tenants or Marten | [State](references/state.md) |
| Retries, cooldown, unknown messages or send errors | [Failure policies](references/failures.md) |
| Dead letters and replay decisions | [Recovery](references/recovery.md) |
| Static generation, deployment or diagnostics | [Operations](references/operations.md) |
| Native AOT publish | [Artifact constraints](references/native-aot.md) |

## Establish the guarantee

Use the supplied version for snippet questions. In a repository check the host SDK, target framework and resolved packages, including extensions. Central pins alone cannot establish use. Examples target **7.4.3**. For version differences or uncertainty consult [matching sources](references/sources.md).

For a single-owner command, test missing and extra routes. Verify durable acceptance separately from completion. Advance a checkpoint only on the required result or committed handoff. On worker paths prove the authorized identity and tenant.

After a code change build the affected host and exercise the real path. Distinguish observed results from proposed checks. Use isolated infrastructure and synthetic data. External retries need verified atomic deduplication across concurrent submissions and the full recovery window, or reconciliation. Keep unknown outcomes on hold. Require explicit scoped authorization for live changes, including replay and provisioning.
