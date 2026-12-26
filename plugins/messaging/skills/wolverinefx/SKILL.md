---
name: wolverinefx
description: Integrate, diagnose or review Wolverine in .NET only when the request or affected project identifies WolverineFx, Wolverine.Http or Wolverine. Skip framework-neutral messaging questions, standalone EF Core work and other frameworks.
---

# WolverineFx

Ignore hits inside this skill when identifying the application's stack. If the user forbids commands, work from the supplied text and describe checks without executing them.

- **Feasibility** — Give the verdict, constraint and what stays in place. If asked for a first slice, name one operation and its prerequisite. End there.
- **Defect** — Explain the cause and the smallest fix. Give a check on the corrected path. For an uncertain cause, state what would disprove it.
- **Incident** — Keep triage read-only. Verify deployed listener mode, settlement and dead-letter destination separately. Reconcile message IDs with committed effects. Queue counts cannot prove that a second copy exists. Before retiring a recovery source, prove replay of the same ID from its replacement alone.
- **Implementation** — Read project instructions. Trace one path in the executable host. Preserve its architecture, public API, caller identity, validation, DI scope and conditional builds. Reuse a suitable dispatcher or direct call.

## Choose the first reference

For read-only questions, consult the relevant local guide when permitted. Open another only for an unresolved question.

| Task | Guide |
|---|---|
| Package selection or framework compatibility | [Compatibility](references/packages.md) |
| New host, worker, Aspire or existing architecture | [Integration](references/integration.md) |
| Missing handler, invocation, routing, middleware or DI | [Dispatch](references/dispatch.md) |
| HTTP return types, Razor Pages, identity or gRPC | [Requests](references/requests.md) |
| Wolverine listener, transport or local endpoint configuration | [Delivery](references/delivery.md) |
| Wolverine EF Core transactions, inbox, outbox and duplicates | [Transactions and external effects](references/consistency.md) |
| Sagas, schedules, tenants, projections or Marten | [State](references/state.md) |
| Retries, cooldown, unknown messages or send errors | [Failure policies](references/failures.md) |
| Dead letters and replay decisions | [Recovery](references/recovery.md) |
| Static generation, deployment or diagnostics | [Operations](references/operations.md) |
| Native AOT publish | [Artifact constraints](references/native-aot.md) |

## Establish the guarantee

Use the supplied version for snippets. In a repository verify the host SDK, target framework and resolved packages including extensions. The examples use **WolverineFx 7.4.3**, whose core package targets `net10.0` and `net11.0`. Check [compatibility](references/packages.md#compatibility-traps) before suggesting installation. For other versions or uncertainty consult [matching sources](references/sources.md).

DI resolution alone cannot prove discovery. Check the chain for the exact message type. Preserve required replies with `InvokeAsync<T>`. In 7.4.3 an unrouted `PublishAsync` can succeed. `SendAsync` throws with zero routes and can deliver to several. Test missing and extra routes for single-owner commands.

Advance a checkpoint only on the required result or committed handoff. On worker paths prove the authorized identity and tenant. For stale projections compare committed revisions with cache reads, including delayed refills and the same ID in another tenant.

After a code change build the affected host and exercise the real path. Distinguish observed results from proposed checks. Use isolated infrastructure and synthetic data. External retries need verified atomic deduplication across concurrent submissions and the full recovery window, or reconciliation. Keep unknown outcomes on hold. Require explicit scoped authorization for live changes, including replay and provisioning.
