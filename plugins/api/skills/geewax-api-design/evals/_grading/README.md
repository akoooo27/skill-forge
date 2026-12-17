# Grading the geewax-api-design evals

The case folders next to this one use skill-creator's format (`prompt.md`, `case.yaml`, `graders/`,
`files/`, `place-files.sh`). They load with `claude plugin eval` unchanged. This folder holds the
helpers for the with-skill vs. without-skill benchmark that skill-creator describes. It has no
`case.yaml`, so it is not loaded as a case.

| File | What it does |
|---|---|
| `iteration.py` | Sets up an iteration, records timing, runs the scripted grading, writes the LLM grader prompts, merges the grades and prints a summary |
| `grade.py` | Scripted assertions: `dotnet build`, chapter citations in the answer, route and `.proto` structure checks. `CHECKS` maps each case's grader slugs to its checks |

## One iteration

Run these from the repository root. `WS` is the workspace (git ignores `eval-workspace/`).

```bash
WS=eval-workspace/geewax-api-design
H=plugins/api/skills/geewax-api-design/evals/_grading

python3 $H/iteration.py scaffold $WS/iteration-1
```

1. **Runs.** Give each `$WS/iteration-1/<case>/<config>/prompt.txt` to a fresh agent, starting all 16
   runs at once. Use the same model for both configurations (this repo's benchmarks run them on Sonnet).
   With-skill prompts point at the skill snapshot that `scaffold` made beside the iteration.
   Baseline prompts never mention the skill.
2. **Timing.** When a run ends, save the numbers from its completion notice. They are not stored
   anywhere else:
   `python3 $H/iteration.py timing $WS/iteration-1/<case>/<config> <total_tokens> <duration_ms>`
3. **Scripted grading.** `python3 $H/iteration.py grade $WS/iteration-1`
4. **LLM grading.** Run `python3 $H/iteration.py grader-prompts $WS/iteration-1 --grader-guide <skill-creator>/agents/grader.md`,
   then give each `<case>/grader_prompt.txt` to one agent. It grades both configurations of that case
   and writes `llm_grading.json`.
5. **Merge.** `python3 $H/iteration.py merge $WS/iteration-1` writes `grading.json` with skill-creator's
   `text`/`passed`/`evidence` fields.
6. **Benchmark and viewer.** Run these from the skill-creator folder (the viewer needs Python 3.10+):
   ```bash
   python3 $H/iteration.py clean $WS/iteration-1
   python -m scripts.aggregate_benchmark $WS/iteration-1 --skill-name geewax-api-design
   python eval-viewer/generate_review.py $WS/iteration-1 --skill-name geewax-api-design \
     --benchmark $WS/iteration-1/benchmark.json --static $WS/iteration-1/review.html
   ```
   From iteration 2 on, add `--previous-workspace $WS/iteration-<N-1>`.
7. **Summary.** `python3 $H/iteration.py summary $WS/iteration-1` prints the per-case table and splits
   the results by assertion kind:
   - **contract**: the design or finding is right;
   - **restraint**: no untriggered pattern, no flagged decoy, the project's convention kept;
   - **citation**: chapters cited, and nothing attributed to the book that isn't in it.
   It also lists the assertions where the two configurations differ.

## When an assertion fails

Decide where the fault lies before changing anything:
- **Skill**: the run followed the skill and got it wrong, or the skill had nothing to say.
- **Eval**: the prompt or fixture is ambiguous, or the expected outcome is debatable.
- **Grader**: the run did the right thing and the assertion or check missed it.

Fix only the part at fault. A grader fix must be confirmed on a rerun.

An assertion that gives the same result in both configurations in every case is non-discriminating.
Keep it only if it guards against a failure the skill could introduce, such as flagging a decoy or
inventing a citation, and say so in the phase log.
