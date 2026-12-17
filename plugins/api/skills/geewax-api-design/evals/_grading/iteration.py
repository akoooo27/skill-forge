#!/usr/bin/env python3
"""Bookkeeping for one benchmark iteration of the geewax-api-design evals (with the skill vs. without).

Each case runs twice, once as with_skill and once as without_skill. Your coding agent does the runs
and the LLM grading; this script prepares and collects around them.

  iteration.py scaffold <iteration-dir> [--cases a,b] [--force] [--work-root DIR]
      Copy the skill (minus evals/) to <iteration-dir>/../skill-snapshot-<name>/, write
      eval_metadata.json per case and a prompt.txt per run. Each run works in a neutral folder,
      <work-root>/<iteration>/rNN/, so that neither the case name nor the workspace path (which names
      the book) leaks into the run; runs.json maps rNN to <case>/<config>.
  iteration.py collect <iteration-dir>
      Copy each run's project and answer.md from its work folder into <case>/<config>/outputs/.
  iteration.py timing <run-dir> <total-tokens> <duration-ms>
      Save timing.json for a finished run (the numbers come from the agent's completion notice).
  iteration.py grade <iteration-dir> [--force]
      Run grade.py, the scripted assertions, on every run that has an answer.md.
  iteration.py grader-prompts <iteration-dir> [--grader-guide PATH]
      Write <case>/grader_prompt.txt covering the assertions grade.py does not script. One agent per
      prompt; it writes llm_grading.json into both run directories of the case.
  iteration.py merge <iteration-dir>
      Join script_grading.json and llm_grading.json into grading.json, in grader-file order.
  iteration.py clean <iteration-dir>
      Remove bin/ and obj/ from the run outputs (do it before building the static viewer).
  iteration.py summary <iteration-dir>
      Per-case pass counts, results by assertion kind (contract, restraint, citation),
      the assertions that discriminate, and token/time means.

README.md next to this file describes the whole loop. Standard library only; Python 3.9+.
"""
import argparse, json, pathlib, re, shutil, statistics, subprocess, sys

HERE = pathlib.Path(__file__).resolve().parent
EVALS = HERE.parent
SKILL = EVALS.parent
CONFIGS = ("with_skill", "without_skill")
WORK_ROOT = pathlib.Path("/tmp/api-eval-work")

sys.path.insert(0, str(HERE))
import grade  # noqa: E402  (grade.CHECKS says which assertions are scripted)

RUN_PROMPT = """You are a coding agent helping a user in their repository.
{skill_block}
The user's project is at: {project}
Treat that folder as the repository root. Make any file changes there.

Ground rules:
- Read nothing outside the project folder{and_skill}.
- You cannot ask the user anything. Where you would ask, pick a sensible assumption and say so.
- The .NET SDK is installed, and the NuGet packages these projects use are in the local cache;
  you may run `dotnet build`.
- When you finish, write your final reply to the user (what you would say in the chat) to {answer}

The user's message:

{prompt}
"""

SKILL_BLOCK = """
Skill: first read {skill_md} and follow it for this task. Its reference files sit in the
`references/` folder beside it; open them when the skill tells you to.
"""

GRADER_PROMPT = """You are grading eval runs. {guide}
There are no transcripts. Grade each run only from its outputs: `outputs/answer.md` (the reply to the
user) and `outputs/project/` (the project after the run). The project before the run is at {fixture};
compare against it when an assertion is about what changed. Read nothing else in that evals folder.

Case: {case}
The user's message: {prompt}
What a good result looks like (context only; grade the assertions, not this text): {expected}

Assertions (grade exactly these, word for word):
{assertions}

Runs (grade each on its own; do not compare them):
{runs}

Rules for judging:
- PASS needs concrete evidence in the outputs; quote it. A claim the code contradicts is a FAIL.
- "Does not require X" passes when X is absent or offered only as optional; it fails when X is
  presented as a fix the user should make.
- A citation counts only if it names the chapter (for example "ch. 21", "chapter 21", or "§21.3").

For each run directory write `llm_grading.json` there:
{{"expectations": [{{"text": "<assertion verbatim>", "passed": true or false, "evidence": "<quote or concrete observation>"}}], "eval_feedback": {{"suggestions": [{{"assertion": "...", "reason": "..."}}], "overall": "..."}}}}
Use eval_feedback for assertions that look too easy, too strict or ambiguous. Change no other file.
Reply with one line per run: the pass count and the reason for each failure.
"""


# ---------- reading the case folders ----------

def cases(selected=None):
    found = sorted(p for p in EVALS.iterdir() if p.is_dir() and (p / "case.yaml").exists())
    if selected:
        unknown = set(selected) - {p.name for p in found}
        if unknown:
            sys.exit("unknown case(s): " + ", ".join(sorted(unknown)))
        found = [p for p in found if p.name in set(selected)]
    return found


def case_prompt(case):
    """prompt.md: a settings block between --- lines, then the user's message, then an Input files line."""
    body = (case / "prompt.md").read_text().split("---", 2)[2].strip()
    return re.split(r"\n\s*Input files:", body)[0].strip()


def expected_outcome(case):
    text = (case / "case.yaml").read_text()
    m = re.search(r"^expected_outcome:\s*[|>]-?\s*\n((?:[ \t]+.*\n?)+)", text, re.M)
    if m:
        return " ".join(l.strip() for l in m.group(1).splitlines() if l.strip())
    m = re.search(r"^expected_outcome:\s*(.+)$", text, re.M)
    return m.group(1).strip().strip("\"'") if m else ""


def graders(case):
    """[(slug, assertion text)] in file order; the slug is the file stem without its NN- prefix."""
    return [(re.sub(r"^\d+-", "", g.stem), g.read_text().split("---", 2)[2].strip())
            for g in sorted((case / "graders").glob("*.md"))]


def kind(slug):
    if slug.startswith("cites-") or slug in ("correct-chapters", "reserved-not-from-book"):
        return "citation"
    if slug.startswith(("no-", "keeps-")):
        return "restraint"
    return "contract"


def runs(iteration):
    for case_dir in sorted(p for p in iteration.iterdir() if (p / "eval_metadata.json").exists()):
        for cfg in CONFIGS:
            if (case_dir / cfg).is_dir():
                yield case_dir.name, cfg, case_dir / cfg


def load(path, default):
    return json.loads(path.read_text()) if path.exists() else default


# ---------- commands ----------

def cmd_scaffold(a):
    iteration = pathlib.Path(a.iteration).resolve()
    work = pathlib.Path(a.work_root).resolve() / iteration.name
    snapshot = iteration.parent / f"skill-snapshot-{iteration.name}" / SKILL.name
    if snapshot.exists():
        shutil.rmtree(snapshot)
    shutil.copytree(SKILL, snapshot, ignore=shutil.ignore_patterns("evals"))
    print(f"skill snapshot: {snapshot}")
    mapping = load(iteration / "runs.json", {}) if a.cases else {}
    n = len(mapping)
    for case in cases(a.cases.split(",") if a.cases else None):
        prompt, case_dir = case_prompt(case), iteration / case.name
        for cfg in CONFIGS:
            run = case_dir / cfg
            if run.exists():
                if not a.force:
                    sys.exit(f"{run} exists; pass --force to replace it")
                shutil.rmtree(run)
            (run / "outputs").mkdir(parents=True)
            rid = next((k for k, v in mapping.items() if v == f"{case.name}/{cfg}"), None)
            if rid is None:
                n += 1
                rid = f"r{n:02d}"
                mapping[rid] = f"{case.name}/{cfg}"
            project = work / rid / "project"
            if project.parent.exists():
                shutil.rmtree(project.parent)
            project.mkdir(parents=True)
            subprocess.run(["bash", str(case / "place-files.sh")], cwd=project, check=True)
            skilled = cfg == "with_skill"
            (run / "prompt.txt").write_text(RUN_PROMPT.format(
                skill_block=SKILL_BLOCK.format(skill_md=snapshot / "SKILL.md") if skilled else "",
                project=project,
                and_skill=f" and the skill folder {snapshot}" if skilled else "",
                answer=project.parent / "answer.md",
                prompt=prompt))
        meta = {"eval_name": case.name, "prompt": prompt, "assertions": [t for _, t in graders(case)]}
        (case_dir / "eval_metadata.json").write_text(json.dumps(meta, indent=2))
        print(f"{case.name}: {len(meta['assertions'])} assertions")
    (iteration / "runs.json").write_text(json.dumps(mapping, indent=2))
    print(f"work folders: {work}")
    print("Next: give every <case>/<config>/prompt.txt to an agent, all runs at the same time; then `collect`.")


def cmd_collect(a):
    iteration = pathlib.Path(a.iteration).resolve()
    work = pathlib.Path(a.work_root).resolve() / iteration.name
    for rid, target in load(iteration / "runs.json", {}).items():
        src, out = work / rid, iteration / target / "outputs"
        if not (src / "answer.md").exists():
            print(f"{rid} ({target}): no answer.md yet")
            continue
        if (out / "project").exists():
            shutil.rmtree(out / "project")
        shutil.copytree(src / "project", out / "project", ignore=shutil.ignore_patterns("bin", "obj"))
        shutil.copy(src / "answer.md", out / "answer.md")
        print(f"{rid} -> {target}")


def cmd_timing(a):
    run, ms = pathlib.Path(a.run), int(a.duration_ms)
    (run / "timing.json").write_text(json.dumps(
        {"total_tokens": int(a.total_tokens), "duration_ms": ms, "total_duration_seconds": round(ms / 1000, 1)},
        indent=2))
    print(f"saved {run / 'timing.json'}")


def cmd_grade(a):
    iteration = pathlib.Path(a.iteration).resolve()
    for case, cfg, run in runs(iteration):
        if not (run / "outputs" / "answer.md").exists():
            print(f"skip {case}/{cfg}: no answer.md")
            continue
        if (run / "script_grading.json").exists() and not a.force:
            continue
        print(f"=== {case} / {cfg}", flush=True)
        subprocess.run([sys.executable, str(HERE / "grade.py"), str(EVALS), case, str(run)], check=False)


def cmd_grader_prompts(a):
    iteration = pathlib.Path(a.iteration).resolve()
    guide = (f"First read {pathlib.Path(a.grader_guide).resolve()} for how to grade." if a.grader_guide else
             "Be strict and cite evidence.")
    for case_dir in sorted(p for p in iteration.iterdir() if (p / "eval_metadata.json").exists()):
        case = EVALS / case_dir.name
        scripted = grade.CHECKS.get(case.name, {})
        assertions = [t for slug, t in graders(case) if slug not in scripted]
        if not assertions:
            continue
        (case_dir / "grader_prompt.txt").write_text(GRADER_PROMPT.format(
            guide=guide, fixture=case / "files", case=case.name, prompt=case_prompt(case),
            expected=expected_outcome(case),
            assertions="\n".join(f"{i}. {t}" for i, t in enumerate(assertions, 1)),
            runs="\n".join(f"- {case_dir / cfg}" for cfg in CONFIGS)))
        print(f"{case.name}: {len(assertions)} LLM assertion(s)")


def cmd_merge(a):
    iteration = pathlib.Path(a.iteration).resolve()
    missing = 0
    for case, cfg, run in runs(iteration):
        found = {e["text"].strip(): e for e in load(run / "llm_grading.json", {}).get("expectations", [])}
        found.update({e["text"].strip(): e for e in load(run / "script_grading.json", [])})
        expectations = []
        for _, text in graders(EVALS / case):
            e = found.get(text) or next((v for k, v in found.items() if k[:50] == text[:50]), None)
            if e is None:
                print(f"MISSING {case}/{cfg}: {text[:70]}")
                missing += 1
                continue
            expectations.append({"text": text, "passed": bool(e["passed"]), "evidence": e.get("evidence", "")})
        passed, total = sum(e["passed"] for e in expectations), len(expectations)
        (run / "grading.json").write_text(json.dumps({"expectations": expectations, "summary": {
            "passed": passed, "failed": total - passed, "total": total,
            "pass_rate": round(passed / total, 4) if total else 0}}, indent=2))
        print(f"{case:40s} {cfg:14s} {passed}/{total}")
    if missing:
        sys.exit(f"{missing} assertion(s) have no grade; run `grade` and the grader prompts first")


def cmd_clean(a):
    removed = 0
    for _, _, run in runs(pathlib.Path(a.iteration).resolve()):
        for d in sorted((run / "outputs").rglob("*"), reverse=True):
            if d.is_dir() and d.name in ("bin", "obj"):
                shutil.rmtree(d)
                removed += 1
    print(f"removed {removed} bin/obj folder(s)")


def cmd_summary(a):
    iteration = pathlib.Path(a.iteration).resolve()
    rows, by_kind = [], {k: {c: [0, 0] for c in CONFIGS} for k in ("contract", "restraint", "citation")}
    timing = {c: {"tokens": [], "seconds": []} for c in CONFIGS}
    same = total = 0
    flips = []
    for case_dir in sorted(p for p in iteration.iterdir() if (p / "eval_metadata.json").exists()):
        g = {c: load(case_dir / c / "grading.json", {}).get("expectations", []) for c in CONFIGS}
        rows.append((case_dir.name, {c: (sum(e["passed"] for e in g[c]), len(g[c])) for c in CONFIGS}))
        for c in CONFIGS:
            t = load(case_dir / c / "timing.json", None)
            if t:
                timing[c]["tokens"].append(t["total_tokens"])
                timing[c]["seconds"].append(t["total_duration_seconds"])
        slugs = [s for s, _ in graders(EVALS / case_dir.name)]
        for slug, w, b in zip(slugs, g["with_skill"], g["without_skill"]):
            k = kind(slug)
            for c, e in (("with_skill", w), ("without_skill", b)):
                by_kind[k][c][0] += e["passed"]
                by_kind[k][c][1] += 1
            total += 1
            if w["passed"] == b["passed"]:
                same += 1
            else:
                flips.append((case_dir.name, slug, w["passed"], b["passed"]))
    print("| Case | With skill | Without | Delta (pts) |\n|---|---|---|---|")
    for name, r in rows:
        (wp, wt), (bp, bt) = r["with_skill"], r["without_skill"]
        delta = round(100 * (wp / wt - bp / bt)) if wt and bt else 0
        print(f"| {name} | {wp}/{wt} | {bp}/{bt} | {delta:+d} |")
    print()
    for k, b in by_kind.items():
        (wp, wt), (bp, bt) = b["with_skill"], b["without_skill"]
        print(f"{k:9s} assertions: with skill {wp}/{wt}, without {bp}/{bt}")
    print(f"same result in both configurations: {same} of {total} assertions")
    for name, slug, w, b in flips:
        print(f"  differs: {name}/{slug}: with={'PASS' if w else 'FAIL'} without={'PASS' if b else 'FAIL'}")
    print()
    for c in CONFIGS:
        tk, sec = timing[c]["tokens"], timing[c]["seconds"]
        if tk:
            print(f"{c}: mean tokens {statistics.mean(tk):,.0f}; mean time {statistics.mean(sec):.0f} s; "
                  f"median {statistics.median(sec):.0f} s ({len(tk)} runs)")


def main():
    p = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    sub = p.add_subparsers(dest="command", required=True)
    s = sub.add_parser("scaffold"); s.add_argument("iteration"); s.add_argument("--cases"); s.add_argument("--force", action="store_true")
    s.add_argument("--work-root", default=str(WORK_ROOT))
    s = sub.add_parser("collect"); s.add_argument("iteration"); s.add_argument("--work-root", default=str(WORK_ROOT))
    s = sub.add_parser("timing"); s.add_argument("run"); s.add_argument("total_tokens"); s.add_argument("duration_ms")
    s = sub.add_parser("grade"); s.add_argument("iteration"); s.add_argument("--force", action="store_true")
    s = sub.add_parser("grader-prompts"); s.add_argument("iteration"); s.add_argument("--grader-guide")
    for name in ("merge", "clean", "summary"):
        sub.add_parser(name).add_argument("iteration")
    a = p.parse_args()
    {"scaffold": cmd_scaffold, "collect": cmd_collect, "timing": cmd_timing, "grade": cmd_grade, "grader-prompts": cmd_grader_prompts,
     "merge": cmd_merge, "clean": cmd_clean, "summary": cmd_summary}[a.command](a)


if __name__ == "__main__":
    main()
