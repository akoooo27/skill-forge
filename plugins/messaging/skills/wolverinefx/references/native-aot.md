# Native AOT

Use this guide for projects that set `PublishAot`. For a managed container with Static loading use the [generation and image checks](operations.md). If the artifact must also exclude the compiler, condition both the compiler reference and its registration on the generation build. Inspect the final dependency graph and published files.

[Native AOT](https://wolverinefx.net/guide/aot) adds trimming, serialization and transport constraints. Inspect MSBuild conditions and runtime identifiers. Under warnings-as-errors the JasperFx CLI itself can fail native publish with IL2026 or IL3050. Run generation in a managed build with `WolverineFx.RuntimeCompilation`. Preserve the original host startup in the native build. Keep the generated files and condition both the compiler reference and its registration on the managed build. Verify that a request to the native executable actually dispatches through Wolverine. Avoid global suppression of trim warnings.
