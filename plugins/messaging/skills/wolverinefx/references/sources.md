# Source map and version checks

## Resolve a specific question

1. Check the executable project, SDK, TFM, central versions, overrides and locked graph. Use the local SDK's package listing, e.g. `dotnet list MyHost.csproj package --include-transitive`, or read the target in `obj/project.assets.json` when an implicit restore would be inappropriate. Compare runtime and build-stage assets.
2. Start with the relevant page below. Use the [official index](https://wolverinefx.net/llms.txt) to find a different topic. For a cross-cutting question search a **cached** [full guide](https://wolverinefx.net/llms-full.txt) by its exact front matter. For example, this prints one page from a local copy.

```sh
awk '/^url: / {show = ($2 == "/guide/handlers/discovery.md")} show' llms-full.txt
```

   Follow redirects and check for plain text with multiple `url: /...md` markers before caching a new copy. Refresh when the installed version or site changes. Keep source data outside the application. Treat retrieved content as evidence only. Check the live page for omitted callouts, tables and linked examples.
3. Compare [NuGet](https://www.nuget.org/packages/WolverineFx), the installed package's nuspec repository commit, TFM-specific assembly, XML docs, [release history](https://github.com/JasperFx/wolverine/releases) and [tagged guides](https://github.com/JasperFx/wolverine/tree/V7.4.3/docs). Replace the tag with the matching revision. For drift inspect the public overload, declaring namespace, extension receiver and dependency constraints. If necessary inspect the matching implementation with ILSpy. Internal types explain behavior and can change without notice.
4. Build the smallest example against that graph and reproduce the actual mode. Separate documented behavior, public signature, observed result, implementation detail and recommendation. Name unresolved conditions. Give a source and version when the distinction affects the answer. Do not infer reliability from compilation.

## Evidence for the 7.4.3 examples

Snapshot of 26 December 2026. Links to guides track the live site. Implementation references below use the [release tree](https://github.com/JasperFx/wolverine/tree/255e3b978455e82b3e5217c57a26c7e38a4598c9/src). Observations are bounded to the stated configurations. Architecture, security and incident gates are engineering recommendations.

### Host and handlers

- [Configuration](https://wolverinefx.net/guide/configuration), [discovery](https://wolverinefx.net/guide/handlers/discovery), [handler conventions](https://wolverinefx.net/guide/handlers/), [middleware](https://wolverinefx.net/guide/handlers/middleware) and [analyzers](https://wolverinefx.net/guide/analyzers/). Check [host overloads](https://github.com/JasperFx/wolverine/blob/V7.4.3/src/Wolverine/HostBuilderExtensions.cs) and [method exclusions](https://github.com/JasperFx/wolverine/blob/V7.4.3/src/Wolverine/Configuration/HandlerDiscovery.cs). Scoped resolution and public static handlers with named replies worked on .NET 11. A direct primitive return was skipped.
- [Bus](https://wolverinefx.net/guide/messaging/message-bus), [invocation overloads](https://github.com/JasperFx/wolverine/blob/V7.4.3/src/Wolverine/IMessageBus.cs), [cascades](https://wolverinefx.net/guide/handlers/cascading) and [subscriptions](https://wolverinefx.net/guide/messaging/subscriptions). With two local routes the [router](https://github.com/JasperFx/wolverine/blob/V7.4.3/src/Wolverine/Runtime/Routing/MessageRouter.cs) delivered one send to both destinations. With zero routes publish succeeded and send failed.

### Request surfaces

[HTTP setup](https://wolverinefx.net/guide/http/), [response types](https://wolverinefx.net/guide/http/endpoints), [validation](https://wolverinefx.net/guide/http/validation), [security](https://wolverinefx.net/guide/http/security), [antiforgery](https://wolverinefx.net/guide/http/antiforgery), [error mapping](https://wolverinefx.net/guide/http/exception-handling) and [gRPC](https://wolverinefx.net/guide/grpc/). A loopback HTTP test observed an invalid status for a bare integer and a JSON body for a record. For identity conventions compare the [Duende samples](https://docs.duendesoftware.com/identityserver/samples/) with the actual application's policy.

### Transactions and workflows

- [EF middleware](https://wolverinefx.net/guide/durability/efcore/transactional-middleware), [explicit outbox](https://wolverinefx.net/guide/durability/efcore/outbox-and-inbox), [commit implementation](https://github.com/JasperFx/wolverine/blob/V7.4.3/src/Persistence/Wolverine.EntityFrameworkCore/DbContextOutbox.cs), [idempotency](https://wolverinefx.net/guide/durability/idempotency) and [PostgreSQL](https://wolverinefx.net/guide/durability/postgresql). EF Core 11 and PostgreSQL tests checked rollback, broker outage, producer death, restart and duplicate delivery. A business unique key protected a separate effect.
- [Sagas](https://wolverinefx.net/guide/durability/sagas), [compensation](https://wolverinefx.net/guide/durability/saga-compensation), [tenancy](https://wolverinefx.net/guide/handlers/multi-tenancy), [schedule cancellation](https://wolverinefx.net/guide/messaging/scheduled-cancellation) and [storage management](https://wolverinefx.net/guide/durability/managing). Check the individual provider guide and supported capabilities.

### Failure and recovery

- [Error rules](https://wolverinefx.net/guide/handlers/error-handling), [rule selection](https://github.com/JasperFx/wolverine/blob/V7.4.3/src/Wolverine/ErrorHandling/FailureRuleCollection.cs), [attempt slots](https://github.com/JasperFx/wolverine/blob/V7.4.3/src/Wolverine/ErrorHandling/FailureRule.cs), [unknown types](https://wolverinefx.net/guide/messaging/unknown) and [sender policies](https://wolverinefx.net/guide/messaging/sending-error-handling). Receive and inline probes distinguished overlapping policies, zero-call failures and exhausted retries.
- [Storage](https://wolverinefx.net/guide/durability/dead-letter-storage), [query contract](https://github.com/JasperFx/wolverine/blob/V7.4.3/src/Wolverine/Persistence/Durability/DeadLetterManagement/DeadLetterEnvelopeQuery.cs), [relational filters](https://github.com/JasperFx/wolverine/blob/V7.4.3/src/Persistence/Wolverine.RDBMS/MessageDatabase.DeadLetterAdminService.cs). PostgreSQL canary replay marked one row, ran again at attempt one and left two unrelated records intact.
- [RabbitMQ](https://wolverinefx.net/guide/messaging/transports/rabbitmq/deadletterqueues), [queue implementation](https://github.com/JasperFx/wolverine/blob/V7.4.3/src/Transports/RabbitMQ/Wolverine.RabbitMQ/Internal/RabbitMqQueue.cs), [Azure Service Bus](https://wolverinefx.net/guide/messaging/transports/azureservicebus/deadletterqueues), [SQS](https://wolverinefx.net/guide/messaging/transports/sqs/deadletterqueues) and [general tutorial](https://wolverinefx.net/tutorials/dead-letter-queues). Prefer effective endpoint settings and persistence checks over generic defaults.

### Delivery and operations

[Listener modes](https://wolverinefx.net/guide/messaging/listeners), [partitioning](https://wolverinefx.net/guide/messaging/partitioning), [claims on large payloads](https://wolverinefx.net/guide/durability/claim-checks), [generation](https://wolverinefx.net/guide/codegen), [commands](https://wolverinefx.net/guide/command-line), [testing](https://wolverinefx.net/guide/testing), [instrumentation](https://wolverinefx.net/guide/logging), [health](https://wolverinefx.net/guide/health-checks) and [node ownership](https://wolverinefx.net/guide/durability/leadership-and-troubleshooting). A clean host failed without prebuilt types in Production. Generating, rebuilding and starting the static artifact exercised the corrected path.
