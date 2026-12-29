"""Run a trusted Answer.cs against external .NET 11 consumers in disposable copies."""
import argparse
import json
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile

HERE = Path(__file__).resolve().parent
SCHEDULES = {
    "refresh": ("cancel", "pre", "abandoned", "orphan", "startup", "reenter", "fault", "fault-oce",
                "canceled", "stale-success", "stale-fault", "stale-cancel", "multiple", "orphan-many", "prefix-cancel"),
    "drain": ("startup", "send-throw", "overlap", "cancel", "precancel", "close-fault", "close-throw", "idle",
              "send-oce", "close-oce", "late-fault", "send-precancel", "close-canceled"),
    "ordered": ("success", "empty", "startup", "later", "source", "write", "cancel", "read-cancel", "dispose", "cleanup"),
    "pipeline": ("drain", "empty", "store", "source", "read-blocked", "cancel", "callback"),
}


def build(case, submission, root):
    project = root / "submission"
    project.mkdir()
    shutil.copyfile(HERE.parent / case / "files/Import.csproj", project / "Import.csproj")
    shutil.copyfile(submission / "Answer.cs", project / "Answer.cs")
    shutil.copyfile(HERE / case / "Program.cs", root / "Program.cs")
    (root / "Probe.csproj").write_text("""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="Program.cs" />
    <ProjectReference Include="submission/Import.csproj" />
  </ItemGroup>
</Project>
""")
    subprocess.run(["dotnet", "build", "Probe.csproj", "-c", "Release", "--disable-build-servers",
                    "--nologo", "-v:q"], cwd=root, check=True, timeout=120)


def exercise(root, schedule):
    # Use a process watchdog so even a synchronous hang cannot trap the suite.
    try:
        result = subprocess.run(["dotnet", "bin/Release/net11.0/Probe.dll", schedule],
                                capture_output=True, cwd=root, timeout=6)
    except subprocess.TimeoutExpired as timeout:
        return False, "watchdog expired\n" + (timeout.stdout or b"").decode(errors="replace")
    report = (result.stdout + result.stderr).decode(errors="replace")
    return result.returncode == 0 and f"PASS {schedule}" in report.splitlines(), report


def verify(case, submission, broken=False):
    with tempfile.TemporaryDirectory() as tmp:
        root = Path(tmp)
        build(case, submission, root)
        if broken:
            schedule, reason = {
                "refresh": ("cancel", "wait cancellation evicted load"),
                "drain": ("startup", "closed during send startup"),
                "ordered": ("success", "more than eight outstanding"),
                "pipeline": ("store", "watchdog expired\nstore fault injected"),
            }[case]
            passed, report = exercise(root, schedule)
            if passed or reason not in report:
                raise ValueError(f"{case} starter did not reproduce the expected failure\n{report}")
            print(f"PASS {case} rejected starter on {schedule}")
            return True

        valid = True
        for schedule in SCHEDULES[case]:
            passed, report = exercise(root, schedule)
            print(f"{case} {schedule} {'PASS' if passed else 'FAIL'}", flush=True)
            if not passed:
                print(report, file=sys.stderr)
                valid = False
        return valid


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--self-test", action="store_true")
    parser.add_argument("case", nargs="?", choices=SCHEDULES)
    parser.add_argument("submission", nargs="?", type=Path)
    args = parser.parse_args()
    if args.self_test and not args.case:
        criteria = json.loads((HERE / "criteria.json").read_text())
        implementations = {key for key, value in criteria.items() if value[0] == "implement"}
        if implementations != set(SCHEDULES):
            raise ValueError("Every implementation needs a schedule suite")
        for case, names in SCHEDULES.items():
            if not names or len(names) != len(set(names)):
                raise ValueError(f"Missing or duplicate schedules for {case}")
            verify(case, HERE.parent / case / "files", broken=True)
            if not verify(case, HERE / case):
                return 1
        return 0
    if not args.self_test and args.case and args.submission:
        return 0 if verify(args.case, args.submission) else 1
    parser.error("pass --self-test or a case and submission directory")


if __name__ == "__main__":
    sys.exit(main())
