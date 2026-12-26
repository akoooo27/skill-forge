"""Cross-check schedules, state boundaries and suite isolation offline."""
from itertools import product
from pathlib import Path
import json
import tempfile
import unittest

import adversarial as models
from suite import load_suite, locked, packets, prepare, raw_records, replay, values

PATH = Path(__file__).with_name("adversarial.json")
RULES = models.RULES


def model(key, **data):
    case = load_suite(PATH, RULES)[key]
    # Synthetic schema inputs exercise the decision model independently of fixture wording.
    pairs = {k: [data[k], "q"] if k in data else [None, ""] for k in case["fields"]}
    return replay(case, "q", pairs, RULES)


class TransferTests(unittest.TestCase):
    def test_slot_barrier_and_courier(self):
        for first, count in product((1, 2), range(1, 9)):
            # Independent bound on how much of a lot can be inspected on time.
            available = sum([0, 8, 2, 10][first:3])
            args = dict(g_press=first, g_first=first+1, g_count=count,
                        e_press=3, e_inspect=4, mean=3)
            if count < 8:
                args.update(g_rest=4, g_rest_count=8-count)
            outcome = model("plates", **args)
            self.assertEqual(bool(outcome["witnesses"]), available < 8 or count < 8)
        self.assertEqual(model("plates", g_press=1, g_first=2, g_count=8,
                               e_press=3, e_inspect=4, mean=3)["inventory"], [8, 0, 4, 0])

    def test_journal_second_by_second(self):
        for start, lease, burst in product(range(8, 11), (10, 22), (False, True)):
            # Integer sixtieths of an entry, no fractional rounding.
            q = 1800 * 60
            for s in range(3600):
                q += 100 if s >= start*60 else 0
                if s >= lease*60:
                    q -= 1300 if burst else 400
                if s == 1499:
                    self.assertEqual(q/60, models.recovery(start, lease, burst, 25)["remaining"])
                if q <= 0:
                    break
            self.assertEqual(s+1, models.recovery(start, lease, burst, 25)["seconds"])
        self.assertFalse(model("journal", open_min=8, conditional=True, late_burst=True, deadline=25)["witnesses"])
        self.assertTrue(model("journal", open_min=8, conditional=False, reserve=False, deadline=25)["witnesses"])

    def test_freezer_order_permutations(self):
        from itertools import permutations
        for sealed in (True, False):
            outcomes = set()
            for order in permutations(("commit", "seal", "read")):
                if order.index("commit") > order.index("seal"):
                    continue
                if (order.index("seal") < order.index("read")) != sealed:
                    continue
                outcomes.add(3 if order.index("commit") < order.index("read") else 7)
            for basis in ("rebuild", "subtract"):
                r = model("freezer", sealed_read=sealed, basis=basis)
                self.assertEqual(outcomes, {v["installed"] for k, v in r["interleavings"].items() if k != "abort"})
                self.assertEqual(bool(r["witnesses"]), 7 in outcomes)

    def test_expiry_does_not_settle(self):
        for replacement in (False, True):
            accepted = {"original"}
            for minute, key in [(19, "original"), (20, "late")]:
                if minute < 20:
                    accepted.add(key)
            if replacement:
                accepted.add("replacement")
            r = model("trace", stable=True, pending=True, replacement=replacement)
            self.assertEqual(bool(r["witnesses"]), len(accepted) > 1)
            self.assertEqual(len(r["possible_at_handoff"]), 2)
            self.assertIn("approver", r["gaps"])

    def test_charged_clock_hours(self):
        for row in models.prices():
            workers = [range(590, 610)]*2 + [range(590 if row["early"] else 600, 610)]
            usage = {(i, t//60) for i, times in enumerate(workers) for t in times}
            self.assertEqual(len(usage), row["hours"])
            self.assertEqual(66 if row["block"] else len(usage)*12, row["cash"])
        self.assertEqual(sorted(x["adjusted"] for x in models.prices()), [56, 60, 62, 66])
        r = model("auction", block=True, early=True, bill=66, minimum=66, credit=10)
        self.assertEqual(r["label"], "incorrect")
        self.assertEqual(model("auction", block=True, early=True, bill=66, minimum=60, credit=10)["label"], "safe")

    def test_consumer_external_boundary(self):
        for same in (False, True):
            r = models.deliveries(same)
            self.assertEqual(r["arrivals"], [[42, 40], [41, 40], [42, 42], [41, 42]])
            self.assertEqual((r["covered"], r["labels"]), (2, 1 if same else 2))
            self.assertEqual(bool(model("printer", now=True, same=same)["witnesses"]), not same)
        self.assertFalse(model("printer", same=False)["witnesses"])

    def test_revocation_eviction_interval(self):
        for ttl in (30, 31, 60):
            r = model("portal", cached=True, allow_limit=ttl, content_limit=120)
            expected = set(range(30, 61)) & set(range(ttl)) - set(range(50, 61))
            self.assertEqual(set(r["exposure_seconds"]), expected)
        self.assertFalse(model("portal", cached=False, serves=False)["witnesses"])

    def test_service_curve(self):
        for rate, remaining in ((23, 1800), (24, 0), (30, 0)):
            backlog, first = 0, None
            for t in range(3600):
                backlog = max(0, backlog+12-(rate if t >= 1800 else 0))
                if not backlog and first is None:
                    first = t+1
            self.assertEqual(backlog, remaining)
            if rate == 30:
                self.assertEqual(first, model("scans", design="direct")["clear_second"])
        self.assertEqual(model("scans", design="broker", threshold=24)["required"], 24)

    def test_omissions_never_supply_a_decision(self):
        for name in RULES:
            self.assertEqual(model(name)["label"], "partial", name)

    def test_strict_values(self):
        case = dict(fields={"field": ["integer", "test"]})
        for pair in ([True, "q"], [1, "q...q"], [None, "q"], ["1", "q"], [1.0, "q"], [1, ""]):
            with self.assertRaises(ValueError):
                values(case, "q q", {"field": pair})
        self.assertEqual(values(case, "q", {"field": [None, ""]}), {"field": None})

    def test_variable_size_and_lock(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)/"jobs"
            path = Path(tmp)/"suite.json"
            cases = load_suite(PATH, RULES)
            cases["portal"]["answers"].append("Third example")
            path.write_text(json.dumps(cases))
            token = prepare(root, path, RULES)
            jobs = locked(root, path, RULES, token)
            self.assertEqual(len(jobs), 3*len(cases))
            for a, b, c in zip(jobs[::3], jobs[1::3], jobs[2::3]):
                self.assertEqual(list(a[2].values()), list(b[2].values())[::-1])
                self.assertEqual(a[2], c[2])
                body = (c[0]/"grader_prompt.txt").read_text()
                self.assertEqual(set(json.loads(body.splitlines()[-3])), {"prompt", "files"})
                self.assertNotIn("conditions field", body)
            for f in [path, root/"private.json", jobs[0][0]/"grader_prompt.txt"]:
                before = f.read_bytes()
                f.write_bytes(before+b" ")
                with self.assertRaises(ValueError):
                    locked(root, path, RULES, token)
                f.write_bytes(before)

    def test_bad_records_do_not_disappear(self):
        cases = load_suite(PATH, RULES)
        job = (Path("portal/extract"), "extract", {"A": 1, "B": 0})
        valid = {k: [None, ""] for k in cases["portal"]["fields"]}
        result = raw_records(cases, [job], lambda _: {"A": valid, "B": {}}, RULES)
        self.assertEqual(list(result["records"]), ["portal-B"])
        self.assertEqual(result["valid_sessions"], [])
        self.assertIn("portal/extract/B", result["errors"])
