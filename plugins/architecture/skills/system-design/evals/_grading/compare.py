"""Compare two frozen runtimes with an optional shared baseline and two blinded judges."""
import argparse
from concurrent.futures import ThreadPoolExecutor
import hashlib
from pathlib import Path
import random
import shutil
import statistics

from evidence import check_case
from grade import aggregate, arithmetic, judge_prompt, merge
from iteration import ASTRA_ROUNDS, digest, load, save
from run_codex import execute

ARMS = ("without_skill", "original", "with_skill")


def arms_for(manifest):
    return ARMS[1:] if manifest.get("configs") == ["with_skill"] else ARMS


def fingerprints(base, blinded=False, arms=ARMS):
    files = [base / "eval_metadata.json"]
    for name in arms:
        run = base / name
        files.append(run / "prompt.txt")
        files.extend(p for p in (run / "outputs/project").rglob("*") if p.is_file())
        if blinded:
            files.extend((run / "outputs/answer.md", run / "script_grading.json"))
    if blinded:
        for judge in ("judge1", "judge2"):
            files.extend((base / judge / "grader_prompt.txt", base / judge / "private_order.json"))
    return {str(p.relative_to(base)): hashlib.sha256(p.read_bytes()).hexdigest() for p in files}


def prepare(root, previous):
    """Extend a fresh Astra scaffold with the previous runtime and identical skill prompt."""
    manifest = load(root / "manifest.json")
    if manifest["round"] not in ASTRA_ROUNDS:
        raise ValueError("Use a fresh Astra scaffold")
    target = root / "previous"
    shutil.copytree(previous / "references", target / "references")
    shutil.copyfile(previous / "SKILL.md", target / "SKILL.md")
    if digest(target) != digest(previous):
        raise ValueError("Expected a runtime-only snapshot")
    arms = arms_for(manifest)
    locked = {}
    for slug, expected in manifest["cases"].items():
        base = root / slug
        if digest(base) != expected:
            raise ValueError(f"Changed scaffold for {slug}")
        shutil.copytree(base / "with_skill", base / "original")
        locked[slug] = fingerprints(base, arms=arms)
    lock = dict(new=manifest["snapshot"], old=digest(target), cases=locked)
    if arms != ARMS:
        lock["skills_only"] = True
    save(root / "lock.json", lock)


def blind(base, arms=ARMS):
    case = load(base / "eval_metadata.json")
    order = list(arms)
    random.SystemRandom().shuffle(order)
    answers = {}
    for name in order:
        run = base / name
        answer = (run / "outputs/answer.md").read_text()
        if not answer.strip():
            raise ValueError(f"Empty answer in {run}")
        checks = arithmetic(answer, case["numbers"])
        save(run / "script_grading.json", checks)
        answers[name] = dict(answer=answer, numeric=checks)
    for index in (1, 2):
        folder = base / f"judge{index}"
        folder.mkdir()
        mapping = dict(zip("ABC", order))
        save(folder / "private_order.json", mapping)
        prompt = judge_prompt(case, {letter: answers[name] for letter, name in mapping.items()})
        (folder / "grader_prompt.txt").write_text(prompt)
        order.reverse()


def score_case(base, judges, arms=ARMS):
    labels = "ABC"[:len(arms)]
    case = load(base / "eval_metadata.json")
    results = {name: [] for name in arms}
    first = None
    for index in range(1, judges + 1):
        folder = base / f"judge{index}"
        mapping = load(folder / "private_order.json")
        grades = load(folder / "llm_grading.json")
        if set(mapping) != set(labels) or set(mapping.values()) != set(arms) or set(grades) != set(mapping):
            raise ValueError(f"Invalid mapping in {folder}")
        order = [mapping[k] for k in labels]
        if first and order != first[::-1]:
            raise ValueError(f"Expected reverse order in {folder}")
        first = order
        for letter, name in mapping.items():
            result = merge(case, grades[letter], load(base / name / "script_grading.json"))
            results[name].append(result)
            save(folder / f"{name}.json", result)
    return results


def summarize(root, judges=2, repeat=None):
    manifest = load(root / "manifest.json")
    arms = arms_for(manifest)
    roots = [root]
    if repeat is not None:
        if root.resolve() == repeat.resolve() or load(root / "lock.json") != load(repeat / "lock.json"):
            raise ValueError("Use distinct draws of the same locked cases and runtimes")
        roots.append(repeat)
    # Historical rounds predate the verification protocol and allow imported grades.
    if manifest.get("round", 0) >= 9 or any(
            load(root / slug / "eval_metadata.json").get("verification") for slug in manifest["cases"]):
        if judges != 2:
            raise ValueError("Decision verification needs two independent judges")
        seen = set()
        for d in roots:
            verify(d, True)
            for slug in manifest["cases"]:
                base = d / slug
                check_case(base, arms, [base / "judge1", base / "judge2"], seen)
    runs = {name: [] for name in arms}
    subjects = {name: [] for name in arms}
    cases = {}
    for slug in manifest["cases"]:
        draws = [score_case(d / slug, judges, arms) for d in roots]
        cases[slug] = {}
        for name in arms:
            rows = [row for draw in draws for row in draw[name]]
            scores = [r["engineering"] for r in rows]
            means = [statistics.mean(r["engineering"] for r in draw[name]) for draw in draws]
            cases[slug][name] = dict(scores=scores, draws=means, mean=statistics.mean(means))
            if "verification" in rows[0]:
                # Keep paired ratings per response. Resolve conflicts against the actual plan.
                cases[slug][name]["verification"] = {
                    key: [[r["verification"][key][0] for r in draw[name]] for draw in draws]
                    for key in rows[0]["verification"]}
            # Quality and risk use the case as the unit. Usage and arithmetic count each answer once.
            flags = {key: [any(r[key][0] for r in rows)] for key in ("critical", "complexity")}
            expectations = [dict(dimension=pair[0]["dimension"],
                                 score=statistics.mean(item["score"] for item in pair))
                            for pair in zip(*(r["expectations"] for r in rows))]
            numbers = [n for draw in draws for n in draw[name][0]["numbers"]]
            runs[name].append(dict(engineering=statistics.mean(means), expectations=expectations,
                                   numbers=numbers, **flags))
            subjects[name].extend(load(d / slug / name / "timing.json") for d in roots)
    report = {name: aggregate(runs[name], subjects[name]) for name in arms}
    comparisons = {}
    for name in arms[:-1]:
        before = report[name]["mean"]
        delta = report["with_skill"]["mean"] - before
        diffs = {k: c["with_skill"]["mean"] - c[name]["mean"] for k, c in cases.items()}
        comparisons[name] = dict(delta=delta, relative=delta/before if before else None, cases=diffs,
                                 wins=sum(d > 1e-8 for d in diffs.values()),
                                 losses=sum(d < -1e-8 for d in diffs.values()),
                                 ties=sum(abs(d) <= 1e-8 for d in diffs.values()))
    report.update(comparisons=comparisons, cases=cases)
    save(root / ("combined.json" if repeat is not None else "benchmark.json"), report)
    return report


def verify(root, verification):
    locked = load(root / "lock.json")
    manifest = load(root / "manifest.json")
    if (digest(root / "snapshot") != locked["new"] or digest(root / "previous") != locked["old"]
            or manifest["snapshot"] != locked["new"] or set(locked["cases"]) != set(manifest["cases"])):
        raise ValueError("Changed runtime or case list")
    arms = arms_for(manifest)
    if (arms != ARMS) != bool(locked.get("skills_only")):
        raise ValueError("Changed comparison mode")
    evidence = load(root / "blinded.json") if verification else None
    for slug, expected in locked["cases"].items():
        base = root / slug
        if (fingerprints(base, arms=arms) != expected
                or (verification and fingerprints(base, True, arms) != evidence[slug])):
            raise ValueError(f"Changed input for {slug}")
    return locked


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=("prepare", "answer", "blind", "judge", "summary"))
    parser.add_argument("root", type=Path)
    parser.add_argument("--previous", type=Path, help="Previous runtime-only snapshot for prepare")
    parser.add_argument("--repeat", type=Path, help="Second independent run of the same comparison")
    parser.add_argument("--jobs", type=int, default=3)
    args = parser.parse_args()
    root = args.root.resolve()
    if args.action == "prepare":
        if not args.previous:
            parser.error("prepare requires --previous")
        prepare(root, args.previous)
        return
    if args.repeat and args.action != "summary":
        parser.error("--repeat applies only to summary")
    locked = verify(root, args.action in ("judge", "summary"))
    if args.action == "summary":
        if args.repeat:
            verify(args.repeat, True)
        print(summarize(root, repeat=args.repeat)["comparisons"])
        return
    arms = arms_for(load(root / "manifest.json"))
    jobs = []
    for slug in locked["cases"]:
        base = root / slug
        if args.action == "blind":
            blind(base, arms)
        elif args.action == "answer":
            for name in arms:
                role = "with_skill" if name == "original" else name
                snapshot = root / ("previous" if name == "original" else "snapshot")
                jobs.append((base / name, role, snapshot, "gpt-6.3-astra", "high"))
        else:
            for index in (1, 2):
                jobs.append((base / f"judge{index}", "judge", None, "gpt-6.2-sol", "medium"))
    if args.action == "blind":
        save(root / "blinded.json", {slug: fingerprints(root / slug, True, arms) for slug in locked["cases"]})
        return
    random.SystemRandom().shuffle(jobs)
    with ThreadPoolExecutor(args.jobs) as pool:
        list(pool.map(execute, jobs))


if __name__ == "__main__":
    main()
