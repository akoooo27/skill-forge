# Anti-patterns and test smells

One row per smell: how to detect it, which pillar it damages, what to do, where the book says so. Pillars: **PR** protection against regressions, **RR** resistance to refactoring, **FF** fast feedback, **M** maintainability. "Report" means: write it in the report; do not change production code. **Beyond the book:** marks items the book does not state.

## Contents

1. [Coupling to implementation details](#1-coupling-to-implementation-details)
2. [Wrong test doubles](#2-wrong-test-doubles)
3. [Wrong level or wrong target](#3-wrong-level-or-wrong-target)
4. [Expected values and assertions](#4-expected-values-and-assertions)
5. [Structure and readability](#5-structure-and-readability)
6. [Isolation and determinism](#6-isolation-and-determinism)
7. [Database tests](#7-database-tests)
8. [Production code changed for tests](#8-production-code-changed-for-tests)
9. [Process smells](#9-process-smells)

## 1. Coupling to implementation details

| Smell | Detection signal | Hurts | Fix | Cite |
|---|---|---|---|---|
| Testing a private method | Reflection with non-public binding flags; `InternalsVisibleTo`; a member made public or internal that only tests call | RR | Test through the public behavior that uses it. If that cannot cover it: dead code, or a missing abstraction — report and recommend extraction. Exception: a non-public member that is part of a real contract with an ORM or factory may be used through that same mechanism | ch11 §11.1, pp. 260–263 |
| Exposing private state | A getter, field or hook that only tests read; reading private fields by reflection | RR | Assert what production code can observe (a result, later behavior, an event) | ch11 §11.2, pp. 263–264 |
| Asserting internal structure | Test checks types, order or count of internal collaborators, generated SQL text, or source text | RR | Assert the end result the client receives | ch4 §4.1.3–4.1.4, pp. 71–75; §4.4.4, pp. 83–84 |
| Verifying intra-system calls | `Received`/`Verify` on a domain class, an in-process service, a repository | RR | Use the real collaborator; assert output or state | ch5 §5.3.2–5.3.3, pp. 110–114 |
| Asserting a stub interaction | `Received`/`Verify` on a method that returns data (clock, reader, lookup) | RR | Delete the interaction assertion; assert the outcome | ch5 §5.1.3, pp. 96–97 |
| Test not traceable to a requirement | You cannot name the rule it protects | RR, PR | Restructure around a behavior, or delete (exception: complex utility algorithms) | ch4 §4.5.2, p. 90 |
| Test named after a method | Name contains a production method name or a `Method_Scenario_Result` template | M, RR | Rename to a domain fact (utility code excepted: method names are acceptable there, p. 57) | ch3 §3.4, pp. 54–58 |

## 2. Wrong test doubles

| Smell | Detection signal | Hurts | Fix | Cite |
|---|---|---|---|---|
| A test double for every constructor dependency | Each dependency of the SUT is a substitute | RR, PR | Real in-process collaborators; doubles only for unmanaged dependencies | ch2 §2.3, pp. 34–37; ch5 §5.4, pp. 114–116 |
| Mocking a managed dependency | Substitute for a repository or ORM context; in-memory or look-alike database provider | RR, PR | Real database instance; if impossible, no integration test — report | ch5 §5.4.1, pp. 115–116; ch8 §8.2.3, pp. 192–193; ch10 §10.3.3, p. 246 |
| Mock not at the system edge | The replaced type is a domain-level wrapper or dispatcher while an owned adapter sits behind it | PR, RR | Replace the last owned type; keep the wrapper real; assert the outgoing content. Exception: where only the existence and data of the message matter, not its exact structure (support logging), the domain-level type is far enough | ch9 §9.1.1, pp. 219–222; §9.1.3, pp. 224–225 |
| No call count / wildcard content | `Received()` without a number; argument matchers for contract fields; no check for extra calls | PR | Exact content, exact count, no other calls | ch9 §9.2.3, p. 226 (counts, unexpected calls); wildcards: beyond the book |
| Replacing a type you do not own | Substitute for an SDK, HTTP or SMTP client type, or for the generic logger | PR, RR | Replace the project's adapter. If none exists — book: write one and mock it; this skill (beyond the book): report and recommend it | ch9 §9.2.4, p. 227 |
| Mocking a concrete class | Partial mock; `virtual` added so a test can override; base behavior kept | RR, M | Report the mixed responsibilities; test through the entry point | ch11 §11.5, pp. 268–271 |
| Mocks in tests of domain logic | A test double whose calls are verified, or any double for an in-process collaborator, appears in a test of domain logic | RR | Domain logic takes values and real collaborators; move interaction checks to the integration test | ch9 §9.2.1, p. 225 |
| Expectations built from production code | Spy or assertion uses production constants, formatters or helpers | PR | Restate literals in the test | ch9 §9.1.2, p. 224 |
| Mock chains | A double returns a double that returns a double | M | Assert on values instead. **Beyond the book:** often a hint of a design problem | ch6 §6.2.3, p. 127 (chains make tests larger and less maintainable) |

## 3. Wrong level or wrong target

| Smell | Detection signal | Hurts | Fix | Cite |
|---|---|---|---|---|
| Trivial test | Tests of auto-properties, constructors that assign, DTOs/records, pass-through mappers, DI registration, framework behavior | PR ≈ 0 | Delete; record the decision not to test | ch4 §4.4.3, p. 82; ch7 §7.1.1, p. 154; §7.3.2, p. 168 |
| Tautology test | Asserts a value the test itself configured on a double; assertion-free test | PR = 0 | Delete | ch4 §4.4.3, p. 82; ch1 §1.3.3, pp. 12–13 |
| Unit-testing a controller with its database mocked | Handler tested with its managed dependency or its in-process collaborators substituted | RR, PR | Integration test with real managed dependencies. Not a smell when every out-of-process dependency of the controller is unmanaged: replacing them all is correct and the test is then a unit test | ch8 §8.1.1, pp. 186–187; §8.2.3, pp. 192–193 |
| Edge cases tested through the slow path | Each domain rule repeated through HTTP or the database | FF, M | Move to unit tests; keep the longest happy path and unreachable edge cases. Exception: overcomplicated code that may not be refactored (decision tree 1 step 4a) | ch8 §8.1.2, p. 187 |
| Testing fail-fast paths at integration level | Integration test for a guard whose omission would throw immediately | M | Unit test the precondition instead | ch8 §8.1.3, pp. 188–189 |
| Repository or dispatcher tested separately | Test classes dedicated to repositories, ORM context, event dispatcher | M | Cover through use-case integration tests | ch10 §10.5.2, pp. 253–254 |
| Testing trivial reads | Integration tests for simple queries | M | Test only complex or important reads | ch10 §10.5.1, pp. 252–253 |
| Verifying diagnostic logging | Assertions on the generic logger for developer messages | RR | Delete; test only support logging required by the business | ch8 §8.6, pp. 205–211 |
| Testing a technical precondition | Tests for null or length guards with no domain meaning | PR ≈ 0 | Low value ("not much value in testing it"; the book calls this a general guideline, not a hard rule): candidate for deletion; test the preconditions that guard invariants | ch7 §7.3.3, p. 169 |
| Layer-by-layer tests | Each layer tested with the next one mocked | PR, RR | Fewer, overarching integration tests | ch8 §8.5.2, pp. 200–202 |

## 4. Expected values and assertions

| Smell | Detection signal | Hurts | Fix | Cite |
|---|---|---|---|---|
| Leaking domain knowledge | Expected value computed in the test with the production formula, constants or helpers | RR, PR | Hard-code results derived from the requirement | ch11 §11.3, pp. 264–266 |
| Expected value copied from the code's output | Test was written by running the code and pasting the result where a requirement exists | PR | Derive from the requirement; if the code disagrees, report a suspected bug | ch4 §4.5.2, pp. 89–90; **Beyond the book** for the reporting step |
| Outcome only partly asserted | Behavior has several outcomes (return value, state, event, message); test checks one, or only "not null"/"no exception" | PR | Assert every component of the outcome | ch1 §1.3.3, pp. 12–13 |
| Weakened assertion | Exact check replaced by a range, a contains, "is error", a wildcard — to get green | PR | Restore the requirement's strictness; triage the failure | **Beyond the book** (from PR) |
| Locked-in ambiguity | An ordinary test asserts behavior no requirement defines | RR, PR | Ask, or list the question; keep it as a labeled characterization test only if a safety net is needed before the code changes (tree 5 step 3c) | **Beyond the book** |
| Assertion bloat | Long field-by-field assertions | M | Book: when the asserted class is inherently a value, give it equality members and compare whole values; when it is not, that would be code pollution. **Beyond the book:** do not change production code — compare whole values where equality already exists, otherwise assert fields or use structural comparison, and recommend the value object | ch3 §3.1.5, p. 47; ch6 §6.2.3, pp. 126–127 |

## 5. Structure and readability

| Smell | Detection signal | Hurts | Fix | Cite |
|---|---|---|---|---|
| Multiple Act sections | Act–Assert–Act–Assert in one test; "lifecycle" tests | M | One test per act (exception: hard-to-manage out-of-process dependencies) | ch3 §3.1.2, pp. 43–44; ch8 §8.5.4, pp. 204–205 |
| Branching in tests | `if` or other branching; **beyond the book:** conditional asserts in loops, `try`/`catch` used to steer the test | M | Split into separate tests | ch3 §3.1.3, pp. 44–45 (names `if` statements) |
| Shared constructor fixture | SUT or scenario data built in the constructor/setup and kept in fields | M | Private factory methods with parameters | ch3 §3.3, pp. 50–54 |
| Multi-line Act hiding an API problem | Several calls needed to perform one operation | (design) | Write it as required; report the encapsulation gap | ch3 §3.1.4, pp. 45–47 |
| Over-generic parameterized test | Rows need an `expected` flag and the meaning of a row is not obvious | M | Split positive and negative cases; or separate tests | ch3 §3.5, pp. 58–60 |
| Magic test data | Unexplained literals shared from setup | M | Name them through factory parameters | ch3 §3.3.3, pp. 52–53 |

## 6. Isolation and determinism

| Smell | Detection signal | Hurts | Fix | Cite |
|---|---|---|---|---|
| Ambient time in tests | `DateTime.Now`/`UtcNow`, system clock, relative dates built from "now" | RR (flaky), PR (no exact boundary) | Literal instants passed in; fixed clock stub at the controller | ch11 §11.6, pp. 271–273 |
| Random or generated data | Random numbers, generated ids whose value matters | RR | Fixed literals | **Beyond the book** for random data and ids (ch2 §2.1.2, p. 29 only classifies such dependencies as volatile) |
| Sleeping | `Thread.Sleep`, `Task.Delay`, polling with timeouts to "let time pass" | FF, RR | Control time as a value | ch11 §11.6, pp. 271–273; **Beyond the book** |
| Shared mutable state between tests | Mutable statics, singletons, shared doubles that are never reset | isolation | Fresh instances per test; if it is production static state, report | ch2 §2.1.2, pp. 27–29; ch3 §3.3.1, p. 52 |
| Ambient context in production | Static logger, static clock, service locator | (design) | Report; recommend explicit injection | ch8 §8.6.4, pp. 212–213; ch11 §11.6.1, pp. 271–272 |

## 7. Database tests

| Smell | Detection signal | Hurts | Fix | Cite |
|---|---|---|---|---|
| In-memory or different-vendor database | EF Core InMemory, SQLite in place of the production DBMS | PR, RR | Same DBMS as production | ch10 §10.3.3, p. 246 |
| One unit of work for the whole test | The same context/session seeds, acts and asserts; assertions on tracked instances | PR | Separate units of work; re-read to assert | ch10 §10.2.2, pp. 242–243; ch8 §8.3.4, p. 197 |
| Cleanup at the end, or rollback wrapper | Teardown deletes data; each test wrapped in a transaction that is never committed | isolation, PR | Clean at the start of each test | ch10 §10.3.2, pp. 244–245 |
| Parallel database tests | Database tests in the default parallel group; unique-data tricks to avoid collisions | isolation, M | Run them sequentially | ch10 §10.3.1, pp. 243–244 |
| Schema not from migrations | Tests create the schema from the model while the project ships migrations | PR | Apply the project's migrations | Beyond the book (from ch10 §10.1.4, p. 234: every schema change goes through migrations) |
| Depending on leftover data | A test passes only after another has run | isolation | Each test arranges its own data | ch10 §10.3, p. 243 |

## 8. Production code changed for tests

Under this skill's rules these are never done by the agent; when found in a review they are findings.

| Smell | Detection signal | Hurts | Fix | Cite |
|---|---|---|---|---|
| Code pollution | Test-only switches, setters, hooks, `…ForTesting` members, environment flags | M (of production) | Report. The book's remedy is an interface with a production implementation and a test fake, which it calls a milder form of pollution | ch11 §11.4, pp. 266–268 |
| Interface on a domain class or managed dependency, single implementation | `IUser`, `IOrderRepository` with one implementation, used only by tests | RR | Report; real instances in tests | ch8 §8.4, pp. 197–200 |
| Equality members added for assertions | `Equals`/record conversion on an entity only so tests can compare | M (of production) | Assert fields or use structural comparison | ch6 §6.2.3, p. 127 |
| Visibility widened | `private` → `internal`/`public`, `InternalsVisibleTo` for tests | RR | Report; test through public behavior. Exception: the ORM-or-factory contract case (§11.1.3, pp. 261–263) | ch11 §11.1–11.2, pp. 260–264 |

## 9. Process smells

**Beyond the book** unless cited.

| Smell | Detection signal | Why it hurts | Fix |
|---|---|---|---|
| Coverage as a target | Tests added for trivial code after a coverage request; assertion-light tests | Effort goes to code that cannot break; false confidence | Measure, classify the gaps, test what deserves it, report the number honestly (ch1 §1.3.4, p. 15) |
| Production edited to make a test pass | Source changed outside the mutation protocol | The developer's code changes without their decision | Keep the test; report the bug and the proposed fix |
| Test skipped or deleted to get green | Skip attribute, commented-out test, deleted assertion | Hides a known defect | Leave it failing; the developer decides |
| Silent infrastructure changes | New global config, analyzer suppressions or packages not mentioned | Decisions taken for the developer | Ask first, or take the least invasive option and report |
| Undoing with version control | `git checkout`/`restore`/`stash` used to revert an experiment | Can destroy uncommitted work | Restore from saved bytes (`scripts/mutation.py`) |
