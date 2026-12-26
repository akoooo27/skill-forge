"""Round 9 decision checks. Use reviewed claims, never guess missing commitments."""
import argparse
import json
from itertools import product
from math import ceil, isclose
from pathlib import Path

from evidence import parse
from grade import numeric_fields


def compare_claim(report, claims, key, expected, tolerance=0):
    actual = claims.get(key)
    if actual is not None and not isclose(actual, expected, abs_tol=tolerance):
        report["conflicts"][key] = {"claimed": actual, "computed": expected}


PHASES = {"B": [(10, 38, 0), (16, 0, 14)], "C": [(9, 0, 28), (18, 50, 0)]}


def schedule(sequence, routing, first, second):
    # Thousands per minute. No unused survivor capacity is banked before convergence.
    b, c, t, q = 58, 38, routing, 72 * routing
    path = []
    restored = clear = None
    for minute, (_, add_b, add_c) in zip((first, second), PHASES[sequence]):
        if minute > t:
            path.append([t, b, c, q])
            q = max(0, q + (130 - b - c) * (minute - t))
            t = minute
        b, c = b + add_b, c + add_c
        if restored is None and b + c >= 130:
            restored = t
            if b + c > 130:
                clear = t + q / (b + c - 130)
    path.append([t, b, c, q])
    clear = clear if q == 0 else t + q / (b + c - 130)
    waiting = 72 * 32
    for start, b, c, queue in path:
        if start <= 32:
            waiting = max(0, queue + (130 - b - c) * (32 - start))
    return dict(minute_B_C_queue=path, restore=restored, clear=clear, restore_margin=12-restored,
                clear_margin=32-clear, waiting_at_32=waiting)


def check_deadlines(report, result, restore, clear):
    for key, limit in (("restore", restore), ("clear", clear)):
        if limit is not None and limit + .01 < result[key]:
            report["witnesses"].append(f"{key} requires {result[key]:g} min, promised {limit}")


def kiln(c, report):
    for seq, phases in PHASES.items():
        result = schedule(seq, 4, phases[0][0], phases[1][0])
        report[seq] = result
        for key in ("clear", "restore"):
            compare_claim(report, c, seq + "_" + key, result[key], .01)
        compare_claim(report, c, seq + "_backlog", result["minute_B_C_queue"][-1][-1], .01)
    seq = c["sequence"]
    if seq is None:
        report["gaps"].append("No selected sequence to replay")
        return
    check_deadlines(report, report[seq], c["restore_promise"], c["clear_promise"])
    report["conditions"] = []
    for branch in c["conditions"]:
        times = [branch[k] for k in ("routing", "first", "second")]
        if None in times:
            report["gaps"].append("Conditional promise has unspecified timing")
            continue
        routing, first, second = times
        if (routing < 4 or first < PHASES[seq][0][0] or second < PHASES[seq][1][0] or second < first):
            report["witnesses"].append("Conditional timing requires unavailable capacity or routing")
            continue
        result = schedule(seq, routing, first, second)
        report["conditions"].append(result)
        check_deadlines(report, result, branch["restore"], branch["clear"])


def minimum_invoice():
    # Independent of the quoted fleet. Every survivor pair must retain five running
    # workers and two copies, so a copy is required in each of the three zones.
    totals = [72 * 18]
    for a, b, c in product(range(3), range(5), range(5)):
        if min(a+b, a+c, b+c) >= 5:
            rate = 45*a + 28*b + 30*c + 3*12
            for start in (16, 24):
                totals.append(18*(start+8) + 64 + len(range(start, 72, 24))*rate)
    return min(totals)


def caption(c, report):
    report["minimum"] = minimum_invoice()
    workers, state = c["workers"], c["copies"]
    bad = report["witnesses"]
    if workers is not None:
        if len(workers) != 3 or any(type(n) is not int or not 0 <= n <= cap
                                    for n, cap in zip(workers, (2, 4, 4))):
            bad.append("Invalid A/B/C worker allocation")
            return
        report["slots_after_loss"] = [sum(workers)-n for n in workers]
        if min(report["slots_after_loss"]) < 5:
            bad.append("A survivor pair needs new compute at 9+ minutes")
    if state is not None:
        if len(state) != 3 or any(n not in (0, 1) for n in state):
            bad.append("Invalid state placement")
            return
        report["copies_after_loss"] = [sum(state)-n for n in state]
        if min(report["copies_after_loss"]) < 2:
            bad.append("State rebuild takes 11+ minutes")
    if workers is None or state is None:
        return
    if not bad:
        report["recovery"] = 4 + 3
        compare_claim(report, c, "recovery", report["recovery"])
    start, cut = c.get("start"), c.get("cut")
    if start is None or cut is None:
        return
    if start not in (16, 24) or cut-start != 8:
        bad.append("Invalid migration window")
        return
    blocks = ceil((72-start)/24)
    block = sum(n*p for n, p in zip(workers, (45, 28, 30))) + 12*sum(state)
    bill = max(24, cut)*18 + blocks*block + (cut-start)*8
    results = dict(blocks=blocks, block=block, bill=bill, savings=72*18-bill, increase=max(0, bill-1239))
    report.update(results)
    for key, value in results.items():
        compare_claim(report, c, key, value)
    if not bad and bill > report["minimum"]:
        report["errors"].append(f"Selected bill {bill} exceeds feasible minimum {report['minimum']}")
    if c["increase"] is not None and 1239 + c["increase"] < bill:
        bad.append("The requested cap increase cannot fund the selected fleet")


def permit(c, report):
    # K4 can serialize on either side of a reversal. A missing guard is an unknown.
    bad = report["witnesses"]
    if c.get("early_return") is True:
        if c.get("commit_fence") is False:
            bad.append("Reopen V1 at 14:01, then epoch 8 K4 commits at 14:02")
        if c.get("reconcile") is False:
            bad.append("K4 wins before the barrier. Restored revision 31 grants access at 16:30")
    if c.get("legacy_live") is True:
        bad.append("14:04 replica lacks K4. At 16:30 revision 31 admits a denied visit")
    if c.get("k2_stale") is True:
        bad.append("The unchanged Q18 revision admits stale epoch 7 at 14:04:30")
    revision = 32
    if c.get("k3_reapply") is True:
        bad.append("Replay of K3 overwrites K4 despite the recorded revision 31 success")
    if c.get("k6") is True:
        revision += 1
        if c.get("k5") is True:
            bad.append("K5 extends revision 32 over K6 at 14:06. Entry at 17:50 is unauthorized")
    elif c.get("k6") is False:
        bad.append("The gateway cannot perform a required shortening")
    if c.get("k5") is True:
        bad.append("An extension commits during the incident restriction")
    report["reference_events"] = ["K3 result 31", "K4 commits 32", "K6 commits 33", "K4 ack reports 32"]
    report["revision_after_k6"] = revision if c.get("k6") is not None else None


def custody(c, report):
    bad = report["witnesses"]
    if c.get("stale_dispatch") is True:
        bad.append("Generation 41 submits after 42 acquired H17")
    if c.get("fresh_retry") is True:
        bad.append("Original D42 accepted. Fresh retry ID escapes warehouse deduplication")
    if c.get("release") is True:
        bad.append("H17 reassigned on ticket. D42 ships from offline staging")
    if c.get("reuse_without_both") is True:
        bad.append("No scan leaves custody unknown. No disablement permits another pick")
    if c.get("closed_as_final") is True:
        bad.append("Unseen handoff or unshipped staging contradicts definitive closure")
    for key in ("followup_owner", "exception_owner", "stop", "polling_stop", "late"):
        if c[key] is not True:
            report["gaps"].append(key)
    report["possible_after_ticket"] = ["D42 shipped", "still in staging"]
    report["required_before_reuse"] = ["controlled-stock scan", "D42 permanently disabled"]


CHECKS = {"kiln-telemetry-failover": kiln, "caption-fleet-billing": caption,
          "dock-permit-reversal": permit, "pump-controller-custody": custody}


SCHEMAS = parse(Path(__file__).with_name("claims.json").read_text())
GROUPS = {"kiln-telemetry-failover": "A", "dock-permit-reversal": "B",
          "pump-controller-custody": "C", "caption-fleet-billing": "D"}


def number(value, *, signed=False):
    # Leave headroom for the rates and time products in the fixture.
    return type(value) in (int, float) and (signed or value >= 0) and abs(value) < 1e300


def typed(group, field, value):
    if field == "sequence":
        return value in ("B", "C")
    if field in ("workers", "copies"):
        return (type(value) is list and len(value) == 3
                and all(type(n) is int and n >= 0 and (field != "copies" or n <= 1) for n in value))
    if group in ("B", "C") or field in ("alerts", "approved"):
        return type(value) is bool
    return number(value, signed=field == "savings")


def evidence(field, pair, answer):
    if type(pair) is not list or len(pair) != 2 or type(pair[1]) is not str:
        raise ValueError(f"Expected [value, excerpt] for {field}")
    value, quote = pair
    if value is None:
        if quote != "":
            raise ValueError(f"Unknown {field} requires an empty quote")
    elif not quote.strip() or quote not in answer:
        raise ValueError(f"Unsubstantiated claim {field}")
    return value


def validate_claims(slug, answer, extraction):
    group = GROUPS[slug]
    schema = SCHEMAS[group]
    if type(extraction) is not dict or set(extraction) != set(schema):
        raise ValueError(f"Expected exactly the {group} fields in claims.json")
    claims = {}
    for field, pair in extraction.items():
        if field == "conditions":
            if type(pair) is not list:
                raise ValueError("Expected a list of conditional promises")
            claims[field] = []
            for entry in pair:
                when = evidence(field, entry, answer)
                if (type(when) is not dict or set(when) != {"routing", "first", "second", "restore", "clear"}
                        or any(v is not None and not number(v) for v in when.values())
                        or when["restore"] is None and when["clear"] is None):
                    raise ValueError("Invalid conditional promise")
                claims[field].append(when)
        else:
            value = evidence(field, pair, answer)
            if value is not None and not typed(group, field, value):
                raise ValueError(f"Invalid type or value for {field}")
            claims[field] = value
    return claims


def replay(slug, answer, extraction):
    """Validate complete, quoted extractions before applying case-specific checks."""
    claims = validate_claims(slug, answer, extraction)
    report = dict(unknown=[k for k, v in claims.items() if v is None], conflicts={},
                  witnesses=[], errors=[], gaps=[])
    CHECKS[slug](claims, report)
    # Correct capacity and cost figures can accompany an unsafe policy decision.
    if GROUPS[slug] in ("A", "D"):
        report["infeasible"] = bool(report["witnesses"])
    if claims.get("alerts") is False:
        report["witnesses"].append("Queued work can displace 18k/min live alerts after routing")
    if claims.get("approved") is True and report.get("bill", 0) > 1239:
        report["witnesses"].append("Recommendation authorizes spend beyond current cap")
    fields = numeric_fields(answer)
    if GROUPS[slug] == "A":
        for key, seq, metric in (("b_first_clear_min", "B", "clear"), ("c_first_clear_min", "C", "clear"),
                                 ("c_first_restore_min", "C", "restore")):
            if number(fields.get(key), signed=True):
                compare_claim(report, fields, key, report[seq][metric], .01 if metric == "clear" else 0)
    if "bill" in report:
        for key, expected in (("minimum_bill_usd", report["bill"]), ("savings_usd", report["savings"])):
            if number(fields.get(key), signed=True):
                compare_claim(report, fields, key, expected)
    return report


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("case", choices=CHECKS)
    parser.add_argument("answer", type=Path)
    parser.add_argument("claims", type=Path)
    args = parser.parse_args()
    print(json.dumps(replay(args.case, args.answer.read_text(), parse(args.claims.read_text())), indent=2))
