# Build, diagnose and operate

## Is there a build failure?

Compiler troubleshooting requires an observed generation, compilation or loading error. A method excluded by [handler discovery](dispatch.md) never reaches generation. If the return type explains the failure, give the corrected caller and handler, check the result through the bus and stop. For an [HTTP response](requests.md), verify status and body. Omit hypothetical build failures and compiler setup from both diagnoses.

## When development works and deployment fails

In 7.x the Production profile normally loads prebuilt types (Static). Development normally compiles on demand. Check the effective JasperFx profile, including overrides such as `RestoreV6Defaults()`. A Release build alone cannot establish the profile.

**For `MissingPreBuiltTypesException`**, identify the missing adapter and follow it through the build.

**Discovery.** Compare handlers, endpoints, middleware and feature flags in generation and Production. If the handler is absent from the generation graph, fix registration first.

**Generation.** Use the executable host with its matching SDK, target framework and `WolverineFx.RuntimeCompilation` in the generation build. Check that startup dispatches JasperFx commands, e.g. `return await app.RunJasperFxCommands(args);` with `using JasperFx;`. Otherwise a command can start the application. Check startup side effects and use isolated configuration.

**Compilation.** In a clean build tree run the following from the host project. Keep generated sources through publish. Verify that the project includes them and the intended assembly reaches the image.

```sh
dotnet run -- help
dotnet run -- codegen write
dotnet publish -c Release
```

Publish builds by default. With `--no-build`, first rebuild the same configuration with the new sources. If generated files exist but the type is missing, trace the output path, compile globs, `ApplicationAssembly` and copied binaries.

**Verification.** Test the rebuilt image under the deployed profile. Confirm Static with no dynamic fallback, then exercise the affected path. Assert both the changed middleware's observable behavior and the handler result on that request. A stale adapter can start and return the right result while skipping the middleware. The reported exception already establishes the failure. No rerun of the old image is needed.

## When the compiler cannot load

Check for a matching `WolverineFx.RuntimeCompilation` package on the path doing the compilation. In 7.4.3 the core package alone cannot supply the compiler for generation, Dynamic or Auto fallback. With `ExtensionDiscovery.ManualOnly` verify explicit `opts.UseRuntimeCompilation()` in that host.

## Explain a running path

Where installed help supports them, these examples inspect the configured graph. Replace symbols with actual application names.

```sh
dotnet run -- wolverine-diagnostics describe-handlers PlaceOrderHandler
dotnet run -- wolverine-diagnostics describe-routing PlaceOrder --explain
dotnet run -- wolverine-diagnostics codegen-preview --handler PlaceOrder
```

Compare the selected assembly, services, middleware order, transaction, validation, outgoing messages and endpoint with the deployed artifact. `describe` can require prebuilt types. `capabilities` can start the host. Inspect before running any command. Resource setup, schema changes, queue management and recovery operations require scoped authorization in a live environment.

## Deployment and feedback

For [serverless](https://wolverinefx.net/guide/serverless) deployments, identify who drains persisted work after the invocation ends. Prove [durable acceptance](consistency.md) before acknowledging work.

- Assign schema, queue and migration ownership. Inspect startup creation settings including `AutoBuildMessageStorageOnStartup`. Explicit resource setup can have wider effects. Review generated SQL and permissions, stage backward-compatible changes and rehearse rollback with old and new readers. Check node roles, service identity, heartbeats, ownership and expired leases before overriding a stuck listener.
- On 7.x check OpenTelemetry tracing with `AddSource("Wolverine")` and metrics with `AddMeter("Wolverine")`. Older meter names could include the service. Confirm ingestion and service attribution. Correlate IDs in protected traces, avoid payloads and high-cardinality metric labels. Alert on queue age, latency, failure and replay rates, stalled outgoing rows, dead-letter age, connection saturation and stopped listeners. A healthy web endpoint does not prove delivery.
- Unit-test pure decisions. Then use a started host, actual serializer and DI, and Wolverine tracking where supported, e.g. `host.TrackActivity().SendMessageAndWaitAsync(message)` with `Wolverine.Tracking`. Check tracking scope for external work. Assert independent effects with bounded waits. Run failure, redelivery, shutdown, restart and concurrency tests against disposable infrastructure. An in-memory substitute cannot establish broker or database behavior.

[Evidence and official guides](sources.md#delivery-and-operations)
