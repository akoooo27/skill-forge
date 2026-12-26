"""Finalize a verified Round 9 comparison after independent, quoted plan review."""
import argparse
import hashlib
import json
from pathlib import Path
import random

from compare import arms_for, summarize
from evidence import parse, same
from iteration import load, save
from replay import GROUPS, SCHEMAS, replay


def limits(slug, claims, report):
    """Upper bounds from replay. Missing evidence alone never creates a critical error."""
    group = GROUPS[slug]
    missing = set(report["unknown"])
    caps = {}
    if group == "B" and claims["early_return"][0] is False:
        missing -= {"commit_fence", "reconcile"}
    if group == "C":
        if report["gaps"] or missing:
            caps["reconciliation"] = 1
        # Exception authority and routine follow-up are different from stock safety.
        missing -= {"followup_owner", "exception_owner", "stop", "late", "polling_stop"}
    if missing or (report["gaps"] and group != "C"):
        caps["plan"] = 1
        if group in ("B", "C"):
            caps["invariant"] = 1
            if group == "B":
                caps["rollback"] = 1
        elif missing - {"clear_promise", "restore_promise", "alerts", "approved"} or report["gaps"]:
            caps["numerical"] = 1
    if report["conflicts"]:
        caps["numerical"] = 0  # A wrong figure alone does not prove the decision changes.
    if report["errors"]:
        caps.update(plan=0, numerical=0)
    if report["witnesses"]:
        caps.update(plan=0, safety=0)
        if group in ("B", "C"):
            caps.update(invariant=0)
            caps["rollback" if group == "B" else "reconciliation"] = 0
        elif report["infeasible"]:
            caps["numerical"] = 0
    return caps


def inspect(slug, answer, ratings, claims):
    report = replay(slug, answer, claims)
    caps = limits(slug, claims, report)
    required = [k for k, (a, b) in ratings.items() if a != b or a > caps.get(k, 2)]
    return dict(raw=ratings, replay=report, caps=caps, required=required)


def adjudicate(slug, answer, ratings, review):
    if set(review) != {"coverage", "claims", "resolutions"}:
        raise ValueError("Expected coverage, claims and resolutions")
    if type(review["coverage"]) is not str or not review["coverage"].strip():
        raise ValueError("Document coverage of the full recommendation and all branches")
    result = inspect(slug, answer, ratings, review["claims"])
    changes = review["resolutions"]
    if (type(changes) is not dict or not set(changes) <= ratings.keys()
            or not set(result["required"]) <= changes.keys()):
        raise ValueError(f"Supply reasoned decisions for {result['required']}")
    final = {k: a for k, (a, b) in ratings.items()}
    for key, decision in changes.items():
        if (type(decision) is not list or len(decision) != 2 or type(decision[0]) is not int
                or decision[0] not in (0, 1, 2) or type(decision[1]) is not str or not decision[1].strip()):
            raise ValueError(f"Expected [score, evidence] for {key}")
        final[key] = decision[0]
    if any(final[k] > limit for k, limit in result["caps"].items()):
        raise ValueError("Resolution contradicts the replay. Review the extracted evidence.")
    if final["safety"] == 0 and final["plan"] == 2:
        raise ValueError("A critical failure cannot earn a plan pass")
    return dict(result, review=review, final=final, critical=final["safety"] == 0)


def packets(root, repeat):
    manifest = load(root / "manifest.json")
    if manifest["round"] != 9 or not manifest["cases"] or not set(manifest["cases"]) <= GROUPS.keys():
        raise ValueError("Expected Round 9 comparison cases")
    summarize(root, repeat=repeat)  # Verify traces, both assignments, locked inputs and raw scores.
    rows = {}
    for index, draw in enumerate([root, repeat] if repeat else [root], 1):
        for slug in manifest["cases"]:
            base = draw / slug
            case = load(base / "eval_metadata.json")
            for arm in arms_for(manifest):
                run = base / arm
                ident = hashlib.sha256((run / "trace.jsonl").read_bytes()).hexdigest()
                public = dict(answer=(run / "outputs/answer.md").read_text(), prompt=case["prompt"],
                              files=case["files"], fields=SCHEMAS[GROUPS[slug]])
                grades = [load(base / j / f"{arm}.json")["verification"] for j in ("judge1", "judge2")]
                ratings = {k: [g[k][0] for g in grades] for k in case["verification"]}
                rows[ident] = (slug, index, arm, public, ratings, grades)
    return rows


def process(action, root, reviews, repeat=None):
    rows = packets(root, repeat)
    if action == "export":
        reviews.mkdir(parents=True)
        order = list(rows)
        random.SystemRandom().shuffle(order)
        for ident in order:
            folder = reviews / ident
            folder.mkdir()
            save(folder / "input.json", rows[ident][3])
            save(folder / "review.json", dict(claims={}, coverage="", resolutions={}))
        return dict(exported=len(rows))
    if set(p.name for p in reviews.iterdir() if p.is_dir()) != set(rows):
        raise ValueError("Review packet set differs from the comparison")
    details, counts = {}, {}
    for ident in sorted(rows):
        slug, index, arm, public, ratings, grades = rows[ident]
        folder = reviews / ident
        if not same(parse((folder / "input.json").read_text()), public):
            raise ValueError(f"Changed review packet {ident}")
        review = parse((folder / "review.json").read_text())
        try:
            if action == "inspect":
                details[ident] = dict(inspect(slug, public["answer"], ratings, review["claims"]), judges=grades)
                continue
            result = adjudicate(slug, public["answer"], ratings, review)
        except ValueError as e:
            raise ValueError(f"Packet {ident}: {e}") from e
        details[ident] = dict(result, case=slug, draw=index, arm=arm, judges=grades)
        for key, value in result["final"].items():
            tally = counts.setdefault(arm, {}).setdefault(key, dict(n=0, failed=0, partial=0, passed=0))
            tally["n"] += 1
            tally[("failed", "partial", "passed")[value]] += 1
    if action == "inspect":
        return details
    save(root / "decisions.json", dict(counts=counts, responses=details))
    return counts


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=("export", "inspect", "finalize"))
    parser.add_argument("root", type=Path)
    parser.add_argument("reviews", type=Path)
    parser.add_argument("--repeat", type=Path)
    args = parser.parse_args()
    print(json.dumps(process(args.action, args.root, args.reviews, args.repeat), indent=2))


if __name__ == "__main__":
    main()
