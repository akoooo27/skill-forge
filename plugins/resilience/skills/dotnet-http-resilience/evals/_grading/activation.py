"""Opt-in live CLI activation checks. No plugin installation, persisted transcript or grading inputs."""
import argparse
from hashlib import sha256
import json
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
from compare import runtime_hash

HERE = Path(__file__).resolve().parent
SKILL = HERE.parents[1]
NAME = SKILL.name
QUALIFIED = "resilience:" + NAME
PROMPTS = HERE / "activation.json"
NEIGHBORS = ("api", "messaging", "dotnet")


def stage(cwd, client, alone=False, guided=False, routed=False):
    folders = []
    if routed:
        (cwd / "AGENTS.md").write_text(
            "For outbound .NET HTTP clients, including retries, dependency failures and streaming, "
            "read .agents/skills/dotnet-http-resilience/SKILL.md before answering. "
            "Skip it for unrelated requests.\n", encoding="utf-8")
    elif guided:
        (cwd / "AGENTS.md").write_text(
            "Before answering, consult a relevant local skill when the task matches one. "
            "Skip skills for unrelated requests.\n", encoding="utf-8")
    for category in (("resilience",) if alone else ("resilience", *NEIGHBORS)):
        plugin = SKILL.parents[2] / category
        entry, = (plugin / "skills").glob("*/SKILL.md")
        if client == "claude":
            dest = cwd / category
            shutil.copytree(plugin / ".claude-plugin", dest / ".claude-plugin")
            shutil.copytree(plugin / "assets", dest / "assets")
            folders += ["--plugin-dir", str(dest)]
            runtime = dest / "skills" / entry.parent.name
        else:
            runtime = cwd / ".agents/skills" / entry.parent.name
        runtime.mkdir(parents=True)
        shutil.copy2(entry, runtime)
        for part in ("agents", "references"):
            if (entry.parent / part).is_dir():
                shutil.copytree(entry.parent / part, runtime / part, ignore=shutil.ignore_patterns(
                    "bin", "obj", "__pycache__", "TestResults", "evals"))
    return folders


def command(cwd, client, model, alone=False, guided=False, show_descriptions=False, routed=False):
    folders = stage(cwd, client, alone, guided, routed)
    if client == "claude":
        return ["claude", "-p", "--model", model, "--output-format", "stream-json", "--verbose",
                "--restricted", "--strict-mcp-config", "--no-session-persistence", "--tools=Skill,Read",
                "--allowedTools=Skill,Read", "--permission-mode", "dontAsk", *folders]
    # Local read-only profile derived from the repository's domain-modeling CLI evaluation.
    paths = {":minimal": "read", str(cwd): "read"}
    if sys.platform == "darwin":
        paths["/opt/homebrew"] = "read"
    fs = ",".join(f'{json.dumps(p)}="{v}"' for p, v in paths.items())
    visibility = ["--disable", "omit_skill_descriptions"] if show_descriptions else []
    return ["codex", "exec", "--ignore-user-config", *visibility, "--disable", "apps", "--disable", "plugins",
            "--disable", "hooks", "--disable", "shell_snapshot", "--no-read-memories", "--no-subagents",
            "--ephemeral", "--skip-git-repo-check", "--web-search", "disabled", "-c", 'approval_policy="never"',
            "-c", 'default_permissions="bench"', "-c", "permissions.bench.filesystem={" + fs + "}",
            "-c", "permissions.bench.network.enabled=false", "--json", "-m", model, "--effort", "low", "-"]


def observed(client, events):
    if client == "codex":
        if not events or events[-1]["type"] != "turn.completed":
            raise ValueError("Incomplete Codex turn")
        for e in events:
            item = e.get("item", {})
            if (e["type"] == "item.completed" and item["type"] == "command_execution" and
                    item.get("exit_code") == 0 and NAME + "/SKILL.md" in item["command"] and
                    "# .NET HTTP resilience" in item["aggregated_output"]):
                return True
        return False

    if not any(e.get("subtype") == "init" and QUALIFIED in e.get("skills", []) for e in events):
        raise ValueError("Target missing from Claude catalog")
    if events[-1].get("subtype") != "success" or events[-1].get("is_error"):
        raise ValueError("Incomplete Claude turn")
    requests = set()
    for e in events:
        for item in e.get("message", {}).get("content", []):
            if not isinstance(item, dict):
                continue
            if item["type"] == "tool_use":
                args = item["input"]
                if ((item["name"] == "Skill" and args.get("skill") == QUALIFIED) or
                        (item["name"] == "Read" and args.get("file_path", "").endswith(NAME + "/SKILL.md"))):
                    requests.add(item["id"])
            if (item["type"] == "tool_result" and item["tool_use_id"] in requests
                    and not item.get("is_error")):
                return True
    return False


def probe(client, model, prompt, **conditions):
    with tempfile.TemporaryDirectory() as temp:
        cwd = Path(temp).resolve()
        env = {k: v for k, v in os.environ.items() if k not in {"PWD", "OLDPWD", "PYTHONPATH"}}
        result = subprocess.run(command(cwd, client, model, **conditions), cwd=cwd, env=env, text=True,
                                input=prompt + "\nAnswer in under 100 words.", timeout=150, capture_output=True)
        events = [json.loads(line) for line in result.stdout.splitlines() if line.strip()]
        if result.returncode:
            listed = any(e.get("subtype") == "init" and QUALIFIED in e.get("skills", []) for e in events)
            note = " Target present in Claude catalog." if listed else ""
            raise RuntimeError(f"{client} exited {result.returncode}.{note} Check version, model access and authentication")
        return observed(client, events)


def run(client, model, output, **conditions):
    if client != "codex" and any(conditions.values()):
        raise ValueError("Feature experiments require Codex")
    snapshot = runtime_hash()
    if client == "codex":
        with tempfile.TemporaryDirectory() as home:
            flags = ["--disable", "omit_skill_descriptions"] if conditions.get("show_descriptions") else []
            features = subprocess.check_output(["codex", *flags, "features", "list"],
                                               env=dict(os.environ, CODEX_HOME=home), text=True)
            flag, = [line.split()[-1] for line in features.splitlines() if line.startswith("omit_skill_descriptions ")]
            if flag != ("false" if flags else "true"):
                raise ValueError("Unexpected skill description settings. Recalibrate the experiment.")
    if output.exists():
        raise ValueError("Use a fresh output file")
    prompts = json.loads(PROMPTS.read_text())
    control = (f"Invoke the {QUALIFIED} skill." if client == "claude" else
               f"Read the entire local entry point with the exact command `cat .agents/skills/{NAME}/SKILL.md`.") + " Explain why a lost payment reply matters."
    if not probe(client, model, control, **conditions):
        raise RuntimeError("Explicit control did not load the target. Do not score this run.")
    results = {}
    for group, cases in prompts.items():
        results[group] = {}
        for key, prompt in cases.items():
            loaded = probe(client, model, prompt, **conditions)
            print(client, group, key, "loaded" if loaded else "skipped", flush=True)
            results[group][key] = loaded
    if snapshot != runtime_hash():
        raise ValueError("Skill changed during the experiment")
    with output.open("x", encoding="utf-8") as out:
        json.dump(dict(client=client, version=subprocess.check_output([client, "--version"], text=True).strip(),
                       model=model, explicit=True, runtimeHash=snapshot, conditions=conditions,
                       promptsHash=sha256(PROMPTS.read_bytes()).hexdigest(),
                       entryHash=sha256((SKILL / "SKILL.md").read_bytes()).hexdigest(),
                       results=results), out, indent=2)
        out.write("\n")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("client", choices=["codex", "claude"])
    parser.add_argument("model")
    parser.add_argument("output", type=Path)
    parser.add_argument("--alone", action="store_true", help="Stage only this skill")
    parser.add_argument("--show-descriptions", action="store_true", help="Disable Codex description omission")
    routing = parser.add_mutually_exclusive_group()
    routing.add_argument("--routed", action="store_true", help="Use an explicit project routing rule")
    routing.add_argument("--guided", action="store_true", help="Add a general local skill-use instruction")
    run(**vars(parser.parse_args()))
