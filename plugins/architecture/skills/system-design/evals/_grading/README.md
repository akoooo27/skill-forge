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

The adapter selects Sol medium for development and judges, Astra high for subjects in Rounds 4–8. Each run has a 300-second timeout and asks for at most 550 words. Both commands accept `--jobs`. Preserve failed traces before retry. The intermediate `blind` step randomizes letters independently per case and attaches scripted arithmetic evidence. For other runners, give a fresh judge only `grader_prompt.txt` and save the requested JSON as `llm_grading.json`. Never reveal `private_order.json`. Inspect cited evidence, critical decisions and anomalous scores. A subject may mention its method, so blinding is by hidden assignment, not a guarantee against inference.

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
