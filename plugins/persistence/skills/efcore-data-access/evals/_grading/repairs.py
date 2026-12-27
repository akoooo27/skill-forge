"""Supplementary implementation pairs. Prepare read-only tasks, then test reviewed replies."""
import argparse
import re
import shutil

from bench import WORKSPACE, SKILL, slug, ROLES, read_case, result, write_json, check_digest, read_json
from check import CASES, grade

INSTRUCTIONS = """
For this evaluation environment, return only the entire replacement C# file. The project
is read-only here. The caller will place it at the requested path, build it and run
the checks in a fresh SQLite fixture. Do not edit files or execute commands that write.
"""


READ_PROJECT = """
The working directory contains real, readable project files. You have a read-only shell.
Before writing the answer, use it to open the files named in the task and any instructions
requested by path, including hidden paths. You can read files even though you cannot edit.
"""


def stage(run, read_project=False):
    cases = run / "tasks"
    cases.mkdir()
    for name in CASES:
        source = SKILL / "evals" / name
        target = cases / name
        target.mkdir()
        shutil.copytree(source / "files", target / "files")
        shutil.copy2(source / "case.yaml", target)
        text = (source / "prompt.md").read_text() + INSTRUCTIONS
        (target / "prompt.md").write_text(text + (READ_PROJECT if read_project else ""))


def evaluate(run):
    manifest = read_json(run / "manifest.json")
    check_digest(run / "snapshot", manifest["snapshot_sha256"], "Snapshot")
    if set(manifest["cases"]) != set(CASES):
        raise ValueError("Incomplete case list")
    rows = {}
    for name in CASES:
        case = run / "cases" / name
        digest = manifest["cases"][name]["sha256"]
        check_digest(case / "input", digest, name)
        trusted = SKILL / "evals" / name
        target = read_case(trusted)["grader"]["target"]
        for path in (trusted / "files").iterdir():
            if not path.read_bytes() == (case / "input/files" / path.name).read_bytes():
                raise ValueError("Project changed since subject run")
        rows[name] = {}
        for role in ROLES:
            folder = case / role
            record = result(folder, digest)
            reply = (folder / record["attempt"] / "output.txt").read_text().strip()
            block = re.fullmatch(r"```(?:cs|csharp|c#)?\s*\n(.*)\n```", reply, re.S | re.I)
            source = (block[1] if block else reply).encode()
            ok, phase, output = grade(trusted, target, source)
            print(name, role, phase, ok, flush=True)
            (folder / "check.txt").write_text(output)
            rows[name][role] = {"passed": ok, "stage": phase, "reply_sha256": record["output_sha256"],
                                "duration_ms": record["duration_ms"], "usage": record["usage"],
                                "skill_read": bool(record["activation_trace_items"])}
    report = {"snapshot_sha256": manifest["snapshot_sha256"], "cases": rows,
              "passed": {r: sum(value[r]["passed"] for value in rows.values()) for r in ROLES}}
    write_json(run / "checks.json", report)
    print(report["passed"])


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=["prepare", "test-reviewed"])
    parser.add_argument("run", type=slug)
    parser.add_argument("--read-project", action="store_true", help="separate file access diagnostic")
    args = parser.parse_args()
    if args.action == "prepare":
        stage(WORKSPACE / args.run, args.read_project)
    elif args.read_project:
        parser.error("--read-project applies to prepare only")
    else:
        evaluate(WORKSPACE / args.run)
