# Review checklist

The same checklist serves workflow step 8 (self-review of tests you just wrote) and Review mode (tests written by someone else). Every item is a yes/no question; **"no" is a finding**. Citations: chapter §section, book page; **BtB** = beyond the book (derived from the pillars or from the developer's rules).

## Contents

- [Severities](#severities)
- [A. Resistance to refactoring](#a-resistance-to-refactoring)
- [B. Protection against regressions](#b-protection-against-regressions)
- [C. Fast feedback](#c-fast-feedback)
- [D. Maintainability](#d-maintainability)
- [E. Isolation and determinism](#e-isolation-and-determinism)
- [F. Process](#f-process)
- [Review-mode report template](#review-mode-report-template)

## Severities

Severities are this skill's addition (BtB).

| Severity | Use it when | What follows |
|---|---|---|
| **blocker** | The test is coupled to implementation details; it is likely to give false positives; a critical behavior is unprotected; an assertion was weakened; production was changed for the test | Must be fixed before the tests are accepted |
| **major** | The test loses real value (wrong level, wrong double placement, partial assertions, nondeterminism, trivial target) but is not actively misleading | Fix in this change, or record why not |
| **minor** | Readability and convention issues that raise upkeep a little | Fix when touching the test |

Each item lists its default severity. Raise it when the behavior concerned is business-critical; lower it only with a stated reason.

## A. Resistance to refactoring

| # | Question | How to check | Severity | Cite |
|---|---|---|---|---|
| A1 | Can you name the business rule or requirement each test protects (utility code with high algorithmic complexity excepted)? | Read the name and assertions; find the requirement text | blocker | ch4 §4.5.2, p. 90 |
| A2 | Does every assertion check an outcome a client can observe (returned value, public state, domain event, effect on a managed store, message to an unmanaged dependency)? | For each assertion ask "who, outside this class, sees this?" | blocker | ch5 §5.2.1, pp. 99–100 |
| A3 | Is the suite free of interaction assertions on in-process collaborators? | Search for `Received`/`Verify`/`assert_called` on domain classes, services, repositories | blocker | ch5 §5.3.2, pp. 110–111 |
| A4 | Is the suite free of interaction assertions on stubs (calls that return data)? | Same search; check whether the verified member is a query | blocker | ch5 §5.1.3, pp. 96–97 |
| A5 | Are all managed dependencies real (no mocked repository or ORM context, no in-memory or look-alike database)? | Search for substitutes of persistence types and for in-memory providers | blocker | ch8 §8.2.1–8.2.3, pp. 190–193; ch10 §10.3.3, p. 246 |
| A6 | Do tests reach only public members, the way production code does (no reflection, no `InternalsVisibleTo`, no test-only hooks)? Exception: a non-public member that is part of a real contract with an ORM or factory, used through that same mechanism (§11.1.3, pp. 261–263) | Search for reflection APIs, friend-assembly declarations, `…ForTesting` | blocker | ch11 §11.1–11.2, pp. 260–264 |
| A7 | Would each test survive these refactorings: renaming or inlining private methods, extracting a class, replacing an internal collaborator, reordering internal calls, changing the number of queries? | Reason through each; no edits | blocker | ch4 §4.1.2–4.1.3, pp. 69–74 |
| A8 | Are expected values free of production formulas, constants and helper calls? | Read how each expected value is produced | blocker | ch11 §11.3, pp. 264–266; ch9 §9.1.2, p. 224 |
| A9 | Are diagnostic log calls left unasserted? | Search for assertions on the generic logger | blocker | ch8 §8.6.1–8.6.2, pp. 205–211 |
| A11 | Is the suite free of partial mocks and of concrete classes mocked to keep part of their behavior? | Search for partial-mock APIs and for members made `virtual` only for a test | major | ch11 §11.5, pp. 268–271 |
| A10 | Do test names state facts about behavior without production method names (utility code excepted)? | Read the names | minor | ch3 §3.4, pp. 54–58 |

## B. Protection against regressions

| # | Question | How to check | Severity | Cite |
|---|---|---|---|---|
| B1 | Does every business rule and invariant in the requirements have at least one test that would fail if the rule were broken? | Map rules to tests (plan table); run a mutation per rule (in Review mode: in a scratch copy of the repository, or by reasoning) | blocker | ch4 §4.1.1, pp. 68–69; BtB |
| B2 | Are boundaries tested on both sides, at the exact boundary value? | For each "at least/at most/before/after" find the two tests | major | ch8 §8.1.2, p. 187; BtB |
| B3 | Does each test assert every component of the outcome (return value, state, events, messages) and identify *which* failure occurred, not just "an error"? | Compare assertions with the behavior's outcomes | major | ch1 §1.3.3, pp. 12–13 |
| B4 | Is every assertion as strict as the requirement (no ranges, contains, wildcards or "not null" where an exact value is specified)? | Compare each assertion with the requirement text | blocker | BtB |
| B5 | Does each expected value come from a requirement source rather than from the code's current output? | Plan column "Source of expected outcome"; look for "inferred from code" | blocker | ch4 §4.5.2, pp. 89–90; ch11 §11.3, p. 266 |
| B6 | Is each unmanaged dependency verified at the system edge, with exact content, exact call count and no unexpected calls — including zero calls on rejection paths? (For support logging the domain-level logger type is far enough.) | Find the replaced type; is it the last one the project owns? Read the assertions | major | ch9 §9.1.1, pp. 219–222; §9.1.3, pp. 224–225; §9.2.3, p. 226 |
| B7 | Does each business scenario have an integration test for its longest happy path, through every out-of-process dependency? | List dependencies per scenario; find the test | major | ch8 §8.1.3, p. 188 |
| B8 | Are edge cases that only the controller can decide (stored data, external answers) covered by integration tests? | List such decisions in the controller; find tests | major | ch7 §7.5, pp. 178–179 |
| B9 | Do database assertions re-read state through a separate unit of work? | Follow the context/session used in Assert | major | ch10 §10.2.2, pp. 242–243 |
| B10 | Is the suite free of trivial and tautological tests (DTOs, assigning constructors, pass-through mappers, DI wiring, assertions on a double's configured value)? | Classify each test's target with decision tree 1 | major | ch4 §4.4.3, p. 82; ch7 §7.1.1, p. 154 |
| B11 | Is required support logging tested? | Find requirement-mandated log entries; find their test | major | ch8 §8.6, pp. 205–211 |

## C. Fast feedback

| # | Question | How to check | Severity | Cite |
|---|---|---|---|---|
| C1 | Are domain rules tested at unit level rather than repeated through the database or HTTP (except rules inside overcomplicated code that may not be refactored — tree 1 step 4a)? | Count integration tests per scenario; look for rule variations among them | major | ch8 §8.1.2, p. 187 |
| C2 | Are unit tests free of out-of-process dependencies? | Unit test project references and fixtures | major | ch2 §2.4, pp. 37–38 |
| C3 | Are integration tests limited to what unit tests cannot cover (no fail-fast paths, no separate repository or dispatcher tests, no trivial reads)? | Classify each integration test | major | ch8 §8.1.3, pp. 188–189; ch10 §10.5, pp. 252–254 |
| C4 | Are tests free of waits, sleeps and retry loops? | Search for sleep/delay calls and retry helpers | major | BtB (ch11 §11.6) |

## D. Maintainability

| # | Question | How to check | Severity | Cite |
|---|---|---|---|---|
| D1 | Does each test have exactly one Act (unit tests: always; an integration or end-to-end test may have several only when its out-of-process dependency is hard to bring into the required state)? | Read the body; look for act–assert–act | major | ch3 §3.1.2, pp. 43–44; ch8 §8.5.4, pp. 204–205 |
| D2 | Are tests free of branching, loops with conditional assertions and `try`/`catch`? | Search test bodies for control flow | major | ch3 §3.1.3, pp. 44–45 (`if`); loops and `try`/`catch`: BtB |
| D3 | Is arrangement reused through factory methods with parameters rather than constructor or setup state? | Look for fields holding the SUT or scenario data | major | ch3 §3.3, pp. 50–54 |
| D4 | Can each test be understood without reading other members (inputs relevant to the fact are visible in the test)? | Read one test in isolation | minor | ch3 §3.3.2, p. 52 |
| D5 | Are hand-written spies used at the system edge where they make assertions reusable, are stubs limited to unmanaged queries and non-deterministic inputs such as a clock, and are there no chains of doubles returning doubles? (Doubles on managed or in-process dependencies are A3/A5.) | List the doubles and what they replace | major | ch9 §9.1.2, pp. 222–224; ch6 §6.2.3, p. 127 (chains hurt maintainability; treating them as a finding is BtB) |
| D6 | Are parameterized tests readable (each row obviously one fact; accepted and rejected cases not mixed behind a flag)? | Read the data rows | minor | ch3 §3.5, pp. 58–60 |
| D7 | Is the SUT easy to spot and are the three sections visually separated? | Read | minor | ch3 §3.1.7–3.1.8, pp. 47–49 |
| D8 | Did the tests add only what they need (no speculative helpers, base classes, packages, abstractions)? | Diff of non-test-method code | major | ch1 §1.2.1, p. 8; BtB |

## E. Isolation and determinism

| # | Question | How to check | Severity | Cite |
|---|---|---|---|---|
| E1 | Are tests free of the system clock, random values and generated ids whose value matters? | Search for clock, random and id-generation calls in tests | major | ch11 §11.6, pp. 271–273 (time); BtB (random values, ids) |
| E2 | Can the tests run in any order and alone (no reliance on another test's data or on shared mutable fields)? | Look for shared state; run one test alone | major | ch2 §2.1.2, pp. 27–29; ch3 §3.3.1, p. 52 |
| E3 | Do database tests run sequentially and clean their data at the start of each test? | Test grouping/parallelism settings; where cleanup runs | major | ch10 §10.3, pp. 243–245 |
| E4 | Does the test database use the production DBMS, with the schema created by the project's migrations where it has them? | Fixture setup | blocker | ch10 §10.3.3, p. 246 (same DBMS); migrations: BtB, from ch10 §10.1.4, p. 234 |
| E5 | Do Arrange, Act and Assert use separate units of work? | Follow the contexts/sessions | major | ch10 §10.2.2, pp. 242–243 |

## F. Process

All BtB: they come from the developer's rules. They apply to work done under this skill. When reviewing someone else's tests, only F2 and F7 apply to them (did the tests' author change production code or delete tests?); the rest apply to your own review.

| # | Question | How to check | Severity |
|---|---|---|---|
| F1 | Is the test plan table present, one row per behavior, with every column filled and "inferred from code" rows flagged? | Read the report | major |
| F2 | Are production files unchanged (the only expected non-test edit being the new test project's entry in the solution file)? | Mutation `verify` output; read-only `git status`/`git diff`; no files added under production directories | blocker |
| F3 | Are mutation results reported (fault → killed/survived) and every survivor either fixed or justified? | Report section *Regression check* | major |
| F4 | Are suspected production bugs in their own section, each with requirement source, expected, actual and the failing test — and is that test still failing, not skipped or adjusted? | Report; test run output | blocker |
| F5 | Are ambiguous requirements listed as concrete questions with interpretations, and is any characterization test labeled as such? | Report; test names | major |
| F6 | Is there a *Deliberately not tested* list with reasons? | Report | minor |
| F7 | Were existing tests left in place, with removals and rewrites only recommended (unless the task authorized changes)? | Diff | blocker |
| F8 | Are testability recommendations specific (which refactoring, why, which tests it enables) and unapplied? | Report; diff | major |
| F9 | Were repository-level changes (solution entry, runner config, suppressions, packages) either authorized or listed as decisions taken? | Report; diff | major |
| F11 | Was every temporary production edit made through the mutation runner, and was nothing undone with `git checkout`, `git restore`, `git stash` or `git reset`? | Mutation log; commands run | blocker |
| F12 | Does the report contain every required section, in order, with "None." where empty? | Compare with the template in `SKILL.md` | minor |
| F10 | If a coverage figure was requested, is the measured number reported with what remains uncovered and why — without tests written to raise it? | Report; classify the new tests | blocker |

## Review-mode report template

Use this instead of the Write-mode report. Edit nothing. (The template is BtB.)

```markdown
## Verdict
<two or three sentences: what the suite protects, what it does not, whether it resists refactoring>

## Findings
| # | Severity | Test(s) | Smell | Principle (pillar) | Chapter | Rewrite or action |
|---|---|---|---|---|---|---|
<blockers first, then major, then minor; one row per smell, listing every test that shows it;
 "Rewrite or action" is concrete: the new test name and what it asserts, or "delete">

## Unprotected behaviors
<requirement or rule → why no existing test would fail if it broke → the test to add (level, style, dependencies)>

## Recommended suite
<the tests you would have, as a short plan table; which existing tests survive, which are rewritten, which are deleted>

## Production code observations
<test-only hooks, leaked details, missing seams, suspected bugs seen while reviewing — reported, not changed>

## Questions
<ambiguous requirements the review ran into>
```
