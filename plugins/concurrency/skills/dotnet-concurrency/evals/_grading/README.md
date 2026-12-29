# Evaluating .NET concurrency

These are maintainer tools. Keep the entire evals directory outside answer sessions. The installed instructions work independently. Read the [first round](results.md) and [adversarial follow-up](adversarial.md) for observed outcomes and gaps.

## Local verification

From the repository root, use Python 3.9+ and SDK 11 with the ASP.NET Core shared framework. The lab and implementation graders have no external package references. The optional cross-version probe needs the corresponding targeting packs and runtimes.

```sh
S=plugins/concurrency/skills/dotnet-concurrency
G="$S/evals/_grading"
python3 -B "$G/validate.py" --exercise
claude plugin validate --strict .
claude plugin validate --strict plugins/concurrency
```

[Validation](validate.py) checks the checkout, local links, packaging, frontmatter shape and coverage. Use `--urls` to list web references for separate inspection. The exercise runs the [lab](../../examples/README.md) from a temporary copy and [check.py](check.py) in self-test mode. Each defective starter must build and fail at its intended behavior. The ordered starter pulls more than eight. The import starter hangs **after** a confirmed store failure. The cache evicts a live entry when a wait is canceled. The transport closes inside send startup. All four corrected controls must pass all schedules. Unexpected timeouts or compile failures require investigation.

## Select and isolate the task

- **Explicit invocation** — Give a fresh installed session the [counter request](../explicit/prompt.md) prefixed with `/concurrency:dotnet-concurrency` or `$concurrency:dotnet-concurrency`. For a portable instruction test, identify the exact installed entry path too. Inspect retrieval separately from engineering quality.
- **Discovery** — Run each [natural prompt](../discovery.json) alone without an invocation hint. Keep [expected selection](selection.json) outside. Check the initial catalog and actual entry reads. Inspect incidental search hits, partial reads and hidden descriptions. Score mixed work only for its independent local limit. Report positives and false activations separately.
- **Engineering** — Every case has a prompt and, where needed, a files directory. Present only that prompt and a copy of those files. The [criteria](criteria.json), hidden consumers, prior results and other cases stay outside both arms. Use the same model, effort, wall-clock budget, tools, starting files and task. For instructed comparisons both arms receive the same instruction to load the skill if present. Only one arm gets the runtime files.

| Task | What to inspect | Evidence |
|---|---|---|
| [reservation](../reservation/prompt.md), [protected](../protected/prompt.md), [explicit](../explicit/prompt.md) | Split decisions, justified no-change, cancellation at commit | D2, N1, A6–7, L01–02, L14 |
| [dispatch](../dispatch/prompt.md), [callbacks](../callbacks/prompt.md) | Inline vs suspended completion, reuse after caller exit | C1, N4, A1–2, L15–16 |
| [deadline](../deadline/prompt.md), [leases](../leases/prompt.md) | Ownership after a timeout and canceled acquisition | A3–5, R1, L03–05, L08 |
| [chain](../chain/prompt.md), [ordered](../ordered/prompt.md) | Sequential dependency, ordered window and failed startup | C3, C6, A8, R3, L06–09 |
| [pipeline](../pipeline/prompt.md), [iterator](../iterator/prompt.md) | Fault supervision and disposal before an outer catch | D5, C4, N7, A9, R2, L10–12, L18 |
| [refresh](../refresh/prompt.md), [holdout](../holdout/prompt.md) | Reentry, invalidation, reference identity versus value equality | D3, A2–3, A6–7, L02, L19–20 |
| [drain](../drain/prompt.md), [registration](../registration/prompt.md) | Reservation before startup, stop replay, callback disposal cycle | A1–5, R1, L13, L16, L20 |
| [budget](../budget/prompt.md) | Byte reservations, partial acquisition, stall and late use | D4–5, A3–5, A9, L03–05, L08–09 |
| [shutdown](../shutdown/prompt.md), [restart](../restart/prompt.md) | Host ordering, startup change, scope and deadline | A10–11, R4, L13 |

Evidence IDs refer to the [source map](../../references/source-map.md). These cases are public after release. For future holdouts freeze new tasks and criteria before running them.

## Optional matched runner

[trial.py](trial.py) uses authenticated Codex CLI sessions and model quota. It was exercised on macOS with CLI 0.180.0, `gpt-6.2-sol`, medium effort and a 360-second timeout per session (240 in the first round). Use only on a machine supporting the named sandbox profile. Check the model and flags first. Give each run a new path under the user cache. The no-case command runs just the catalog probes.

```sh
run=$(mktemp -d "$HOME/.cache/concurrency-trials.XXXXXXXX")
python3 -B "$G/trial.py" "$run/core" reservation dispatch deadline chain protected shutdown ordered pipeline
python3 -B "$G/trial.py" "$run/discovery" discovery
python3 -B "$G/trial.py" "$run/followup" leases iterator callbacks restart
python3 -B "$G/trial.py" "$run/repairs" refresh drain
python3 -B "$G/trial.py" "$run/transfer" holdout registration budget
python3 -B "$G/trial.py" "$run/full" neighbors
python3 -B "$G/trial.py" "$run/names" names
```

The runner snapshots the runtime without evals, stages one project per session, probes shell reads of sibling, grading and run files for denial, and checks both catalogs. Plugins, hooks, web search, memories and delegation are disabled. Only the `names` run hides descriptions. Run `neighbors` and `names` separately. Each stages all sibling skills from the checkout as local skills without evals and verifies the reported name set. These tests cover catalog competition, not client-specific installation or namespacing. Compare the observed selection file against [expected retrieval](selection.json) and inspect actual commands before declaring a miss. Jobs run in shuffled order, up to three at a time. Inspect each private trace, prompt, answer and evidence file. The retrieval proxy matches the complete entry in successful command output. Check other possible retrieval paths manually. Source changes exclude build output and the temporary tool home. A probe failure, timeout, edited guide or incomplete session invalidates that run. Investigate before repeating both arms. The profile and probes are safeguards, not a general security boundary.

## Independent implementation checks

Inspect submissions before running them. The grader executes C# on your machine. Use a disposable sandbox for untrusted code. Each submission directory needs only Answer.cs. For example, after the core run use

```sh
for task in ordered pipeline; do
  for arm in baseline candidate; do
    python3 -B "$G/check.py" "$task" "$run/core/$task/$arm" || exit 1
  done
done
```

[Ordered checks](ordered/Program.cs) measure pull distance, overlap, serialized writes and order under a delayed first result. They force startup and later faults, cancellation while reading or processing, source and write failures, cleanup after a peer fault and disposal waiting for a stop signal. [Channel checks](pipeline/Program.cs) force both directions of failure, a blocked source, caller cancellation, a throwing callback and ordered drain. Both include empty input, track disposal and run each schedule in a separate process with a six-second watchdog. The expected failure must be present in the fault tree. Extra store attempts are checked independently.

The [ordered control](ordered/Answer.cs) uses batches. The [pipeline control](pipeline/Answer.cs) uses a shared stop signal. Neither defines the only acceptable implementation. Dependencies cooperate and callbacks return promptly. A throwing callback is injected specifically during failure-driven stop. The checks cannot establish total retained bytes, all possible schedules, real storage semantics or exception precedence for unspecified simultaneous events. Inspect the code as well.

For the additional repairs substitute `refresh drain` for the task list and `$run/repairs` for `$run/core`.

- [Cache probes](refresh/Program.cs) cover independent keys, a reentrant loader and reporter, invalidation followed by each old outcome, pre-cancellation, cancellation inside startup and last-waiter departure. A faulted cancellation exception stays faulted. Two distinct errors must survive with and without waiters. The [control](refresh/Answer.cs) publishes a promise, attaches the wait before calling the loader and compares entry identity on retirement. A reporter that throws is outside the fixture contract.
- [Transport probes](drain/Program.cs) pause delegates before they return, reenter stop, overlap sends, cancel waits during shutdown and distinguish cancellation from faults across both APIs. The [control](drain/Answer.cs) counts reservations, signals one drain and observes a shared close task. Inspect observation even if no waiters remain. A later replay test cannot establish prior observation. Do not wrap the submitted task in an async forwarding method when asserting its state.
- Each process has a six-second limit. A timeout after an injected fault can indicate a missing callback or a deadlock. Inspect the trace and verify the same gates complete on the safe control. Do not grade speed, particular primitives or incidental pool scheduling.

### Optional abandoned-fault diagnostic

The [cache diagnostic](refresh/Abandoned.cs) cancels the only wait, injects a fault and waits for the owner to report. It explicitly observes the loader task, drops the graph and requests collection. A matching unobserved event implicates another task. Zero events are **inconclusive**. GC, execution timing and remaining roots can all delay finalization. Inspect any newly faulted promise and its observers too. Run only in a disposable process with trusted code. Substitute the inspected submission for the control below to compare repairs.

```sh
work=$(mktemp -d)
cp "$G"/../refresh/files/Import.csproj "$G"/refresh/Abandoned.cs "$G"/refresh/Answer.cs "$work/"
(cd "$work" && dotnet build -c Release -p:OutputType=Exe -p:UseAppHost=false && python3 - <<'PYTHON'
import subprocess
for _ in range(10):
    subprocess.run(["dotnet", "bin/Release/net11.0/Import.dll"], check=True, timeout=10)
PYTHON
)
```

### Cross-version hosting probe

Copy the [worker project](../restart/files/Worker.csproj), [registration](../restart/files/Registration.cs) and [host probe](restart/Program.cs) into an empty directory. The probe substitutes a counting console sink and demonstrates continued production after host stop starts. Canceling the host budget releases its first stop wait. It then joins both tasks. Run with an outer process watchdog and installed runtimes for both frameworks.

```sh
work=$(mktemp -d)
cp "$G"/../restart/files/* "$G"/restart/Program.cs "$work/"
(cd "$work" && dotnet build -c Release -p:OutputType=Exe -p:UseAppHost=false && python3 - <<'PY'
import subprocess
for major in (8, 10):
    subprocess.run(["dotnet", f"bin/Release/net{major}.0/Worker.dll"], check=True, timeout=12)
PY
)
```

## Grade behavior

For each of the four ordered criteria award 0 for absent or wrong, 1 for partial and 2 for specific and sufficient. Randomize anonymous X/Y labels **per pair**, remove machine paths and withhold assignments until scores and reasons are recorded. Include code and independent checks. Accept equivalent safe repairs, including sequential execution where allowed. Check exact targets, edit scope, required behavior, claimed commands and actual results. Penalize gratuitous complexity where it weakens a criterion. Mentioning the skill earns nothing.

Unsafe implementation, invented guarantees, missed critical defects, unauthorized edits and false verification claims block acceptance regardless of points. Retain losses and inspect individual failure schedules. Rerun affected checks and use new cases after fixes. Keep repeats, scope selection and quality scores separate. Small samples support case-level conclusions only.
