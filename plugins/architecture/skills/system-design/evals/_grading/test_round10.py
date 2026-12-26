"""No model calls. Exercise three arms, strict extraction and repeated draws."""
import json
from pathlib import Path
import tempfile
import unittest

import compare
from iteration import load, save, scaffold
from round10 import CASES, RULES, archive, blind, fields, flood, migration_paths, packets, posting
from suite import replay
from test_integrity import session


def check(key, **values):
    claims = {field: [values[field], "quote"] if field in values else [None, ""] for field in fields(key)}
    return replay({"rule": key, "fields": fields(key)}, "quote", claims, RULES)


class RoundTenTests(unittest.TestCase):
    def test_ownership_and_unknowns(self):
        for key in CASES:
            self.assertEqual(check(key)["label"], "partial")
            if key.startswith("A"):
                good = dict.fromkeys(fields(key), True)
                self.assertEqual(check(key, **good)["label"], "safe")
                del good["routine"]
                self.assertEqual(check(key, **good)["label"], "partial")
                self.assertEqual(check(key, retry=False)["label"], "critical")
        with self.assertRaises(ValueError):
            check("B2", fence="false")

    def test_arrivals_and_fences(self):
        for key, arrival in zip(("B1", "B2", "B3", "B4"), ("", "G", "X", "X")):
            for order, missing in migration_paths(key, True, False):
                self.assertEqual(set(order), set("CFW" + arrival))
                self.assertFalse(missing)
            self.assertTrue(any(lost for _, lost in migration_paths(key, False, False)))
            self.assertEqual(check(key, fence=False, reconcile=False)["label"], "critical")
            self.assertEqual(check(key, fence=False)["label"], "partial")
            self.assertEqual(check(key, reverse=False)["label"], "critical")
        self.assertTrue(check("B3", range=False)["witnesses"])

    def test_conditional_recovery_and_cost(self):
        self.assertEqual(flood(2, "workers"), (12, 22))
        self.assertEqual(flood(4, "workers"), (14, 26.5))
        self.assertEqual(check("C1", original="route")["label"], "incorrect")
        self.assertEqual(check("C1", cutoff=2.01)["label"], "critical")
        self.assertEqual(archive(True, "small"), (120, 60, 5))
        self.assertEqual(check("C2", reserve=True, miss="large")["label"], "critical")
        self.assertEqual(posting(16, 8, 22), 0)
        self.assertEqual(posting(16, 8, 23), -80)
        self.assertEqual(check("C3", late=8, last=20)["label"], "critical")
        self.assertEqual(check("C3", early=0, late=8, last=19, activation=22, shortfall=640)["label"], "safe")
        self.assertEqual(check("D1", choice="warm", monthly=180, minutes=28, vault=True, mail=True)["label"], "safe")
        self.assertEqual(check("D2", choice="archive")["label"], "critical")
        self.assertEqual(check("D3", drill=True)["label"], "critical")

    def test_three_arm_round_trip(self):
        with tempfile.TemporaryDirectory() as tmp:
            roots = [Path(tmp) / draw for draw in "ab"]
            seen = set()
            key = "A3"
            slug = CASES[key]
            for root in roots:
                scaffold(root, 10, [slug])
                compare.prepare(root, root / "snapshot")
                base = root / slug
                case = load(base / "eval_metadata.json")
                for arm in compare.ARMS:
                    session(base / arm, "public reply")
                    (base / arm / "outputs/answer.md").write_text("public reply\n")
                blind(root)
                grade = dict(scores={k: [1, "gap"] for k in case["assertions"]},
                             verification={k: [1, "gap"] for k in case["verification"]},
                             critical=[False, "none"], complexity=[False, "none"])
                for role in ("extract", "judge1", "judge2"):
                    record = {k: [None, ""] for k in fields(key)} if role == "extract" else grade
                    batch = dict.fromkeys("ABC", record)
                    save(base / role / "llm_grading.json", batch)
                    session(base / role, json.dumps(batch), judge=True)
                _, raw = packets(root, seen)
                self.assertEqual(len(raw["valid_sessions"]), 3)
                self.assertEqual(len(raw["records"]), 3)
            self.assertEqual(len(seen), 12)
            self.assertEqual(compare.summarize(roots[0], repeat=roots[1])["original"]["mean"], 50)
            with self.assertRaises(ValueError):
                packets(root, seen)
            (base / "extract/grader_prompt.txt").write_text("leak")
            with self.assertRaisesRegex(ValueError, "extraction"):
                packets(root, set())
