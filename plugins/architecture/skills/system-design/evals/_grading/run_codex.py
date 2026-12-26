"""Optional local Codex CLI adapter. Run only after testing read isolation on the host."""
import argparse
import concurrent.futures
import json
import os
from pathlib import Path
import random
import shutil
import subprocess
import sys
import tempfile
import time

from iteration import ASTRA_ROUNDS, digest, load, save


def command(cwd, model, effort):
    # Restrict shell reads to runtime paths plus one independent input directory.
    paths = [":minimal", str(cwd)]
    if sys.platform == "darwin":
        paths.append("/opt/homebrew")
    fs = ", ".join(f'{json.dumps(p)}="read"' for p in paths)
    return ["codex", "exec", "--ignore-user-config", "--disable", "apps", "--disable", "plugins",
            "--disable", "shell_snapshot", "--no-read-memories", "--no-subagents", "--ephemeral",
            "--skip-git-repo-check", "--web-search", "disabled", "-c", 'approval_policy="never"',
            "-c", 'default_permissions="bench"', "-c", "permissions.bench.filesystem={" + fs + "}",
            "-c", "permissions.bench.network.enabled=false", "--json", "-m", model, "--effort", effort, "-"]


def execute(item):
    run, role, snapshot, model, effort = item
    grading = role == "judge"
    prompt = run / ("grader_prompt.txt" if grading else "prompt.txt")
    answer = run / ("llm_grading.json" if grading else "outputs/answer.md")
    timing = run / ("grader_timing.json" if grading else "timing.json")
    if answer.exists() and timing.exists():
        return
    with tempfile.TemporaryDirectory(prefix="case-") as folder:
        cwd = Path(folder).resolve()
        if not grading:
            shutil.copytree(run / "outputs/project", cwd, dirs_exist_ok=True)
        if role == "with_skill":
            shutil.copytree(snapshot, cwd / ".agents/skills/system-design")
        started = time.time()
        args = command(cwd, model, effort)
        result = subprocess.run(args, cwd=cwd, input=prompt.read_bytes(), capture_output=True, timeout=300,
                                env={k: v for k, v in os.environ.items() if k not in ("PYTHONPATH", "TIKTOKEN_CACHE_DIR", "PWD", "OLDPWD")})
        elapsed = round((time.time() - started) * 1000)
        log = run / ("grader.jsonl" if grading else "trace.jsonl")
        log.write_bytes(result.stdout)
        log.with_suffix(".log").write_bytes(result.stderr)
        if result.returncode:
            raise RuntimeError(f"Execution failed. See {log}")
        events = [json.loads(line) for line in result.stdout.splitlines()]
        items = [e["item"] for e in events if e["type"] == "item.completed"]
        if grading and any(i["type"] != "agent_message" for i in items):
            raise ValueError(f"Judge used a tool. Inspect {log}")
        final = [i["text"] for i in items if i["type"] == "agent_message" and i.get("phase") != "commentary"][-1]
        usage = [e["usage"] for e in events if e["type"] == "turn.completed"][-1]
        save(timing, dict(usage, model=model, effort=effort, duration_ms=elapsed, started=started))
        if grading:
            save(answer, json.loads(final.strip().removeprefix('\x60\x60\x60json').removesuffix('\x60\x60\x60')))
        else:
            answer.write_text(final + "\n")
        print(f"{role} {run.name if grading else run.parent.name} {elapsed} ms", flush=True)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=("answer", "judge"))
    parser.add_argument("root", type=Path)
    parser.add_argument("--jobs", type=int, default=3)
    args = parser.parse_args()
    root = args.root.resolve()
    manifest = load(root / "manifest.json")
    snapshot = root / "snapshot"
    if digest(snapshot) != manifest["snapshot"]:
        raise ValueError("Snapshot changed")
    settings = ("gpt-6.2-sol", "medium")
    jobs = []
    for slug in manifest["cases"]:
        if args.action == "judge":
            jobs.append((root / slug, "judge", snapshot, *settings))
        else:
            if manifest["round"] in ASTRA_ROUNDS:
                settings = ("gpt-6.3-astra", "high")
            for role in manifest["configs"]:
                jobs.append((root / slug / role, role, snapshot, *settings))
    random.SystemRandom().shuffle(jobs)
    with concurrent.futures.ThreadPoolExecutor(args.jobs) as pool:
        list(pool.map(execute, jobs))


if __name__ == "__main__":
    main()
