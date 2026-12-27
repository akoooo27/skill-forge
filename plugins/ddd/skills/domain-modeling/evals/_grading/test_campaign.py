"""Offline integrity and grading tests using deliberately synthetic sessions."""
import contextlib
import io
import json
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

import campaign
import runner
from evidence import review_quotes
from projects import changes
from rubric import combined_score, grade, summarize


def trace(path, ident, prompt, output, judge=False, tool=False):
    path.mkdir(parents=True)
    model, effort = runner.JUDGE if judge else runner.SUBJECT
    usage = dict(input_tokens=30, output_tokens=5, cached_input_tokens=10)
    events = [{"type": "thread.started", "thread_id": ident}, {"type": "turn.started"}]
    if tool:
        events.append(dict(type="item.completed", item=dict(type="command_execution")))
    events.extend([dict(type="item.completed", item=dict(type="agent_message", text=output)),
                   dict(type="turn.completed", usage=usage)])
    (path / "trace.jsonl").write_text("".join(json.dumps(e) + "\n" for e in events))
    (path / "answer.md").write_text(output + "\n")
    (path / "prompt.txt").write_text(prompt)
    runner.save(path / "timing.json", dict(usage, duration_ms=1, model=model, effort=effort))


def rating(score, text="claim"):
    return dict(scores={"test": [score, text, "The answer uses this decision."]},
                critical=False, excess=False, flags="")


class CampaignTests(unittest.TestCase):
    def setUp(self):
        work = tempfile.TemporaryDirectory()
        self.addCleanup(work.cleanup)
        self.root = Path(work.name)
        self.folder = self.root / "inputs/demo"
        (self.folder / "files").mkdir(parents=True)
        self.checks = dict(dimensions=dict(test="Test the mechanism."), critical="Violation", cohort="main")
        runner.save(self.folder / "checks.json", self.checks)
        (self.folder / "prompt.md").write_text("Question")
        runner.freeze(runner.SKILL, self.root / "runtime/new")
        self.cfg = campaign.lock(self.root, ["base", "new"], embedded=True)
        runner.save(self.root / "manifest.json", self.cfg)
        for arm in self.cfg["arms"]:
            trace(self.root / "answers/demo" / arm, arm,
                  campaign.subject_prompt(self.root, self.cfg, self.folder, arm), arm + " claim")
        with contextlib.redirect_stdout(io.StringIO()):
            campaign.blind(self.root, self.cfg, [self.folder])
        self.pin = runner.digest(self.root / "blind.json")

    def compare(self, action):
        campaign.compare(self.root, self.cfg, [self.folder], action, 1, self.pin)

    def test_blinding_reversal_and_tamper_detection(self):
        with patch.object(campaign, "parallel") as execute:
            self.compare("judge")
        jobs = execute.call_args.args[0]
        self.assertEqual(len(jobs), 2)
        first, second = [j[1].split("Answer A\n")[1].split("\n\nAnswer B\n") for j in jobs]
        self.assertEqual(first, second[::-1])
        for i, (job, order) in enumerate(zip(jobs, [first, second])):
            results = {k: rating(int("new" in s) + 1) for k, s in zip("AB", order)}
            # Some responses repeat the separately requested flag as a score.
            label = ("Case-specific critical risk", "case-specific critical risk")[i]
            results["A"]["scores"][label] = [0, "", "Redundant flag, no scoring weight."]
            results["B"]["scores"]["case_specific_critical_risk"] = [0, "", "Also redundant."]
            trace(job[0], str(i), job[1], json.dumps(results), judge=True)
        with contextlib.redirect_stdout(io.StringIO()):
            self.compare("summary")
        result = runner.load(self.root / "benchmark.json")["summary"]["new"]
        self.assertEqual((result["mean"], result["wins"]), (100, 1))
        (jobs[0][0] / "prompt.txt").write_text("other")
        with self.assertRaisesRegex(ValueError, "packet"):
            self.compare("summary")

    def test_wrong_pin_and_altered_answer_fail(self):
        (self.root / "answers/demo/base/answer.md").write_text("another")
        with self.assertRaisesRegex(ValueError, "changed"):
            self.compare("judge")
        self.pin = "untrusted"
        with self.assertRaisesRegex(ValueError, "digest"):
            self.compare("judge")

    def test_isolation_of_baseline_and_snapshot(self):
        path = self.root / "runtime/new"
        self.assertEqual({p.name for p in path.iterdir()}, {"SKILL.md", "references", "agents"})
        self.assertEqual({p.name for p in (path / "agents").iterdir()}, {"openai.yaml"})
        self.assertNotIn("domain-modeling", campaign.subject_prompt(self.root, self.cfg, self.folder, "base"))
        self.assertIn((path / "SKILL.md").read_text(), campaign.subject_prompt(self.root, self.cfg, self.folder, "new"))
        (path / "SKILL.md").write_text("changed")
        self.assertNotEqual(self.cfg, campaign.lock(self.root, self.cfg["arms"], embedded=True))

    def test_reject_false_evidence_boolean_score_and_duplicate_keys(self):
        for record in [rating(2, "unquoted"), rating(True), rating(1, ""),
                       dict(rating(0), critical=True), dict(rating(1), scores={})]:
            with self.assertRaises(ValueError):
                grade({"A": record}, {"A": "claim"}, self.checks)
        with self.assertRaises(ValueError):
            runner.parse('{"A":1,"A":2}')

    def test_transport_warning_does_not_hide_judge_tool_use(self):
        for tool in (False, True):
            target = self.root / ("transport-" + str(tool))
            trace(target, "j", "prompt", "answer", True, tool)
            raw = target / "trace.jsonl"
            events = raw.read_text().splitlines()
            warning = dict(id="item_0", type="error", severity="warning",
                           message="Falling back from WebSockets to HTTPS transport. exceeded retry limit, "
                                   "last status: 429 Too Many Requests")
            events.insert(2, json.dumps(dict(type="item.completed", item=warning)))
            raw.write_text("\n".join(events))
            if tool:
                with self.assertRaisesRegex(ValueError, "tool"):
                    runner.session(target, set(), runner.JUDGE, True)
            else:
                self.assertEqual(runner.session(target, set(), runner.JUDGE, True), "answer")
                raw.write_text(raw.read_text().replace("Falling back", "Something else"))
                with self.assertRaisesRegex(ValueError, "tool"):
                    runner.session(target, set(), runner.JUDGE, True)

    def test_reused_session_and_judge_tool_are_rejected(self):
        with self.assertRaisesRegex(ValueError, "reused"):
            runner.session(self.root / "answers/demo/new", {"new"}, runner.SUBJECT)
        trace(self.root / "bad", "j", "prompt", "answer", True, True)
        with self.assertRaisesRegex(ValueError, "tool"):
            runner.session(self.root / "bad", set(), runner.JUDGE, True)

    def test_review_can_only_restore_a_missing_literal_for_the_same_trace(self):
        judge = self.root / "judges/demo/0"
        trace(judge, "j", "prompt", "answer", True)
        path = self.root / "quote-review/demo/0.json"
        path.parent.mkdir(parents=True)
        entry = dict(letter="A", dimension="test", original="claim",
                     literal="Claim", reason="Restore capitalization")
        runner.save(path, dict(trace=runner.digest(judge / "trace.jsonl"), corrections=[entry]))
        raw = {"A": rating(1)}
        for answer in ("claim", "Unrelated"):
            with self.assertRaises(ValueError):
                review_quotes(self.root, "demo", 0, raw, {"A": answer})
        edits = review_quotes(self.root, "demo", 0, raw, {"A": "Claim"})
        self.assertEqual(len(edits), 1)
        self.assertEqual(raw["A"], rating(1, "Claim"))
        (judge / "trace.jsonl").write_text("replacement")
        with self.assertRaisesRegex(ValueError, "another judgment"):
            review_quotes(self.root, "demo", 0, {"A": rating(1)}, {"A": "Claim"})

    def test_partial_project_is_not_resumable(self):
        runner.save(self.folder / "checks.json", dict(self.checks, cohort="code"))
        with self.assertRaisesRegex(ValueError, "incomplete"):
            campaign.answer(self.root, self.cfg, [self.folder], 1)

    def test_equal_combined_totals_always_tie(self):
        def score(n):
            return {"scores": {i: [int(i < n)] for i in range(3)}}
        self.assertEqual(combined_score([score(0), score(3)]), combined_score([score(1), score(2)]))

    def test_regression_and_risk_are_separate(self):
        def arm(score, flag):
            return dict(score=score, critical=flag, excess=False, usage=dict(output_tokens=100))
        rows = [dict(case="A", arms=dict(base=arm(80, False), new=arm(65, False))),
                dict(case="B", arms=dict(base=arm(20, False), new=arm(90, True)))]
        result = summarize(rows, "base")["new"]
        self.assertEqual(result["large_drops"], ["A"])
        self.assertEqual(result["critical"], 1)
        self.assertEqual(result["mean"], 77.5)

    def test_project_rejects_non_source_and_link(self):
        after = self.root / "after"
        after.mkdir()
        new = after / "test_lending.py"
        new.write_text("malformed")
        with self.assertRaisesRegex(ValueError, "Added"):
            changes(self.folder / "files", after, "lending")
        new.unlink()
        new.symlink_to(self.folder / "prompt.md")
        with self.assertRaisesRegex(ValueError, "Symlink"):
            changes(self.folder / "files", after, "lending")
