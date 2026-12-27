# Integrate one operation

Find the running project and entry point in the solution. Read nearby handlers and one test before designing a second path. Check project instructions, editor settings, build props, central package pins, transitive references and host-specific overrides. Draw just enough of the existing flow to answer three questions.

- **Who needs a result?** Follow the controller, PageModel, endpoint, subscriber or hosted service into dispatch. Record what success promises, how errors surface and whether cancellation may abandon work.
- **Who owns state?** Identify the scoped services, actual connection, transaction, save hooks, event drain, durable log and acknowledgement. Locate the first irreversible effect.
- **What runs where?** Identify service and worker processes, replicas, network and deployment boundaries. Find the actual queue, database, credentials source, provisioning owner and test substitutes.

## Decide where to change code

| Existing shape | First seam to investigate |
|---|---|
| Small service, layered application, Minimal API or worker | Leave a single straightforward call alone. For an actual dispatch need, add a public handler near the feature and configure its existing executable host. |
| Vertical slices or modular monolith | Keep slice contracts with the owning module. Choose participating assemblies explicitly. Avoid blanket scanning, duplicate registrations and accidentally subscribing another module. |
| Clean Architecture or shared kernel | Respect project reference tests. Keep domain events and libraries framework-independent where they already are. Adapt an existing dispatcher at the host or infrastructure edge only when it conveys useful semantics. |
| Existing mediator or command pipeline | Trace authorization, validation, transaction behavior and response mapping. Pilot a separate operation or one downstream handoff. Preserve each behavior exactly once. Do not send the same command down both paths. |
| Microservices | Trace producer log, wire contract and existing receiver acknowledgement. Change one side with a contract fixture, a rollback plan and one active owner per effect. An additional outbox can duplicate publication. |

A remote broker earns its cost when independent processes need delivery across their boundary. If the only requirement is a local result, compare direct execution and local invocation. If accepted work must survive exit, identify the durable owner before returning success. A local durable queue can suffice within a service. A wrapper that merely renames every bus method adds little.

## Check the host before adding a handler

- Read project-specific analyzer rules and conditional publish targets. If CA1515 requires internal types, check the existing path exceptions. Use a documented, narrowly scoped exception only where public access is required. Keep internal entities and contexts behind an existing public service contract where possible. Do not widen an identity model just to inject it.
- For an individual handler use the generic inclusion overload for non-static types when the project enforces CA2263. When piloting in a host with other handler conventions, inspect the graph for accidental discovery. In a **new** Wolverine registration, `opts.Discovery.DisableConventionalDiscovery();` plus [explicit type inclusion](dispatch.md) can isolate the pilot. Never disable discovery under existing handlers without an inventory.
- Check [generated dependencies](dispatch.md#generated-dependencies) for factories, internal services and Aspire contexts. Inject a specific accessible service. Avoid an internal handler constructor or a handler parameter of type `IServiceProvider`. Build and execute the path under the [deployment profile](operations.md). A successful startup can precede a first-request failure.

## Composition on 7.4.3

For a new net10.0 or net11.0 SDK Web host with `WolverineFx` and `WolverineFx.RuntimeCompilation` in Development, this is a complete local example. See [generation](operations.md) before publishing.

```csharp
using JasperFx;
using Wolverine;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseWolverine();
var app = builder.Build();
app.MapGet("/bins/{id:int}", (int id, IMessageBus bus, CancellationToken ct) =>
    bus.InvokeAsync<BinView>(new FindBin(id), ct));
return await app.RunJasperFxCommands(args);

public record FindBin(int Id);
public record BinView(int Id);
public static class FindBinHandler
{
    public static BinView Handle(FindBin query) => new(query.Id);
}
```

For a Generic Host with `Host.CreateApplicationBuilder(args)` use `builder.UseWolverine(opts => { })` before building. With an existing service collection use `services.AddWolverine(opts => { })`. Choose a single registration. Keep existing lifecycle and command dispatch unless changing it is part of the task. A library helper can shift the inferred application assembly. Confirm [discovery](dispatch.md).

Inject the scoped bus at the request boundary. In a singleton worker create an async service scope per operation, resolve `IMessageBus` from that scope and await work before disposal. In handlers prefer the current message context or returned cascades when outgoing work belongs to this execution. Never cache context, scoped data or an EF session across messages. Verify scope identity for tenant, user and transaction state. A nested handler can resolve fresh services.

**Aspire.** Distinguish AppHost resources and references from service registration. Inspect ServiceDefaults first. Pass the actual connection name to the executing service, validate startup order and readiness, and assign one schema owner. Avoid eager network calls during generation and design-time discovery. Preserve the same handler graph. Test a service restart against an isolated retained volume and check probes as well as actual progress.

[Evidence and official guides](sources.md#host-and-handlers)
