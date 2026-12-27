import tempfile
import unittest
from pathlib import Path

import lending


class LendingTests(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.db = lending.connect(Path(self.tmp.name) / "desk.sqlite")
        lending.initialize(self.db)

    def tearDown(self):
        self.db.close()
        self.tmp.cleanup()

    def test_current_affordable_application_is_approved(self):
        app = lending.add_application(self.db, "Mina", 7200000, 40000,
                                      600000, 24, "2026-04-01")
        result = lending.preview_application(self.db, app, "2026-04-20")
        self.assertTrue(result["approved"])
        self.assertEqual(result["offer_cents"], 600000)
        self.assertEqual(result["reason"], "approved")

    def test_review_persists_preview_decision(self):
        app = lending.add_application(self.db, "Lee", 3600000, 240000,
                                      900000, 12, "2026-04-01")
        result = lending.review_application(self.db, app, "2026-04-20")
        self.assertFalse(result["approved"])
        self.assertEqual(self.db.execute("SELECT reason FROM decisions WHERE application_id = ?", (app,)).fetchone()[0], result["reason"])

    def test_unknown_application_raises_lookup_error(self):
        with self.assertRaises(LookupError):
            lending.preview_application(self.db, 999, "2026-04-20")


if __name__ == "__main__":
    unittest.main()
