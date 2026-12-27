# Scope and qualifications

Only the principles in the [source map](source-map.md) are attributed to the books. Khononov guides the model. Nesteruk offers implementation alternatives. Neither source supplies the user's policy.

## Engineering interpretation

- K13 and K14 restrict a transaction in the aggregate pattern to one aggregate instance. If a rule spans proposed roots, question the split. Choosing a local transaction script across records is an alternative implementation choice here. A distributed compensating workflow still exposes intermediate states.
- K10 favors event sourcing for monetary, audit and deep analysis cases and ties architectural styles to the chosen pattern. This skill asks whether durable decision evidence suffices and accounts for operational cost before recommending a stream, separate read model or new layer.
- K6 describes microservices as bounded contexts. This skill examines semantic scope and deployment separately to allow incremental module changes. A service name alone provides no evidence of coherent language.
- N2 illustrates value types. K12 supplies the test for value semantics. A struct is one representation. The example's declared units participate in equality by design. A domain requiring physical equivalence would normalize them first.

## Supplementary practice

The review order, discovery questions, examples, tests and migration safeguards are original procedures. SQL predicates, reservation generations, key retention, settlement reconciliation, repository choices and the internal versus external event contract are engineering applications. Validate the actual store and provider guarantees. The [.NET guide](stacks/dotnet.md) links to Microsoft documentation for language and runtime behavior. Neither book establishes those details for the installed version.
