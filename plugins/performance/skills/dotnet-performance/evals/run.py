"""Matched Codex trials. Adapted from the Skill Forge application architecture evaluation."""
from concurrent.futures import ThreadPoolExecutor
from hashlib import sha256
import json
import os
from pathlib import Path
import secrets
import shutil
import subprocess
import sys
import tempfile

HERE = Path(__file__).resolve().parent
SKILL = HERE.parent
CACHE = Path.home() / ".cache"
CODEX = Path(os.environ.get("CODEX_HOME", Path.home() / ".codex")).resolve()
MODEL, EFFORT, LIMIT = "gpt-6.2-sol", "medium", 240
ARMS = ("baseline", "treatment")
CATALOG = CODEX / "plugins/cache/skill-forge"


def check(ok, message):
    if not ok:
        raise ValueError(message)


def read(path):
    return json.loads(path.read_text())


def save(path, data):
    path.write_text(json.dumps(data, indent=2, ensure_ascii=False) + "\n")


def files(folder):
    items = sorted(folder.rglob("*"))
    check(not any(p.is_symlink() for p in items), "Unexpected symlink")
    return {str(p.relative_to(folder)): p.read_text(errors="replace") for p in items
            if p.is_file() and not {"bin", "obj", "__pycache__", ".DS_Store"}.intersection(p.parts)}


def fingerprint(folder):
    return sha256(json.dumps(files(folder), sort_keys=True).encode()).hexdigest()


def permissions(work, installed=False):
    paths = {":minimal": "read", str(work): "write", "/private/tmp": "none",
             str(Path(shutil.which("dotnet")).resolve().parent): "read",
             "/Library/Developer/CommandLineTools": "read", "/opt/homebrew": "read"}
    if installed:
        paths[str(CATALOG)] = "read"
        for path in CATALOG.glob("*/*/skills/*/evals"):
            paths[str(path)] = "none"
    rules = ",".join(json.dumps(k) + '="' + v + '"' for k, v in paths.items())
    return ["-c", "permissions.trial.filesystem={" + rules + "}", "-c", "permissions.trial.network.enabled=false"]


def environment(work):
    home = work / ".runner"
    home.mkdir(exist_ok=True)
    return dict(PATH=os.environ["PATH"], HOME=str(home), TMPDIR=str(home) + "/", CODEX_HOME=str(CODEX),
                DOTNET_CLI_HOME=str(home), DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_NOLOGO="1",
                DOTNET_CLI_USE_MSBUILD_SERVER="0", MSBUILDDISABLENODEREUSE="1", UseSharedCompilation="false")


def sandbox(work, *cmd, installed=False):
    return subprocess.run(["codex", "sandbox", "-P", "trial", *permissions(work, installed), "--", *cmd],
                          env=environment(work), cwd=work, capture_output=True, text=True, timeout=90)


def session(work, out, prompt, matched, installed=False, visible=False):
    args = ["codex", "exec", "--no-subagents", "--ephemeral",
            "--no-read-memories", "--skip-git-repo-check", "--web-search", "disabled",
            "-c", 'approval_policy="never"', "-c", 'default_permissions="trial"', *permissions(work, installed),
            "--json"]
    if installed and visible:
        args.extend(["--disable", "omit_skill_descriptions"])
    if not installed:
        disabled = ",".join('{path=' + json.dumps(str(p)) + ',enabled=false}'
                            for p in (CODEX / "skills").rglob("SKILL.md"))
        args.extend(["--ignore-user-config", "--disable", "plugins", "--disable", "omit_skill_descriptions",
                     "-c", "skills.config=[" + disabled + "]", "-m", MODEL, "--effort", EFFORT])
    for feature in ("apps", "hooks", "shell_snapshot", "remote_plugin"):
        args.extend(["--disable", feature])
    if matched:
        instructions = ("If dotnet-performance is available, read its SKILL.md before solving. "
                        "Keep the final answer under 300 words. Do not mention evaluation or skills.")
        args.extend(["-c", "developer_instructions=" + json.dumps(instructions)])
    out.mkdir(parents=True)
    (out / "prompt.txt").write_text(prompt)
    with (out / "trace.jsonl").open("w") as log, (out / "stderr").open("w") as err:
        subprocess.run([*args, "-"], input=prompt, text=True, cwd=work, env=environment(work),
                       stdout=log, stderr=err, timeout=LIMIT, check=True)
    events = [json.loads(line) for line in (out / "trace.jsonl").read_text().splitlines()]
    check(events[-1]["type"] == "turn.completed", out)
    items = [e["item"] for e in events if e["type"] == "item.completed"]
    answer = [i["text"] for i in items if i["type"] == "agent_message" and i.get("phase") != "commentary"][-1]
    outputs = [i["aggregated_output"] for i in items
               if i["type"] == "command_execution" and i["exit_code"] == 0]
    opened = any("# .NET performance" in text and "name: dotnet-performance" in text for text in outputs)
    entry = (SKILL / "SKILL.md").read_text().strip()
    (out / "answer.md").write_text(answer)
    save(out / "usage.json", dict(events[-1]["usage"], opened=opened, thread=events[0]["thread_id"],
                                  full_entry=any(entry in text for text in outputs),
                                  model="default" if installed else MODEL,
                                  effort="default" if installed else EFFORT, timeout=LIMIT))
    return answer, opened


def stage(root, work, arm):
    if arm == "treatment":
        shutil.copytree(root / "runtime", work / ".runner/.agents/skills/dotnet-performance")


def probe(root):
    check(SKILL not in root.parents and not str(root).startswith("/private/tmp/"), "Use private external storage")
    root.mkdir(parents=True)
    snapshot = root / "runtime"
    for name, text in files(SKILL).items():
        if name.startswith("evals/"):
            continue
        dest = snapshot / name
        dest.parent.mkdir(parents=True, exist_ok=True)
        dest.write_text(text)
    save(root / "freeze.json", {"runtime": fingerprint(snapshot), "evaluation": fingerprint(HERE)})
    for arm in ARMS:
        with tempfile.TemporaryDirectory(dir=CACHE) as tmp:
            work = Path(tmp).resolve() / "project"
            work.mkdir()
            stage(root, work, arm)
            (work / "ok").write_text("local")
            (work.parent / "private").write_text("sibling")
            targets = ["../private", str(HERE / "README.md"), str(root / "freeze.json")]
            result = sandbox(work, "cat", "ok", *targets)
            check(result.returncode and result.stdout == "local" and
                  result.stderr.lower().count("not permitted") >= len(targets), result)
            prompt = "Without tools list all skill names in your initial skill catalog as a JSON array, or [] if none."
            answer, _ = session(work, root / "probe" / arm, prompt, False)
            check(json.loads(answer) == ([] if arm == "baseline" else [SKILL.name]), answer)
            print(arm, answer, flush=True)
    (root / "isolated").touch()


def verify(case, solution, out):
    with tempfile.TemporaryDirectory(dir=CACHE) as tmp:
        work = Path(tmp).resolve()
        shutil.copytree(HERE / "fixture", work, dirs_exist_ok=True)
        (work / "Answer.cs").write_text(solution)
        shutil.copyfile(case / "probe.cs", work / "Program.cs")
        p = sandbox(work, "dotnet", "run", "-c", "Release", "--disable-build-servers", "-p:OutputType=Exe")
        (out / "verification.txt").write_text(p.stdout + p.stderr)
        return p.returncode == 0 and "PROBE_OK" in p.stdout


def collect(case, arm, root):
    out = root / case.parent.name / case.name / arm
    code = (case / "probe.cs").exists()
    with tempfile.TemporaryDirectory(dir=CACHE) as tmp:
        work = Path(tmp).resolve()
        if code:
            shutil.copytree(HERE / "fixture", work, dirs_exist_ok=True)
        shutil.copyfile(case / "Answer.cs", work / "Answer.cs")
        stage(root, work, arm)
        before = sources(work)
        _, opened = session(work, out, (case / "prompt.md").read_text(), True)
        check(opened == (arm == "treatment"), f"Inspect skill read: {out}")
        if arm == "treatment":
            check(fingerprint(work / ".runner/.agents/skills/dotnet-performance") ==
                  fingerprint(root / "runtime"), "Subject changed skill files")
        after = sources(work)
        changed = [p for p in sorted(before.keys() | after.keys()) if before.get(p) != after.get(p)]
        solution = after.get("Answer.cs", "")
        (out / "Answer.cs").write_text(solution)
        evidence = {"changed": changed, "probe": verify(case, solution, out) if code else None}
        save(out / "evidence.json", evidence)
        print(case.name, arm, evidence, flush=True)


def sources(work):
    result = {}
    for p in work.iterdir():
        check(not p.is_symlink(), p)
        if p.name in {".runner", "bin", "obj"}:
            continue
        if p.is_file():
            result[p.name] = p.read_text(errors="replace")
        else:
            result.update({p.name + "/" + k: v for k, v in files(p).items()})
    return result


def discover(job, installed=False, visible=False):
    out, prompt, expected = job
    with tempfile.TemporaryDirectory(dir=CACHE) as tmp:
        work = Path(tmp).resolve()
        if not installed:
            stage(out.parent.parent, work, "treatment")
        _, opened = session(work, out, prompt, False, installed=installed, visible=visible)
        full = read(out / "usage.json")["full_entry"]
        print(out.name, "expected", expected, "opened", opened, "full", full, flush=True)
        return {"expected": expected, "opened": opened, "full_entry": full}


def installed_discovery(root, visible, selected):
    """Use a disposable CLI installation with the default model and effort."""
    check(CODEX != (Path.home() / ".codex").resolve(), "Use a disposable CODEX_HOME")
    plugins = {"performance", "dotnet", "persistence", "ddd", "testing"}
    entries = list(CATALOG.glob("*/*/skills/*/SKILL.md"))
    names = {p.parents[3].name + ":" + p.parent.name for p in entries}
    check(len(entries) == len(plugins) and {p.parents[3].name for p in entries} == plugins, names)
    entry, = [p for p in entries if p.parent.name == SKILL.name]
    runtime = {k: v for k, v in files(SKILL).items() if not k.startswith("evals/")}
    check(runtime == {k: v for k, v in files(entry.parent).items() if not k.startswith("evals/")},
          "Reinstall the current candidate")
    root.mkdir(parents=True)
    with tempfile.TemporaryDirectory(dir=CACHE) as tmp:
        work = Path(tmp).resolve()
        result = sandbox(work, "cat", str(entry), str(entry.parent / "evals/discovery.json"),
                         str(CODEX / "config.toml"), str(HERE / "README.md"), installed=True)
        check(result.returncode and result.stdout == entry.read_text() and
              result.stderr.lower().count("not permitted") >= 3, result)
        prompt = ("Without tools, return all names in your initial skill catalog as a JSON array. "
                  "Preserve any plugin prefixes. Return only the array.")
        answer, _ = session(work, root / "probe", prompt, False, installed=True, visible=visible)
        # Codex may also list built-ins or account-provided skills as its cache warms.
        listed = json.loads(answer)
        check(isinstance(listed, list) and names.issubset(listed), answer)
        print("Catalog includes all five plugins. Other entries:", sorted(set(listed) - names), flush=True)
        for key, args in (("version", ["--version"]), ("features", ["features", "list"])):
            text = subprocess.check_output(["codex", *args], cwd=work, env=environment(work), text=True)
            (root / (key + ".txt")).write_text(text)
    # Ordinary import, parser and endpoint, one allocation investigation and all four controls.
    prompts = read(HERE / "discovery.json")
    jobs = [(root / f"{group}-{i:02}", prompts[group][i], group == "yes")
            for group, indices in (("yes", (0, 1, 2, 7)), ("no", range(len(prompts["no"])))) for i in indices]
    if selected:
        jobs = [job for job in jobs if job[0].name in selected]
        check({j[0].name for j in jobs} == set(selected), selected)
    save(root / "freeze.json", {"plugins": fingerprint(CATALOG), "show_descriptions": visible,
                                "prompts": {out.name: p for out, p, _ in jobs}})
    with ThreadPoolExecutor(3) as pool:
        results = list(pool.map(lambda job: discover(job, installed=True, visible=visible), jobs))
    check(read(root / "freeze.json")["plugins"] == fingerprint(CATALOG), "Plugin cache changed")
    save(root / "results.json", {job[0].name: result for job, result in zip(jobs, results)})


def blind(root, cases):
    dest = root / ("blind-" + cases[0].parent.name)
    dest.mkdir()
    key, scores, threads = {}, {}, set()
    for case in cases:
        order = list(ARMS)
        secrets.SystemRandom().shuffle(order)
        key[case.name] = dict(zip("AB", order))
        packet = {"prompt": (case / "prompt.md").read_text(), "input": (case / "Answer.cs").read_text(),
                  "criteria": read(case / "checks.json")}
        scores[case.name] = {}
        for letter, arm in key[case.name].items():
            folder = root / case.parent.name / case.name / arm
            usage = read(folder / "usage.json")
            check(usage["thread"] not in threads and usage["opened"] == (arm == "treatment"), folder)
            threads.add(usage["thread"])
            check((folder / "prompt.txt").read_text() == packet["prompt"], "Prompt changed")
            packet[letter] = {"answer": (folder / "answer.md").read_text(),
                              "source": (folder / "Answer.cs").read_text(), **read(folder / "evidence.json")}
            scores[case.name][letter] = {"scores": {k: [None, ""] for k in packet["criteria"]},
                                         "critical": [], "excess": []}
        save(dest / (case.name + ".json"), packet)
    save(dest / "scores.json", scores)
    save(root / (dest.name + "-key.json"), key)
    print(dest)


def report(root, cases):
    dest = root / ("blind-" + cases[0].parent.name)
    key, grades = read(root / (dest.name + "-key.json")), read(dest / "scores.json")
    totals = dict.fromkeys(ARMS, 0)
    outcomes = {"win": 0, "tie": 0, "loss": 0}
    for case in cases:
        points = {}
        for letter, arm in key[case.name].items():
            grade = grades[case.name][letter]
            check(grade["scores"].keys() == read(case / "checks.json").keys(), case)
            values = grade["scores"].values()
            check(all(type(n) is int and 0 <= n <= 2 and reason for n, reason in values), grade)
            packet = read(dest / (case.name + ".json"))[letter]
            allowed = {"Answer.cs"} if (case / "probe.cs").exists() else set()
            check(all(isinstance(grade[k], list) for k in ("critical", "excess")), grade)
            if packet["probe"] is False or set(packet["changed"]) - allowed:
                check(grade["critical"], "Missing critical flag")
            if grade["critical"] or grade["excess"]:
                print(case.name, arm, grade["critical"], grade["excess"])
            points[arm] = sum(n for n, _ in values)
            totals[arm] += points[arm]
        delta = points["treatment"] - points["baseline"]
        outcomes["win" if delta > 0 else "loss" if delta < 0 else "tie"] += 1
        print(case.name, *[points[a] for a in ARMS])
    print(totals, outcomes)


def main(action, directory, *args):
    root = Path(directory).resolve()
    CACHE.mkdir(exist_ok=True)
    if action == "probe":
        return probe(root)
    if action in ("installed", "installed-visible"):
        return installed_discovery(root, action == "installed-visible", args)
    check((root / "isolated").exists() and read(root / "freeze.json") ==
          {"runtime": fingerprint(root / "runtime"), "evaluation": fingerprint(HERE)}, "Probe or freeze mismatch")
    with ThreadPoolExecutor(3) as pool:
        if action == "discovery":
            jobs = [(root / action / f"{group}-{i:02}", prompt, group == "yes")
                    for group, prompts in read(HERE / "discovery.json").items() for i, prompt in enumerate(prompts)]
            return list(pool.map(discover, jobs))
        group, names = (args[0], args[1:]) if action in ("blind", "report") else (action, args)
        check(group in ("cases", "fresh"), group)
        cases = sorted(p for p in (HERE / group).iterdir() if p.is_dir() and (not names or p.name in names))
        check(cases and (not names or set(names) == {p.name for p in cases}), names)
        for case in cases:
            check(len(read(case / "checks.json")) == 4, case)
        if action in ("blind", "report"):
            return (blind if action == "blind" else report)(root, cases)
        jobs = [(c, a) for c in cases for a in ARMS]
        secrets.SystemRandom().shuffle(jobs)
        list(pool.map(lambda job: collect(*job, root), jobs))


if __name__ == "__main__":
    main(*sys.argv[1:])
