"""Offline repository checks. Run from a checkout with Python 3.9+."""
import argparse
import ast
import json
import re
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path
from urllib.parse import urlsplit

HERE = Path(__file__).resolve().parent
SKILL = HERE.parents[1]
PLUGIN = SKILL.parents[1]
ROOT = PLUGIN.parents[1]


def require(condition, message):
    if not condition:
        raise ValueError(message)


def load(path):
    return json.loads(path.read_text(encoding="utf-8"))


def package():
    manifests = [load(PLUGIN / f".{client}-plugin/plugin.json") for client in ("claude", "codex")]
    claude, codex = manifests
    for field in ("name", "version", "skills", "description", "author"):
        require(claude[field] == codex[field], field)
    require(claude["name"] == PLUGIN.name == "concurrency" and claude["skills"] == ["./skills/"], "name/path")
    require(re.fullmatch(r"\d+\.\d+\.\d+", claude["version"]), "version")
    ui = codex["interface"]
    for field in ("displayName", "shortDescription"):
        require(0 < len(ui[field]) <= 30, field)
    require(ui["logo"] == ui["composerIcon"] == claude["icon"] == "./assets/skill-forge-512.png", "icons")
    require((PLUGIN / claude["icon"]).read_bytes() == (ROOT / "plugins/testing" / claude["icon"]).read_bytes(), "icon")
    for folder in (".claude-plugin", ".agents/plugins"):
        catalog = load(ROOT / folder / "marketplace.json")
        entry, = [p for p in catalog["plugins"] if p["name"] == PLUGIN.name]
        require(catalog["name"] == "skill-forge", folder)
        if folder == ".claude-plugin":
            require(entry["source"] == "./plugins/concurrency" and entry["description"] == claude["description"], entry)
        else:
            require(entry["source"] == {"source": "local", "path": "./plugins/concurrency"}, entry)
            require(entry["policy"] == {"installation": "AVAILABLE", "authentication": "ON_INSTALL"}, entry)
    md = (SKILL / "SKILL.md").read_text()
    header = re.match(r"---\nname: dotnet-concurrency\ndescription: >-\n((?:  \S[^\n]*\n)+)---\n", md)
    require(SKILL.name == "dotnet-concurrency" and header, "two-field folded frontmatter")
    require(len(" ".join(header[1].split())) <= 1024, "description")
    token = f"{PLUGIN.name}:{SKILL.name}"
    require("$" + token in (SKILL / "agents/openai.yaml").read_text(), "invocation")
    for doc in [ROOT / "README.md", ROOT / "docs/advanced.md"]:
        for term in ("$" + token, "/" + token, "codex plugin add concurrency@skill-forge",
                     "claude plugin install concurrency@skill-forge --scope project"):
            require(term in doc.read_text(), (doc, term))


def links():
    online = set()
    entry = SKILL / "SKILL.md"
    for page in [ROOT / "README.md", ROOT / "docs/advanced.md", *SKILL.rglob("*.md")]:
        for url in re.findall(r"\]\(([^)]+)\)", page.read_text()):
            if not page.is_relative_to(SKILL) and "plugins/concurrency/" not in url:
                continue
            part = urlsplit(url)
            if part.scheme:
                require(part.scheme == "https" and part.netloc, url)
                if "github.com/dotnet/runtime/blob/" in url:
                    require(re.search(r"/blob/(v\d+\.\d+\.\d+|[0-9a-f]{40})/", url), url)
                online.add(url)
                continue
            dest = (page.parent / part.path).resolve() if part.path else page
            require(dest.is_file() and dest.is_relative_to(SKILL), (page, dest))
            if page.is_relative_to(SKILL) and not page.is_relative_to(SKILL / "evals"):
                require(not dest.is_relative_to(SKILL / "evals"), (page, dest))
            if part.fragment:
                headings = re.findall(r"^#+ (.+)$", dest.read_text(), re.M)
                require(part.fragment in [re.sub(r"[^\w -]", "", h.lower()).replace(" ", "-") for h in headings], url)
    for guide in (SKILL / "references").glob("*.md"):
        require(f"](references/{guide.name})" in entry.read_text(), guide)
    return online


def fixtures():
    for path in PLUGIN.rglob("*"):
        require(not path.is_symlink() and path.name not in {"bin", "obj", "__pycache__", ".DS_Store"}, path)
        if path.suffix == ".json":
            load(path)
        if path.suffix == ".py":
            ast.parse(path.read_text(), str(path))
        if path.is_file() and path.suffix != ".png":
            require(path.suffix in {".py", ".md", ".cs", ".csproj", ".json", ".yaml"}, path)
            require(not re.search(r"/(?:Users|home)/[a-zA-Z0-9._-]+/|userdata[/]attachments/|\.[p]df\b", path.read_text()), path)
    criteria = load(HERE / "criteria.json")
    cases = {p.parent.name for p in HERE.parent.glob("*/prompt.md")}
    require(cases == set(criteria), "fixture coverage")
    require({c[0] for c in criteria.values()} == {"design", "implement", "review", "troubleshoot"}, "modes")
    for name, dimensions in criteria.items():
        require(len(dimensions) == 5 and all(dimensions), name)
        case = HERE.parent / name
        require((case / "prompt.md").read_text().strip(), name)
        if dimensions[0] == "implement":
            require({p.name for p in (case / "files").iterdir()} == {"Answer.cs", "Import.csproj"}, name)
            require(all((HERE / name / f).is_file() for f in ("Answer.cs", "Program.cs")), name)
    expected = load(HERE / "selection.json")
    prompts = load(HERE.parent / "discovery.json")
    require(set(expected) == set(prompts) and set(expected.values()) == {False, True}, "discovery")
    ids = re.findall(r'\("(L\d+) ', (SKILL / "examples/Program.cs").read_text())
    require(ids and len(set(ids)) == len(ids), ids)
    require(ids == sorted(re.findall(r"^\| (L\d+) ·", (SKILL / "examples/README.md").read_text(), re.M)), ids)
    return ids


def exercise(ids):
    with tempfile.TemporaryDirectory() as tmp:
        lab = Path(tmp) / "lab"
        shutil.copytree(SKILL / "examples", lab)
        subprocess.run(["dotnet", "build", "-c", "Release", "--disable-build-servers"], cwd=lab, timeout=120, check=True)
        output = subprocess.check_output(["dotnet", "bin/Release/net11.0/ConcurrencyLab.dll"],
                                         cwd=lab, text=True, timeout=90)
        require(re.findall(r"^PASS (L\d+) ", output, re.M) == ids, output)
        print(f"Passed {len(ids)} controlled schedules", flush=True)
    subprocess.run([sys.executable, "-B", str(HERE / "check.py"), "--self-test"], check=True, timeout=300)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--exercise", action="store_true", help="also run the lab and grader controls")
    parser.add_argument("--urls", action="store_true", help="list external evidence without fetching")
    args = parser.parse_args()
    package()
    urls = links()
    ids = fixtures()
    print(f"Package, links and fixtures passed ({len(urls)} external URLs)", flush=True)
    if args.urls:
        print(*sorted(urls), sep="\n")
    if args.exercise:
        exercise(ids)
