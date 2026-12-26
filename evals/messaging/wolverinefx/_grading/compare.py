"""Prepare isolated runtime inputs and two reversed blind packets. No client calls."""
import argparse
import json
from pathlib import Path
import secrets
import shutil

from validate import EVALS, HERE, PLUGIN, SKILL, fingerprint, load, require, validate


def prepare(run, previous):
    validate()
    require(not run.is_relative_to(PLUGIN) and not run.is_relative_to(EVALS),
            "Keep runs outside the plugin and the evaluation suite")
    run.mkdir(parents=True, exist_ok=False)
    snapshot = run / "runtime"
    snapshot.mkdir()
    shutil.copy2(SKILL / "SKILL.md", snapshot)
    shutil.copytree(SKILL / "references", snapshot / "references")
    variants = {"unaided": None, "candidate": snapshot}
    if previous:
        require((previous / "SKILL.md").is_file() and not (previous / "evals").exists(),
                "Pass only the previous frozen runtime")
        variants["previous"] = previous
    cases = load(HERE / "suite.json")
    cases["scalar-response"] = "implementation"
    hashes = {}
    for name, mode in cases.items():
        case = EVALS / name
        task = (case / "prompt.md").read_text().strip() + "\n"
        for arm, skill in variants.items():
            folder = run / "inputs" / name / arm
            project = folder / "project"
            project.mkdir(parents=True)
            if (case / "files").exists():
                shutil.copytree(case / "files", project, dirs_exist_ok=True)
            if skill:
                target = project / ".agents/skills/wolverinefx"
                target.mkdir(parents=True)
                shutil.copy2(skill / "SKILL.md", target)
                shutil.copytree(skill / "references", target / "references")
            prefix = "Use $wolverinefx.\n" if skill and mode in ("explicit", "implementation") else ""
            suffix = "" if mode == "implementation" else (
                "Answer in at most 350 words. No edits. Use only the local context. "
                "Do not mention tools, skill names or how you were given the task.")
            (folder / "prompt").write_text(prefix + task + suffix)
            hashes[f"{name}/{arm}"] = fingerprint(folder)
    manifest = {"cases": cases, "arms": list(variants), "inputs": hashes,
                "runtime": fingerprint(snapshot), "evaluation": fingerprint(EVALS)}
    (run / "manifest.json").write_text(json.dumps(manifest, indent=2))
    print("Preserve the manifest and its digest independently before dispatch.")
    print("Runtime", manifest["runtime"])


def blind(run):
    manifest = load(run / "manifest.json")
    require(fingerprint(run / "runtime") == manifest["runtime"], "changed snapshot")
    require(fingerprint(EVALS) == manifest["evaluation"], "changed grading inputs")
    for item, expected in manifest["inputs"].items():
        require(fingerprint(run / "inputs" / item) == expected, item)
    orders = {}
    packets = {}
    for name, mode in manifest["cases"].items():
        if mode in ("negative", "implementation"):
            continue
        case = EVALS / name
        request = (case / "prompt.md").read_text()
        rubric = (case / "case.yaml").read_text().split("expected_outcome: |", 1)[1].strip()
        for other in manifest["arms"]:
            if other == "candidate":
                continue
            pair = ["candidate", other]
            secrets.SystemRandom().shuffle(pair)
            key = secrets.token_hex(12)
            orders[key] = {"case": name, "order": pair}
            for i, order in enumerate((pair, pair[::-1]), 1):
                replies = [(run / "answers" / name / (arm + ".md")).read_text() for arm in order]
                require(all(r.strip() for r in replies), f"missing answer for {name}")
                packets[f"{key}-{i}"] = dict(request=request, reference=rubric, A=replies[0], B=replies[1])
    (run / "packets").mkdir()
    for name, packet in packets.items():
        (run / "packets" / (name + ".json")).write_text(json.dumps(packet, indent=2))
    (run / "private-order.json").write_text(json.dumps(orders, indent=2))
    print(len(packets), "packets", fingerprint(run / "packets"))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=["prepare", "blind"])
    parser.add_argument("run", type=Path)
    parser.add_argument("--previous", type=Path)
    args = parser.parse_args()
    if args.action == "prepare":
        prepare(args.run.resolve(), args.previous)
    else:
        blind(args.run.resolve())
