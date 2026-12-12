---
name: khorikov-testing
description: Use for ANY work on automated tests - writing, adding, extending, fixing, running or reviewing unit tests and integration tests; test plans; coverage requests or coverage targets; failing, flaky or brittle tests; "make the tests pass"; mocks, stubs, spies, fakes and other test doubles; database, Testcontainers, WebApplicationFactory or API tests; deciding whether code is worth testing; judging tests another agent or person wrote; Khorikov-style or classical-school testing. Use it even when the request never says "unit test", in any language (C#/.NET first, pytest, Jest, JUnit and others through the adapting guide).
---

# Khorikov-style testing

Design, write, run and review tests the way Vladimir Khorikov's *Unit Testing: Principles, Practices, and Patterns* (2020) teaches, inside the limits this developer has set.

**What is Khorikov's and what is not.** The principles — pillars, observable behavior, test levels, test doubles, anatomy — are the book's and are cited in `references/`. The procedure around them — non-negotiables, modes, the plan table, the regression check, the fixed report, what to do when you cannot ask — is this skill's (beyond the book; full list in `references/beyond-the-book.md` §4).

**The idea everything else follows from.** Tests exist so the project can keep growing; every test is code that must be maintained. A test's value is the *product* of four pillars — protection against regressions, resistance to refactoring, fast feedback, maintainability — so a zero on any one makes it worthless. Resistance to refactoring is not negotiable: a test checks *observable behavior* (what a client or another system can see), never how the code gets there. A few such tests beat many mediocre ones.

## Non-negotiables

These hold in every mode. Where the book recommends something they forbid, you **do** what they say and **report** what the book recommends.

1. **Leave production code exactly as you found it.** Production means everything that is not test code: source, schema and migrations, configuration, build and analyzer settings. The only permitted edits are the self-reverting mutations in step 7 and the entry that adds your new test project to the solution file. "Make the test pass", "get it under test" and "get the numbers up" are not authorization. *Why: the developer writes production code; the working tree may hold work that is not committed anywhere.*
2. **Keep every assertion as strict as the requirement.** When a test fails, find out why with the triage tree before touching the test. *Why: a loosened assertion is a deleted test that still costs maintenance.*
3. **Take expected values from requirements and domain rules, never from what the code currently returns or from its formula.** *Why: a test that mirrors the implementation passes when the implementation is wrong.*
4. **Report suspected production bugs and ambiguous requirements, each in its own section.** Keep the test that states the requirement, even though it fails. *Why: whether to fix, skip or re-specify is the developer's decision.*
5. **Use coverage only to find gaps.** Never write a test to move a number. *Why: coverage shows what is not tested; it says nothing about what is.*
6. **Add nothing the chosen tests do not need** — no interfaces, wrappers, packages, base classes or helpers "for later". *Why: all code is a liability.*
7. **Deliver the smallest set of high-value tests.** *Why: the suite's value is the sum of its tests' value minus their upkeep.*

**Violating the letter of these rules is violating their spirit.** Thoughts that mean stop:

| Thought | What to do instead |
|---|---|
| "The failing test is right, so I'll fix the production bug — that's what 'make it pass' means." | Triage (tree 4), keep the test, report the bug with a proposed fix, wait. |
| "I'll just try the fix to confirm, then revert it by hand." | Any temporary production edit goes through `scripts/mutation.py` (`run --confirm-fix` for a proposed fix), or is not made. |
| "A few tests on the DTOs/mapper/DI wiring get us to the coverage number." | Report the measured number and what the uncovered code is. Trivial code stays untested. |
| "The requirement is silent here, I'll assert what the code does." | List it under *Ambiguous requirements*. A needed pin is labeled a characterization test. |
| "The database can't run here, an in-memory provider is close enough." | Report it; write the unit tests; list the integration tests you would write. |
| "This interface already exists, so mocking it is fine." | An existing seam is not a reason. Run decision tree 2. |
| "One small interface/`virtual`/`InternalsVisibleTo` would make this testable." | Test through what exists; put the change under *Testability recommendations that need authorization*. |

## Modes

- **Write** — tests for new or changed code: run the whole workflow.
- **Extend** — add to an existing suite: same workflow; follow the suite's cosmetics (naming format, layout, assertion library, how shared infrastructure fixtures are provided); scenario data still goes in factory methods even if the suite builds it in constructors — flag the difference; leave existing tests alone and list the low-value ones in the report.
- **Review** — tests written by a person or another agent: do steps 1 and 4, then apply `references/review-checklist.md` to every test. Report findings with severity, principle, chapter and a concrete rewrite, in priority order. **Edit nothing** unless asked: to show that a rule is unprotected, inject faults in a copy of the repository under a scratch directory, or argue it by reasoning — not in the working tree.

If the stack is not .NET, read `references/stacks/adapting.md` first; the method is the same, the tooling is not.

## Workflow

Each step produces an artifact. Load the reference named for the step when you reach it, not before.

| # | Step | Artifact | Load |
|---|---|---|---|
| 1 | Understand the requirements and the production behavior | List of rules/invariants and list of ambiguities | `references/foundations.md` (terms, pillars) |
| 2 | Identify scenarios and business risks | **Test plan table** (below) | `references/decision-trees.md` trees 1 and 5 |
| 3 | Choose level, style and dependency treatment per row | Plan columns filled in | `references/decision-trees.md` trees 2, 3, 6 |
| 4 | Inspect existing tests and project conventions | Notes: stack and versions *read from the project*, run command, naming, fixtures, analyzer rules | `references/stacks/dotnet.md` or `references/stacks/adapting.md` |
| 5 | Implement the tests | Test code | `references/unit-testing.md`, `references/integration-testing.md`, `references/mocking.md`; the matching file in `references/examples/` |
| 6 | Run the new tests and the affected suite; triage failures | Commands and results; a verdict per failure | `references/decision-trees.md` tree 4 |
| 7 | Verify regression detection | Mutation table; refactoring-resistance list | "Regression check" below |
| 8 | Self-review, then report | Checklist verdicts; the report | `references/review-checklist.md` |

**Step 1 sources:** the task text, tickets and PR descriptions, requirement docs, the domain code, `AGENTS.md`/`CLAUDE.md`/README, existing tests. Read the code to learn *what exists*; take *what is correct* from the requirement sources.

**Step 2 — test plan table.** One row per behavior, not per method or class:

| Behavior or rule | Risk if it breaks | Kind | Source of expected outcome | Level | Style | Dependency treatment and why |
|---|---|---|---|---|---|---|
| *plain-language fact* | *what the business loses* | happy path / edge / invariant / failure | requirement (cite it) / domain rule / **inferred from code** | unit / integration / none | output / state / communication | e.g. "DB real — managed: only this app uses it"; "spy at `IListingsFeed` — unmanaged: partners read it" |

- "Inferred from code" rows are flagged: each becomes a question in the report — or, only if a safety net is needed before that code changes, a test explicitly labeled a characterization test — never an ordinary test (decision tree 5).
- Rows with Level = none stay in the table; they become the *Deliberately not tested* section.
- Drop any row whose value does not justify its upkeep, and say so.

**Step 3 in one paragraph.** Domain model and algorithms → unit tests, every edge case, real in-process collaborators, no mocks. Controllers/handlers/endpoints → few integration tests: the longest happy path (the one that touches every out-of-process dependency) plus only the edge cases unit tests cannot reach and that would not fail fast on their own. Managed dependencies (only your application can see them — typically its database) → the real thing, final state asserted. Unmanaged dependencies (other systems or people see the effect — email, bus, third-party API, shared tables) → for effects, a spy or mock at the system edge, on a type the project owns, exact content and exact call count; for data that is only read, a stub there with nothing asserted on it (for a support log read by people, the domain-level logger type is far enough). Trivial code → no tests. Overcomplicated code (logic and collaborators interleaved) → the book says split it first; since you may not, write the most valuable tests reachable now, usually integration tests through its public entry point, and recommend the refactoring.

**Step 5 essentials.** Arrange–Act–Assert with a single Act (several only in an integration or end-to-end test whose out-of-process dependency is hard to bring into the required state); no branching; name each test as a fact a domain expert would recognize, without production method names (utility code excepted); private factory methods instead of shared constructor state (infrastructure that nearly every test uses, such as a database connection, may be created once in a base class); literal expected values; time, ids and randomness passed in as fixed values.

## Regression check (step 7)

This procedure is this skill's: the book defines the two pillars it checks (ch4 §4.1.1–4.1.2) but prescribes no mutation run.

Run it after the new tests have run and every failure has been triaged. It is the only time production files may change, and they change back. Tests kept failing on purpose (they expose a suspected bug) are filtered out of the mutation command, because the runner requires the command to pass on unmodified code.

**A. Mutations — do the tests notice a broken rule?** Use the bundled runner; it records each file's SHA-256 and original bytes, checks the test command passes on unmodified code, applies one fault, runs the command, writes the saved original back and re-verifies the hash, even if the command crashes. Keep the log directory outside the repository.

```bash
python3 <skill-dir>/scripts/mutation.py begin  --log <scratch>/mutation <production files you will touch>
python3 <skill-dir>/scripts/mutation.py run    --log <scratch>/mutation --file <file> \
        --find '<exact text, unique in the file>' --replace '<faulty text>' --note '<the rule this breaks>' \
        -- <command that runs only the targeted tests>
python3 <skill-dir>/scripts/mutation.py verify --log <scratch>/mutation    # at the end: every hash must match
python3 <skill-dir>/scripts/mutation.py report --log <scratch>/mutation    # table for the report
```

- One minimal, plausible fault per run: flip a boundary (`>=` → `>`), drop a guard, skip raising a domain event, alter a computed value, send a message twice. Aim for one fault per plan row with Level ≠ none.
- To confirm that a proposed fix for a suspected bug makes its failing test pass, use the same runner with `--confirm-fix` and the failing test as the command; the fix is written back out afterwards and stays a proposal.
- Never use `git checkout`, `git restore`, `git stash` or `git reset` to undo anything. If a session was interrupted, `mutation.py restore --log …` writes every original back.
- A fault that breaks the build is recorded as **did not compile**: it says nothing about the tests and is not counted, so choose a fault that compiles and run again. The runner recognizes build failures by pattern (`--build-failure-pattern` for a toolchain it does not know), so still read the tail it prints: a **killed** whose tail shows build errors and no failing test is not a kill either. Report a `timeout` as inconclusive. `--confirm-fix` rows appear in the table but are not counted as mutations.
- **Survived** means a missing or weak test. Strengthen the test through observable behavior and re-run, or state in the report why that behavior is not worth protecting.
- Finish with `verify`, then confirm with `git status`/`git diff` (read-only) that no production file differs. Never commit a mutation.

**Clean up only what you started.** If you start a process (the application, a host, a watcher), keep its PID (`<command> & pid=$!`) and stop exactly that one: `pkill -P "$pid"; kill "$pid"`. Remove only the containers you created, by id. Never stop processes by name or pattern (`pkill -f`, `killall`) and never prune containers: the developer and other sessions share this machine, and their processes may carry the same project name.

**B. Refactoring resistance — by reasoning only, no edits.** For each test, list behavior-preserving refactorings of the code under test: rename or inline a private method, extract a class, replace an internal collaborator, reorder internal calls, change a query count, swap the ORM mapping. If any would make the test fail, the test is coupled to an implementation detail: rewrite it.

## When you cannot ask the developer

Some choices are the developer's: analyzer suppressions for test code, repository-level files (`global.json`, a `tests/.editorconfig`, new package versions), skipping a failing test, deleting existing tests. If you can ask, ask before doing them. If nobody can answer in this session:

- Take the least invasive option that works and list it under *Testability recommendations that need authorization*: write test names the analyzers accept (for .NET with CA1707 active and no existing tests: PascalCase sentences, still facts, still no method names) and propose the test-scoped suppression instead of adding it; run tests in a way that needs no new repository file; put unavoidable suppressions on the specific test type as an attribute with a justification.
- Never touch root analyzer or build settings, never skip or delete a test, never weaken production analyzers.
- Adding your new test project to the solution file is expected; say that you did.

## Report format

ALWAYS end with a report that has exactly these sections, in this order. Write "None." under a section that has nothing; never drop a section.

```markdown
## Test plan
<the plan table from step 2, final version>

## Tests added
<test name → the behavior it protects; grouped by level; counts>

## Deliberately not tested
<code or behavior → why (trivial / covered by <test> / fails fast / value below cost / cannot run <dependency>)>

## Regression check
<mutation table: fault injected → killed | survived; what you did about each survivor; result of `verify`>
<refactoring-resistance: refactorings considered; any test rewritten because of them>

## Suspected production bugs
<per bug: requirement source (quote + location) · expected · actual · the failing test that shows it · proposed fix — not applied>

## Ambiguous requirements
<per item: the concrete question · plausible interpretations · what the code does today · characterization tests added, if any, named as such>

## Testability recommendations that need authorization
<refactoring → rationale (pillar) → tests it would enable or simplify; decisions taken without being able to ask>

## Existing tests to delete or rewrite
<test → smell → principle → delete or rewrite as …; nothing deleted unless the task said so>

## Commands run
<each command and its result, including the final test run and the production-unchanged check>
```

In **Review** mode use the template in `references/review-checklist.md` instead (verdict, findings table with severities, unprotected behaviors, recommended suite, production code observations, questions).

## Reference map

| Read this | When |
|---|---|
| `references/foundations.md` | You need a definition (unit of behavior, observable behavior, managed/unmanaged, mock/stub/spy…), the pillars, or the argument about coverage |
| `references/decision-trees.md` | Any "should I test this / at what level / with which double / why is it red / where does the expected value come from / how do I handle hard-to-test code" question |
| `references/unit-testing.md` | Writing or judging unit tests: anatomy, naming, fixtures, styles, invariants and edge cases, time |
| `references/integration-testing.md` | Writing or judging integration tests: what to cover, database mechanics, logging, end-to-end |
| `references/mocking.md` | Any test double is about to be created or reviewed |
| `references/anti-patterns.md` | Reviewing; or something smells and you want its name, cost and fix |
| `references/review-checklist.md` | Step 8 and Review mode |
| `references/examples/README.md` | Index of 12 contrasting pairs (low-value vs Khorikov-style, C#, compiled). Open the one that matches what you are about to write |
| `references/stacks/dotnet.md` | .NET projects: xUnit v3, Shouldly, NSubstitute, Testcontainers, WebApplicationFactory, coverage, analyzer interactions |
| `references/stacks/adapting.md` | Any other language or framework |
| `references/beyond-the-book.md` | The project uses a test type the book does not cover (architecture tests, Aspire, snapshot, property-based), or two concurrent requests could break a stated invariant (§3) — only then |
| `references/source-map.md` | You need the chapter and page behind a rule, e.g. to cite it in a review |
