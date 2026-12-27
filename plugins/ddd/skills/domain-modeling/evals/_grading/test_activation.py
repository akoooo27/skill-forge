"""Observe genuine entry loads and protect the routing comparison."""
import json
from pathlib import Path
import tempfile
import unittest

import activation
import runner


class ActivationTests(unittest.TestCase):
    def test_read_needs_entry_body_in_successful_output(self):
        with tempfile.TemporaryDirectory() as d:
            root = Path(d)
            for code, output, expected in (
                (0, "name: domain-modeling\n", []),
                (0, "name: domain-modeling\n# Some other heading\n", []),
                (0, "---\nname: domain-modeling\n---\n# Not the entry\n", []),
                (1, "---\nname: domain-modeling\n---\n# Domain modeling\n", []),
                (0, "---\nname: domain-modeling\n---\n# Domain modeling\n", ["domain-modeling"]),
            ):
                event = dict(type="item.completed", item=dict(
                    type="command_execution", command="cat .agents/skills/domain-modeling/SKILL.md",
                    aggregated_output=output, exit_code=code))
                (root / "trace.jsonl").write_text(json.dumps(event))
                self.assertEqual(activation.reads(root), expected)

    def test_activation_preserves_both_messages_around_a_clarification(self):
        with tempfile.TemporaryDirectory() as d:
            path = Path(d)
            usage = dict(input_tokens=20, output_tokens=10, cached_input_tokens=0)
            runner.save(path / "timing.json", dict(model=runner.SUBJECT[0], effort=runner.SUBJECT[1],
                                                  duration_ms=1000, **usage))
            items = [dict(type="agent_message", text="Which region?", phase="final_answer"),
                     dict(type="tool_call", tool="request_user_input_async"),
                     dict(type="agent_message", text="Cannot verify.", phase="final_answer")]
            events = [dict(type="thread.started", thread_id="test"), dict(type="turn.started")]
            events.extend(dict(type="item.completed", item=item) for item in items)
            events.append(dict(type="turn.completed", usage=usage))
            (path / "trace.jsonl").write_text("\n".join(json.dumps(e) for e in events))
            with self.assertRaisesRegex(ValueError, "No unique final"):
                runner.session(path, set(), runner.SUBJECT)
            self.assertEqual(runner.session(path, set(), runner.SUBJECT, activation=True),
                             "Which region?\n\nCannot verify.")


class CatalogTests(unittest.TestCase):
    def test_plugin_uses_only_native_skills(self):
        plugin = runner.SKILL.parents[1]
        for name in (".codex-plugin", ".claude-plugin"):
            manifest = runner.load(plugin / name / "plugin.json")
            self.assertEqual(manifest["skills"], ["./skills/"])
            self.assertNotIn("hooks", manifest)
        self.assertEqual(list(plugin.rglob("hooks.json")), [])

    def test_catalog_includes_policy_and_no_grading_fixtures(self):
        with tempfile.TemporaryDirectory() as d:
            snap = Path(d) / "runtime"
            runner.freeze(runner.SKILL, snap)
            self.assertFalse((snap / "evals").exists())
            metadata = (snap / "agents/openai.yaml").read_text()
            self.assertIn("policy:\n  allow_implicit_invocation: true", metadata)
            self.assertEqual(metadata, (runner.SKILL / "agents/openai.yaml").read_text())

    def test_hook_free_command_keeps_original_subject_and_supports_cli_defaults(self):
        command = runner.command(Path.cwd(), runner.SUBJECT, False)
        self.assertIn(("--disable", "hooks"), list(zip(command, command[1:])))
        self.assertEqual(command[command.index("-m") + 1], runner.SUBJECT[0])
        defaults = runner.command(Path.cwd(), ("default", "default"), False)
        self.assertNotIn("-m", defaults)
        self.assertNotIn("--effort", defaults)

    def test_extended_suite_includes_original_and_opt_out_controls(self):
        core = runner.load(runner.HERE / "activation.json")
        self.assertEqual(activation.cases_for("core"), core)
        full = activation.cases_for("all")
        for label, examples in core.items():
            self.assertEqual({k: full[label][k] for k in examples}, examples)
        self.assertEqual(len(full["positive"]), 33)
        self.assertEqual(len(full["negative"]), 35)
        self.assertIn("skip_all_plugins", full["negative"])
        self.assertFalse(set(full["positive"]) & set(full["negative"]))
