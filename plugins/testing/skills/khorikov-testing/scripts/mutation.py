#!/usr/bin/env python3
"""Self-reverting mutation runner for the khorikov-testing skill.

Applies ONE small fault to ONE production file, runs the targeted tests, records whether the
tests noticed (killed) or not (survived), and always writes the saved original bytes back.
It never calls git. Keep the log directory OUTSIDE the repository (a scratch/temp directory).

  mutation.py begin   --log DIR FILE [FILE ...]      record sha256 and save the original bytes of each file
  mutation.py run     --log DIR --file FILE --find TEXT --replace TEXT --note WHY -- TEST COMMAND...
                                                     apply, run the command, record the outcome, restore, verify
  mutation.py run     --confirm-fix ... -- COMMAND THAT RUNS THE FAILING TEST
                                                     same mechanics for a proposed FIX: the command must fail on the
                                                     unmodified code; outcome is "fix confirmed" if it passes with the
                                                     change in place. The change is still written back afterwards.
  mutation.py restore --log DIR                      write back every saved original (after an interrupted session)
  mutation.py verify  --log DIR                      re-hash every file; exit 1 if any differs from its original
  mutation.py report  --log DIR                      print the mutation table for the final report

Before the first mutation with a given test command, 'run' executes that command on the unmodified
code and refuses to continue unless it passes. Outcome is then decided by the exit code with the fault
in place: zero = survived; non-zero = killed, unless the output shows that the code no longer builds
(compiler/analyzer errors, a syntax or collection error), in which case the outcome is "did not compile".
Such a row proves nothing about the tests and is not counted: choose a fault that compiles and run again.
Build failures are recognized by pattern (see BUILD_FAILURE); for a toolchain it does not know, pass
--build-failure-pattern REGEX (a pattern that cannot match, such as 'a^', turns the detection off).
"""
import argparse
import hashlib
import json
import re
import subprocess
import sys
import time
from pathlib import Path


# Output that means "the mutated code did not build", as opposed to "a test failed".
BUILD_FAILURE = "|".join([
    r"\berror [A-Z]{1,8}\d{2,6}\b",                       # MSBuild, Roslyn and analyzers (CS1002, CA1062, S4487), tsc (TS2304)
    r"\bBuild FAILED\b", r"The build failed",              # dotnet build / dotnet run
    r"\b(?:SyntaxError|IndentationError|TabError)\b",      # Python, Node
    r"ERROR collecting", r"errors? during collection",     # pytest could not import a module
    r"COMPILATION ERROR", r"Compilation failed", r"compile\w* FAILED",   # Maven, Gradle
    r"\[build failed\]", r"\berror\[E\d{4}\]", r"could not compile",   # Go, Rust
])


def build_failure_line(output: str, pattern: str) -> str:
    """Return the first output line that shows a build failure, or '' if there is none."""
    regex = re.compile(pattern)
    for line in output.splitlines():
        found = regex.search(line)
        if found:
            return line[found.start():].strip()[:240]
    return ""


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def load(log_dir: Path) -> dict:
    state_file = log_dir / "mutation-log.json"
    if not state_file.exists():
        sys.exit(f"no log at {state_file}; run 'begin' first")
    return json.loads(state_file.read_text())


def save(log_dir: Path, state: dict) -> None:
    (log_dir / "mutation-log.json").write_text(json.dumps(state, indent=2))


def restore_file(log_dir: Path, entry: dict) -> None:
    target = Path(entry["path"])
    target.write_bytes((log_dir / entry["backup"]).read_bytes())
    if sha256(target) != entry["sha256"]:
        sys.exit(f"RESTORE FAILED for {target}: hash differs from the recorded original. Backup: {log_dir / entry['backup']}")


def cmd_begin(args) -> None:
    log_dir = Path(args.log).resolve()
    (log_dir / "originals").mkdir(parents=True, exist_ok=True)
    state_file = log_dir / "mutation-log.json"
    state = json.loads(state_file.read_text()) if state_file.exists() else {"files": {}, "mutations": []}
    for name in args.files:
        path = Path(name).resolve()
        if not path.is_file():
            sys.exit(f"not a file: {path}")
        key = str(path)
        if key in state["files"]:
            if sha256(path) != state["files"][key]["sha256"]:
                sys.exit(f"{path} differs from the original recorded earlier. Run 'restore' or investigate before continuing.")
            continue
        backup = f"originals/{len(state['files']):03d}-{path.name}"
        (log_dir / backup).write_bytes(path.read_bytes())
        state["files"][key] = {"path": key, "sha256": sha256(path), "backup": backup}
        print(f"recorded {path}  sha256={state['files'][key]['sha256']}")
    save(log_dir, state)


def cmd_run(args) -> None:
    log_dir = Path(args.log).resolve()
    state = load(log_dir)
    path = Path(args.file).resolve()
    entry = state["files"].get(str(path))
    if entry is None:
        sys.exit(f"{path} was not recorded; run 'begin' for it first")
    if sha256(path) != entry["sha256"]:
        sys.exit(f"{path} is not in its original state. Run 'restore' before the next mutation.")
    if not args.command:
        sys.exit("give the targeted test command after '--'")
    command_key = " ".join(args.command)
    if args.confirm_fix:
        # A proposed fix: the command must be RED on the unmodified code, otherwise there is nothing to confirm.
        clean = subprocess.run(args.command, capture_output=True, text=True, timeout=args.timeout)
        if clean.returncode == 0:
            sys.exit("--confirm-fix: the command already passes on the unmodified code; nothing to confirm. Nothing was changed.")
    elif command_key not in state.setdefault("green_commands", []):
        # A kill only means something if the same command passes on the unmodified code.
        clean = subprocess.run(args.command, capture_output=True, text=True, timeout=args.timeout)
        if clean.returncode != 0:
            print("\n".join((clean.stdout + clean.stderr).strip().splitlines()[-args.tail:]))
            sys.exit("The test command fails on the UNMODIFIED code, so a mutation result would be meaningless. "
                     "Fix the command (or get the targeted tests green) and run again. Nothing was changed.")
        state["green_commands"].append(command_key)
        save(log_dir, state)
    text = path.read_text()
    count = text.count(args.find)
    if count != 1:
        sys.exit(f"--find text occurs {count} times in {path}; it must occur exactly once (add surrounding context)")
    mutation = {
        "id": len(state["mutations"]) + 1, "file": str(path), "find": args.find, "replace": args.replace,
        "note": args.note, "command": " ".join(args.command), "status": "applied", "outcome": None,
    }
    state["mutations"].append(mutation)
    save(log_dir, state)  # logged as applied BEFORE the file changes, so an interrupted session can be restored
    tail = ""
    try:
        path.write_text(text.replace(args.find, args.replace))
        started = time.time()
        try:
            done = subprocess.run(args.command, capture_output=True, text=True, timeout=args.timeout)
            output = done.stdout + done.stderr
            broken = build_failure_line(output, args.build_failure_pattern) if done.returncode != 0 else ""
            if args.confirm_fix:
                mutation["outcome"] = "fix confirmed" if done.returncode == 0 else "fix not confirmed"
            elif done.returncode == 0:
                mutation["outcome"] = "survived"
            else:
                mutation["outcome"] = "did not compile" if broken else "killed"
            if broken:
                mutation["build_failure"] = broken
            mutation["exit_code"] = done.returncode
            tail = "\n".join(output.strip().splitlines()[-args.tail:])
        except subprocess.TimeoutExpired:
            mutation["outcome"] = "timeout"
        mutation["seconds"] = round(time.time() - started, 1)
    finally:
        restore_file(log_dir, entry)
        mutation["status"] = "restored"
        save(log_dir, state)
    print(f"mutation #{mutation['id']} [{mutation['note']}]: {str(mutation['outcome']).upper()}  (original restored, hash verified)")
    if mutation.get("build_failure"):
        print(f"The changed code did not build: {mutation['build_failure']}")
        if not args.confirm_fix:
            print("This is NOT a kill and is not counted. Choose a fault that compiles and run again.")
    if tail:
        print("--- last lines of the test command output ---")
        print(tail)


def cmd_restore(args) -> None:
    log_dir = Path(args.log).resolve()
    state = load(log_dir)
    for entry in state["files"].values():
        restore_file(log_dir, entry)
        print(f"restored {entry['path']}")
    for mutation in state["mutations"]:
        if mutation["status"] != "restored":
            mutation["status"] = "restored"
            mutation["outcome"] = mutation["outcome"] or "interrupted"
    save(log_dir, state)


def cmd_verify(args) -> None:
    log_dir = Path(args.log).resolve()
    state = load(log_dir)
    bad = [e["path"] for e in state["files"].values() if not Path(e["path"]).is_file() or sha256(Path(e["path"])) != e["sha256"]]
    pending = [m["id"] for m in state["mutations"] if m["status"] != "restored"]
    for entry in state["files"].values():
        print(f"{'DIFFERS' if entry['path'] in bad else 'ok     '}  {entry['path']}")
    if bad or pending:
        sys.exit(f"NOT CLEAN: differing files={bad} unrestored mutations={pending}. Run 'restore'.")
    print(f"all {len(state['files'])} production file(s) match their recorded originals")


def cmd_report(args) -> None:
    state = load(Path(args.log).resolve())
    print("| # | File | Fault injected | Outcome |")
    print("|---|---|---|---|")
    for m in state["mutations"]:
        print(f"| {m['id']} | {Path(m['file']).name} | {m['note']} | {m['outcome']} |")
    faults = [m for m in state["mutations"] if m["outcome"] in ("killed", "survived")]
    killed = sum(1 for m in faults if m["outcome"] == "killed")
    other = len(state["mutations"]) - len(faults)
    print(f"\n{killed} of {len(faults)} mutations killed." + (f" {other} other row(s) (did not compile, fix confirmations, timeouts, interrupted) are not counted." if other else ""))


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = parser.add_subparsers(dest="cmd", required=True)
    p = sub.add_parser("begin"); p.add_argument("--log", required=True); p.add_argument("files", nargs="+"); p.set_defaults(fn=cmd_begin)
    p = sub.add_parser("run"); p.add_argument("--log", required=True); p.add_argument("--file", required=True)
    p.add_argument("--find", required=True); p.add_argument("--replace", required=True); p.add_argument("--note", required=True)
    p.add_argument("--timeout", type=int, default=1200); p.add_argument("--tail", type=int, default=12)
    p.add_argument("--confirm-fix", action="store_true")
    p.add_argument("--build-failure-pattern", default=BUILD_FAILURE, metavar="REGEX")
    p.add_argument("command", nargs=argparse.REMAINDER); p.set_defaults(fn=cmd_run)
    for name, fn in (("restore", cmd_restore), ("verify", cmd_verify), ("report", cmd_report)):
        p = sub.add_parser(name); p.add_argument("--log", required=True); p.set_defaults(fn=fn)
    args = parser.parse_args()
    if getattr(args, "command", None) and args.command[0] == "--":
        args.command = args.command[1:]
    args.fn(args)


if __name__ == "__main__":
    main()
