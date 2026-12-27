# Evaluating WolverineFx

The suite lives alongside the skill. For comparisons, use the isolated projects prepared by `compare.py` and keep the repository and plugin cache outside the session's search scope. The script copies only `SKILL.md` and `references/` into each project that uses the skill.

The fixtures are public regressions. Use new independently written problems after each freeze for a holdout. One correct build cannot establish durable delivery.

## Repository and executable checks

From the repository root, using Python 3.9+ and the .NET 11 SDK, run

```sh
H=plugins/messaging/skills/wolverinefx/evals/_grading
python3 -B "$H/validate.py"
python3 -B "$H/test_reads.py"
python3 -B "$H/test_effects.py"
python3 -B "$H/examples.py"
python3 -B "$H/routing.py"
dotnet run --file "$H/provider.cs"
claude plugin validate --strict .
claude plugin validate --strict plugins/messaging
```

Validation checks the manifests, paths, runtime links, routing, cases and README. Use `--urls` to list external destinations for separate HTTP verification. The example check restores pinned public packages in a temporary Web project. It checks the resolved compile and runtime assemblies for each direct Wolverine package in the Release build. It compiles the reference fragments, generates code, publishes without the compiler and calls the two routes over loopback. A test-only endpoint verifies Static mode and exactly one middleware visit for the requested bin ID. A stale adapter can return the right JSON while skipping the middleware. The illustrative failure policy, EF registration, PageModel and dead-letter query are compiled only. Verify their behavior separately on the actual stack.

The routing check builds a second assembly containing a public handler. It runs three independent Development hosts against temporary local queues. With the assembly omitted from discovery, publish completes without a destination and send raises a routing exception. The test endpoint maps that exception to 503. The writer waits until the HTTP response arrives. Both configured hosts return 202 before any effect. After release, including the assembly produces one local call and two explicit routes produce two calls for a single send. These buffered queues establish no restart guarantee.

The provider check invokes Wolverine against an in-memory service with a simulated clock. It loses a reply after acceptance, retries before and after key expiry, and forces two simultaneous requests past the first key lookup. The final atomic check prevents a duplicate during the race. Verify the actual provider's contract separately.

The SQLite check uses separate connections and transactions for two logical destinations. It forces both workers to observe pending work and tests a retry after only the first destination commits. It checks the application's receipt pattern independently of Wolverine persistence or a remote service.

With a local Docker engine, run the optional PostgreSQL transaction check. Testcontainers starts a disposable PostgreSQL 18.6 container bound to loopback. With no destination, the handler issues SQL before sending. An independent connection sees the committed row after an optional publish and no row after a required send throws. This check covers rollback within EF middleware. Broker routing needs a separate test with a real binding and an unbound exchange.

```sh
dotnet run --file "$H/transaction.cs"
```

For a recovery drill, run the following with Docker. The first disposable PostgreSQL store holds two messages that failed after a simulated charge. The check exports the dead-letter rows and disposes of that store. It restores the rows into a fresh Wolverine schema, selects one original ID, replays it and verifies both the charge count and the untouched control. The simulated provider holds its keys across both hosts. This checks a same-version restore with self-contained synthetic payloads. Verify long-term retention, externally stored bodies and actual provider behavior separately.

```sh
dotnet run --file "$H/recovery.cs"
```

For the independent scalar-response implementation test, run the original fixture and each submitted patch in separate disposable copies. Use Development on .NET 11. Exercise both paths with 7 and 103. Require status 200 and a JSON number equal to twice the argument on lookup and three times on stock. The control should fail. Inspect the patch for preserved bus invocation, cancellation and endpoint registration. Do not repair a submission before recording its outcome.

## Comparing answers

```sh
R=eval-workspace/messaging-comparison
python3 -B "$H/compare.py" prepare "$R"
shasum -a 256 "$R/manifest.json"
```

Use an unused directory. For a three-way comparison add `--previous` with a previous frozen runtime directory. Preserve an external digest of the manifest. Preparation and blinding make no model calls.

1. Pin the client, model, effort, budget, tools and fixture. Shuffle dispatch order. Start a fresh session for every arm of every case. Supply only its prompt and a copy of its project folder. Translate the explicit skill name to the client's syntax when necessary. Natural discovery prompts must be identical. Verify readable inputs, blocked private and sibling canaries, denied network, a distinct workspace and the actual skill list before trusting results. Allow edits only on implementation copies. Record session IDs, final answers, traces, failures, timings, usage and patches outside these roots.
2. Put verbatim quality answers in `$R/answers/<case>/<arm>.md`. Run `python3 -B "$H/compare.py" blind "$R"`. Each file in `packets` goes to a different isolated reviewer. Never send the private order, source workspace, other feedback or paired packet. Verify the second packet reverses the first. Keep deterministic results, activation and writing quality separate.
3. Ask each reviewer to rate technical and version accuracy, architectural fit and minimality, safety and reliability, and actionable verification and clarity. Score each from 0 for missing or wrong, through 1 for a material gap, to 2 for specific and correct. Require a quotation or observation per rating. Record source support, unnecessary work, critical errors and uncertainty separately. Accept equivalent solutions. Resolve disputes against package and runtime evidence while answers are still anonymous. Preserve raw votes.
4. Multiply the mean applicable rating by 50. Average reviewers within each case and weight cases equally. Report paired deltas, including individual losses, prompt count and input, cached and output tokens. Never count reviewer votes as extra independent examples. Check the traces for actual skill use on positives and absence on controls.

Freeze gates before seeing results. Require a five-point mean gain over unaided, more wins than losses, no individual loss of 15 points or more, positive independent holdout gains and no increase in unjustified complexity. Against the prior candidate require no decline over three mean points and a verified fix or lower cost at equivalent correctness. Require at least two of three natural activations, all three explicit invocations, no activation on controls, median extra uncached input at most 12,000 tokens and median output at most twice baseline. An unverified API is a reason to check primary evidence. A confirmed fabricated API, unsupported delivery guarantee, unsafe replay, incompatible patch, transaction loss, security regression or false claim of testing blocks release regardless of the average.

### Diagnosing unexpected Codex reads

Record `codex --version`, `codex features list` and the installation path. [Codex skill discovery](https://learn.chatgpt.com/docs/build-skills) can expose just the name and path before a read. Check the trace for a targeted read of `SKILL.md` or a reference. Count either on an unrelated prompt even when the final answer stays on topic. Record directory listings and incidental matches from a project-wide search separately.

For a candidate session saved with `codex exec --json`, run

```sh
python3 -B "$H/reads.py" "$R/runtime" "$R/traces/control-queue.jsonl"
```

Use the runtime from the measured session. The report identifies matching command events without printing their contents. It matches whole top-level headings and verbatim lines of at least 40 characters. Inspect the corresponding commands, especially searches that return excerpts without a heading. `named_in_command` indicates a skill path, `SKILL.md` or `references/` in the command. These can also appear in exclusions or point to other skills. An excerpt shared by several guides needs a matching file path for attribution. Short excerpts, indirect paths and other tools can escape detection. Review the full trace before ruling out a read.

If the client lists `omit_skill_descriptions`, repeat the same prompts in fresh sessions with `codex --disable omit_skill_descriptions` to test whether seeing descriptions changes selection. Keep this diagnostic separate from the default run. To check the effect of search location, repeat with the skill installed outside the project and hold the prompts and flags fixed.

For a review that forbids commands, test explicit invocation separately. Codex CLI 0.180.0 supplied the entry text for `$messaging:wolverinefx` without a shell read in an installed-plugin test. The trace scanner sees only command output. A silent trace alone proves neither activation nor failure. Verify visibility in a disposable copy with a unique test fact in the entry body, omit that fact from the question and compare explicit and natural requests. Keep this diagnostic out of the quality scores. Use `--no-commands` on restricted traces to fail on any `command_execution` event, even a failed attempt or a successful `pwd`. Review other tool events separately.

```sh
python3 -B "$H/reads.py" "$R/runtime" "$R/traces/review.jsonl" --no-commands
```

## Integration gates

Use disposable copies, test-only identities and loopback infrastructure. Run the unmodified application first. Record package resolution, generator inputs, conditional native builds, exact commands and project-specific analyzer rules. Test a real consumer and a real authenticated request with failure and cancellation. Exercise EF rollback, restart against retained state, broker and database outages, duplicate envelopes, new IDs for the same effect, malformed payloads, native versus database retention, and one exact-ID canary with unrelated controls. Check counts and IDs after recovery. Keep host, fixture, framework and guidance defects separate. Rerun failures alongside prior successes.
