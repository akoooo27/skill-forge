# Wolverine dispatch and discovery

For a routing failure, compare the discovered chain, actual destinations and effect for the same message. A direct method test only exercises the body.

## Match the caller's contract

| Need | Choice and verification |
|---|---|
| Result or completion before responding | Await `bus.InvokeAsync<TResponse>(message, ct)` or untyped `InvokeAsync` for completion. Check for a local handler. A configured remote route can turn this into request/reply. Verify a single destination, a reply listener exclusive to the requesting node, correlation and timeout. From 7.3 a missing reply endpoint can fail before transmission. For strictly local hosts consider `opts.EnableRemoteInvocation = false;`. |
| Asynchronous handoff that needs a route | Await `SendAsync(message)`. On 7.4.3 zero routes throw `IndeterminateRoutesException`. Multiple routes can all receive the command. |
| Notification allowing zero subscribers | Await `PublishAsync(message)`. A successful return with no subscriptions can mean nothing was sent. |
| Fixed endpoint or partition | Inspect explicit routes, conventions, sticky handlers, local subscriptions and policy overrides. Check the effective destination for a representative instance with `bus.PreviewSubscriptions(message)`. |

**For a command with one owner**, check the discovered chain and assert that `bus.PreviewSubscriptions(message)` has exactly the intended destination. A project reference alone does not register a handler. Exercise the real entry point with its normal host configuration. Set a timeout and count effects for one business ID. Remove the route in a test host and verify a required send fails without returning success. Add a second route to prove the single-owner check catches it.

HTTP 202 after a successful send means acceptance for later work. A buffered local queue can lose accepted work on exit. For a restart guarantee prove [durable handoff](delivery.md) and recovery. For a completion guarantee check a business result. Reject acceptance when the handoff fails. A timeout or cancellation can leave an uncertain commit. Reconcile by business key before retrying.

By default a requested `InvokeAsync<T>` response is reserved for the caller. Check for `[AlwaysPublishResponse]` and explicit publication before changing the chain. Check other tuple elements for cascades, middleware inputs and side effects. Distinguish returned messages from returned persistence operations. Do not both return and publish the same event. Multiple methods can contribute to one chain. Inspect ordering and what happens if a later operation fails.

## When a handler is missing, unexpected or ambiguous

1. Reproduce from the real host and exact CLR message type. Separate an absent route, unrecognized wire alias, no local chain, ambiguous response, missing generated class and failed DI resolution. Check which binaries actually loaded.
2. Confirm the application assembly, especially with shared bootstrapping or multiple hosts in tests. Scanning has an allowlist. For a library already referenced by the host, use `opts.Discovery.IncludeAssembly(typeof(FeatureMarker).Assembly)`. For one non-static handler prefer `opts.Discovery.IncludeType<PriceHandler>();` (CA2263). For a **static** class use `opts.Discovery.IncludeType(typeof(PriceHandler));` since it cannot be a generic type argument. Check explicit exclusions, disabled conventions and duplicate chains.
3. Start with a public top-level `OrderHandler` or `OrderConsumer` and a public instance or static `Handle` or `HandleAsync` with the message first. Check case, overloads, open generics, visibility, ignore attributes and additional service arguments. Implementing `IWolverineHandler` or applying `[WolverineHandler]` can express intent. Run `opts.DescribeHandlerMatch(typeof(OrderHandler))` for the method-level decision.
4. **A non-void primitive return such as int excludes the method from conventional discovery in 7.4.3.** For that exclusion, return a public response record and invoke the same type at the caller. A Wolverine HTTP endpoint has [different response rules](requests.md).
5. Verify the matching return type, result and effects through the bus. An excluded method has no adapter to generate. End a confirmed discovery diagnosis with this bus check.

## Generated dependencies

Generated code needs accessible types and a usable public constructor for an instance handler. A handler factory need not control construction. Inspect the generated call. A public static method with explicit service parameters avoids constructor ambiguity. Directly injecting `IServiceProvider` into a handler can itself trigger `InvalidServiceLocationException`.

Prefer transparent registrations such as `AddScoped<IService, Service>()`. For an opaque factory such as an Aspire-registered EF context, the default 6+ policy can reject resolution. If the registration must stay, use `opts.CodeGeneration.AlwaysUseServiceLocationFor<TService>();` for the **exact service parameter**. For internal implementations, a small public contract resolved this way can keep the concrete type internal. Preserve the original scope. Regenerate, exercise the first call and check disposal and cancellation. Avoid a global opt-out.

## Pipeline

Calling a DI-resolved handler directly bypasses Wolverine middleware. A denied invocation proves the guard ran. Use an authorized call to establish which handler executes. A worker needs a trusted service identity and an authorized tenant even when using the same bus as HTTP. Fail closed when either is missing. Test each entry point for allow, deny, cancellation and failure. If a denial or no-op can complete normally, check an explicit business result before advancing a checkpoint.

Inspect existing filters, mediator behaviors and validators before adding middleware. With the corresponding [package](packages.md) check `opts.UseFluentValidation()` or `opts.UseDataAnnotationsValidation()`, validator discovery and scope. Handler validation, HTTP validation and MVC ModelState have different failure paths. Confirm the invalid case short-circuits before writes. Inspect the generated order of before/load, execution, after, transaction, cascade and exception behavior. Test denied, invalid, cancelled, successful and failing requests with the real pipeline.

[Evidence and official guides](sources.md#host-and-handlers)
