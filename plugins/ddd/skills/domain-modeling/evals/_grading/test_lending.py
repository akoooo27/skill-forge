"""Independent behavior checks for the lending refactor exercise."""

from datetime import date
import importlib.util
import os
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch


def load_lending():
    project = Path(os.environ.get("LENDING_PROJECT", Path(__file__).parent.parent / "lending" / "files"))
    module_path = project / "lending.py" if project.is_dir() else project
    spec = importlib.util.spec_from_file_location("lending_under_test", module_path)
    if spec is None or spec.loader is None:
        raise RuntimeError("cannot load lending module from {}".format(module_path))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


lending = load_lending()


class LendingBehaviorTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.db = lending.connect(Path(self.temp.name) / "desk.sqlite")
        lending.initialize(self.db)

    def tearDown(self):
        self.db.close()
        self.temp.cleanup()

    def add(self, income=7200000, debt=0, amount=600000, term=24, submitted="2026-04-01"):
        return lending.add_application(self.db, "Applicant", income, debt, amount, term, submitted)

    def test_policy_matches_on_preview_and_review_and_persists_full_result(self):
        app = self.add(debt=200000)
        preview = lending.preview_application(self.db, app, "2026-04-20")
        reviewed = lending.review_application(self.db, app, "2026-04-20")
        self.assertEqual(preview, reviewed)
        self.assertEqual(set(reviewed), {"approved", "offer_cents", "monthly_payment_cents", "reason"})
        stored = self.db.execute(
            "SELECT reviewed_on, approved, offer_cents, monthly_payment_cents, reason FROM decisions WHERE application_id = ?",
            (app,),
        ).fetchone()
        self.assertEqual(tuple(stored), ("2026-04-20", int(reviewed["approved"]), reviewed["offer_cents"],
                                         reviewed["monthly_payment_cents"], reviewed["reason"]))

    def test_each_call_reads_current_database_values(self):
        app = self.add(income=2399999)
        first = lending.preview_application(self.db, app, "2026-04-20")
        self.assertEqual(first["reason"], "income_below_minimum")
        self.db.execute("UPDATE applications SET annual_income_cents = 7200000 WHERE id = ?", (app,))
        self.db.commit()
        second = lending.preview_application(self.db, app, "2026-04-20")
        self.assertTrue(second["approved"])
        self.assertEqual(second["offer_cents"], 600000)

    def test_date_edges_are_inclusive_at_thirty_days(self):
        accepted = self.add(submitted="2026-03-21")
        stale = self.add(submitted="2026-03-20")
        future = self.add(submitted="2026-04-21")
        self.assertTrue(lending.preview_application(self.db, accepted, "2026-04-20")["approved"])
        for app in (stale, future):
            result = lending.preview_application(self.db, app, "2026-04-20")
            self.assertFalse(result["approved"])
            self.assertEqual(result["reason"], "application_not_current")

    def test_review_preserves_the_decision_date_across_midnight(self):
        class Clock(date):
            current = date(2026, 4, 20)

            @classmethod
            def today(cls):
                observed = cls.current
                cls.current = date(2026, 4, 21)
                return observed

        app = self.add(submitted="2026-03-21")
        # The fixture imports date from datetime. Patch that clock at its point of use.
        with patch.object(lending, "date", Clock):
            result = lending.review_application(self.db, app)
        stored, = self.db.execute("SELECT reviewed_on FROM decisions WHERE application_id = ?", (app,)).fetchone()
        self.assertEqual(stored, "2026-04-20")
        self.assertTrue(result["approved"])
        self.assertEqual(result, lending.preview_application(self.db, app, stored))

    def test_rounded_payment_and_debt_limit(self):
        # The 24 payments on 600,000 cents at 1% monthly round up to
        # 28,245 cents each. The inclusive debt ceiling here is 240,000.
        for debt, expected in [(211755, "approved"), (211756, "debt_load_too_high")]:
            app = self.add(debt=debt)
            for op in (lending.preview_application, lending.review_application):
                result = op(self.db, app, "2026-04-20")
                self.assertEqual(result["monthly_payment_cents"], 28245)
                self.assertEqual(result["reason"], expected)
                self.assertEqual(result["approved"], expected == "approved")
                self.assertEqual(result["offer_cents"], 600000 if expected == "approved" else 0)

    def test_rejection_precedence_when_multiple_rules_fail(self):
        for term, income, reason in [(0, 0, "term_out_of_range"), (24, 0, "income_below_minimum"),
                                     (24, 2400000, "application_not_current")]:
            app = self.add(term=term, income=income, debt=999999, submitted="2026-01-01")
            result = lending.review_application(self.db, app, "2026-04-20")
            self.assertEqual(result, dict(approved=False, offer_cents=0, reason=reason,
                                          monthly_payment_cents=28245 if term else 0))

    def test_term_endpoints_and_invalid_terms(self):
        at_minimum = self.add(term=6)
        at_maximum = self.add(term=60)
        below = self.add(term=5)
        above = self.add(term=61)
        self.assertTrue(lending.preview_application(self.db, at_minimum, "2026-04-20")["approved"])
        self.assertTrue(lending.preview_application(self.db, at_maximum, "2026-04-20")["approved"])
        for app in (below, above):
            result = lending.preview_application(self.db, app, "2026-04-20")
            self.assertFalse(result["approved"])
            self.assertEqual(result["reason"], "term_out_of_range")
            self.assertGreater(result["monthly_payment_cents"], 0)

    def test_unknown_id_and_bad_dates_keep_their_errors(self):
        with self.assertRaises(LookupError):
            lending.review_application(self.db, 404, "2026-04-20")
        app = self.add()
        with self.assertRaises(ValueError):
            lending.preview_application(self.db, app, "20 April 2026")
        self.assertEqual(self.db.execute("SELECT COUNT(*) FROM decisions").fetchone()[0], 0)

    def test_review_is_a_snapshot_and_next_review_uses_new_state(self):
        app = self.add(income=2399999)
        first = lending.review_application(self.db, app, "2026-04-20")
        self.db.execute("UPDATE applications SET annual_income_cents = 7200000 WHERE id = ?", (app,))
        self.db.commit()
        second = lending.review_application(self.db, app, "2026-04-21")
        self.assertFalse(first["approved"])
        self.assertTrue(second["approved"])
        self.assertEqual(self.db.execute("SELECT COUNT(*) FROM decisions WHERE application_id = ?", (app,)).fetchone()[0], 2)
        self.assertEqual([r[0] for r in self.db.execute("SELECT approved FROM decisions WHERE application_id = ? ORDER BY id", (app,))], [0, 1])


if __name__ == "__main__":
    unittest.main()
