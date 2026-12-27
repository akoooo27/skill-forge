"""Validate integration, relative links, source routing and fixture contracts."""
import argparse
import json
import re
import subprocess
import sys
from pathlib import Path

sys.dont_write_bytecode = True

from bench import SKILL, REPO, read_case, entries, redact, summarize

PLUGIN = SKILL.parents[1]
DESCRIPTION = ("Design, implement, review, optimize and refactor data access with Entity Framework Core. "
               "Map domain models, diagnose inefficient queries, enforce data integrity, handle concurrency "
               "and transactions, and evolve database schemas safely. Ground recommendations in the "
               "project's EF Core version, database provider, generated SQL and observable behavior.")


def require(ok, message):
    if not ok:
        raise ValueError(message)


def load(path):
    return json.loads(path.read_text(encoding="utf-8"))


def check_install():
    manifests = [load(PLUGIN / ("." + tool + "-plugin") / "plugin.json") for tool in ["claude", "codex"]]
    a, b = manifests
    for key, expected in {"name": "persistence", "version": "1.0.0", "description": a["description"],
                          "skills": ["./skills/"]}.items():
        require(a[key] == b[key] == expected, key)
    ui = b["interface"]
    for key in ["shortDescription", "displayName"]:
        require(0 < len(ui[key]) <= 30, key)
    for name in (a["icon"], ui["composerIcon"], ui["logo"]):
        require((PLUGIN / name).read_bytes() == (REPO / "assets/skill-forge-512.png").read_bytes(), name)
    for folder in (".agents/plugins", ".claude-plugin"):
        matches = [p for p in load(REPO / folder / "marketplace.json")["plugins"] if p["name"] == a["name"]]
        require(len(matches) == 1, folder)
        source = matches[0]["source"]
        if folder.startswith(".agents"):
            require(source["source"] == "local" and matches[0]["policy"]["installation"] == "AVAILABLE", folder)
            source = source["path"]
        else:
            require(matches[0]["description"] == a["description"], folder)
        require((REPO / source).resolve() == PLUGIN, source)
    main = (SKILL / "SKILL.md").read_text()
    require(main.startswith(f"---\nname: {SKILL.name}\ndescription: {DESCRIPTION}\n---\n"), "frontmatter")
    for prefix in ("/", "$"):
        require(prefix + "persistence:" + SKILL.name in (REPO / "README.md").read_text(), prefix)


def check_files():
    for f in [REPO / "README.md", *entries(PLUGIN)]:
        require(f.name not in {"bin", "obj", "__pycache__", ".DS_Store", "node_modules"}, str(f))
        require(f.suffix.lower() not in {".pdf", ".dll", ".db", ".sqlite", ".pyc", ".jsonl"}, str(f))
        if f.suffix.lower() == ".log":
            # Allow authored evidence in case inputs only, never runner traces.
            require(f.parent.name == "files" and f.parents[2] == SKILL / "evals" and
                    (f.parents[1] / "case.yaml").is_file(), str(f))
        if not f.is_file():
            continue
        if f.suffix == ".json":
            load(f)
        if f.suffix == ".sh":
            subprocess.run(["bash", "-n", str(f)], check=True)
        if f.suffix != ".md":
            continue
        for link in re.findall(r"\]\(([^)]+)\)", f.read_text()):
            if link.startswith(("https://", "http://", "#")):
                continue
            target = (f.parent / link.partition("#")[0]).resolve()
            require(target.exists() and (f.parent == REPO or PLUGIN in target.parents), f"{f} -> {link}")


def check_sources(cache):
    refs = SKILL / "references"
    docs = {f.stem: f.read_text() for f in refs.glob("*.md") if not f.stem.startswith("source-")}
    docs["examples"] = (SKILL / "examples/README.md").read_text()
    sources = {}
    for line in (refs / "source-map.md").read_text().splitlines():
        if not line.startswith("| ") or line.startswith("| ID "):
            continue
        key, section, ranges, meaning, files = (x.strip() for x in line.strip("|").split("|"))
        require(key not in sources and re.fullmatch("[ABC][0-9]{2}", key) and section and meaning, line)
        sources[key] = set(files.split(", "))
        for span in ranges.split(", "):
            fields = span.split("–")
            first, last = int(fields[0]), int(fields[-1])
            require(0 < first <= last <= dict(A=567, B=626, C=207)[key[0]], span)
            if cache:
                for page in range(first, last + 1):
                    require((cache / key[0] / f"{page}.txt").is_file(), f"{key} PDF {page}")
    used = {}
    for doc, contents in docs.items():
        for key in set(re.findall(r"\b[ABC]\d{2}\b", contents)):
            used.setdefault(key, set()).add(doc)
    require(used == sources, f"Source map mismatch: {[k for k in used.keys() | sources.keys() if used.get(k) != sources.get(k)]}")
    main = (SKILL / "SKILL.md").read_text()
    for f in refs.glob("*.md"):
        require(f"references/{f.name}" in main, f"Missing route to {f}")
    print(f"{len(sources)} source IDs with matching file routes")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--cache", type=Path, help="optional private A/B/C numbered text directories")
    args = parser.parse_args()
    require(redact("key C84. [B10, C02]", {"C84"}) == "key C84.", "Business key redaction")
    require(redact("source B28.") == "source .", "Citation before punctuation")
    require(redact("source B28.", legacy=True) == "source B28.", "Historical blinding")
    check_install()
    check_files()
    check_sources(args.cache)
    cases = {}
    for path in (SKILL / "evals").iterdir():
        if not path.is_dir() or path.name.startswith("_"):
            continue
        data = read_case(path)
        if "grader" in data:
            for f in ["graders/HiddenTests.cs", "graders/Reference.cs", "graders/mutations.json",
                      "files/App.csproj", "files/" + data["grader"]["target"]]:
                require((path / f).is_file(), f"{path}/{f}")
        cases[path.name] = data
    for f in (SKILL / "evals/_grading").glob("results-*.json"):
        data = load(f)
        require(data["overall"] == summarize(data["cases"]), f"Score mismatch {f}")
        for row in data["cases"]:
            require(row["case"] in cases, row["case"])
            for part in ("grades", "second_review"):
                require(set(row[part]) == {"baseline", "candidate"}, row["case"])
            for grade in [*row["grades"].values(), *row["second_review"].values()]:
                scores = grade["criteria"]
                require(set(scores.values()) <= {0, 1, 2}, row["case"])
                require(set(scores) == set(cases[row["case"]]["criteria"]), row["case"])
                require(abs(grade["score"] - 50 * sum(scores.values()) / len(scores)) < 1e-8, row["case"])
            require(abs(row["candidate_minus_baseline"] - (row["grades"]["candidate"]["score"] -
                                                          row["grades"]["baseline"]["score"])) < 1e-8, row["case"])
    root = SKILL / "evals/_grading"
    for f in root.glob("repairs-*.json"):
        data = load(f)
        for role, count in data["passed"].items():
            require(count == sum(int(pair[role]["passed"]) for pair in data["cases"].values()), f.name)
    for f in ("fidelity.json", "retrieval.json"):
        for run, findings in load(root / f).items():
            report = load(root / f"results-{run}.json")
            require(set(findings) == {r["case"] for r in report["cases"]}, f"{run} {f}")
    print(f"{len(cases)} cases. Manifests, links, examples and grading inputs OK.")


if __name__ == "__main__":
    main()
