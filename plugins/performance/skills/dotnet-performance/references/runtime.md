# Match the code to the deployed runtime

Use [R9–R11 and D](source-map.md) for release evidence and [W3, W5 and M5](books.md) for the earlier model. Treat speedups in the articles as observations on specific jobs. They are useful places to look for work the platform already does.

## Resolve three separate questions

1. **Can it compile?** Check global.json, evaluated TargetFramework(s), LangVersion, project imports, reference assemblies and resolved packages. In an existing trusted SDK project, `dotnet msbuild App.csproj -getProperty:TargetFramework,TargetFrameworks,LangVersion` can help. Re-evaluate with `-p:TargetFramework=net8.0` or the applicable inner target when conditional. Check each affected target. A language feature can require runtime support too.
2. **What will run?** Check the actual host/runtime, architecture, container CPU and memory limits, GC mode, publish profile and whether the application is self-contained. An SDK listing cannot identify a production runtime. .NET Framework, CoreCLR, Mono and Native AOT can optimize differently.
3. **Does it matter?** Separate fresh-process readiness and first request from sustained work. Use production-like type distributions and sizes, including cold and warm paths. Inspect optimized disassembly or allocation traces only if a mechanism drives the decision.

## What changed for everyday code

| Platform | Consider | Guardrail or fallback |
|---|---|---|
| .NET 9 | Compatible dictionaries and sets can probe a span against stored strings with alternate lookup (C# 13 for ref-like type arguments). SearchValues supports sets of strings. More LINQ iterator operations share fast paths. Dynamic adaptation became the server GC default. | Use the caller's actual comparer, fall back to owned keys and amortize search-plan setup. Keep clear pipelines. Check real GC settings and container pressure. |
| .NET 10 | Enumerable.LeftJoin and RightJoin express outer joins directly. Some Skip/Take materializations copy contiguous data efficiently. Escape analysis can remove some delegate and array allocations. | On earlier targets use an appropriate group join with DefaultIfEmpty or explicit lookup. Verify multiplicity, order and default values. A removed delegate allocation need not remove the captured environment. |
| .NET 11 | Enumerable.FullJoin supports both unmatched sides. Certain Skip/Last paths avoid searching a known-empty result. Some integer sums use improved vector overflow tracking. UTF-8 and JSON scans have optimized paths. | A join can still buffer a side. Null keys do not match in the observed FullJoin path. Unmatched value types can be indistinguishable from real default values. Verify provider translation separately. Re-benchmark custom loops and codecs. |
| .NET 11 runtime async | The platform shipped. Runtime Async for application/library code is **preview and opt-in**. Eligible methods can use runtime-managed suspension and avoid intermediate task objects in direct await chains. The runtime and base libraries already use it. | A net11.0 target alone does not select it for application methods. Preserve the existing build. Only experiment under an explicit compatibility decision with matched builds, including real suspension, faults and cancellation. |

## Let optimization work, then check

Early tiered code prioritizes startup. Hot methods can be recompiled using dynamic profile-guided optimization. A dominant receiver can get a guarded direct call plus a general fallback. Inlining can then expose constants, non-escaping objects and redundant range checks. A benchmark with one implementation may mislead for mixed receivers. Keep useful interfaces, conventional foreach or simple length-bounded loops and checked span indexing. Do not assume every allocation in source reaches the heap or every bounds check disappears. Aggressive inlining can increase code size and hurt instruction locality.

For a startup goal, compare published artifacts on the target RID. ReadyToRun can reduce initial compilation at the cost of more bytes to load and still allows hot recompilation. Native AOT removes runtime JIT, constrains dynamic code and reflection, and requires trimming-compatible dependencies. Check publish warnings, serialization and a cold functional smoke test alongside size, startup, peak memory and sustained throughput. Do not switch deployment models for an isolated loop win.

## Escalate only on a measured residual

Start with optimized search, copy, sequence and numeric library operations. If a contiguous CPU kernel still dominates, compare a scalar reference with portable vectors before platform intrinsics. Prove legal access for every full vector and tail, including empty, unaligned and overlapping inputs. Guard each ISA-specific path with its support check and retain a tested scalar fallback. Preserve overflow, NaN, signed-zero and rounding contracts. Vector reassociation can change even the point at which a checked sum throws. Exercise lengths around vector boundaries, adversarial values and unsupported hardware. Include setup, conversion, cache pressure and realistic concurrency.

For unsafe access require a specific remaining cost, an auditable proof of bounds, initialization, layout, overlap and lifetime, and a safe fallback. Do not retain pointers across relocation or unpin before native completion. Prefer a small isolated helper with differential and randomized boundary tests. Reject it if the safe version already compiles to equivalent work or the deployment benefit is negligible.
