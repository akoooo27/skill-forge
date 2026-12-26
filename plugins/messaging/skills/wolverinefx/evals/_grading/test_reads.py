"""Exercise the discovery scanner with synthetic Codex events and the local runtime."""
from io import StringIO
import json
from pathlib import Path
import unittest

from reads import evidence

RUNTIME = Path(__file__).resolve().parents[2]


def trace(command, output, event="item.completed"):
    item = dict(id="item_1", type="command_execution", command=command, aggregated_output=output)
    return StringIO(json.dumps(dict(type=event, item=item)) + '\n{"type":"turn.completed"}\n')


class TraceTests(unittest.TestCase):
    def test_relative_read(self):
        path = "references/delivery.md"
        result = evidence(trace("cat " + path, (RUNTIME / path).read_text()), RUNTIME)
        self.assertEqual(result, [dict(item="item_1", file=path, evidence="heading", named_in_command=True)])

    def test_search_excerpt(self):
        path = ".agents/skills/wolverinefx/SKILL.md"
        description = next(line for line in (RUNTIME / "SKILL.md").read_text().splitlines()
                           if line.startswith("description: "))
        hit = f"{path}:3:{description}"
        for command, targeted in [("rg -n description SKILL.md", True), ("rg --hidden -n description .", False)]:
            with self.subTest(command=command):
                result, = evidence(trace(command, hit), RUNTIME)
                self.assertEqual(result, dict(item="item_1", file="SKILL.md", evidence="text",
                                              named_in_command=targeted))

    def test_listing_and_unrelated_entry(self):
        self.assertEqual(evidence(trace("ls", ".agents/skills/wolverinefx/SKILL.md"), RUNTIME), [])
        self.assertEqual(evidence(trace("cat SKILL.md", "# Other library"), RUNTIME), [])

    def test_command_without_a_read(self):
        self.assertEqual(evidence(trace("pwd", "/workspace"), RUNTIME), [])
        for event in ("item.started", "item.completed"):
            with self.subTest(event=event), self.assertRaisesRegex(ValueError, "command_execution.*item_1"):
                evidence(trace("pwd", "", event), RUNTIME, no_commands=True)
        silent = StringIO('{"type":"turn.completed"}\n')
        self.assertEqual(evidence(silent, RUNTIME, no_commands=True), [])

    def test_incomplete_trace(self):
        with self.assertRaisesRegex(ValueError, "completed Codex turn"):
            evidence(StringIO('{"type":"turn.started"}\n'), RUNTIME)


if __name__ == "__main__":
    unittest.main()
