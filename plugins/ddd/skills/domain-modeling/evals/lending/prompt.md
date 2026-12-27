# Refactor the lending decision code

This is a small Python 3.9+ project that uses only the standard library and SQLite. The public module is `lending.py`. It has no package installation step.

Refactor the decision logic so the lending rules have a clear domain boundary and duplicated policy checks are expressed once. Keep the public functions, SQLite schema, and returned dictionary keys compatible. Preserve every observable decision and edge case: this is a structural refactor, not a policy change. Continue reading the current application row for every call; callers may update the database between previews or reviews.

The public API is `connect(path)`, `initialize(db)`, `add_application(db, applicant, annual_income_cents, monthly_debt_cents, requested_cents, term_months, submitted_on)`, `preview_application(db, application_id, today=None)`, and `review_application(db, application_id, today=None)`. Dates are ISO `YYYY-MM-DD` strings. Both decision functions return a dictionary with `approved`, `offer_cents`, `monthly_payment_cents`, and `reason`. A review also appends that exact decision to the `decisions` table. Keep errors for unknown application IDs as `LookupError`.

The public tests are intentionally small. Add or reorganize code as useful, but keep this a focused refactor of this module; do not add dependencies or change the policy.
