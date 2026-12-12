# Foundations

Citations are to Khorikov, *Unit Testing: Principles, Practices, and Patterns* (Manning, 2020), as chapter §section, book page. Text marked **Beyond the book:** is this skill's extrapolation from the four pillars, not Khorikov's statement.

## Contents

1. [Goal of testing](#1-goal-of-testing)
2. [The four pillars and the value of a test](#2-the-four-pillars-and-the-value-of-a-test)
3. [Observable behavior vs implementation detail](#3-observable-behavior-vs-implementation-detail)
4. [Unit, integration, end-to-end](#4-unit-integration-end-to-end)
5. [Classical vs London school](#5-classical-vs-london-school)
6. [Coverage](#6-coverage)
7. [Black-box and white-box](#7-black-box-and-white-box)
8. [Glossary](#8-glossary)

## 1. Goal of testing

- Write tests so the project can keep growing at a steady pace: they are the safety net that lets you add features and refactor without regressions. Better design is a side effect, not the goal (ch1 §1.2, pp. 5–7).
- Count each test's cost: refactoring it with the code, running it, chasing its false alarms, reading it. Keep a test only when its value clearly exceeds that cost; a test can have zero or negative net value (ch1 §1.2.1, p. 8; §1.4.3, p. 17).
- Treat test code as code: a liability with bugs and upkeep. More tests is not better (ch1 p. 8; ch4 §4.4, p. 80).
- Spend most effort where the business logic is — the domain model — and verify the rest briefly or indirectly; other parts that hold complex, important algorithms (the book's example is infrastructure code) may still need thorough unit tests (ch1 §1.4.2, p. 16).
- Judge quality test by test, by reasoning; no metric does it for you (ch1 §1.4, pp. 15–16).
- If a test executes code but does not assert *every* component of the outcome (return value and each side effect), that code is exercised, not tested (ch1 §1.3.3, pp. 12–13).

## 2. The four pillars and the value of a test

Score every automated test — unit, integration or end-to-end — on these (ch4 §4.1, p. 68):

| Pillar | What raises it | Cite |
|---|---|---|
| **Protection against regressions** | More code executed, more complex code, more domain-significant code — *with assertions on the outcome*. Libraries, frameworks and external systems the code relies on count too. Trivial code adds almost nothing. | ch4 §4.1.1, pp. 68–69 |
| **Resistance to refactoring** | No false positives: the test stays green through any change that preserves observable behavior. Achieved only by asserting the end result, not the steps. | ch4 §4.1.2–4.1.4, pp. 69–76 |
| **Fast feedback** | Short execution time, so tests run constantly and bugs surface at once. | ch4 §4.3, p. 79 |
| **Maintainability** | Small, readable test; few out-of-process dependencies to keep running. | ch4 §4.3, p. 80 |

- **Value = product of the four scores.** Zero on any pillar makes the test worthless; a test must score something on all four (ch4 §4.4, p. 80).
- The first three cannot all be maximal. The extremes: end-to-end tests (protection + resistance, slow); trivial tests (fast + resistant, protect nothing); brittle tests (fast + protective, break on refactoring) (ch4 §4.4.2–4.4.4, pp. 81–84).
- **Resistance to refactoring is non-negotiable** because it is close to binary — a test has it or not. Maximize it and maintainability; the only real slider is protection against regressions ↔ fast feedback, which is the choice between test levels (ch4 §4.4.5, pp. 85–86).
- **False positive** = test fails, behavior is fine (noise; kills trust and the will to refactor). **False negative** = behavior is broken, test passes (missed bug). Protection against regressions fights false negatives; resistance to refactoring fights false positives. False positives matter more the longer the project lives (ch4 §4.2, pp. 76–79).
- A false positive that shows up as a compile error (a parameter added to a method) is cheap. The damaging ones compile and look like real failures (ch4 §4.1.4, p. 76).
- Set a high bar: "a small number of highly valuable tests will do a much better job … than a large number of mediocre tests" (ch4 §4.4, p. 80). It is better to write no test than a bad one (ch7 §7.1.1, p. 155; ch8 §8.1.3, p. 189).

**How to use the pillars on a single test.** (**Beyond the book** — operationalizes ch4 §4.4, p. 80, and §4.5.2, p. 90.) Ask four questions: Which non-trivial rule would break without this test noticing? Which behavior-preserving refactoring would turn it red? How long does it take, and is that proportionate? How much does a reader have to hold in their head? If the first answer is "none" or the second is "any of these", delete or rewrite it.

## 3. Observable behavior vs implementation detail

- Code is **observable behavior** only if it exposes an *operation* (a calculation or a side effect) or a *state* that directly helps its **client** reach one of the client's goals. Everything else is an implementation detail (ch5 §5.2.1, pp. 99–100).
- "Client" depends on the layer: for a domain class it is the application service that calls it; for the application service it is the external caller. Test each layer from the point of view of the layer outside it and ignore how it talks to the layers beneath (ch5 §5.3.1, pp. 108–109; ch7 §7.5, pp. 179–180).
- Public is not the same as observable. In a well-designed API the two coincide; when a public member serves no client goal, it is a leaked implementation detail. If it is public but no client goal needs it, do not test it directly (ch5 §5.2.1–5.2.4, pp. 99–105).
- Rule of thumb for a leak: the client must call more than one operation on a class to achieve a single goal (ch5 §5.2.2, p. 103).
- **Intra-system communication** (classes of your application calling each other) is an implementation detail. **Inter-system communication** (your application talking to another system) is observable behavior — a contract others depend on (ch5 §5.3.2, pp. 110–111).
- Exception to the previous line: a dependency that only your application can reach (its own database) is effectively part of the application; talking to it is an implementation detail and is not verified with mocks (ch5 §5.4.1, pp. 115–116). Assert its final state instead (ch8 §8.2.1, p. 191).
- If you cannot trace a test back to a business requirement, treat that as a sign it is coupled to implementation details: restructure or delete it. Exception: utility code with high algorithmic complexity (ch4 §4.5.2, p. 90; ch5 §5.3.1, p. 108).

## 4. Unit, integration, end-to-end

- A **unit test** verifies a single unit of behavior, quickly, in isolation *from other tests*. A test that misses any of the three is an **integration test** (ch2 §2.4, p. 37; ch8 §8.1.1, p. 186).
- The unit is a **unit of behavior**: something meaningful to the problem domain. It may be implemented by one method, one class or several classes; that number is irrelevant (ch2 §2.3.1, p. 34).
- In practice: unit tests cover the domain model and algorithms; integration tests cover controllers — the code that glues the domain model to out-of-process dependencies (ch8 §8.1.1, p. 186).
- Integration tests buy more protection against regressions and more resistance to refactoring at the price of speed and maintainability, so they must clear a higher bar (ch8 §8.1.2, p. 187; summary p. 213).
- **End-to-end tests** are integration tests that include all or almost all out-of-process dependencies and exercise a deployed system. Use them for the most critical paths only, and only when unit and integration tests cannot give the same protection (ch2 §2.4.1, pp. 38–39; ch4 §4.5.1, pp. 88–89; ch8 §8.3.3, pp. 195–196).
- Typical shape is a pyramid (many unit, fewer integration, very few end-to-end). If the application is mostly CRUD with little business logic, expect as many integration tests as unit tests (or more; in the most trivial cases no unit tests at all) and no end-to-end tests. If it is an API over a single database, end-to-end tests are close to integration tests and more of them is acceptable (ch4 §4.5.1, pp. 87–89; ch8 §8.1.2, pp. 187–188).

## 5. Classical vs London school

| | Isolation of | A unit is | Test doubles for | Cite |
|---|---|---|---|---|
| London | units (classes) from collaborators | a class | everything except immutable dependencies | ch2 §2.2, p. 30 |
| Classical | unit tests from each other | a class or a set of classes | shared dependencies only | ch2 §2.2, p. 30 |

- This skill follows the classical school, as the book does, because London-style tests tend to couple to implementation details more often (ch2 §2.3.4, p. 37).
- The London school's selling points and the book's answers: finer granularity (the wrong goal — test behavior, not classes); easier testing of a large class graph (the large graph is the design problem; mocks hide it); precise failure location (minor — you know what you just changed, and cascading failures tell you the code matters) (ch2 §2.3, pp. 34–36).
- Khorikov also narrows the classical rule: do not replace every shared dependency, only **unmanaged** ones (ch5 §5.4, pp. 114–116). See `mocking.md` and `integration-testing.md`.

## 6. Coverage

- Coverage is a good **negative** indicator and a bad **positive** one. Low coverage (the book's example threshold: below 60%) reliably means under-testing; high coverage means nothing (ch1 §1.3, pp. 9, 15).
- Why it cannot measure quality: line coverage changes when you merely reformat code; branch coverage is better but still cannot tell whether outcomes are asserted, nor see branches inside libraries (ch1 §1.3.1–1.3.3, pp. 9–15).
- If someone asks for a coverage number, do not treat the number as the task. A target creates a perverse incentive; it is good to *have* high coverage in the core of the system and bad to *require* it (ch1 §1.3.4, p. 15). 100% coverage is not a goal (ch7 §7.1.1, p. 154).
- **Beyond the book:** when a request names a coverage target, do this: measure; list what is uncovered and classify each item with decision tree 1; add tests only for items that deserve them; report the resulting number, what remains uncovered and why. Do not add tests for trivial code to close the gap.

## 7. Black-box and white-box

- Write tests black-box by default: from requirements, checking what the system is supposed to do (exception: utility code with high algorithmic complexity, p. 90). Analyze the suite white-box: use coverage to find branches no test reaches, then go back and test those branches as if you had never seen the code (ch4 §4.5.2, pp. 89–90).
- Consequence for expected values: they come from the requirement, not from reading or running the implementation (ch11 §11.3, pp. 264–266). The book's one exception: when refactoring a legacy application, the legacy code may produce the expected values (p. 266); this skill handles that case as a labeled characterization test. See decision tree 5.

## 8. Glossary

Use these terms with exactly these meanings in every file of this skill.

| Term | Meaning | Cite |
|---|---|---|
| **Unit of behavior** | Something the system does that is meaningful to the problem domain, ideally recognizable to a business person. What a unit test verifies. | ch2 §2.3.1, p. 34 |
| **Observable behavior** | An operation or state that directly helps the client of the code achieve a goal; for the application as a whole, also every side effect other systems or people can see. | ch5 §5.2.1, pp. 99–100; ch7 §7.5, p. 179 |
| **Implementation detail** | Any code that is not observable behavior, whether public or private. | ch5 §5.2.1, p. 99 |
| **Domain model** | The code that holds business logic: domain classes and algorithms. High complexity or domain significance, few collaborators. | ch1 §1.4.2, p. 16; ch7 §7.1.1, p. 153 |
| **Controller** | Code that orchestrates: application services, handlers, endpoints. Little logic of its own, several collaborators, talks to out-of-process dependencies. | ch7 §7.1.1, p. 153; ch5 §5.3.1, p. 106 |
| **Humble object** | The thin wrapper left after logic has been extracted from code that touches a hard-to-test dependency; so simple it needs no unit test. A controller should be one. | ch7 §7.1.2, pp. 155–157 |
| **Collaborator** | A dependency that is mutable or a proxy to data not yet in memory (out-of-process). Values are not collaborators. | ch2 §2.2.1, p. 32; ch6 §6.5.2, p. 148 |
| **Shared dependency** | A dependency through which tests can affect each other (database, file system, mutable static). | ch2 §2.1.2, p. 28 |
| **Out-of-process dependency** | A dependency that runs outside the application's process. | ch2 §2.1.2, p. 28 |
| **Managed dependency** | An out-of-process dependency only your application can access; its interactions are invisible to the outside world. Typical: the application's own database. | ch8 §8.2.1, p. 190 |
| **Unmanaged dependency** | An out-of-process dependency whose interactions other systems or people can observe. Typical: SMTP server, message bus, third-party API, database tables other applications read. | ch8 §8.2.1–8.2.2, pp. 190–192 |
| **System edge** | The last type the project owns on the way from the controller to an unmanaged dependency — the adapter beyond which only third-party code or the wire remains. | ch9 §9.1.1, pp. 219–222 |
| **Test double** | Any stand-in for a real dependency in a test. Two kinds: mocks and stubs. | ch5 §5.1.1, p. 93 |
| **Mock** | A test double that emulates *and examines* an outgoing interaction — a call the system makes to change something in a dependency. | ch5 §5.1.1, p. 94 |
| **Spy** | A mock written by hand instead of generated by a library. | ch5 §5.1.1, p. 94; ch9 §9.1.2, p. 222 |
| **Stub** | A test double that only emulates an incoming interaction — a call the system makes to get data. Never asserted on. Dummies and fakes are kinds of stub. | ch5 §5.1.1, p. 94; §5.1.3, p. 96 |
| **Happy path / edge case** | A successful execution of a business scenario / an execution that ends in an error. | ch8 §8.1.2, p. 187 |
| **Boundary** | **Beyond the book:** the value at which a rule's outcome changes ("at least 18" → 18). Tested on both sides. In the plan table's Kind column, "edge" covers boundaries and unusual inputs whether accepted or rejected, and "failure" covers error paths. | — |
| **Characterization test** | **Beyond the book:** a test that records what the code does today where no requirement says what it should do. Always labeled as such, never mixed with requirement tests. | — |
