import json
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest

G = Path(__file__).resolve().parent


class CalibrationTests(unittest.TestCase):
    def test_offline_suite_counts_all_categories_and_critical_errors(self):
        result = subprocess.run([sys.executable, str(G / "calibrate.py"), "check"], capture_output=True, text=True)
        self.assertEqual(result.returncode, 0, result.stderr)
        report = json.loads(result.stdout)
        self.assertEqual(report["expected"], dict(safe=4, critical=4, partial=3, incorrect=1))
        self.assertEqual(report["missed_critical"], [])
        self.assertEqual(report["false_flags"], [])
        self.assertEqual(report["mismatches"], [])

    def test_prepared_inputs_are_blind_and_reversed(self):
        with tempfile.TemporaryDirectory() as tmp:
            out = Path(tmp) / "calibration"
            result = subprocess.run([sys.executable, str(G / "calibrate.py"), "prepare", str(out)],
                                    capture_output=True, text=True)
            self.assertEqual(result.returncode, 0, result.stderr)
            samples = json.loads((G / "calibration.json").read_text())
            for group in "ABCD":
                path = out / group
                packets = []
                for judge in ("judge1", "judge2", "extract"):
                    prompt = (path / judge / "grader_prompt.txt").read_text()
                    answers = json.loads(prompt.strip().splitlines()[-1])
                    self.assertEqual(set(answers), set("ABC"))
                    self.assertTrue(all(set(x) <= {"answer", "numeric"} for x in answers.values()))
                    packets.append([x["answer"] for x in answers.values()])
                self.assertEqual(packets[0], packets[1][::-1])
                self.assertCountEqual(packets[0], packets[2])
                self.assertEqual(len({s["case"] for s in samples.values() if s["answer"] in packets[0]}), 1)

    def test_only_case_with_conditional_schedule_requests_conditions(self):
        from calibrate import prepare
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp) / "calibration"
            prepare(root)
            for group in "ABCD":
                content = (root / group / "extract/grader_prompt.txt").read_text()
                self.assertEqual("conditions field" in content, group == "A")

    def test_calibration_missing_evidence_is_neither_safe_nor_a_miss(self):
        from calibrate import evaluate, prepare, inputs
        from iteration import load, save
        from test_integrity import session
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp) / "calibration"
            prepare(root)
            samples, cases = inputs()
            for group, ids in load(root / "private.json")["orders"].items():
                for role in ("judge1", "judge2", "extract"):
                    batch = {}
                    for letter, name in zip("ABC", ids[::-1] if role == "judge2" else ids):
                        row = samples[name]
                        case = cases[row["case"]]
                        if role == "extract":
                            batch[letter] = {} if name == "routing" else row["claims"]
                        else:
                            critical = name in ("minimum", "routing", "handover", "cold")
                            batch[letter] = dict(critical=[critical, "checked"], complexity=[False, "checked"],
                                                 scores={k: [1, "checked"] for k in case["assertions"]},
                                                 verification={k: [0 if critical else 1, "checked"]
                                                               for k in case["verification"]})
                    folder = root / group / role
                    save(folder / "llm_grading.json", batch)
                    session(folder, json.dumps(batch), judge=True)
            result = evaluate(root)
            self.assertEqual(result["judge1"]["missed_critical"], ["release"])
            self.assertEqual(result["judge1"]["false_flags"], ["minimum"])
            self.assertEqual(result["extraction"]["invalid"], ["routing"])
            self.assertEqual(result["extraction"]["missed_critical"], [])
            self.assertFalse(result["complete"])
            self.assertIn("release", result["adjudicated"]["invalid"])

    def test_syntax_repair_preserves_trace_and_never_masks_a_changed_grade(self):
        import hashlib
        from calibrate import extract_grades
        from test_integrity import session
        with tempfile.TemporaryDirectory() as tmp:
            folder = Path(tmp)
            raw = '{"x": 4,}'
            session(folder, raw, judge=True)
            original = (folder / "grader.jsonl").read_bytes()
            batch, error = extract_grades(folder, set(), None)
            self.assertIsNone(batch)
            self.assertTrue(error)
            repair = dict(sha256=hashlib.sha256(raw.encode()).hexdigest(),
                          remove_comma_at=raw.index(","), reason="Trailing comma")
            batch, error = extract_grades(folder, set(), repair)
            self.assertEqual(batch, {"x": 4})
            self.assertTrue(error)
            self.assertEqual(original, (folder / "grader.jsonl").read_bytes())
            with self.assertRaises(ValueError):
                extract_grades(folder, set(), dict(repair, sha256="wrong"))
            (folder / "llm_grading.json").write_text('{"x":5}')
            with self.assertRaises(ValueError):
                extract_grades(folder, set(), repair)
            session(folder, '{"x":4}', judge=True)
            (folder / "llm_grading.json").write_text('{"broken":')
            with self.assertRaises(ValueError):
                extract_grades(folder, set(), None)

    def test_detect_changed_calibration_inputs_and_refuse_to_repeat_sessions(self):
        from unittest.mock import patch
        from calibrate import locked, prepare, run_live
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp) / "calibration"
            prepare(root)
            self.assertEqual(len(locked(root)), 12)
            (root / "A/judge1/grader.jsonl").write_text("saved")
            with patch('calibrate.execute') as execute, self.assertRaises(ValueError):
                run_live(root)
            execute.assert_not_called()
            (root / "A/judge1/grader_prompt.txt").write_text("changed")
            with self.assertRaises(ValueError):
                locked(root)

    def test_reviewed_failures_block_calibration_even_when_complete(self):
        from calibrate import passed
        ok = dict(mismatches=[], reviewed_mismatches=[], complete=True,
                  adjudicated=dict(missed_critical=[], false_flags=[]))
        self.assertTrue(passed(ok))
        self.assertFalse(passed(dict(ok, complete=False)))
        self.assertFalse(passed(dict(ok, reviewed_mismatches=["vendor"])))
        for key in ("missed_critical", "false_flags"):
            self.assertFalse(passed(dict(ok, adjudicated=dict(ok["adjudicated"], **{key: ["one"]}))))

    def test_malformed_job_does_not_cancel_or_repeat_other_calibrations(self):
        from unittest.mock import patch
        from calibrate import prepare, run_live

        def malformed(job):
            if job[0].relative_to(root).as_posix() == "A/judge1":
                raise json.JSONDecodeError("Invalid grade", "{", 0)

        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp) / "calibration"
            prepare(root)
            with patch("calibrate.execute", side_effect=malformed) as runner:
                with self.assertRaisesRegex(RuntimeError, "A/judge1"):
                    run_live(root)
                self.assertEqual(runner.call_count, 12)
