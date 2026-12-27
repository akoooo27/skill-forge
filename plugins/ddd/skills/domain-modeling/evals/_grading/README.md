# Evaluating domain modeling

Run commands from the repository root. Python 3.9+ and the standard library suffice for offline checks. Use a fresh directory under the ignored workspace per study. Keep answer text, traces, PDFs, source extracts, project clones, grading logs and snapshots there. A published case is regression material. For a fresh holdout, freeze the runtime first, use an independent author with no development context, and lock the new cases before collecting answers.

## Offline checks

```sh
H=plugins/ddd/skills/domain-modeling/evals/_grading
R=eval-workspace/domain-modeling/new-study
mkdir -p "$R"
python3 -B "$H/validate.py"
python3 -B -m unittest discover -s "$H" -p 'test_*.py'
for problem in hotel refund warehouse equipment-loan-refactor food-pantry-pickup marionette-repair-estimate-review court-interpreter-desk foster-application-retry screenprinting-deposit-recovery district-heat-reading-refactor reusable-drum-deposits
do
  python3 -B "$H/replay.py" "$problem"
done
```

Optional `validate.py --cache DIR` checks source ranges and headings against a private cache. Each of `DIR/K` and `DIR/N` holds one-based PDF text files like `030.txt` and an `inventory.json` with a `chapters` array of integer `chapter`, `start` and `end` fields. Read the cited passages separately to check the claims.

Replay prints assumptions, observations and expected states. Hotel exercises both booking orders, desk-scoped results, partial failures, a lost reply and a retry that begins before the first request commits. Refund simulates uncertain delivery and expiry. Warehouse uses two SQLite connections racing for one unit. The pantry fixture tests replay after capacity returns, storage rollback and two overlapping copies of one request. Inspect the JSON status. The estimate fixture changes a revision before approval and before work starts. The hearing fixture checks a serialized replacement before and after start, the previous assignment and a blank reason. The foster application fixture checks replay of a second submission that returned an existing application before closure. The deposit fixture tests a processor whose acceptance precedes settlement. The district heating fixture checks exact installation boundaries, a missing meter and an intermediate decrease. The drum fixture uses SQLite to test a late timeout after success or definitive rejection. The equipment replay interleaves two checkouts of different tools for the same member. Each letter first counts loans and then conditionally commits. For any fixture except warehouse, add `--answer FILE --claims FILE` to replay an actual answer. Record every field in `replay.py`'s `CHOICES` as a JSON pair of choice and exact excerpt. Use `[null, ""]` for a gap or another mechanism. That yields `requires_review`. Check the interpretation in context. A fixture pass applies only to those schedules and assumptions.

## Installed catalog check

With Codex CLI installed, run `python3 -B "$H/check_catalog.py"` from this checkout. It installs DDD alongside API, architecture, design and testing in a temporary home, omitting the evaluation fixtures. A loopback server receives the initial requests. No model account is needed.

The check verifies each installed entry against the checkout and matches its qualified name and path in the developer catalog. User mentions do not count. With implicit invocation enabled, disabled and restored, the five plugins should contribute five, four and five entries respectively. A fourth request uses `--disable omit_skill_descriptions` to verify that Codex can see the actual routing description. None of the requests should include the guide body. These checks establish availability. Use live sessions below to measure selection.

## Live comparison

These commands use paid Codex CLI sessions. Check model access and sandbox support first. The adapter targets macOS with Git, Python, Command Line Tools and the .NET SDK. Inspect `runner.py` for model IDs, effort, read paths and the five-minute limit. Adapt paths before freezing a study. Never point a subject at this repository or a private evaluation directory.

```sh
python3 -B "$H/probe.py" "$R/probe"
```

Inspect both traces. Require a readable local canary, denied sibling, plugin, home skill and development files, no candidate in the baseline catalog and a successful write only in the writable arm. Unrelated system skills may be listed. Check tool availability there. Stop and fix isolation if these controls fail. The adapter disables installed plugins, apps, network, web search, memories and delegation. Subjects receive only the public prompt and files in fresh directories. A skill arm also gets its runtime. The grader's `case.yaml` and `checks.json` are public here but withheld from subjects. Keep the assignment pin separately.

```sh
python3 -B "$H/calibrate.py" "$R/calibration"
python3 -B "$H/campaign.py" freeze "$R/candidate"
python3 -B "$H/campaign.py" prepare "$R/run" --cohort main --embedded --runtime "$R/candidate"
python3 -B "$H/campaign.py" answer "$R/run"
python3 -B "$H/campaign.py" blind "$R/run" | tee "$R/assignment.pin"
PIN=$(awk '{print $NF}' "$R/assignment.pin")
python3 -B "$H/campaign.py" judge "$R/run" --pin "$PIN"
python3 -B "$H/campaign.py" summary "$R/run" --pin "$PIN"
```

Check each exit status. Calibration compares five labeled responses in both orders, including needless machinery and plausible unsafe behavior. Investigate any discrepancy before scoring. Supply multiple distinct frozen directories after `--runtime` for a joint comparison. The unassisted arm is automatic. Use the same settings and limits for all subjects. Preserve incomplete jobs outside the study before resuming. Keep the exact harness revision alongside the run for later summaries. Hash checks detect changed inputs and results, but cannot authenticate the model or prove isolation.

Embedded mode supplies the full entry and leaves guides on demand. The default gives a relative path. `--natural` offers the skill without requesting it. Keep these conditions separate. For independent activation checks use a frozen runtime and fresh locations.

```sh
python3 -B "$H/activation.py" "$R/activation" "$R/candidate"
python3 -B "$H/activation.py" "$R/activation-default" "$R/candidate" --cli-default
python3 -B "$H/activation.py" "$R/activation-extended" "$R/candidate" --model gpt-6.2-sol --effort medium --suite all
python3 -B "$H/routing.py" "$R/routing"
```

Each activation run pairs fresh sessions with and without the candidate in the project skill catalog. Both arms include four neighboring skills. Hooks, installed plugins and user configuration are disabled. The candidate snapshot includes its Codex metadata and excludes evaluation material. Test installed plugin registration separately. Leave `--guided` off for catalog-only measurements.

The first command keeps the original comparison model. The second lets the clean CLI choose its model and effort. Record the resolved model from the CLI banner alongside the results since defaults can change. Each core run costs 16 model sessions for four relevant prompts and four controls. The optional extended run costs 136 sessions for 33 relevant prompts and 35 controls, including the core prompts and explicit opt-outs. Choose a model available to your account.

Inspect `activation-report.json` and the traces. A hit requires a successful command reading `SKILL.md` whose output contains the entry name and heading. This can miss other read methods. Report missed requests and unwanted reads separately for each model. The routing command asks for a category from the descriptions in both catalog orders. It measures classification independently of spontaneous loading.

## Evidence and decisions

Cohorts include `main` (10), `stress` (4), `adversary` (4), and eight independently authored sets of six (`holdout`, `novel`, `unseen`, `finalset`, `independent`, `validation`, `extension`, `verification`). Additional independent sets of eight run from `blind11` through `blind37`. Use `real` for two eShop investigations and `code` for two writable tasks. Review codebase claims against the pinned implementation. The text judges see the prompt, applicable criteria and anonymous answers only.

Two fresh judges receive a random per-case assignment and its reverse. Rubric v2 scores each dimension 0 for absent, unsafe or wrong, 1 for a material omission and 2 for a usable justified decision. Require an exact excerpt and reason, allowing a reason alone for an omission scored zero. Mean the applicable scores across both judges, multiply by 50, then weight cases equally. Count a case once per flag if either judge identifies critical harm or unnecessary complexity. Inspect witnesses, disagreements and position effects in `benchmark.json`, alongside deltas, timing and usage. Output tokens include tool calls.

If a judge miscopies a quote, inspect the raw answer before recording a correction in `quote-review/CASE/INDEX.json`. Set `trace` to `runner.digest` of that judge's trace file and `corrections` to an array with `letter`, `dimension`, `original`, `literal` and `reason`. Preserve raw files and scores. A failed entailment needs adjudication. The digest includes relative paths and content hashes. A redundant score for the separately requested risk flag is logged and excluded from the mean.

Freeze gates before collecting results. Require at least +5 points on main, more wins than losses, zero unresolved critical failures, no unexplained drop of 15 points or more, no additional excess and at most 1.5× baseline median output tokens unless a concrete engineering benefit justifies growth. Require a positive mean gain and more wins than losses on fresh cases with the same correctness and large-drop guards. Verify applicable behavior, sources and packaging separately. Report all failures and exceptions. Small repeated samples support engineering review only.

## Writable projects

Use a clean local [eShop checkout](eshop/README.md) at the specified revision. Build `src/Ordering.Domain` there first to populate the NuGet cache and assets file for the offline feed. Supply `--checkout "$ESHOP"` to prepare either eShop cohort. For example, with `ESHOP` set to the absolute checkout path, run the following.

```sh
python3 -B "$H/campaign.py" prepare "$R/code" --cohort code --embedded --runtime "$R/candidate" --checkout "$ESHOP"
python3 -B "$H/campaign.py" answer "$R/code"
python3 -B "$H/projects.py" "$R/code" candidate eshop-lines --checkout "$ESHOP"
python3 -B "$H/projects.py" "$R/code" candidate lending
```

Review the entire diff and project before rerunning each verification command with `--reviewed-sha256 HASH` using its printed digest. This executes submitted code in a disposable copy with host permissions. Use an isolated test machine for untrusted changes. Repeat for `base` and each additional arm. The verifier checks the allowed source files and runs original and independent tests. Inspect any excluded SDK outputs. The text blinding command rejects code cases because a prose description cannot establish what changed.
