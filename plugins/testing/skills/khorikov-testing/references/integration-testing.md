# Integration testing

How to write and judge integration tests. Citations: chapter §section, book page. **Beyond the book:** marks this skill's extrapolations. Terms: `foundations.md` §8. Stack syntax: `stacks/`.

## Contents

1. [What integration tests are for](#1-what-integration-tests-are-for)
2. [How many, and which scenarios](#2-how-many-and-which-scenarios)
3. [Managed vs unmanaged dependencies](#3-managed-vs-unmanaged-dependencies)
4. [Testing the database](#4-testing-the-database)
5. [Keeping integration tests short](#5-keeping-integration-tests-short)
6. [Reads and repositories](#6-reads-and-repositories)
7. [Logging](#7-logging)
8. [Interfaces and layers](#8-interfaces-and-layers)
9. [End-to-end tests and the in-process host](#9-end-to-end-tests-and-the-in-process-host)

## 1. What integration tests are for

- An integration test is any test that is not a unit test; in practice it checks how the system works together with its out-of-process dependencies. It covers controllers — the code that connects the domain model to the outside (ch8 §8.1.1, p. 186).
- It runs more code, including libraries and the database engine, so it protects better against regressions; it is further from the code's internals, so it resists refactoring better. It is slower and costs more to maintain. Its scores for protection against regressions **and** resistance to refactoring must both be higher than a unit test's, to offset the worse maintainability and feedback speed (ch8 §8.1.2, p. 187; summary p. 213).

## 2. How many, and which scenarios

- **Put edge cases in unit tests. Give each business scenario one integration test for its happy path, plus integration tests for the edge cases unit tests cannot reach** (ch8 §8.1.2, p. 187).
- Choose the **longest happy path**: the one that passes through every out-of-process dependency. If no single path does, add more happy-path tests until each dependency is exercised (ch8 §8.1.3, p. 188; §8.3.1, p. 194).
- If an edge case's mishandling would fail fast — the operation throws on first use and corrupts nothing — do not integration-test it. Example: the domain method `X()` has `CanX()` as a precondition; a controller that forgot to call `CanX()` first would crash on that precondition the first time it ran. Unit test the precondition (ch8 §8.1.3, pp. 188–189).
- Edge cases that do belong here: decisions only the controller can make because they need stored data or an external answer. The book's examples are uniqueness of a value and reacting to a failed out-of-process call (ch7 §7.5, pp. 178–179); overlap with stored data and "not found" are this skill's analogues (**beyond the book**).
- If the application has little business logic (CRUD), expect integration tests to be as numerous as unit tests or more; they keep their value however simple the code (ch8 §8.1.2, pp. 187–188).
- One act per test. More than one is justified only when an out-of-process dependency is hard to bring into the required state (slow or rate-limited sandbox) (ch8 §8.5.4, pp. 204–205).
- When a rule is already unit tested in the domain model, do not repeat each of its variations through the entry point. If the transport mapping itself is specified (status codes, error titles), one test per distinct mapping is enough. **Beyond the book.**
- **Beyond the book:** if a stated invariant is enforced by load → check → save with nothing serializing the steps, two concurrent requests can break it. Report it and follow `beyond-the-book.md` §3 before writing any parallel test.

## 3. Managed vs unmanaged dependencies

Decision tree 2 has the full procedure. The rule (ch8 §8.2.1, pp. 190–191):

| | Managed | Unmanaged |
|---|---|---|
| Predicate | only your application can reach it; nobody else sees the interaction | another system or a person observes the interaction or its effect |
| Typical | the application's own database | SMTP relay, message bus, third-party API, support log |
| In tests | **real instance**; assert the final state | **mock or spy at the system edge**; assert the exact interaction and its count |
| Why | how you talk to it is an implementation detail you must be free to refactor | the communication pattern is a contract others rely on |

- If other applications read or write some tables of your database, those tables are unmanaged: fix the pattern of writes to them with a mock, and treat the remaining tables as managed (ch8 §8.2.2, pp. 191–192).
- If the managed dependency cannot be used in tests at all, do not replace it — not with a mock, not with a look-alike engine. A mocked database makes the test brittle and leaves it checking little more than which repository methods are called. Write no integration tests; rely on unit tests of the domain model; report it (ch8 §8.2.3, pp. 192–193; look-alike engines: ch10 §10.3.3, p. 246).

## 4. Testing the database

**Prerequisites** (ch10 §10.1, pp. 230–234). Check them in the project; where they are missing, report rather than fix.

- Schema lives in source control and is delivered by migrations. **Beyond the book** (derived from ch10 §10.1.4, p. 234 — every schema change goes through migrations): if the project has migrations, create the test database by applying them rather than from the ORM model, so the test also proves they work.
- Reference data (rows the application needs but never modifies) is part of the schema and arrives through migrations.
- Each developer or run has its own database instance.

**Same engine as production.** Do not use an in-memory or embedded substitute (EF Core InMemory, SQLite standing in for SQL Server or PostgreSQL). Behavior differs, so tests give false positives and false negatives. The version or edition may differ; the vendor must not (ch10 §10.3.3, p. 246).

**A unit of work per section.** Use separate database contexts, sessions or transactions for Arrange, Act and Assert — at least three. Production gives each operation its own; a shared one can serve cached objects, so the assertion would not be reading the database (ch10 §10.2.2, pp. 242–243). Assert by re-reading, never through the entity instance you arranged with, and read with the same code the application uses to read (its repositories and mapping), so the test exercises reads as well as writes (ch8 §8.3.4, p. 197).

**Isolation between tests** (ch10 §10.3, pp. 243–245):

- Run database tests sequentially (one non-parallel group). Avoid a container per test: the book does not recommend it "unless you absolutely need to minimize your integration tests' execution time" (ch10 §10.3.1, p. 244). One instance per run, in a container if you like, is the practical choice.
- **Clean up at the start of each test**, in a shared base class or fixture hook, with a hand-written delete script in foreign-key order that leaves reference data alone. This is fast, cannot be skipped by a crash, and matches production behavior.
- Do not rely on cleanup at the end (a crash skips it), on wrapping each test in a rolled-back transaction (that is not how production runs), or on restoring a backup per test (slow).
- A test brings the data it needs; it never depends on rows left by another test.

**In production code** a business operation that changes data should be atomic — one transaction or unit of work, committed at the end of the operation; read-only operations may open several transactions (ch10 §10.2.1, pp. 235–241). If a mutating operation is not atomic, report it; do not change it.

## 5. Keeping integration tests short

Extract the technical parts, keep the scenario visible (ch10 §10.4, pp. 246–252):

- **Arrange:** private factory methods with default arguments that insert what the test needs through their own unit of work (`GivenShowtime(startsAt: …)`). Keep them in the test class; move them to a helper class only when code duplication becomes a significant issue (ch10 §10.4.1, p. 249). The shared base class is only for what every test needs, such as cleanup.
- **Act:** if constructing the controller takes ceremony, hide it in one helper that creates the unit of work, builds the controller and invokes the action passed in.
- **Assert:** query helpers that read through a fresh unit of work; optionally small fluent assertion helpers. For unmanaged dependencies, the spy carries the assertions (`mocking.md` §4).
- More database round trips per test are an acceptable price for readability.

## 6. Reads and repositories

- If the operation writes, test it thoroughly; mistakes there corrupt data. If it only reads, test it only when it is complex or important, and then with an integration test on the real database (ch10 §10.5.1, pp. 252–253).
- Do not test repositories on their own. They have little logic and their protection overlaps with the use-case integration tests; separate tests cost as much as integration tests and add little. If a repository contains real mapping logic that can be separated from the database, that logic is an algorithm and gets unit tests — recommend extracting it (ch10 §10.5.2, pp. 253–254).
- Do not test an event dispatcher or similar plumbing on its own either (ch10 §10.5.2, p. 254).

## 7. Logging

Ask who reads the log entry (ch8 §8.6, pp. 205–213):

- **Support logging** — entries that support staff, administrators, customers or anyone other than the developers are meant to see, usually because the business asked for them. It is observable behavior on an unmanaged dependency: test it. If the code has a dedicated logger type that names each required entry (a method per business-required entry), verify calls to that type, with exact arguments and count, in the integration test. If the domain model raises an event for it, also assert the event in a unit test.
- **Diagnostic logging** — entries for developers. It is an implementation detail: never assert it, at any level.
- **Beyond the book:** if you cannot tell which kind an entry is, look for a requirement that mentions it. No requirement → treat it as diagnostic and note the assumption.
- **Beyond the book:** if required log entries are written through the generic logger with no dedicated type, the book's answer is to introduce a dedicated domain logger (ch8 §8.6.2, p. 207). You do not introduce it, and you do not assert on the generic logger either — it is a third-party type (decision tree 2 step 4c). Report that the required entry cannot be verified as the code stands and recommend the dedicated logger type.

## 8. Interfaces and layers

Observations to report, not changes to make:

- If an interface has one implementation, it is not an abstraction. Its only legitimate use is to allow replacing an **unmanaged** dependency with a test double. On a managed dependency or a domain class it signals doubles standing in for implementation details (ch8 §8.4, pp. 197–200).
- If each layer is tested in isolation with the layer below mocked, the result is many low-value tests. Prefer few layers: domain, application services, infrastructure (ch8 §8.5.2, pp. 200–202).
- Circular dependencies (callbacks between classes) force mocks and interfaces; the fix is to return a value instead (ch8 §8.5.3, pp. 202–204).

## 9. End-to-end tests and the in-process host

- Integration tests host the application in the test process, with real managed dependencies and unmanaged ones replaced. End-to-end tests run against a deployed instance with nothing replaced (ch8 §8.3.3, pp. 195–196).
- With managed dependencies real, integration tests protect almost as well as end-to-end tests. Whether to have end-to-end tests is a judgment call; one or two on the longest happy path can serve as a post-deployment sanity check (ch8 §8.3.3, pp. 195–196). This skill's rule (beyond the book): do not add them unasked.
- **Beyond the book:** the book's examples call the controller class directly. If the application's real entry point is HTTP, drive the happy-path integration test through an in-process HTTP host (for ASP.NET Core, `WebApplicationFactory`): routing, binding, serialization and error mapping then count toward protection against regressions (code you did not write counts — ch4 §4.1.1, p. 69) while the test stays in-process. Calling the handler class directly is acceptable when the HTTP layer is a thin, convention-only wrapper and speed matters more.
