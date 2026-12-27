#!/usr/bin/env python3
"""Validate the offline packaging and documentation for this skill.

Run from any directory with Python 3.9+: python3 validate.py [--checkout PATH]
"""

from __future__ import annotations

import argparse
import json
import os
from pathlib import Path
import re
import subprocess
import sys
from urllib.parse import unquote, urlsplit


SCRIPT = Path(__file__).resolve()
ROOT = SCRIPT.parents[5]
PLUGIN = ROOT / "plugins" / "dotnet"
SKILL = PLUGIN / "skills" / "application-architecture"
SKILL_FILE = SKILL / "SKILL.md"
REPO = "kgrzybek/modular-monolith-with-ddd"
EXPECTED_SHA = "91c8ef24b4cb6ef558c95d8267fa07d68c7059f8"
BUILD_DIRS = {"bin", "obj", ".vs", "artifacts", "TestResults", "__pycache__"}
BUILD_SUFFIXES = {".dll", ".pdb", ".cache", ".pyc", ".nupkg"}
LINK = re.compile(r"!?\[[^\]]*\]\(([^)]+)\)")
SOURCE_ID = re.compile(r"\[([A-Z][0-9]+)\]")
COMMIT_LINK = re.compile(r"https://github\.com/" + re.escape(REPO) + r"/blob/([^/]+)/([^\s)#?]+)")


def read_json(path: Path, errors: list[str]) -> dict:
    try:
        return json.loads(path.read_text(encoding="utf-8"))
    except (OSError, json.JSONDecodeError) as exc:
        errors.append(f"{path.relative_to(ROOT)}: cannot read JSON ({exc})")
        return {}


def headings(text: str) -> set[str]:
    found: set[str] = set()
    counts: dict[str, int] = {}
    for line in text.splitlines():
        match = re.match(r"^\s{0,3}#{1,6}\s+(.+?)\s*#*\s*$", line)
        if not match:
            continue
        title = re.sub(r"[`*_~]", "", match.group(1))
        title = re.sub(r"\[([^]]+)\]\([^)]*\)", r"\1", title)
        slug = re.sub(r"[^\w -]", "", title.lower()).strip().replace(" ", "-")
        n = counts.get(slug, 0)
        counts[slug] = n + 1
        found.add(slug if n == 0 else f"{slug}-{n}")
    found.update(re.findall(r"<a\s+[^>]*id=[\"']([^\"']+)", text, re.I))
    found.update(re.findall(r"\{#([^}]+)\}", text))
    return found


def markdown_files() -> list[Path]:
    files: list[Path] = []
    for base in (PLUGIN, ROOT / "README.md", ROOT / "docs" / "advanced.md"):
        if base.is_file():
            files.append(base)
            continue
        for directory, dirs, names in os.walk(base):
            dirs[:] = sorted(d for d in dirs if d not in BUILD_DIRS and d != ".git")
            files.extend(Path(directory) / name for name in names if name.lower().endswith(".md"))
    return sorted(set(files))


def validate(checkout: Path | None) -> list[str]:
    errors: list[str] = []
    codex = read_json(PLUGIN / ".codex-plugin" / "plugin.json", errors)
    claude = read_json(PLUGIN / ".claude-plugin" / "plugin.json", errors)
    if not codex or not claude:
        return errors

    for key in ("name", "version", "description", "skills"):
        if codex.get(key) != claude.get(key):
            errors.append(f"plugin manifests differ for {key}")
    if codex.get("name") != PLUGIN.name:
        errors.append(f"plugin name must be {PLUGIN.name!r}")
    interface = codex.get("interface", {})
    if any(not 0 < len(interface.get(k, "")) <= 30 for k in ("shortDescription", "displayName")):
        errors.append("Codex interface strings must be 1 to 30 characters")
    icon = claude.get("icon")
    if not isinstance(icon, str) or icon != codex.get("interface", {}).get("logo"):
        errors.append("Claude icon and Codex logo must point to the same asset")
    if icon != interface.get("composerIcon") or not isinstance(icon, str) or not (PLUGIN / icon).is_file():
        errors.append(f"plugin icon does not exist: {icon!r}")

    catalogs = [
        (ROOT / ".agents" / "plugins" / "marketplace.json", "plugins", "name"),
        (ROOT / ".claude-plugin" / "marketplace.json", "plugins", "name"),
    ]
    for path, key, name_key in catalogs:
        data = read_json(path, errors)
        matches = [entry for entry in data.get(key, []) if entry.get(name_key) == codex.get("name")]
        if len(matches) != 1:
            errors.append(f"{path.relative_to(ROOT)} must contain exactly one {codex.get('name')!r} entry")
        elif path.parent.name == "plugins" and matches[0].get("source", {}).get("path") != "./plugins/dotnet":
            errors.append("Codex catalog dotnet source must be ./plugins/dotnet")
        elif path.parent.name == ".claude-plugin" and matches[0].get("source") != "./plugins/dotnet":
            errors.append("Claude catalog dotnet source must be ./plugins/dotnet")
        names = [entry.get(name_key) for entry in data.get(key, [])]
        if len(names) != len(set(names)):
            errors.append(f"{path.relative_to(ROOT)} contains duplicate plugin names")

    readme = (ROOT / "README.md").read_text(encoding="utf-8")
    advanced = (ROOT / "docs" / "advanced.md").read_text(encoding="utf-8")
    for needle, label in (("/dotnet:application-architecture", "Claude invocation"),
                          ("$dotnet:application-architecture", "Codex invocation"),
                          ("claude plugin install dotnet@skill-forge --scope project", "Claude install"),
                          ("codex plugin add dotnet@skill-forge", "Codex install")):
        if needle not in readme or needle not in advanced:
            errors.append(f"README and docs/advanced.md must document {label}")

    skill_text = SKILL_FILE.read_text(encoding="utf-8")
    front = re.match(r"\A---\s*\n(.*?)\n---\s*(?:\n|$)", skill_text, re.S)
    if not front:
        errors.append("SKILL.md is missing YAML frontmatter")
    else:
        name = re.search(r"^name:\s*['\"]?([^\s'\"]+)", front.group(1), re.M)
        desc = re.search(r"^description:\s*(.+(?:\n[ \t]+.+)*)", front.group(1), re.M)
        if not name or name.group(1) != SKILL.name:
            errors.append("SKILL.md frontmatter name must match its directory")
        if not desc or ".NET" not in desc.group(1) or "Skip" not in desc.group(1):
            errors.append("SKILL.md description must state .NET scope and exclusions")

    files = markdown_files()
    graph: dict[Path, set[Path]] = {p.resolve(): set() for p in files}
    for source in files:
        text = source.read_text(encoding="utf-8", errors="replace")
        rel = source.relative_to(ROOT)
        for match in LINK.finditer(text):
            target = match.group(1).strip().split(None, 1)[0].strip("<>")
            parts = urlsplit(target)
            if parts.scheme or parts.netloc or target.startswith("mailto:"):
                continue
            pathpart = unquote(parts.path)
            if not pathpart:
                destination = source.resolve()
            else:
                destination = (source.parent / pathpart).resolve()
            if not destination.exists():
                errors.append(f"{rel}: broken local link {target!r}")
                continue
            if parts.fragment and destination.suffix.lower() == ".md":
                anchor = unquote(parts.fragment)
                if anchor not in headings(destination.read_text(encoding="utf-8", errors="replace")):
                    errors.append(f"{rel}: missing anchor #{anchor} in {destination.relative_to(ROOT)}")
            if destination in graph and source.resolve() in graph:
                graph[source.resolve()].add(destination)


    text_suffixes = {".md", ".py", ".json", ".csproj", ".cs", ".sln", ".props", ".targets", ".sh", ".txt"}
    for directory, dirs, names in os.walk(PLUGIN):
        dirs[:] = sorted(d for d in dirs if d not in BUILD_DIRS and d != ".git")
        for name in names:
            path = Path(directory) / name
            if path.suffix.lower() not in text_suffixes:
                continue
            rel = path.relative_to(ROOT)
            for line_no, line in enumerate(path.read_text(encoding="utf-8", errors="replace").splitlines(), 1):
                local_path = (r"(?:/" + r"Users/|/" + r"home/|/private/" + r"tmp/|/" + r"tmp/|"
                              r"[A-Za-z]:\\" + r"Users\\)")
                if re.search(local_path, line):
                    errors.append(f"{rel}:{line_no}: local machine path in shipped content")
                if re.search(r"(?:^|[\s\"'])/(?:Applications|Volumes|opt/homebrew)/", line):
                    errors.append(f"{rel}:{line_no}: absolute local path in shipped content")

    start = SKILL_FILE.resolve()
    reachable = {start}
    pending = [start]
    while pending:
        pending.extend(graph.get(pending.pop(), set()) - reachable)
        reachable.update(pending)
    for ref in (SKILL / "references").rglob("*.md"):
        if any(part in BUILD_DIRS for part in ref.parts):
            continue
        if ref.resolve() not in reachable:
            errors.append(f"reference is not reachable from SKILL.md: {ref.relative_to(ROOT)}")

    source_map = SKILL / "references" / "source-map.md"
    if source_map.is_file():
        source_ids = set(re.findall(r"^(?:\| |- \*\*)([A-Z][0-9]+)\b", source_map.read_text(), re.M))
        for guide in (SKILL / "references").rglob("*.md"):
            for citation in SOURCE_ID.findall(guide.read_text(encoding="utf-8")):
                if citation not in source_ids:
                    errors.append(f"{guide.relative_to(ROOT)}: source-map citation [{citation}] is undefined")

    for path in PLUGIN.rglob("*"):
        if any(part in BUILD_DIRS for part in path.parts) or not path.is_file():
            continue
        if path.suffix.lower() in BUILD_SUFFIXES:
            errors.append(f"build debris in plugin: {path.relative_to(ROOT)}")

    commit_links = [link for path in files
                    for link in COMMIT_LINK.findall(path.read_text(encoding="utf-8", errors="replace"))]
    if not commit_links:
        errors.append("source-map has no upstream commit-pinned links")
    for sha, path in commit_links:
        if sha != EXPECTED_SHA or not re.fullmatch(r"[0-9a-f]{40}", sha):
            errors.append(f"upstream link is not pinned to expected full commit {EXPECTED_SHA}: {sha}")
        if checkout:
            result = subprocess.run(["git", "-C", str(checkout), "cat-file", "-e", f"{sha}:{unquote(path)}"],
                                    text=True, capture_output=True, check=False)
            if result.returncode:
                errors.append(f"upstream path missing at {sha}: {path}")
    if checkout and not (checkout / ".git").exists():
        errors.append(f"upstream checkout is not a git repository: {checkout}")
    return errors


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--checkout", type=Path, help="optional local upstream git checkout")
    args = parser.parse_args()
    errors = validate(args.checkout.resolve() if args.checkout else None)
    if errors:
        print("Validation failed:")
        for error in errors:
            print(f"- {error}")
        return 1
    print("Validation passed: plugin catalogs, manifests, docs, links, citations, and shipped files.")
    if args.checkout:
        print("Upstream commit links and paths verified against checkout.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
