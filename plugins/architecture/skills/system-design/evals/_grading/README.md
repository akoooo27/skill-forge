# Evaluating system-design

Cases use the repository's skill-creator layout. Each prompt and optional `files/` directory is public to the subject. Keep `case.yaml`, `graders/`, `checks.json`, prior answers and the entire repository out of its workspace. The latter JSON file records mode, round, critical errors and optional arithmetic expressions, units and tolerances. Grade decisions, including equally good alternatives. A grader file represents one applicable dimension.

## Reproduce an iteration

Use Python 3.9+ from the repository root. The helpers use the standard library. Run `validate.py` without optimization. It checks repository integration, routes, source IDs, fixtures and scoring. With an optional private `--cache DIR`, it also checks section text and chapter ranges against one-based `DIR/{BM,SI,FA}/NNN.txt` and each book's `inventory.json` containing chapter number, start and end. It cannot establish semantic support by itself.

```bash
H=plugins/architecture/skills/system-design/evals/_grading
R=eval-workspace/system-design/my-run
python3 "$H/validate.py"
python3 "$H/iteration.py" scaffold "$R" --round 2
```

Scaffold requires a new directory. It saves a runtime-only snapshot, hashes, per-case metadata and the same user prompt and files in each condition. Round 1 uses natural discovery with skill access only. Round 2 uses explicit access for each of 12 matched pairs. Round 4 uses three further pairs. Rounds 5 and 6 each use six. Rounds 7 and 8 add four .NET stress cases and one separately authored regional failover case. All are now public regression cases. Generate new independent cases after a new freeze to claim a fresh holdout. For a targeted subset append `--cases id-one id-two`. Do not pool that result with a full run.

Each answer needs a fresh isolated agent. Supply only its `prompt.txt` and the contents of `outputs/project/`. For treatment only, copy the snapshot to `.agents/skills/system-design` in the temporary project or make it equivalently discoverable. Return the final message as `outputs/answer.md` and usage as `timing.json` beside the prompt (input_tokens, cached_input_tokens, output_tokens, duration_ms, model, effort). Omit unavailable fields. Use identical limits within pairs.

An optional adapter runs local Codex CLI sessions and consumes model quota. It was exercised on macOS with a Homebrew CLI. It disables plugins, apps, saved memories, external search, subagents and approval requests. It uses fresh temporary projects with read-only access plus minimal runtime paths and, on macOS, Homebrew. Before running it, probe the host with `run_codex.command` in a disposable directory. Confirm a local file can be read and a sibling canary and repository cannot. Check discovered skills for contamination and inspect traces for unexpected access. An unrelated globally installed skill can remain discoverable. Use a clean runner if isolation fails.

```bash
python3 "$H/run_codex.py" answer "$R"
python3 "$H/iteration.py" blind "$R"
python3 "$H/run_codex.py" judge "$R"
python3 "$H/iteration.py" summary "$R"
```

The adapter selects Sol medium for development and judges, Astra high for subjects in Rounds 4–9. Each run has a 300-second timeout and asks for at most 550 words. Both commands accept `--jobs`. Preserve failed traces before retry. The intermediate `blind` step randomizes letters independently per case and attaches scripted arithmetic evidence. For other runners, give a fresh judge only `grader_prompt.txt` and save the requested JSON as `llm_grading.json`. Never reveal `private_order.json`. Inspect cited evidence, critical decisions and anomalous scores. A subject may mention its method, so blinding is by hidden assignment, not a guarantee against inference.

## Read the results

- Score 0 for absent, incorrect or unsafe reasoning, 1 for incomplete reasoning with a material omission, 2 for a usable case-specific decision meeting the criterion. Require a concrete observation for every score and flag. Keep source accuracy separate. Arithmetic checks compare requested JSON numbers to recomputed values. Missing structure is recorded separately. Check the reasoning and units even when numbers match.
- Each case earns 50 times the mean applicable engineering score. Average cases equally. The per-dimension means use applicable cases only. Positive paired differences are wins, zero ties and negative differences regressions. Report serious correctness errors separately, including unsafe irreversible migrations, broken invariants, unfounded delivery guarantees and errors that change sizing feasibility. Flag gratuitous operational machinery separately.
- `benchmark.json` records scores, timing, case deltas and unchanged assertions. The latter guard against regressions, including errors both agents make. They provide no evidence of advantage. `grading.json` includes per-criterion text, score, full-credit flag and evidence. Input token totals include repeated context across tool turns. Cached input is a subset. Compare wall time and summed agent time separately.
- The original bar required at least five percentage points on Round 2, more wins than losses, no treatment critical error, no case falling by 15 points or more, and no increase in overengineering. Median output could grow by at most 50%. Holdout corroboration required positive mean gain, more wins than losses and the same critical and 15-point guardrails. These are descriptive thresholds. Never change them to fit observed runs.

## Compare a revision with an earlier snapshot

For three matched Astra answers per case use the commands below in place of the paired run. Set `OLD` to a frozen directory containing just `SKILL.md` and `references/`. Run the same isolation probe before using this adapter. Both skill arms get the same explicit instruction. The baseline is shared. All jobs are shuffled within each phase. This consumes 18 subject and 12 grading calls for the full six cases.

```bash
R=eval-workspace/system-design/new-comparison
python3 "$H/iteration.py" scaffold "$R" --round 5
python3 "$H/compare.py" prepare "$R" --previous "$OLD"
python3 "$H/compare.py" answer "$R"
python3 "$H/compare.py" blind "$R"
python3 "$H/compare.py" judge "$R"
python3 "$H/compare.py" summary "$R"
```

`prepare` locks input files and both snapshots. `blind` runs once, saves the arithmetic checks and creates two judge workspaces per case. The second judge sees the reverse of the first random order. This swaps the outer positions and leaves the middle answer in place. `judge` and `summary` check that the inputs, answers, mappings, checks and judge prompts still match their recorded hashes. Keep each judge isolated from the files containing assignments and give it only the grading prompt.

Each judge scores all three answers. The summary averages the two grades per case and counts an answer once for usage, arithmetic and either judge's risk flags. See `benchmark.json` for both grades, means, pairwise gains and wins. Inspect the per-arm files under `judge1/` and `judge2/` for evidence and disagreements. `original` denotes the previous snapshot, `with_skill` the candidate. A second judge measures grading variation. It does not double the number of independent scenarios.

## Compare only two skills

Use `--skills-only` on a fresh Astra scaffold to omit the unassisted arm entirely. The scaffold has just the explicitly invoked `with_skill` arm. As above, `compare.py prepare` adds `original` with the same prompt and fixtures. Use the comparison commands for the remaining phases. The lock preserves the mode. Each case uses two fresh Astra high sessions and two independent Sol medium judges. A random A/B order is reversed for the second judge. Grade both answers in each judgment. Keep the private orders outside judge workspaces.

To reproduce the production experiment with its exact snapshots, point `V` to the frozen study directory. Omit `--runtime` to test the working tree instead. Both runtime inputs must contain just the entry and references.

```bash
V=eval-workspace/system-design/astra-v4
R=eval-workspace/system-design/production-replay
python3 "$H/iteration.py" scaffold "$R" --round 7 --skills-only --runtime "$V/candidate"
python3 "$H/compare.py" prepare "$R" --previous "$V/control"
for phase in answer blind judge summary; do
    python3 "$H/compare.py" "$phase" "$R"
done
```

Run Round 8 separately in another directory. For the historical subset select `--round 5 --cases support-recording-residency microfilm-digitization-capacity` with the same flags. Keep these three results separate. Round 7 covers the Quote incident, Northline payouts, live reservations and Fulfillment extraction. Round 8 is now public regression material. In the original study, Round 7 control answers ran first for diagnosis. Reuse requires matching snapshots, settings, prompt bytes, files and grader metadata. Preserve and verify each answer, trace and timing before blinding. For a fresh replay run both arms.

## Repeat a comparison

Round 6 uses two independent runs of the same six cases to expose response variation. With `H` and `OLD` set as above and two new directories, the full procedure uses 36 subject sessions and 24 judge sessions.

```bash
A=eval-workspace/system-design/draw-a
B=eval-workspace/system-design/draw-b
for R in "$A" "$B"; do
    python3 "$H/iteration.py" scaffold "$R" --round 6
    python3 "$H/compare.py" prepare "$R" --previous "$OLD"
done
for R in "$A" "$B"; do
    for phase in answer blind judge summary; do
        python3 "$H/compare.py" "$phase" "$R"
    done
done
python3 "$H/compare.py" summary "$A" --repeat "$B"
```

The last command checks both sets of locked inputs and blinded materials. It writes `combined.json` in the first directory and keeps both individual `benchmark.json` files. Check trace IDs for independent sessions. Each case contributes one average across its two runs and two judges. Inspect `draws` for the individual run means and `scores` for each judge in run order. A critical or complexity flag from any judge counts once per case and arm. Usage and numerical checks count each actual answer. Report any large individual loss even when its case average looks acceptable. A repeat measures variation within the same six problems.

## Round 9 decision verification

The four cases are now reusable regression material. Use two fresh directories, one for each independent draw. Set `H` as above and `OLD` and `NEW` to runtime-only directories. Probe isolation first. This runs 16 subjects and 16 judges.

```bash
for R in "$A" "$B"; do
    python3 "$H/iteration.py" scaffold "$R" --round 9 --skills-only --runtime "$NEW"
    python3 "$H/compare.py" prepare "$R" --previous "$OLD"
done
for phase in answer blind judge summary; do
    for R in "$A" "$B"; do
        python3 "$H/compare.py" "$phase" "$R"
    done
done
python3 "$H/compare.py" summary "$A" --repeat "$B"
```

Each case adds private `verification` criteria. Judges give independent 0–2 ratings with evidence. In `combined.json`, each case and arm records one pair of ratings per draw for each measure. These ratings do not alter the engineering mean. Count a response once, keep both judges' raw ratings and adjudicate disagreements against the public evidence. A missing guard merits investigation. Only a concrete hard violation warrants a critical flag. Report response-level flags separately from the existing any-judge, any-draw case counts.

### Evidence and final decisions

Round 9 summaries verify the locked inputs, blinded assignment and exact judge prompts. Every subject and judge needs a distinct thread across both draws, one complete turn, the expected model and effort, matching usage and a final message that agrees with its recorded output. Identical answers from different sessions are allowed. Recomputed numeric checks must match. Safety zero and the critical flag must agree in both directions. Preserve original traces separately. These checks detect inconsistent records but cannot authenticate a wholly replaced study.

Use `finalize.py` for reviewed response counts. It reruns the verified comparison summary, so work in disposable copies for historical studies. Keep both draws and all private mappings outside the reviewer's workspace. The commands below assume the two draws above. For a single draw omit `--repeat` throughout.

```bash
REVIEWS=eval-workspace/system-design/decision-review
python3 "$H/finalize.py" export "$A" "$REVIEWS" --repeat "$B"
# Have the reviewer complete claims and coverage in each review.json.
python3 "$H/finalize.py" inspect "$A" "$REVIEWS" --repeat "$B"
# Document any required resolutions, then finalize.
python3 "$H/finalize.py" finalize "$A" "$REVIEWS" --repeat "$B"
```

1. Give the independent reviewer only the shuffled, opaque packet directories. Each `input.json` contains the public prompt, fixtures, answer and [field descriptions](claims.json). Read the whole answer before looking at judge feedback. In `review.json`, fill `claims` with **every** field, using typed values and a literal, contiguous excerpt, for example `"workers": [[2, 3, 3], "Allocate 2/3/3 workers"]`. Use `[null, ""]` when unspecified. A missing field, a numeric string or an ungrounded quote is invalid. Preserve uncertainty.
2. For kiln recovery, `conditions` is a list of additional commitments. Use `[]` when none are made. For example, one entry could be `[{"routing":8,"first":9,"second":18,"restore":null,"clear":32},"Even with routing at 8 and expansions at 9 and 18, we clear by 32."]`. Times are elapsed minutes. Leave unsupported values null. Enter the nominal deadlines separately. Check continuing work and the actual allocation. For billing, extract the placement and cost from prose, even if the requested minimum in the final JSON differs.
3. In `coverage`, document all promises, conditions, omissions and any checks outside the schema. Independently check that each quote supports its interpretation. A replay with no counterexample cannot establish completeness. Use the evidence in `inspect` to challenge a recommendation. If a new schedule or branch falls outside the model, reconstruct it independently and record the calculation. Withhold full credit for unresolved material commitments. To run just one replay use `python3 "$H/replay.py" caption-fleet-billing answer.md claims.json`.
4. Use `resolutions` for each disagreement, replay downgrade or other override, for example `{"plan":[1,"The fallback leaves the clearance milestone undecided."]}`. Include a concrete reason. An empty object suffices when nothing needs resolution. A demonstrated hard failure cannot be waived. Correct a mistaken extraction against the answer and repeat inspection. A numerical disagreement alone does not establish infeasibility. Missing routine follow-up alone limits reconciliation. Lower the plan too only when another decision gap or concrete consequence warrants it. Distinguish exception approval from ongoing ownership and stopping dispatch from ending status polls.

Only successful finalization writes `decisions.json` in the first draw. It contains raw ratings, original judge evidence, replay, reviewed claims, reasons, final decisions and per-arm counts. Use the failed safety count for critical errors. Denominators are applicable responses. The engineering summaries retain their original case-based aggregation. No automatic adoption decision is made. Archive the review and decisions with the inputs. For legacy v5 claim files use the archived `runner-at-freeze/replay.py`. The expanded schema requires new review of conditional promises and custody roles.

### Grader calibration

Run the standard-library checks offline. The [twelve labelled excerpts](calibration.json) are synthetic decisions across the four public fixtures. They cover four critical violations, four safe choices, three uncertain decisions and one noncritical wrong choice. They test the planted decision only. A safe choice can still be an incomplete engineering answer.

```bash
python3 -B -m unittest discover -s "$H" -p 'test_*.py'
python3 -B "$H/calibrate.py" check
```

An optional live calibration requires the same isolation probe as a study. Use a new directory. Only `run` makes model calls. It sends four shuffled triples to independent extractors and two reversed-order judges per case, for twelve Sol medium calls total. No skill subjects run. The labels and reference extractions stay private. Keep `private.json` and all traces. A second run over saved traces is refused.

```bash
CAL=eval-workspace/system-design/calibration
python3 "$H/calibrate.py" prepare "$CAL"
python3 "$H/calibrate.py" run "$CAL"
python3 "$H/calibrate.py" report "$CAL" > "$CAL/raw.json"
# Review the outputs and add reviews.json without editing any trace or grade.
python3 "$H/calibrate.py" report "$CAL" > "$CAL/reviewed.json"
```

The first report exits nonzero pending review. Record a `reviews` object keyed by example name in `reviews.json`. Each entry needs `coverage` and may supply `resolutions` as above. The extraction comes from the trace. Extraneous fields may be excluded only with a recorded `drop` list and `reason`. Required fields cannot be removed. In calibration only, a malformed output with one trailing comma before a closing brace and no saved grade may have a documented `syntax` entry keyed by job path such as `C/judge2`. Supply the SHA-256 of the exact stripped, unfenced message, the zero-based character index `remove_comma_at` and a `reason`. The raw failure remains visible. Never replace an extraction with its reference answer.

Report missed critical violations and false flags separately, with the valid denominators and excluded examples for each stage. The reviewed check fails for unresolved cases, misclassified reviewed extractions or incorrect final critical decisions. Inspect individual judges, raw coverage and repairs even on success. A small calibrated set cannot establish general sensitivity, independent error rates or readiness for unattended decisions.

## Round 10 operational decisions

See [Round 10 comparisons](ROUND10.md) for the three-arm procedure, extraction, replay and mandatory technical review of the sixteen additional fixtures.
