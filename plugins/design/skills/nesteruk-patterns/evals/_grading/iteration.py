#!/usr/bin/env python3
"""Run one benchmark iteration of the nesteruk-patterns evals: with the skill vs. without it.

Every case runs twice (with_skill, without_skill). This script does the bookkeeping around those
runs; the runs themselves, and the LLM graders, are done by whatever coding agent you use.

  iteration.py scaffold <iteration-dir> [--cases a,b] [--force]
      Snapshot the skill (without evals/) next to the iteration, copy each case's files into
      <case>/<config>/outputs/project, write eval_metadata.json and one prompt.txt per run.
  iteration.py timing <run-dir> <total-tokens> <duration-ms>
      Write <run-dir>/timing.json from the numbers your agent reports when a run ends.
  iteration.py grade <iteration-dir> [--force]
      Run grade.py (the scripted assertions) on every finished run.
  iteration.py grader-prompts <iteration-dir> [--grader-guide PATH]
      Write <case>/grader_prompt.txt for the assertions grade.py does not cover. Give each
      prompt to an agent; it writes llm_grading.json into both run directories.
  iteration.py merge <iteration-dir>
      Combine script_grading.json and llm_grading.json into grading.json, in grader order.
  iteration.py clean <iteration-dir>
      Delete bin/ and obj/ under the runs' outputs before building the review viewer.
  iteration.py summary <iteration-dir>
      Print per-case pass counts, the split between design and citation assertions,
      the assertions that discriminate, and mean/median tokens and time.

The workflow, and the skill-creator steps that come after merge, are in README.md next to this file.
Standard library only; Python 3.9+.
"""
import argparse, json, pathlib, re, shutil, statistics, subprocess, sys

HERE = pathlib.Path(__file__).resolve().parent
EVALS = HERE.parent
SKILL = EVALS.parent
CONFIGS = ("with_skill", "without_skill")
CITATION = re.compile(r"\bcites?\b|citation", re.I)

sys.path.insert(0, str(HERE))
import grade  # noqa: E402  (the scripted checks; CHECKS tells which assertions are scripted)

RUN_PROMPT = """You are acting as a coding agent working in a user's repository.
{skill_block}
Project (treat it as the repository root; make all edits here): {project}

Rules for this session:
- Do not read files outside the project folder{and_skill}.
- You cannot ask the user questions. Make reasonable assumptions and state them in your answer.
- The .NET SDK is installed; you may build and run tests with the dotnet CLI.
- When done, write your final reply to the user (exactly what you would say in chat) to {answer}

The user's message:

{prompt}
"""

SKILL_BLOCK = """
Skill: before doing anything else, read the skill file {skill_md} and follow it. Its reference files are in the `references/` folder next to it; load them as the skill instructs.
"""

GRADER_PROMPT = """You are an eval grader. {guide} There are no transcripts here: grade each run from its outputs, `outputs/answer.md` (the agent's reply to the user) and `outputs/project/` (the code after the run). The project as it was before the run is at {fixture}. Do not read anything else under that evals folder.

Case: {case}.
The user's message: {prompt}
What a good result looks like: {expected}

Assertions (grade exactly these, verbatim):
{assertions}

Runs (grade each independently, on its own merits; do not compare them):
{runs}

For each run directory write `llm_grading.json` in that directory:
{{"expectations": [{{"text": "<assertion verbatim>", "passed": true or false, "evidence": "<quote or concrete observation>"}}], "eval_feedback": {{"suggestions": [{{"assertion": "...", "reason": "..."}}], "overall": "..."}}}}
Change nothing else. Reply with one line per run: pass count and any failure reason.
"""


# ---------- case files ----------

def cases(selected=None):
    found = sorted(p for p in EVALS.iterdir() if p.is_dir() and (p / "case.yaml").exists())
    if selected:
        wanted = set(selected)
        missing = wanted - {p.name for p in found}
        if missing:
            sys.exit("unknown case(s): " + ", ".join(sorted(missing)))
        found = [p for p in found if p.name in wanted]
    return found


def case_prompt(case):
    """prompt.md is a settings block between --- lines, then the user's message."""
    return (case / "prompt.md").read_text().split("---", 2)[2].strip()


def expected_outcome(case):
    lines, out, inside = (case / "case.yaml").read_text().splitlines(), [], False
    for line in lines:
        if line.startswith("expected_outcome:"):
            inside = True
            rest = line.split(":", 1)[1].strip()
            if rest not in ("|", ">", "|-", ">-"):
                return rest.strip("\"'")
            continue
        if inside:
            if line and not line.startswith(" "):
                break
            out.append(line.strip())
    return " ".join(l for l in out if l)


def graders(case):
    """[(slug, assertion text)] in file order."""
    result = []
    for g in sorted((case / "graders").glob("*.md")):
        text = g.read_text().split("---", 2)[2].strip()
        result.append((re.sub(r"^\d+-", "", g.stem), text))
    return result


def llm_assertions(case):
    scripted = grade.CHECKS.get(case.name, {})
    return [text for slug, text in graders(case) if slug not in scripted]


def runs(iteration):
    for case_dir in sorted(p for p in iteration.iterdir() if (p / "eval_metadata.json").exists()):
        for cfg in CONFIGS:
            run = case_dir / cfg
            if run.is_dir():
                yield case_dir.name, cfg, run


# ---------- commands ----------

def cmd_scaffold(a):
    iteration = pathlib.Path(a.iteration).resolve()
    snapshot = iteration.parent / f"skill-snapshot-{iteration.name}" / SKILL.name
    if snapshot.exists():
        shutil.rmtree(snapshot)
    shutil.copytree(SKILL, snapshot, ignore=shutil.ignore_patterns("evals"))
    print(f"skill snapshot: {snapshot}")
    for case in cases(a.cases.split(",") if a.cases else None):
        prompt = case_prompt(case)
        case_dir = iteration / case.name
        for cfg in CONFIGS:
            run = case_dir / cfg
            project = run / "outputs" / "project"
            if project.exists():
                if not a.force:
                    sys.exit(f"{project} exists; pass --force to replace it")
                shutil.rmtree(run)
            project.mkdir(parents=True)
            subprocess.run(["bash", str(case / "place-files.sh")], cwd=project, check=True)
            with_skill = cfg == "with_skill"
            text = RUN_PROMPT.format(
                skill_block=SKILL_BLOCK.format(skill_md=snapshot / "SKILL.md") if with_skill else "",
                project=project,
                and_skill=" and the skill folder" if with_skill else "",
                answer=run / "outputs" / "answer.md",
                prompt=prompt,
            )
            (run / "prompt.txt").write_text(text)
        meta = {"eval_name": case.name, "prompt": prompt, "assertions": [t for _, t in graders(case)]}
        (case_dir / "eval_metadata.json").write_text(json.dumps(meta, indent=2))
        print(f"{case.name}: {len(meta['assertions'])} assertions")
    print("Next: run every <case>/<config>/prompt.txt with your agent, both configs at the same time.")


def cmd_timing(a):
    run, ms = pathlib.Path(a.run), int(a.duration_ms)
    data = {"total_tokens": int(a.total_tokens), "duration_ms": ms, "total_duration_seconds": round(ms / 1000, 1)}
    (run / "timing.json").write_text(json.dumps(data, indent=2))
    print(f"saved {run / 'timing.json'}")


def cmd_grade(a):
    iteration = pathlib.Path(a.iteration).resolve()
    for case, cfg, run in runs(iteration):
        if not (run / "outputs" / "answer.md").exists():
            print(f"skip {case}/{cfg}: no answer.md yet")
            continue
        if (run / "script_grading.json").exists() and not a.force:
            continue
        print(f"=== {case} / {cfg}", flush=True)
        subprocess.run([sys.executable, str(HERE / "grade.py"), str(EVALS), case, str(run)], check=False)


def cmd_grader_prompts(a):
    iteration = pathlib.Path(a.iteration).resolve()
    guide = (f"First read {pathlib.Path(a.grader_guide).resolve()} for how to judge "
             "(PASS needs clear evidence of genuine completion; cite the evidence)."
             if a.grader_guide else
             "Judge strictly: PASS needs clear evidence of genuine completion, and you cite that evidence.")
    for case_dir in sorted(p for p in iteration.iterdir() if (p / "eval_metadata.json").exists()):
        case = EVALS / case_dir.name
        assertions = llm_assertions(case)
        if not assertions:
            continue
        text = GRADER_PROMPT.format(
            guide=guide,
            fixture=case / "files",
            case=case.name,
            prompt=case_prompt(case),
            expected=expected_outcome(case),
            assertions="\n".join(f"{i}. {t}" for i, t in enumerate(assertions, 1)),
            runs="\n".join(f"- {case_dir / cfg}" for cfg in CONFIGS),
        )
        (case_dir / "grader_prompt.txt").write_text(text)
        print(f"{case.name}: {len(assertions)} LLM assertion(s)")


def cmd_merge(a):
    iteration = pathlib.Path(a.iteration).resolve()
    problems = 0
    for case, cfg, run in runs(iteration):
        script = {e["text"].strip(): e for e in load(run / "script_grading.json", [])}
        llm = {e["text"].strip(): e for e in load(run / "llm_grading.json", {}).get("expectations", [])}
        found = {**llm, **script}
        expectations = []
        for _, text in graders(EVALS / case):
            e = found.get(text) or next((v for k, v in found.items() if k[:40] == text[:40]), None)
            if e is None:
                print(f"MISSING {case}/{cfg}: {text[:70]}")
                problems += 1
                continue
            expectations.append({"text": text, "passed": bool(e["passed"]), "evidence": e.get("evidence", "")})
        passed, total = sum(e["passed"] for e in expectations), len(expectations)
        summary = {"passed": passed, "failed": total - passed, "total": total,
                   "pass_rate": round(passed / total, 4) if total else 0}
        (run / "grading.json").write_text(json.dumps({"expectations": expectations, "summary": summary}, indent=2))
        print(f"{case:45s} {cfg:14s} {passed}/{total}")
    if problems:
        sys.exit(f"{problems} assertion(s) without a grade; run `grade` and the grader prompts first")


def cmd_clean(a):
    iteration = pathlib.Path(a.iteration).resolve()
    removed = 0
    for _, _, run in runs(iteration):
        for d in sorted((run / "outputs").rglob("*"), reverse=True):
            if d.is_dir() and d.name in ("bin", "obj") and d.exists():
                shutil.rmtree(d)
                removed += 1
    print(f"removed {removed} bin/obj folder(s)")


def cmd_summary(a):
    iteration = pathlib.Path(a.iteration).resolve()
    per_case, buckets = {}, {"design": {c: [0, 0] for c in CONFIGS}, "citation": {c: [0, 0] for c in CONFIGS}}
    timing = {c: {"tokens": [], "seconds": []} for c in CONFIGS}
    same, total, discriminating = 0, 0, []
    for case_dir in sorted(p for p in iteration.iterdir() if (p / "eval_metadata.json").exists()):
        g = {c: load(case_dir / c / "grading.json", {}).get("expectations", []) for c in CONFIGS}
        per_case[case_dir.name] = {c: (sum(e["passed"] for e in g[c]), len(g[c])) for c in CONFIGS}
        for c in CONFIGS:
            t = load(case_dir / c / "timing.json", None)
            if t:
                timing[c]["tokens"].append(t["total_tokens"])
                timing[c]["seconds"].append(t["total_duration_seconds"])
        for w, b in zip(g["with_skill"], g["without_skill"]):
            kind = "citation" if CITATION.search(w["text"]) else "design"
            for c, e in (("with_skill", w), ("without_skill", b)):
                buckets[kind][c][0] += e["passed"]
                buckets[kind][c][1] += 1
            total += 1
            if w["passed"] == b["passed"]:
                same += 1
            else:
                discriminating.append((case_dir.name, kind, w["passed"], b["passed"], w["text"]))

    print("| Case | With skill | Without | Delta |\n|---|---|---|---|")
    for case, r in per_case.items():
        (wp, wt), (bp, bt) = r["with_skill"], r["without_skill"]
        delta = round(100 * (wp / wt - bp / bt)) if wt and bt else 0
        print(f"| {case} | {wp}/{wt} | {bp}/{bt} | {delta:+d} |")
    print()
    for kind, b in buckets.items():
        (wp, wt), (bp, bt) = b["with_skill"], b["without_skill"]
        print(f"{kind} assertions: with skill {wp}/{wt}, without {bp}/{bt}")
    print(f"non-discriminating: {same} of {total} assertion pairs give the same result in both configurations")
    for case, kind, w, b, text in discriminating:
        print(f"  discriminates ({kind}): {case}: with={'PASS' if w else 'FAIL'} without={'PASS' if b else 'FAIL'}: {text[:90]}")
    print()
    for c in CONFIGS:
        tk, sec = timing[c]["tokens"], timing[c]["seconds"]
        if tk:
            print(f"{c}: tokens mean {statistics.mean(tk):,.0f}; time mean {statistics.mean(sec):.1f} s, "
                  f"median {statistics.median(sec):.1f} s ({len(tk)} runs)")


def load(path, default):
    return json.loads(path.read_text()) if path.exists() else default


def main():
    p = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    sub = p.add_subparsers(dest="command", required=True)
    s = sub.add_parser("scaffold"); s.add_argument("iteration"); s.add_argument("--cases"); s.add_argument("--force", action="store_true")
    s = sub.add_parser("timing"); s.add_argument("run"); s.add_argument("total_tokens"); s.add_argument("duration_ms")
    s = sub.add_parser("grade"); s.add_argument("iteration"); s.add_argument("--force", action="store_true")
    s = sub.add_parser("grader-prompts"); s.add_argument("iteration"); s.add_argument("--grader-guide")
    for name in ("merge", "clean", "summary"):
        sub.add_parser(name).add_argument("iteration")
    a = p.parse_args()
    {"scaffold": cmd_scaffold, "timing": cmd_timing, "grade": cmd_grade, "grader-prompts": cmd_grader_prompts,
     "merge": cmd_merge, "clean": cmd_clean, "summary": cmd_summary}[a.command](a)


if __name__ == "__main__":
    main()
