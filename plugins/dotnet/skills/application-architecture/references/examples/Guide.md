# Executable examples

All four applications, their rules, tests and migration fixtures are **original examples**. Each guide identifies the source principles used to derive its structure. Use just the relevant example. Nothing in the skill requires installing its examples into a target application.

| Start here | What to examine |
|---|---|
| [Depot](Depot/Guide.md) | Small internal tool, vertical slices and a migration checked across three stages |
| [Rentals](Rentals/Guide.md) | Conflicting allocations, pricing, dependency inversion and uncertain deposit collection |
| [Procurement](Procurement/Guide.md) | Separate module assemblies, integration contract translation and recoverable delivery within one process |
| [Dispatch](Dispatch/Guide.md) | A running HTTP service, persistent pending work and replay across process restarts |

From this directory with .NET SDK 11 and NuGet access or a populated cache, use a writable copy of this folder including `Directory.Build.props`. The test projects use xUnit. Individual run and test commands are in the guides.

```sh
dotnet restore Workflows.slnx
dotnet build Workflows.slnx --no-restore
dotnet test Workflows.slnx --no-build
python3 ../../scripts/boundaries.py --mutate
```

The [boundary checks](../../scripts/boundaries.py) run in throwaway copies. Keep the installed skill folder intact when running this command. The tests exercise example behavior. They establish no guarantees about an untested provider or deployment.
