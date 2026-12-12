# Mocking

When a test double is allowed, which kind, where it goes and what to assert on it. Citations: chapter §section, book page. **Beyond the book:** marks extrapolations. Terms: `foundations.md` §8. Library syntax: `stacks/dotnet.md` §7.

## Contents

1. [Mocks and stubs](#1-mocks-and-stubs)
2. [Where a mock is legitimate](#2-where-a-mock-is-legitimate)
3. [The system edge](#3-the-system-edge)
4. [Spies](#4-spies)
5. [What to assert on a mock](#5-what-to-assert-on-a-mock)
6. [Types you own](#6-types-you-own)
7. [Rules about stubs](#7-rules-about-stubs)
8. [Quick reference](#8-quick-reference)

## 1. Mocks and stubs

All test doubles fall into two kinds (ch5 §5.1.1, pp. 93–94):

| Kind | Includes | Stands in for | You may |
|---|---|---|---|
| **Mock** | mock (library-generated), spy (hand-written) | an **outgoing** interaction: a call the system makes to change something in a dependency — a command | emulate it *and examine it* |
| **Stub** | stub, dummy, fake | an **incoming** interaction: a call the system makes to obtain data — a query | emulate it only |

- A class from a mocking library is a tool; it can produce either kind. What makes a double a mock or a stub is whether the call it replaces is a command or a query (ch5 §5.1.2, pp. 94–95; §5.1.5, pp. 97–98).
- One double may stub one method and be examined on another; then it is called a mock (ch5 §5.1.4, p. 97).

## 2. Where a mock is legitimate

- Use a mock only for an **unmanaged dependency**: an interaction that crosses the application boundary *and* whose side effect is visible outside (ch5 §5.3.2–5.4.2, pp. 110–116; ch9 intro, p. 216). The book puts this single rule at about two-thirds of mocking done right.
- If the call stays between classes of the application, do not mock or verify it. It is an implementation detail; only the first call from the client into the class relates to the client's goal (ch5 §5.3.3, pp. 113–114; ch7 §7.5, pp. 179–180).
- If the dependency is managed (the application's own database), do not replace it with any test double, whether through a repository interface, an ORM context or an in-memory provider (ch5 §5.4.1, pp. 115–116; ch8 §8.2.3, pp. 192–193; in-memory and look-alike engines: ch10 §10.3.3, p. 246).
- Mocks belong in tests of controllers, which are normally integration tests: only controllers talk to unmanaged dependencies (ch9 §9.2.1, p. 225). When every out-of-process dependency of a controller is unmanaged and replaced, that test happens to meet the definition of a unit test (ch8 §8.1.1, p. 187); the rules here do not change.
- The number of mocks in a test is whatever number of unmanaged dependencies the operation touches. "One mock per test" is not a rule (ch9 §9.2.2, pp. 225–226).

## 3. The system edge

- A call to an unmanaged dependency passes through several of your types before it leaves. **Replace the last one** — the thin adapter over the SDK or protocol — and keep everything before it real (ch9 §9.1.1, pp. 219–222).

  ```
  controller → domain-level wrapper (composes the message) → adapter you own (edge) → vendor SDK / wire
                  keep real                                     replace with spy/mock
  ```

- Why the edge: more of your code runs in the test (protection against regressions), and the assertion is on what other systems actually receive rather than on a call to one of your classes, so internal refactorings cannot break it (resistance to refactoring) (ch9 §9.1.1, pp. 220–222).
- If a domain-level wrapper has its own interface, do not replace it at that interface. Once nothing mocks that interface it is an interface with a single implementation — a design observation for a review, not a change (ch9 §9.1.1, p. 222).
- If the unmanaged dependency is a support log where the exact text is not a contract, the domain-level logger is far enough (ch9 §9.1.3, pp. 224–225).
- Do not replace plumbing further in, such as an event dispatcher (ch9 §9.1.1, p. 220).

## 4. Spies

- At the edge, prefer a **hand-written spy** to a library mock: a small class in the test project that implements the adapter interface, records what it is given, and offers assertion methods that read like the requirement (ch9 §9.1.2, pp. 222–224).
- Give the spy its **own literals** for the expected message format. Do not build expectations with production constants, formatters or helper methods: the test is an auditor and must not take the auditee's word (ch9 §9.1.2, p. 224; summary p. 228).
- Shape (any language): `record(call)`; `should_have_sent(count)`; `with_message(expected fields…)`, each returning the spy so assertions chain.
- The book recommends spies for classes at the system edge (ch9 §9.1.2, p. 222) and itself keeps a library mock for the domain-level logger, which is not at the edge (ch9 §9.1.3, p. 224). **Beyond the book:** a library mock is acceptable wherever a spy would add nothing — for example a logger-like interface whose calls are verified once with plain arguments.

## 5. What to assert on a mock

Verify both directions of the contract (ch9 §9.2.3, p. 226):

1. **The expected call happened, with exact content** — every field the other system or person relies on, as literals.
2. **It happened exactly the expected number of times.**
3. **Nothing else was sent** — no other calls on that double.

- **Beyond the book** (from ch9 §9.1.1, p. 222: what matters is the actual content sent to external systems): no argument wildcards for content that is part of the contract. A wildcard is acceptable only for a value that cannot be known in advance and is not part of what the receiver relies on.
- In scenarios where nothing must be sent (a rejected request), assert a count of zero.

## 6. Types you own

- Replace only types the project owns — with a mock or with a stub. If the code talks to an unmanaged dependency through a third-party type, the right design is an adapter of your own on top of it, and that adapter is what gets replaced (ch9 §9.2.4, p. 227).
- If no adapter exists, do not mock the third-party type. The book's answer is to write the adapter and mock that (ch9 §9.2.4, p. 227). Under this skill's rules you do not add it (**beyond the book**): report it (decision tree 2, step 4c).
- This rule is about unmanaged dependencies only. In-process libraries (date and time, collections, serializers) and the ORM over a private database are used as they are; they need no wrapper and no double (ch9 §9.2.4, p. 227).
- If you find yourself wanting to mock a **concrete class** to keep part of its behavior (partial mock, virtual method overridden in the test), the class mixes logic with communication. Do not do it; test through the entry point and recommend the split (ch11 §11.5, pp. 268–271).

## 7. Rules about stubs

- **Never assert an interaction with a stub** — not that it was called, not how often, not with what. The call is a step toward the result, not the result (ch5 §5.1.3, pp. 96–97).
- Stubs are for queries to unmanaged dependencies (an external rate or catalog service) and for non-deterministic in-process inputs (a clock service returning a fixed instant).
- Do not stub in-process collaborators that are deterministic: use the real object. Do not stub the managed database: use the real one.
- Chains of doubles returning doubles make tests larger and less maintainable (ch6 §6.2.3, p. 127). **Beyond the book:** treat a chain as a hint of a design problem and avoid it.

## 8. Quick reference

| Dependency | Double? | Assert |
|---|---|---|
| Value object, number, date | none | — |
| Domain class, in-process service | none — real instance | outcome only |
| Clock (ch11 §11.6); id or random service (beyond the book) — in-process, non-deterministic | fixed stub or literal value | nothing on the stub |
| Application's own database | none — real instance | final state, re-read |
| External API you only read from | stub at the adapter you own | outcome only |
| Email, bus, payment, third-party write API | spy/mock at the adapter you own (edge) | exact content, exact count, nothing else |
| Support log with a dedicated logger type | mock at that type | exact arguments, exact count |
| Diagnostic log | whatever keeps the code running (null logger) | nothing |
| Third-party type with no adapter, including a generic logger used for required log entries | none — report (book: write an adapter or a dedicated logger; this skill: recommend it) | — |
