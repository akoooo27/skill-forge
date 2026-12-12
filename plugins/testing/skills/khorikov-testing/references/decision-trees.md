# Decision trees

Answer each question with a fact you can check in the code or the requirements. Stop at the first outcome you reach. Citations: chapter §section, book page. **Beyond the book:** marks steps the book does not state.

## Contents

1. [Is this code worth testing, and at what level?](#tree-1--is-this-code-worth-testing-and-at-what-level)
2. [How should each dependency be treated?](#tree-2--how-should-each-dependency-be-treated)
3. [Which verification style?](#tree-3--which-verification-style)
4. [How should a failing test be triaged?](#tree-4--how-should-a-failing-test-be-triaged)
5. [Where does the expected value come from?](#tree-5--where-does-the-expected-value-come-from)
6. [How should hard-to-test code be handled?](#tree-6--how-should-hard-to-test-code-be-handled)

---

## Tree 1 — Is this code worth testing, and at what level?

Classify the code under each plan row with two measurements (ch7 §7.1.1, pp. 152–154; implicit decision points: sidebar in §7.2.5, p. 164):

- **Complexity or domain significance.** Count decision points (`if`, `switch`, loops with conditions, `&&`/`||`, conditional expressions, and the implicit ones in parsing, casting or indexing). Separately ask: does a business rule or invariant live here? Either one is enough for "high". A one-line price calculation is high because of significance, not complexity.
- **Collaborators.** Count dependencies that are mutable or out-of-process, including ones reached through statics. Values do not count.

1. Does the code have no decision points and no domain significance — auto-properties, DTOs, records, assigning constructors, pass-through mappers, DI registration, framework configuration?
   → **Trivial. Do not test it.** List it under *Deliberately not tested* (ch7 §7.1.1, p. 154; ch4 §4.4.3, p. 82).
2. Is it high on complexity or significance, and are all its collaborators in-process (at most a few domain objects, no out-of-process dependency)?
   → **Domain model / algorithm. Unit test it.** Cover every edge case here; use real collaborators; continue with tree 3 (ch7 §7.1.1, p. 154; ch8 §8.1.2, p. 187).
   - A precondition (guard clause) gets a test only if it has domain meaning — a domain expert would recognize the guarded condition as a rule. Skip technical guards such as null or array-length checks; the book calls this a guideline, not a hard rule (ch7 §7.3.3, p. 169).
   - If the code reads an ambient static (system clock, static cache, service locator), it is still unit-tested, within the limits of tree 6 steps 1 and 4.
3. Is it low on complexity and significance but works with out-of-process dependencies or many collaborators — an application service, handler, endpoint, repository, event dispatcher?
   → **Controller. Integration test it**, briefly:
   a. One test for the **longest happy path** — the path that touches every out-of-process dependency. If no single path touches them all, add happy paths until each dependency is exercised once (ch8 §8.1.3, p. 188; §8.3.1, p. 194).
   b. One test for each **edge case that unit tests cannot reach** — a decision that needs the database or another out-of-process dependency (the book's examples: uniqueness of a value, and reacting to a failure of an out-of-process dependency — ch7 §7.5, pp. 178–179; overlap with stored data and "not found" are this skill's analogues, **beyond the book**).
   c. Skip an edge case whose mishandling would **fail fast**: the operation would throw on first execution and corrupt nothing — for example a controller that forgets to call `CanX()` when `X()` has a precondition. Unit test the precondition instead (ch8 §8.1.3, pp. 188–189).
   d. Do not write separate tests for repositories or event dispatchers; they are covered by (a) and (b) (ch10 §10.5.2, pp. 253–254).
   e. For a read-only operation, test it only if it is complex or important, and then against the real database (ch10 §10.5.1, pp. 252–253).
4. Is it high on complexity or significance **and** does it work with out-of-process dependencies or many collaborators — business rules written inline in a handler, a fat service, an Active-Record-style entity that loads and saves itself?
   → **Overcomplicated.** The book's answer is to split it into a domain model and a humble controller before testing (ch7 §7.1.1–7.1.2, pp. 154–157). You may not refactor without authorization, so:
   a. Write the most valuable tests reachable now: integration tests through the public entry point, with real managed dependencies and spies on unmanaged ones (tree 2). Because the rules cannot be reached by unit tests, the edge cases that matter go here too; accept the slower feedback and say so. **Beyond the book.**
   b. Do not test it by replacing its managed dependencies or its in-process collaborators with test doubles; that gives up resistance to refactoring for little protection (ch7 §7.2.2, p. 160; ch8 §8.2.3, pp. 192–193). Its unmanaged dependencies are still replaced as tree 2 says; if those are its only out-of-process dependencies, the resulting test is fast and isolated — a unit test by definition (ch8 §8.1.1, p. 187).
   c. Under *Testability recommendations that need authorization*, name the refactoring (extract the decision into a domain class or pure function — Humble Object; `CanExecute`/`Execute` for guards; domain events for notifications), give the reason in pillar terms, and list which of today's integration tests would become unit tests (ch7 §7.2–7.4, pp. 158–178).

---

## Tree 2 — How should each dependency be treated?

Apply to each dependency of the code under test.

1. Is it a value — immutable, compared by content (a number, a date, a money amount, a value object, configuration read once)?
   → **Use it as is.** Construct it with literals (ch2 §2.2.1, p. 31; ch6 §6.5.2, p. 148).
2. Does it run inside the application's process (another domain class, an in-memory service, the system clock abstraction, a library that does no I/O)?
   → **Use the real one.** Never replace it with a test double and never verify calls to it: communication between classes inside the application is an implementation detail (ch5 §5.3.2, pp. 110–111; ch7 §7.5, p. 179).
   - If it is non-deterministic (clock, random source, id generator), supply a fixed value or a fixed stub in its place — that is a stub providing input, and you assert nothing on it (time: ch11 §11.6, pp. 271–273). **Beyond the book** for random sources and id generators; ch2 §2.1.2, p. 29 only classifies them as volatile dependencies. See tree 6.
   - If it exists behind an interface with a single implementation, that changes nothing. Report the interface as a design observation in Review mode; in Write mode mention it only if it affected a decision (ch8 §8.4.3, pp. 199–200).
3. It is out-of-process. Can anything other than your application observe it or its effects — another application reads it, an external service receives a call, a person receives a message, support staff read the log?
   - **No — only your application can reach it** (its own database, its own files, its private cache): it is **managed**.
     a. Can a real instance run in this environment (container runtime available, local instance, same vendor as production)?
        → **Use the real instance** and assert the final state by reading it back (ch8 §8.2.1, pp. 190–191; ch10 §10.3.3, p. 246). Where the project has migrations, create the schema by applying them (**beyond the book**, from ch10 §10.1.4, p. 234).
     b. It cannot run (no Docker, policy, cost):
        → **Do not substitute** an in-memory provider, another DBMS, a mocked repository or a mocked ORM context. Write no integration test for this path; write the unit tests; report the limitation and the integration tests you would add (ch8 §8.2.3, pp. 192–193; ch10 §10.3.3, p. 246).
   - **Yes — others can observe it** (SMTP, message bus, payment or other third-party API, files another program reads): it is **unmanaged**. Go to 4.
   - **Both** — a database where other applications read or write some tables: treat those tables as unmanaged (go to 4 for them) and the rest as managed (3a) (ch8 §8.2.2, pp. 191–192).
4. Unmanaged dependency. Find the **last type the project owns** between the controller and the wire — the system edge.
   a. There is one, and the code only **reads** from the dependency through it (a query to an external API):
      → Normally replace the owned adapter with a **stub** that returns fixed data (the book allows using a read-only dependency as it is when it is fast and its connection is stable — ch2 §2.2.1, p. 33). Assert the outcome only, never the call (ch5 §5.1.3, pp. 96–97).
   b. There is one, and the code **changes** something through it (sends, publishes, charges, writes):
      → **Replace that type** with a hand-written spy (preferred) or a mock. Keep every project class in front of it real, including the one that composes the message. Assert the exact content that leaves the system and the exact number of calls, and that nothing else was sent (ch9 §9.1.1–9.1.2, pp. 219–224; §9.2.3, p. 226).
      - If a domain-level wrapper with its own interface sits in front of the adapter, do not replace the wrapper; replacing it leaves message composition untested (ch9 §9.1.1, pp. 220–222).
      - If the dependency is a support log and only the existence and data of an entry matter, the domain-level logger interface is an acceptable place (ch9 §9.1.3, pp. 224–225).
      - **Beyond the book:** if the adapter both composes the wire payload and sends it, a local recording stand-in for the external endpoint, placed behind the real adapter (one step past the system edge), checks more; choose it when it stays fast and deterministic.
   c. There is none — the code calls a third-party type directly (`SmtpClient`, `HttpClient`, a vendor SDK class, a generic logging interface):
      → **Do not mock the third-party type** (ch9 §9.2.4, p. 227). The book's answer is to write your own adapter on top of the library and mock that. Under this skill's rules you do not add it (**beyond the book**): test what can be tested without that path, and recommend the adapter under *Testability recommendations that need authorization*.

---

## Tree 3 — Which verification style?

Apply this to each component of the behavior's outcome and choose the first style that component allows (ch6 §6.2.4, pp. 127–128). One test may therefore combine styles — a controller's happy path usually asserts state in the database and a message to an unmanaged dependency — and the plan's Style column may list more than one (ch6 §6.1, p. 120).

1. Is the whole result of the behavior its return value, with no state change and no call to a collaborator?
   → **Output-based.** Pass inputs, assert the returned value against a literal (ch6 §6.1.1, pp. 120–121).
2. Does the behavior change state that a client can read through the public API — the object itself, a collaborator, a raised domain event, rows in a managed database?
   → **State-based.** Assert that state through the same members production code uses. If the state you want is private, it is not observable: find what production reads instead (ch6 §6.1.2, pp. 121–122; ch11 §11.2, pp. 263–264).
   - If the assertions grow long: the book reads a long Assert section as a possible missing abstraction: when the asserted class is inherently a value, give it equality members and compare whole values (ch3 §3.1.5, p. 47; ch6 §6.2.3, pp. 126–127); when it is not, doing so is code pollution (p. 127). **Beyond the book** (production code is not changed here): compare whole values where the type already has value equality, otherwise assert the fields or use the assertion library's structural comparison, and put "make X a value object" under *Testability recommendations that need authorization*.
3. Is the result a side effect on an **unmanaged** dependency?
   → **Communication-based**, in the test of the controller that causes it, at the system edge (tree 2 step 4b).
4. Anything else — a call between classes of the application, a call to a stub, a call to a managed dependency?
   → **Do not verify the call.** Go back to 1 or 2 and assert the outcome it leads to (ch5 §5.1.3, p. 96; ch6 §6.2.2, pp. 124–125).

If many rows end at 2 or 3 where 1 would be possible after separating decisions from side effects, that is a recommendation for the report (functional core, mutable shell), not something to do. Recommend it only if the code is complex or important enough to repay it and gathering all inputs up front does not cost performance that matters (ch6 §6.5, pp. 146–149).

---

## Tree 4 — How should a failing test be triaged?

**Beyond the book:** this triage procedure is this skill's; the book supplies the definitions it uses (false positive, ch4 §4.1.2–4.1.3, pp. 69–74).

Gather evidence before changing anything. The only evidence that justifies changing an expected value or an assertion is a **requirement source** that says the test's expectation is wrong.

1. Does the failure reproduce on a second run with nothing changed?
   - **No** → *Environment or flakiness.* Look for: real clock, random data, shared database rows, test order dependence, parallel database tests, timeouts, a container that was not ready. Fix the test's determinism or isolation (ch2 §2.1.2, pp. 27–29; ch10 §10.3, pp. 243–245). **Beyond the book:** never add retries or sleeps.
2. Does it fail before the assertion — compile error, exception in Arrange, missing service, missing migration?
   → *Test defect (setup).* Fix the test code or its infrastructure.
3. Did it start failing after a production change that did not alter observable behavior (a rename, an extraction, a different internal call order or query count)?
   → *False positive.* The test is coupled to an implementation detail; rewrite it to assert the outcome (ch4 §4.1.3, pp. 71–74).
4. It fails at an assertion on observable behavior. Find the requirement source for the expected value (plan column "Source of expected outcome").
   a. The requirement says what the **test** asserts, and the code does something else:
      → ***Production defect.*** Keep the test exactly as written, failing. Do not skip it, do not edit production. Report under *Suspected production bugs*: requirement quote and location, expected, actual, test name, proposed fix. **Beyond the book.**
   b. The requirement says what the **code** does, and the test asserts something else (wrong arithmetic, misread rule, wrong input):
      → *Test defect.* Correct the test and state which requirement text corrected it.
   c. No requirement source covers this case, or the sources conflict:
      → *Requirement ambiguity.* Remove the assertion on the unspecified point and add the question to *Ambiguous requirements*; keep it as a labeled characterization test only under the condition in tree 5 step 3c.

If the failing test existed before your task and the task does not authorize changing existing tests, the outcome of steps 1–4 is a recommendation under *Existing tests to delete or rewrite*, not an edit.

Not evidence: "the code has always returned this", "the other tests pass", "it is only off by a cent", "the deadline", "the user asked for green".

---

## Tree 5 — Where does the expected value come from?

1. Is there a requirement source that states the outcome for this input — a requirement or policy document, ticket, PR description, the task text, an explicit domain rule the developer confirmed?
   → **Assert it.** Compute the expected value by hand from the rule and write it as a literal; cite the source in the plan (ch11 §11.3, pp. 264–266; ch4 §4.5.2, pp. 89–90).
2. Does the outcome follow from a stated rule by plain reasoning (the rule says "members aged 65 or over"; a member aged exactly 65 is therefore included)?
   → **Assert it**, and note the reasoning in the plan row (**beyond the book**).
3. Is the only source the code itself — you would learn the expected value by reading or running the implementation?
   → **Do not write an ordinary test** (**beyond the book** for a–c; the book's rule is only that expected values must not come from the code, ch11 §11.3). Mark the row "inferred from code" and:
   a. If you can ask, ask.
   b. Otherwise list a concrete question with the plausible interpretations under *Ambiguous requirements*.
   c. Only if a safety net is needed before someone changes that code: write a **characterization test**, labeled in its name or a trait and in the report, so that nobody mistakes it for a requirement. **Beyond the book**; the book's nearest statement is that legacy code may produce expected values when you refactor a legacy application (ch11 §11.3, p. 266).
4. In all cases: never build the expected value with the production formula, production constants or production helper methods; restate literals in the test (ch11 §11.3, pp. 264–266; ch9 §9.1.2, p. 224).

---

## Tree 6 — How should hard-to-test code be handled?

You do not change production code. Each branch says what to test now and what to report.

1. **Time, randomness, generated ids.** (The book covers time; randomness and ids are treated the same way here — beyond the book.)
   - The method takes the value as a parameter → pass a literal. Test boundaries exactly (ch11 §11.6.2, pp. 272–273).
   - The controller gets it from an injected service and passes the value on → in integration tests supply a fixed implementation of that service (a stub); assert nothing on it.
   - The code reads an ambient source (`DateTime.Now`, a static clock, `Guid.NewGuid()` whose value matters) → test only what does not depend on the exact value; do not assert on values derived from it; report the ambient dependency and recommend passing the value in (ch11 §11.6.1, pp. 271–272; ch6 §6.3.1, p. 130).
2. **Complex private logic.**
   - Reachable through a public operation with reasonable effort → test it through that operation. Never use reflection or widen visibility (ch11 §11.1.1, p. 260).
   - Not reachable enough to cover its important cases → cover what you can through the public operation and recommend extracting the logic into its own class (missing abstraction). If it is unreachable because nothing uses it, report dead code (ch11 §11.1.2, pp. 260–261).
   - A non-public member that is part of a real contract with a framework (an ORM-only constructor) → you may construct through that same mechanism in tests (ch11 §11.1.3, pp. 261–263).
3. **Private state you want to assert on.**
   → Find how production code observes the effect (a returned value, a later behavior, a domain event) and assert that. If production cannot observe it, it is not behavior (ch11 §11.2, pp. 263–264).
4. **Ambient or static state** (singletons, static caches, service locators, static loggers).
   → Tests that share it are not isolated. Test paths that avoid it; if it cannot be avoided, keep those tests sequential and reset the state at the start of each; report it and recommend explicit injection (ch8 §8.6.4, pp. 212–213; ch11 §11.6.1, p. 272).
5. **A class that mixes logic with an out-of-process call**, so that testing the logic seems to need a partial mock of the class.
   → Do not mock the concrete class. Test through the public entry point as in tree 1 step 4 and recommend splitting it (ch11 §11.5, pp. 268–271).
6. **An operation that needs several calls to complete** (the Act section would be more than one line for a single business operation).
   → Write the test with the calls the API requires and report the encapsulation gap: clients can leave the object in an invalid state (ch3 §3.1.4, pp. 45–47).
7. **Production code that would need a test-only switch, setter, hook or interface.**
   → A test-only switch, setter or hook is code pollution (ch11 §11.4, pp. 266–267). The book's remedy is an interface with a production implementation and a test fake, which it accepts as a milder, less damaging form (p. 268). Under this skill's rules you add neither (**beyond the book**): test through what exists and recommend the interface.
