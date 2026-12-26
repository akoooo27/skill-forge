"""Offline repository, routing, attribution, fixture and scoring checks."""
from collections import Counter
from pathlib import Path
import re
import shutil
import tempfile
import unicodedata

import calibrate
import compare
import round10
from grade import DIMENSIONS, arithmetic, calculate, merge
from iteration import SKILL, load, read_case, save, scaffold

PLUGIN = SKILL.parents[1]
REPO = PLUGIN.parents[1]
REFS = SKILL / "references"


def integration():
    claude, codex = (load(PLUGIN / f".{name}-plugin/plugin.json") for name in ("claude", "codex"))
    for field in ("name", "description", "version", "author", "skills"):
        assert claude[field] == codex[field], field
    assert claude["name"] == PLUGIN.name == "architecture"
    assert claude["skills"] == ["./skills/"]
    interface = codex["interface"]
    assert all(0 < len(interface[k]) <= 30 for k in ("displayName", "shortDescription"))
    assert claude["icon"] == interface["logo"] == interface["composerIcon"]
    assert (PLUGIN / claude["icon"]).read_bytes() == (PLUGIN.parent / "testing" / claude["icon"]).read_bytes()
    for catalog in (".claude-plugin", ".agents/plugins"):
        entry, = (p for p in load(REPO / catalog / "marketplace.json")["plugins"] if p["name"] == PLUGIN.name)
        source = entry["source"]
        if isinstance(source, dict):
            assert entry["policy"]["installation"] == "AVAILABLE"
            source = source["path"]
        else:
            assert entry["description"] == claude["description"]
        assert (REPO / source).resolve() == PLUGIN
    readme = (REPO / "README.md").read_text()
    for part in ("/architecture:system-design", "$architecture:system-design",
                 "plugins/architecture/skills/system-design/SKILL.md",
                 "claude plugin install architecture@skill-forge", "codex plugin add architecture@skill-forge"):
        assert part in readme, part


def normalized(text):
    return re.sub("[^a-z0-9]", "", unicodedata.normalize("NFKD", text.lower()))


def references(cache=None):
    entry = SKILL / "SKILL.md"
    assert entry.read_text().startswith("---\nname: system-design\ndescription: ")
    assert SKILL.name == "system-design"
    pending, seen, claims = [entry], set(), {}
    while pending:
        path = pending.pop()
        if path in seen:
            continue
        assert path.is_relative_to(SKILL) and path.is_file(), path
        seen.add(path)
        text = path.read_text()
        for link in re.findall(r"\]\(([^)]+)\)", text):
            if not link.startswith("https://"):
                target = (path.parent / link.split("#")[0]).resolve()
                assert target.is_file(), link
                if path.name != "source-map.md":
                    pending.append(target)
        for key in re.findall(r"\[((?:BM|SI|FA)\d+[a-z]?)\]", text):
            claims.setdefault(key, set()).add(path.name)
    assert seen == set(REFS.rglob("*.md")) | {entry}, "Orphaned reference"
    assert len({p.read_bytes() for p in seen}) == len(seen)
    for path in PLUGIN.rglob("*"):
        assert path.suffix.lower() not in {".pdf", ".jsonl", ".zip"}, path
        if path.suffix.lower() == ".txt":
            assert path.is_relative_to(SKILL / "evals") and "files" in path.relative_to(SKILL).parts, path
    mapped = set()
    for line in (REFS / "source-map.md").read_text().splitlines():
        if not re.match(r"^\| (BM|FA|SI)\d", line):
            continue
        key, chapter, sections, span, claim, links = map(str.strip, line.strip("|").split("|"))
        assert key not in mapped and claim and sections and int(chapter) > 0
        assert claims[key] == set(re.findall(r"\]\(([^)]+)\)", links)), key
        mapped.add(key)
        pages = []
        for part in span.split(","):
            lo, *hi = map(int, part.strip().split("–"))
            assert not hi or hi[0] >= lo > 0
            pages.extend(range(lo, (hi or [lo])[0] + 1))
        if cache:
            book = cache / key[:2]
            inventory = load(book / "inventory.json")
            ch, = (c for c in inventory["chapters"] if c["number"] == int(chapter))
            assert min(pages) >= ch["start"] and max(pages) <= ch["end"], key
            source = normalized(" ".join((book / f"{p:03}.txt").read_text() for p in pages))
            for heading in sections.split(" / "):
                assert normalized(heading) in source, (key, heading)
    assert mapped == set(claims)
    print("Mapped claims", Counter(k[:2] for k in mapped), "Runtime files", len(seen))


def fixtures():
    cases = [read_case(p.parent) for p in sorted((SKILL / "evals").glob("*/case.yaml"))]
    assert len({item["prompt"] for item in cases}) == len(cases)
    for case in cases:
        folder = SKILL / "evals" / case["id"]
        assert case["expected"] and case["critical"] and case["assertions"], folder
        assert case["assertions"].keys() <= set(DIMENSIONS)
        assert all(case["assertions"].values())
        if case["files"]:
            assert "scaffold_script: place-files.sh" in (folder / "case.yaml").read_text()
            assert (folder / "place-files.sh").is_file()
            assert all(f in case["prompt"] for f in case["files"])
        for number in case["numbers"]:
            assert number["key"] in case["prompt"] and number["tolerance"] >= 0
            assert "quantitative" in case["assertions"]
    counts = Counter(item["round"] for item in cases)
    assert counts == {1: 4, 2: 12, 4: 3, 5: 6, 6: 6, 7: 4, 8: 1, 9: 4, 10: 16}
    cohort = {c["id"]: c for c in cases if c["round"] == 10}
    assert set(cohort) == set(round10.CASES.values())
    for key, slug in round10.CASES.items():
        group = key[0]
        expected = {"A": {"invariant", "reconciliation"}, "B": {"invariant", "migration", "rollback"},
                    "C": {"numerical", "recovery"}, "D": {"numerical"}}[group]
        c = cohort[slug]
        assert set(c["verification"]) == {"safety", "plan"} | expected
        assert all(c["verification"].values()) and round10.fields(key)
        assert {"actionability", "practicality"} <= c["assertions"].keys()
        assert bool(c["numbers"]) == ("numerical" in expected)
    measures = Counter(k for c in cases if c["round"] == 9 for k in c["verification"])
    assert measures == dict(safety=4, plan=4, numerical=2, invariant=2, rollback=1, reconciliation=1)
    production = [c for c in cases if c["round"] == 7]
    assert Counter(c["mode"] for c in production) == {"review": 2, "evolve": 2}
    assert sum(bool(c["numbers"]) for c in production) >= 2
    for case in cases:
        if case["round"] == 9:
            assert bool(case["numbers"]) == ("numerical" in case["verification"])
            assert all(case["verification"].values()) and "actionability" in case["assertions"]
        if case["round"] in (7, 8, 9, 10):
            assert case["files"] and len(case["assertions"]) >= 7
            assert len({n["key"] for n in case["numbers"]}) == len(case["numbers"])
            assert all(n["unit"] for n in case["numbers"])
    for number in (5, 6):
        cohort = [item for item in cases if item["round"] == number]
        assert Counter(item["mode"] for item in cohort) == {"design": 2, "review": 2, "evolve": 2}
        assert sum(bool(item["numbers"]) for item in cohort) >= 2
    assert set().union(*(c["assertions"].keys() for c in cases if c["round"] == 2)) == set(DIMENSIONS)
    with tempfile.TemporaryDirectory() as tmp:
        for number in counts:
            root = Path(tmp) / str(number)
            scaffold(root, number, None)
            assert not (root / "snapshot/evals").exists()
            for baseline in root.glob("*/without_skill"):
                assert "system-design" not in (baseline / "prompt.txt").read_text()
                assert not (baseline / "outputs/project/.agents").exists()
    print("Validated cases", counts)


def scoring():
    assert calculate("21600/(120-90)") == 720
    assert calculate("365000000000*100/1000000000000") == 36.5
    spec = [dict(key="x", expression="100-90", tolerance=0, unit="jobs/s")]
    assert [arithmetic(s, spec)[0]["passed"] for s in ('{"x":10}', '{"x":0}', '{}')] == [True, False, None]
    sample = dict(scores={"correctness": [1, "partial"], "source": [2, "supported"]},
                  critical=[True, "violation"], complexity=[False, "simple"])
    result = merge({"assertions": {"correctness": "flow", "source": "support"}}, sample, [])
    assert result["engineering"] == 50 and result["critical"][0]
    case = {"assertions": {"correctness": "flow", "source": "support"}, "verification": {"plan": "feasible"}}
    sample["verification"] = {"plan": [0, "scheduled capacity too low"]}
    assert merge(case, sample, [])["engineering"] == 50
    for bad in ({}, {"plan": [2, ""]}, {"plan": [True, "invalid"]}):
        try:
            merge(case, dict(sample, verification=bad), [])
        except ValueError:
            continue
        raise AssertionError("Invalid verification accepted")


def comparison():
    with tempfile.TemporaryDirectory() as tmp:
        root = Path(tmp) / "first"
        root.mkdir()
        base = root / "example"
        base.mkdir()
        save(root / "manifest.json", {"cases": {"example": "fixture"}})
        save(root / "lock.json", {"old": "previous", "new": "candidate", "cases": {"example": "fixture"}})
        save(base / "eval_metadata.json", {"assertions": {"correctness": "flow"}, "numbers": []})
        for arm in compare.ARMS:
            (base / arm / "outputs").mkdir(parents=True)
            (base / arm / "outputs/answer.md").write_text("Test answer")
            save(base / arm / "timing.json", {"input_tokens": 20})
        compare.blind(base)
        for n in (1, 2):
            folder = base / f"judge{n}"
            points = {"with_skill": n, "original": 1, "without_skill": 0}
            grades = {}
            for letter, name in load(folder / "private_order.json").items():
                grades[letter] = dict(scores={"correctness": [points[name], "evidence"]},
                                      critical=[n == 2 and name == "with_skill", "risk"],
                                      complexity=[False, "simple"])
            save(folder / "llm_grading.json", grades)
        result = compare.summarize(root)
        assert result["with_skill"]["mean"] == 75 and result["with_skill"]["critical"] == 1
        assert result["with_skill"]["timing"]["input_tokens"]["sum"] == 20
        assert result["comparisons"]["original"]["delta"] == 25
        assert result["comparisons"]["without_skill"]["relative"] is None
        repeat = Path(tmp) / "second"
        shutil.copytree(root, repeat)
        for n in (1, 2):
            folder = repeat / "example" / f"judge{n}"
            grades = load(folder / "llm_grading.json")
            for grade in grades.values():
                grade["scores"]["correctness"] = [1, "partial"]
                grade["critical"] = [False, "safe"]
            save(folder / "llm_grading.json", grades)
        combined = compare.summarize(root, repeat=repeat)
        assert combined["with_skill"]["mean"] == 62.5 and combined["with_skill"]["critical"] == 1
        assert combined["with_skill"]["n"] == 1 and combined["comparisons"]["original"]["wins"] == 1
        assert combined["with_skill"]["timing"]["input_tokens"]["sum"] == 40
        assert load(root / "benchmark.json") == result


def skills_only():
    """Exercise both frozen arms on a real fixture without model calls."""
    with tempfile.TemporaryDirectory() as tmp:
        root = Path(tmp) / "pair"
        slug = "quote-peak"
        scaffold(root, 7, [slug], skills_only=True)
        compare.prepare(root, root / "snapshot")
        arms = compare.arms_for(load(root / "manifest.json"))
        base = root / slug
        assert arms == ("original", "with_skill") and not (base / "without_skill").exists()
        assert (base / "original/prompt.txt").read_bytes() == (base / "with_skill/prompt.txt").read_bytes()
        compare.verify(root, False)
        for arm in arms:
            (base / arm / "outputs/answer.md").write_text("Example")
            save(base / arm / "timing.json", {"input_tokens": 20})
        compare.blind(base, arms)
        save(root / "blinded.json", {slug: compare.fingerprints(base, True, arms)})
        compare.verify(root, True)
        criteria = load(base / "eval_metadata.json")["assertions"]
        for judge in ("judge1", "judge2"):
            folder = base / judge
            grades = {}
            for label, arm in load(folder / "private_order.json").items():
                scores = {key: [arms.index(arm) + 1, "evidence"] for key in criteria}
                grades[label] = dict(scores=scores, critical=[False, "safe"], complexity=[False, "simple"])
            save(folder / "llm_grading.json", grades)
        result = compare.summarize(root)
        assert set(result["comparisons"]) == {"original"}
        assert result["comparisons"]["original"]["delta"] == 50
        assert result["with_skill"]["timing"]["input_tokens"]["sum"] == 20
        (base / "original/outputs/answer.md").write_text("Changed")
        try:
            compare.verify(root, True)
        except ValueError:
            pass
        else:
            raise AssertionError("Changed answer accepted")


if __name__ == "__main__":
    import argparse
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--cache", type=Path, help="Optional private page inventory directory")
    args = parser.parse_args()
    integration()
    references(args.cache)
    fixtures()
    scoring()
    comparison()
    skills_only()
    suite = calibrate.evaluate()
    assert suite["expected"] == dict(safe=4, critical=4, partial=3, incorrect=1)
    assert calibrate.passed(suite), suite["mismatches"]
    print("Offline checks passed, including 12 decision calibrations")
