# Select packages by responsibility

Resolve the application's versions first. For a new host start with `WolverineFx`. In a non-central project a pinned example is `dotnet add MyHost.csproj package WolverineFx --version 7.4.3`. With central management use a `PackageVersion` in the controlling `Directory.Packages.props` and a versionless `PackageReference` in the project. Update locks using the project's workflow, then verify locked restore. Never copy this pin across an existing graph blindly.

The following is the **7.4.3 release family**. Prefix each suffix with `WolverineFx.` exactly. Choose only the capabilities in use. NuGet IDs, namespaces and assembly names can differ.

| Purpose | Suffixes and selection notes |
|---|---|
| Build and host | `RuntimeCompilation` for dynamic compilation or generation. `Analyzers` for build diagnostics. `HealthChecks` and `ServiceDefaults` for host integration. Check transitive assets first. |
| [Handlers](dispatch.md) | `FluentValidation`, `DataAnnotationsValidation`. Keep existing validation if it already covers the operation. |
| [HTTP and RPC](requests.md) | `Http`, `Http.AspVersioning`, `Http.JsonPatch`, `Http.FluentValidation`, `Http.Newtonsoft`, `Http.Marten`, `Http.Polecat`, `Http.Fisher`, `Grpc`, `FluentValidation.Grpc`. MVC or Razor calling the bus alone needs no Wolverine HTTP package. |
| [Delivery](delivery.md) | `RabbitMQ`, `AzureServiceBus`, `AmazonSqs`, `AmazonSns`, `Pubsub`, `Pubsub.Http`, `Kafka`, `Pulsar`, `Nats`, `MQTT`, `SignalR`, `Redis`. Local queues and TCP are in core. Check a transport's actual support for each mode. |
| [Wire format](https://wolverinefx.net/guide/messages) | `Newtonsoft`, `MemoryPack`, `MessagePack`, `Protobuf`. Match content type and serializer on both sides. HTTP JSON settings alone do not select broker serialization. |
| [Relational integration](consistency.md) | `EntityFrameworkCore` integrates the context. Select the actual provider, e.g. `Postgresql`, `SqlServer`, `MySql`, `Sqlite` or `Oracle`. `RDBMS` is shared infrastructure. Verify the EF provider graph too. |
| [State](state.md) | `Marten`, `Polecat`, `Fisher`, `RavenDb`, `CosmosDb`, `Actors`. `InMemory` is for prototyping event-store applications, unnecessary for ordinary local dispatch. |
| [Large payloads](https://wolverinefx.net/guide/durability/claim-checks) | `AmazonS3`, `AzureBlobStorage` also support document storage. Other claim checks include `ClaimCheck.GoogleCloudStorage`, `ClaimCheck.Marten`, `ClaimCheck.Nats`, `ClaimCheck.Postgresql`, `ClaimCheck.SqlServer`. |
| [Aspire](https://wolverinefx.net/guide/aspire) | `Aspire.Hosting.LocalStack`, `Aspire.Hosting.Pubsub`, `Aspire.Hosting.Pulsar` belong with orchestration. |
| [Testing](https://wolverinefx.net/guide/testing-with-bobcat) | `Bobcat`, `Bobcat.EventModel`, `Bobcat.Http`. Inspect `ComplianceTests` for framework extension work. |
| [LLM callouts](https://wolverinefx.net/guide/ai) | `AI` for single calls. The [durable agent example](https://wolverinefx.net/guide/ai-agents) uses a saga. Separate external latency and tool side effects from the transaction. |

## Compatibility traps

- At the [release](https://github.com/JasperFx/wolverine/releases/tag/V7.4.3), core shipped net10.0 and net11.0 assets. `Bobcat.Http` and `Http.AspVersioning` had net10.0 assets only. `Analyzers` used a netstandard2.0 analyzer assembly. Verify NuGet's actual selection. A newer TFM may consume an older asset.
- A .NET 8 host cannot reference core 7.4.3. Historical 5.41.1 restored on net8.0 but that major is past community support. 6.68.4 ships net9.0 and net10.0 assets. Check the [support policy](https://wolverinefx.net/introduction/support-policy) and [migration guide](https://wolverinefx.net/guide/migration) before recommending a supported target. Keep any compatibility demonstration separate from an upgrade.
- `WolverineFx.Mqtt5` ended at 6.68.4. Use the current `MQTT` package on 7.x. The older `ClaimCheck.AmazonS3` and `ClaimCheck.AzureBlobStorage` packages ended at 6.31.0. Check migration to the combined packages above. Separately released integrations such as `WolverineFx.Mcp` or CritterWatch have their own versioning. A similar prefix does not establish ownership.

[How to verify packages](sources.md)
