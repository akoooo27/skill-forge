"""Stage one matched pair. Keep the grading directory out of both workspaces."""
import argparse
import json
from pathlib import Path
import shutil

here = Path(__file__).resolve().parent
skill = here.parents[1]
cases = {case["id"]: case for case in json.loads((here / "cases.json").read_text())}
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("case", choices=cases)
parser.add_argument("destination", type=Path)
args = parser.parse_args()
case = cases[args.case]
root = args.destination.resolve()
if root.is_relative_to(skill):
    parser.error("Use a fresh destination outside the skill")
root.mkdir(parents=True, exist_ok=False)
for arm in ("baseline", "candidate"):
    folder = root / arm
    project = folder / "project"
    if "fixture" in case:
        shutil.copytree(here.parent / case["fixture"], project,
                        ignore=shutil.ignore_patterns("bin", "obj"))
    else:
        project.mkdir(parents=True)
    (folder / "prompt.txt").write_text(case["prompt"] + "\n")
    if arm == "candidate":
        runtime = folder / ".agents" / "skills" / skill.name
        runtime.mkdir(parents=True)
        shutil.copyfile(skill / "SKILL.md", runtime / "SKILL.md")
        for subdir in ("agents", "references"):
            shutil.copytree(skill / subdir, runtime / subdir,
                            ignore=shutil.ignore_patterns("bin", "obj", "TestResults", "__pycache__"))
print("Prepared", args.case, case["mode"], "in", root)
