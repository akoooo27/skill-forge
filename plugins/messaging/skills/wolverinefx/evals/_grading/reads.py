"""Locate evidence of runtime reads in one Codex exec --json trace."""
import argparse
import json
from pathlib import Path
import re


def evidence(trace, runtime):
    files = [runtime / "SKILL.md", *sorted((runtime / "references").glob("*.md"))]
    lines = {}
    for file in files:
        for line in file.read_text(encoding="utf-8").splitlines():
            if line.startswith("# ") or len(line.strip()) >= 40:
                lines.setdefault(line.strip(), set()).add(file.relative_to(runtime).as_posix())

    results = []
    last = None
    for raw in trace:
        event = json.loads(raw)
        last = event["type"]
        item = event.get("item", {})
        if last != "item.completed" or item.get("type") != "command_execution":
            continue
        command = item["command"]
        output = item["aggregated_output"]
        named = "wolverinefx/" in command
        if not named and "wolverinefx/" not in output:
            continue
        matches = {}
        for row in output.splitlines():
            # Strip ripgrep's optional path and line number. Compare whole lines
            # so that a section title cannot masquerade as the entry heading.
            content = re.sub(r"^(?:.*?\.md:)?(?:\d+:)?", "", row).strip()
            for file in sorted(lines.get(content, ())):
                if content.startswith("# "):
                    matches[file] = "heading"
                else:
                    matches.setdefault(file, "text")
        for file, kind in matches.items():
            results.append(dict(item=item["id"], file=file, evidence=kind, named_in_command=named))
    if last != "turn.completed":
        raise ValueError("Expected a completed Codex turn")
    return results


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("runtime", type=Path, help="Frozen runtime used for this session")
    parser.add_argument("trace", type=Path, help="Codex JSONL events for this session")
    args = parser.parse_args()
    with args.trace.open(encoding="utf-8") as stream:
        print(json.dumps(evidence(stream, args.runtime), indent=2))
