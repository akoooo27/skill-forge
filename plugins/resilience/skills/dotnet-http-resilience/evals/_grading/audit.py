"""Recompute numeric baselines and flag explicit capacity claims for manual review."""
import argparse
import math
from pathlib import Path
import re
from compare import HERE, read


def pressure(case):
    prompt = case["prompt"]
    calls = int(re.search(r"(\d+) logical quote lookups/s", prompt)[1])
    sends = int(re.search(r"(\d+) upstream sends/s", prompt)[1])
    extra = int(re.search(r"(\d+) additional sends/s", prompt)[1])
    layers = ("SDK may retry once", "handler retries twice", "mesh may retry each physical request once")
    if not all(layer in prompt for layer in layers):
        raise ValueError("Check the attempt limits in the revised prompt")
    cap = math.prod(1 + n for n in (1, 2, 1))
    return {"observed": sends / calls, "attempts": cap, "worst": calls * cap,
            "allowed": calls + extra, "excess": sends - (calls + extra)}


def verify_rubrics():
    prompt, = [c for c in read(HERE / "practice.json") if c["id"] == "attempt-pressure"]
    facts = pressure(prompt)
    criterion = prompt["criteria"][0]
    for term in (str(facts["observed"]), str(facts["attempts"]), f'{facts["worst"]:,}/s'):
        if term not in criterion:
            raise ValueError("Incorrect load arithmetic in grading criteria")
    poll, = [c for c in read(HERE / "holdouts.json") if c["id"] == "stale-budget"]
    total, elapsed, delay, send, reserve = map(int, re.findall(r"(\d+) (?:ms|second)", poll["prompt"].replace(",", "")))
    left, needed = total - elapsed, 1000 * delay + send + reserve
    if left >= needed or any(f"{n:,} ms" not in poll["criteria"][0] for n in (left, needed)):
        raise ValueError("Incorrect deadline arithmetic in grading criteria")
    return facts


def disputed_totals(answer, allowed):
    # Narrow triage only. A match may describe an intentionally unsafe alternative.
    claims = re.findall(r"(?<![\d.,])(\d[\d,]*) total sends/s\b", answer, re.I)
    return [n for n in (int(c.replace(",", "")) for c in claims) if n != allowed]


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("report", type=Path, nargs="?", default=HERE / "repeat-practice-results.json")
    facts = verify_rubrics()
    print("One original per lookup, aligned traffic windows", facts)
    for row in read(parser.parse_args().report)["results"]:
        if row["case"] != "attempt-pressure":
            continue
        for arm in ("baseline", "candidate"):
            for n in disputed_totals(row[arm]["answer"], facts["allowed"]):
                print("Inspect", row["model"], arm, n, "total sends/s versus", facts["allowed"])
