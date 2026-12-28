# .NET performance evaluation

December 29, 2026 · Codex CLI 0.180.0 · macOS 27.3 on Arm64. Matched trials used gpt-6.2-sol at medium effort. Installed-plugin selection used the CLI's default model and effort.

## Agent decisions

The first eight paired tasks scored **51/64 without the skill and 57/64 with it**. Four wins, four ties, no losses. All eight code submissions passed independent Release builds and behavior checks. No critical failure or unauthorized project edit was found. The gains came from reviewing mechanisms and choosing proportionate corrections. Both agents already produced working implementations.

| Task | Without | With | Evidence behind the comparison |
|---|---:|---:|---|
| [Forward-only import](../plugins/performance/skills/dotnet-performance/evals/cases/import/prompt.md) | 8 | 8 | Both retained first spelling and order, checked intermediate overflow and used one pass. |
| [Pricing](../plugins/performance/skills/dotnet-performance/evals/cases/pricing/prompt.md) | 6 | 7 | Both indexed winners. The baseline used a byref into dictionary storage without isolating the benefit. |
| [Telemetry parser](../plugins/performance/skills/dotnet-performance/evals/cases/labels/prompt.md) | 8 | 8 | Both validated ASCII, avoided splitting and handled a custom comparer. |
| [Frame relay](../plugins/performance/skills/dotnet-performance/evals/cases/frames/prompt.md) | 7 | 7 | Both wiped and returned buffers after awaited use. Neither explained the cost of clearing excess capacity. |
| [Small LINQ query](../plugins/performance/skills/dotnet-performance/evals/cases/review/prompt.md) | 4 | 6 | Both left the code intact. The guide helped qualify the fast path. The response still floated an unnecessary substitution. |
| [Retention](../plugins/performance/skills/dotnet-performance/evals/cases/retention/prompt.md) | 6 | 8 | The assisted response conditioned a small copy on snapshot semantics and proposed collecting evidence on a replica. |
| [Worker](../plugins/performance/skills/dotnet-performance/evals/cases/worker/prompt.md) | 6 | 7 | The assisted response traced blocking before suspension and carried cancellation through I/O. The baseline proposed draining admitted work. |
| [Benchmark](../plugins/performance/skills/dotnet-performance/evals/cases/benchmark/prompt.md) | 6 | 6 | Both questioned construction costs and semantics. The grader found gaps in the microbenchmark protocol. |

One excess flag per arm covered the pricing byref and optional LINQ rewrite. The [rubric and run commands](../plugins/performance/skills/dotnet-performance/evals/README.md) were fixed before collection. Each criterion scores 0–2 with a reason. One fresh blinded reviewer per round graded randomly ordered A/B packets including source and probe outcomes. A reviewer can still infer a method from the answer. Small samples, single draws and judgment calls limit generalization.

### Method and follow-up

Each arm had the same user request, files, model, tools, 240-second limit and conditional instruction to read the guide if available. The [adapter](../plugins/performance/skills/dotnet-performance/evals/run.py) created ephemeral workspaces with no other listed skills, disabled network for subject tools, disabled search, memories and delegation, and withheld tests, other answers, grading data and research scratch files. The sandbox allowed a local canary and denied sibling, repository and run files. Some attempts at temporary tests hit sandbox restrictions. All code cases completed and were checked again independently. Full entry text appeared in successful command output for 8/8 treatments and 0/8 baselines.

The cost included extra input. Across the first eight tasks, reported input tokens including cached context rose from 652,146 to 794,385. Cached input was 621,067 and 723,157 respectively. Output totaled 17,356 and 16,676. These are turn-level CLI counters including repeated history, not the size of a single guide. Routing was tightened to start with one guide only when the entry leaves a material question open.

- **Independent review** exposed a probe that accepted a clear-on-return flag without checking discarded bytes. The stricter consumer rejected two deliberately unwiped variants, including when they requested pool clearing. Both original solutions passed on replay, including a fault after the read began. All eight submissions passed the final probes. A mistyped benchmark filter now returns a failing exit status.
- **Fresh cases** after the first refinement scored 14/16 and 15/16. [Tenant refresh](../plugins/performance/skills/dotnet-performance/evals/fresh/expiry/prompt.md) scored 7 and 8. [HTTP streaming](../plugins/performance/skills/dotnet-performance/evals/fresh/stream/prompt.md) tied at 7. Both missed an explicit timeout test before headers. The two suggested tenant implementations passed replacement and overlapping-read checks on .NET 8. The one full HTTP method passed a stubbed payload, cancellation and caller-ownership check on .NET 11. The prose reviews made no edits. A paired repeat of the small-query review scored 5 and 7. The assisted answer still offered an optional rewrite.
- **Three-case recheck** after clarifying when to stop, cleanup trade-offs and benchmark repetition scored 19/24 without and 22/24 with the skill. The benchmark review improved from 6 to 8, the small-query review from 6 to 7 and the relay tied at 7. Both implementations passed the stricter consumer. The assisted review dropped the substitute rewrite. It still omitted a trigger for revisiting the decision. Neither relay answer explained the CPU cost of wiping excess capacity. One baseline excess flag, no assisted excess and no critical failures. All follow-up treatments read the entry and all baselines skipped it.

These rounds reuse tasks. Keep their results separate. The first candidate, follow-up and three-case snapshots had SHA-256 prefixes `ca0e8fda281c`, `84baa96e680c` and `8a6ef2714bee` using the adapter’s file digest. For the three-case comparison, use a new probed root and append `review benchmark frames` to each of the collection, blind and report commands for `cases`.

### No-change reviews and HTTP deadlines

An independent blind reviewer scored two more matched repeats on snapshot `ab5fd3628ff1`. Both treatments read the full entry, both baselines skipped it and all four left the project untouched. Both comparisons favored the skill, with no critical or excess flags.

- **Small query, 6/8 without and 7/8 with.** The assisted review kept the query and specified when to reconsider it. If it moves into a hot loop, measure elapsed time and allocated bytes on representative inputs. It described the .NET 9 fast path too broadly. The entry now separates API guarantees from configuration-dependent optimizations. One unscored assisted replay on `b4f387cfab2d` qualified the default LINQ path and kept the workload trigger and measurements.
- **HTTP proxy, 6/8 without and 8/8 with.** The [updated rubric](../plugins/performance/skills/dotnet-performance/evals/fresh/stream/checks.json) also requires a blocked destination write. Both answers proposed identical code and covered the three stalls. The assisted review additionally explained the scope of `HttpClient.Timeout` and checked response cleanup under interruption. The earlier HTTP scores used a narrower criterion.

To repeat these pairs, use the [evaluation commands](../plugins/performance/skills/dotnet-performance/evals/README.md#grade-and-repeat) with `cases review` and `fresh stream` in a new probed root. The final wording replay was a single observation, outside the paired scores.

## Selection and installation

With descriptions shown in a single-skill catalog, natural prompts opened the skill on **11/11 relevant tasks** and **0/4 controls** in the [discovery set](../plugins/performance/skills/dotnet-performance/evals/discovery.json).

The [installed-plugin test](../plugins/performance/skills/dotnet-performance/evals/README.md#check-automatic-selection-with-installed-plugins) used disposable homes with performance, dotnet, persistence, ddd and testing installed from the checkout. Each prompt ran in a new session and empty project without invocation instructions. Successful command output had to contain the full entry for a confirmed read.

| Codex configuration | CSV import, parser, endpoint | Allocation investigation | Unrelated controls |
|---|---:|---:|---:|
| CLI defaults, descriptions hidden | 0/3 | 1/1 | 0/4 |
| Descriptions shown, focused repeat | 3/3 | Unrun | 0/1 (naming) |

Under defaults the import and endpoint opened application architecture, and the parser opened neither guide. The same five Skill Forge plugins remained installed for the repeat. Other account-provided skills appeared as the cache warmed, so this small repeat cannot isolate the effect of descriptions. Reads through other mechanisms may escape the trace check. Use `codex --disable omit_skill_descriptions` for one session to show descriptions, or request `$performance:dotnet-performance` directly.

The checks above used `dotnet` 1.0.0. A separate 32-session experiment tested two alternate names, removing the architecture plugin and adding an optional cross-reference to its guide. With descriptions hidden and no project instructions, both alternate names helped on the same CSV prompt in two workspaces. Neither opened the guide for the three endpoint tasks. Removing architecture also produced no performance reads on those tasks.

The [cross-reference](../plugins/dotnet/skills/application-architecture/SKILL.md) now in `dotnet` 1.0.1 kept the original skill name. It led to full reads on both endpoint requests in the Dispatch example solution and a partial read (38 of 42 lines) in the empty workspace, all before implementation. The architecture-only control skipped performance. Each configuration ran once per selected prompt. This measures selection only, and the cross-reference depends on the agent opening architecture first.

Both marketplace installs succeeded with disposable homes and a temporary project. Claude Code 2.1.358 listed the skill and slash command, and an explicit invocation included the entry in a locally captured request. A Codex loopback check alongside four neighboring plugins showed five entries, then four with implicit invocation disabled, then five after restoration. The default CLI hid descriptions. Disabling `omit_skill_descriptions` exposed the exact description. The catalog alone did not inject the guide. These checks involved no remote model judgments. Live behavioral scores above apply to Codex.

## Runtime verification

[Run the lab and inspect the results](../plugins/performance/skills/dotnet-performance/examples/README.md). SDK 11.0.101 and .NET 11.0.1 passed all six scenario checks. Two runs completed the original 15 cases each. Single-pass aggregation measured 67.02 and 67.74 ns per 256-entry batch, versus 160.80 and 170.10 ns for materializing first. Reported allocations were 0 versus 760 B per batch in both runs.

The [expanded lookup experiment](../plugins/performance/skills/dotnet-performance/examples/README.md#lookup-a-depot-for-each-request) replaced four cases with 12. All 12 ran separately and again in a complete 23-case run. For a fresh 1,024-entry catalog, scanning won at four lookups and rebuilding won at 32 in both runs. Rebuilding allocated 22,112 B per batch. BenchmarkDotNet 0.16.0-preview.2 was used because 0.15.8 rejected net11. Short runs on one host at normal priority support local comparisons only.

The [HTTP deadline check](../plugins/performance/skills/dotnet-performance/evals/README.md#check-the-http-deadline-without-model-calls) passed all seven cases on .NET 11.0.1. Header, body and destination stalls each cancelled within 0.01 seconds of the 30-second deadline. A deliberate timer reset after seven seconds of header delay failed at 37 seconds. The handler and sink run in memory and honor cancellation. Transport performance and memory under load remain unmeasured.

The [API matrix](../plugins/performance/skills/dotnet-performance/evals/versions/Program.cs) compiled in Release and ran on 8.0.0, 9.0.0, 10.0.0 and 11.0.1. The three earlier runtimes were temporary and isolated. Diagnostics smoke checks on macOS covered runtime counters, a GC trace, stack capture, a GC dump and a heap dump with SOS root analysis. Windows ETW and Linux kernel sampling were checked against documentation only.
