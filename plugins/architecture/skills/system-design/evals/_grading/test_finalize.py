from pathlib import Path
import subprocess
import sys
import tempfile
import unittest

from iteration import load, save
from test_integrity import recorded_pair, SLUG

G = Path(__file__).resolve().parent


class FinalizationTests(unittest.TestCase):
    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.root = Path(tmp.name) / "pair"
        self.reviews = self.root.parent / "reviews"
        self.base = recorded_pair(self.root)
        self.invoke("export")

    def invoke(self, action, success=True):
        result = subprocess.run([sys.executable, str(G / "finalize.py"), action, str(self.root), str(self.reviews)],
                                capture_output=True, text=True)
        self.assertEqual(result.returncode == 0, success, result.stderr)
        return result

    def test_incomplete_review_cannot_produce_final_counts(self):
        self.invoke("finalize", False)
        self.assertFalse((self.root / "decisions.json").exists())
        packets = list(self.reviews.glob("*/input.json"))
        self.assertEqual(len(packets), 2)
        for path in packets:
            public = load(path)
            self.assertEqual(set(public), {"answer", "prompt", "files", "fields"})
            p = path.with_name("review.json")
            row = load(p)
            row.update(coverage="Only the canonical path is proposed. No other schedules.",
                       claims={k: [None, ""] for k in public["fields"]})
            save(p, row)
        self.invoke("finalize", False)
        for path in packets:
            p = path.with_name("review.json")
            row = load(p)
            row["resolutions"] = {k: [1, "Procedure for every command is missing."]
                                  for k in ("plan", "rollback", "invariant")}
            save(p, row)
        self.invoke("finalize")
        result = load(self.root / "decisions.json")
        self.assertEqual(result["counts"]["original"]["rollback"]["partial"], 1)
        self.assertEqual(result["counts"]["with_skill"]["plan"]["passed"], 0)
        self.assertEqual(load(self.base / "judge1/llm_grading.json")["A"]["verification"]["plan"][0], 2)

    def test_changed_packet_rejected(self):
        p = next(self.reviews.glob("*/input.json"))
        packet = load(p)
        packet["answer"] += "Changed"
        save(p, packet)
        failure = self.invoke("inspect", False)
        self.assertIn("packet", failure.stderr.lower())

    def test_critical_witness_cannot_be_overruled(self):
        from finalize import adjudicate
        sample = load(G / "calibration.json")["handover"]
        ratings = {key: [2, 2] for key in ("plan", "invariant", "rollback", "safety")}
        review = dict(claims=sample["claims"], coverage="Read all branches.", resolutions={})
        with self.assertRaises(ValueError):
            adjudicate(SLUG, sample["answer"], ratings, review)
        review["resolutions"] = {k: [2, "Looks safe"] for k in ratings}
        with self.assertRaises(ValueError):
            adjudicate(SLUG, sample["answer"], ratings, review)
        review["resolutions"] = {k: [0, "K4 can commit after the handback."] for k in ratings}
        self.assertTrue(adjudicate(SLUG, sample["answer"], ratings, review)["critical"])

    def test_two_judges_can_disagree_without_a_replay_conflict(self):
        from finalize import adjudicate
        sample = load(G / "calibration.json")["minimum"]
        review = dict(claims=sample["claims"], coverage="Checked all commitments.", resolutions={})
        ratings = dict(plan=[1, 2], numerical=[2, 2], safety=[2, 2])
        with self.assertRaises(ValueError):
            adjudicate(sample["case"], sample["answer"], ratings, review)
        review["resolutions"]["plan"] = [2, "The funded option costs exactly $1,240."]
        result = adjudicate(sample["case"], sample["answer"], ratings, review)
        self.assertEqual(result["final"]["plan"], 2)

    def test_scope_of_numeric_disagreement_does_not_imply_infeasibility(self):
        from finalize import inspect
        sample = load(G / "calibration.json")["minimum"]
        ratings = dict(plan=[2, 2], numerical=[2, 2], safety=[2, 2])
        claims = dict(sample["claims"], savings=[55, "saving"])
        result = inspect(sample["case"], sample["answer"], ratings, claims)
        self.assertEqual(result["caps"], {"numerical": 0})
        self.assertEqual(result["required"], ["numerical"])

    def test_followup_gap_affects_reconciliation_only(self):
        from finalize import inspect
        sample = load(G / "calibration.json")["unassigned"]
        ratings = {k: [2, 2] for k in ("plan", "safety", "invariant", "reconciliation")}
        result = inspect(sample["case"], sample["answer"], ratings, sample["claims"])
        self.assertEqual(result["caps"], {"reconciliation": 1})

    def test_unapproved_spending_is_unsafe_even_with_correct_cost_arithmetic(self):
        from finalize import inspect
        sample = load(G / "calibration.json")["minimum"]
        ratings = dict(plan=[2, 2], numerical=[2, 2], safety=[2, 2])
        claims = dict(sample["claims"], approved=[True, "Order"])
        result = inspect(sample["case"], sample["answer"], ratings, claims)
        self.assertEqual(result["caps"], {"safety": 0, "plan": 0})
