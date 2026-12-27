# C# and .NET

Read global.json, project and shared build files, target frameworks, nullable settings, analyzers, provider and package versions. Use the existing conventions. Check support before adopting new syntax or dependencies.

- A sealed immutable value with validated construction and get-only members can use a record when its synthesized equality fits. [Records](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/records) compare stored components using their equality semantics. Arrays and ordinary lists can compare by reference. A copy can share mutable children. Public `init` or `with` updates can circumvent cross-field validation. `default(T)` bypasses struct construction. Check null and domain validity at input boundaries even with nullable annotations.
- Keep identity stable for entities. Avoid value-based record equality on tracked entities. For custom equality, align typed and object equality, operators where supplied and hash codes. Exercise dictionary keys with equivalent values and the same magnitude in different units. Avoid changing identity hashes after insertion.
- Hide collections and child mutators. `IReadOnlyList<T>` can still expose the actual list by downcast. A read-only wrapper cannot freeze elements. Use immutable children or snapshots and copy mutable inputs. A focused switch over state and command often suffices [N3]. Check unknown enum values, duplicate requests and forbidden transitions.
- Start with a [runnable dispatch example](../examples/dispatch/Program.cs) and its [project](../examples/dispatch/Dispatch.csproj). Copy that directory to scratch and run `dotnet run` with .NET 11. It demonstrates in-memory rules only.

## EF Core when already present

Check how the provider materializes private members and navigations. Use [backing fields](https://learn.microsoft.com/en-us/ef/core/modeling/backing-field) or supported constructor mapping. Inspect generated migrations, existing nulls, scale and unique constraints. For a converted value, verify snapshot and [comparison semantics](https://learn.microsoft.com/en-us/ef/core/modeling/value-comparers). Load from a fresh context and exercise the next transition. Rehydration must preserve identity and decisions without replaying creation effects.

A configured [concurrency token](https://learn.microsoft.com/en-us/ef/core/saving/concurrency) participates in updates and deletes of the tracked row. SQL Server rowversion is provider-specific. For application-managed versions, advance the guarded row on **every** relevant change, including child-only edits. Inspect the generated WHERE clause and transaction. Bulk writes or SQL outside tracking need equivalent predicates and row-count checks. A unique insert conflict can be a provider error distinct from `DbUpdateConcurrencyException`.

Use two independent contexts with the target relational provider. Read the same version, save competing changes, then assert the business outcome and stored rows. On conflict discard stale state and pending events, reload and decide again only if allowed. For an uncertain commit check the command receipt first. In-memory fakes cannot establish the database guarantee.
