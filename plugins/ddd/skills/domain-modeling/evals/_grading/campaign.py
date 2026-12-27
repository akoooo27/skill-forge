"""Freeze matched inputs, collect fresh sessions, blind and check paired comparisons."""
import argparse
import concurrent.futures
import random
from pathlib import Path

from evidence import review_quotes
from rubric import VERSION, combined_score, grade, packet, points, summarize
from runner import CASES, HERE, SKILL, SUBJECT, digest, freeze, inputs, load, parse, request, require, run, save, session
from runner import JUDGE as GRADER


def lock(root, arms, natural=False, embedded=False):
    require(len(arms) >= 2 and len(arms) == len(set(arms)) and arms[0] == "base", "Need one base first")
    cfg = dict(version=VERSION, natural=natural, subject=list(SUBJECT), judge=list(GRADER),
                programs={f: digest(HERE / f) for f in ("runner.py", "rubric.py", "campaign.py", "evidence.py")},
                inputs=digest(root / "inputs"), arms=arms,
                runtime={arm: digest(root / "runtime" / arm) for arm in arms if arm != "base"})
    if embedded:
        require(not natural, "Cannot embed in natural mode")
        cfg["embedded"] = True
    return cfg


def subject_prompt(root, cfg, folder, arm):
    if arm != "base" and cfg.get("embedded"):
        entry = (root / "runtime" / arm / "SKILL.md").read_text()
        return ("Use this domain-modeling skill. Resolve its links from "
                "./.agents/skills/domain-modeling/ under the current working directory.\n"
                + entry + "\nUser task\n" + request(folder, False))
    return request(folder, arm != "base" and not cfg["natural"])


def prepare(root, cohort, runtimes, natural, checkout, embedded=False):
    require(checkout or cohort not in ("code", "real"), "This cohort needs --checkout")
    root.mkdir(parents=True)
    for checks in sorted(CASES.glob("*/checks.json")):
        if load(checks)["cohort"] == cohort:
            inputs(checks.parent.name, root / "inputs" / checks.parent.name, checkout)
    require((root / "inputs").exists(), "Unknown cohort")
    arms = ["base"]
    for src in runtimes:
        require(src.name not in arms, "Duplicate or reserved arm")
        freeze(src, root / "runtime" / src.name)
        arms.append(src.name)
    save(root / "manifest.json", lock(root, arms, natural, embedded))


def parallel(jobs, count):
    random.SystemRandom().shuffle(jobs)
    with concurrent.futures.ThreadPoolExecutor(count) as pool:
        list(pool.map(lambda args: run(*args), jobs))


def answer(root, cfg, folders, count):
    jobs = []
    for d in folders:
        for arm in cfg["arms"]:
            target = root / "answers" / d.name / arm
            writable = load(d / "checks.json")["cohort"] == "code"
            if target.exists():
                require((target / "answer.md").is_file() and (not writable or (target / "project").is_dir()),
                        f"Preserve incomplete job outside run first: {target}")
                continue
            runtime = root / "runtime" / arm if arm != "base" else None
            prompt = subject_prompt(root, cfg, d, arm)
            jobs.append((target, prompt, SUBJECT, d / "files", runtime, writable))
    parallel(jobs, count)


def read_subjects(root, cfg, folder, seen):
    texts = {}
    for arm in cfg["arms"]:
        p = root / "answers" / folder.name / arm
        prompt = subject_prompt(root, cfg, folder, arm)
        require((p / "prompt.txt").read_text() == prompt, f"Subject prompt changed in {p}")
        if load(folder / "checks.json")["cohort"] == "code":
            require((p / "project").is_dir(), f"Missing output project in {p}")
        texts[arm] = session(p, seen, SUBJECT)
        require((p / "answer.md").read_text() == texts[arm] + "\n", "Changed answer")
    return texts


def anonymous(order, texts):
    return {chr(65 + i): texts[k] for i, k in enumerate(order)}


def blind(root, cfg, folders):
    seen = set()
    orders = {}
    for d in folders:
        read_subjects(root, cfg, d, seen)
        require(load(d / "checks.json")["cohort"] != "code", "Grade projects via independent tests and diff")
        order = cfg["arms"].copy()
        random.SystemRandom().shuffle(order)
        orders[d.name] = order
    path = root / "blind.json"
    require(not path.exists(), "Assignments already frozen")
    save(path, dict(orders=orders, responses=digest(root / "answers"), manifest=digest(root / "manifest.json")))
    print("Keep this blind.json SHA-256 separately", digest(path))


def compare(root, cfg, folders, action, count, pin):
    require(digest(root / "blind.json") == pin, "Wrong assignment digest")
    b = load(root / "blind.json")
    require(b["responses"] == digest(root / "answers") and b["manifest"] == digest(root / "manifest.json"),
            "Responses or inputs changed")
    jobs, rows, seen, corrections = [], [], set(), []
    for d in folders:
        order = b["orders"][d.name]
        require(sorted(order) == sorted(cfg["arms"]), "Invalid order")
        texts = read_subjects(root, cfg, d, seen)
        checks = load(d / "checks.json")
        records = {k: [] for k in texts}
        for j, sequence in enumerate([order, order[::-1]]):
            answers = anonymous(sequence, texts)
            prompt = packet((d / "prompt.md").read_text(), checks, answers)
            dest = root / "judges" / d.name / str(j)
            if action == "judge":
                if not dest.exists():
                    jobs.append((dest, prompt, GRADER, None, None, False, True))
                continue
            require((dest / "prompt.txt").read_text() == prompt, "Unexpected judge packet")
            output = session(dest, seen, GRADER, True)
            require((dest / "answer.md").read_text() == output + "\n", "Changed judge response")
            result = parse(output.removeprefix("```json").removesuffix("```"))
            # Some judges also score the separately requested risk flag.
            # Only the frozen dimensions count. Keep and report each discarded extra.
            for letter, rec in result.items():
                for key in ("Case-specific critical risk", "case-specific critical risk", "case_specific_critical_risk"):
                    if key in rec["scores"] and key not in checks["dimensions"]:
                        extra = rec["scores"].pop(key)
                        print("Excluded redundant risk score", d.name, j, letter, key, extra)
            corrections.extend(review_quotes(root, d.name, j, result, answers))
            try:
                grade(result, answers, checks)
            except ValueError as error:
                raise ValueError(f"{dest}: {error}") from error
            for letter, arm in zip(answers, sequence):
                records[arm].append(result[letter])
        if action == "summary":
            row = {}
            for k, pair in records.items():
                usage = load(root / "answers" / d.name / k / "timing.json")
                row[k] = dict(score=combined_score(pair), grades=pair, usage=usage,
                              critical=any(g["critical"] for g in pair), excess=any(g["excess"] for g in pair),
                              disagreement=abs(points(pair[0]) - points(pair[1])))
            rows.append(dict(case=d.name, arms=row))
    if action == "judge":
        parallel(jobs, count)
    else:
        summary = summarize(rows, "base")
        save(root / "benchmark.json", dict(summary=summary, rows=rows, corrections=corrections, judges=digest(root / "judges")))
        for arm, result in summary.items():
            print(arm, result)


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("action", choices=["freeze", "prepare", "answer", "blind", "judge", "summary"])
    p.add_argument("root", type=Path)
    p.add_argument("--cohort", default="main")
    p.add_argument("--natural", action="store_true")
    p.add_argument("--embedded", action="store_true")
    p.add_argument("--checkout", type=Path)
    p.add_argument("--runtime", type=Path, nargs="+")
    p.add_argument("--jobs", type=int, default=2)
    p.add_argument("--pin")
    a = p.parse_args()
    root = a.root.resolve()
    if a.action == "freeze":
        print(freeze(SKILL, root))
        return
    if a.action == "prepare":
        require(a.runtime, "Supply one or more snapshots")
        prepare(root, a.cohort, a.runtime, a.natural, a.checkout, a.embedded)
        return
    cfg = load(root / "manifest.json")
    require(cfg == lock(root, cfg["arms"], cfg["natural"], cfg.get("embedded", False)), "Manifest mismatch")
    folders = sorted((root / "inputs").iterdir())
    if a.action == "answer":
        answer(root, cfg, folders, a.jobs)
    elif a.action == "blind":
        blind(root, cfg, folders)
    else:
        compare(root, cfg, folders, a.action, a.jobs, a.pin)


if __name__ == "__main__":
    main()
