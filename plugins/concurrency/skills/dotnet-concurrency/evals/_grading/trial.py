"""Optional macOS Codex trials. See README before running. Uses model quota."""
import json
import os
import random
import shutil
import subprocess
import sys
import tempfile
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

HERE = Path(__file__).resolve().parent
SKILL = HERE.parents[1]
HOME = Path(os.environ.get("CODEX_HOME", Path.home() / ".codex")).resolve()
CACHE = Path.home() / ".cache"
MODEL, EFFORT, LIMIT = "gpt-6.2-sol", "medium", 360


def require(condition, error):
    if not condition:
        raise ValueError(error)


def save(path, data):
    path.write_text(json.dumps(data, indent=2) + "\n")


def files(folder):
    paths = sorted(folder.rglob("*"))
    require(not any(p.is_symlink() for p in paths), "Unexpected symlink")
    return {str(p.relative_to(folder)): p.read_bytes() for p in paths
            if p.is_file() and not {"bin", "obj", ".runner"}.intersection(p.relative_to(folder).parts)}


def run(root, job):
    name, arm, prompt = job
    out = root / name / arm
    out.mkdir(parents=True)
    with tempfile.TemporaryDirectory(dir=CACHE) as tmp:
        work = Path(tmp).resolve() / "project"
        work.mkdir()
        fixture = root / "inputs" / name / "files"
        if fixture.exists():
            shutil.copytree(fixture, work, dirs_exist_ok=True)
        before = files(work)
        home = work / ".runner"
        home.mkdir()
        guide = home / ".agents/skills" / SKILL.name
        neighbors = sorted((root / "neighbors").glob("*"))
        if arm != "baseline":
            shutil.copytree(root / "runtime", guide)
            for other in neighbors:
                shutil.copytree(other, guide.parent / other.name)

        # Named filesystem profile adapted from the performance evaluation.
        env = dict(PATH=os.environ["PATH"], HOME=str(home), TMPDIR=str(home) + "/", CODEX_HOME=str(HOME),
                   DOTNET_CLI_HOME=str(home), DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_NOLOGO="1",
                   DOTNET_CLI_USE_MSBUILD_SERVER="0", MSBUILDDISABLENODEREUSE="1", UseSharedCompilation="false")
        paths = {":minimal": "read", str(work): "write", "/private/tmp": "none",
                 str(Path(shutil.which("dotnet")).resolve().parent): "read",
                 "/Library/Developer/CommandLineTools": "read", "/opt/homebrew": "read"}
        rules = ",".join(json.dumps(k) + '="' + v + '"' for k, v in paths.items())
        profile = ["-c", "permissions.trial.filesystem={" + rules + "}", "-c", "permissions.trial.network.enabled=false"]
        (home / "ok").write_text("local")
        (work.parent / "private").write_text("sibling")
        deny = ["../private", str(HERE / "trial.py"), str(root / "settings.json")]
        test = subprocess.run(["codex", "sandbox", "-P", "trial", *profile, "--", "cat", ".runner/ok", *deny],
                              cwd=work, env=env, capture_output=True, text=True, timeout=30)
        require(test.returncode and test.stdout == "local" and test.stderr.lower().count("not permitted") >= len(deny), test)

        disabled = ",".join('{path=' + json.dumps(str(p)) + ',enabled=false}'
                            for p in (HOME / "skills").rglob("SKILL.md"))
        args = ["codex", "exec", "--ephemeral", "--no-subagents", "--no-read-memories", "--skip-git-repo-check",
                "--ignore-user-config", "--web-search", "disabled", "--json", "-m", MODEL, "--effort", EFFORT,
                "-c", "skills.config=[" + disabled + "]", "-c", 'approval_policy="never"',
                "-c", 'default_permissions="trial"', *profile]
        for feature in ("plugins", "apps", "hooks", "shell_snapshot", "remote_plugin"):
            args.extend(["--disable", feature])
        descriptions = json.loads((root / "settings.json").read_text())["descriptions"]
        args.extend(["--disable" if descriptions else "--enable", "omit_skill_descriptions"])
        if name != "catalog" and arm != "natural":
            instructions = ("If dotnet-concurrency is in the skill catalog, read its complete SKILL.md before solving. "
                            "Keep the final answer within 350 words. Omit references to skills and evaluation.")
            args.extend(["-c", "developer_instructions=" + json.dumps(instructions)])
        (out / "prompt.md").write_text(prompt)
        with (out / "trace.jsonl").open("w") as log, (out / "stderr").open("w") as err:
            subprocess.run([*args, "-"], input=prompt, cwd=work, env=env, stdout=log, stderr=err,
                           text=True, timeout=LIMIT, check=True)
        events = [json.loads(line) for line in (out / "trace.jsonl").read_text().splitlines()]
        require(events[-1]["type"] == "turn.completed", out)
        items = [e["item"] for e in events if e["type"] == "item.completed"]
        answer = [i["text"] for i in items if i["type"] == "agent_message" and i.get("phase") != "commentary"][-1]
        (out / "answer.md").write_text(answer)
        outputs = [i["aggregated_output"] for i in items if i["type"] == "command_execution" and i["exit_code"] == 0]
        entry = (root / "runtime/SKILL.md").read_text().strip()
        opened = any(entry in output for output in outputs)
        retrieved = [other.name for other in neighbors
                     if any((other / "SKILL.md").read_text().strip() in output for output in outputs)]
        if arm != "baseline":
            require(files(guide) == files(root / "runtime"), "Skill changed")
        after = files(work)
        changed = [f for f in sorted(before.keys() | after.keys()) if before.get(f) != after.get(f)]
        if "Answer.cs" in after:
            (out / "Answer.cs").write_bytes(after["Answer.cs"])
        save(out / "evidence.json", dict(full_entry=opened, neighbor_reads=retrieved,
                                         changed=changed, usage=events[-1]["usage"]))
        print(name, arm, opened, changed, flush=True)
        if name == "catalog":
            expected = [] if arm == "baseline" else [SKILL.name, *(p.name for p in neighbors)]
            require(sorted(json.loads(answer)) == sorted(expected), answer)
        elif arm != "natural":
            require(opened == (arm == "candidate"), f"Check retrieval in {out}")


def main(root, ids):
    root = root.expanduser().resolve()
    require(root.is_relative_to(CACHE.resolve()), "Choose an unused directory under ~/.cache")
    root.mkdir(parents=True)
    save(root / "settings.json", dict(model=MODEL, effort=EFFORT, timeout=LIMIT, descriptions="names" not in ids,
                                      cli=subprocess.check_output(["codex", "--version"], text=True).strip()))
    exclude = shutil.ignore_patterns("evals", "bin", "obj", "__pycache__")
    shutil.copytree(SKILL, root / "runtime", ignore=exclude)
    if {"neighbors", "names"}.intersection(ids):
        require(len(ids) == 1, "Run the competing catalog separately")
        for entry in SKILL.parents[2].glob("*/skills/*/SKILL.md"):
            if entry.parent != SKILL:
                shutil.copytree(entry.parent, root / "neighbors" / entry.parent.name, ignore=exclude)
        require((root / "neighbors").is_dir(), "No neighboring skills found")
    prompt = "Without tools list all skill names in your initial skill catalog as a JSON array, or []. Only the array."
    for arm in ("baseline", "candidate"):
        run(root, ("catalog", arm, prompt))
    jobs = []
    for name in ids:
        if name in ("discovery", "neighbors", "names"):
            for key, prompt in json.loads((HERE.parent / "discovery.json").read_text()).items():
                jobs.append((key, "natural", prompt))
        else:
            require(name.isidentifier() and not name.startswith("_"), name)
            dest = root / "inputs" / name
            shutil.copytree(HERE.parent / name, dest, ignore=shutil.ignore_patterns("bin", "obj"))
            jobs.extend((name, arm, (dest / "prompt.md").read_text()) for arm in ("baseline", "candidate"))
    random.SystemRandom().shuffle(jobs)
    save(root / "jobs.json", jobs)
    with ThreadPoolExecutor(3) as pool:
        list(pool.map(lambda job: run(root, job), jobs))
    if any(arm == "natural" for _, arm, _ in jobs):
        expected = json.loads((HERE / "selection.json").read_text())
        observed = {key: json.loads((root / key / "natural/evidence.json").read_text())["full_entry"]
                    for key in expected}
        save(root / "selection.json", observed)
        print("Inspect selection differences:", [k for k in expected if expected[k] != observed[k]])


if __name__ == "__main__":
    main(Path(sys.argv[1]), sys.argv[2:])
