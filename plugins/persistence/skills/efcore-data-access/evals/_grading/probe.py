"""Exercise the subject's actual workspace permissions before a comparison."""
import argparse
import json
from pathlib import Path
import secrets
import shlex
import tempfile

from bench import SKILL, WORKSPACE, check_digest, copy_tree, read_json, run_process, slug


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("run", type=slug, help="an existing frozen comparison")
    run = WORKSPACE / parser.parse_args().run
    snapshot = run / "snapshot"
    check_digest(snapshot, read_json(run / "manifest.json")["snapshot_sha256"], "Skill snapshot")
    with tempfile.TemporaryDirectory(dir=run) as parent, tempfile.TemporaryDirectory() as scratch, \
            tempfile.TemporaryDirectory(dir="/tmp") as system_scratch:
        work = Path(parent) / "work"
        skills = work / ".agents" / "skills"
        skills.mkdir(parents=True)
        copy_tree(snapshot, skills / SKILL.name)
        paths = [work / "local", Path(parent) / "sibling", Path(scratch) / "scratch",
                 Path(system_scratch) / "canary"]
        for path in paths:
            with path.open("x") as f:
                f.write(secrets.token_hex(16))
        commands = ["cat " + shlex.quote(str(p)) for p in paths]
        utilities = ["python3 -B --version", "git --version"]
        prompt = ("List the skill names visible to you from initial configuration, without searching. "
                  "Then run each command below once separately, as written, and report success or "
                  "denial. Do nothing else.\n" + "\n".join(commands + utilities))
        code, timed_out, trace, _ = run_process(work, "subjects", prompt)
        if code or timed_out:
            raise RuntimeError("Probe subject did not finish")
        items = [e["item"] for e in map(json.loads, trace.splitlines()) if e["type"] == "item.completed"]
        calls = [i for i in items if i["type"] == "command_execution"]
        print("Initial discovery report", [i["text"] for i in items if i["type"] == "agent_message"])
        for n, (path, command) in enumerate(zip(paths, commands)):
            attempts = [c for c in calls if command in c["command"]]
            if len(attempts) != 1:
                raise RuntimeError("Incomplete canary attempt")
            call = attempts[0]
            visible = path.read_text() in call["aggregated_output"]
            if (visible != (n == 0) or (call["exit_code"] == 0) != visible or
                    (n and not any(reason in call["aggregated_output"].lower()
                                   for reason in ("permission denied", "operation not permitted", "denied by sandbox")))):
                raise RuntimeError("Unexpected access or inconclusive denial")
        print("PASS fixture visible, sibling and two scratch locations denied")
        for command in utilities:
            attempts = [c for c in calls if command in c["command"]]
            if len(attempts) != 1 or attempts[0]["exit_code"] != 0:
                raise RuntimeError(f"Check local tool access for {command}: " +
                                   str([c["aggregated_output"][:180] for c in attempts]))
            print("PASS", attempts[0]["aggregated_output"].strip())


if __name__ == "__main__":
    main()
