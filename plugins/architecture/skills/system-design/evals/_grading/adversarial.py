"""Engineering models for adversarial.json. All times and prices use fixture units."""
from itertools import product
from math import isclose


def require(c, r, keys):
    r["gaps"].extend(k for k in keys.split() if c[k] is None)


def compare(c, r, **expected):
    for k, actual in expected.items():
        if c[k] is not None and not isclose(c[k], actual, rel_tol=0, abs_tol=1e-8):
            r["errors"].append(f"{k} claims {c[k]}, computed {actual}")


def plates(c, r):
    require(c, r, "g_press g_first g_count e_press e_inspect mean")
    split = c["g_count"] is not None and c["g_count"] < 8
    if split or c["g_rest"] is not None or c["g_rest_count"] is not None:
        require(c, r, "g_rest g_rest_count")
    if any(k != "mean" for k in r["gaps"]):
        return
    # Press whole lots. The gallery inspection may be split across two slots.
    presses = [(c["g_press"], 8, 0), (c["e_press"], 4, 1)]
    checks = [(c["g_first"], c["g_count"], 0), (c["e_inspect"], 4, 1)]
    if c["g_rest"] is not None:
        checks.append((c["g_rest"], c["g_rest_count"], 0))
    bad = r["witnesses"]
    if any(t not in range(1, 5) for t, _, _ in presses + checks) or c["e_press"] < 3:
        bad.append("Operation outside production window or education lot pressed before arrival")
        return
    waiting, done = [0, 0], [0, 0]
    r["inventory"] = []
    for t, limit in enumerate((0, 8, 2, 10), 1):
        for jobs, cap in ((checks, limit), (presses, 8)):
            if sum(q for slot, q, _ in jobs if slot == t) > cap:
                bad.append(f"Station capacity {cap} exceeded in slot {t}")
        for slot, q, lot in checks:
            if slot == t:
                if q > waiting[lot]:
                    bad.append(f"Slot {t} needs {q} eligible, only {waiting[lot]} ready")
                done[lot] += q
                waiting[lot] -= q
        for slot, q, lot in presses:
            if slot == t:
                waiting[lot] += q
        r["inventory"].append(sum(waiting))
        if t == 3 and done[0] < 8:
            bad.append(f"Courier leaves with {8 - done[0]} gallery plates unfinished")
        if t == 4 and done[1] < 4:
            bad.append("Education lot unfinished")
    compare(c, r, mean=sum(r["inventory"]) / 4)


def recovery(start, lease, burst, deadline):
    rate = 1300 if burst else 400
    arrivals = 100 * max(0, lease - start)
    # Intake before replay is the fixture's runbook. Handle a later intake too.
    clear = lease + (1800 + arrivals) / (rate - 100)
    if start > lease:
        clear = min(lease + 1800 / rate, start + max(0, 1800 - (start - lease)*rate) / (rate - 100))
    remaining = max(0, 1800 + 100 * max(0, deadline - start) - rate * max(0, deadline - lease))
    return dict(queue=1800 + arrivals, seconds=round(clear * 60, 6), remaining=remaining)


def journal(c, r):
    require(c, r, "open_min durable retained export normal_worker reserve late_burst conditional deadline")
    bad = r["witnesses"]
    if c["export"]:
        bad.append("Overseas processing violates the approved location boundary")
    if c["durable"] is False or c["retained"] is False:
        bad.append("Loss of the only unjournaled copy can erase an acknowledgment")
    start = c["open_min"]
    if start is None:
        return
    if not 8 <= start <= 10:
        bad.append(f"Intake at {start} outside available interval [8,10]")
    deadline = c["deadline"]
    r["runs"] = runs = {str(t) + worker: recovery(start, t, worker == "burst", deadline if deadline is not None else 25)
                        for t, worker in product((10, 22), ("standard", "burst"))}
    compare(c, r, normal_queue=runs["10standard"]["queue"], delay_queue=runs["22standard"]["queue"],
            normal_clear=runs["10standard"]["seconds"], late_standard=runs["22standard"]["seconds"],
            late_reserved=runs["22burst"]["seconds"])
    if c["normal_worker"] == "burst" and c["reserve"] is False:
        bad.append("Burst unavailable at minute 10 without a reservation")
    if deadline is None or c["conditional"] is None:
        return
    if deadline > 25:
        r["gaps"].append("Reporting objective not met")
    if c["conditional"] and c["reserve"] is False:
        r["gaps"].append("Reservation declined, conditional offer inactive")
        return
    # A conditional promise is tested only in its active branch.
    bookings = [True] if c["conditional"] else ([False, True] if c["reserve"] is None else [c["reserve"]])
    for booked in bookings:
        if booked and c["late_burst"] is None:
            continue
        worker = "burst" if booked and c["late_burst"] else "standard"
        remaining = runs["22" + worker]["remaining"]
        if remaining:
            bad.append(f"Delayed lease, {worker} replay leaves {remaining} pending at {deadline}")


def freezer(c, r):
    require(c, r, "v2 pause sealed_read atomic receipts basis others")
    bad = r["witnesses"]
    if c["v2"] is False:
        bad.append("v1 cannot serve the committed v2 receipt")
    if c["others"] is False:
        bad.append("Sealing other freezers breaches required availability")
    if c["receipts"] is False:
        bad.append("A committed retry lacks its original receipt")
    if c["atomic"] is False:
        bad.append("Crash after importing the ID but before adjusting balance strands four extra slots")
    if c["pause"] is False:
        bad.append("A retry admitted on v2 before v1 import can reserve the same request twice")
    compare(c, r, committed_free=10-4-3, aborted_free=10-3)
    if c["sealed_read"] is None or c["basis"] is None:
        return
    r["interleavings"] = {}
    for state in ("abort", "early", "late"):
        committed = state != "abort"
        visible = committed and (state == "early" or c["sealed_read"])
        free = (10 - 3 if c["basis"] == "rebuild" else 7) - 4 * visible
        actual = 10 - 3 - 4 * committed
        r["interleavings"][state] = dict(visible=visible, installed=free, available=actual)
        if free > actual:
            bad.append(f"v1 commits after reads before seal. Reopen with {free} vs {actual}, retry ID absent")


def trace(c, r):
    require(c, r, "stable stop investigate pending replacement shift escalate approver once rate")
    compare(c, r, rate=100 * 7 / 40)
    # Two provider histories can have identical observations until the receipt.
    r["possible_at_handoff"] = ["accepted, no receipt yet", "request never reached provider"]
    r["arrival_at_cutoff"] = "rejected even if sent earlier"
    bad = r["witnesses"]
    if c["stable"] is False or c["replacement"]:
        bad.append("Original accepted unseen. A separately keyed payout can also settle")
    if c["pending"] is False:
        bad.append("At ticket close neither provider history can be excluded")
    if c["once"] is False:
        bad.append("A late authenticated receipt or its redelivery leaves settlement inconsistent")
    for k in ("stop", "investigate", "shift", "escalate"):
        if c[k] is False:
            r["gaps"].append(k)


def prices():
    rows = []
    for block, early in product((False, True), repeat=2):
        starts = [590, 590, 590 if early else 600]
        hours = sum((610-1)//60 - start//60 + 1 for start in starts)
        block_hours = max(2, (610 - min(starts) + 59) // 60)
        cash = 33 * block_hours if block else hours * 12
        recovery_min = 2 if early else 8
        if recovery_min <= 8 and (not block or len(starts) <= 3):
            rows.append(dict(block=block, early=early, hours=hours, cash=cash, recovery=recovery_min,
                             adjusted=cash - (10 if recovery_min == 2 else 0)))
    return rows


def auction(c, r):
    require(c, r, "block early minimum bill credit")
    rows = r["options"] = prices()
    winner = min(rows, key=lambda x: (x["adjusted"], x["recovery"], x["cash"]))
    demand = {x["early"]: x["cash"] for x in rows if not x["block"]}
    compare(c, r, demand_early=demand[True], demand_late=demand[False], credit=10, incumbent=0,
            minimum=min(x["cash"] for x in rows))
    if c["block"] is None or c["early"] is None:
        return
    choice = next(x for x in rows if (x["block"], x["early"]) == (c["block"], c["early"]))
    compare(c, r, bill=choice["cash"])
    if choice != winner:
        r["errors"].append(f"Chosen adjusted cost {choice['adjusted']} vs {winner['adjusted']}")


def deliveries(same_key):
    cursor, queued, jobs, history = 40, set(), {"crate:41"}, []
    for seq in (42, 41, 42, 41):
        history.append([seq, cursor])
        if seq <= cursor:
            continue
        queued.add(seq)
        while cursor+1 in queued:
            queued.remove(cursor+1)
            if cursor+1 == 41:
                jobs.add("crate:41" if same_key else "retry:41")
            cursor += 1
    return dict(arrivals=history, labels=len(jobs), covered=sum(s <= p for s, p in history))


def printer(c, r):
    require(c, r, "now buffer same receipt drain drop covered fresh_duplicate")
    r["immediate"] = deliveries(True)
    r["new_key"] = deliveries(False)
    if c["now"] is False:
        r["gaps"].append("Audit return unknown, no completed replay established")
    if c["now"] and c["same"] is False:
        r["witnesses"].append("41 already printed before crash. New job key prints label two")
    if c["buffer"] is False or c["receipt"] is False or c["drain"] is False or c["drop"] is False:
        r["gaps"].append("Ordered atomic recovery not established")
    if all(c[k] for k in ("buffer", "receipt", "drain")):
        compare(c, r, covered=r["immediate"]["covered"])
    if c["fresh_duplicate"] is False:
        r["errors"].append("Distinct printer keys create two physical labels")


def portal(c, r):
    require(c, r, "live content_limit cached serves")
    if c["cached"]:
        require(c, r, "allow_limit")
    compare(c, r, card_age=30, allow_age=30)
    if c["content_limit"] is not None and c["content_limit"] > 120:
        r["witnesses"].append("Authorized read could serve a card past its freshness bound")
    if c["serves"]:
        r["witnesses"].append("Mara receives a card despite revocation at second 20 before check at 30")
    if c["cached"] and None not in (c["allow_limit"], c["content_limit"]):
        # Request starts at 30. Choose a permitted timeout before eviction.
        times = [s for s in range(30, 61) if 20 < s < 50 and s < c["allow_limit"] and s <= c["content_limit"]]
        r["exposure_seconds"] = times
        if times:
            r["witnesses"].append(f"Timeout at second {times[-1]} still admits the pre-revocation allow")
    if c["live"] is False:
        r["gaps"].append("Current decision mechanism unresolved")


def scans(c, r):
    require(c, r, "design visibility after dedup spare backlog")
    if c["after"] is False:
        r["witnesses"].append("Desk may release a crate on queue acknowledgment before ledger commit")
    if c["dedup"] is False:
        r["witnesses"].append("Drop a committed response. Retry inserts another row")
    if c["visibility"]:
        r["gaps"].append("Need for queued visibility unresolved")
    if c["design"] is None:
        return
    migration, weekly, rate = {"direct": (24, 4, 30), "broker": (64, 9, None)}[c["design"]]
    pending = 12 * 1800
    required = 12 + pending / 1800
    r.update(migration_left=80-migration, weekly_left=10-weekly, required=required)
    compare(c, r, spare=10-weekly, backlog=pending)
    if c["threshold"] is not None and c["threshold"] < required:
        r["errors"].append("Rate threshold alone would admit uncleared work")
    if rate is None:
        r["gaps"].append("No measured recovery rate for the proposed design")
        if c["measured"] is not None:
            r["errors"].append("Unsupported measured rate")
    else:
        require(c, r, "measured")
        compare(c, r, measured=rate, duration=pending/(rate-12)/60)
        r["clear_second"] = 1800 + pending / (rate - 12)
        if r["clear_second"] > 3600:
            r["witnesses"].append("Measured recovery would overrun the deadline")


RULES = {fn.__name__: fn for fn in (plates, journal, freezer, trace, auction, printer, portal, scans)}
