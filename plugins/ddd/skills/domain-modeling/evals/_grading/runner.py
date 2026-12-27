"""Local Codex adapter derived from system-design/evals/_grading/run_codex.py."""
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
import time

HERE = Path(__file__).resolve().parent
CASES = HERE.parent
SKILL = CASES.parent
SUBJECT = ("gpt-6-luna", "low")
JUDGE = ("gpt-6.2-sol", "medium")
PIN = "f75cb1d7f56b6a65dbe0eb578a3e8317a542d6bd"
LIMIT = 300


def unique(items):
    obj = dict(items)
    if len(items) != len(obj):
        raise ValueError("Repeated key")
    return obj


def parse(s):
    return json.loads(s, object_pairs_hook=unique)


def load(p):
    return parse(p.read_text())


def save(p, obj):
    p.write_text(json.dumps(obj, ensure_ascii=False, indent=2, allow_nan=False) + "\n")


def require(condition, message):
    if not condition:
        raise ValueError(message)


def digest(p):
    require(p.exists() and not p.is_symlink(), f"Missing or linked path {p}")
    h = hashlib.sha256()
    for f in sorted(p.rglob("*")) if p.is_dir() else [p]:
        require(not f.is_symlink(), f"Symlink in {p}")
        if f.is_file():
            h.update(str(f.relative_to(p)).encode() + b"\0")
            h.update(hashlib.sha256(f.read_bytes()).digest())
    return h.hexdigest()


def freeze(src, dest):
    require(not src.is_symlink() and not (src / "references").is_symlink(), "Linked runtime")
    dest.mkdir(parents=True)
    require(not (src / "SKILL.md").is_symlink(), "Linked entry")
    require(not any(f.is_symlink() for f in (src / "references").rglob("*")), "Linked reference")
    shutil.copyfile(src / "SKILL.md", dest / "SKILL.md")
    metadata = src / "agents/openai.yaml"
    require(not metadata.parent.is_symlink() and not metadata.is_symlink(), "Linked skill metadata")
    if metadata.exists():
        (dest / "agents").mkdir()
        shutil.copyfile(metadata, dest / "agents/openai.yaml")
    shutil.copytree(src / "references", dest / "references",
                    ignore=shutil.ignore_patterns("bin", "obj", "__pycache__", "*.pyc", ".DS_Store"))
    return digest(dest)


def command(cwd, settings, writable):
    paths = {":minimal": "read", str(cwd): "write" if writable else "read"}
    if sys.platform == "darwin":
        paths["/opt/homebrew"] = "read"
        if writable:
            paths["/usr/local/share/dotnet"] = "read"
            paths["/Library/Developer/CommandLineTools"] = "read"
    fs = ",".join(f'{json.dumps(p)}="{v}"' for p, v in paths.items())
    config = []
    if writable:
        config = ["-c", 'shell_environment_policy.set=' + '{GIT_CONFIG_GLOBAL="/dev/null", '
                  'GIT_CONFIG_NOSYSTEM="1", GIT_OPTIONAL_LOCKS="0", TMPDIR=' + json.dumps(str(cwd)) + '}']
    model = [] if settings == ("default", "default") else ["-m", settings[0], "--effort", settings[1]]
    return ["codex", "exec", *config, "--ignore-user-config", "--disable", "apps", "--disable", "plugins",
            "--disable", "hooks",
            "--disable", "shell_snapshot", "--no-read-memories", "--no-subagents", "--ephemeral",
            "--skip-git-repo-check", "--web-search", "disabled", "-c", 'approval_policy="never"',
            "-c", 'default_permissions="bench"', "-c", "permissions.bench.filesystem={" + fs + "}",
            "-c", "permissions.bench.network.enabled=false", "--json", *model, "-"]


def transport_notice(item):
    # The CLI sometimes emits a reconnect warning as a completed item.
    return (item.get("type") == "error" and item.get("severity") == "warning"
            and set(item) == {"id", "type", "message", "severity"}
            and item["message"].startswith("Falling back from WebSockets to HTTPS transport. "))


def session(path, seen, settings, judge=False, activation=False):
    events = [parse(line) for line in (path / "trace.jsonl").read_text().splitlines()]
    markers = [e["type"] for e in events if e["type"].startswith(("thread.", "turn."))]
    require(markers == ["thread.started", "turn.started", "turn.completed"] and
            events[-1]["type"] == "turn.completed", f"Incomplete trace {path}")
    ident = events[0]["thread_id"]
    require(ident and ident not in seen, "Missing/reused thread")
    seen.add(ident)
    items = [e["item"] for e in events if e["type"] == "item.completed"]
    require(not judge or all(i["type"] == "agent_message" or transport_notice(i) for i in items), "Judge used tool")
    messages = [i["text"] for i in items if i["type"] == "agent_message" and i.get("phase") != "commentary"]
    # A clarification can be reported as another final message. Only the
    # activation study measures reads across the whole turn, without grading prose.
    if activation and not judge and len(messages) > 1 and any(
            i["type"] == "tool_call" and i.get("tool") == "request_user_input_async" for i in items):
        messages = ["\n\n".join(messages)]
    require(len(messages) == 1 and messages[0].strip(), f"No unique final in {path}")
    timing = load(path / "timing.json")
    usage = events[-1]["usage"]
    require([timing["model"], timing["effort"]] == list(settings) and
            0 <= timing["duration_ms"] <= LIMIT * 1000 and
            all(type(usage[k]) is int and 0 <= usage[k] == timing[k]
                for k in ("input_tokens", "cached_input_tokens", "output_tokens")) and
            usage["cached_input_tokens"] <= usage["input_tokens"], "Bad usage")
    return messages[0].strip()


def run(path, prompt, settings, project=None, runtime=None, writable=False, judge=False, activation=False):
    path.mkdir(parents=True)
    (path / "prompt.txt").write_text(prompt)
    with tempfile.TemporaryDirectory(prefix="subject-") as folder:
        cwd = Path(folder).resolve()
        if project:
            shutil.copytree(project, cwd, dirs_exist_ok=True)
        if writable:
            env = dict(os.environ, GIT_CONFIG_GLOBAL=os.devnull, GIT_CONFIG_NOSYSTEM="1")
            for k in list(env):
                if k.startswith("GIT_") and k not in {"GIT_CONFIG_GLOBAL", "GIT_CONFIG_NOSYSTEM"}:
                    del env[k]
            subprocess.run(["git", "init", "--quiet", "--template="], cwd=cwd, env=env, check=True)
            subprocess.run(["git", "add", "--", "."], cwd=cwd, env=env, check=True)
        if runtime:
            shutil.copytree(runtime, cwd / ".agents/skills/domain-modeling")
        env = {k: v for k, v in os.environ.items() if k not in
               ("PYTHONPATH", "TIKTOKEN_CACHE_DIR", "PWD", "OLDPWD", "W", "D", "S", "A", "K", "N")}
        start = time.monotonic()
        with (path / "trace.jsonl").open("wb") as out, (path / "stderr").open("wb") as err:
            subprocess.run(command(cwd, settings, writable), cwd=cwd, env=env,
                           input=prompt.encode(), stdout=out, stderr=err, timeout=LIMIT, check=True)
        elapsed = round((time.monotonic() - start) * 1000)
        last = parse((path / "trace.jsonl").read_text().splitlines()[-1])
        save(path / "timing.json", dict(last["usage"], model=settings[0], effort=settings[1], duration_ms=elapsed))
        text = session(path, set(), settings, judge, activation)
        if writable:
            digest(cwd)
            shutil.copytree(cwd, path / "project", ignore=shutil.ignore_patterns(
                ".agents", ".git", "artifacts", "__pycache__", ".cli", ".packages"))
        (path / "answer.md").write_text(text + "\n")
        print(path.parent.name, path.name, elapsed, flush=True)


def inputs(slug, dest, checkout):
    src = CASES / slug
    dest.mkdir(parents=True)
    for name in ("checks.json", "prompt.md", "case.yaml"):
        shutil.copyfile(src / name, dest / name)
    project = dest / "files"
    project.mkdir()
    if (src / "files").exists():
        digest(src / "files")  # refuse linked fixture data before copying
        shutil.copytree(src / "files", project, dirs_exist_ok=True,
                        ignore=shutil.ignore_patterns("*.pyc", "__pycache__"))
    if slug.startswith("eshop-"):
        paths = ["src/Ordering.Domain", "global.json", "Directory.Build.props", "Directory.Build.targets",
                 "Directory.Packages.props", ".editorconfig"]
        if slug == "eshop-events":
            paths += ["src/Ordering.Infrastructure", "src/Ordering.API/Application", "src/IntegrationEventLogEF"]
        archive = subprocess.check_output(["git", "archive", PIN, "--", *paths], cwd=checkout)
        subprocess.run(["tar", "xf", "-"], input=archive, cwd=project, check=True)
        if slug == "eshop-lines":
            assets = load(checkout / "artifacts/obj/Ordering.Domain/project.assets.json")
            for key, info in assets["libraries"].items():
                if info["type"] == "package":
                    src = Path(next(iter(assets["packageFolders"]))) / info["path"]
                    (project / "feed").mkdir(exist_ok=True)
                    shutil.copy(next(src.glob("*.nupkg")), project / "feed")
            (project / "NuGet.Config").write_text(
                '<configuration><packageSources><clear/><add key="local" value="feed"/></packageSources></configuration>')
    require(not any((project / hidden).exists() for hidden in (".agents", ".git")), "Injected metadata")
    return digest(dest)


def request(folder, explicit):
    prefix = ("Use the domain-modeling skill available in .agents/skills/domain-modeling/SKILL.md. "
              "Read that file before answering.\n" if explicit else "")
    build = ""
    if folder.name == "eshop-lines":
        build = ("\nUse the offline feed. Run from this directory with "
                 "DOTNET_CLI_HOME=$PWD/.cli NUGET_PACKAGES=$PWD/.packages TMPDIR=$PWD "
                 "dotnet build src/Ordering.Domain -p:NuGetAudit=false --disable-build-servers.")
    return prefix + (folder / "prompt.md").read_text() + build + (
        "\nAnswer in at most 360 words. Focus on the requested task. Do not describe your tools or instructions.\n")
