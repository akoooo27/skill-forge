"""Offline packaging, routing and fixture checks. Python 3.9+."""
from hashlib import sha256
import json
from audit import verify_rubrics
from check_practice import HINT_CASES
from compare import adjudicate, runtime_hash, score
from pathlib import Path
import re
import sys
from urllib.parse import urlsplit

HERE = Path(__file__).resolve().parent
SKILL = HERE.parents[1]
PLUGIN = SKILL.parents[1]
ROOT = PLUGIN.parents[1]


def require(condition, problem):
    if not condition:
        raise ValueError(problem)


def load(path):
    return json.loads(path.read_text(encoding="utf-8"))


def packaging():
    claude, codex = [load(PLUGIN / f".{tool}-plugin/plugin.json") for tool in ("claude", "codex")]
    for key in ("name", "description", "version", "skills", "author"):
        require(claude[key] == codex[key], key)
    require(claude["name"] == PLUGIN.name == "resilience" and claude["skills"] == ["./skills/"], "plugin")
    require(re.fullmatch(r"\d+\.\d+\.\d+", claude["version"]), "version")
    ui = codex["interface"]
    require(all(0 < len(ui[k]) <= 30 for k in ("displayName", "shortDescription")), "interface")
    require(ui["logo"] == ui["composerIcon"] == claude["icon"] and (PLUGIN / ui["logo"]).is_file(), "icon")
    for folder in (".claude-plugin", ".agents/plugins"):
        catalog = load(ROOT / folder / "marketplace.json")
        entry, = (e for e in catalog["plugins"] if e["name"] == PLUGIN.name)
        if folder == ".agents/plugins":
            require(entry["source"]["source"] == "local" and entry["policy"] ==
                    {"installation": "AVAILABLE", "authentication": "ON_INSTALL"}, "Codex catalog")
            source = entry["source"]["path"]
        else:
            require(entry["description"] == claude["description"], "Claude catalog")
            source = entry["source"]
        require(ROOT / source == PLUGIN, source)
    entrypoint = (SKILL / "SKILL.md").read_text()
    metadata = re.match(r"---\nname: ([\w-]+)\ndescription: (.{1,1024})\n---\n", entrypoint)
    require(metadata and metadata[1] == SKILL.name == "dotnet-http-resilience", "skill metadata")
    token = f"{PLUGIN.name}:{SKILL.name}"
    require("$" + token in (SKILL / "agents/openai.yaml").read_text(), "default prompt")
    readme = (ROOT / "README.md").read_text()
    for term in ("/" + token, "$" + token, "claude plugin install resilience@skill-forge --scope project",
                 "codex plugin add resilience@skill-forge", str(SKILL.relative_to(ROOT) / "SKILL.md")):
        require(term in readme, term)


def links():
    sources = set()
    linked = set()
    for page in [ROOT / "README.md", *SKILL.rglob("*.md")]:
        if {"bin", "obj"} & set(page.parts):
            continue
        for url in re.findall(r"\]\(([^)]+)\)", page.read_text()):
            if page.parent == ROOT and "plugins/resilience/" not in url:
                continue
            part = urlsplit(url)
            if part.scheme:
                require(part.scheme == "https" and part.netloc, url)
                sources.add(url)
                continue
            target = (page.parent / part.path).resolve() if part.path else page
            require(target.is_file() and target.is_relative_to(SKILL), (page, url))
            if part.fragment:
                headings = re.findall(r"^#+ (.+)$", target.read_text(), re.M)
                require(part.fragment in [re.sub(r"[^\w -]", "", h.lower()).replace(" ", "-") for h in headings], url)
            if page.parent != ROOT and "evals" not in page.relative_to(SKILL).parts:
                require("evals" not in target.relative_to(SKILL).parts, "runtime depends on grading")
                linked.add(target)
    for guide in (SKILL / "references").rglob("*.md"):
        if not {"bin", "obj"} & set(guide.parts):
            require(guide in linked, f"unlinked guide {guide}")
    if "--urls" in sys.argv:
        print(*sorted(sources), sep="\n")
    return len(sources)


def fixtures():
    verify_rubrics()
    cases = load(HERE / "cases.json")
    ids = set()
    for case in cases:
        name = case["id"]
        require(re.fullmatch(r"[a-z0-9-]+", name) and name not in ids, name)
        ids.add(name)
        require(case["mode"] in ("natural", "explicit", "negative"), name)
        checks = case["criteria"]
        require(len(set(checks)) == len(checks) == 3 and
                all(isinstance(x, str) and x.strip() for x in [case["prompt"], case["critical"], *checks]), name)
        require(not any(t in case["prompt"] for t in ("_grading", SKILL.name, case["critical"], *checks)), name)
        if "fixture" in case:
            require(case["fixture"] == "checkout", name)
            files = {f.name for f in (HERE.parent / "checkout").iterdir() if f.is_file()}
            require(files == {"Checkout.cs", "Checkout.csproj"}, files)
    require({"checkout-review", "checkout-repair", "negative-server-dedup-contract",
             "provider-commits-reply-lost", "already-adequate-client"} <= ids, "coverage")
    require({c["mode"] for c in cases} == {"natural", "explicit", "negative"}, "modes")
    retry = next(c for c in cases if c["id"] == "retry-multiplication")
    retries = re.findall(r"(\d+) (?:retries|times)", retry["prompt"])
    inner, outer = [int(x) + 1 for x in retries]
    require(f"{inner * outer} downstream sends" in retry["criteria"][0], "amplification math")
    require({"recovery-evidence", "blob-retries", "fleet-restart", "reload-isolation",
             "resume-object", "multiplexing", "nonfinal-settlement", "upgrade-payment-bytes",
             "conditional-payment-replay"} <= ids, "failure drill coverage")
    return len(cases)


def study(suite, report_file, models, snapshot=None):
    cases = load(HERE / suite)
    report = load(HERE / report_file)
    if snapshot:
        require(report["runtimeHash"] == snapshot, "inconsistent comparison runtime")
    require(report["casesHash"] == sha256(json.dumps(cases).encode()).hexdigest(), "changed study cases")
    ids = {c["id"] for c in cases}
    if suite == "practice.json":
        coding, = [c for c in cases if c["id"] == "host-repair"]
        require(coding["prompt"].endswith((HERE.parent / "checkout/Checkout.cs").read_text()),
                "practice fixture drift")
    require(len(ids) == len(cases) and ids.isdisjoint(c["id"] for c in load(HERE / "cases.json")),
            "study IDs")
    for case in cases:
        checks = [case["critical"], *case["criteria"]]
        require(len(set(checks)) == 4 and all(v.strip() and v not in case["prompt"] for v in checks),
                case["id"])
    rows = report["results"]
    require(len(rows) == len(models) * len(ids) and
            {(r["model"], r["case"]) for r in rows} == {(m, k) for m in models for k in ids},
            "study coverage")
    for row in rows:
        require(row["firstA"] in ("candidate", "baseline"), "arm")
        for arm in ("candidate", "baseline"):
            result = row[arm]
            require(result["answer"].strip() and SKILL.name not in result["answer"], row["case"])
            computed = score(result["votes"])
            if row["case"] == "host-repair" and snapshot:
                computed = adjudicate(result["votes"], result["check"], result["answer"])
            elif row["case"] == "host-repair":
                require("check" in result and "transportRecheck" in result, "missing compiler observations")
                require(("EXTEXP0001" in result["check"]) == ("EXTEXP0001" in result["transportRecheck"]),
                        "compiler recheck mismatch")
            for key, value in computed.items():
                require(value == result[key], (row["case"], key))
    return len(rows)


def checkout_recheck():
    # Validate the archived evidence without executing submitted code.
    checks = load(HERE / "checkout-recheck.json")
    for row in load(HERE / "repeat-practice-results.json")["results"]:
        if row["case"] != "host-repair":
            continue
        for arm in ("baseline", "candidate"):
            digest = sha256(row[arm]["answer"].encode()).hexdigest()
            observed = checks.pop(digest)
            require(observed["answerHash"] == digest and observed["status"] == row[arm]["check"]["status"],
                    "unexpected checkout recheck result")
            if observed["status"] == "pass":
                require(observed["observations"] == {case: {"sends": 1, "result": "Unknown"} for case in HINT_CASES},
                        "incomplete checkout recheck")
            else:
                require(observed["status"] == "compile" and "EXTEXP0001" in observed["detail"] and
                        observed["observations"] == {}, "invalid failed build evidence")
    require(not checks, "unmatched checkout evidence")


def evidence():
    checkout_recheck()
    prompts = load(HERE / "activation.json")
    require(set(prompts) == {"positive", "negative"} and all(len(group) == 4 for group in prompts.values()),
            "activation coverage")
    require(all(SKILL.name not in text and text.strip() for group in prompts.values() for text in group.values()),
            "leading or empty activation prompt")
    def check_activation(item, model):
        require(item["client"] == "codex" and item["model"] == model and item["explicit"] is True,
                "activation source or control")
        require(item["promptsHash"] == sha256((HERE / "activation.json").read_bytes()).hexdigest(),
                "activation prompts changed")
        require(set(item["results"]) == set(prompts), "missing activation group")
        for group, values in item["results"].items():
            require(set(values) == set(prompts[group]) and all(type(v) is bool for v in values.values()),
                    "activation result shape")

    for slug, model in (("luna", "gpt-6-luna"), ("sol", "gpt-6.2-sol")):
        check_activation(load(HERE / f"activation-{slug}.json"), model)
    first = {"gpt-5.6-luna", "gpt-6-luna"}
    second = {"gpt-6.1-terra", "gpt-6.2-sol"}
    historical = study("holdouts.json", "results.json", first) + study("practice.json", "practice-results.json", second)

    trials = load(HERE / "activation-repeat.json")
    snapshot = trials["runtimeHash"]
    require(re.fullmatch("[0-9a-f]{64}", snapshot), "runtime hash")
    if snapshot != runtime_hash():
        require("--require-current" not in sys.argv, "runtime changed since comparison")
        print("Recorded evaluations predate this runtime. Rerun before making current-version claims.")
    else:
        require(trials["entryHash"] == sha256((SKILL / "SKILL.md").read_bytes()).hexdigest(), "entry point")
    conditions = {"default": None, "alone": "alone", "descriptions": "show_descriptions",
                  "guided": "guided", "routed": "routed", "sol": None}
    require(set(trials["runs"]) == set(conditions), "activation matrix")
    for name, setting in conditions.items():
        runs = trials["runs"][name]
        require(len(runs) == 2, "expected two repetitions")
        for item in runs:
            check_activation(item, "gpt-6.2-sol" if name == "sol" else "gpt-6-luna")
            require(item["runtimeHash"] == snapshot and item["entryHash"] == trials["entryHash"],
                    "mixed activation snapshots")
            flags = item["conditions"]
            require(set(flags) in ({"alone", "guided", "show_descriptions"},
                                   {"alone", "guided", "show_descriptions", "routed"})
                    and all(v is (k == setting) for k, v in flags.items())
                    and (setting is None or setting in flags), "activation condition mismatch")
    repeat = (study("holdouts.json", "repeat-results.json", first, snapshot)
              + study("practice.json", "repeat-practice-results.json", second, snapshot))
    return f"{repeat} repeat pairs and {historical} historical"


def proxy():
    folder = SKILL / "references/examples/Proxy"
    config = load(folder / "devproxyrc.json")
    require(config["asSystemProxy"] is False and config["apiIpAddress"] == config["ipAddress"] == "127.0.0.1",
            "proxy scope")
    require(config["urlsToWatch"] == ["http://resilience.invalid/*"] and
            config["mock"]["blockUnmockedRequests"] is True, "proxy allowlist")
    mocks = load(folder / config["mock"]["mocksFile"])["mocks"]
    require(all(urlsplit(m["request"]["url"]).netloc == "resilience.invalid" for m in mocks), "mock URLs")
    require([m["response"]["statusCode"] for m in mocks if m["request"]["method"] == "POST"] == [503],
            "payment mock")


if __name__ == "__main__":
    packaging()
    proxy()
    print(f"Packaging, proxy and links passed, {links()} source URLs, {fixtures()} cases, {evidence()} pairs")
