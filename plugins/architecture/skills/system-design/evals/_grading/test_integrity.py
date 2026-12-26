"""Exercise the real Round 9 comparison with small, recorded-format sessions."""
import json
from pathlib import Path
import shutil
import tempfile
import unittest
import uuid

import compare
from grade import merge
from iteration import load, save, scaffold

SLUG = "dock-permit-reversal"


def session(folder, text, judge=False):
    usage = dict(input_tokens=100, cached_input_tokens=30, output_tokens=20)
    events = [dict(type="thread.started", thread_id=str(uuid.uuid4())), dict(type="turn.started"),
              dict(type="item.completed", item=dict(type="agent_message", phase="final_answer", text=text)),
              dict(type="turn.completed", usage=usage)]
    (folder / ("grader.jsonl" if judge else "trace.jsonl")).write_text(
        "".join(json.dumps(event) + "\n" for event in events))
    save(folder / ("grader_timing.json" if judge else "timing.json"),
         dict(usage, duration_ms=100, model="gpt-6.2-sol" if judge else "gpt-6.3-astra",
              effort="medium" if judge else "high"))


def recorded_pair(root):
    scaffold(root, 9, [SLUG], skills_only=True)
    compare.prepare(root, root / "snapshot")
    base = root / SLUG
    arms = ("original", "with_skill")
    case = load(base / "eval_metadata.json")
    for arm in arms:
        text = "Keep canonical authority. Fence old writes."
        (base / arm / "outputs/answer.md").write_text(text + "\n")
        session(base / arm, text)
    compare.blind(base, arms)
    save(root / "blinded.json", {SLUG: compare.fingerprints(base, True, arms)})
    for j in ("judge1", "judge2"):
        grades = {letter: dict(scores={s: [2, "supported"] for s in case["assertions"]},
                               verification={s: [2, "safe"] for s in case["verification"]},
                               critical=[False, "safe"], complexity=[False, "simple"]) for letter in "AB"}
        save(base / j / "llm_grading.json", grades)
        session(base / j, json.dumps(grades), judge=True)
    return base


class IntegrityTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.a, self.b = (Path(temp.name) / name for name in ("a", "b"))
        self.base = recorded_pair(self.a)

    def test_same_text_distinct_sessions_allowed_but_duplicate_draw_rejected(self):
        shutil.copytree(self.a, self.b)
        with self.assertRaises(ValueError):
            compare.summarize(self.a, repeat=self.b)
        shutil.rmtree(self.b)
        recorded_pair(self.b)
        self.assertEqual(compare.summarize(self.a, repeat=self.b)["original"]["mean"], 100)

    def test_cross_role_id_reuse_rejected(self):
        source = self.base / "original/trace.jsonl"
        target = self.base / "judge2/grader.jsonl"
        target.write_text(source.read_text().splitlines()[0] + "\n" + target.read_text().split("\n", 1)[1])
        with self.assertRaises(ValueError):
            compare.summarize(self.a)

    def test_changed_judgment_rejected_before_output(self):
        path = self.base / "judge2/llm_grading.json"
        grades = load(path)
        grades["A"]["scores"]["correctness"][0] = 0
        save(path, grades)
        with self.assertRaises(ValueError):
            compare.summarize(self.a)
        self.assertFalse((self.a / "benchmark.json").exists())

    def test_trace_and_usage_must_match(self):
        for file, old, new in (("with_skill/trace.jsonl", "Keep canonical", "Restore legacy"),
                               ("original/timing.json", '"output_tokens": 20', '"output_tokens": 21'),
                               ("judge1/grader.jsonl", "turn.completed", "turn.failed")):
            with self.subTest(file=file):
                path = self.base / file
                body = path.read_text()
                path.write_text(body.replace(old, new))
                with self.assertRaises(ValueError):
                    compare.summarize(self.a)
                path.write_text(body)

    def test_contradictory_safety_flag_rejected_in_both_directions(self):
        case = load(self.base / "eval_metadata.json")
        for flag, score in ((False, 0), (True, 1), (True, 2)):
            with self.subTest(flag=flag, score=score):
                grade = load(self.base / "judge1/llm_grading.json")["A"]
                grade["critical"][0] = flag
                grade["verification"]["safety"][0] = score
                with self.assertRaises(ValueError):
                    merge(case, grade, [])

    def test_one_judge_is_insufficient_for_round_nine_comparison(self):
        with self.assertRaises(ValueError):
            compare.summarize(self.a, judges=1)

    def test_ambiguous_trace_with_two_final_answers_rejected(self):
        path = self.base / "original/trace.jsonl"
        lines = path.read_text().splitlines(keepends=True)
        lines.insert(-1, lines[-2])
        path.write_text("".join(lines))
        with self.assertRaises(ValueError):
            compare.summarize(self.a)
