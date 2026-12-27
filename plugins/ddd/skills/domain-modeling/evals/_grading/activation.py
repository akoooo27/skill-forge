"""Measure observed skill reads on ordinary prompts with nearby skills available."""
import argparse
import re
import subprocess
from pathlib import Path
from campaign import parallel
from runner import HERE, SKILL, SUBJECT, digest, freeze, load, parse, require, save, session


def cases_for(suite):
    cases = {"positive": {}, "negative": {}}
    files = [HERE / "activation.json"]
    if suite == "all":
        files.extend(sorted(HERE.glob("activation-*.json")))
    for path in files:
        groups = load(path)
        require(groups.keys() == cases.keys(), f"Invalid groups in {path}")
        for label, group in groups.items():
            for key, prompt in group.items():
                require(re.fullmatch(r"[a-z][a-z0-9_]*", key) and
                        all(key not in items for items in cases.values()), f"Invalid or duplicate case {key}")
                cases[label][key] = prompt
    return cases


def reads(path):
    result = set()
    for line in (path / "trace.jsonl").read_text().splitlines():
        item = parse(line)
        event = item.get("item", {})
        if (item["type"] == "item.completed" and event["type"] == "command_execution"
                and "SKILL.md" in event["command"] and event.get("exit_code") == 0):
            entries = re.finditer(
                r"^---\nname: ([\w-]+)\s*\n(?:(?!^---$)[^\n]*\n)*^---\n\s*# ([^\n]+)",
                event["aggregated_output"], re.M)
            for entry in entries:
                name, heading = entry.groups()
                if name != "domain-modeling" or heading.strip() == "Domain modeling":
                    result.add(name)
    return sorted(result)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("root", type=Path)
    parser.add_argument("runtime", type=Path)
    parser.add_argument("--jobs", type=int, default=2)
    parser.add_argument("--model", help="Pin a model instead of the original comparison subject")
    parser.add_argument("--effort", choices=["low", "medium", "high"])
    parser.add_argument("--cli-default", action="store_true", help="Omit both model and effort flags")
    parser.add_argument("--suite", choices=["core", "all"], default="core")
    parser.add_argument("--guided", action="store_true", help="Add the same general skill-selection instruction in both arms")
    args = parser.parse_args()
    if args.cli_default and (args.model or args.effort):
        parser.error("--cli-default cannot be combined with --model or --effort")
    settings = (("default", "default") if args.cli_default else
                (args.model or SUBJECT[0], args.effort or SUBJECT[1]))
    root = args.root.resolve()
    cases = cases_for(args.suite)
    project = root / "inputs"
    # Never expose an installed skill's evals or its answer keys to a subject.
    runtime = root / "runtime"
    version = subprocess.check_output(["codex", "--version"], text=True).strip()

    def manifest():
        return dict(cli=version, settings=list(settings), suite=args.suite, guided=args.guided,
                    hooks=False, cases=cases, neighbors=digest(project), skill=digest(runtime),
                    source=digest(args.runtime), driver=digest(HERE / "activation.py"),
                    runner=digest(HERE / "runner.py"))

    if not root.exists():
        root.mkdir(parents=True)
        freeze(args.runtime, runtime)
        for category in ["api", "testing", "design", "architecture"]:
            src = next((SKILL.parents[2] / category / "skills").glob("*/SKILL.md")).parent
            freeze(src, project / ".agents/skills" / src.name)
        if args.guided:
            (project / "AGENTS.md").write_text(
                "When a local skill clearly matches the primary task, read its SKILL.md in this project's "
                "./.agents/skills directory before answering. Otherwise answer directly.\n")
        save(root / "lock.json", manifest())
    require(load(root / "lock.json") == manifest(), "Changed inputs")
    jobs = []
    for group in cases.values():
        for k, q in group.items():
            for arm, skill in [("base", None), ("offered", runtime)]:
                p = root / k / arm
                if not p.exists():
                    jobs.append((p, q + "\nKeep the answer under 150 words.", settings, project, skill,
                                 False, False, True))
    parallel(jobs, args.jobs)
    seen, data = set(), {}
    for label, group in cases.items():
        for k, q in group.items():
            data[k] = {}
            for arm in ("base", "offered"):
                p = root / k / arm
                session(p, seen, settings, activation=True)
                require((p / "prompt.txt").read_text() == q + "\nKeep the answer under 150 words.", "Changed prompt")
                data[k][arm] = reads(p)
            require("domain-modeling" not in data[k]["base"], "Contaminated baseline")
    report = {label: [k for k in group if "domain-modeling" in data[k]["offered"]]
              for label, group in cases.items()}
    report.update(false_positives=len(report["negative"]), false_negatives=len(cases["positive"]) - len(report["positive"]))
    save(root / "activation-report.json", dict(cli=version, settings=list(settings), suite=args.suite,
         guided=args.guided, hooks=False, reads=data, summary=report))
    print(report)


if __name__ == "__main__":
    main()
