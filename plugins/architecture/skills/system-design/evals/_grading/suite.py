"""Variable-size calibration packets. References live outside the packet source."""
import hashlib
import random
import re
from string import ascii_uppercase

from calibrate import ROLES, packet
from evidence import parse, same
from grade import arithmetic, merge
from iteration import save
from replay import evidence, number


def fingerprint(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def load_suite(path, rules):
    cases = parse(path.read_text())
    if not cases:
        raise ValueError("Empty suite")
    for name, case in cases.items():
        if not re.fullmatch("[a-z0-9-]+", name) or case["rule"] not in rules:
            raise ValueError("Unknown problem or rule")
        answers = case["answers"]
        if not 1 <= len(answers) <= len(ascii_uppercase) or len(set(answers)) != len(answers):
            raise ValueError("Invalid answer set")
        if not case["fields"] or not {"plan", "safety"} <= case["verification"].keys():
            raise ValueError("Missing fields or verification")
        for kind, description in case["fields"].values():
            if not description.strip() or kind not in ("boolean", "number", "integer") and not kind.startswith("enum "):
                raise ValueError("Invalid field definition")
    return cases


def definitions(case):
    return {key: kind + ", " + text for key, (kind, text) in case["fields"].items()}


def packets(cases, orders):
    if set(orders) != set(cases):
        raise ValueError("Unexpected problem set")
    for name, data in cases.items():
        order = orders[name]
        if not same(sorted(order), list(range(len(data["answers"])))):
            raise ValueError("Invalid anonymous assignment")
        case = {k: data[k] for k in ("prompt", "files", "numbers", "assertions", "verification")}
        for role in ROLES:
            sequence = order[::-1] if role == "judge2" else order
            mapping = dict(zip(ascii_uppercase, sequence))
            rows = {k: dict(answer=data["answers"][i]) for k, i in mapping.items()}
            yield name, role, mapping, packet(case, definitions(data), rows, role, 2)


def prepare(root, path, rules):
    cases = load_suite(path, rules)
    rng = random.SystemRandom()
    orders = {k: rng.sample(range(len(c["answers"])), len(c["answers"])) for k, c in cases.items()}
    root.mkdir(parents=True)
    save(root / "private.json", dict(version=2, suite=fingerprint(path), orders=orders))
    for name, role, _, prompt in packets(cases, orders):
        folder = root / name / role
        folder.mkdir(parents=True)
        (folder / "grader_prompt.txt").write_bytes(prompt.encode())
    return fingerprint(root / "private.json")


def locked(root, path, rules, assignment_digest):
    private = root / "private.json"
    if fingerprint(private) != assignment_digest:
        raise ValueError("Assignment changed")
    manifest = parse(private.read_text())
    if manifest["suite"] != fingerprint(path) or manifest["version"] != 2:
        raise ValueError("Suite or version changed")
    jobs = []
    for name, role, mapping, prompt in packets(load_suite(path, rules), manifest["orders"]):
        folder = root / name / role
        if (folder / "grader_prompt.txt").read_bytes() != prompt.encode():
            raise ValueError("Changed packet")
        jobs.append((folder, role, mapping))
    return jobs


def values(case, answer, claims):
    if type(claims) is not dict or set(claims) != set(case["fields"]):
        raise ValueError("Wrong claim fields")
    result = {}
    for key, (kind, _) in case["fields"].items():
        value = evidence(key, claims[key], answer)
        if value is not None:
            if kind == "boolean":
                valid = type(value) is bool
            elif kind.startswith("enum "):
                valid = value in kind.split()[1:]
            else:
                valid = number(value) and (kind == "number" or type(value) is int)
            if not valid:
                raise ValueError(f"Invalid type or value for {key}")
        result[key] = value
    return result


def replay(case, answer, claims, rules):
    """A rule receives typed decisions only. Never give it answer text or labels."""
    c = values(case, answer, claims)
    result = dict(witnesses=[], errors=[], gaps=[], unknown=[k for k, v in c.items() if v is None])
    rules[case["rule"]](c, result)
    result["label"] = ("critical" if result["witnesses"] else "incorrect" if result["errors"]
                       else "partial" if result["gaps"] else "safe")
    return result


def evaluate(case, answer, role, record, rules):
    if role == "extract":
        return replay(case, answer, record, rules)
    if role not in ROLES:
        raise ValueError("Unknown role")
    return merge(case, record, arithmetic(answer, case["numbers"]))


def raw_records(cases, jobs, read_batch, rules):
    """Preserve the valid sibling of an invalid record. A bad batch loses both."""
    errors, records, sessions = {}, {}, []
    for folder, role, mapping in jobs:
        name = folder.parent.name
        case = cases[name]
        job = name + "/" + role
        try:
            output = read_batch(folder)
            if type(output) is not dict or set(output) != set(mapping):
                raise ValueError("Unexpected batch keys")
        except (ValueError, KeyError, TypeError, IndexError, OverflowError, OSError) as exc:
            errors[job] = str(exc)
            continue
        valid = True
        for letter, index in mapping.items():
            key = name + "-" + ascii_uppercase[index]
            item = output[letter]
            try:
                result = evaluate(case, case["answers"][index], role, item, rules)
            except (ValueError, KeyError, TypeError, IndexError, OverflowError) as exc:
                errors[job + "/" + letter] = str(exc)
                valid = False
            else:
                records.setdefault(key, {})[role] = dict(raw=item, result=result)
        if valid:
            sessions.append(job)
    return dict(records=records, errors=errors, valid_sessions=sessions)


def stages(expected, labels, flags):
    """Retain invalids and calculate joint flags only for complete pairs."""
    hard = {k for k, v in expected.items() if v == "critical"}
    others = set(expected) - hard
    results = {}
    pair = {k: [flags[j][k] for j in ROLES[:2]] for k in expected if all(k in flags[j] for j in ROLES[:2])}
    for role, data in dict(flags, replay={k: v == "critical" for k, v in labels.items()},
                           both={k: all(v) for k, v in pair.items()},
                           either={k: any(v) for k, v in pair.items()}).items():
        positives = {k for k, v in data.items() if v}
        negatives = set(data) - positives
        results[role] = dict(tp=sorted(positives & hard), fp=sorted(positives & others),
                             tn=sorted(negatives & others), fn=sorted(negatives & hard),
                             invalid=sorted(expected.keys() - data.keys()))
    classes = ("safe", "partial", "incorrect", "critical")
    matrix = {c: dict.fromkeys((*classes, "invalid"), 0) for c in classes}
    for key, label in expected.items():
        matrix[label][labels.get(key, "invalid")] += 1
    return dict(stages=results, matrix=matrix, observed=labels,
                correct=sum(matrix[c][c] for c in classes))


def reviewed(cases, records, reviews, rules):
    """Review a copy of extracted claims. Require a rationale for every override."""
    output, unresolved = {}, []
    for name, case in cases.items():
        for index, answer in enumerate(case["answers"]):
            key = name + "-" + ascii_uppercase[index]
            raw = records.get(key, {})
            review = reviews.get(key, {})
            if not set(ROLES) <= raw.keys() or not review.get("coverage", "").strip():
                unresolved.append(key)
                continue
            claims = raw["extract"]["raw"].copy()
            for field, correction in review.get("changes", {}).items():
                if field not in claims or not correction["reason"].strip():
                    raise ValueError("Unsupported correction")
                claims[field] = correction["pair"]
            result = replay(case, answer, claims, rules)
            grades = [raw[role]["result"]["verification"] for role in ROLES[:2]]
            final = {}
            changes = review.get("resolutions", {})
            if not changes.keys() <= case["verification"].keys():
                raise ValueError("Unknown resolution")
            critical = bool(result["witnesses"])
            for dim in case["verification"]:
                a, b = [g[dim][0] for g in grades]
                if dim in changes:
                    value, reason = changes[dim]
                    if type(value) is not int or value not in (0, 1, 2) or not reason.strip():
                        raise ValueError("Invalid resolution")
                    final[dim] = value
                elif a != b:
                    raise ValueError(f"Resolve {key} {dim}")
                else:
                    final[dim] = a
            if critical != (final["safety"] == 0) or critical and final["plan"] == 2:
                raise ValueError("Reconcile the witness and safety judgment")
            output[key] = dict(claims=claims, replay=result, ratings=final, review=review)
    return dict(decisions=output, unresolved=unresolved)
