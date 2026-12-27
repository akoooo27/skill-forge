"""Inspect the first Codex request after a disposable marketplace install, without a model."""
from http.server import BaseHTTPRequestHandler, HTTPServer
import json
import os
import re
from pathlib import Path
import shutil
import subprocess
import tempfile
import threading

from runner import HERE, SKILL, SUBJECT, load, require


class Receiver(BaseHTTPRequestHandler):
    def log_message(self, *args):
        pass

    def do_POST(self):
        request = json.loads(self.rfile.read(int(self.headers["Content-Length"])))
        self.server.inputs.append(request["input"])
        self.send_response(200)
        self.send_header("Content-Type", "text/event-stream")
        self.end_headers()
        message = dict(type="message", role="assistant", id="msg_1", status="completed",
                       content=[dict(type="output_text", text="OK", annotations=[])])
        events = [
            ("response.created", dict(response=dict(id="resp_1", status="in_progress", output=[]))),
            ("response.output_item.done", dict(item=message, output_index=0)),
            ("response.completed", dict(response=dict(id="resp_1", status="completed", output=[message],
                                                       usage=dict(input_tokens=1, output_tokens=1, total_tokens=2)))),
        ]
        for event, fields in events:
            data = json.dumps(dict(type=event, **fields))
            self.wfile.write(f"event: {event}\ndata: {data}\n\n".encode())


def inspect_request(request, prompt, cache, expected, description):
    messages = [(item["role"], part["text"]) for item in request if item.get("type") == "message"
                for part in item["content"] if "text" in part]
    require(any(role == "user" and prompt in text for role, text in messages), "Missing user prompt")
    require(all("# Domain modeling" not in text for _, text in messages), "Injected guide")
    sections = [section for role, text in messages if role == "developer"
                for section in re.findall(r"<skills_instructions>(.*?)</skills_instructions>", text, re.S)]
    require(len(sections) == 1, "Expected one skill catalog")
    header, marker, listing = sections[0].partition("### Available skills\n")
    require(marker, "Missing skill listing")
    roots = dict(re.findall(r"^- `(r\d+)` = `([^`]+)`$", header, re.M))
    found = {}
    visible = False
    for line in listing.strip().splitlines():
        match = re.fullmatch(r"- (\S+): (.*?)\(file: (.+)\)", line)
        require(match, "Unexpected catalog entry")
        name, detail, location = match.groups()
        if not Path(location).is_absolute():
            alias, _, relative = location.partition("/")
            require(alias in roots, f"Unknown skill root {alias}")
            location = Path(roots[alias]) / relative
        path = Path(location).resolve()
        if not path.is_relative_to(cache):
            require(name not in expected and name != "ddd:domain-modeling", f"Wrong cache for {name}")
            continue
        require(name not in found, f"Duplicate catalog entry for {name}")
        found[name] = path.relative_to(cache).as_posix()
        if name == "ddd:domain-modeling":
            visible = detail.strip() == description
    require(found == expected, f"Catalog mismatch. Expected {expected}, found {found}")
    return visible


def check(root, server):
    project, home, codex = root / "project", root / "home", root / "codex"
    for directory in (project, home, codex):
        directory.mkdir()
    env = dict(PATH=os.environ["PATH"], HOME=str(home), CODEX_HOME=str(codex),
               TMPDIR=str(root), NO_PROXY="127.0.0.1", LANG="en_US.UTF-8")

    def cli(*args, prompt=""):
        result = subprocess.run(["codex", *args], cwd=project, env=env, input=prompt, text=True,
                                capture_output=True, timeout=45)
        require(result.returncode == 0, result.stderr or result.stdout)

    # Never change the source tree, a developer's config, or an existing plugin cache.
    repo = SKILL.parents[3]
    market = root / "market"
    shutil.copytree(repo / ".agents/plugins", market / ".agents/plugins")
    names = ("api", "architecture", "design", "testing", "ddd")
    for name in names:
        shutil.copytree(repo / "plugins" / name, market / "plugins" / name, ignore=shutil.ignore_patterns("evals"))
    cli("plugin", "marketplace", "add", str(market))
    cache = codex / "plugins/cache/skill-forge"
    installed = {}
    for name in names:
        cli("plugin", "add", f"{name}@skill-forge")
        plugin = repo / "plugins" / name
        version = load(plugin / ".codex-plugin/plugin.json")["version"]
        entries = list((plugin / "skills").glob("*/SKILL.md"))
        require(entries, f"No skills in {name}")
        for source in entries:
            entry = cache / name / version / source.relative_to(plugin)
            require(entry.read_bytes() == source.read_bytes(), f"Installed entry differs for {name}")
            installed[f"{name}:{source.parent.name}"] = entry.relative_to(cache).as_posix()
    metadata, = codex.glob("plugins/cache/skill-forge/ddd/*/skills/domain-modeling/agents/openai.yaml")
    require(metadata.resolve().is_relative_to(root), "Installed metadata outside test directory")
    original = (SKILL / "agents/openai.yaml").read_text()
    switch = "allow_implicit_invocation: true"
    require(metadata.read_text() == original and original.count(switch) == 1, "Missing implicit policy")
    provider = ('model_providers.localtest={name="Local test",wire_api="responses",'
                f'base_url="http://127.0.0.1:{server.server_port}/v1",'
                'requires_openai_auth=false,request_max_retries=0,stream_max_retries=0}')
    prompt = load(HERE / "activation.json")["positive"]["rules"]
    description, = (line.removeprefix("description: ") for line in (SKILL / "SKILL.md").read_text().splitlines()
                    if line.startswith("description: "))
    for enabled, show in ((True, False), (False, False), (True, False), (True, True)):
        metadata.write_text(original if enabled else original.replace(switch, "allow_implicit_invocation: false"))
        server.inputs = []
        flags = ["--disable", "omit_skill_descriptions"] if show else []
        cli("exec", *flags, "--disable", "hooks", "--disable", "apps", "--ephemeral", "--skip-git-repo-check",
            "--no-read-memories", "--no-subagents", "--web-search", "disabled", "-s", "read-only",
            "--json", "-m", SUBJECT[0], "-c", 'model_provider="localtest"', "-c", provider, "-", prompt=prompt)
        request, = server.inputs
        expected = installed if enabled else {k: v for k, v in installed.items() if k != "ddd:domain-modeling"}
        visible = inspect_request(request, prompt, cache, expected, description)
        require(not show or visible, "Requested description missing from catalog")
        print(f"Implicit invocation {enabled}, {len(expected)} installed skills listed, "
              f"description visible {visible}, no guide injected")


if __name__ == "__main__":
    with tempfile.TemporaryDirectory() as tmp, HTTPServer(("127.0.0.1", 0), Receiver) as server:
        threading.Thread(target=server.serve_forever, daemon=True).start()
        try:
            check(Path(tmp).resolve(), server)
        finally:
            server.shutdown()
