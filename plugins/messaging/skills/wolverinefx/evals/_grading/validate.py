"""Offline release checks for the messaging plugin. Run with Python 3.9+."""
import hashlib
import json
from pathlib import Path
import re
import sys

HERE = Path(__file__).resolve().parent
EVALS = HERE.parent
SKILL = EVALS.parent
PLUGIN = SKILL.parents[1]
ROOT = PLUGIN.parents[1]


def load(path):
    return json.loads(path.read_text(encoding="utf-8"))


def require(condition, message):
    if not condition:
        raise ValueError(message)


def fingerprint(folder):
    h = hashlib.sha256()
    for file in sorted(folder.rglob("*")):
        if file.is_file() and "__pycache__" not in file.relative_to(folder).parts:
            name = file.relative_to(folder).as_posix()
            h.update(name.encode() + b"\0" + hashlib.sha256(file.read_bytes()).digest())
    return h.hexdigest()


def validate():
    claude, codex = [load(PLUGIN / f".{client}-plugin/plugin.json") for client in ("claude", "codex")]
    for key in ("name", "version", "description", "author", "skills"):
        require(claude[key] == codex[key], key)
    require(claude["name"] == PLUGIN.name == "messaging" and claude["skills"] == ["./skills/"], "manifest")
    require(re.fullmatch(r"\d+\.\d+\.\d+", claude["version"]), "version")
    ui = codex["interface"]
    for key in ("displayName", "shortDescription"):
        require(0 < len(ui[key]) <= 30, key)
    icon = PLUGIN / claude["icon"]
    require(icon == PLUGIN / ui["logo"] == PLUGIN / ui["composerIcon"] and icon.is_file(), "icon")
    for rel in (".claude-plugin", ".agents/plugins"):
        entries = load(ROOT / rel / "marketplace.json")["plugins"]
        entry, = [item for item in entries if item["name"] == PLUGIN.name]
        source = entry["source"]
        if isinstance(source, dict):
            require(source["source"] == "local" and entry["policy"]["installation"] == "AVAILABLE", rel)
            source = source["path"]
        else:
            require(entry["description"] == claude["description"], "catalog description")
        require(ROOT / source == PLUGIN, source)
    readme = (ROOT / "README.md").read_text()
    for term in ("/messaging:wolverinefx", "$messaging:wolverinefx", "claude plugin install messaging@skill-forge",
                 "codex plugin add messaging@skill-forge", "plugins/messaging/skills/wolverinefx/SKILL.md",
                 "plugins/messaging/skills/wolverinefx/evals/_grading/README.md"):
        require(term in readme, term)
    entry = SKILL / "SKILL.md"
    body = entry.read_text()
    require(body.startswith("---\nname: wolverinefx\ndescription: ") and "\n---\n" in body[4:], "front matter")
    refs = set((SKILL / "references").glob("*.md"))
    for path in PLUGIN.rglob("*"):
        require(not path.is_symlink(), f"Unexpected package symlink: {path}")
        if path.is_relative_to(EVALS):
            continue
        require(path.name not in {"evals", "_grading", "case.yaml", "prompt.md", "suite.json"},
                f"Evaluation material outside {EVALS}: {path}")
    require(refs and all("references/" + f.name in body for f in refs), "unrouted reference")
    urls = set()
    for f in refs | {entry}:
        text = f.read_text()
        require(text.count("```") % 2 == 0, f)
        require(not any(tag in text for tag in ("eval-workspace", "/Users/", "evals/", "TODO")), f)
        for target in re.findall(r"\]\(([^)]+)\)", text):
            if target.startswith("https://"):
                urls.add(target)
                continue
            path, _, anchor = target.partition("#")
            dest = (f.parent / path).resolve() if path else f
            require(dest in refs | {entry}, target)
            if anchor:
                headings = re.findall(r"^#+ (.+)$", dest.read_text(), re.M)
                require(anchor in {h.lower().replace(" ", "-") for h in headings}, target)
    suite = load(HERE / "suite.json")
    require(set(suite.values()) == {"negative", "natural", "explicit"}, "conditions")
    cases = {d.name for d in EVALS.iterdir() if d.is_dir() and not d.name.startswith("_")}
    require(set(suite) | {"scalar-response"} == cases, "unexpected cases")
    for name in cases:
        case = EVALS / name
        require((case / "prompt.md").read_text().strip(), name)
        spec = (case / "case.yaml").read_text()
        require(f"name: {name}\nexpected_outcome: |\n  " in spec, name)
    print(f"OK {len(refs)} references, {len(urls)} external links, {len(cases)} cases")
    return urls


if __name__ == "__main__":
    links = validate()
    if "--urls" in sys.argv:
        print(*sorted(links), sep="\n")
