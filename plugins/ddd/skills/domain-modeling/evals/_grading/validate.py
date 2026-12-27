"""Validate the DDD plugin, runtime references, source map and public evals.

Run from any directory with Python 3.9+: ``python validate.py [--cache DIR]``.
The optional cache contains ``K`` and ``N`` directories, each with an
``inventory.json`` and zero-padded PDF page text files (for example ``030.txt``).
"""

import argparse
import json
import re
import sys
import unicodedata
from pathlib import Path


SKILL = Path(__file__).resolve().parents[2]
PLUGIN = SKILL.parents[1]
REPO = PLUGIN.parents[1]
REFS = SKILL / "references"
EVALS = SKILL / "evals"


def require(condition, message):
    if not condition:
        raise ValueError(message)


def load_json(path):
    try:
        return json.loads(path.read_text(encoding="utf-8"))
    except (OSError, json.JSONDecodeError) as exc:
        raise ValueError("{}: {}".format(path, exc)) from exc


def integration():
    claude = load_json(PLUGIN / ".claude-plugin/plugin.json")
    codex = load_json(PLUGIN / ".codex-plugin/plugin.json")
    for field in ("name", "version", "description", "author", "skills"):
        require(field in claude and claude.get(field) == codex.get(field),
                "plugin manifests disagree on {}".format(field))
    require(claude.get("name") == PLUGIN.name == "ddd", "plugin name mismatch")
    require(claude.get("skills") == ["./skills/"], "unexpected skill destination")
    interface = codex.get("interface", {})
    for field in ("displayName", "shortDescription"):
        require(isinstance(interface.get(field), str) and 0 < len(interface[field]) <= 30,
                "Codex interface {} must be 1–30 characters".format(field))
    icon = claude.get("icon")
    require(isinstance(icon, str) and icon == interface.get("logo") == interface.get("composerIcon"),
            "plugin icons must agree")
    icon_path = (PLUGIN / icon).resolve()
    require(icon_path.is_relative_to(PLUGIN.resolve()) and icon_path.is_file(), "missing plugin icon")

    for catalog_name in (".claude-plugin", ".agents/plugins"):
        catalog = load_json(REPO / catalog_name / "marketplace.json")
        entries = [item for item in catalog.get("plugins", []) if item.get("name") == PLUGIN.name]
        require(len(entries) == 1, "{} must contain exactly one ddd entry".format(catalog_name))
        entry = entries[0]
        source = entry.get("source")
        if isinstance(source, dict):
            require(entry.get("policy", {}).get("installation") == "AVAILABLE",
                    "{}.marketplace.json ddd installation policy is not AVAILABLE".format(catalog_name))
            source = source.get("path")
        else:
            require(entry.get("description") == claude["description"],
                    "Claude marketplace description differs from plugin manifest")
        require(isinstance(source, str) and (REPO / source).resolve() == PLUGIN.resolve(),
                "{} ddd destination does not resolve to the plugin".format(catalog_name))

    readme = (REPO / "README.md").read_text(encoding="utf-8")
    for token in ("/ddd:domain-modeling", "$ddd:domain-modeling",
                  "plugins/ddd/skills/domain-modeling/SKILL.md",
                  "claude plugin install ddd@skill-forge", "codex plugin add ddd@skill-forge"):
        require(token in readme, "README is missing {}".format(token))
    print("Plugin integration: manifests, marketplace destinations, icon and README")


def normalized(text):
    decomposed = unicodedata.normalize("NFKD", text.casefold())
    return "".join(ch for ch in decomposed if ch.isalnum())


def page_ranges(value):
    pages = []
    for part in value.split(","):
        match = re.fullmatch(r"\s*(\d+)\s*(?:[–-]\s*(\d+)\s*)?", part)
        require(match is not None, "invalid PDF page range {!r}".format(part))
        start = int(match.group(1))
        end = int(match.group(2) or start)
        require(0 < start <= end, "invalid PDF page range {!r}".format(part))
        pages.extend(range(start, end + 1))
    return pages


def check_cached_source(cache, key, chapter, headings, pages):
    book = cache / key[0]
    inventory = load_json(book / "inventory.json")
    chapters = inventory.get("chapters")
    require(isinstance(chapters, list), "{} inventory has no chapters list".format(book))
    matches = [item for item in chapters if item.get("chapter") == chapter]
    require(len(matches) == 1, "{} chapter {} missing or duplicated in inventory".format(key, chapter))
    item = matches[0]
    require(isinstance(item.get("start"), int) and isinstance(item.get("end"), int),
            "{} chapter {} needs integer start/end pages".format(key, chapter))
    require(item["start"] <= min(pages) and max(pages) <= item["end"],
            "{} page span falls outside chapter {}".format(key, chapter))
    text_parts = []
    for page in pages:
        path = book / "{:03}.txt".format(page)
        require(path.is_file(), "missing cached source page {}".format(path))
        text_parts.append(path.read_text(encoding="utf-8"))
    source = normalized(" ".join(text_parts))
    for heading in headings:
        require(normalized(heading) in source,
                "{} chapter {} heading not found in cited pages: {}".format(key, chapter, heading))


def references(cache=None):
    entry = SKILL / "SKILL.md"
    body = entry.read_text(encoding="utf-8")
    frontmatter = re.match(r"\A---\n(.*?)\n---\n", body, re.S)
    require(frontmatter is not None, "SKILL.md has no YAML frontmatter")
    fields = dict(re.findall(r"^([A-Za-z0-9_-]+):\s*(.*?)\s*$", frontmatter.group(1), re.M))
    require(fields.get("name") == SKILL.name, "SKILL.md frontmatter name must match directory")
    require(fields.get("description", "").strip(), "SKILL.md frontmatter needs a description")

    files = sorted(REFS.rglob("*.md"))
    known = {path.resolve() for path in files + [entry.resolve()]}
    discovered = set()
    pending = [entry.resolve()]
    citations = {}
    while pending:
        path = pending.pop()
        if path in discovered:
            continue
        require(path in known and path.is_file(), "runtime link points outside the skill or is missing: {}".format(path))
        discovered.add(path)
        text = path.read_text(encoding="utf-8")
        for target in re.findall(r"\]\(([^)]+)\)", text):
            target = target.strip()
            if re.match(r"^[a-z][a-z0-9+.-]*://", target, re.I) or target.startswith("mailto:"):
                continue
            clean = target.split("#", 1)[0]
            if not clean:
                continue
            resolved = (path.parent / clean).resolve()
            require(resolved.is_relative_to(SKILL.resolve()) and resolved.is_file(),
                    "broken runtime link in {}: {}".format(path.relative_to(SKILL), target))
            if resolved.suffix.lower() == ".md" and path.name != "source-map.md":
                pending.append(resolved)
        for key in re.findall(r"\[((?:K|N)\d+)\]", text):
            citations.setdefault(key, set()).add(path.name)
    require(discovered == known, "unlinked runtime references: {}".format(
        ", ".join(str(path.relative_to(SKILL)) for path in sorted(known - discovered))))

    source_map = (REFS / "source-map.md").read_text(encoding="utf-8")
    mapped = {}
    row_pattern = re.compile(r"^\|\s*((?:K|N)\d+)\s*\|\s*(\d+)\s*\|\s*([^|]+?)\s*\|\s*([^|]+?)\s*\|\s*([^|]+?)\s*\|\s*(.*?)\s*\|\s*$")
    for line in source_map.splitlines():
        match = row_pattern.match(line)
        if not match:
            continue
        key, chapter, section_text, span, claim, guides = match.groups()
        require(key not in mapped, "duplicate source-map ID {}".format(key))
        require(section_text.strip() and claim.strip(), "{} needs section and supported principle".format(key))
        destinations = re.findall(r"\]\(([^)#]+)(?:#[^)]+)?\)", guides)
        require(destinations, "{} has no guide destination".format(key))
        for destination in destinations:
            resolved = (REFS / destination).resolve()
            require(resolved in known and resolved.is_file(),
                    "{} has missing guide destination {}".format(key, destination))
        cited_in = citations.get(key, set())
        require(cited_in == {Path(d).name for d in destinations},
                "{} citations {} do not match guide destinations {}".format(key, sorted(cited_in), destinations))
        pages = page_ranges(span)
        mapped[key] = (int(chapter), [part.strip() for part in section_text.split("/")], pages)
        if cache:
            check_cached_source(cache, key, int(chapter), mapped[key][1], pages)
    require(mapped, "source map contains no source IDs")
    require(set(mapped) == set(citations), "unmapped citations: {}".format(sorted(set(citations) - set(mapped))))
    print("Runtime references: {} markdown files, {} mapped citations{}".format(
        len(discovered), len(mapped), " and cached chapter/headings" if cache else ""))


def parse_case(path):
    """Read the public fixture's deliberately small YAML mapping shape."""
    lines = path.read_text(encoding="utf-8").splitlines()
    require(lines and lines[0].strip() == "schema_version: \"1.1\"", "{} has unsupported schema_version".format(path))
    values = {}
    current = None
    for line in lines[1:]:
        if not line.strip() or line.lstrip().startswith("#"):
            continue
        if current == "expected_outcome" and line.startswith(" "):
            values[current] = (values.get(current, "") + " " + line.strip()).strip()
            continue
        match = re.fullmatch(r"([a-z_]+):(?:\s*(.*))?", line)
        require(match is not None, "{} has unsupported YAML syntax: {}".format(path, line))
        key, value = match.groups()
        if value == "|":
            current = key
            values[key] = ""
        else:
            current = None
            values[key] = (value or "").strip().strip("\"").strip("'")
    return values


def fixtures():
    case_paths = sorted(EVALS.glob("*/case.yaml"))
    require(case_paths, "no public case.yaml files found")
    seen = set()
    for case_path in case_paths:
        folder = case_path.parent
        case = parse_case(case_path)
        slug = folder.name
        require(case.get("name") == slug, "{} name must match its directory".format(case_path))
        require(slug not in seen, "duplicate eval name {}".format(slug))
        seen.add(slug)
        expected = case.get("expected_outcome", "").strip()
        require(expected, "{} needs a nonempty expected_outcome".format(case_path))

        checks_path = folder / "checks.json"
        checks = load_json(checks_path)
        dimensions = checks.get("dimensions")
        require(isinstance(dimensions, dict) and dimensions,
                "{} needs a nonempty dimensions object".format(checks_path))
        require(all(isinstance(name, str) and name.strip() and isinstance(description, str) and description.strip()
                    for name, description in dimensions.items()),
                "{} has an empty or invalid rubric dimension".format(checks_path))
        require(isinstance(checks.get("critical"), str) and checks["critical"].strip(),
                "{} needs a nonempty critical failure description".format(checks_path))
        require(checks.get("mode") in {"discover", "design", "implement", "review", "refactor"},
                "{} needs a valid mode".format(checks_path))
        require(isinstance(checks.get("cohort"), str) and checks["cohort"].strip(),
                "{} needs a cohort".format(checks_path))
        prompt_path = folder / "prompt.md"
        require(prompt_path.is_file() and prompt_path.read_text(encoding="utf-8").strip(),
                "{} needs a nonempty prompt.md".format(folder))

    public_dirs = {path.name for path in EVALS.iterdir() if path.is_dir() and not path.name.startswith("_")}
    require(public_dirs == seen, "public eval directories and case.yaml files differ")
    print("Public evals: {} cases with prompts and rubric dimensions".format(len(seen)))


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--cache", type=Path, help="optional research cache with K/N page text and inventory.json")
    args = parser.parse_args(argv)
    cache = args.cache.resolve() if args.cache else None
    if cache:
        require(cache.is_dir(), "cache directory does not exist: {}".format(cache))
    integration()
    references(cache)
    fixtures()
    print("DDD integration validation passed")


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError) as exc:
        print("Validation failed: {}".format(exc), file=sys.stderr)
        sys.exit(1)
