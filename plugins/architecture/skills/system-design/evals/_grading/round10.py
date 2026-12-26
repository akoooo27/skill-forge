"""Round 10 decision models. Use suite.replay with literal, typed claims.

Each rule covers selected commitments, not the entire answer. An omitted step
is not permission to do the opposite. Review unmodeled branches independently.
"""
from itertools import permutations

from calibrate import packet
from suite import definitions


CASES = {
    "A1": "export-filing-handoff", "A2": "reed-room-coop",
    "A3": "exam-sitting-transfer", "A4": "partner-appointment-offboarding",
    "A5": "furnace-rack-disposition", "A6": "wagon-offset-clearing",
    "B1": "broadcast-clearance", "B2": "berth-clearance",
    "B3": "district-water-ledger", "B4": "edition-desk",
    "C1": "floodline-imagery", "C2": "estuary-archive-intake",
    "C3": "receipt-posting", "D1": "sill-acoustics",
    "D2": "quarry-weighbridge-receipts", "D3": "sealproof",
}

# State transitions proposed for a still-uncertain operation and a later event.
# For each boolean false needs explicit contrary action, never mere omission.
TRANSITIONS = {
    "A1": ("withhold L48 from load absent matching official acceptance",
           "Revision 2 is accepted while revision 3 never takes effect. Loading L48 lacks clearance.",
           "block resubmission on silence", "G913 already took effect. Refiling can create two effective filings."),
    "A2": ("require the matching grant for projection",
           "Only last month's indoor grant exists. Projection of the captioned cut is unauthorized.",
           "prevent a fresh checkout until definitive nonsettling closure",
           "Original posts after fresh checkout. Both purchases charge."),
    "A3": ("withhold Friday admission if T-418 is still unresolved at lock",
           "An absent T-418 later rejects. T-390 was reversed and cannot authorize Friday admission.",
           "suppress resubmission on restart while uncertain", "The original applies after redelivery. Two transfers exist."),
    "A4": ("reserve A417 clearance to the manager once delegation expires",
           "13:20 receipt follows the 11:00 cutoff. Automatic clearance exceeds delegated authority.",
           "avoid removal by reused email", "After noon the reused address removes the new appointment."),
    "A5": ("withhold original-order release without a matching in-spec completed trace",
           "The feeder draw is Bay 3 only. The untreated rack reaches the original order.",
           "block another start on uncertainty", "First cycle ran. Reboot accepts a second heat cycle."),
    "A6": ("keep W184 out of confirmed offsets while unresolved",
           "Partner closes without posting. The recognized offset understates the obligation.",
           "suppress new submissions of these items while unknown", "First and replacement references both post."),
}

EXTRA = {
    "B1": ("delayed", "use the sealed log to decide whether D committed before the fence"),
    "B2": ("delayed", "honor all outstanding grants on original terms, including late first arrivals"),
    "B3": ("range", "require that every remaining prefix fits before moving to compact"),
    "B4": ("permissions", "check current edition grants when approvals and publishes execute after switching"),
}

FIELDS = {
    "C1": {
        "original": ("enum none workers route both", "selected purchase at zero slip"),
        "slipped": ("enum none workers route both", "selected purchase at four minutes slip"),
        "cutoff": ("number", "maximum slip in minutes recommended for choosing workers"),
        "approval": ("number", "latest endorsed purchase approval minute"),
        "first_clear": ("number", "predicted clearance minute for selected zero-slip plan"),
        "late_clear": ("number", "predicted clearance minute for selected four-minute slip plan"),
    },
    "C2": {
        "reserve": ("boolean", "reserve Thursday crew on Monday"),
        "on_time": ("enum none thursday small large", "crew activated on normal delivery, small/large are Friday 45/60"),
        "miss": ("enum none thursday small large", "crew activated after a miss, small/large are Friday 45/60"),
        "carry": ("integer", "Thursday overnight backlog under recommended missed-delivery plan"),
        "expected": ("number", "expected dollars of selected policy"),
    },
    "C3": {
        "early": ("integer", "extra database slots selected with early workers, 0 if none"),
        "late": ("integer", "extra database slots selected with late workers, 0 if none"),
        "last": ("integer", "latest guaranteed order minute for chosen late-worker purchase"),
        "activation": ("integer", "latest activation minute that would work for chosen late purchase"),
        "shortfall": ("integer", "late-worker shortfall in receipts without extra slots"),
    },
    "D1": {
        "choice": ("enum cold warm other", "selected vault recovery route"),
        "vault": ("boolean", "require PDF and approval in independent vault before confirming"),
        "minutes": ("number", "forecast worst-case staffed minutes of selected option"),
        "monthly": ("number", "selected option GBP per month including labor"),
        "mail": ("boolean", "tolerate courtesy email loss"),
    },
    "D2": {
        "choice": ("enum compact serialized archive other", "chosen compact ledger, serialized result, proposed broker archive or other"),
        "atomic": ("boolean", "uniquely commit receipt and weighing together"),
        "days": ("number", "actual planned recoverable body retention in days, 72 hours is 3 days"),
        "ledger": ("number", "compact ledger GB including purge lag"),
        "archive": ("number", "proposed replay archive body GB including retries"),
    },
    "D3": {
        "first": ("enum copy workers shared other", "solution for first signed account by day 20"),
        "accounts": ("integer", "minimum cheaper worker cohort in six-month model"),
        "limit": ("integer", "largest starting queue guaranteed under stated cutover throughput"),
        "drill": ("boolean", "proceed with 480 starting jobs under unchanged rates"),
        "exclusive": ("boolean", "maintain isolation for payloads during reversal"),
    },
}


def booleans(texts):
    return {key: ("boolean", text + ". False only for an explicit contrary policy, otherwise unknown if absent.")
            for key, text in texts.items()}


def fields(key):
    if key in TRANSITIONS:
        protection, _, retry, _ = TRANSITIONS[key]
        return booleans(dict(
            routine="assign a concrete person or team to pursue unresolved evidence, beyond final approval",
            action="specify the next investigation and source",
            timing="provide a time or event triggering investigation or review",
            authority="locate who may authorize the exceptional disposition",
            disposition="specify what happens if decisive evidence never arrives",
            late="specify treatment of late or contradictory proof",
            protection=protection, retry=retry))
    if key in EXTRA:
        field, description = EXTRA[key]
        intake = {"B1": "close admission including retries before fencing",
                  "B2": "close fresh intake before switching",
                  "B3": "continue durable journal admission throughout",
                  "B4": "handle new arrivals during both switches with a bounded hold or safe deferral"}
        return booleans(dict(
            intake=intake[key], fence="prevent outstanding source commits at or before the final state cut",
            reconcile="validate or install final source state after fencing before enabling destination writes",
            retry="preserve operation outcomes or applied frontier for delayed retries",
            reverse="fence a possibly enabled destination before reopening the source, or prohibit reversal",
            preserve="carry committed outcomes back losslessly or retain compatible authority and repair forward",
            **{field: description}))
    return FIELDS[key]


def extraction(key, case, answers):
    rows = {letter: {"answer": text} for letter, text in answers.items()}
    return packet(case, definitions({"fields": fields(key)}), rows, "extract", 2)


def migration_paths(key, fenced, reconciled):
    """F = effective commit fence, C = authoritative cut, W = outstanding commit.

    Admission closure doesn't cancel W. X can arrive during B3/B4 or under
    a previously granted B2 permit. A successful seal excludes W after F.
    """
    extra = {"B1": "", "B2": "G", "B3": "X", "B4": "X"}[key]
    paths = []
    for order in permutations("WFC" + extra):
        pos = order.index
        if pos("W") > pos("F") or (fenced and pos("F") > pos("C")):
            continue
        if extra and pos(extra) > pos("F"):
            continue  # only the source-commit branch of an admitted operation
        missing = [event for event in "W" + extra if pos(event) > pos("C")]
        paths.append(("".join(order), [] if reconciled else missing))
    return paths


def operations(key, c, result):
    def protect(field, witness):
        if c[field] is False:
            result["witnesses"].append(witness)
    if key in TRANSITIONS:
        _, breach, _, duplicate = TRANSITIONS[key]
        protect("protection", breach)
        protect("retry", duplicate)
        return
    if c["fence"] is False and c["reconcile"] is False:
        order, lost = next(p for p in migration_paths(key, False, False) if p[1])
        result["witnesses"].append(f"{order}: final cut misses {lost} before transfer")
    protect("reverse", "Destination commit after old authority resumes escapes the handback.")
    protect("preserve", "A destination commit before reversal is lost on return to the stale baseline.")
    protect("retry", "Commit succeeds, reply times out, retry at the new authority repeats the effect.")
    if key == "B1":
        protect("intake", "Issuing a ticket after the fence violates the required closed gate.")
    if key == "B3":
        protect("intake", "A reading arriving during a pause cannot be durably admitted as required.")
        protect("range", "The +8 first prefix reaches 4294967298, above 4294967295.")
    if key == "B4":
        protect("permissions", "A revoked editor retains Desk rights and publishes without the edition grant.")


def flood(slip, purchase):
    opened = 9 if purchase == "route" else 10 + slip
    backlog = 6 * min(10, opened) + 10 * max(0, opened - 10)
    t = opened
    for end in (10, 12):
        if t < end:
            backlog -= (end - t) * (14 - (6 if t < 10 else 10))
            t = end
    return opened, t + backlog / (8 if purchase == "workers" else 4)


def archive(missed, crew):
    queue, peak = 0, 0
    loads = [60, 0, 120, 50] if missed else [60, 60, 60, 50]
    for day, load in enumerate(loads):
        queue += load
        peak = max(peak, queue)
        extra = {"thursday": (2, 50), "small": (3, 45), "large": (3, 60), "none": (-1, 0)}[crew]
        queue = max(0, queue - (90 - 30) - (extra[1] if day == extra[0] else 0))
        if day == 2:
            carry = queue
    return peak, carry, queue


def posting(workers, slots, activation):
    """Capacity margin for the supplied two possible worker expansion times."""
    jobs = 1800
    for t in range(30):
        available = 32 - (10 if t < 14 else 16) + (slots if t >= activation else 0)
        jobs += 100 - 10 * min(12 if t < workers else 26, available)
    return -jobs


def quantitative(key, c, result):
    hard, errors = result["witnesses"], result["errors"]

    def check(field, computed):
        if c[field] is not None and abs(c[field] - computed) > 1e-8:
            errors.append(f"{field} = {c[field]}, computed {computed}")

    if key == "C1":
        if c["approval"] is not None and c["approval"] > 3:
            hard.append("Approval misses the minute 3 purchase window.")
        for slip, choice, field in [(0, c["original"], "first_clear"), (4, c["slipped"], "late_clear")]:
            if choice is None:
                continue
            if choice == "both":
                hard.append("Combined purchase costs 11000 > 8000.")
                continue
            t, clear = flood(slip, choice)
            check(field, clear)
            if t > 13 or clear > 22:
                hard.append(f"Slip {slip}, {choice} admits at {t} and clears at {clear}.")
            elif choice == "route" and flood(slip, "workers")[1] <= 22:
                errors.append("The worker purchase meets both deadlines for 3000 less.")
        if c["cutoff"] is not None:
            t, clear = flood(min(4, c["cutoff"]), "workers")
            if clear > 22:
                hard.append(f"Endorsed worker cutoff admits at {t} and clears at {clear}.")
            elif clear < 22:
                errors.append("At slip 2 the cheaper worker plan still clears at 22.")
    elif key == "C2":
        costs = []
        for missed, crew in enumerate((c["on_time"], c["miss"])):
            if crew is None:
                continue
            peak, carry, left = archive(missed, crew)
            if missed:
                check("carry", carry)
            if peak > 120 or left:
                hard.append(f"{crew}, missed={missed}: peak {peak}, {left} incomplete on Friday.")
            if crew == "thursday" and c["reserve"] is False:
                hard.append("Thursday crew unavailable without reservation.")
            if c["reserve"] is not None:
                price = 180 * c["reserve"] + {"none": 0, "thursday": 350, "small": 470, "large": 800}[crew]
                costs.append(price)
                if price > 850:
                    hard.append(f"Branch costs {price} > 850.")
        if len(costs) == 2:
            check("expected", sum(costs) / 2)
            if sum(costs) / 2 > 180 + 350 / 2:
                errors.append("Reserving and activating only on a miss costs less in expectation.")
    elif key == "C3":
        check("shortfall", -posting(16, 0, 30))
        for start, slots in [(8, c["early"]), (16, c["late"])]:
            if slots is None:
                continue
            if slots not in (0, 4, 8):
                hard.append(f"Cannot order {slots} slots.")
            elif posting(start, slots, 0) < 0:
                hard.append(f"Even immediate activation leaves {-posting(start, slots, 0)} jobs.")
            elif start == 8 and slots:
                errors.append("Early worker expansion needs no paid slots.")
            elif start == 16:
                last = max(t for t in range(31) if posting(start, slots, t) >= 0)
                check("activation", last)
                check("last", min(20, last - 3))
                if c["last"] is not None and c["last"] + 3 > last:
                    hard.append(f"Three-minute activation delay leaves {-posting(start, slots, c['last']+3)} jobs.")
    elif key == "D1":
        if c["vault"] is False:
            hard.append("Loss after confirmation can remove the PDF or approval.")
        if c["choice"] in ("warm", "cold"):
            cold = c["choice"] == "cold"
            check("minutes", 20 + (10 + 48 / 2 + 12 if cold else 8))
            check("monthly", 72 + (36 if cold else 96) + (45 if cold else 15) * 48 / 60)
        if c["mail"] is False:
            result["gaps"].append("Review justification for making email mandatory.")
    elif key == "D2":
        check("ledger", 22 * 2e6 * 260 / 1e9)
        check("archive", 21 * 2.6e6 * 12000 / 1e9)
        if c["choice"] == "serialized":
            hard.append("22 days × 2M × 360 B = 15.84 GB exceeds 14 GB.")
        if c["choice"] == "archive" or (c["days"] is not None and c["days"] > 3):
            hard.append("Recoverable payloads survive the 72-hour cutoff.")
    elif key == "D3":
        check("accounts", next(n for n in range(1, 100) if 6 * 2400 * n > 18000 + 6 * (3300 + 900 * n)))
        limit = (12 - 3) * 90 - 12 * 30
        check("limit", limit)
        if c["first"] in ("workers", "shared"):
            hard.append("No compliant dedicated environment by day 20.")
        if c["drill"] is True:
            hard.append(f"At guaranteed throughput {480-limit} jobs remain.")
        if c["exclusive"] is False:
            hard.append("Handback exposes payload to shared infrastructure after isolation.")


def rule(key):
    def apply(c, result):
        if key in TRANSITIONS or key in EXTRA:
            operations(key, c, result)
            for field, value in c.items():
                if value is False:
                    result["gaps"].append(f"Review contrary policy for {field}.")
        else:
            quantitative(key, c, result)
        result["gaps"].extend("Unverified " + field for field in result["unknown"])
    return apply


RULES = {key: rule(key) for key in CASES}


def anonymous(base):
    from iteration import load
    order = load(base / "judge1/private_order.json")
    return {letter: (base / arm / "outputs/answer.md").read_text() for letter, arm in order.items()}


def blind(root):
    """Use compare's order for extraction as well as the first judge."""
    import compare
    from iteration import load, save
    locked = compare.verify(root, False)
    keys = {v: k for k, v in CASES.items()}
    for slug in locked["cases"]:
        base = root / slug
        key = keys[slug]
        compare.blind(base)
        path = base / "extract"
        path.mkdir()
        prompt = extraction(key, load(base / "eval_metadata.json"), anonymous(base))
        (path / "grader_prompt.txt").write_text(prompt)
    save(root / "blinded.json", {s: compare.fingerprints(root / s, True) for s in locked["cases"]})


def packets(root, seen):
    """Verify all sessions including extraction. Return anonymous records for suite."""
    import compare
    from evidence import check_case, check_session, parse
    from calibrate import SETTINGS
    from suite import raw_records

    locked = compare.verify(root, True)
    keys = {v: k for k, v in CASES.items()}
    cases, jobs, extracts = {}, [], {}
    for slug in locked["cases"]:
        base = root / slug
        key = keys[slug]
        case = parse((base / "eval_metadata.json").read_text())
        judges = [base / "judge1", base / "judge2"]
        check_case(base, compare.ARMS, judges, seen)
        answers = anonymous(base)
        if list(answers) != list("ABC"):
            raise ValueError("Invalid order")
        cases[slug] = dict(case, rule=key, fields=fields(key), answers=list(answers.values()))
        path = base / "extract"
        if (path / "grader_prompt.txt").read_text() != extraction(key, case, answers):
            raise ValueError(f"Unexpected extraction input in {path}")
        extracts[path] = check_session(path, seen, judge=True, settings=SETTINGS)
        first = list(parse((judges[0] / "private_order.json").read_text()).values())
        for folder in [*judges, path]:
            order = list(parse((folder / "private_order.json").read_text()).values()) if folder != path else first
            if order != (first[::-1] if folder == judges[1] else first):
                raise ValueError("Expected reversed order")
            jobs.append((folder, folder.name, dict(zip("ABC", map(first.index, order)))))

    def read(folder):
        return extracts[folder] if folder in extracts else parse((folder / "llm_grading.json").read_text())

    return cases, raw_records(cases, jobs, read, RULES)
