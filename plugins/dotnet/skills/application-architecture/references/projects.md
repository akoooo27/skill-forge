# Scaffold or extend the solution

**Derived implementation guidance** from [F3] [F5] [G1] [G3] [H1]. Commands and C# mechanisms here are implementation choices. Use the installed SDK's help and the repository's build instructions.

## Inspect before generating

- From the intended working directory check `dotnet --info`, `dotnet --list-sdks`, parent `global.json`, `.sln` or `.slnx`, project SDKs, target frameworks, nullable settings, package versions and feeds, `Directory.Build.props`, `Directory.Build.targets`, `Directory.Packages.props`, test runner and CI commands. Check the actual configuration and target used by CI. Keep them. If the SDK is missing, state the blocker instead of silently retargeting.
- Inspect startup wiring, endpoint mapping, hosted services, jobs, scoped stores and transaction decorators. Solution membership alone does not add a compile dependency. Use `dotnet sln App.slnx list` and, on supporting SDKs, `dotnet msbuild Path.csproj -getItem:ProjectReference`. Inspect imports, conditional references and actual output too. A transitive package or linked source can bypass a direct-reference rule.
- For an existing app add only the required files and references. Preserve the chosen MVC, minimal API, background or console conventions. For greenfield choose a host that can actually run the operation. Create a meaningful first workflow before expanding its structure.

## Original start for an empty directory

On SDK 11 with the default solution format, for an HTTP application with no existing test convention, one possible start is

```sh
dotnet new sln -n Yard
dotnet new web -n Yard -o src/Yard
dotnet new xunit -n Yard.Tests -o tests/Yard.Tests
dotnet sln Yard.slnx add src/Yard/Yard.csproj tests/Yard.Tests/Yard.Tests.csproj
dotnet add tests/Yard.Tests/Yard.Tests.csproj reference src/Yard/Yard.csproj
```

Use the actual solution filename and supported commands. A local template may differ. Do not overwrite an existing host. Replace sample code and vacuous tests. For a small yard register, implement a unique bay assignment, reject occupied bays without overwriting, map the result, and expose a read path to verify it. Compose the store at startup. For example `builder.Services.AddSingleton<BayRegister>()` is appropriate only for intentionally process-local synchronized state. For durable multi-instance use choose an owner with an atomic write. Wire a scoped store to a scoped operation. Resolve it inside a scope per worker iteration rather than retaining it in a singleton.

If an assembly must hide a policy from a volatile adapter, add the minimum library, move the policy there, reference it from the adapter and host and register the implementation at startup. A namespace or solution folder is organization only. `internal` is assembly-wide. Review `InternalsVisibleTo` grants, public return types and runtime access when claiming isolation.

Run restore, build without restore, then tests without build against the intended solution. Confirm actual discovered test counts. Start the host or resolve its real graph and invoke the entry point, including a rejection. Verify the persistent result and the [claimed dependency restriction](review.md). Report a missing SDK, feed, external dependency or untested path separately.

For a console tool, build first. Exercise the real executable through its input and output streams. Use a regression script in a language already available, compare the entire output against expected lines and fail on a nonzero exit or mismatch. Include a valid operation after a rejection. This can preserve a single-project solution.

Keep test scripts safe on an existing checkout. Prefer pipes or in-memory comparisons. If files are necessary, create a unique directory and remove only files created by that run. Never clear a fixed path on startup. This POSIX shell example uses `mktemp`.

```sh
scratch=$(mktemp -d "./.check.XXXXXXXX") || exit 1
trap 'rm -f "$scratch/expected" "$scratch/actual" && rmdir "$scratch"' EXIT
```

Check that a second run works and leaves unrelated files intact. For a small single-session program, explain what would have to change if several writers could update the same state.

## Check a library without a test suite

When project constraints permit, exercise its public API from a disposable console project in a scratch copy. Keep it outside the library's compile glob. For example, from a directory containing the library folder `Yard`, with an SDK matching the library, use an unused name and create a consumer.

```sh
dotnet new console -o CheckYard --no-restore
dotnet add CheckYard/CheckYard.csproj reference Yard/Yard.csproj
```

Replace the generated program with calls to the actual public API. For this illustrative capacity rule, the consumer can reject incorrect results by throwing.

```csharp
using Yard;

if (!BayPolicy.CanAssign(3, 2) || BayPolicy.CanAssign(3, 3))
    throw new InvalidOperationException("Capacity rule violated");
```

Run `dotnet run --project CheckYard`. Check all public callers, results and side effects. Report actual outcomes. A source search can establish delegation but cannot demonstrate the result. Discard the scratch copy. If no additional project is permitted, use the existing host, test harness or executable entry point and identify any untested paths.
