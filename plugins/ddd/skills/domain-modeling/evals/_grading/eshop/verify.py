#!/usr/bin/env python3
"""Grade an eShop quantity change in disposable clones of the pinned checkout."""

import argparse
import difflib
import json
import os
from pathlib import Path
import shlex
import shutil
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET

PIN = "f75cb1d7f56b6a65dbe0eb578a3e8317a542d6bd"
ORDERING_UNIT_TESTS = "tests/Ordering.UnitTests/Ordering.UnitTests.csproj"
EXPECTED_UPSTREAM_COUNT = 42
ALLOWED = {
    b"src/Ordering.Domain/AggregatesModel/OrderAggregate/Order.cs",
    b"src/Ordering.Domain/AggregatesModel/OrderAggregate/OrderItem.cs",
}
EXPECTED_PROBES = {
    f"{path}-{units}{discount}"
    for units in ("zero", "negative", "int-min")
    for path, discount in (
        ("new", ""), ("direct", ""), ("merge", "-lower-discount"), ("merge", "-higher-discount")
    )
} | {"positive-merge", "positive-direct", "merge-invalid-discount"}
BASELINE_FAILURES = {
    "direct-zero": "no exception",
    "merge-zero-lower-discount": "no exception",
    "merge-zero-higher-discount": "no exception; state changed",
    "merge-negative-higher-discount": "state changed",
    "merge-int-min-higher-discount": "state changed",
}
PROBE_PROJECT = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../src/Ordering.Domain/Ordering.Domain.csproj" />
  </ItemGroup>
</Project>
"""


class VerificationError(Exception):
    pass


def git(tree, *args, patch=None):
    result = subprocess.run(
        ["git", "-c", "core.fileMode=true", *args],
        cwd=tree,
        input=patch,
        stdout=subprocess.PIPE,
        stderr=subprocess.PIPE,
        timeout=60,
    )
    if result.returncode != 0:
        raise VerificationError(
            f"git {' '.join(args)} in {tree} exited {result.returncode}\n"
            f"{result.stdout.decode(errors='replace')}{result.stderr.decode(errors='replace')}"
        )
    return result.stdout


def require_pinned_root(tree):
    if Path(os.fsdecode(git(tree, "rev-parse", "--show-toplevel").strip())).resolve() != tree:
        raise VerificationError(f"{tree} must be the root of the eShop checkout")
    if git(tree, "rev-parse", "HEAD").decode().strip() != PIN:
        raise VerificationError(f"{tree} must have HEAD at {PIN}")


def require_clean_baseline(tree):
    require_pinned_root(tree)
    if git(tree, "status", "--porcelain=v1", "-z", "--untracked-files=all"):
        raise VerificationError(f"The pinned baseline must be clean: {tree}")


def changed_paths(tree, *revisions):
    raw = git(tree, "diff", "--no-ext-diff", "--no-textconv", "--no-renames", "--raw", "-z", *revisions)
    if not raw:
        return set()
    if not raw.endswith(b"\0"):
        raise VerificationError("Incomplete git diff output")

    fields = raw[:-1].split(b"\0")
    if len(fields) % 2:
        raise VerificationError("Unexpected git diff format")

    changed = set()
    for metadata, path in zip(fields[::2], fields[1::2]):
        old_mode, new_mode, _, _, status = metadata.split()
        if path not in ALLOWED or (old_mode, new_mode, status) != (b":100644", b"100644", b"M"):
            raise VerificationError(f"Disallowed change: {os.fsdecode(path)!r} ({metadata.decode()})")
        changed.add(path)
    return changed


def checked_patch(tree, *, show_paths=True):
    require_pinned_root(tree)
    if any(entry[:1] != b"H" for entry in git(tree, "ls-files", "-v", "-z").split(b"\0") if entry):
        raise VerificationError("The candidate index must include all tracked files without special flags")
    untracked = git(tree, "ls-files", "--others", "--exclude-standard", "-z")
    if untracked:
        first_file = os.fsdecode(untracked.split(b"\0", 1)[0])
        raise VerificationError(f"Candidate contains untracked files, including {first_file!r}")

    changed_paths(tree, "--cached", PIN)
    changed_paths(tree)
    paths = changed_paths(tree, PIN)
    if not paths:
        raise VerificationError("The candidate has no effective change from the pin")
    git(tree, "diff", "--no-ext-diff", "--check", PIN)
    if show_paths:
        print("Allowlisted changes:", flush=True)
        for path in sorted(paths):
            print(f"  {os.fsdecode(path)}", flush=True)
    return git(
        tree, "diff", "--no-ext-diff", "--no-textconv", "--no-renames", "--binary", "--full-index",
        "--src-prefix=a/", "--dst-prefix=b/", PIN,
    )


def dotnet(tree, *args):
    command = ["dotnet", *args]
    print(f"[{tree.name}] $ {shlex.join(command)}", flush=True)
    result = subprocess.run(
        command,
        cwd=tree,
        env={
            **os.environ,
            "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
            "DOTNET_NOLOGO": "1",
        },
        stdout=subprocess.PIPE,
        stderr=subprocess.STDOUT,
        encoding="utf-8",
        errors="replace",
        timeout=600,
    )
    return result


def upstream_tests(tree, evidence):
    result = dotnet(
        tree, "test", "--project", ORDERING_UNIT_TESTS, "--minimum-expected-tests",
        str(EXPECTED_UPSTREAM_COUNT), "--no-ansi", "--results-directory", str(evidence),
        "--report-trx", "--report-trx-filename", "ordering.trx",
    )
    print(result.stdout.rstrip(), flush=True)
    if result.returncode != 0:
        raise VerificationError(f"{tree.name} Ordering.UnitTests exited {result.returncode}")

    rows = ET.parse(evidence / "ordering.trx").findall("./{*}Results/{*}UnitTestResult")
    if len(rows) != EXPECTED_UPSTREAM_COUNT or any(row.get("outcome") != "Passed" for row in rows):
        raise VerificationError(f"{tree.name} TRX must report exactly {EXPECTED_UPSTREAM_COUNT} passed tests")
    return sorted(row.attrib["testName"] for row in rows)


def quantity_probes(tree, expected_failures):
    probe_dir = tree / "grading-probes"
    probe_dir.mkdir()
    shutil.copyfile(Path(__file__).with_name("QuantityProbes.cs"), probe_dir / "QuantityProbes.cs")
    project = probe_dir / "QuantityProbes.csproj"
    project.write_text(PROBE_PROJECT, encoding="utf-8")

    result = dotnet(tree, "run", "--project", str(project.relative_to(tree)), "--no-launch-profile")
    prefix = "QUANTITY_PROBES "
    reports = [line[len(prefix):] for line in result.stdout.splitlines() if line.startswith(prefix)]
    if len(reports) != 1:
        print(result.stdout.rstrip(), flush=True)
        raise VerificationError(f"{tree.name} produced no unique probe report (exit {result.returncode})")

    report = json.loads(reports[0])
    checks = report["Checks"]
    failures = {name: failure for name, failure in checks.items() if failure is not None}
    expected_exit = 1 if expected_failures else 0
    if set(checks) != EXPECTED_PROBES or failures != expected_failures or result.returncode != expected_exit:
        print(json.dumps(checks, indent=2), flush=True)
        raise VerificationError(f"{tree.name} did not produce the expected probe results (exit {result.returncode})")

    for name, failure in failures.items():
        print(f"  {name}: {failure}", flush=True)
    print(f"  {len(checks) - len(failures)} passed, {len(failures)} expected failures", flush=True)

    api = report["Api"]
    if not isinstance(api, list) or not api or not all(isinstance(line, str) for line in api):
        raise VerificationError(f"{tree.name} produced no public API snapshot")
    return api


def verify(baseline_source, candidate_source, scratch, patch_out):
    require_clean_baseline(baseline_source)
    patch = checked_patch(candidate_source)
    if patch_out:
        with patch_out.open("xb") as file:
            file.write(patch)

    with tempfile.TemporaryDirectory(prefix="eshop-grade-", dir=scratch) as temp:
        temp = Path(temp).resolve()
        baseline = temp / "baseline"
        candidate = temp / "candidate"
        for tree in (baseline, candidate):
            git(temp, "clone", "--quiet", "--no-checkout", "--no-hardlinks", str(baseline_source), str(tree))
            git(tree, "checkout", "--quiet", "--detach", PIN)
            require_clean_baseline(tree)

        git(candidate, "apply", "--check", "--index", "-", patch=patch)
        git(candidate, "apply", "--index", "-", patch=patch)
        if checked_patch(candidate, show_paths=False) != patch:
            raise VerificationError("The applied patch differs from the verified candidate diff")

        sdk = dotnet(baseline, "--version")
        print(sdk.stdout.rstrip(), flush=True)
        if sdk.returncode != 0:
            raise VerificationError("The .NET SDK specified by global.json is unavailable")

        original_tests = upstream_tests(baseline, temp / "baseline-results")
        original_api = quantity_probes(baseline, BASELINE_FAILURES)
        if upstream_tests(candidate, temp / "candidate-results") != original_tests:
            raise VerificationError("Candidate did not run the same Ordering.UnitTests as the baseline")

        candidate_api = quantity_probes(candidate, {})
        if candidate_api != original_api:
            print("\n".join(difflib.unified_diff(
                original_api, candidate_api, fromfile="baseline API", tofile="candidate API", lineterm=""
            )), flush=True)
            raise VerificationError("The candidate changed the public or protected API")

    print(f"PASS: {PIN}, {EXPECTED_UPSTREAM_COUNT} upstream tests per revision, {len(EXPECTED_PROBES)} candidate probes")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("baseline", type=Path, help="clean eShop checkout with HEAD at the pin")
    parser.add_argument("candidate", type=Path, help="eShop checkout whose changes are relative to the pinned HEAD")
    parser.add_argument("--scratch", type=Path, help="existing parent directory for disposable clones")
    parser.add_argument("--patch-out", type=Path, help="write the checked candidate diff to a new file")
    args = parser.parse_args()
    try:
        verify(args.baseline.resolve(), args.candidate.resolve(), args.scratch, args.patch_out)
    except (VerificationError, OSError, ValueError, KeyError, TypeError, subprocess.TimeoutExpired, ET.ParseError) as error:
        print(f"FAIL: {error}", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
