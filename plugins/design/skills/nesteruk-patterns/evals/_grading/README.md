# Grading the nesteruk-patterns evals

Tools for measuring the skill: each case runs once with the skill and once without it (the baseline), and the two are graded with the same assertions. This folder has no `case.yaml`, so `claude plugin eval` does not treat it as a case.

| File | What it does |
|---|---|
| `grade.py` | The scripted assertions: build, hidden tests (`<case>/checks/`), structural checks on the code, citation checks on the answer. Writes `script_grading.json` for one run. |
| `iteration.py` | The bookkeeping around one benchmark iteration: scaffolding, timing, grading every run, LLM grader prompts, merging, cleanup, and a summary. Run it with `--help`. |

Both need only Python 3.9+ and the .NET SDK. The skill was tested on .NET 11 (SDK 11.0.101).

## Running an iteration

Run results go in `eval-workspace/nesteruk-patterns/`, which `.gitignore` keeps out of the repo. Number the iterations (`iteration-1`, `iteration-2`, …) and keep case folder names stable: the review viewer matches a run to its previous version by path.

```bash
K=plugins/design/skills/nesteruk-patterns/evals/_grading/iteration.py
IT=eval-workspace/nesteruk-patterns/iteration-4

python3 $K scaffold $IT            # skill snapshot, fixtures, eval_metadata.json, one prompt.txt per run
```

1. **Run every `$IT/<case>/<config>/prompt.txt`** with a coding agent that has file and shell tools, for example one Claude Code subagent per prompt. Start all 30 runs at the same time so both configurations see the same conditions. A cheaper model such as Sonnet is enough and keeps the cost down. The with-skill prompt points at the snapshot, so later edits to the skill don't leak into a running iteration.
2. **Record timing as each run ends.** Token and duration figures usually appear only in the completion notice, so save them right away:
   `python3 $K timing $IT/<case>/<config> <total-tokens> <duration-ms>`
3. **Scripted grading:** `python3 $K grade $IT`. It skips runs that have no `answer.md` yet, so you can rerun it as runs finish.
4. **LLM grading:** `python3 $K grader-prompts $IT [--grader-guide <skill-creator>/agents/grader.md]` writes `$IT/<case>/grader_prompt.txt` for the assertions `grade.py` doesn't cover. Give each prompt to an agent (one per case, same model as the runs). It writes `llm_grading.json` into both run folders.
5. **Merge:** `python3 $K merge $IT` writes each run's `grading.json` (fields `text`, `passed`, `evidence`), in grader order.
6. **Aggregate and review** with skill-creator, from its folder:
   ```bash
   python3 -m scripts.aggregate_benchmark <abs>/$IT --skill-name nesteruk-patterns
   python3 $K clean $IT               # drop bin/obj first, or the viewer page gets very large
   python3.10+ eval-viewer/generate_review.py <abs>/$IT --skill-name nesteruk-patterns \
     --benchmark <abs>/$IT/benchmark.json --previous-workspace <abs>/<previous-iteration> \
     --static <abs>/$IT/review.html
   ```
   The viewer needs Python 3.10 or newer.
7. **Analyse:** `python3 $K summary $IT` prints per-case results, the split between design and citation assertions, and the assertions that discriminate. Add your observations to the `notes` list in `benchmark.json`.

## Reading the results

- **Citation assertions favour the skill by construction.** A baseline agent rarely cites Nesteruk's chapters, so judge the skill mainly on the design assertions, which `summary` reports separately.
- **Non-discriminating assertions** pass or fail the same way in both configurations. They still guard against regressions, but they don't show the skill's value.
- **When an assertion fails,** decide whether the skill, the eval or the grader is at fault before changing anything. Examples from earlier iterations: a hidden test that assumed a namespace the ticket never stated (grader fault, fixed in `grade.py`), and a reply that never answered the user's question (skill fault, fixed in `SKILL.md`).
- **There is one run per configuration**, so a difference of one assertion in one case is within noise. Look for patterns that repeat across cases or iterations.
