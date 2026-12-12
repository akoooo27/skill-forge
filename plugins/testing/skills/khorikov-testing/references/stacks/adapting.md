# Adapting the method to another stack

The method — pillars, decision trees, plan table, non-negotiables, report format — is language-independent; the book says its ideas apply to any object-oriented language (ch1 §1.5, p. 18). Only the tooling changes. Everything in this file about specific tools is **beyond the book**.

## Contents

1. [Procedure](#1-procedure)
2. [What to find in the target stack](#2-what-to-find-in-the-target-stack)
3. [What does not transfer](#3-what-does-not-transfer)
4. [Python and pytest](#4-python-and-pytest)
5. [Pointers for other stacks](#5-pointers-for-other-stacks)

## 1. Procedure

1. **Read the stack from the project**: manifest and lock files, test configuration, existing tests, CI commands. Use the tools and versions the project already has; add nothing without need.
2. **Fill in the table in §2** for this project before writing tests. Each row answers "how do I do X here, idiomatically?" If a row has no answer in the project, pick the stack's most conventional option.
3. **Run the same workflow** (`SKILL.md`): plan table, levels by decision tree 1, dependencies by tree 2, styles by tree 3.
4. **Write tests in the stack's own idiom.** Follow the community's naming and layout conventions; keep the substance (a fact about behavior, one act, literal expectations).
5. **Use `scripts/mutation.py` unchanged** — it works on any text file and any test command.
6. **Report in the same format.**

## 2. What to find in the target stack

| Concept from the method | What to identify | Rule that must survive the translation |
|---|---|---|
| Unit of behavior, fact-style name | The framework's naming convention for test functions/classes | The name states a domain fact and contains no production function name, utility code excepted (ch3 §3.4) |
| Arrange / Act / Assert | How tests are structured (functions, `describe`/`it`, classes) | One act (integration tests: see `unit-testing.md` §2), no branching (ch3 §3.1) |
| Private factory methods | The idiomatic way to build test data (factory functions, fixtures that return *factories*, builders) | Each test states the attributes it depends on; no hidden shared mutable setup (ch3 §3.3) |
| Shared infrastructure fixture | Session- or module-scoped fixtures, global setup hooks | Only a fixture nearly every test uses is shared (ch3 §3.3.3, p. 54); this skill limits that to infrastructure (database, host), never scenario data |
| Parameterized tests | Table-driven or parametrize feature | Rows are obvious facts with literal expected values (ch3 §3.5) |
| Assertions | Built-in asserts or assertion library; structural equality | Exact values; every component of the outcome (ch1 §1.3.3) |
| Stub / mock / spy | The mocking tool *and* how easy a hand-written double is | Doubles only for unmanaged dependencies, at the adapter the project owns; never assert on stubs (ch5, ch9) |
| "Types you own" | Which functions/classes in the project wrap the HTTP client, SMTP client or SDK | Replace the project's adapter, not the third-party library or a patched module-level function (ch9 §9.2.4) |
| Managed dependency | The real database engine used in production and how to run it in tests (container, local service, file) | Same engine as production (ch10 §10.3.3); schema from the project's migrations where it has them (beyond the book, from ch10 §10.1.4) |
| Unit of work per test section | Sessions, connections or transactions | Separate ones for arrange, act and assert; assert by re-reading (ch10 §10.2.2) |
| Sequential database tests, cleanup at start | Test grouping, markers, worker settings; a fixture that runs before each test | Not in parallel; delete data before, not after (ch10 §10.3) |
| In-process application host | The framework's test client (in-process HTTP client) | Real routing and serialization; only unmanaged dependencies overridden (`integration-testing.md` §9) |
| Time and ids | How "now" and ids reach the code (parameters, injected clock) | Fixed literal values; no reads of the system clock in tests (time: ch11 §11.6; ids: beyond the book) |
| Coverage | The coverage tool and its report | Gap-finder only (ch1 §1.3) |
| Linters / type checkers on test code | Rules that reject test idioms | Propose scoped exceptions and ask; do not weaken project-wide settings |

## 3. What does not transfer

Do not carry these .NET habits into another stack:

- `Method_Scenario_Result` or underscore-sentence class members where the language has its own convention (`test_…` functions in Python, strings in `it("…")`).
- A test class per production class, constructor-based setup, `sut` variable names where the community does not use them, `// Arrange // Act // Assert` comments in three-line tests.
- Interfaces introduced so something can be mocked. In dynamic languages a hand-written double needs no interface — and the rule "only for unmanaged dependencies, at the project's own adapter" still decides *whether* to use one.
- Monkey-patching is not a license: patching a module function or a third-party client replaces a type the project does not own, and patching internals couples the test to the implementation. Pass the fake in through the same constructor or parameter production uses.
- Mock-library call assertions (`assert_called_once_with`, `toHaveBeenCalledWith`) on repositories, queries or in-process collaborators.
- An in-memory variant of the database "because it is easy here". If production uses SQLite, SQLite is the real thing; if production uses PostgreSQL, SQLite is not.

## 4. Python and pytest

| Concept | Idiom |
|---|---|
| Test names | Module `test_<area>.py`; functions `def test_<fact_in_snake_case>():`, e.g. `test_a_member_with_three_overdue_loans_cannot_borrow` — a fact, no production function name |
| Structure | Plain functions; three blocks separated by blank lines; one act. Classes only to group, never `unittest.TestCase` in a pytest project |
| Factories | Module-level helper functions with keyword defaults (`def a_member(*, overdue_loans=0, joined=JAN_1): …`). Fixtures for infrastructure, or fixtures that return a factory function |
| Shared infrastructure | `tmp_path` for a file database; a `@pytest.fixture` that opens a connection, runs the project's migration and yields it; session scope only for expensive engines |
| Parametrize | `@pytest.mark.parametrize("days_late, expected_fee_cents", [(1, 50), (7, 350)])` with literal expectations; split accepted and rejected cases |
| Assertions | Bare `assert actual == expected` with literals; `with pytest.raises(LoanError) as error:` then assert `error.value.code == "loan.limit_reached"` — the specific failure, not just the type |
| Time | Pass `datetime(2027, 3, 14, 18, 30, tzinfo=timezone.utc)`; never `datetime.now()`. If the code itself reads the ambient clock, decision tree 6 step 1 applies: do not patch the clock to pretend the boundary is covered |
| Managed dependency | The engine production uses. SQLite in production → a real SQLite file under `tmp_path`, created by the project's migration. PostgreSQL in production → a real PostgreSQL (container or local), never SQLite |
| Units of work | One connection/session to arrange, the application's own to act, a new one to assert |
| Unmanaged dependency | A small hand-written spy class with the same methods as the project's adapter, passed in through the constructor; it records calls and exposes `calls`, or assertion helpers. `unittest.mock.Mock(spec=Adapter)` is acceptable for the adapter if the assertion is exact (`assert spy.reminders == [("ada@example.com", "Dune", "2027-03-21")]`) |
| Never | `mock.patch("requests.post")`/`patch("urllib.request.urlopen")` (type you do not own); `Mock()` for a repository; `assert_called…` on queries; `caplog` assertions on diagnostic logs |
| Runner | The project's command (`python -m pytest`, `tox`, `nox`); selection with `-k` or node ids for the mutation runner |
| Coverage | `pytest --cov=<package> --cov-branch --cov-report=term-missing` if `pytest-cov` is installed; read the missing branches, do not chase the percentage |
| Lint/type rules on tests | Follow the project's ruff/mypy configuration; propose per-directory ignores rather than editing global settings |

Skeleton of an integration test (a library-loans service: SQLite is its production database, the reminder mailer is another company's API):

```python
def test_returning_a_book_late_records_the_fee_and_sends_one_reminder_about_it(tmp_path):
    database = tmp_path / "library.db"
    loan_id = given_a_loan(database, member="ada@example.com", title="Dune", due=date(2027, 3, 14))
    mailer = MailerSpy()

    with connect(database) as connection:                      # the application's own unit of work
        LoanService(LoanRepository(connection), mailer).return_book(loan_id, today=date(2027, 3, 21))

    stored = read_loan(database, loan_id)                      # a new connection: what is really stored
    assert stored.returned_on == date(2027, 3, 21)
    assert stored.late_fee_cents == 350
    assert mailer.sent == [("ada@example.com", "Late fee for Dune: 3.50")]   # exact content, exactly one
```

## 5. Pointers for other stacks

Starting points only; confirm each against the project.

| Stack | Names | Managed DB in tests | Doubles for unmanaged dependencies | In-process host |
|---|---|---|---|---|
| TypeScript / Jest or Vitest | `it("rejects a booking after the showtime has started")` | Testcontainers for Node, or the project's docker-compose service | A hand-written object implementing the adapter's interface; `vi.fn()`/`jest.fn()` only on the adapter | `supertest` against the app instance, or the framework's injection (`fastify.inject`) |
| Java / JUnit 5 | `@DisplayName` sentences or `snake_case_facts()` | Testcontainers for Java | Hand-written implementation of the adapter interface; Mockito `verify(adapter, times(1))` only at the edge | `MockMvc`/`WebTestClient` with the real context and overridden edge beans |
| Go | `func TestBookingAfterStartIsRejected(t *testing.T)`; table tests with named cases | `testcontainers-go` or a service in CI | A struct implementing the adapter interface, recording calls | `httptest.NewServer` with the real handler |
| Ruby / RSpec | `it "rejects a loan when the member has three overdue books"` | The real database from `database.yml`; transactional fixtures are the rollback-wrapper pattern — prefer cleaning at the start | A plain Ruby spy object for the adapter; `instance_double` only at the edge | `rack-test`/request specs |
