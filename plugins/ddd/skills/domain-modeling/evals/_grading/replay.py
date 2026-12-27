"""Replay reviewed mechanisms or run the reference fixtures and their negative controls."""
import argparse
from concurrent.futures import ThreadPoolExecutor
from contextlib import closing
import json
from pathlib import Path
import sqlite3
from tempfile import TemporaryDirectory
from threading import Barrier


CHOICES = {
    "reusable-drum-deposits": {"update": ("guard_unresolved", "unconditional")},
    "district-heat-reading-refactor": {
        "coverage": ("installation_history", "installation_endpoints", "observed_extrema"),
    },
    "foster-application-retry": {"receipt": ("all_results", "insert_only")},
    "screenprinting-deposit-recovery": {"completion": ("on_settlement", "on_acceptance")},
    "court-interpreter-desk": {
        "phase": ("check_started", "serialized_only"),
        "history": ("append_old", "append_new"),
        "reason": ("require_nonblank", "allow_spaces"),
    },
    "marionette-repair-estimate-review": {
        "approval": ("verify_seen", "approve_current"),
        "start": ("compare_revision", "check_boolean"),
    },
    "food-pantry-pickup": {
        "refusal": ("commit_receipt", "rollback_receipt"),
        "retry": ("guard_then_lookup", "unguarded_lookup"),
    },
    "equipment-loan-refactor": {"quota": ("serialize_member", "tool_lock_only")},
    "hotel": {
        "nights": ("half_open", "closed"),
        "inventory": ("atomic_shared_nights", "booking_version_replica", "independent_night_commits"),
        "retry": ("durable_bound_intent", "unbound_intent", "new_booking", "lookup_before_lock", "unscoped_reply"),
    },
    "refund": {
        "allowance": ("atomic_includes_unresolved", "paid_only", "stale_read"),
        "identity": ("merchant_bound_intent", "request_only", "unbound_intent"),
        "dispatch": ("durable_one_shot", "durable_bounded_retry", "blind_retry", "send_then_mark",
                     "check_before_queue"),
        "settlement": ("verified_terminal_evidence", "release_on_timeout"),
    },
}
REFERENCES = {
    case: {field: options[0] for field, options in fields.items()}
    for case, fields in CHOICES.items()
}
ASSUMPTIONS = {
    "reusable-drum-deposits": [
        "Two workers start while the same refund is pending. One times out and writes last.",
        "The other may already have committed a terminal provider result for the same key.",
        "This SQLite replay orders the local writes explicitly. It does not simulate delivery.",
    ],
    "district-heat-reading-refactor": [
        "Installation history covers days 0 through 10 on meter A and 10 through 20 on meter B.",
        "Day 10 has both the final reading on A and the opening reading on B.",
        "Each meter is installed only once in this example. A decrease anywhere requires review.",
    ],
    "foster-application-retry": [
        "For one person and dog, a second submission B returns the existing waiting application.",
        "That response is lost. The first application closes before the next submission.",
        "The other valid policy of rejecting B is outside this fixture.",
    ],
    "screenprinting-deposit-recovery": [
        "Here the processor accepts a request for processing before it confirms settlement.",
        "All observations concern the same refund. A delayed acceptance follows final settlement.",
        "Providers for which acceptance itself guarantees completion have a different contract.",
    ],
    "court-interpreter-desk": [
        "Start and replacement are serialized. A hearing currently has interpreter A.",
        "Replacement would assign B. A rejected replacement leaves history and assignment intact.",
    ],
    "marionette-repair-estimate-review": [
        "The customer saw revision 7. An edit changes the current revision to 8.",
        "Each operation is atomic. No other mechanism invalidates approval on edit.",
    ],
    "food-pantry-pickup": [
        "One request for twelve units must repeat its original decision after capacity returns.",
        "A storage fault before commit must preserve neither a deduction nor a receipt.",
        "Two copies see 24 available units. For the negative control both query before either "
        "allocation and there is no uniqueness constraint or later receipt check.",
    ],
    "equipment-loan-refactor": [
        "One member has two active loans and requests different available tools A and B.",
        "Tool locks never conflict here. Reads observe committed state, with no predicate lock, "
        "quota constraint or automatic serialization failure.",
        "Member serialization holds the same lock from before the fresh count through commit.",
    ],
    "hotel": [
        "Both desks use key 42. The unscoped control returns the first receipt by key alone.",
        "May 9 has one room in the overlap fixture. May 10 is present to test exclusion.",
        "Replica reads precede both writes. Atomic shared writes serialize in either order.",
        "The retry fixture has spare capacity so inventory alone cannot hide duplicate requests.",
        "In the in-flight retry, a receipt lookup sees only committed data. The second request "
        "waits for the first to commit before it can check inventory.",
    ],
    "refund": [
        "Amounts are integer minor units. Each merchant has its own capture of 100.",
        "The mock provider accepts a merchant/key once in each 24-hour deduplication window.",
        "A file for day D is available at the start of day D+2 in the fixture.",
        "Settlement is correlated to merchant and intent. Absence is conclusive only with complete "
        "coverage and proof that the old attempt can no longer arrive.",
        "Bounded retry assumes control of actual delivery time, including delayed workers. "
        "One-shot dispatch retains uncertainty until there is terminal evidence.",
    ],
    "warehouse": [
        "The fixture uses a temporary file-backed SQLite database, one writer transaction per "
        "connection, and one starting unit at A/filter.",
        "Two independent connections observe the same preview before either transaction begins.",
    ],
}


def check(observed, expected):
    return {"passed": observed == expected, "observed": observed, "expected": expected}


class Hotel:
    def __init__(self, options, stock):
        self.options = options
        self.stock = stock.copy()
        self.replica = stock.copy()
        self.intents = {}
        self.bookings = []

    def book(self, desk, key, arrival, departure, *, missed_receipt=False):
        intent = (arrival, departure)
        retry = self.options["retry"]
        scope = key if retry == "unscoped_reply" else (desk, key)
        stale_lookup = missed_receipt and retry == "lookup_before_lock"
        if retry != "new_booking" and not stale_lookup and scope in self.intents:
            previous, result = self.intents[scope]
            if previous != intent and retry not in ("unbound_intent", "unscoped_reply"):
                return "conflict"
            return result
        end = departure + 1 if self.options["nights"] == "closed" else departure
        nights = range(arrival, end)
        inventory = self.options["inventory"]
        if inventory != "independent_night_commits":
            visible = self.replica if inventory == "booking_version_replica" else self.stock
            if any(visible.get(night, 0) < 1 for night in nights):
                return "unavailable"
        for night in nights:
            if inventory == "independent_night_commits" and self.stock.get(night, 0) < 1:
                return "unavailable"
            self.stock[night] -= 1
        self.bookings.append((desk, key, list(nights)))
        result = len(self.bookings)
        self.intents[scope] = (intent, result)
        return result


def hotel_checks(options):
    result = {}
    stays = {"A": (7, 9), "B": (8, 10)}
    initial = {night: 1 for night in range(7, 11)}
    for first, second in (("A", "B"), ("B", "A")):
        hotel = Hotel(options, initial)
        outcomes = [hotel.book(desk, "42", *stays[desk]) for desk in (first, second)]
        expected_stock = {
            night: 1 - int(stays[first][0] <= night < stays[first][1]) for night in initial
        }
        result[f"overlap_{first.lower()}_first"] = check(
            {"outcomes": outcomes, "stock": hotel.stock, "bookings": hotel.bookings},
            {"outcomes": [1, "unavailable"], "stock": expected_stock,
             "bookings": [(first, "42", list(range(*stays[first])))]},
        )
    for missing in (False, True):
        stock = {7: 1} if missing else {7: 1, 8: 0}
        hotel = Hotel(options, stock)
        outcome = hotel.book("A", "42", 7, 9)
        result["missing_night" if missing else "unavailable_night"] = check(
            [outcome, hotel.stock, hotel.bookings], ["unavailable", stock, []]
        )
    hotel = Hotel(options, {night: 3 for night in range(7, 11)})
    original = hotel.book("A", "42", 7, 9)
    retry = hotel.book("A", "42", 7, 9)
    changed = hotel.book("A", "42", 8, 10)
    other_desk = hotel.book("B", "42", 8, 10)
    result["lost_reply_and_changed_intent"] = check(
        [original, retry, changed, other_desk, len(hotel.bookings)], [1, 1, "conflict", 2, 2]
    )
    # The retry begins before the original commits. Resume it after the wait.
    hotel = Hotel(options, initial)
    missed = ("A", "42") not in hotel.intents
    original = hotel.book("A", "42", 7, 9)
    retry = hotel.book("A", "42", 7, 9, missed_receipt=missed)
    result["retry_while_first_uncommitted"] = check(
        [original, retry, len(hotel.bookings)], [1, 1, 1]
    )
    return result


class Refunds:
    def __init__(self, options):
        self.options = options
        self.intents = {}

    def used(self, merchant):
        return sum(
            state["amount"] for state in self.intents.values()
            if state["merchant"] == merchant and state["status"] != "not_paid"
            and (self.options["allowance"] != "paid_only" or state["status"] == "paid")
        )

    def intent_key(self, merchant, request):
        if self.options["identity"] == "request_only":
            return request
        return merchant, request

    def reserve(self, merchant, request, amount, preview):
        identity = self.options["identity"]
        key = self.intent_key(merchant, request)
        if key in self.intents:
            if identity == "merchant_bound_intent" and self.intents[key]["amount"] != amount:
                return "conflict"
            return "replay"
        used = preview if self.options["allowance"] == "stale_read" else self.used(merchant)
        if used + amount > 100:
            return "limit"
        self.intents[key] = {"merchant": merchant, "amount": amount, "status": "unknown"}
        return "accepted"

    def reconcile(self, key, *, complete=False, matched=False, attempt_closed=False):
        state = self.intents[key]
        if complete and matched:
            state["status"] = "paid"
        elif (complete and attempt_closed) or self.options["settlement"] == "release_on_timeout":
            state["status"] = "not_paid"
        return state["status"]


class Provider:
    def __init__(self):
        self.payouts = []

    def send(self, merchant, key, hour, amount):
        if any(m == merchant and k == key and hour - sent < 24
               for m, k, sent, _ in self.payouts):
            return
        self.payouts.append((merchant, key, hour, amount))

    def settlement(self, day, hour):
        # Day D covers accepted arrivals [D*24, (D+1)*24). It is available
        # at the start of day D+2 in this fixture.
        if hour < (day + 2) * 24:
            return None
        return [payout for payout in self.payouts if payout[2] // 24 == day]


def retry_ambiguous(provider, key, dispatch, *, first, queued, arrival, amount):
    deadline = first + 24
    if dispatch == "durable_one_shot":
        return
    if dispatch == "durable_bounded_retry" and arrival >= deadline:
        return
    if dispatch == "check_before_queue" and queued >= deadline:
        return
    provider.send(*key, arrival, amount)


def refund_checks(options):
    ledger = Refunds(options)
    a_view = ledger.used("A")
    b_view = ledger.used("A")
    admitted = [ledger.reserve("A", request, amount, preview) for request, amount, preview
                in ((42, 60, a_view), (43, 50, b_view))]
    result = {"competing_partial_refunds": check(admitted, ["accepted", "limit"])}
    ledger = Refunds(options)
    outcomes = [ledger.reserve(merchant, request, amount, ledger.used(merchant))
                for merchant, request, amount in (
                    ("A", 42, 60), ("A", 42, 60), ("A", 42, 50), ("B", 42, 60), ("A", 44, 40)
                )]
    result["intent_identity"] = check(
        outcomes, ["accepted", "replay", "conflict", "accepted", "accepted"]
    )

    provider = Provider()
    dispatch = options["dispatch"]
    ledger = Refunds(options)
    key = ("A", 42)
    intent = ledger.intent_key(*key)
    if dispatch != "send_then_mark":
        ledger.reserve(*key, 60, 0)
    provider.send(*key, 0, 60)  # Provider accepted, worker crashed before recording reply.
    result["intent_before_send"] = check(intent in ledger.intents, True)
    if intent not in ledger.intents:
        ledger.reserve(*key, 60, 0)
    retry_ambiguous(provider, key, dispatch, first=0, queued=23, arrival=72, amount=60)
    before_settlement = ledger.intents[intent]["status"]
    complete = provider.settlement(day=0, hour=72)
    status = ledger.reconcile(
        intent, complete=complete is not None,
        matched=any(payout[:2] == key and payout[3] == 60 for payout in complete or []),
    )
    result["accepted_before_crash"] = check(
        {"before_settlement": before_settlement, "after_settlement": status,
         "payouts": provider.payouts},
        {"before_settlement": "unknown", "after_settlement": "paid",
         "payouts": [("A", 42, 0, 60)]},
    )
    provider = Provider()
    provider.send(*key, 0, 60)
    for arrival in (23, 24):
        retry_ambiguous(provider, key, dispatch, first=0, queued=23, arrival=arrival, amount=60)
    result["dedup_deadline_boundary"] = check(provider.payouts, [("A", 42, 0, 60)])

    ledger = Refunds(options)
    ledger.reserve(*key, 60, 0)
    provider = Provider()
    # The attempt could have arrived on any of days 0–2. At hour 72 the first
    # two daily files are present, but day 2 cannot establish absence yet.
    states = []
    for hour, closed in ((24, False), (72, True), (96, False), (96, True)):
        covered = all(provider.settlement(day, hour) == [] for day in range(3))
        states.append(ledger.reconcile(intent, complete=covered, attempt_closed=closed))
    result["absence_and_delayed_worker"] = check(
        states, ["unknown", "unknown", "unknown", "not_paid"]
    )
    return result


def warehouse_attempt(connection, order, sku="filter", amount=1, *, guarded=True, fail=False):
    connection.execute("BEGIN IMMEDIATE")
    try:
        existing = connection.execute(
            "SELECT sku, amount FROM reservations WHERE warehouse = 'A' AND order_id = ?", (order,)
        ).fetchone()
        if existing is not None:
            connection.rollback()
            return "replay" if existing == (sku, amount) else "conflict"
        if guarded:
            updated = connection.execute(
                "UPDATE stock SET available = available - ? "
                "WHERE warehouse = 'A' AND sku = ? AND available >= ?", (amount, sku, amount)
            ).rowcount
            if updated != 1:
                connection.rollback()
                return "unavailable"
        if fail:
            raise RuntimeError("injected failure")
        connection.execute("INSERT INTO reservations VALUES ('A', ?, ?, ?)", (order, sku, amount))
        connection.commit()
        return "accepted"
    except Exception:
        connection.rollback()
        raise


def warehouse_checks(guarded):
    with TemporaryDirectory() as folder:
        database = Path(folder) / "stock.db"
        with closing(sqlite3.connect(database)) as connection:
            connection.executescript(
                "CREATE TABLE stock (warehouse TEXT, sku TEXT, available INTEGER CHECK (available >= 0), "
                "PRIMARY KEY (warehouse, sku));"
                "CREATE TABLE reservations (warehouse TEXT, order_id TEXT, sku TEXT, amount INTEGER, "
                "PRIMARY KEY (warehouse, order_id));"
                "INSERT INTO stock VALUES ('A', 'filter', 1), ('B', 'filter', 1), ('A', 'adapter', 1);"
            )
            try:
                warehouse_attempt(connection, "failed", fail=True, guarded=guarded)
            except RuntimeError as error:
                if str(error) != "injected failure":
                    raise
            after_failure = connection.execute(
                "SELECT available FROM stock WHERE warehouse = 'A' AND sku = 'filter'"
            ).fetchone()[0]

        preview_barrier = Barrier(2, timeout=10)

        def scan(order):
            with closing(sqlite3.connect(database, timeout=10)) as connection:
                available = connection.execute(
                    "SELECT available FROM stock WHERE warehouse = 'A' AND sku = 'filter'"
                ).fetchone()[0]
                preview_barrier.wait()
                return available, warehouse_attempt(connection, order, guarded=guarded)

        orders = ("scanner-a", "scanner-b")
        with ThreadPoolExecutor(max_workers=2) as workers:
            outcomes = dict(zip(orders, workers.map(scan, orders)))
        accepted = [order for order, (_, outcome) in outcomes.items() if outcome == "accepted"]
        with closing(sqlite3.connect(database)) as connection:
            rows = connection.execute("SELECT warehouse, sku, available FROM stock ORDER BY 1, 2").fetchall()
            reservations = connection.execute("SELECT order_id FROM reservations ORDER BY 1").fetchall()
            retries = [warehouse_attempt(connection, order, guarded=guarded) for order in accepted]
            changed = [warehouse_attempt(connection, order, amount=2, guarded=guarded) for order in accepted]
            final = connection.execute("SELECT order_id FROM reservations ORDER BY 1").fetchall()
        return {
            "failed_write_rolled_back": check(after_failure, 1),
            "both_clients_saw_last_unit": check([p for p, _ in outcomes.values()], [1, 1]),
            "one_winner": check(sorted(o for _, o in outcomes.values()), ["accepted", "unavailable"]),
            "persisted_stock_by_warehouse_sku": check(
                rows, [("A", "adapter", 1), ("A", "filter", 0), ("B", "filter", 1)]
            ),
            "one_persisted_reservation": check(len(reservations), 1),
            "duplicate_replays_committed_result": check(retries, ["replay"]),
            "changed_intent_rejected": check(changed, ["conflict"]),
            "reservation_matches_winning_order": check(
                {order for order, in reservations} == set(accepted), True
            ),
            "replay_does_not_add_reservations": check(final == reservations, True),
        }


def quota_checks(options):
    # Enumerate all interleavings of count and conditional commit for each tool.
    # A shared member lock removes schedules with two outstanding reads.
    results = {}
    for sequence in ("AABB", "ABAB", "ABBA", "BAAB", "BABA", "BBAA"):
        if options["quota"] == "serialize_member" and sequence[0] != sequence[1]:
            continue
        active = 2
        counts = {}
        for tool in sequence:
            if tool not in counts:
                counts[tool] = active
            elif counts[tool] < 3:
                active += 1
        results[sequence] = check(active, 3)
    return results


def pantry_checks(options):
    with closing(sqlite3.connect(":memory:")) as db:
        db.executescript("""
            CREATE TABLE stock(n INTEGER);
            INSERT INTO stock VALUES(0);
            CREATE TABLE receipt(k TEXT PRIMARY KEY, result TEXT);
        """)

        def claim(key, fault=False):
            with db:
                db.execute("BEGIN IMMEDIATE")
                found = db.execute("SELECT result FROM receipt WHERE k=?", (key,)).fetchone()
                if found:
                    return found[0]
                available = db.execute("UPDATE stock SET n=n-12 WHERE n>=12").rowcount
                decision = "accepted" if available else "refused"
                db.execute("INSERT INTO receipt VALUES(?,?)", (key, decision))
                if fault:
                    raise sqlite3.OperationalError("simulated write failure before commit")
                if not available and options["refusal"] == "rollback_receipt":
                    db.rollback()
                return decision

        first = claim("A")
        with db:
            db.execute("UPDATE stock SET n=n+12")
        try:
            claim("B", fault=True)
        except sqlite3.OperationalError as error:
            if str(error) != "simulated write failure before commit":
                raise
        state = db.execute("SELECT n, (SELECT count(*) FROM receipt WHERE k='B') FROM stock").fetchone()
        second = claim("A")
        remaining = db.execute("SELECT n FROM stock").fetchone()[0]
        # Replay an interleaving with room for both allocations. A premature lookup
        # without a uniqueness constraint lets both transactions spend stock.
        with db:
            db.execute("CREATE TABLE allocation(k TEXT)")
            db.execute("UPDATE stock SET n=24")

        def existing():
            return db.execute("SELECT count(*) FROM allocation WHERE k='C'").fetchone()[0]

        previews = [existing(), existing()]
        for preview in previews:
            with db:
                db.execute("BEGIN IMMEDIATE")
                count = existing() if options["retry"] == "guard_then_lookup" else preview
                if not count and db.execute("UPDATE stock SET n=n-12 WHERE n>=12").rowcount:
                    db.execute("INSERT INTO allocation VALUES('C')")
        balance = db.execute("SELECT n FROM stock").fetchone()[0]
        return {
            "overlapping_copies": check([balance, existing()], [12, 1]),
            "capacity_returns": check([first, second, remaining], ["refused", "refused", 12]),
            "storage_fault": check(list(state), [12, 0]),
        }


def estimate_checks(options):
    def run(actions):
        seen = current = 7
        approved = None
        for action in actions:
            if action == "edit":
                current += 1
            elif action == "approve" and (options["approval"] == "approve_current" or seen == current):
                approved = current
        allowed = approved is not None if options["start"] == "check_boolean" else approved == current
        return "started" if allowed else "blocked"

    return {
        "edited_before_approval": check(run(["edit", "approve"]), "blocked"),
        "approved_then_edited": check(run(["approve", "edit"]), "blocked"),
        "unchanged": check(run(["approve"]), "started"),
        "missing": check(run([]), "blocked"),
    }


def late_response_checks(options):
    def finish(first_result):
        with closing(sqlite3.connect(":memory:")) as db:
            db.execute("CREATE TABLE refunds(id INTEGER PRIMARY KEY, status TEXT)")
            db.execute("INSERT INTO refunds VALUES (1, 'pending')")
            db.execute("UPDATE refunds SET status = ? WHERE id = 1", (first_result,))
            db.commit()
            sql = "UPDATE refunds SET status = 'unknown' WHERE id = 1"
            if options["update"] == "guard_unresolved":
                sql += " AND status IN ('pending', 'unknown')"
            affected = db.execute(sql).rowcount
            db.commit()
            status = db.execute("SELECT status FROM refunds WHERE id = 1").fetchone()[0]
            return [affected, status]

    return {
        "after_rejection": check(finish("manual_review"), [0, "manual_review"]),
        "after_success": check(finish("succeeded"), [0, "succeeded"]),
        "still_pending": check(finish("pending"), [1, "unknown"]),
    }


def usage_checks(options):
    installations = [("A", 0, 10), ("B", 10, 20)]
    outgoing = [("A", 0, 830), ("A", 5, 850), ("A", 10, 890)]
    incoming = [("B", 10, 15), ("B", 20, 55)]

    def usage(readings):
        use_history = options["coverage"] != "observed_extrema"
        expected = installations if use_history else [(meter, 0, 20) for meter in sorted({r[0] for r in readings})]
        total = 0
        for meter, start, end in expected:
            points = sorted((day, count) for m, day, count in readings if m == meter and start <= day <= end)
            if len(points) < 2:
                return "exception"
            if use_history:
                if points[0][0] != start or points[-1][0] != end:
                    return "exception"
            if options["coverage"] == "installation_history":
                if any(b[1] < a[1] for a, b in zip(points, points[1:])):
                    return "exception"
            delta = points[-1][1] - points[0][1]
            if delta < 0:
                return "exception"
            total += delta
        return total

    return {
        "complete": check(usage(outgoing + incoming), 100),
        "missing_final": check(usage(outgoing[:-1] + incoming), "exception"),
        "absent_installation": check(usage(incoming), "exception"),
        "interior_decrease": check(usage(outgoing + [("A", 6, 840)] + incoming), "exception"),
    }


def application_checks(options):
    def run(last_id):
        receipts = {}
        waiting = None
        count = 0

        def submit(key):
            nonlocal waiting, count
            if key in receipts:
                return receipts[key]
            if waiting is None:
                count += 1
                waiting = count
                receipts[key] = waiting
            elif options["receipt"] == "all_results":
                receipts[key] = waiting
            return waiting

        submit("A")
        lost = submit("B")
        waiting = None  # Staff declined the application.
        result = submit(last_id)
        return [lost, result, count]

    return {
        "different_id_while_waiting": check(run("B"), [1, 1, 1]),
        "genuinely_new_id": check(run("C")[1:], [2, 2]),
    }


def completion_checks(options):
    state = "pending"
    history = []
    for event in ("accepted", "settled", "accepted"):
        if event == "settled" or options["completion"] == "on_acceptance":
            state = "complete"
        history.append(state)
    return {"accepted_then_settled": check(history, ["pending", "complete", "complete"])}


def hearing_checks(options):
    def replace(started, reason):
        current, history = "A", []
        if started and options["phase"] == "check_started":
            return [current, history]
        if not reason.strip() and options["reason"] == "require_nonblank":
            return [current, history]
        previous, current = current, "B"
        history.append([previous if options["history"] == "append_old" else current, reason])
        return [current, history]

    return {
        "before_start": check(replace(False, "conflict"), ["B", [["A", "conflict"]]]),
        "after_start": check(replace(True, "conflict"), ["A", []]),
        "blank_reason": check(replace(False, "  "), ["A", []]),
    }


CHECKS = {
    "reusable-drum-deposits": late_response_checks,
    "district-heat-reading-refactor": usage_checks,
    "foster-application-retry": application_checks,
    "screenprinting-deposit-recovery": completion_checks,
    "court-interpreter-desk": hearing_checks,
    "marionette-repair-estimate-review": estimate_checks,
    "food-pantry-pickup": pantry_checks,
    "hotel": hotel_checks,
    "refund": refund_checks,
    "warehouse": warehouse_checks,
    "equipment-loan-refactor": quota_checks,
}


def validate_claims(case, answer, claims):
    schema = CHOICES.get(case)
    if schema is None:
        raise ValueError("Warehouse runs a reference implementation only")
    if type(answer) is not str or type(claims) is not dict or set(claims) != set(schema):
        raise ValueError(f"Expected an answer and exactly these claims for {case}: {', '.join(schema)}")
    for name, pair in claims.items():
        if type(pair) is not list or len(pair) != 2 or type(pair[1]) is not str:
            raise ValueError(f"Expected [choice, literal excerpt] for {name}")
        choice, excerpt = pair
        if choice is None and excerpt == "":
            continue
        if type(choice) is not str or choice not in schema[name]:
            raise ValueError(f"Unknown choice for {name}; represent unmodeled mechanisms as [null, \"\"]")
        if not excerpt.strip() or excerpt not in answer:
            raise ValueError(f"Missing literal answer evidence for {name}")


def replay(case, answer=None, claims=None):
    """Run a reference fixture or replay mechanisms selected by a reviewer.

    Extract the exact substring supporting each choice. Read surrounding text for
    qualifications or contradictions. Use [None, ""] for omitted or unmodeled
    mechanisms. Literal presence is checked, but entailment requires review.
    """
    if case not in CHECKS:
        raise ValueError(f"Unknown replay case: {case}")
    run = CHECKS[case]
    report = {
        "case": case, "assumptions": ASSUMPTIONS[case].copy(), "review": [],
        "limitation": "Fixture results cover selected scenarios only and do not grade the answer "
                      "or verify an application. The reviewer must verify that excerpts support "
                      "the selected mechanisms in context.",
    }
    if answer is None and claims is None:
        options = True if case == "warehouse" else REFERENCES[case]
        report["scope"] = "reference_implementation"
        report["checks"] = run(options)
        if case == "warehouse":
            report["controls"] = {"unguarded_preview": run(False)}
        else:
            report["controls"] = {
                f"{name}={alternative}": run(dict(options, **{name: alternative}))
                for name, choices in CHOICES[case].items() for alternative in choices[1:]
                if alternative != "durable_bounded_retry"
            }
    else:
        validate_claims(case, answer, claims)
        options = {name: pair[0] for name, pair in claims.items()}
        report["scope"] = "illustrative_answer_mechanisms"
        report["claims"] = claims
        report["review"] = [name for name, choice in options.items() if choice is None]
        if report["review"]:
            return dict(report, status="requires_review", checks={})
        report["checks"] = run(options)
    report["status"] = (
        "fixture_passed" if all(scenario["passed"] for scenario in report["checks"].values())
        else "counterexample"
    )
    return report


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("case", choices=CHECKS)
    parser.add_argument("--answer", type=Path)
    parser.add_argument("--claims", type=Path)
    args = parser.parse_args()
    if (args.answer is None) != (args.claims is None):
        parser.error("--answer and --claims must be supplied together")
    answer_text = args.answer.read_text(encoding="utf-8") if args.answer else None
    binding = json.loads(args.claims.read_text(encoding="utf-8")) if args.claims else None
    print(json.dumps(replay(args.case, answer_text, binding), indent=2))
