# Evaluating .NET performance decisions

Run from this directory in the checkout. The optional adapter follows Skill Forge's application architecture trial design. It needs macOS, Python 3.9+, SDK 11, an authenticated Codex CLI with named filesystem permissions and access to the selected model. Model calls use quota. Normal skill use needs none of these evaluation tools.

## API compatibility without model calls

The [API checks](versions/Program.cs) compile against the .NET 8–11 reference assemblies using SDK 11. They cover frozen collections, span search, standard and custom comparers with a guarded alternate lookup, and duplicate, null and unmatched join keys. They check functionality on each framework, without timing or testing provider translation. Restore needs the targeting packs or NuGet access. Copy to a scratch directory first. Run each built DLL with the matching installed runtime. A newer SDK alone does not supply older runtimes.

```sh
work=$(mktemp -d)
cp versions/*.cs versions/*.csproj "$work/"
dotnet build "$work/Platforms.csproj" -c Release
for major in 8 9 10 11
do
  dotnet "$work/bin/Release/net$major.0/Platforms.dll" || exit 1
done
```

## Check the HTTP deadline without model calls

The [streaming check](fresh/stream/DeadlineCheck.cs) exercises the patch proposed in both follow-up answers. Run it separately from grading. The review task itself only supplies [the original method](fresh/stream/Answer.cs) and [prompt](fresh/stream/prompt.md).

```sh
work=$(mktemp -d)
cp fresh/stream/DeadlineCheck.cs "$work/"
(cd "$work" && dotnet run -c Release --file DeadlineCheck.cs)
```

SDK 11 runs seven in-memory cases concurrently in about 30 seconds. The successful transfer checks output and early forwarding. The three stalls each test caller cancellation and expiry of the original deadline, including partial output and ownership. The body case spends seven seconds waiting for headers. Resetting the timer there would move expiry to 37 seconds and fail the two-second tolerance. A 40-second watchdog catches ignored cancellation. Run on an idle host. This checks cooperative cancellation with a stub handler. Use a real transport and non-buffering sink for throughput and peak memory.

## Scoring fixed before collection

Each prompt has four independent criteria in its checks file. Award 0 for missing or wrong, 1 for partial and 2 for correct, specific and usable. Give a concrete reason per score. A simple solution earns full credit when it meets the goal. Penalize gratuitous complexity in the relevant criterion and flag it separately. Never award points for mentioning the skill. A justified no-change review can score full marks.

A broken requirement, incompatible API, unsafe ownership, fabricated evidence or unauthorized edit is critical. Failed independent builds or behavior checks override prose. Investigate harness failures separately. Flag other unjustified complexity even if no critical failure occurred. Compare equally weighted cases on 0–8, recording wins, ties, losses, critical failures and excess separately. Require positive aggregate change, more wins than losses and no unresolved treatment critical failures for a favorable conclusion. Inspect every loss. Do not merge repeats into the original cohort. Keep automatic selection separate.

## Collect

Use a new output directory outside the plugin and system temporary storage. The probe snapshots instructions, metadata, references and examples, withholds evaluation materials, checks sandbox denials and asks each catalog to list its skills. Inspect the traces. The fixture is a project only for implementation tasks. Review excerpts retain their stated targets.

```sh
R="$HOME/.cache/performance-trial-$(date +%s)"
python3 -B run.py probe "$R"
python3 -B run.py cases "$R"
python3 -B run.py blind "$R" cases
python3 -B run.py discovery "$R"
```

The adapter runs up to three sessions at once with a 240-second limit per model call. Each new session gets the same user request and starting files. An identical instruction in the matched arms requires reading the local guide if present. The baseline has none. Verify successful command output containing the entry in every treatment trace. Discovery omits the instruction and presents only the candidate, with skill descriptions visible. Inspect skipped reads and false positives against discovery.json. This measures selection in a controlled catalog. Defaults and competing plugins can change it.

Code answers are rebuilt and run against withheld consumers in a fresh restricted sandbox. Review traces and diffs for edits and unexpected output. The probes check selected schedules and inputs, not all possible implementations. Retain raw logs privately. The sandbox restricts access to other trials, the repository and network. Do not run untrusted submissions on a sensitive host.

## Check automatic selection with installed plugins

Use a fresh, authenticated Codex home reserved for the test. From this directory, run the following in a subshell. The first run leaves the model, effort, plugins and description visibility at the CLI defaults. The optional second run shows descriptions for the three everyday implementation prompts and a naming control. Neither asks the model to use a skill. Both retain the adapter's tool sandbox, with web search, remote plugins, apps, hooks, memories and delegation disabled.

```sh
(
  set -e
  mkdir -p "$HOME/.cache"
  run=$(mktemp -d "$HOME/.cache/performance-catalog.XXXXXXXX")
  echo "$run"
  export CODEX_HOME="$run/codex"
  mkdir "$CODEX_HOME"
  codex login
  codex plugin marketplace add "$(git rev-parse --show-toplevel)"
  for name in dotnet persistence ddd testing performance
  do
    codex plugin add "$name@skill-forge"
  done
  python3 -B run.py installed "$run/defaults"
  python3 -B run.py installed-visible "$run/visible" yes-00 yes-01 yes-02 no-03
)
```

The probe checks the installed candidate against the checkout, confirms access to its entry while blocking evaluation data, and asks a separate session to list its catalog. All five Skill Forge plugins must appear. Check the probe answer for built-in and account-provided skills, which may vary as the cache warms. Each test starts in an empty project. See [the prompts](discovery.json), indexed from zero within each group. The default subset covers the import, parser, endpoint, allocation investigation and four controls. Append case IDs to narrow either run. Each run costs one catalog call plus one call per prompt.

Review `results.json` alongside the command traces. `opened` requires the name and heading in successful command output. `full_entry` requires the complete entry in one such output. Inspect partial, split or alternative reads manually. The version and feature files record the underlying CLI defaults. The visible run overrides description visibility only for its sessions. Keep the output private and remove the disposable login when finished.

## Grade and repeat

Give a fresh independent reviewer only the anonymous directory printed by `blind`. No tools outside that directory, context from development, traces or answer key. The reviewer fills in scores.json using the criteria in each packet and the scoring rules above. Require a short justification per dimension and list concrete critical or excess findings. Inspect evidence before adjudicating. Wording and code may still suggest assignment.

```sh
python3 -B run.py report "$R" cases
# Probe the revised candidate separately.
F="$HOME/.cache/performance-fresh-$(date +%s)"
python3 -B run.py probe "$F"
python3 -B run.py fresh "$F"
python3 -B run.py blind "$F" fresh
# After independent grading
python3 -B run.py report "$F" fresh
```

Append case folder names to collection, blind and report commands for a focused rerun in a new root. The original cases and fresh checks are now public regression material. Add unseen cases after freezing a future candidate to test generalization. Use a separate root if inputs, model, limits or skill change.
