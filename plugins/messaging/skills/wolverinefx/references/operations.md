# Build, diagnose and operate

## When development works and deployment fails

Check exact versions, target framework, actual environment and JasperFx profile, generation mode, assembly location, extension discovery, build flags and container contents. On 7.x the Production profile normally uses Static. Development normally compiles dynamically. Inspect explicit overrides and `RestoreV6Defaults()` before concluding. A Release build alone does not tell you the runtime profile.

- **Missing compiler**. The 7.4.3 core package alone does not supply runtime compilation. Include matching `WolverineFx.RuntimeCompilation` when using Dynamic, generating code or relying on Auto fallback. With `ExtensionDiscovery.ManualOnly` check explicit `opts.UseRuntimeCompilation()`. Static loading and excluding Roslyn from the artifact are different requirements. Only if exclusion is required, condition the reference on the generation build and exclude corresponding compiler calls from the final build.
- **Missing prebuilt types**. Compare discovered handlers, endpoints and middleware during generation with the effective Production configuration. Fix a missing registration before regenerating. If the graph matches, trace the missing adapter from generated source to the published assembly. Establish that the executable dispatches JasperFx commands, e.g. `return await app.RunJasperFxCommands(args);` with `using JasperFx;`. Without this wiring a command line can start the actual application. Review startup side effects, connections and credentials before invoking it.
- **Stale but present**. Regenerate after handler, middleware, dependency graph or route changes. A startup existence check can miss stale behavior. Check `ApplicationAssembly`, generated output path, project compile globs and the assembly actually deployed.

In a clean isolated build tree with the correct startup project, safe configuration and the intended feature graph, check command availability, generate, then **compile the output before publishing**.

```sh
dotnet run -- help
dotnet run -- codegen write
dotnet publish -c Release
```

Use the correct SDK, TFM, configuration and conditional references for each step. Supply necessary configuration without provisioning live resources. Keep generated files through the final build. Publish builds by default. If using `--no-build`, first build the same configuration with the newly generated files. Verify the runtime dependency graph and test the published executable with the target profile and no dynamic fallback. Start it and exercise affected paths. Do not suppress the assertion to make startup green. [Native AOT](https://wolverinefx.net/guide/aot) adds trimming, serialization and transport constraints beyond static adapters. Inspect conditional MSBuild properties and CI runtime identifiers. Under warnings-as-errors the JasperFx CLI itself can fail native publish with IL2026 or IL3050. Run generation in the managed build. Preserve the original host startup in native builds, condition compiler dependencies and verify a native publish and request. Confirm the native binary still uses the intended handler. Disabling Wolverine in that build removes the tested integration. Never silence all trim warnings. Check [serverless](https://wolverinefx.net/guide/serverless) lifecycle and who drains persisted work after the invocation ends.

## Explain a running path

Where installed help supports them, these examples inspect the configured graph. Replace symbols with actual application names.

```sh
dotnet run -- wolverine-diagnostics describe-handlers PlaceOrderHandler
dotnet run -- wolverine-diagnostics describe-routing PlaceOrder --explain
dotnet run -- wolverine-diagnostics codegen-preview --handler PlaceOrder
```

Compare the selected assembly, services, middleware order, transaction, validation, outgoing messages and endpoint with the deployed artifact. `describe` can require prebuilt types. `capabilities` can start the host. Inspect before running any command. Resource setup, schema changes, queue management and recovery operations require scoped authorization in a live environment.

## Deployment and feedback

- Assign schema, queue and migration ownership. Inspect startup creation settings including `AutoBuildMessageStorageOnStartup`. Explicit resource setup can have wider effects. Review generated SQL and permissions, stage backward-compatible changes and rehearse rollback with old and new readers. Check node roles, service identity, heartbeats, ownership and expired leases before overriding a stuck listener.
- On 7.x check OpenTelemetry tracing with `AddSource("Wolverine")` and metrics with `AddMeter("Wolverine")`. Older meter names could include the service. Confirm ingestion and service attribution. Correlate IDs in protected traces, avoid payloads and high-cardinality metric labels. Alert on queue age, latency, failure and replay rates, stalled outgoing rows, dead-letter age, connection saturation and stopped listeners. A healthy web endpoint does not prove delivery.
- Unit-test pure decisions. Then use a started host, actual serializer and DI, and Wolverine tracking where supported, e.g. `host.TrackActivity().SendMessageAndWaitAsync(message)` with `Wolverine.Tracking`. Check tracking scope for external work. Assert independent effects with bounded waits. Run failure, redelivery, shutdown, restart and concurrency tests against disposable infrastructure. An in-memory substitute cannot establish broker or database behavior.

[Evidence and official guides](sources.md#delivery-and-operations)
