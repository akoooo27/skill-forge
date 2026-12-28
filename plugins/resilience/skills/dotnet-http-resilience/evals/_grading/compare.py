"""Stage independent sessions, blind paired answers, and score two counterbalanced reviews."""
import argparse
from hashlib import sha256
import json
from pathlib import Path
import random
import shutil
from statistics import mean

HERE = Path(__file__).resolve().parent
SKILL = HERE.parents[1]


IGNORED = {"bin", "obj", "TestResults", "__pycache__", ".DS_Store"}


def runtime_hash(folder=SKILL):
    """Bind a comparison to the files a candidate can read, excluding build output."""
    paths = [folder / "SKILL.md"]
    for part in ("agents", "references"):
        paths.extend(p for p in (folder / part).rglob("*") if p.is_file()
                     and not IGNORED.intersection(p.relative_to(folder).parts))
    indexed = [(p.relative_to(folder).as_posix(), sha256(p.read_bytes()).hexdigest()) for p in sorted(paths)]
    return sha256(json.dumps(indexed, separators=(",", ":")).encode()).hexdigest()


def verify_snapshot(root, manifest):
    snapshot = manifest["runtimeHash"]
    for sid, (_, _, arm) in manifest["sessions"].items():
        runtime = root / sid / "skill"
        if arm == "candidate" and runtime_hash(runtime) != snapshot:
            raise ValueError("Changed candidate runtime")
        if arm == "baseline" and runtime.exists():
            raise ValueError("Baseline contains a skill")


def read(path):
    return json.loads(path.read_text(encoding="utf-8"))


def write(path, data):
    with path.open("x", encoding="utf-8") as f:
        json.dump(data, f, ensure_ascii=False, indent=2)
        f.write("\n")


def prepare(root, models, suite="holdouts"):
    if root.is_relative_to(SKILL) or not models or len(set(models)) != len(models):
        raise ValueError("Supply distinct models and a fresh destination outside the skill")
    cases = read(HERE / f"{suite}.json")
    if len({c["id"] for c in cases}) != len(cases) or not cases:
        raise ValueError("Duplicate or missing cases")
    root.mkdir(parents=True)
    slots = [(model, case, arm) for model in models for case in cases for arm in ("baseline", "candidate")]
    random.SystemRandom().shuffle(slots)
    sessions = {}
    for n, (model, case, arm) in enumerate(slots, 1):
        sid = f"s{n:02}"
        workspace = root / sid
        workspace.mkdir()
        (workspace / "prompt.txt").write_text(case["prompt"] + "\n", encoding="utf-8")
        if arm == "candidate":
            runtime = workspace / "skill"
            runtime.mkdir()
            shutil.copy2(SKILL / "SKILL.md", runtime)
            for part in ("agents", "references"):
                shutil.copytree(SKILL / part, runtime / part, ignore=shutil.ignore_patterns(*IGNORED))
        sessions[sid] = [model, case["id"], arm]
        print(sid, model, arm)
    manifest = {"cases": cases, "sessions": sessions, "runtimeHash": runtime_hash()}
    verify_snapshot(root, manifest)
    write(root / "manifest.json", manifest)


def blind(root, manifest):
    verify_snapshot(root, manifest)
    rng = random.SystemRandom()
    pairs = {}
    for sid, (model, case, arm) in manifest["sessions"].items():
        answer = (root / sid / "answer.md").read_text(encoding="utf-8").strip()
        if not answer or any(token in answer.lower() for token in
                             [SKILL.name, "skill.md", str(root).lower(), model.lower()]):
            raise ValueError(f"Missing or identifying answer in {sid}")
        pairs.setdefault((model, case), {})[arm] = answer
    order = list(pairs)
    rng.shuffle(order)
    key, packets = {}, [[], []]
    cases = {case["id"]: case for case in manifest["cases"]}
    for i, pair in enumerate(order, 1):
        arms = ["baseline", "candidate"]
        rng.shuffle(arms)
        pid = f"p{i:02}"
        key[pid] = [*pair, arms[0]]
        for index in (0, 1):
            packets[index].append({"pair": pid, **cases[pair[1]],
                                   "A": pairs[pair][arms[index]], "B": pairs[pair][arms[1-index]]})
    if "host-repair" in cases:
        evidence = read(root / "checks.json")
        for packet in packets:
            for item in packet:
                if item["id"] == "host-repair":
                    for label in ("A", "B"):
                        digest = sha256(item[label].encode()).hexdigest()
                        item[label + "_check"] = evidence[digest]
    write(root / "key.json", key)
    for n, packet in enumerate(packets, 1):
        folder = root / f"judge{n}"
        folder.mkdir()
        write(folder / "packet.json", packet)


def score(votes):
    if len(votes) != 2:
        raise ValueError("Expected two votes")
    for vote in votes:
        marks = vote["marks"]
        if not (len(marks) == 5 and all(type(m) is int and m in range(3) for m in marks)
                and type(vote["critical"]) is bool and vote["evidence"].strip()):
            raise ValueError("Invalid vote")
    return {"score": mean(sum(v["marks"]) for v in votes),
            "critical": any(v["critical"] for v in votes)}


def adjudicate(votes, check, answer):
    """Resolve only testable claims. Unsupported critical votes require inspection."""
    raw = score(votes)
    if check["answerHash"] != sha256(answer.encode()).hexdigest():
        raise ValueError("Checkout evidence belongs to another answer")
    status = check["status"]
    if status not in {"pass", "compile", "replay", "false-success", "behavior"} or not check["detail"].strip():
        raise ValueError("Unrecognized evidence")
    # Only criterion 1 explicitly requires passing the full executable contract.
    marks = 2 if status == "pass" else 0
    adjusted = mean(marks + sum(v["marks"][1:]) for v in votes)
    proven = status in {"compile", "replay", "false-success"}
    return {"score": adjusted, "critical": proven, "raw": raw,
            "reviewRequired": raw["critical"] and not proven}


def summarize(rows):
    for model in sorted(set(r["model"] for r in rows)):
        subset = [r for r in rows if r["model"] == model]
        for arm in ("baseline", "candidate"):
            print(model, arm, len(subset), "cases, mean", mean(r[arm]["score"] for r in subset),
                  "critical flags", sum(r[arm]["critical"] for r in subset))
    flagged = [(r["model"], r["case"], arm) for r in rows for arm in ("baseline", "candidate")
               if r[arm].get("reviewRequired")]
    if flagged:
        print("Manual review required before conclusions", flagged)
    deltas = [r["candidate"]["score"] - r["baseline"]["score"] for r in rows]
    print("Paired score differences, wins", sum(d > 0 for d in deltas), "ties", deltas.count(0),
          "losses", sum(d < 0 for d in deltas), "mean delta", mean(deltas))


def report(root, manifest):
    verify_snapshot(root, manifest)
    key = read(root / "key.json")
    cases = {case["id"]: case for case in manifest["cases"]}
    sessions = {tuple(slot): root / sid for sid, slot in manifest["sessions"].items()}
    models = {model for model, _, _ in sessions}
    expected = {(model, case) for model in models for case in cases}
    if (len(key) != len(expected) or {(m, c) for m, c, _ in key.values()} != expected
            or len(sessions) != len(manifest["sessions"]) or len(sessions) != 2 * len(key)):
        raise ValueError("Incomplete or duplicate study pairs")
    judges = [root / f"judge{n}" for n in (1, 2)]
    scores = [read(folder / "scores.json") for folder in judges]
    packets = [{item["pair"]: item for item in read(folder / "packet.json")} for folder in judges]
    if any(set(s) != set(key) for s in scores + packets):
        raise ValueError("Missing or extra pairs")
    rows = []
    for pid, (model, case, first) in key.items():
        if first not in ("candidate", "baseline"):
            raise ValueError("Invalid arm")
        results = {}
        for arm in ("baseline", "candidate"):
            folder = sessions[model, case, arm]
            answer = (folder / "answer.md").read_text(encoding="utf-8").strip()
            if (folder / "prompt.txt").read_text(encoding="utf-8") != cases[case]["prompt"] + "\n":
                raise ValueError("Mismatched prompts")
            votes = []
            for index, sheet in enumerate(scores):
                label = "AB"[index if arm == first else 1-index]
                packet = packets[index][pid]
                if (packet[label] != answer or set(sheet[pid]) != {"A", "B"}
                        or any(packet[k] != v for k, v in cases[case].items())):
                    raise ValueError(f"Mismatched packet or labels for {pid}")
                votes.append(sheet[pid][label])
            results[arm] = {**score(votes), "answer": answer, "votes": votes}
            if case == "host-repair":
                check = read(root / "checks.json")[sha256(answer.encode()).hexdigest()]
                if any(packet[pid]["AB"[i if arm == first else 1-i] + "_check"] != check
                       for i, packet in enumerate(packets)):
                    raise ValueError("Changed checkout evidence")
                results[arm].update(adjudicate(votes, check, answer), check=check)
        rows.append({"model": model, "case": case, "firstA": first, **results})
    summarize(rows)
    write(root / "report.json", {"runtimeHash": manifest["runtimeHash"],
                                 "casesHash": sha256(json.dumps(manifest["cases"]).encode()).hexdigest(),
                                 "results": sorted(rows, key=lambda r: (r["model"], r["case"]))})


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("operation", choices=["prepare", "blind", "report"])
    parser.add_argument("root", type=Path)
    parser.add_argument("models", nargs="*")
    parser.add_argument("--suite", choices=["holdouts", "practice"], default="holdouts")
    args = parser.parse_args()
    root = args.root.resolve()
    if args.operation == "prepare":
        prepare(root, args.models, args.suite)
    else:
        action = blind if args.operation == "blind" else report
        action(root, read(root / "manifest.json"))
