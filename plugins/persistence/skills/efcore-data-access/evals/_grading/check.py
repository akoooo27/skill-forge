#!/usr/bin/env python3
"""Build and exercise submitted EF Core code with the trusted SQLite fixture."""

import argparse
import json
from pathlib import Path
import shutil
import subprocess
import tempfile


EVALS = Path(__file__).resolve().parents[1]
CASES = tuple(sorted(path.parents[1].name for path in EVALS.glob("*/graders/mutations.json")))


def run(command, work, timeout):
    try:
        result = subprocess.run(
            command, cwd=work, capture_output=True, text=True, timeout=timeout
        )
    except subprocess.TimeoutExpired:
        return False, f"{command[0]} timed out after {timeout} seconds."
    except OSError as error:
        return False, str(error)
    return result.returncode == 0, (result.stdout + result.stderr).strip()


def grade(case, target, implementation):
    with tempfile.TemporaryDirectory(prefix="efcore-grade-") as directory:
        work = Path(directory)
        for source in (case / "files").iterdir():
            if source.is_file() and source.name not in ("Program.cs", target):
                shutil.copyfile(source, work / source.name)
        (work / target).write_bytes(implementation)
        shutil.copyfile(case / "graders" / "HiddenTests.cs", work / "Program.cs")

        built, output = run(
            ["dotnet", "build", "App.csproj", "--nologo", "-v:q", "-c", "Release"], work, 120
        )
        if not built:
            return False, "build", output

        passed, output = run(["dotnet", "bin/Release/net11.0/App.dll"], work, 30)
        return passed, "behavior", output


def self_test(case, target):
    graders = case / "graders"
    tests = json.loads((graders / "mutations.json").read_text(encoding="utf-8"))
    cases = {
        name: (case / directory / filename).read_bytes()
        for name, directory, filename in [
            ("starter", "files", target),
            ("reference", "graders", "Reference.cs"),
        ]
    }
    checks = [("starter", cases["starter"], tests["starter"]), ("reference", cases["reference"], None)]
    for mutation in tests["mutants"]:
        source = cases[mutation["base"]].decode("utf-8")
        for old, new in mutation["replace"]:
            if source.count(old) != 1:
                raise ValueError(f"Mutation {mutation['name']!r} expected a unique source fragment.")
            source = source.replace(old, new)
        checks.append((mutation["name"], source.encode("utf-8"), mutation["failure"]))

    success = True
    for name, implementation, failure in checks:
        passed, stage, output = grade(case, target, implementation)
        expected = passed if failure is None else not passed and stage == "behavior" and failure in output
        print(f"{'PASS' if expected else 'FAIL'} {case.name} {name}", flush=True)
        if not expected:
            print(output, flush=True)
            success = False
    return success


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--self-test", action="store_true", help="check starters, repairs and mutants")
    parser.add_argument("case", nargs="?", choices=CASES)
    parser.add_argument("candidate", nargs="?", type=Path, help="candidate directory or replacement C# file")
    args = parser.parse_args()
    if args.self_test and args.candidate is not None:
        parser.error("--self-test does not take a candidate")
    if not args.self_test and (args.case is None or args.candidate is None):
        parser.error("grading requires a case and candidate")

    outcomes = []
    for name in ([args.case] if args.case else CASES):
        case = EVALS / name
        metadata = json.loads((case / "case.yaml").read_text(encoding="utf-8"))
        target = metadata["grader"]["target"]
        if args.self_test:
            outcomes.append(self_test(case, target))
            continue

        candidate = args.candidate
        if candidate.is_dir():
            candidate = candidate / target
        if not candidate.is_file():
            parser.error(f"candidate source is missing: {candidate}")

        passed, stage, output = grade(case, target, candidate.read_bytes())
        print(f"{'PASS' if passed else 'FAIL'} {name} ({stage})")
        if output:
            print(output)
        outcomes.append(passed)

    return 0 if all(outcomes) else 1


if __name__ == "__main__":
    raise SystemExit(main())
