# Protect decisions from technical change

**Direct support** [G3] explicitly chooses Clean Architecture for complex writes in one application, accepts extra layers, and uses a simpler query path. [H1] describes keeping implementation separate from external interfaces and offering different ways to reach it. [V1] questions forcing every request through the same chain. None of these establishes a canonical .NET project count, universal dependency rule, mandatory repository, port taxonomy or equivalence of the styles.

## Inspect an existing design

Use this order in the answer when the team supplies a project graph.

1. **As declared.** One row per caller, with all its targets. For example, `Web → Flow (entry), Driver (composition)` and `Flow → Driver (private storage)`. List legitimate edges alongside violations. A dependency concerns the build even if the target is never called.
2. **As proposed.** Show the changes to the graph and the runtime wiring. If the interface stays outside the consuming project, explain who must now agree on changes and why that sharing earns its cost.
3. **Still unverified.** Give the checks needed to distinguish a missing dependency, build configuration problem or wiring error.

A port declaration proves neither that a concrete adapter exists nor that a new one is needed.

Treat a reported build failure as a separate claim. Reproduce the failing configuration and target, inspect the actual diagnostic, solution build mapping, imported properties and evaluated references. Check the transitive graph as well as direct references. Inspect startup registration for runtime wiring. If you have only excerpts, name those checks and the conclusions still open. A questionable edge can deserve removal even if it builds.

## Clean Architecture as a derived .NET option

Start with the volatile detail and the decision that should survive its replacement. For example, a booking must exclude an overlapping interval whether initiated by an API or by a clerk. Place the overlap decision with the schedule. The use case loads authoritative state, applies the decision and coordinates the commit. The HTTP endpoint binds input, takes actor identity from the trusted request context and translates outcomes. Infrastructure supplies atomic storage and translates provider responses.

A possible reference graph is `Host → Application → Domain`, `Host → Adapters → Application`. Adapters may also reference Domain when rehydrating state. At runtime `endpoint → reserve → calendar adapter → store`. The use case calls an operation it owns, implemented by the outer adapter. Construct these at startup. Keep persistence records, HTTP responses and provider exceptions outside the rule when their evolution would otherwise force it to change. Use a small command or result only where meaning differs or public exposure needs limiting. Projecting a list directly into its read shape trades storage coupling for less translation [G2].

This graph can be namespaces in one project. Enforce selected directions with a compiled dependency test or assemblies when repeated leaks justify build and visibility costs. Let stable data cross unchanged if there is no translation to protect. For legacy code, extract the decision under existing behavior tests, route the second caller to it, then move the provider detail and change wiring once the seam works.

## Hexagonal Architecture as a derived .NET option

Use the interaction to name the boundary. An **inbound port** can be a concrete `Reserve.Execute` taking dates and a customer ID. HTTP and a queue consumer are two inbound adapters. Each deals with its own parsing, identity and acknowledgement. Exercise the operation without either transport.

An **outbound port** expresses a capability needed by the application, such as `HoldDeposit(bookingId, amount) → approved | declined | unknown`. Implement it at the provider edge. An interface or delegate is useful here because network uncertainty and provider substitution affect the caller. A wrapper that exposes the SDK's request, exceptions and retry loop still couples both sides to that SDK.

Before swapping adapters, run the same acceptance cases against both. Include key reuse with a different amount and a reply lost after acceptance. Verify whether either implementation can really distinguish refusal from uncertainty. If one cannot, change the contract or reconcile before switching. Test the actual serialization and provider contract separately. A fake verifies only the assumed semantics.

Use Clean to discuss which code may depend on which details, Hexagonal to inventory the ways in and out, and slices to localize a change. These are lenses for this skill. They can coincide in one complex module. A single stable local operation need not acquire a pair of interfaces, multiple projects or a mediator. See [Rentals](examples/Rentals/Guide.md).
