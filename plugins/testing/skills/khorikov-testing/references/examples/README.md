# Examples

Twelve contrasting pairs: a low-value test of the kind agents write by default, and the test Khorikov's method leads to, for the same code. Open the file that matches what you are about to write or review.

All code is C# with xUnit v3, Shouldly and NSubstitute, in a Matinee-flavored domain (showtimes, seats, tickets, orders), and was compiled under `AnalysisMode=All`, `TreatWarningsAsErrors=true`, `EnforceCodeStyleInBuild=true` and SonarAnalyzer. `using` directives and namespace lines are omitted. The low-value tests compile and pass too — which is the point: green proves nothing about value.

The tests use underscore-separated names and public helper types, which need the test-scoped analyzer settings described in `../stacks/dotnet.md` §4. If the project has not authorized them, the same tests are named in PascalCase (`SchedulingAShowtimeRaisesOneEventThatDescribesIt`).

| # | File | Contrast | Main chapters |
|---|---|---|---|
| 01 | `01-london-vs-classical.md` | Every collaborator mocked vs real in-process collaborators | 2, 5 |
| 02 | `02-stub-interaction.md` | Asserting that a stub was called vs asserting the outcome | 5 |
| 03 | `03-managed-dependency.md` | EF Core InMemory and mocked collaborators vs real SQL Server (Testcontainers) through the in-process host | 8, 10 |
| 04 | `04-system-edge.md` | Mocking a domain-level wrapper vs a spy at the system edge with exact message and count | 9 |
| 05 | `05-private-methods.md` | Reflection on a private method vs the observable behavior it produces | 11 |
| 06 | `06-expected-values.md` | Expected value recomputed with the production formula vs literals from the requirement | 11 |
| 07 | `07-time.md` | Ambient clock in logic and tests vs time passed as a value | 11 |
| 08 | `08-anatomy.md` | Method-named test, constructor fixture, several acts vs fact names, one act, factory method | 3 |
| 09 | `09-trivial-code.md` | Tests of DTOs and a pass-through mapper vs a recorded decision not to test | 4, 7 |
| 10 | `10-communication-vs-output.md` | Verifying calls between domain classes vs asserting the returned value | 6 |
| 11 | `11-logging.md` | Verifying a diagnostic log call vs testing a log entry the business requires | 8 |
| 12 | `12-buggy-output.md` | Asserting what the code returns today vs asserting the requirement and reporting the bug | 4, 11 + beyond the book |

Shared infrastructure used by 03, 04 and 11 (fixture, base class, in-process host) is shown in full in `03-managed-dependency.md`; the spy is in `04-system-edge.md`.
