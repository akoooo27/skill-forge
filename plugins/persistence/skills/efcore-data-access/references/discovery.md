# Establish the execution path

This is an inspection procedure. Collect only evidence that affects the task. Examples of where to look follow. Record conflicts rather than silently choosing a version.

1. **Build.** Locate the solution, participating projects, target frameworks, SDK pin, project references, Directory.Build.props and Directory.Packages.props up the directory tree. Compare requested versions with lock files, a current obj/project.assets.json or `dotnet list <project> package --include-transitive` after an appropriate restore. Identify the runtime, design-time and startup projects separately. Stale build output is provisional. [A01, A15]
2. **Runtime.** Read the supplied fixture and preserve the actual member names, value representations and method signatures in patches. Trace context construction from the request, worker or factory through options, provider extension, connection selection and environment overrides. Check provider package, engine product/version and compatibility settings independently. Distinguish production, design and test providers. Omit secrets. Look for shared context lifetime, defaults for tracking, interceptors, retries and save overrides. [A04, B05, B06, B28]
3. **Model.** Follow conventions, annotations, OnModelCreating and applied configurations into keys, converters, generated values, filters, relationships and delete rules. Compare migrations and snapshot with deployed history and actual DDL if available. Record who owns the schema. [B10, B17, A02, B08, B11, B13, B15]
4. **Operation.** Identify the caller's scope, inputs and invariant, terminal operator, navigations touched during rendering, transaction and all saves. Locate regression tests, representative volumes and skew. Capture executed commands including parameter **types**, timings and plans when available. Separate generated previews from observed commands. [B32, B38, C03]
5. **Decision.** A source file can establish an unqualified filter bypass. A missing production plan need not block that finding. It does block claiming which index the engine picked. If a fact is unavailable, branch on it or request the smallest missing artifact.

## Version checkpoints

For an upgrade, put the two versions’ commands side by side. If only the new SQL was captured, leave the old SQL unknown. Verify the changed path and an unaffected path before claiming a targeted fix.

- Smith targets EF Core 5.0. His EF6 comparisons, pre-3 client evaluation and EF5 split queries describe particular generations. Distinguish EF6 from EF Core. [B01, B03, B08]
- Gorman's last chapter covers several generations. Verify availability separately for set updates (7+), unmapped DTO SQL (8+), and named query filters (10). His SQL Server output cannot predict another provider's translation. [A09, A10, A12]
- Winand explains ordered B-tree access using mostly Oracle terminology. Match product and plan vocabulary before applying a historical example. [C01, C15, C16, C17, C18]

For a review, pair each alleged defect with the smallest input that changes the outcome. Distinguish a critical data leak or irrecoverable write from a performance hypothesis. Omit style churn.
