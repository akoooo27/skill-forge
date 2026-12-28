# Run the .NET performance lab

Use the .NET 11 SDK and NuGet access or cached packages. From the repository root, copy the lab to a temporary directory so the build, generated benchmark projects, and reports stay outside the skill.

```bash
examples=plugins/performance/skills/dotnet-performance/examples
lab=$(mktemp -d)
cp "$examples"/*.cs "$examples/PerformanceLab.csproj" "$lab/"
cd "$lab"
dotnet --info
dotnet build -c Release
dotnet run -c Release --no-build -- check
dotnet run -c Release --no-build -- --filter '*'
```

The `check` command verifies expected values, exercises failure paths and runs the file probe. BenchmarkDotNet runs five benchmark classes out of process in Release with its short job and memory diagnoser. Each invocation returns a result and excludes fixture setup. Reports land in `$lab/BenchmarkDotNet.Artifacts/results`. Substitute a filter such as `'*ParseBenchmarks*'` to run one class. BenchmarkDotNet 0.16.0-preview.2 is pinned for .NET 11 support. Stable 0.15.8 failed runtime validation with the installed SDK.

## Recorded measurements

The Release build and all six scenario checks passed on December 29, 2026. The machine was an Apple M5 with 10 cores and 16 GB RAM, running macOS 27.3 (26C62), .NET SDK 11.0.101 and runtime 11.0.1 (build 11.0.126.57004, Arm64 RyuJIT, concurrent workstation GC). BenchmarkDotNet ran the original 15 cases in about 104 seconds, with one launch, three warmup iterations and three measurement iterations per case. The platform denied elevated process priority. `Error` is BenchmarkDotNet's half-width of the 99.9% confidence interval. A zero is a rounded per-operation figure. It cannot rule out rare allocations. Setup and retained objects are outside that measurement.

| Scenario | Implementation | Mean (ns/op) | Error (ns/op) | Allocated (B/op) |
|---|---|---:|---:|---:|
| Aggregate | Materialize and sum | 160.80 | 9.955 | 760 |
| Aggregate | Single pass | 67.02 | 0.645 | 0 |
| Price cache hit | Task per result | 4.1620 | 2.8819 | 72 |
| Price cache hit | Inline value task | 0.5486 | 0.0005 | 0 |
| Price cache hit | Reused task | 0.5865 | 0.0902 | 0 |
| Parse | Split and look up string | 222.37 | 170.92 | 928 |
| Parse | Slice and look up string | 138.99 | 74.91 | 304 |
| Parse | Slice and look up span | 90.00 | 26.01 | 0 |
| Struct | By value | 1.601 | 0.4391 | 0 |
| Struct | By readonly reference | 1.506 | 0.7395 | 0 |
| Struct | Boxed as object | 5.104 | 1.2529 | 80 |

The short steady-state runs illustrate the work done by these implementations on this machine. Use representative load and longer independent runs before making a decision that depends on a small timing difference. See the [version-specific diagnoser evidence](../references/measurement-sources.md) for measurement scope.

## Comparisons

### Lookup a depot for each request

[LookupBenchmarks.cs](LookupBenchmarks.cs) asks how many lookups a caller makes before the catalog changes. Each batch uses the same seeded requests against unique integer depot codes, with one miss in four. The scan stops at the first match. The two dictionary methods share the same lookup loop. One reuses an index from setup and the other builds it once per batch. All three count repeated requests and skip missing keys. The checks include empty batches and catalogs. If depot codes can repeat, settle the duplicate policy first. A first-match scan accepts duplicate codes and `ToDictionary` throws.

The following 12 cases ran separately on the same host and runtime with the same short job. They replace the original four lookup cases. The other 11 measurements above come from the original run. A subsequent run of all 23 cases completed in 154 seconds.

| Depots | Lookups per batch | Implementation | Mean (ns/batch) | Error (ns/batch) | Allocated (B/batch) |
|---:|---:|---|---:|---:|---:|
| 16 | 4 | Repeated scans | 6.476 | 0.0583 | 0 |
| 16 | 4 | Reused dictionary | 5.018 | 0.0474 | 0 |
| 16 | 4 | Build and look up | 48.615 | 12.7011 | 392 |
| 16 | 32 | Repeated scans | 80.165 | 10.7906 | 0 |
| 16 | 32 | Reused dictionary | 37.018 | 1.8117 | 0 |
| 16 | 32 | Build and look up | 80.513 | 6.0555 | 392 |
| 1,024 | 4 | Repeated scans | 316.051 | 112.7516 | 0 |
| 1,024 | 4 | Reused dictionary | 4.920 | 0.3823 | 0 |
| 1,024 | 4 | Build and look up | 2,355.649 | 711.1196 | 22,112 |
| 1,024 | 32 | Repeated scans | 4,096.699 | 146.1320 | 0 |
| 1,024 | 32 | Reused dictionary | 37.222 | 9.3483 | 0 |
| 1,024 | 32 | Build and look up | 2,374.348 | 129.5384 | 22,112 |

For a fresh 1,024-entry catalog, scanning took 316 ns for four lookups. Building and querying the dictionary took 2,356 ns. With 32 lookups the new dictionary saved about 1.72 µs over scanning and still allocated 22,112 B per batch. The full rerun confirmed the reversal. Scanning and rebuilding took 322 and 2,361 ns for four lookups, then 4,215 and 2,369 ns for 32. At 16 entries and 32 lookups the two means were nearly identical. Reuse pays construction elsewhere and keeps the index alive. Measure how often the data changes, the actual key distribution and the memory budget before choosing. These runs establish neither a universal break-even point nor an endpoint latency percentile.

### Summarize approved entries in one pass

[AggregationBenchmarks.cs](AggregationBenchmarks.cs) compares `Where(...).ToArray()` plus `Sum` to a loop that increments the count and accumulates the sum. One operation visits 256 entries, with about a third approved. Checks cover empty input, negative adjustments, filtered entries and sums larger than `int.MaxValue`. The hypothesis is that a caller needing only count and total can skip the temporary array and second traversal. The one-pass loop saved 760 managed bytes and about 94 ns per batch. A caller needing the selected rows for later work may benefit from materialization. This comparison covers one LINQ pipeline over an in-memory array.

### Parse and route manifest rows

[ParseBenchmarks.cs](ParseBenchmarks.cs) compares splitting each string, slicing for the integer with a string key, and parsing and looking up the key directly from spans. One operation processes eight rows covering successful routes, casing, zero, negative adjustments and two rejected inputs. Checks include signed boundaries, overflow, extra delimiters, empty fields and unknown routes. The hypothesis is that span parsing removes intermediate cells and alternate lookup removes the key substring. Allocation fell from 928 to 304 to zero bytes per batch. Wide timing intervals leave the throughput gain uncertain. The dictionary uses `StringComparer.OrdinalIgnoreCase` throughout. The alternate span lookup uses .NET 9 and C# 13 features and requires a comparer that supports it. A string key is a fallback when the target or comparer lacks that support. [What's new in .NET 9 libraries](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-9/libraries#collection-lookups-with-spans)

### Pass a large immutable struct through a call boundary

[StructBenchmarks.cs](StructBenchmarks.cs) totals the same eight `long` readings at a call boundary, passing the 64-byte value by value, passing it by readonly reference or boxing it for an `object` parameter. Checks exercise a default value and signed, nonzero data. The hypothesis is that an `in` parameter can avoid a copy here and a typed call can avoid allocating the box. Boxing added 80 managed bytes per call. The two typed calls had close mean times and overlapping intervals, so the result gives little reason to switch to `in` here. The helper calls are deliberately kept out of line so the JIT preserves the call boundary. Results apply to this value size and calling convention. Rerun with the app's actual data and inlining decisions before changing signatures.

### Return a cached result from an asynchronous API

[AsyncBenchmarks.cs](AsyncBenchmarks.cs) compares `Task.FromResult` for a completed hit, an inline `ValueTask<int>` result and reuse of an already completed `Task<int>`. The price is a fixed 1,650 cents and benchmark calls consume only results known to be complete. The correctness check awaits each result once and exercises success, an incomplete cache miss, cancellation before a hit and during a miss, and a failed fetch. The hypothesis is that inline completion avoids a task allocation and an API with stable immutable entries can also reuse a completed task. Both avoided the 72-byte per-hit allocation. Their timing intervals overlap at sub-nanosecond scale, which gives little reason to change an existing API that can reuse a completed task. Reusing a task keeps it resident with the cached value. Measure misses, concurrency, cache churn and caller consumption patterns before choosing a public return type.

### Scan a file with bounded memory

[FileProbe.cs](FileProbe.cs) compares reading the entire file to scanning with an owned or rented 64 KiB buffer. All three compute the same byte count and sum and honor pre-cancellation. The hypothesis is that buffering caps the live payload buffer, and pooling can reuse its storage across requests. Inputs include empty, exact-multiple, final-short-chunk and 16 MiB-plus-tail files. A scripted reader forces short nonzero reads. A checking pool asserts one return on success, error and cancellation, including that the lease stays outstanding while a read is pending. The owner returns the array to the same pool in `finally` after the last awaited use and asks the pool to clear it. The checksum consumes only bytes from the last read, and the caller owns the stream and receives the scan result by value.

The probe counts the app-owned payload bytes held in a single buffer and the number of `ReadAsync` calls made by the buffered implementations, including EOF. `ReadAllBytesAsync` controls its own reads internally. The byte count excludes stream buffers, other managed allocations and any pool retention. File I/O latency, RSS, allocation rates over repeated requests and system calls need separate measurements.

| File bytes | Whole-file buffer bytes | Owned buffer bytes | Pooled buffer bytes | Buffered reads per variant |
|---:|---:|---:|---:|---:|
| 0 | 0 | 65,536 | 65,536 | 1 |
| 131,072 | 131,072 | 65,536 | 65,536 | 3 |
| 131,103 | 131,103 | 65,536 | 65,536 | 4 |
| 16,777,247 | 16,777,247 | 65,536 | 65,536 | 258 |

The owned and rented buffers both capped the application's working buffer at 64 KiB for these files. The fixed-size buffer used more space for the empty file. Reuse could reduce allocation across repeated scans, with added lease management, possible retained capacity and the cost of clearing. Buffering alone delivers the demonstrated result.
