"""Locate evidence of runtime reads in one Codex exec --json trace."""
import argparse
import json
from pathlib import Path
import re


def evidence(trace, runtime, *, no_commands=False):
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
        if no_commands and item.get("type") == "command_execution":
            raise ValueError(f"Unexpected command_execution in {item['id']}")
        if last != "item.completed" or item.get("type") != "command_execution":
            continue
        command = item["command"]
        output = item["aggregated_output"]
        # A shell can run inside the skill directory. Require matching content
        # below even when a command names the entry or a guide directly.
        named = any(path in command for path in ("wolverinefx/", "SKILL.md", "references/"))
        if not named and "wolverinefx/" not in output:
            continue
        matches = {}
        for row in output.splitlines():
            # Strip ripgrep's optional path and line number. Compare whole lines
            # so that a section title cannot masquerade as the entry heading.
            content = re.sub(r"^(?:.*?\.md:)?(?:\d+:)?", "", row).strip()
            candidates = lines.get(content, ())
            for file in sorted(candidates):
                # Several guides share a source link. It identifies a file
                # only when the path also appears in the result or command.
                if len(candidates) > 1 and file not in row and file not in command:
                    continue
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
    parser.add_argument("--no-commands", action="store_true",
                        help="Fail on any command attempt, including commands without skill output")
    args = parser.parse_args()
    with args.trace.open(encoding="utf-8") as stream:
        try:
            results = evidence(stream, args.runtime, no_commands=args.no_commands)
        except ValueError as exc:
            parser.error(str(exc))
        print(json.dumps(results, indent=2))
