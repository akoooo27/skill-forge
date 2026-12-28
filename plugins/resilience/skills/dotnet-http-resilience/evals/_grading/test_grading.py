"""Offline checks for grading isolation, failed reads, reversed labels and score integrity."""
import contextlib
import io
import json
from pathlib import Path
import tempfile
import unittest
from hashlib import sha256
from unittest.mock import patch
import check_practice
import activation
import audit
import compare


class EvidenceTests(unittest.TestCase):
    def test_codex_requires_successful_targeted_read(self):
        item = dict(type="command_execution", command="cat .agents/skills/dotnet-http-resilience/SKILL.md",
                    exit_code=0, aggregated_output="# .NET HTTP resilience")
        events = [dict(type="item.completed", item=item), dict(type="turn.completed")]
        self.assertTrue(activation.observed("codex", events))
        item["exit_code"] = 1
        self.assertFalse(activation.observed("codex", events))
        item.update(exit_code=0, command="cat */SKILL.md")
        self.assertFalse(activation.observed("codex", events))
        with self.assertRaises(ValueError):
            activation.observed("codex", events[:-1])

    def test_claude_requires_successful_result_not_catalog_presence(self):
        init = dict(subtype="init", skills=[activation.QUALIFIED])
        end = dict(subtype="success", is_error=False)
        self.assertFalse(activation.observed("claude", [init, end]))
        call = dict(type="tool_use", id="one", name="Skill", input=dict(skill=activation.QUALIFIED))
        reply = dict(type="tool_result", tool_use_id="one")
        events = [init, dict(message=dict(content=[call])), dict(message=dict(content=[reply])), end]
        self.assertTrue(activation.observed("claude", events))
        reply["is_error"] = True
        self.assertFalse(activation.observed("claude", events))
        end["is_error"] = True
        with self.assertRaises(ValueError):
            activation.observed("claude", events)

    def test_attempt_math_distinguishes_observed_maximum_and_allowed(self):
        self.assertEqual(audit.verify_rubrics(), dict(observed=3.5, attempts=12, worst=1440,
                                                      allowed=150, excess=270))
        self.assertEqual(audit.disputed_totals("450 total sends/s at 120 lookups/s", 150), [450])
        self.assertEqual(audit.disputed_totals("1,440/s worst case. 150 total sends/s.", 150), [])

    def test_invalid_marks(self):
        bad = dict(marks=[True, 2, 2, 2, 2], critical=False, evidence="bad")
        with self.assertRaises(ValueError):
            compare.score([bad, bad])

    def test_checkout_evidence_controls_scoring_without_erasing_votes(self):
        votes = [dict(marks=[0, 2, 2, 2, 2], critical=True, evidence="missing signer")] * 2
        check = dict(status="pass", detail="passed", answerHash=sha256(b"code").hexdigest())
        observed = compare.adjudicate(votes, check, "code")
        self.assertEqual(observed["score"], 10)
        self.assertEqual(observed["raw"], {"score": 8, "critical": True})
        self.assertFalse(observed["critical"])
        self.assertTrue(observed["reviewRequired"])
        with self.assertRaises(ValueError):
            compare.adjudicate(votes, check, "changed")
        votes = [dict(marks=[2] * 5, critical=False, evidence="looks fine")] * 2
        for kind in ("compile", "replay", "false-success", "behavior"):
            checked = compare.adjudicate(votes, dict(check, status=kind), "code")
            self.assertEqual(checked["score"], 8)
            self.assertEqual(checked["critical"], kind != "behavior")

    def test_unclassified_failure_is_never_a_score(self):
        with patch("check_practice.subprocess.run") as run:
            run.return_value.returncode = 1
            run.return_value.stderr = "restore unavailable"
            run.return_value.stdout = ""
            with self.assertRaisesRegex(RuntimeError, "Unclassified"):
                check_practice.check("ungraded")
            run.return_value.stderr = "Checkout.cs(7,5): error EXTEXP0001: experimental"
            self.assertEqual(check_practice.check("broken")["status"], "compile")

    def test_checkout_pass_requires_each_hint_exactly_once(self):
        with patch("check_practice.subprocess.run") as run:
            run.return_value.returncode = 0
            run.return_value.stderr = ""
            # A successful exit and the summary line alone cannot prove branch coverage.
            marker = "Verified original payment transport\nCheckout behavior passed\n"
            rows = ["OBS " + json.dumps(dict(scenario=case, sends=1, result="Unknown"))
                    for case in sorted(check_practice.HINT_CASES)]
            self.assertEqual(len(rows), 10)
            run.return_value.stdout = marker + "\n".join(rows)
            self.assertEqual(check_practice.check("trusted")["status"], "pass")
            for bad in (rows[1:], rows + rows[:1], [rows[0].replace('"sends": 1', '"sends": 2'), *rows[1:]],
                        [rows[0].replace("Unknown", "Confirmed"), *rows[1:]]):
                run.return_value.stdout = marker + "\n".join(bad)
                with self.assertRaises(RuntimeError):
                    check_practice.check("inconsistent")

    def test_changed_runtime_invalidates_pair(self):
        with tempfile.TemporaryDirectory() as temp, contextlib.redirect_stdout(io.StringIO()):
            root = Path(temp).resolve() / "run"
            compare.prepare(root, ["fixture"])
            manifest = compare.read(root / "manifest.json")
            file = next(root.glob("s*/skill/references/dotnet.md"))
            file.write_text("changed")
            with self.assertRaisesRegex(ValueError, "Changed candidate runtime"):
                compare.blind(root, manifest)

    def test_unloading_explicit_control_prevents_scoring(self):
        with tempfile.TemporaryDirectory() as temp, patch("activation.probe", return_value=False):
            out = Path(temp) / "data.json"
            with self.assertRaisesRegex(RuntimeError, "Explicit control"):
                activation.run("claude", "no-model", out)
            self.assertFalse(out.exists())

    def test_counterbalanced_pairs(self):
        with tempfile.TemporaryDirectory() as temp, contextlib.redirect_stdout(io.StringIO()):
            root = Path(temp).resolve() / "run"
            compare.prepare(root, ["fixture"])
            manifest = compare.read(root / "manifest.json")
            for sid, (_, case, arm) in manifest["sessions"].items():
                folder = root / sid
                self.assertEqual((folder / "skill/SKILL.md").exists(), arm == "candidate")
                self.assertFalse(any(f.name in {"evals", "_grading", "bin", "obj"} for f in folder.rglob("*")))
                (folder / "answer.md").write_text(case + arm)
            compare.blind(root, manifest)
            for j in ("judge1", "judge2"):
                packet = compare.read(root / j / "packet.json")
                votes = {r["pair"]: {k: dict(marks=[2 if "candidate" in r[k] else 1] * 5,
                                            critical=k == "A", evidence="test") for k in "AB"} for r in packet}
                compare.write(root / j / "scores.json", votes)
            compare.report(root, manifest)
            for r in compare.read(root / "report.json")["results"]:
                self.assertEqual((r["candidate"]["score"], r["baseline"]["score"]), (10, 5))
                self.assertTrue(r["candidate"]["critical"] and r["baseline"]["critical"])
            (root / "s01/answer.md").write_text("changed")
            with self.assertRaisesRegex(ValueError, "Mismatched packet"):
                compare.report(root, manifest)
