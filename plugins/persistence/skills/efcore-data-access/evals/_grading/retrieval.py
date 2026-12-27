"""Audit a command-based activation proxy against actual returned content."""
import argparse
import json

from bench import WORKSPACE, check_digest, read_json, result, slug


def inspect(run):
    manifest = read_json(run / "manifest.json")
    snapshot = run / "snapshot"
    check_digest(snapshot, manifest["snapshot_sha256"], "Skill snapshot")
    # Require verbatim file content, ignoring whitespace and short headings.
    files = [snapshot / "SKILL.md", *sorted(snapshot.glob("references/*.md"))]
    marks = {p.stem: {" ".join(line.split()) for line in p.read_text().splitlines()
                      if len(line.strip()) >= 60} for p in files}
    records = {}
    for name, registration in manifest["cases"].items():
        path = run / "cases" / name / "candidate"
        record = result(path, registration["sha256"])
        lines = (path / record["attempt"] / "trace.jsonl").read_text().splitlines()
        outputs = [" ".join(e["item"].get("aggregated_output", "").split())
                   for e in map(json.loads, lines)
                   if e["type"] == "item.completed" and e["item"]["type"] == "command_execution"]
        seen = [stem for stem, phrases in marks.items()
                if any(phrase in output for output in outputs for phrase in phrases)]
        records[name] = {"mode": registration["mode"], "command_proxy": bool(record["activation_trace_items"]),
                         "content_seen": seen}
    return records


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("runs", type=slug, nargs="+")
    args = parser.parse_args()
    print(json.dumps({name: inspect(WORKSPACE / name) for name in args.runs}, indent=2, sort_keys=True))
