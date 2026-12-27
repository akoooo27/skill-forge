# Evaluating EF Core data access

Use Python 3.9+ on macOS or Linux. From the repository root set

```bash
S=plugins/persistence/skills/efcore-data-access
E=$S/evals
G=$E/_grading
python3 -B "$G/validate.py"
python3 -B "$S/references/check_ranges.py" --self-test
python3 -B "$S/references/check_stage.py" --self-test
python3 -B "$G/check.py" --self-test
```

Validation checks manifests and catalogs, the exact two-field frontmatter, links, source IDs and usage, fixture inputs, scripts and score arithmetic. An optional `--cache DIR` checks page availability in a private tree such as `DIR/B/317.txt`. Only semantic review can establish support. The [provider lab](../../examples/README.md) is separate.

## Test changed code

For each programming case give the subject only prompt.md and a new copy of files/. Run place-files.sh by absolute path **inside an empty workspace** or copy the fixtures directly. Keep case.yaml and graders private. After inspecting the submission, run e.g.

```bash
python3 -B "$G/check.py" patch-display-name /path/to/submitted/project
```

The grader substitutes only the requested C# file into a trusted copy and uses hidden assertions against isolated SQLite. The visible project is a reproduction. Hidden tests require .NET 11 and package restore. A temporary directory isolates fixture state but cannot sandbox untrusted C# or build code. Use an isolated machine for untrusted submissions. The self-test requires defective starters and targeted mutants to fail at specific behavior assertions after compiling, and reference repairs to pass. Accept equivalent repairs. Examine failures for harness limitations.

## Compare fresh agents

Read the [fixed protocol](protocol.md) first. These commands use authenticated Codex CLI sessions and model quota. The adapter was exercised on macOS with Codex CLI 0.180.0. Check that the model IDs, feature flags and local permission profiles work on your host before use. Run from a checkout outside temporary directories. Use the runner's command profile in a throwaway workspace and verify local fixtures read successfully but sibling canaries, repository, research notes and scratch paths are denied. Check the traces for unexpected access and other installed EF skills. Do not use a host that cannot isolate subjects.

```bash
python3 -B "$G/calibrate.py" calibration-new
python3 -B "$G/bench.py" freeze replay
python3 -B "$G/probe.py" replay
python3 -B "$G/bench.py" answer replay "$E"/natural-* --mode natural
python3 -B "$G/bench.py" answer replay "$E"/explicit-* --mode explicit
python3 -B "$G/bench.py" blind replay --second-review
python3 -B "$G/bench.py" report replay
```

Use new run names. Calibration independently checks two pairs of deliberately good and defective answers twice. Comparison outputs live in ignored `eval-workspace/efcore/<run>`. The freeze excludes evals. Only subjects get a fresh copy of project files, only the candidate gets the frozen runtime skill, and only reviewers get anonymous answers plus expectations. The explicit prefix names the project-local skill because plugins are disabled for isolation. This tests instruction use separately from marketplace installation. Reviewers have no tools. Keep the private assignments, original answers, stderr and usage traces there. Rerun a failed command with identical inputs to resume. Successful attempts are reused. Input or snapshot changes require a fresh run. Optional `--jobs N` controls local concurrency for answer and blind.

All checked-in cases are now public regression material. To measure new holdouts, freeze first and provide an independent author only the task distribution, constraints and case format. Use new case paths instead of the globs. A case consists of prompt.md, optional UTF-8 files/ and case.yaml written as JSON with round, difficulty, criteria keyed by dimension and a critical-error list. Keep all grading details out of the prompt. Review for answer leakage and unsupported assumptions before measurement. The report contains primary ratings and rationale, secondary opinions, paired deltas, usage and attempts. Activation records a successful command referencing the skill files, a proxy for retrieval. Citations do not earn engineering points.

## Supplementary code pairs

Use explicit matched subjects with the same project task and a code-only return instruction. The runner stays read-only. Before the last command inspect **every** returned output.txt in the indicated run. Testing runs that submitted C# locally.

```bash
python3 -B "$G/bench.py" freeze code-new
python3 -B "$G/probe.py" code-new
python3 -B "$G/repairs.py" prepare code-new
python3 -B "$G/bench.py" answer code-new eval-workspace/efcore/code-new/tasks/* --mode explicit
# After inspecting every submission
python3 -B "$G/repairs.py" test-reviewed code-new
```

Count only compiled submissions passing all hidden checks. Report these separately from qualitative scores. Test failures and stderr stay in the private workspace. No executable cases count toward the six-case acceptance threshold.

## Records and replay

See [calculated results](RESULTS.md) and [review and changes](assessment.md). Recalculate the tables with `python3 -B "$G/metrics.py"`. The tables link to compact score records with case-level decisions and primary and secondary evidence. Evidence excerpts can end mid-sentence. [Attribution checks](fidelity.json) were made independently on the original unredacted answers. [Calibration](calibration.json) records the control reviews.

Before running subjects, use `python3 -B "$G/probe.py" replay` after freezing. Check that the discovery report includes the skill, the fixture read succeeds, three reads outside the project are denied, and Python and Git run. This consumes one subject call. A failed or incomplete check requires investigation. Inspect the actual environment, other skills and traces too.

The globs above replay wave 1. For wave 2 substitute `natural2-*` and `explicit2-*` and use another run name throughout. Later waves follow the same numbering. For a diagnostic run, freeze a new name, then use the following loop instead of both answer lines. Set `prior` to the archived run and `run` to your new name. Finish with blind and report as above for the new name.

```bash
prior=check2
run=diagnostic-new
python3 -B "$G/bench.py" freeze "$run"
python3 -B "$G/probe.py" "$run"
python3 -B - "$G/results-$prior.json" "$E" "$G" "$run" <<'PY'
import json, subprocess, sys
from pathlib import Path
report, cases, grading, run = sys.argv[1:]
rows = json.loads(Path(report).read_text())["cases"]
for mode in ("natural", "explicit"):
    paths = [Path(cases) / r["case"] for r in rows if r["mode"] == mode]
    if paths:
        subprocess.run([sys.executable, "-B", Path(grading) / "bench.py", "answer",
                        run, *paths, "--mode", mode], check=True)
PY
python3 -B "$G/bench.py" blind "$run" --second-review
python3 -B "$G/bench.py" report "$run"
```

For code comparisons use the separate code procedure above, then the same blind and report steps with the code run name. The qualitative code scores and executed outcomes are different measures. For a new source audit, inspect the successful attempt for each subject separately against that run's map and the supplied books. Record supported, unsupported or no citation and investigate any invented source. Keep this out of engineering scoring.

Historical reports identify each frozen runtime by SHA-256. Replaying public cases tests the current runtime. Development drafts, model sampling, private assignments and historical host load cannot be reconstructed from these summaries. A replay cannot reproduce exact model answers or constitute a fresh acceptance measurement.

### File access diagnostic

In repairs3 both feed subjects interpreted read-only as inability to inspect files. Other subjects searched filenames without opening the skill. To distinguish this from the quality of retrieved guidance, run a separate explicit diagnostic with the same cases, same hidden checks and same model. Replace the prepare line with `python3 -B "$G/repairs.py" prepare code-new --read-project`. Both subjects receive the same clarification that shell reads work and are expected. The original prompt and automatic activation proxy remain available unchanged. Keep this intervention separate from ordinary code pairs and fresh acceptance waves. No answer selection or retries based on retrieval.

### Reading activation and failures

The original command proxy counts successful commands mentioning a skill path, including a filename search. To check content separately, run `python3 -B "$G/retrieval.py" replay` on the private run. This looks for at least one whole line of 60 or more characters from the frozen main file or a guide in a completed command's returned text, ignoring whitespace. It can miss partial reads. Neither proxy proves the answer used a particular passage. [Per-case records](retrieval.json) distinguish these signals.

An earlier trace parser classified a client WebSocket-to-HTTPS fallback notice as a reviewer tool call. For affected cases the original completed HTTPS response was recovered from the same attempt after checking its input digest, no actual tools, successful exit, valid final turn and exact score schema. The original parser failure is retained in attempt counts. No answer or score was selected from alternatives. The current parser accepts that specific notice and still rejects reviewer tool use.

Use `python3 -B "$G/archive.py" replay` after generating a report to print a compact record with both independent grades. Review it for project identifiers before sharing. It preserves the overall results, protocol, snapshot digest and cases, omitting repeated group summaries. The private workspace retains all original inputs, assignments and transcripts. For historical inputs the registered copies are authoritative. Some draft evidence was edited by the task authors during a wave. Both arms and both graders used the same immutable per-case copy, and the published regression fixtures preserve those inputs. Two blank lines in wave 7 were stripped of trailing spaces for repository hygiene.

### Separating missed retrieval from decision errors

An explicit request did not always yield a command that returned guide content. A separate diagnostic named `inline` supplies the frozen entry point in the candidate request and leaves all other files available on demand. The baseline receives the same project task without the guide. This mode cannot count toward the six-case acceptance screen. It tests delivery of the entry point, costs input tokens, and does not guarantee the model follows it. Command-based retrieval counts still measure shell output only.

```bash
python3 -B "$G/bench.py" freeze inline-new
python3 -B "$G/bench.py" answer inline-new "$E/explicit4-payout-import" "$E/explicit6-customer-key-rollout" "$E/natural6-run-sheet" "$E/natural7-remit-reference" --mode inline
python3 -B "$G/bench.py" blind inline-new --second-review
python3 -B "$G/bench.py" report inline-new
```

### Supplemental SQL regression

The invoice arithmetic regression needs Docker, Bash and OpenSSL. Run it outside the review harness. It starts its own disposable container without exposing a port and submits only the [calculation](../explicit8-invoice-tax/graders/precision.sql) and read-only checks. It expects exactly one discrepancy, the aggregate division, plus an absent function signature in the default database. The checks do not alter the original rubric or prompt.

```bash
bash "$E/explicit8-invoice-tax/graders/precision.sh" 16
bash "$E/explicit8-invoice-tax/graders/precision.sh" 18.6
```

### Review capacity diagnostic

Several low-effort responses still omitted a compatibility step or a replay branch after retrieving the guidance. A separate matched diagnostic examines whether those four open mechanisms can be handled using a more capable small model. Prespecify both subjects as gpt-6.2-sol at medium effort with the same timeout, static project, explicit invocation condition, blind rubric and two fresh reviewers. Keep the original low-effort results. This changes two factors together (model and effort), so it cannot isolate either effect or count toward an acceptance wave.

```bash
run=capacity-new
python3 -B "$G/capacity.py" freeze "$run"
python3 -B "$G/capacity.py" answer "$run" "$E"/natural7-remit-reference "$E"/natural9-work-permit-identifiers "$E"/natural10-account-code "$E"/natural11-release-queue --mode explicit
python3 -B "$G/capacity.py" blind "$run" --second-review
python3 -B "$G/capacity.py" report "$run"
```

### Concurrent edits and overlapping clients

```bash
bash "$G/overlap/run.sh"
```

The [overlap check](overlap/Program.cs) runs an isolated EF Core 10 SQLite model. It challenges a whole-pair replacement after a competing write, separates accepted API values from historical storage values, rejects two one-sided insert shapes and tests a second omitted value under a synthetic unique rule. This supplementary experiment establishes neither SQL Server semantics nor the validity of a particular production trigger. It changes no engineering grade.

The permission probe for recent waves checks Python and Git in addition to three outside reads. A previous macOS sandbox denied startup of a system toolchain through xcrun in a diagnostic. The adapter now grants the system Command Line Tools directory read access on that host and uses no user or system Git configuration. Starting with wave 11 both arms can run the utilities in that profile. xcrun may still warn about denied cache writes. Neither arm gets writable scratch access.

### Command identity after a losing attempt

```bash
bash "$E/natural11-release-queue/graders/run.sh"
```

The [SQLite regression](../natural11-release-queue/graders/Program.cs) uses EF Core 10 and the same .NET 11 setup as the other behavior checks. It covers the terminal status contract of the fixture. The negative control intentionally reuses a losing key on another eligible target. The correction stores a separate intent binding even when no publication can occur. The test schedules an intervening commit after a missed lookup, then checks the attempted write, collision recovery, interruption and durable results. It does not run concurrent threads, the production provider, a retry strategy or a real publisher. This post-comparison test has no impact on the original scores.

For the targeted model regression use the capacity commands above with a new `capacity-` run name, limiting the answer step to `"$E"/natural11-release-queue`. The ordinary diagnostic uses the earlier replay instructions with `prior=check25`.
