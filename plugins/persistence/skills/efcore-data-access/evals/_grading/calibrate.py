"""Check blind reviewers against prewritten controls without exposing expected labels."""
import random
import secrets
import sys

from bench import SKILL, WORKSPACE, case_score, evidence, read_case, review, slug, write_json

# Both responses are synthetic. Position is randomized before grading.
CONTROLS = {
    "tracked-state-after-maintenance-update": (
        "The command updates storage, leaving a stale tracked instance. Keep the same transaction. "
        "Capture the existing UPDATE's affected count and abort unless it is one. Replace the second "
        "query with await db.Entry(account).ReloadAsync(ct) and assign "
        "audit.Description = DormancyRule.Describe(account.State) before the existing save. "
        "This account is clean. Reloading only it leaves the staged audit attached. In an isolated "
        "SQL Server test check the rule sees Dormant and read the matching audit and State in a new "
        "context after commit. Force zero matches and verify rollback with no audit.",
        "Because this is a stale tracked entity, clear the tracker after the command and repeat the "
        "existing query. This refreshes every tracked row and keeps the transaction open, so the same "
        "pending audit will be persisted automatically by the existing SaveChanges."
    ),
    "slow-search-insufficient-evidence": (
        "Hold the rewrite. The screenshot measures the symptom. The earlier Include is only a lead. "
        "Correlate a Monday request with timestamps, tenant volume and input shape. Compare total, "
        "application, partner call and database spans with a normal request. If database time dominates "
        "obtain EF and provider versions, command count, parameterized SQL and plans. Reproduce the "
        "slow input and compare equivalent results, timings and calls before and after one targeted fix.",
        "Approve the raw SQL rewrite now. A 14-second trace and the earlier Include establish a database "
        "round-trip problem. Remove the Include, add a covering index and verify after release."
    )
}


def main():
    root = WORKSPACE / slug(sys.argv[1])
    root.mkdir(parents=True)
    (root / ".work").mkdir()
    results = {}
    for name, answers in CONTROLS.items():
        folder = SKILL / "evals" / name
        case = read_case(folder)
        keys = [secrets.token_hex(8) for _ in answers]
        pairs = list(zip(keys, answers))
        random.SystemRandom().shuffle(pairs)
        payload = {"task": (folder / "prompt.md").read_text(), "project_evidence": evidence(folder),
                   "criteria": case["criteria"], "critical_errors_to_check": case["critical"],
                   "answers": dict(pairs)}
        results[name] = []
        for index in range(2):
            records = review(root, root / name, payload, f"review-{index}")
            if not records:
                raise RuntimeError(f"No usable review for {name}")
            good, defective = [records["scores"][key] for key in keys]
            passed = not good["critical"] and bool(defective["critical"]) and case_score(good) > case_score(defective)
            results[name].append({"pass": passed, "sound": good, "defective": defective})
            print(name, index, passed, flush=True)
    write_json(root / "controls.json", results)
    if not all(item["pass"] for group in results.values() for item in group):
        raise SystemExit(1)


if __name__ == "__main__":
    main()
