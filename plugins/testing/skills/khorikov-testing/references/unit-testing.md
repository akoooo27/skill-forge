# Unit testing

How to write and judge unit tests. Citations: chapter §section, book page. **Beyond the book:** marks this skill's extrapolations. Terms are defined in `foundations.md` §8; stack syntax is in `stacks/`.

## Contents

1. [What qualifies as a unit test](#1-what-qualifies-as-a-unit-test)
2. [Anatomy: Arrange, Act, Assert](#2-anatomy-arrange-act-assert)
3. [Naming](#3-naming)
4. [Reusing arrangement](#4-reusing-arrangement)
5. [Parameterized tests](#5-parameterized-tests)
6. [Styles: output, state, communication](#6-styles-output-state-communication)
7. [Which code gets unit tests](#7-which-code-gets-unit-tests)
8. [Invariants, edge cases and failure scenarios](#8-invariants-edge-cases-and-failure-scenarios)
9. [Domain events and preconditions](#9-domain-events-and-preconditions)
10. [Time and other non-determinism](#10-time-and-other-non-determinism)

## 1. What qualifies as a unit test

- One unit of behavior, fast, isolated from other tests (ch2 §2.4, p. 37).
- Use real instances of in-process collaborators. A unit test may exercise several classes; that is fine as long as none of them is shared between tests (ch2 §2.1.2, pp. 27–30).
- No mocks in tests of the domain model. Mocks are for unmanaged dependencies, and only controllers talk to those (ch9 §9.2.1, p. 225). If a test of domain logic needs a test double to run, the code under test is a controller or overcomplicated: go to decision tree 1. (A controller test whose out-of-process dependencies are all unmanaged and replaced is fast and isolated, so it meets the definition of a unit test — ch8 §8.1.1, p. 187; the rules for its doubles are those of `mocking.md`.)
- If a test touches the database, file system, network or a mutable static, it is an integration test; move it or change it (ch2 §2.4, pp. 37–38).

## 2. Anatomy: Arrange, Act, Assert

- Write every test as Arrange → Act → Assert, in that order, once each (ch3 §3.1.1, pp. 42–43).
- **One Act.** If a test acts, asserts, then acts again, it verifies several units of behavior: split it into one test per act (ch3 §3.1.2, pp. 43–44). If the test is a unit test, there is no exception. If it is an integration test, more than one act is justified only when the out-of-process dependency is hard to bring into the needed state (slow or rate-limited sandbox) — in practice end-to-end tests (ch8 §8.5.4, pp. 204–205).
- **No `if` or other branching in a test.** Branching means the test checks several things; split it. This applies to integration tests too (ch3 §3.1.3, pp. 44–45). **Beyond the book:** the same reasoning covers loops that assert conditionally and `try`/`catch` used to steer a test; the book names only `if` statements.
- **Act is normally one line.** If one business operation needs two or more calls on the system under test, the API lets clients leave it half-done — an encapsulation problem. The book's remedy is to fix the API (ch3 §3.1.4, pp. 45–47). **Beyond the book** (production code is not changed here): write the test as the API requires and report the problem; do not hide it in a helper. For utility and infrastructure code the guideline holds less strictly; still examine each multi-line Act for a breach of encapsulation (p. 47).
- **Assert every outcome of the one behavior**; several assertions are fine because a unit of behavior can have several outcomes (ch3 §3.1.5, p. 47). If the Assert section becomes long: the book reads a long Assert section as a possible missing abstraction: when the asserted class is inherently a value, give it equality members and compare whole values (ch3 §3.1.5, p. 47; ch6 §6.2.3, pp. 126–127); when it is not, doing so is code pollution (p. 127). **Beyond the book** (production code is not changed here): compare whole values where the type already has value equality, otherwise assert the fields or use the assertion library's structural comparison, and put "make X a value object" under *Testability recommendations that need authorization*.
- **Arrange may be the largest section.** If it is much larger than Act and Assert together, extract private factory methods (§4) (ch3 §3.1.4, p. 45).
- Unit tests need no teardown: they leave nothing behind (ch3 §3.1.6, p. 47).
- Name the object under test `sut`; separate the three sections with blank lines. Keep `// Arrange`, `// Act`, `// Assert` comments only in larger tests (typically integration tests) that need blank lines inside a section (ch3 §3.1.7–3.1.8, pp. 47–49).

## 3. Naming

- Name each test as a fact about behavior, phrased as you would say it to a domain expert who does not program (ch3 §3.4.1, p. 56).
- Do not put the name of the method under test in the test name: renaming the method must not force renaming the test. If the code is utility code with no business meaning, method names are acceptable (ch3 §3.4.2, p. 57).
- No rigid template such as `Method_Scenario_Result` (ch3 §3.4, pp. 54–56).
- State facts: "is", not "should be". Use ordinary grammar, articles included (ch3 §3.4.2, p. 58).
- Separate words with underscores for readability (ch3 §3.4.1, p. 56) — *if the project allows it* (the sub-rules below are **beyond the book**: the developer's rule that project cosmetics win):
  - The project already has tests → follow their separator and casing; keep the content rule (a fact, no method names). If their names are method-based, write yours as facts in their casing and flag the difference.
  - No tests yet and the build rejects underscores (for example .NET CA1707 as an error) → propose a suppression scoped to test projects and ask. If you cannot ask, write PascalCase sentences (`DeliveryWithAPastDateIsInvalid`) and report the proposal. See `stacks/dotnet.md`.
- A test class named `[Class]Tests` is only an entry point; its tests are not limited to that class (ch3 §3.4.1, p. 56).

| Instead of | Write | Because |
|---|---|---|
| `IsDeliveryValid_InvalidDate_ReturnsFalse` | `Delivery_with_a_past_date_is_invalid` | Says what is true in the domain; survives a rename of `IsDeliveryValid` (ch3 §3.4.2, pp. 56–58) |
| `Schedule_WhenAuditoriumBusy_ReturnsConflict` | `Two_showtimes_cannot_overlap_in_the_same_auditorium` | The rule, not the call |
| `Test1`, `Schedule_Works` | the specific fact | "Works" names no behavior |

## 4. Reusing arrangement

- Do not build the system under test or its data in the test class constructor, a setup method or instance fields. It couples tests to each other (changing shared setup changes every test) and hides what each test depends on (ch3 §3.3.1–3.3.2, pp. 51–52).
- Use **private factory methods** that take the attributes the test cares about as parameters, with defaults for the rest, so the test body states everything its fact depends on (ch3 §3.3.3, pp. 52–53; ch10 §10.4.1, pp. 247–248).
- Start with the factory methods in the test class. Move them to a shared helper class only when duplication across classes becomes a real cost (ch10 §10.4.1, p. 249).
- If a fixture is used by all or almost all tests — the book's example is a database connection — it may be created once in a constructor, best in a common base class (ch3 §3.3.3, p. 54). **Beyond the book:** this skill limits that to infrastructure (connection, container, application host) and keeps scenario data in factory methods.
- Prefer plain factory methods with optional arguments (Object Mother) to a fluent Test Data Builder where the language has optional arguments (ch10 §10.4.1, pp. 248–249). If the project already has builders, use them.
- **Beyond the book:** no magic values: a number or string in a test either is named by the factory parameter it is passed to or is explained by the test name.

## 5. Parameterized tests

A parameterized test trades readability for less code (ch3 §3.5, pp. 58–60):

- If the cases differ only in input values *and* it is obvious from each row what it stands for → one parameterized test.
- If rows mix accepted and rejected cases and you need an `expected` flag to tell them apart → split: one test (or parameterized test) for the accepted cases, another for the rejected ones.
- If the behavior is complicated enough that a row needs explaining → write separate, named tests.
- Each row is a fact with a hard-coded expected value; never compute the expectation from the inputs inside the test body (§8, ch11 §11.3).

## 6. Styles: output, state, communication

| Style | You assert | Use when | Resistance to refactoring | Maintainability |
|---|---|---|---|---|
| Output-based | the returned value | the code has no side effects | best — couples only to the method's signature | best — short |
| State-based | state readable through the public API after the operation | the operation changes state | good if only genuinely public state is read | medium — assertions take space |
| Communication-based | calls made to a mock or spy | the outcome is a side effect on an unmanaged dependency | only if at the system edge | worst — doubles and interaction assertions |

(ch6 §6.2, pp. 123–128.) Choose with decision tree 3. Chapter 6 ranks them output-based first, state-based second, and communication-based "only occasionally" (p. 119). Because mocks are for unmanaged dependencies and only controllers reach those (ch9 §9.2.1, p. 225), in tests of the domain model that occasional use is none.

- State-based tests go wrong when state is exposed only so the test can read it. Assert what production code reads (ch11 §11.2, pp. 263–264).
- Output-based testing needs code without hidden inputs or outputs: no side effects, no exceptions used as results, no reads of ambient state (ch6 §6.3.1, pp. 128–131). When domain logic returns a result object (for example a success-or-error value) instead of throwing, assert that value.
- A functional core with a mutable shell makes more behavior output-testable, at the cost of more code and sometimes more reads from storage. It pays only when the logic is complex or important and gathering the inputs up front (or splitting the decision into two steps) does not cost performance that matters. Recommend it in the report where that holds; never restructure on your own (ch6 §6.3–6.5, pp. 132–149).

## 7. Which code gets unit tests

Decision tree 1 decides. In short (ch7 §7.1.1, pp. 152–155):

| Code | Complexity / significance | Collaborators | Tests |
|---|---|---|---|
| Domain model, algorithms | high | few, in-process | unit tests, thorough |
| Trivial | low | few | none |
| Controllers | low | many, out-of-process | a few integration tests (`integration-testing.md`) |
| Overcomplicated | high | many | book: split it into the two rows above; this skill (beyond the book, tree 1 step 4): integration tests now, recommend the split |

- One to three in-process collaborators on a domain class are normal. Use them for real and never verify the calls between them (ch7 §7.5, p. 179).
- Do not test a private method directly. Test it through the public behavior that uses it (ch11 §11.1, pp. 260–261).

## 8. Invariants, edge cases and failure scenarios

Terms: the book calls an execution that ends in an error an *edge case* (ch8 §8.1.2, p. 187). The plan table's Kind column uses the developer's four kinds — happy path, edge (a boundary or unusual input, whether accepted or rejected), invariant, failure (an error path) — see `foundations.md` §8.

The book says where edge cases belong — "check as many of the business scenario's edge cases as possible with unit tests" (ch8 §8.1.2, p. 187) — and that preconditions with domain significance deserve tests (ch7 §7.3.3, p. 169); invariants are defined in ch5 §5.2.3, pp. 103–104. It does not give a procedure for finding them.

**Beyond the book:** derive the unit-test list for a rule like this. Each item raises protection against regressions without costing resistance to refactoring, because it is stated in domain terms.

1. **State the rule as a sentence** from the requirement, with its quantifiers ("at least", "at most", "before", "only once").
2. **For every boundary in the sentence, test both sides and the boundary itself**: the last value that is accepted, the first that is rejected. "At least 18 years old" → 18 and 17; "at most 5 items" → 5 and 6; "before the deadline" → one second before and the deadline instant itself.
3. **For every invariant** (a condition that must hold at all times): one test that the operation keeps it, and one per way a client could try to break it, asserting both the rejection and that nothing changed.
4. **For every failure scenario**: assert which failure it is (error code or exception type, a literal), and that state and events are untouched.
5. **For each successful outcome**: assert every component — returned value, changed state, events raised.
6. **Combine rules only where the requirement says they interact** (precedence, "whichever is larger"). Do not multiply independent rules into a matrix.
7. **Stop** when another test would not catch a fault that the existing ones miss; a mutation that survives tells you one is missing.

Take every expected value from the requirement, written as a literal (decision tree 5).

## 9. Domain events and preconditions

- If the domain model records what happened as domain events (immutable, named in the past tense, collected on the entity), assert the exact events raised — how many and with what data — in unit tests. That checks the decision "should the outside world be told?" without mocks (ch7 §7.4.2, pp. 175–178).
- If the same happy path also has an integration test, that test checks the event was turned into the real outgoing message, once (ch8 §8.6.2, p. 211).
- If the model uses `CanExecute`/`Execute` — a `CanX()` query whose success is a precondition of `X()` — unit test both `CanX()` and the precondition in `X()`. The controller's `if (!CanX()) return error;` needs no test of its own (ch7 §7.4.1, pp. 172–174).
- Test a precondition when it guards a business invariant; skip it when it guards a technicality (ch7 §7.3.3, p. 169).

## 10. Time and other non-determinism

- Pass time into domain logic as a plain value and use literal instants in tests. An ambient clock is a hidden input: the time during Act can differ from the time during Assert (ch11 §11.6, pp. 271–273; ch6 §6.3.1, p. 130).
- If a controller needs "now", it takes a time service through its constructor and hands the *value* to the domain model. Stub that service in integration tests (ch11 §11.6.2, pp. 272–273).
- **Beyond the book:** treat generated ids and randomness the same way — fixed literals in tests; never assert a value that came from an ambient generator. If an entity or event stamps itself from the system clock or a random id internally, assert its type and business data, not the stamped field, and report the hidden input.
- **Beyond the book:** never wait in a test (`Sleep`, `Delay`) to make time pass.
