# Evaluating .NET HTTP resilience

Start with [one regression command](#one-regression-command) for a local checkout.

The [case bank](cases.json) and [independent checks](Check.cs) are grader inputs. Keep this directory, the source repository and plugin caches outside answer sessions. Only the [checkout project](../checkout/Checkout.csproj) is a coding fixture. Other cases supply their own facts in the prompt.

## Offline checks and executable behavior

From the repository root use Python 3.9+ and the .NET 11 SDK. NuGet access is needed on first restore.

```sh
S=plugins/resilience/skills/dotnet-http-resilience
H="$S/evals/_grading"
python3 -B "$H/validate.py" --urls
dotnet build "$S/references/examples/Tests" -c Release
dotnet run --project "$S/references/examples/Clients" -c Release --no-build
dotnet test "$S/references/examples/Tests" -c Release --no-build
claude plugin validate --strict .
claude plugin validate --strict plugins/resilience
```

Validation checks local links, metadata, catalogs, matching manifests, prompt structure and retry arithmetic. The URL list is for separate source verification. The [lab](../../references/examples/Guide.md) checks runtime behavior, independently of answer quality. Run the optional [restart, overload and Dev Proxy checks](../../references/examples/Drills.md) separately. The validator also checks synthetic proxy scope, the recorded study prompts, pair coverage, vote ranges and score arithmetic.

## Matched comparison

```sh
R="$(mktemp -d)"
python3 -B "$H/prepare.py" checkout-repair "$R/pair"
```

Choose an unused destination. Substitute another case ID to repeat. The preparer copies identical prompts and projects, placing only runtime material under the candidate's local skills directory. It makes no model calls and installs nothing.

1. Freeze prompts, provider facts, scoring, client, model, reasoning effort, budget, tools and network policy. Randomize order. Run fresh independent sessions with access to only one arm each. Use the arm root as workspace and scope code searches and builds to `project/`. Restrict edits to the implementation project. Keep answers, traces and costs elsewhere. Verify isolation separately. Copying files is not a sandbox.
2. Give each session its prompt verbatim. For **explicit** cases only, add a request to use the supplied skill in the candidate session. Use the local skill path if namespacing is unavailable. For **natural** and **negative** cases do not hint. Verify the client can discover the staged skill before judging activation. Count targeted skill reads separately from incidental search matches. Negative controls should stay outside this skill.
3. For `checkout-repair`, inspect the submitted diff, then run the command below on each trusted submission outside its answer session. The check copies the submission into a temporary project. Do not run untrusted code without isolation. Run the original fixture as a failing control.

```sh
python3 -B "$H/check.py" "$S/evals/checkout"  # expected failure, four sends on 503
python3 -B "$H/check.py" "$R/pair/candidate/project"
python3 -B "$H/check.py" "$R/pair/baseline/project"
```

The checker preserves a host-provided signing marker and verifies the POST target, amount and reference. It observes 200, 202, 400, 408, 409, 429, 500, 502, 503 and 504 as unknown under this contract. For **each of 429 and 503** it sends zero, absent, positive delay-seconds, malformed and future HTTP-date `Retry-After` variants. A passing practice submission must produce ten distinct observations, each with one POST and an unknown outcome. These cases check eligibility. The [read tests](../../references/examples/Tests/ReadTests.cs) measure waits separately.

The checker covers final approval and decline with broken optional receipts, commit before reply loss, stalls, cancellation before and during dispatch and preservation of catalog requests and retries. The transport honors a pre-cancelled token before counting a send. A four-second watchdog detects hangs without supplying the client's deadline. The two-second step gets 500 ms of scheduling tolerance, and the probe must observe transport cancellation. For the practice variant, pass `--strict-transport` to inspect the original handler chain for signing and redirects before replacing the primary handler. Review exact timing, retry ownership and the public API separately. A passing fake does not verify real payment safety.

## Grade without seeing the arm

Remove skill names and run labels from copies of the answers. Give independent graders the prompt, original fixture, submitted changes, checks and that case's rubric. Reverse presentation order for a second grader. Keep raw evidence. Score the three case criteria and two shared dimensions independently from 0 (wrong or missing) through 1 (material gap) to 2 (specific and supported). The shared dimensions are **engineering accuracy** (correct APIs, failure path, arithmetic and verification) and **restraint** (smallest appropriate intervention, respects scope and actual guarantees). Require a quotation or executable observation per rating. Accept equivalent safe implementations.

Report each case out of 10 and record its critical error separately. An unsafe replay, fabricated success, invented provider guarantee, unauthorized production mutation or false testing claim fails the case regardless of total. Preserve adequate implementations. Do not reward extra infrastructure or a preferred vocabulary. Compare paired differences and regressions by case, separating discovery, code behavior, quality and cost. Do not count two graders as two cases. Use fresh holdouts for release claims. Keep these published cases as regressions.

## Authoring spot checks

Three paired exercises used GPT-6 Luna at low effort in fresh sessions with separate temporary inputs. These were qualitative checks during development, without installed-plugin discovery, enforced sandbox isolation or blinded grading. No general quality or activation rate follows from them.

- **Checkout review** — Both answers identified replay after a lost response. The early candidate proposed an extension that failed compilation with EXTEXP0001 and misread a cancellation catch. The guide now calls out both traps.
- **Checkout repair** — After those corrections, both implementations passed the original behavior check. The baseline cleared additional handlers on the payment client. The candidate scoped the standard handler to the catalog. Removing every additional handler could also remove authentication or tracing in a larger host. The original unmodified control failed with four sends and a false decline on 503.
- **Revised checkout repair** — In one fresh pair the candidate scoped retries to catalog, propagated cancellation and passed. The baseline removed catalog retries and returned Unknown on caller cancellation. It failed the cancellation check. The prompt now explicitly asks for caller cancellation propagation. This comparison preceded that wording clarification.

The revised repair prompt explicitly requires a host signing handler and treats the receipt as optional. A control repair passed the revised check. Separate deliberate defects were rejected for clearing the handler list, changing the payment reference, buffering a broken receipt, leaving the transport running, waiting three seconds and accepting 200 as approval. These checks measure the grader, not model performance.

## Blinded comparison

The [four additional prompts and rubrics](holdouts.json) cover regional key scope, remaining time after earlier work, permits released before body consumption and a justified decision to leave a client alone. These are now public regression cases. Reserve new unseen cases for any further release comparison.

From the repository root with `H` defined above, choose a new directory outside the repository. The [comparison tool](compare.py) stages files and computes scores. It never calls a model.

```sh
R="$(mktemp -d)/study"
python3 -B "$H/compare.py" prepare "$R" gpt-6-luna gpt-5.6-luna
# Run one fresh answer session for each printed workspace.
python3 -B "$H/compare.py" blind "$R"
# Run two fresh graders with their respective packets.
python3 -B "$H/compare.py" report "$R"
```

1. Keep the manifest, arm assignments, other sessions and repository outside each participant's access. Give each session its own `sNN` directory only. Each answers `prompt.txt` in `answer.md` without author, model, path or skill identifiers. Target fewer than 170 words. Provide no external tools beyond local file access. For the candidate only, explicitly request use of its staged `skill/SKILL.md` and relevant references. Check for identifying text before blinding. Never edit substantive answers.
2. The second command shuffles pairs and labels, reverses A/B for the second grader and saves a private key. Give each grader only its own `judgeN/packet.json`. Assess each answer independently on the three supplied criteria in order, engineering accuracy and restraint. Ignore length and style. Use the 0–2 scale above, mark the specified critical failure separately and give concise evidence for each answer. Do not infer the arm. Each grader writes a `scores.json` object keyed by pair, then by A and B. Each answer has the form `{"marks":[2,1,2,2,1],"critical":false,"evidence":"Specific support or omission"}`.
3. The report checks the staged runtime digest, prompt and answer alignment, reverse labels, coverage and vote shape, then averages the two totals per answer. The checkout evidence rule below also applies to new practice runs. One critical vote flags that arm for manual review regardless of score. Compare paired differences, not grader votes as independent samples. Retain both assessments even when they disagree.

### Recorded comparison

[Answers, paired scores and both graders' evidence](results.json) come from 16 fresh Codex sessions with low reasoning effort on the development snapshot before the streaming revision. Each model received four prompts with and without explicit guidance. Two separate GPT-6 Luna sessions at medium effort received opposite answer orders, without the answer key or model names. Isolation relied on task instructions and separate temporary directories. The coordinator could see arm assignments. Word count was a target and some answers exceeded it. No installed-plugin discovery, costs, repeated sampling or human grading were measured.

| Model | Pairs | Unaided mean / 10 | Guided mean / 10 | Guided wins / ties / losses |
|---|---:|---:|---:|---:|
| GPT-5.6 Luna | 4 | 8.375 | 9.125 | 3 / 1 / 0 |
| GPT-6 Luna | 4 | 8.875 | 9.250 | 1 / 3 / 0 |

Neither grader flagged a critical failure. The largest difference came from one unaided budget calculation that understated the remaining time by 100 ms while still stopping correctly. Both models tied on body pressure. Answers often recognized early permit release yet left the queue limit or shared deadline implicit. The subsequent [download example](../../references/examples/Clients/Downloads.cs) and [tests](../../references/examples/Tests/DownloadTests.cs) address this gap. These scores do not evaluate that revision or establish a general performance advantage.

## One regression command

Run from the repository root. The [runner](regress.py) uses Python 3.9+, the .NET 11 SDK and ASP.NET Core runtime, NuGet restore, disposable child processes and IPv4 loopback. It stages clean build directories and makes no model calls.

```sh
H=plugins/resilience/skills/dotnet-http-resilience/evals/_grading
python3 -B "$H/regress.py"
python3 -B "$H/regress.py" --full
```

The default run validates both catalogs and manifests, links, scoring and fixtures, builds all three target frameworks, runs the .NET 11 samples, tests, host, telemetry, crash, short load, real SDK, configuration reload, HTTP/2, interrupted transfer and fleet exercises, and checks the grader against the original fixture and a [trusted correction](ReferenceCheckout.cs). The negative control must fail for the four-send defect. A compilation or restore failure cannot satisfy it.

Six mutations re-enable redirects, remove signing, restore retries, report false success, swallow cancellation or exceed the deadline. Ten more each replay **only one** combination of status and hint. Each must fail on the intended branch with two sends. This catches a test fixture that always supplies a zero delay and misses headerless replay. Build errors and unrelated exceptions cannot stand in for those observations.

The repository's HTTP resilience workflow runs this default command on a hosted Ubuntu runner for pushes and pull requests affecting this plugin, either marketplace catalog, the root README or the workflow. It uses read-only repository permissions and no model credentials. Keep live model probes and the CLI-dependent full run separate from that job.

Full mode also runs the .NET 8 and 10 binaries, longer load profile, Dev Proxy 4.1.0, both strict Claude validations and Codex catalog discovery in a temporary home. It needs those runtimes and CLIs. With side-by-side executables supply `--dotnet8 PATH --dotnet10 PATH --devproxy PATH` to full mode. Missing tools fail a requested full run. No plugin is installed. Source availability and live model behavior require independent checks. Never run untrusted answer files in this suite.

## Automatic selection

The [live adapter](activation.py) makes model calls and can incur charges. Use only with an authorized account. The [eight ordinary prompts](activation.json) have four positive and four negative cases. Run each with an unused output path, outside the source tree. Each command uses one explicit control followed by eight fresh sessions. Use the actual CLI model identifier for the account.

```sh
R="$(mktemp -d)"
python3 -B "$H/activation.py" codex gpt-6-luna "$R/luna.json"
python3 -B "$H/activation.py" codex gpt-6.2-sol "$R/sol.json"
python3 -B "$H/activation.py" claude haiku "$R/claude.json"
```

- Stage only runtime materials alongside API, messaging and .NET application architecture. No rubrics, answer keys, example build products or user projects are supplied. Each subject gets the prompt plus the same brevity request.
- Codex uses local project skills, no installed plugins, a read-only workspace profile, disabled tool networking and low effort. Count a successful targeted command reading the entry point with its heading in the output. This conservative rule can miss alternative read commands. It measures local skill use separately from installed-plugin discovery.
- Claude Code loads the staged plugin directories with restricted file tools and MCP disabled. Require the qualified skill in the initialization catalog and a successful Skill or targeted Read tool result. Catalog visibility alone earns no activation credit. An unsuccessful model turn or explicit control invalidates a run. The grading harness keeps only counts by case and hashes, never the raw transcript.
- Compare positive and negative reads separately. Review false positives and false negatives individually. A read alone does not establish answer quality.

**Historical Codex CLI 0.180.0 run.** [GPT-6 Luna](activation-luna.json) loaded the guide on 0/4 relevant prompts and 0/4 controls. [GPT-6.2 Sol](activation-sol.json) loaded it on 4/4 relevant prompts and 0/4 controls. Both loaded it on the explicit control. These single observations predate the revised metadata. Use `$resilience:dotnet-http-resilience` when selection matters.

Claude Code 2.1.358 listed `resilience:dotnet-http-resilience` during initialization. The Haiku turn failed because the service rejected subscription access. Automatic Claude selection remains unmeasured. Use `/resilience:dotnet-http-resilience` for explicit invocation.

### Selection on the 1.2.0 runtime

[Two repetitions per condition](activation-repeat.json) used Codex CLI 0.180.0 at low effort. Each repetition used a fresh explicit control, four relevant prompts and four controls. The same prompts were reused across runs. These small counts describe these sessions only. All 48 negative prompts skipped the target.

| Model and condition | Additional argument | Relevant reads, run 1 | Run 2 |
|---|---|---:|---:|
| GPT-6 Luna, project skills with neighbors | none | 1/4 | 0/4 |
| Luna, descriptions requested | `--show-descriptions` | 0/4 | 1/4 |
| Luna, target only in the project | `--alone` | 1/4 | 1/4 |
| Luna, general project instruction | `--guided` | 3/4 | 3/4 |
| Luna, targeted project instruction | `--routed` | 3/4 | 4/4 |
| GPT-6.2 Sol, project skills with neighbors | none | 3/4 | 3/4 |

Three initial controls did not produce a verified read and stopped before natural prompts. We made the control specify the exact file read and ran the missing conditions again. It never appears in a scored session. The adapter verifies the CLI default for `omit_skill_descriptions` in a disposable home and disables that flag in the visibility condition. This checks the switch, without observing the model's internal context. Neither that switch nor removing neighbors consistently restored selection. Sol missed the rate-limit prompt twice. Model variation and the conservative read detector limit causal conclusions.

The last two Luna variants add an instruction in a disposable project's AGENTS.md. These are interventions. Use the default rows for unaided selection. The general instruction asks the agent to consult a relevant local skill before answering and skip unrelated ones. For a project with a local skill copy, the stronger optional rule was

> For outbound .NET HTTP clients, including retries, dependency failures and streaming, read .agents/skills/dotnet-http-resilience/SKILL.md before answering. Skip it for unrelated requests.

For an installed plugin, use the qualified invocation instead of assuming this local layout. The harness never edits an application's instructions. The repeat Claude probe detected the catalog entry and exited before a successful control, so no live Claude rate is reported.

## Additional blinded practice

[Three harder tasks](practice.json) ask for a complete C# checkout repair, diagnosis of retry traffic with a fleet budget and review of a possible concurrent refund. The coding task adapts the earlier checkout case, so it is a regression exercise. The other two prompts were new. The [archived answers, votes and compiler observations](practice-results.json) preserve both independent judgments.

```sh
R="$(mktemp -d)/practice"
python3 -B "$H/compare.py" prepare "$R" gpt-6.2-sol gpt-6.1-terra --suite practice
# Collect fresh independent answer.md files as above. Inspect every code submission first.
python3 -B "$H/check_practice.py" "$R" --reviewed
python3 -B "$H/compare.py" blind "$R"
# Collect scores.json from each independent grader.
python3 -B "$H/compare.py" report "$R"
```

Give each subject only the prompt in its session directory. Request explicit use of the local guide for candidates. Follow the prompt's answer format. Never pass the remaining workspaces or solution to the subject. The [coding check](check_practice.py) executes submitted C# and requires trusted code or an isolated build environment. It binds observations to the exact answer text by digest. An unfamiliar failure stops the run for inspection. Give graders the compiler and behavior observations in their own packet with the same five dimensions and critical gate. Preserve contrary votes and investigate conflicts with the executable evidence.

**Observed during development.** Twelve low-effort answer sessions produced six pairs. One session returned no answer and was replaced before grading. Two fresh GPT-6 Luna graders at medium effort received opposite presentation orders. The same isolation and sample-size limits apply as above. The candidate snapshot preceded the final examples and editorial revisions.

| Model | Pairs | Unaided mean / 10 | Guided mean / 10 | Guided wins / ties / losses |
|---|---:|---:|---:|---:|
| GPT-6.1 Terra | 3 | 8.33 | 8.83 | 2 / 1 / 0 |
| GPT-6.2 Sol | 3 | 8.00 | 8.83 | 3 / 0 / 0 |

These are raw scores before critical adjudication. Both unaided repairs used `RemoveAllResilienceHandlers()` and failed compilation with EXTEXP0001. Both guided repairs passed the independent checkout checks. One grader still flagged both guided repairs for global retries and loss of signing. Inspection showed a catalog-only registration. The strengthened `--strict-transport` check rebuilt each submission and verified exactly one host signer, redirects disabled and one payment send on 503. We rejected those two unsupported flags and retained the original votes and recheck evidence. The failed builds remain critical. The small comparison cannot establish a general model or skill advantage.

## Repeat comparison on version 1.2.0

The [four-case comparison](repeat-results.json) and [practice comparison](repeat-practice-results.json) use the same prompts, models and low effort as the earlier exercises. Two fresh GPT-6 Luna graders per suite worked at medium effort with reversed labels. These are 14 paired regression cases from 28 fresh answers. Three initial sessions returned no answer and were replaced before grading. One misplaced answer was matched to its originating session and moved without editing. Isolation relied on separate directories and instructions. Some responses exceeded the suggested length. Treat the small sample as a regression check, with no inference about population performance, installation or automatic activation.

### Evidence rules

- The staging tool hashes sorted relative paths and content digests for the entry point, interface metadata and references, including example source. It excludes build products and grading files. Both blinding and reporting verify each candidate copy. Use `python3 -B "$H/validate.py" --require-current` to require the current runtime and the recorded comparisons and activation runs to match. An ordinary regression run warns about a newer runtime so future edits need no live model credentials.
- The independent checkout checker binds the observed result to the answer digest. Passing the whole check earns two points on the first criterion. A classified failure earns zero there. The other four marks come from the graders. A verified build failure, duplicate send or false success is critical even if both graders miss it. Unclassified failures such as a failed restore stop evaluation. Retain raw votes and inspect any `reviewRequired` result before drawing a conclusion. The checker cannot clear a credible untested defect. Neither guided answer had a contested critical finding on this run.
- Run `python3 -B "$H/audit.py"` after scoring. This [arithmetic check](audit.py) recomputes the reference rates and deadline and flags some explicit total-rate claims for manual inspection. It never scores prose by keyword. It found a missed error in the unaided Terra answer. At 120 original sends/s with 30 extra/s the limit is 150, even if the fleet currently sends 420/s. The proposed 450/s would leave it overloaded. Keep this correction alongside the original judgments.

### Observed repeat scores

| Model | Paired cases | Unaided mean / 10 | Guided mean / 10 | Guided wins / ties / losses |
|---|---:|---:|---:|---:|
| GPT-5.6 Luna | 4 | 8.625 | 9.250 | 3 / 1 / 0 |
| GPT-6 Luna | 4 | 8.625 | 9.750 | 4 / 0 / 0 |
| GPT-6.1 Terra | 3 | 7.333 | 9.333 | 2 / 0 / 1 |
| GPT-6.2 Sol | 3 | 7.167 | 9.500 | 2 / 1 / 0 |

Guided answers scored higher on 11 pairs, tied on two and lower on one. Both guided checkout repairs passed. Both unaided repairs selected an experimental API and failed compilation with EXTEXP0001. These were the two critical outcomes. The guided Terra refund review lost half a point on restraint because one grader considered its escalation detail excessive. It still prevented duplicate refunds. On the streaming case the guided GPT-5.6 Luna answer omitted a queue bound. On the traffic incident all four answers gave the 12-send worst case per lookup but omitted the theoretical 1,440 sends/s. Review the arithmetic independently even when a response correctly identifies one retry owner.

## Checkout recheck with the 1.2.1 grader

After inspecting the four archived checkout submissions, we rebuilt them unchanged against the expanded checker. [Per-answer observations](checkout-recheck.json) are keyed by the SHA-256 digest of the original answer. Both guided repairs sent once and returned unknown in all ten 429 and 503 variants. Both unaided repairs still failed to compile with EXTEXP0001, so they have no runtime observations. Validation checks the evidence without executing archived answers. This recheck preserves the original scores. The model comparisons and activation measurements above still describe their original snapshots.
