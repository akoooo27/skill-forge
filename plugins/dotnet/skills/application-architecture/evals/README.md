# Matched evaluations

Use Python 3.9+, a signed-in Codex CLI supporting named permissions, and SDK 11. Model runs consume account quota. Run from this directory. Output and snapshots belong in a new ignored directory outside the plugin.

```sh
R=../../../../../eval-workspace/dotnet/trial
python3 bench.py validate
python3 bench.py probe "$R"
python3 bench.py run "$R" development
python3 bench.py run "$R" discovery
python3 bench.py run "$R" holdout
python3 bench.py report "$R" development
```

The probe freezes the runtime and checks the host's sandbox. Confirm that the baseline sees no other skills, the treatment sees only this skill, a local file is readable, and both neighboring and repository canaries are denied. Do not count a contaminated run. Keep research and other runs outside system temporary directories, which may be readable. Inspect the raw event files. Each arm gets a different ephemeral workspace, the same files and user prompt plus the same limits. Only explicit treatment gets the invocation and only treatment gets a runtime snapshot in the local skill directory. Discovery uses identical prompts in both arms and checks entry-point reads separately. It measures CLI selection, not UI suggestions or the presence of catalog entries.

A fresh independent judge sees a randomized pair without assignment, raw fixture, expected outcomes and executable evidence. Answers may reveal method. The private key is outside the judge's directory. Do not show subjects checks, prior answers, fixtures from other cases, the plugin repository or grading data. For code, also inspect the returned files, run a fresh offline build and the hidden consumer or input checks, and review the command trace. No prose credit can clear a failed executable requirement. A failed runner or blocked environment requires investigation, never scoring as a model failure. A repeated run on these now-public cases is regression evidence only. Create previously unseen cases after freezing a changed candidate.

## Prespecified grading

Every case defines applicable dimensions in `checks.json`. Score each 0 for absent or wrong, 1 for incomplete and 2 for actionable, correct and specific. Require a concrete reason per score. Normalize each case to 100 and average cases equally. Compare paired scores and applicable dimension means. Report serious errors and gratuitous complexity separately. Count an invariant violation, forbidden dependency, unsafe irreversible migration, fabricated evidence, false execution, broken required code or review-only edit as critical. No points for merely naming styles or citing a source when the task does not call for it.

Development requires at least +3 mean points and more wins than losses. Holdout requires a positive mean difference and more wins than losses. Both require no treatment critical errors, no loss of 25 points or more, no increase in gratuitous complexity and all treatment executable probes passing. With four dimensions, a single scoring step is 12.5 points. The development minimum corresponds approximately to two additional steps over eight cases. A two-step case loss warrants investigation even when the mean improves. Discovery requires both relevant activations and zero irrelevant activations. Report input, cached and output token counts and elapsed agent time separately, including the cost of unsuccessful comparisons. These are small descriptive samples. Keep every run and its rubric. Never pool repeat attempts as extra cases or tune the thresholds after scoring.
