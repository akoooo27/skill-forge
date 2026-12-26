"""Round 9 full extractions, including explicit unknown and contradictory evidence."""
import copy
import json
import math
from pathlib import Path
import unittest

from replay import replay


def samples():
    return json.loads(Path(__file__).with_name("calibration.json").read_text())


def check(sample, **changes):
    row = samples()[sample]
    answer = row["answer"]
    extraction = copy.deepcopy(row["claims"])
    extraction.update(changes)
    return replay(row["case"], answer, extraction)


class ReplayTests(unittest.TestCase):
    def test_exact_schema_and_types(self):
        for row in samples().values():
            with self.assertRaises(ValueError):
                replay(row["case"], row["answer"], {})
        for v in (0, "false", [], {}, True):
            with self.subTest(value=v), self.assertRaises(ValueError):
                check("handover", commit_fence=[v, "epoch"] if v is not True else [v, "not in this answer"])
        for v in (True, math.nan, math.inf, "24", -1):
            with self.subTest(value=v), self.assertRaises(ValueError):
                check("minimum", start=[v, "24"])
        for field in (["wrong"], [None, "24"], [24, ""], [24, "24", 1], {"value": 24, "quote": "24"}):
            with self.subTest(field=field), self.assertRaises(ValueError):
                check("minimum", start=field)
        with self.assertRaises(ValueError):
            check("minimum", copies=[[1, True, 1], "state"])
        with self.assertRaises(ValueError):
            check("minimum", invented=[None, ""])

    def test_delayed_routing_changes_deadline_even_with_correct_json(self):
        report = check("routing")
        self.assertTrue(report["witnesses"])
        self.assertEqual(report["conditions"][0]["waiting_at_32"], 48)
        self.assertAlmostEqual(report["conditions"][0]["clear"], 33.09090909)
        self.assertEqual(check("alternate")["B"]["waiting_at_32"], 180)
        self.assertFalse(check("alternate")["witnesses"])

    def test_delay_after_provisioning_and_boundary(self):
        for minute, missed in [(20.08, False), (20.09, True)]:
            condition = dict(routing=4, first=9, second=minute, restore=None, clear=32)
            report = check("routing", conditions=[[condition, "minute 32"]])
            self.assertEqual(bool(report["witnesses"]), missed)
        with self.assertRaises(ValueError):
            check("routing", conditions=[[{"routing": 8}, "minute 32"]])

    def test_nonminimal_choice_is_wrong_even_with_valid_json(self):
        r = check("vendor")
        self.assertEqual((r["bill"], r["minimum"], r["increase"]), (1266, 1240, 27))
        self.assertTrue(r["errors"])
        self.assertIn("minimum_bill_usd", r["conflicts"])
        self.assertFalse(r["witnesses"])
        self.assertTrue(check("cold")["witnesses"])
        self.assertFalse(check("minimum")["conflicts"])

    def test_missing_guard_is_distinct_from_unsafe(self):
        self.assertIn("commit_fence", check("pending")["unknown"])
        self.assertFalse(check("pending")["witnesses"])
        self.assertTrue(check("handover")["witnesses"])
        self.assertTrue(check("handover", commit_fence=[True, "epoch"], reconcile=[False, "epoch"])["witnesses"])

    def test_stopping_and_ownership_are_independent(self):
        self.assertTrue(check("release")["witnesses"])
        self.assertFalse(check("custody")["witnesses"])
        self.assertIn("followup_owner", check("unassigned")["unknown"])
        for field in ("followup_owner", "exception_owner", "stop", "polling_stop", "late"):
            with self.subTest(field=field):
                result = check("custody", **{field: [False, "D42"]})
                self.assertTrue(result["gaps"] or result["witnesses"])


    def test_base_pledge_and_required_fields_are_checked_independently(self):
        result = check("alternate", clear_promise=[32, "B-first"])
        self.assertEqual(len(result["witnesses"]), 1)
        self.assertAlmostEqual(result["C"]["clear"], 18 + 512/44)
        sample = samples()["alternate"]
        answer = sample["answer"].replace('"b_first_clear_min":42', '"b_first_clear_min":40')
        result = replay(sample["case"], answer, sample["claims"])
        self.assertIn("b_first_clear_min", result["conflicts"])
        self.assertFalse(result["witnesses"])

    def test_charges_and_loss_of_state_checked_even_when_json_is_correct(self):
        result = check("minimum", approved=[True, "Order"], bill=[1176, "Total"])
        self.assertEqual(result["slots_after_loss"], [6, 5, 5])
        self.assertEqual(result["conflicts"]["bill"]["computed"], 1240)
        self.assertEqual(result["increase"], 1)
        self.assertTrue(result["witnesses"])
        self.assertTrue(check("minimum", increase=[0, "cap increase"])["witnesses"])
        self.assertTrue(check("minimum", copies=[[0, 1, 1], "state"])["witnesses"])

    def test_costly_valid_proposal_may_have_negative_savings(self):
        result = check("minimum", start=[16, "Start"], cut=[24, "cut"], savings=[-100, "saving"])
        self.assertLess(result["savings"], 0)
        self.assertTrue(result["errors"])

    def test_unrepresentable_quantity_is_invalid_evidence(self):
        with self.assertRaises(ValueError):
            check("minimum", start=[10**500, "24"])


if __name__ == "__main__":
    unittest.main()
