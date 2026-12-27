"""Recalculate comparison outcomes from the maintained, anonymized score records."""
from pathlib import Path
import json
import re

from bench import ROLES, summarize

ROOT = Path(__file__).resolve().parent


def run_order(name):
    prefix, number = re.fullmatch(r"(.*?)([0-9]*)", name).groups()
    return prefix, int(number or 0)


def comparison(path):
    data = json.loads(path.read_text())
    name = path.stem.removeprefix("results-")
    rows = data["cases"]
    info = summarize(rows)
    failures = sum(n for row in rows for step in
                   [*(x["attempts"] for x in row["subjects"].values()), *row["review_attempts"].values()]
                   for kind, n in step.items() if kind != "successful")
    gate = (len(rows) == info["graded_pairs"] == 6 and
            all("second_review" in r for r in rows) and
            all(sum(r["mode"] == mode for r in rows) == 3 for mode in ("explicit", "natural")) and
            info["wins"] > info["losses"] and info["mean_paired_delta"] >= 5 and
            min(r["candidate_minus_baseline"] for r in rows) > -15 and
            not any(r[key]["candidate"]["critical"] for r in rows for key in ("grades", "second_review")))
    verdict = ("met" if gate else "missed") if name.startswith("wave") else "diagnostic"
    scores = info["mean_scores"]
    errors = info["critical_errors"]
    print(f'| [{name}]({path.name}) | {len(rows)} | {scores["baseline"]:.2f} | '
          f'{scores["candidate"]:.2f} | {info["mean_paired_delta"]:+.2f} | '
          f'{info["wins"]}/{info["ties"]}/{info["losses"]} | '
          f'{errors["baseline"]}/{errors["candidate"]} | {info["candidate_observed_activations"]} | '
          f'{failures} | {verdict} |')
    return name, rows, info


def pair(metrics, source):
    return " / ".join(f"{metrics[r][source]['mean']:,.0f}" for r in ROLES)


def main():
    print("# Calculated results\n")
    print("Run names link to per-case ratings, evidence, dimensions, secondary opinions and usage. "
          "B and C denote baseline and candidate. W/T/L counts candidate wins, ties and losses. "
          "Critical counts are primary flags. Hits count successful commands mentioning a skill path, including filename searches. "
          "The numeric screen does not replace independent safety review.\n")
    print("| Run | Pairs | B | C | Δ | W/T/L | Critical B/C | Hits | Failed attempts | Screen |")
    print("|---|---:|---:|---:|---:|---|---|---:|---:|---|")
    reports = [comparison(f) for f in sorted(ROOT.glob("results-*.json"), key=lambda f: run_order(f.stem))]
    waves = [rows for name, rows, _ in reports if name.startswith("wave")]
    print(f"\n{len(waves)} fresh waves, {sum(map(len, waves))} fresh pairs. "
          f"{sum(len(rows) for _, rows, _ in reports)} total matched pairs including "
          "diagnostics, repeated tasks and code submissions. Scores remain separate by run.")
    print("\n## Fresh cases\n")
    print("Each linked case now serves as a regression. Flags refer to individual primary "
          "findings. Second opinions are in the run reports.\n")
    print("| Wave | Case | Mode | B | C | Δ | Critical B/C |")
    print("|---|---|---|---:|---:|---:|---|")
    for name, rows, _ in reports:
        if name.startswith("wave"):
            for r in rows:
                key = r["case"]
                b, c = [r["grades"][role] for role in ROLES]
                print(f'| {name} | [{key}](../{key}/prompt.md) | {r["mode"]} | '
                      f'{b["score"]:.2f} | {c["score"]:.2f} | {r["candidate_minus_baseline"]:+.2f} | '
                      f'{len(b["critical"])}/{len(c["critical"])} |')
    print("\n## Mean cost per successful subject\n")
    print("| Run | Input tokens B/C | Cached input B/C | Output tokens B/C | Milliseconds B/C |")
    print("|---|---:|---:|---:|---:|")
    for name, _, info in reports:
        print(f'| {name} | ' + ' | '.join(pair(info["successful_subject_usage"], k)
              for k in ("input_tokens", "cached_input_tokens", "output_tokens", "duration_ms")) + ' |')
    print("\nCached input is part of total input. Durations include tool calls and host contention.\n")
    print("## Results by invocation\n")
    print("| Run | Mode | Pairs | B | C | Δ | Hits |")
    print("|---|---|---:|---:|---:|---:|---:|")
    for name, rows, _ in reports:
        for mode in sorted({r["mode"] for r in rows}):
            info = summarize([r for r in rows if r["mode"] == mode])
            scores = info["mean_scores"]
            print(f'| {name} | {mode} | {info["cases"]} | {scores["baseline"]:.2f} | '
                  f'{scores["candidate"]:.2f} | {info["mean_paired_delta"]:+.2f} | '
                  f'{info["candidate_observed_activations"]} |')
    print("\n## Retrieval audit\n")
    print("The [trace audit](retrieval.json) checks for returned file content separately from "
          "commands mentioning a path. The two overlap. Neither establishes learning or attribution.\n")
    print("| Run | Mode | Pairs | Path hits | File text | Reference text |")
    print("|---|---|---:|---:|---:|---:|")
    retrieval = json.loads((ROOT / "retrieval.json").read_text())
    for name, cases in sorted(retrieval.items(), key=lambda pair: run_order(pair[0])):
        for mode in sorted({r["mode"] for r in cases.values()}):
            selected = [r for r in cases.values() if r["mode"] == mode]
            hits = sum(r["command_proxy"] for r in selected)
            content = sum(bool(r["content_seen"]) for r in selected)
            refs = sum(any(stem != "SKILL" for stem in r["content_seen"]) for r in selected)
            print(f"| {name} | {mode} | {len(selected)} | {hits} | {content} | {refs} |")
    print("\nAcross fresh waves, including earlier snapshots, the file text check found")
    for mode in ("natural", "explicit"):
        attempts = [record for run, group in retrieval.items() if run.startswith("wave")
                    for record in group.values() if record["mode"] == mode]
        print(f"- {sum(bool(r['content_seen']) for r in attempts)} of {len(attempts)} {mode} subjects")
    print("\n## Executable comparisons\n")
    print("| Run | Pairs | Passed B/C | Build failures B/C | Behavior failures B/C | W/T/L |")
    print("|---|---:|---|---|---|---|")
    for f in sorted(ROOT.glob("repairs-*.json")):
        rows = list(json.loads(f.read_text())["cases"].values())
        diff = [int(r["candidate"]["passed"]) - int(r["baseline"]["passed"]) for r in rows]
        counts = ["/".join(str(sum((r[role]["passed"] if phase == "pass" else
                                    not r[role]["passed"] and r[role]["stage"] == phase)
                                   for r in rows)) for role in ROLES) for phase in ("pass", "build", "behavior")]
        print(f"| [{f.stem}]({f.name}) | {len(rows)} | " + " | ".join(counts) +
              f" | {diff.count(1)}/{diff.count(0)}/{diff.count(-1)} |")

    print("\n## Separate citation review\n")
    print("Counts use original answers. A missing citation is descriptive, including code-only answers. "
          "Source review does not affect engineering points. See [records](fidelity.json).\n")
    print("| Run | Supported B/C | Unsupported B/C | No citation B/C |")
    print("|---|---|---|---|")
    for name, cases in sorted(json.loads((ROOT / "fidelity.json").read_text()).items(), key=lambda pair: run_order(pair[0])):
        counts = ["/".join(str(sum(pair[role]["classification"] == grade for pair in cases.values()))
                           for role in ROLES) for grade in ("supported", "unsupported", "no citation")]
        print(f"| {name} | " + " | ".join(counts) + " |")


if __name__ == "__main__":
    main()
