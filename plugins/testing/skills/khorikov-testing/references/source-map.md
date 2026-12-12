# Source map

Every principle this skill takes from Khorikov, *Unit Testing: Principles, Practices, and Patterns* (Manning, 2020), with chapter, section and **book page**, and where the skill uses it. Use it to cite a rule in a review. Rules the book does not state are listed in `beyond-the-book.md` §4, not here.

Abbreviations: F `foundations.md` · U `unit-testing.md` · I `integration-testing.md` · M `mocking.md` · AP `anti-patterns.md` (APn = its section n) · T `decision-trees.md` (T1–T6) · C `review-checklist.md` · E `examples/NN`.

## Contents

- [Chapter 1](#chapter-1--the-goal-of-unit-testing) · [Chapter 2](#chapter-2--what-is-a-unit-test) · [Chapter 3](#chapter-3--the-anatomy-of-a-unit-test) · [Chapter 4](#chapter-4--the-four-pillars-of-a-good-unit-test) · [Chapter 5](#chapter-5--mocks-and-test-fragility) · [Chapter 6](#chapter-6--styles-of-unit-testing)
- [Chapter 7](#chapter-7--refactoring-toward-valuable-unit-tests) · [Chapter 8](#chapter-8--why-integration-testing) · [Chapter 9](#chapter-9--mocking-best-practices) · [Chapter 10](#chapter-10--testing-the-database) · [Chapter 11](#chapter-11--unit-testing-anti-patterns)

## Chapter 1 — The goal of unit testing

| Principle | § | Page | Used in |
|---|---|---|---|
| The goal of testing is sustainable growth of the project | 1.2 | 5–7 | F1 |
| Tests are code; code is a liability; keep only tests whose value exceeds their upkeep | 1.2.1, 1.4.3 | 8, 17 | F1, SKILL |
| Coverage is a good negative indicator and a bad positive one | 1.3 | 9, 15 | F6 |
| Line coverage can be gamed; branch coverage is better but blind to assertions and to library code | 1.3.1–1.3.3 | 9–15 | F6 |
| A test must verify every component of the outcome | 1.3.3 | 12–13 | F1, C-B3, AP4 |
| Never make a coverage number a target | 1.3.4 | 15 | F6, C-F10, AP9 |
| Suite quality is judged test by test, by reasoning | 1.4 | 15–16 | F1 |
| Focus testing effort on the domain model | 1.4.2 | 16 | F1 |

## Chapter 2 — What is a unit test?

| Principle | § | Page | Used in |
|---|---|---|---|
| A unit test verifies a unit of behavior, quickly, in isolation from other tests; otherwise it is an integration test | 2.1, 2.4 | 21, 37 | F4, U1 |
| Shared, private, out-of-process and volatile dependencies | 2.1.2 | 28–29 | F8, T2 |
| London vs classical: what is isolated, what a unit is, what gets doubles | 2.2 | 30 | F5 |
| Values and value objects are not replaced; collaborators are mutable or shared | 2.2.1 | 31–32 | F8, T2 |
| Test units of behavior, not units of code | 2.3.1 | 34–35 | F4, E01 |
| A large object graph that is hard to set up is a design problem mocks only hide | 2.3.2 | 35 | F5 |
| Over-specification is the main objection to the London school | 2.3.4 | 37 | F5, E01 |
| End-to-end tests are integration tests with all or most out-of-process dependencies | 2.4.1 | 38–39 | F4, I9 |

## Chapter 3 — The anatomy of a unit test

| Principle | § | Page | Used in |
|---|---|---|---|
| Arrange–Act–Assert | 3.1.1 | 42–43 | U2 |
| One Act; several Acts mean several units of behavior | 3.1.2 | 43–44 | U2, C-D1, E08 |
| No `if` statements in tests, integration tests included | 3.1.3 | 44–45 | U2, C-D2 |
| Arrange is the largest section; extract factory methods when it grows | 3.1.4 | 45 | U2 |
| A multi-line Act can signal a lack of encapsulation in the SUT | 3.1.4 | 45–47 | U2, T6 |
| Several assertions per behavior are fine; a bloated Assert may signal a missing abstraction | 3.1.5 | 47 | U2 |
| Unit tests need no teardown | 3.1.6 | 47 | U2 |
| Name the SUT `sut`; separate sections; drop section comments in small tests | 3.1.7–3.1.8 | 47–49 | U2 |
| Reuse fixtures through private factory methods, not constructors | 3.3 | 50–53 | U4, E08 |
| Exception: a fixture used by all or almost all tests (typically a database connection) may be set up once, in a base class | 3.3.3 | 54 | U4 |
| Name tests as plain-language facts; no rigid policy; no method names; "is", not "should be" | 3.4 | 54–58 | U3 |
| Parameterized tests trade readability for brevity | 3.5 | 58–60 | U5 |
| Attribute data must be compile-time constants | 3.5.1 | 60–62 | dotnet §5 |
| An assertion library improves readability | 3.6 | 62–63 | dotnet §6 |

## Chapter 4 — The four pillars of a good unit test

| Principle | § | Page | Used in |
|---|---|---|---|
| Four pillars apply to every automated test | 4.1 | 68 | F2 |
| Protection against regressions: amount, complexity and significance of code executed; library code counts | 4.1.1 | 68–69 | F2 |
| Resistance to refactoring; false positives and their damage | 4.1.2 | 69–71 | F2 |
| False positives come from coupling tests to implementation details; verify the end result | 4.1.3–4.1.4 | 71–76 | F2, F3 |
| Accuracy: false negatives vs false positives; signal and noise | 4.2 | 76–79 | F2 |
| Fast feedback; maintainability (understanding and running the test) | 4.3 | 79–80 | F2 |
| Value is the product of the four; set a high bar | 4.4 | 80 | F2, SKILL |
| The first three pillars are mutually exclusive at the maximum; extremes: end-to-end, trivial, brittle tests | 4.4.1–4.4.4 | 81–84 | F2, AP3 |
| Resistance to refactoring is non-negotiable; trade protection against speed | 4.4.5 | 85–86 | F2, SKILL |
| Test Pyramid and its exceptions (CRUD; API over one database) | 4.5.1 | 87–89 | F4 |
| Write tests black-box; analyze them white-box; untraceable tests are brittle | 4.5.2 | 89–90 | F7, T5, C-A1 |

## Chapter 5 — Mocks and test fragility

| Principle | § | Page | Used in |
|---|---|---|---|
| Two kinds of test double: mocks (outgoing, examined) and stubs (incoming, only emulated); spies are hand-written mocks | 5.1.1 | 93–94 | M1, F8 |
| A mocking-library class is a tool that can create either kind | 5.1.2 | 94–95 | M1 |
| Never assert interactions with stubs | 5.1.3 | 96–97 | M7, C-A4, E02 |
| Commands map to mocks, queries to stubs (CQS) | 5.1.5 | 97–98 | M1 |
| Observable behavior: an operation or state that helps the client achieve a goal; the rest is implementation detail | 5.2.1 | 99–100 | F3 |
| In a well-designed API the public API coincides with observable behavior; leaking implementation details | 5.2.1–5.2.4 | 100–105 | F3 |
| More than one operation per client goal suggests a leak | 5.2.2 | 103 | F3 |
| Encapsulation protects invariants | 5.2.3 | 103–104 | U8 |
| Hexagonal architecture; each layer has its own observable behavior | 5.3.1 | 106–110 | F3 |
| Intra-system communication is an implementation detail; inter-system communication is not | 5.3.2 | 110–111 | F3, M2, T2 |
| Mocking is legitimate for calls that cross the application boundary with externally visible effects | 5.3.3, 5.4.2 | 113, 116 | M2 |
| A dependency only your application can reach (its database) is not mocked | 5.4.1 | 115–116 | F3, M2, T2 |

## Chapter 6 — Styles of unit testing

| Principle | § | Page | Used in |
|---|---|---|---|
| Output-based, state-based and communication-based testing | 6.1 | 120–123 | U6, T3 |
| Comparison of the styles on resistance to refactoring and maintainability | 6.2 | 123–128 | U6 |
| Value-object equality for assertions only where the type is inherently a value; otherwise code pollution | 6.2.3 | 126–127 | T3, AP8 |
| Prefer output-based testing | 6.2.4 | 127–128 | T3, E10 |
| Mathematical functions; hidden inputs and outputs | 6.3.1 | 128–131 | U6, U10 |
| Functional core and mutable shell | 6.3.2–6.4 | 132–145 | U6 |
| Functional architecture has costs: applicability, performance, code size; apply it strategically | 6.5 | 146–149 | U6, T3 |

## Chapter 7 — Refactoring toward valuable unit tests

| Principle | § | Page | Used in |
|---|---|---|---|
| Four types of code by complexity/domain significance and number of collaborators | 7.1.1 | 152–155 | T1, U7 |
| Better no test than a bad test; 100% coverage is not a goal | 7.1.1 | 154–155 | F2, F6 |
| Humble Object: split logic from hard-to-test dependencies | 7.1.2 | 155–158 | F8, T1 |
| Injecting interfaces for out-of-process dependencies into the domain model is not enough | 7.2.2 | 160 | T1 |
| Trivial constructors are not worth testing | 7.3.2 | 168 | T1, AP3, E09 |
| Test preconditions that have domain significance | 7.3.3 | 169 | T1, U9 |
| Controller trade-off: domain model testability, controller simplicity, performance — two of three | 7.4 | 169–172 | T1 (report) |
| CanExecute/Execute | 7.4.1 | 172–174 | U9, T1 |
| Domain events to track changes; test them in unit tests | 7.4.2 | 175–178 | U9, E08 |
| Some decisions must stay in the controller and are covered by integration tests | 7.5 | 178–179 | T1, I2 |
| Do not mock collaborators inside the domain model; onion layers of observable behavior | 7.5 | 179–180 | F3, M2 |

## Chapter 8 — Why integration testing?

| Principle | § | Page | Used in |
|---|---|---|---|
| Integration tests cover controllers; unit tests cover the domain model | 8.1.1 | 186–187 | F4, I1 |
| Edge cases in unit tests; one happy path plus unreachable edge cases in integration tests | 8.1.2 | 187 | I2, T1 |
| Longest happy path through all out-of-process dependencies | 8.1.3, 8.3.1 | 188, 194 | I2, T1 |
| Fail Fast as an alternative to integration tests | 8.1.3 | 188–190 | I2, T1 |
| Managed vs unmanaged dependencies; real instances vs mocks | 8.2.1 | 190–191 | I3, T2 |
| A database shared with other applications: shared tables are unmanaged | 8.2.2 | 191–192 | I3, T2 |
| If the real database cannot be used, write no integration tests rather than mock it | 8.2.3 | 192–193 | I3, T2 |
| Check database state independently of the input data | 8.3.4 | 196–197 | I4 |
| End-to-end tests optional when managed dependencies are real | 8.3.3 | 195–196 | I9 |
| An interface with a single implementation is not an abstraction; use them only to mock unmanaged dependencies | 8.4 | 197–200 | I8, AP8 |
| Explicit domain boundary, few layers, no circular dependencies | 8.5.1–8.5.3 | 200–204 | I8 |
| Multiple acts only for hard-to-manage out-of-process dependencies | 8.5.4 | 204–205 | U2, I2 |
| Support logging is observable behavior; diagnostic logging is not | 8.6.1 | 205–206 | I7, E11 |
| Dedicated domain logger; domain events for support logging in the domain model | 8.6.2 | 207–211 | I7 |
| Ambient context (static logger) is an anti-pattern; inject explicitly | 8.6.4 | 212–213 | T6, AP6 |

## Chapter 9 — Mocking best practices

| Principle | § | Page | Used in |
|---|---|---|---|
| Mocks only for unmanaged dependencies | intro | 216 | M2 |
| Verify interactions at the very edge of the system; mock the last type before the dependency | 9.1.1 | 219–222 | M3, T2, E04 |
| Spies are superior to mocks at the edge; tests must not rely on production code for expectations | 9.1.2 | 222–224 | M4, E04 |
| For support logging, the domain-level logger is far enough | 9.1.3 | 224–225 | M3, E11 |
| Mocks are for integration tests only | 9.2.1 | 225 | M2, U1 |
| The number of mocks per test is irrelevant | 9.2.2 | 225–226 | M2 |
| Verify the number of calls and the absence of unexpected calls | 9.2.3 | 226 | M5, C-B6 |
| Mock only types you own; adapters over third-party libraries; not needed for in-process or managed dependencies | 9.2.4 | 227 | M6, T2 |

## Chapter 10 — Testing the database

| Principle | § | Page | Used in |
|---|---|---|---|
| Schema in source control; reference data is part of the schema; a database per developer | 10.1.1–10.1.3 | 230–232 | I4 |
| Migration-based delivery over state-based | 10.1.4 | 232–234 | I4 |
| Atomic updates; unit of work | 10.2.1 | 235–241 | I4 |
| A separate transaction or unit of work for each of Arrange, Act and Assert | 10.2.2 | 242–243 | I4, C-E5, E03 |
| Run database tests sequentially; avoid a container per test | 10.3.1 | 243–244 | I4 |
| Clean up data at the start of each test, with a hand-written script in a base class | 10.3.2 | 244–245 | I4, E03 |
| Avoid in-memory databases; same DBMS vendor as production | 10.3.3 | 246 | I4, T2 |
| Shorten tests with factory methods (Object Mother), an Act decorator and assertion helpers | 10.4 | 246–252 | I5, U4 |
| Test reads only when complex or important | 10.5.1 | 252–253 | I6 |
| Do not test repositories (or the event dispatcher) directly | 10.5.2 | 253–254 | I6 |

## Chapter 11 — Unit testing anti-patterns

| Principle | § | Page | Used in |
|---|---|---|---|
| Do not test private methods; test through observable behavior | 11.1.1 | 260 | T6, AP1, E05 |
| Insufficient coverage of a private method means dead code or a missing abstraction | 11.1.2 | 260–261 | T6, E05 |
| Rare private members are part of a real contract (ORM constructor) | 11.1.3 | 261–263 | T6 |
| Do not expose private state for tests; tests get no special privileges | 11.2 | 263–264 | T6, AP1 |
| Do not leak domain knowledge into tests; hard-code expected results | 11.3 | 264–266 | T5, E06 |
| Code pollution: no test-only switches or code paths in production code; an interface that exists only to enable a test fake is the accepted, milder form | 11.4 | 266–268 | AP8, T6 |
| Mocking a concrete class signals a Single Responsibility violation | 11.5 | 268–271 | M6, T6 |
| Time as an ambient context is an anti-pattern; inject it, preferably as a value | 11.6 | 271–273 | U10, T6, E07 |
