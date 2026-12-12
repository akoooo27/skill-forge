# Beyond the book

Khorikov's book covers unit, integration and end-to-end tests of business applications. This file does two things: it gives a procedure for judging any other kind of test with the book's own frame of reference, and it lists every place where this skill goes past what the book says. **Everything here is extrapolation, not Khorikov's position.** Where the book is silent, say so; do not attribute these notes to him.

Apply the notes in §2 only when the project already uses that test type or the developer asks for it. Do not introduce a new kind of test or a new package on your own.

## Contents

1. [Judging a test type the book does not cover](#1-judging-a-test-type-the-book-does-not-cover)
2. [Notes on specific test types](#2-notes-on-specific-test-types)
3. [When concurrent requests can break an invariant](#3-when-concurrent-requests-can-break-an-invariant)
4. [Every extrapolation in this skill](#4-every-extrapolation-in-this-skill)

## 1. Judging a test type the book does not cover

The four pillars apply to any automated test (ch4 §4.1, p. 68). For a test type the book does not discuss, answer these in order and write the answers into the plan:

1. **What observable behavior or rule does it protect, and who relies on it?** Name the client: a user, another system, another team, or the developers themselves (an architectural rule is a requirement the team set). If nobody can be named, stop: no test.
2. **Protection against regressions:** which realistic mistakes would make it fail? How likely and how costly are they? Would an existing test already fail for the same mistake?
3. **Resistance to refactoring:** list changes that keep that behavior intact (renames, moves, reformatting, internal restructuring, harmless output changes). Would any of them make it fail? If yes, narrow what the test checks until the answer is no — or drop the test.
4. **Fast feedback:** how long does it take and what does it need to run (containers, network, credentials)? Is that proportionate to (2)?
5. **Maintainability:** how much setup, how readable is a failure, who has to update what when it legitimately changes?
6. **Decide** with the product rule: if any pillar is near zero, do not write it. Otherwise place it at the cheapest level that still gives the protection, and keep the count small.
7. **Expected outcomes** still come from a requirement or stated rule, never from the current behavior (decision tree 5).

## 2. Notes on specific test types

### Architecture tests (for example NetArchTest)

- *What they protect:* dependency rules the team has decided — for instance "the domain assembly does not reference infrastructure" (the one-way dependency the book describes for the hexagonal architecture, ch5 §5.3.1, p. 107, though the book does not suggest testing it).
- *Pillars:* fast, cheap, and resistant to refactoring **when the rule is a stated architectural decision**. Brittle when the rule encodes incidental structure (exact folder names, naming patterns nobody decided, "every handler ends in Handler").
- *Do:* one test per decided rule; take the rule from an architecture document or the developer, not from how the code happens to look; name it as the rule.
- *Do not:* generate rules from the current dependency graph; assert class counts or naming conventions without a decision behind them.

### Aspire distributed-application tests

- *What they are:* tests that start the AppHost and its resources (the application's projects, containers) and call them over real endpoints. In the book's terms these are end-to-end tests: out-of-process, all dependencies real (ch2 §2.4.1, pp. 38–39; ch8 §8.3.3, pp. 195–196).
- *Pillars:* the best protection and resistance to refactoring, the worst speed and upkeep. The book's guidance for end-to-end tests applies: very few, the longest happy path of the most critical scenarios, only where integration tests cannot give the same protection.
- *Do:* use them to check what in-process integration tests cannot — wiring between services, resource configuration, startup. Verify managed stores through the application's API; verify unmanaged effects at a controllable stand-in for the external system.
- *Do not:* move business-rule edge cases here; assert on resource internals or logs.

### Snapshot (approval) tests

- *What they protect:* a large output whose exact shape is a contract — a rendered email, a serialized message, an API response other parties parse.
- *Pillars:* cheap to write, strong protection — and poor resistance to refactoring when the snapshot includes anything that is not contract (ordering, whitespace, timestamps, ids, incidental fields). The main risk is to expected values: a snapshot recorded from the current output is "expected value copied from the implementation" unless a person has checked it against the requirement.
- *Do:* snapshot only outputs that are observable behavior; scrub non-deterministic and non-contract parts; review the first snapshot line by line against the requirement before accepting it; treat every snapshot diff with the failure-triage tree.
- *Do not:* re-approve a changed snapshot to get green; snapshot internal object graphs; use a snapshot where two or three literal assertions would say the same.

### Property-based tests

- *What they protect:* invariants that hold for whole classes of input — "a refund never exceeds what was paid", "serialize then parse returns the original" — for code in the domain-model/algorithm quadrant.
- *Pillars:* strong protection against cases nobody thought of; good resistance to refactoring when the property is a business invariant. Slower and harder to read than example tests; failures need shrinking to be understood.
- *Do:* state properties that come from requirements; keep example-based tests for the named boundaries; fix the seed or record failing cases so runs are repeatable.
- *Do not:* write a property that re-implements the algorithm (the property-based form of leaking domain knowledge, ch11 §11.3); replace readable boundary examples with generators.

## 3. When concurrent requests can break an invariant

The book does not discuss race conditions or tests for them; its only word on concurrency is that database tests should run one after another (ch10 §10.3.1, pp. 243–244). Everything in this section is this skill's.

*When it applies:* a stated invariant ("a seat is reserved only once", "a balance never goes below zero") is enforced by load → check in memory → save, and nothing serializes those steps: no transaction with a lock, no concurrency token, no unique constraint. Two requests can both pass the check and both save. Do not go looking for races beyond the invariants in your plan, and write no stress or load tests unasked.

1. **Report it as a suspected production bug** (non-negotiable 4), whether or not you can reproduce it: the requirement, the interleaving step by step, what ends up stored. If you did not reproduce it, say "by reasoning, not reproduced".
2. **Prefer a reproduction that is deterministic.** If the existing public API lets you fix the order yourself — two units of work that both load, then both decide, then save one after the other — the test needs no threads and fails every time. Assert the stored end state the requirement demands (one reservation for the seat), not an exception type the requirement never names.
3. **A test that fires requests in parallel is probabilistic.** While the bug exists it can pass by luck, so a green run proves nothing: weak protection against regressions. It is acceptable only if every assertion holds under *every* interleaving of correct code — then it cannot raise a false alarm once the bug is fixed. Assert the invariant (stored state, exact count of messages at the edge, the set of responses regardless of order); never assert which request wins.
4. **Do not buy determinism with production changes or timing tricks.** No hooks, delays or test-only switches in production code (code pollution, ch11 §11.4, pp. 266–268; non-negotiable 1). No sleeps, retries or repeat-until-it-fails loops in the test.
5. **Say what kind of test it is.** In the plan and the report, label a parallel test as timing-dependent, give how many of how many runs failed on the unmodified code, and state that passing does not show the race is gone. Like any test that exposes a suspected bug it stays failing and unskipped, and it is filtered out of the mutation command. Whether it stays in the suite after the fix is the developer's decision: list that under *Testability recommendations that need authorization*.

## 4. Every extrapolation in this skill

So that nothing here is mistaken for the book, this is the complete list of rules in this skill that Khorikov does not state. Each is marked "Beyond the book" (or "BtB") where it appears in `references/`; in `SKILL.md` the whole procedure is declared as this skill's in the paragraph "What is Khorikov's and what is not".

| Extrapolation | Where | Basis |
|---|---|---|
| Production code is never changed; refactorings the book prescribes become recommendations | `SKILL.md` non-negotiable 1; trees 1 and 6 | Developer's rule |
| Self-reverting mutation protocol to demonstrate protection against regressions | `SKILL.md` step 7; `scripts/mutation.py` | Developer's rule; pillar 1 |
| Refactoring-resistance check by listing behavior-preserving refactorings | `SKILL.md` step 7 | Pillar 2 (ch4 §4.1.2) turned into a procedure |
| Test plan table and fixed report format | `SKILL.md` | Developer's rule |
| Failure triage with "only a requirement source justifies changing an expectation" | Tree 4 | Pillar 1; black-box rule (ch4 §4.5.2) |
| Suspected-bug and ambiguity reporting; failing requirement tests stay failing and unskipped | Tree 4; example 12 | Developer's rule |
| Characterization tests, always labeled | Tree 5; `foundations.md` glossary | Developer's rule; nearest book statement ch11 §11.3, p. 266 |
| Procedure for deriving invariant, boundary and failure tests | `unit-testing.md` §8 | Pillar 1; ch8 §8.1.2 says where edge cases go, not how to find them |
| Integration-level edge-case tests for overcomplicated code that may not be refactored | Tree 1 step 4 | Developer's rule vs ch7 §7.1 |
| Generated ids and randomness treated like time; no sleeping in tests | `unit-testing.md` §10; tree 2 step 2; tree 6 step 1 | ch11 §11.6 and ch6 §6.3.1 generalized |
| Loops with conditional assertions and `try`/`catch` treated like `if` | `unit-testing.md` §2 | ch3 §3.1.3 |
| Not adding equality members or value objects to production for assertions the book would add them for | `unit-testing.md` §2; tree 3 | Developer's rule vs ch3 §3.1.5, ch6 §6.2.3 |
| Shared fixtures limited to infrastructure; no magic values; mock chains as a design hint | `unit-testing.md` §4; `mocking.md` §7 | ch3 §3.3.3; ch6 §6.2.3 |
| The four questions for scoring one test | `foundations.md` §2 | ch4 §4.4 |
| Driving the happy path through an in-process HTTP host | `integration-testing.md` §9 | ch4 §4.1.1 (code you did not write counts) |
| One integration test per distinct transport mapping | `integration-testing.md` §2 | Pillars 1 and 3 |
| A local recording stand-in for the external endpoint, behind the real adapter | Tree 2 step 4b | ch9 §9.1.1 (verify what leaves the system) |
| Asserting an outcome that follows from a stated rule by plain reasoning | Tree 5 step 2 | ch4 §4.5.2 |
| Assertions as strict as the requirement; a weakened assertion is a blocker | `SKILL.md` non-negotiable 2; checklist B4 | Pillar 1 |
| The Review-mode report template; "boundary" as a term and the four Kind values of the plan table | `review-checklist.md`; `foundations.md` §8 | Developer's rule |
| Required log entries written through a generic logger: reported, not asserted and no logger type added; treating an entry with no requirement as diagnostic | `integration-testing.md` §7; example 11 | ch8 §8.6 |
| Test database schema created by applying the project's migrations | `integration-testing.md` §4; tree 2; checklist E4 | ch10 §10.1.4, p. 234 |
| No argument wildcards for contract content; a library mock where a spy adds nothing | `mocking.md` §4–5 | ch9 §9.1.1–9.1.2 |
| Controller edge cases beyond the book's two examples (overlap with stored data, "not found") | Tree 1 step 3b; `integration-testing.md` §2 | ch7 §7.5 |
| Not adding adapters, interfaces or test fakes that the book itself would add | Tree 2 step 4c; tree 6 step 7; `mocking.md` §6 | Developer's rule |
| No retries or sleeps to cure flakiness; end-to-end tests not added unasked | Tree 4; `integration-testing.md` §9 | Pillars; developer's rule |
| Handling a coverage target: measure, classify, test what deserves it, report honestly | `foundations.md` §6 | ch1 §1.3.4 |
| What to do when the developer cannot be asked | `SKILL.md` | Developer's rule |
| Project cosmetics win over the book's naming format | `unit-testing.md` §3 | Developer's rule |
| Severities and the review checklist's process section | `review-checklist.md` | Developer's rule |
| All tool-specific guidance (xUnit v3, Shouldly, NSubstitute, Testcontainers, WebApplicationFactory, coverlet, pytest and others) | `stacks/` | The book uses xUnit 2, Moq and Fluent Assertions |
| The four notes in §2 above | this file | Pillars (ch4) |
| Handling an invariant that concurrent requests can break: report by reasoning, deterministic reproduction first, a parallel test only when it cannot raise a false alarm, always labeled | §3 above | Pillars 1 and 2; ch11 §11.4; the book is silent on races |
| A build-breaking mutation is "did not compile", not a kill | `SKILL.md` step 7; `scripts/mutation.py` | Pillar 1: only a failing test shows protection |
| Stopping only the processes and containers the agent itself started | `SKILL.md` step 7 | Developer's machine is shared; nothing in the book |
