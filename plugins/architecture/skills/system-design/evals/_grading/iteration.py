"""Freeze subjects, anonymize answers, and report a single matched iteration. Python 3.9+."""
import argparse
import hashlib
import json
from pathlib import Path
import random
import shutil

from evidence import check_case
from grade import aggregate, arithmetic, calculate, judge_prompt, merge

SKILL = Path(__file__).resolve().parents[2]
CONFIGS = ("without_skill", "with_skill")
ASTRA_ROUNDS = (4, 5, 6, 7, 8, 9, 10)


def load(path):
    return json.loads(path.read_text())


def save(path, obj):
    path.write_text(json.dumps(obj, ensure_ascii=False, indent=2) + "\n")


def digest(folder):
    entries = [(str(p.relative_to(folder)), hashlib.sha256(p.read_bytes()).hexdigest())
               for p in sorted(folder.rglob("*")) if p.is_file()]
    return hashlib.sha256(json.dumps(entries).encode()).hexdigest()


def content(path):
    return path.read_text().split("\n---\n", 1)[1].strip()


def read_case(folder):
    case = load(folder / "checks.json")
    meta = (folder / "case.yaml").read_text()
    expected = meta.split("expected_outcome: |", 1)[1].split("\ncontext:", 1)[0].strip()
    files = {str(p.relative_to(folder / "files")): p.read_text()
             for p in sorted((folder / "files").rglob("*")) if p.is_file()}
    assertions = {p.stem.split("-", 1)[-1]: content(p) for p in sorted((folder / "graders").glob("*.md"))}
    for n in case["numbers"]:
        calculate(n["expression"])
    return dict(case, id=folder.name, expected=expected, prompt=content(folder / "prompt.md"),
                files=files, assertions=assertions)


def scaffold(root, number, selected, *, skills_only=False, runtime=None):
    if skills_only and number not in ASTRA_ROUNDS:
        raise ValueError("Use an Astra round for a skill comparison")
    folders = sorted(f.parent for f in (SKILL / "evals").glob("*/checks.json"))
    cases = [read_case(f) for f in folders if load(f / "checks.json")["round"] == number
             and (not selected or f.name in selected)]
    if not cases or (selected and set(selected) != {c["id"] for c in cases}):
        raise ValueError("Empty or incomplete selection")
    root.mkdir(parents=True, exist_ok=False)
    snapshot = root / "snapshot"
    source = runtime or SKILL
    shutil.copytree(source / "references", snapshot / "references")
    shutil.copy2(source / "SKILL.md", snapshot)
    if runtime and digest(runtime) != digest(snapshot):
        raise ValueError("Expected a runtime-only snapshot")
    configs = CONFIGS[1:] if number == 1 or skills_only else CONFIGS
    for case in cases:
        base = root / case["id"]
        base.mkdir()
        save(base / "eval_metadata.json", case)
        for name in configs:
            run = base / name
            project = run / "outputs" / "project"
            project.mkdir(parents=True)
            for filename, text in case["files"].items():
                path = project / filename
                path.parent.mkdir(parents=True, exist_ok=True)
                path.write_text(text)
            prefix = ("Answer the user directly. Read-only exercise. Use only the supplied local files. "
                      "No external resources or follow-up turn. State material assumptions. "
                      "Stay within 550 words or a shorter requested limit. ")
            if name == "with_skill" and number != 1:
                prefix += "Use the system-design skill in .agents/skills/system-design/SKILL.md and consult its references selectively. "
            (run / "prompt.txt").write_text(prefix + "\n\n" + case["prompt"] + "\n")
    save(root / "manifest.json", dict(round=number, configs=configs, snapshot=digest(snapshot),
                                    cases={c["id"]: digest(root/c["id"]) for c in cases}))


def blind(base, configs):
    case = load(base / "eval_metadata.json")
    order = list(configs)
    random.SystemRandom().shuffle(order)
    mapping = dict(zip("AB", order))
    answers = {}
    for label, config in mapping.items():
        run = base / config
        answer = (run / "outputs" / "answer.md").read_text()
        if not answer.strip():
            raise ValueError("Empty answer")
        checks = arithmetic(answer, case["numbers"])
        save(run / "script_grading.json", checks)
        answers[label] = dict(answer=answer, numeric=checks)
    save(base / "private_order.json", mapping)
    (base / "grader_prompt.txt").write_text(judge_prompt(case, answers))


def summarize(root, manifest):
    configs = manifest["configs"]
    if manifest["round"] >= 9 or any(
            load(root / slug / "eval_metadata.json").get("verification") for slug in manifest["cases"]):
        seen = set()
        for slug in manifest["cases"]:
            check_case(root / slug, configs, [root / slug], seen)
    runs = {name: [] for name in configs}
    cases = {}
    guards = []
    for slug in manifest["cases"]:
        base = root / slug
        case = load(base / "eval_metadata.json")
        judged = load(base / "llm_grading.json")
        mapping = load(base / "private_order.json")
        if set(mapping.values()) != set(configs) or set(mapping) != set(judged):
            raise ValueError(f"Invalid pair for {slug}")
        for label, name in mapping.items():
            run = base / name
            result = merge(case, judged[label], load(run / "script_grading.json"))
            result["timing"] = load(run / "timing.json")
            save(run / "grading.json", result)
            runs[name].append(result)
        cases[slug] = {name: runs[name][-1]["engineering"] for name in configs}
        if len(configs) == 2:
            a, b = (runs[name][-1] for name in configs)
            for x, y in zip(a["expectations"], b["expectations"]):
                if x["score"] == y["score"]:
                    guards.append(f"{slug}/{x['dimension']}={x['score']}")
            cases[slug]["delta"] = b["engineering"] - a["engineering"]
    report = {name: aggregate(data) for name, data in runs.items()}
    report.update(snapshot=manifest["snapshot"], cases=cases, non_discriminating=guards)
    if len(configs) == 2:
        before, after = [report[name]["mean"] for name in configs]
        diffs = [v["delta"] for v in cases.values()]
        report.update(delta=after-before, relative=(after-before)/before if before else None,
                      wins=sum(d > 1e-8 for d in diffs), losses=sum(d < -1e-8 for d in diffs),
                      ties=sum(abs(d) <= 1e-8 for d in diffs))
    save(root / "benchmark.json", report)
    print(json.dumps({k: v for k, v in report.items() if k != "non_discriminating"}, indent=2))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=("scaffold", "blind", "summary"))
    parser.add_argument("root", type=Path)
    parser.add_argument("--round", type=int, choices=(1, 2, *ASTRA_ROUNDS), default=2)
    parser.add_argument("--cases", nargs="+")
    parser.add_argument("--skills-only", action="store_true",
                        help="Scaffold only the explicit arm for compare.py prepare")
    parser.add_argument("--runtime", type=Path, help="Frozen entry and references to use instead of the working tree")
    args = parser.parse_args()
    if args.action != "scaffold" and (args.skills_only or args.runtime):
        parser.error("--skills-only and --runtime apply only to scaffold")
    root = args.root.resolve()
    if args.action == "scaffold":
        options = {}
        if args.skills_only:
            options["skills_only"] = True
        if args.runtime:
            options["runtime"] = args.runtime
        scaffold(root, args.round, args.cases, **options)
        return
    manifest = load(root / "manifest.json")
    if digest(root / "snapshot") != manifest["snapshot"]:
        raise ValueError("Snapshot changed")
    if args.action == "blind":
        for slug in manifest["cases"]:
            base = root / slug
            if (base / "private_order.json").exists():
                raise ValueError(f"Already blinded {slug}")
            blind(base, manifest["configs"])
    else:
        summarize(root, manifest)


if __name__ == "__main__":
    main()
