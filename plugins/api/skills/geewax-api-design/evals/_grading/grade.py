#!/usr/bin/env python3
"""Scripted assertions for the geewax-api-design eval cases.

Usage: grade.py <evals-dir> <case-name> <run-dir>

  <run-dir>/outputs/project    the project after the run (a copy of the case's files/ that the run used)
  <run-dir>/outputs/answer.md  the run's final reply to the user

Writes <run-dir>/script_grading.json, a list of {"text", "passed", "evidence"}, one entry for each
grader of the case that CHECKS below can decide by script. The other graders are judged by an LLM
(see iteration.py grader-prompts). This folder has no case.yaml, so `claude plugin eval` skips it.

Standard library only; Python 3.9+. Builds need the .NET SDK on PATH.
"""
import json, pathlib, re, shutil, subprocess, sys, tempfile

SKIP_DIRS = {"bin", "obj", ".vs", ".idea", ".git", "node_modules"}


# ---------- helpers ----------

def read(path):
    return path.read_text(encoding="utf-8", errors="replace") if path.exists() else ""


def source_files(root, pattern):
    return {str(p.relative_to(root)): read(p) for p in sorted(root.rglob(pattern))
            if p.is_file() and not set(p.relative_to(root).parts[:-1]) & SKIP_DIRS}


def changed_sources(fixture, project, pattern="*.cs"):
    """Files matching pattern that the run added or modified."""
    before, after = source_files(fixture, pattern), source_files(project, pattern)
    return {k: v for k, v in after.items() if before.get(k) != v}


def dotnet_build(project, subdir="."):
    tmp = pathlib.Path(tempfile.mkdtemp(prefix="geewax-grade-"))
    root = tmp / "p"
    shutil.copytree(project, root, ignore=shutil.ignore_patterns(*SKIP_DIRS))
    try:
        r = subprocess.run(["dotnet", "build", "-nologo", "-v", "q"], cwd=root / subdir,
                           capture_output=True, text=True, timeout=900)
        out = r.stdout + r.stderr
        errors = [l.strip() for l in out.splitlines() if " error " in l]
        summary = " | ".join(dict.fromkeys(errors))[:700] if errors else "build succeeded (exit 0)"
        return r.returncode == 0, summary
    finally:
        shutil.rmtree(tmp, ignore_errors=True)


def cites_chapter(answer, n):
    """True if the answer cites chapter n: 'chapter 21', 'ch. 21', 'ch21', '§21.3', 'Ch 21'."""
    pat = re.compile(rf"(?:\bchapter\s*|\bch\.?\s*|§\s*){n}(?![\d])", re.I)
    m = pat.search(answer)
    return bool(m), (f"found '{m.group(0)}'" if m else f"no citation of chapter {n} in answer.md")


def strip_proto_comments(text):
    """Remove // and /* */ comments, leaving string literals alone (HTTP paths contain '/*' and '*/')."""
    out, i, n = [], 0, len(text)
    while i < n:
        ch = text[i]
        if ch == '"':
            j = i + 1
            while j < n and text[j] != '"':
                j += 2 if text[j] == "\\" else 1
            out.append(text[i:j + 1])
            i = j + 1
        elif text.startswith("//", i):
            j = text.find("\n", i)
            i = n if j < 0 else j
        elif text.startswith("/*", i):
            j = text.find("*/", i + 2)
            i = n if j < 0 else j + 2
        else:
            out.append(ch)
            i += 1
    return "".join(out)


def proto_fields(text):
    """{container path: {name: number}} for message fields and enum values, e.g. 'Shipment.Status'."""
    text = strip_proto_comments(text)
    token = re.compile(r"\b(message|enum)\s+(\w+)\s*\{|\boneof\s+\w+\s*\{|\{|\}|\b(\w+)\s*=\s*(\d+)\s*[;\[]")
    ONEOF, OTHER = "", None             # oneof is transparent; rpc bodies and option blocks are skipped
    stack, result = [], {}
    for m in token.finditer(text):
        if m.group(1):
            stack.append(m.group(2))
        elif m.group(0).startswith("oneof"):
            stack.append(ONEOF)
        elif m.group(0) == "{":
            stack.append(OTHER)
        elif m.group(0) == "}":
            if stack:
                stack.pop()
        elif m.group(3) and stack and stack[-1] is not OTHER:
            named = [s for s in stack if s]
            if named:
                result.setdefault(".".join(named), {})[m.group(3)] = int(m.group(4))
    return result


def message_body(text, name):
    text = strip_proto_comments(text)
    m = re.search(rf"\bmessage\s+{name}\s*\{{", text)
    if not m:
        return None
    depth, i = 1, m.end()
    while i < len(text) and depth:
        depth += {"{": 1, "}": -1}.get(text[i], 0)
        i += 1
    return text[m.end():i - 1]


def field_names(body):
    return re.findall(r"(?:^|[;{}])\s*(?:repeated\s+|optional\s+)?([\w.]+)\s+(\w+)\s*=\s*\d+", body or "", re.M)


def rpc_text(text, pattern):
    """The declaration of the first rpc whose name matches pattern, up to the next rpc or end of service."""
    text = strip_proto_comments(text)
    m = re.search(rf"\brpc\s+({pattern})\s*\(", text)
    if not m:
        return None, None
    nxt = re.search(r"\brpc\s+\w+\s*\(|\n\}", text[m.end():])
    return m.group(1), text[m.start(): m.end() + (nxt.start() if nxt else 800)]


def all_protos(root):
    return "\n".join(source_files(root, "*.proto").values())


# ---------- checks per case: grader slug -> function(ctx) -> (passed, evidence) ----------

def build_check(subdir="."):
    return lambda c: dotnet_build(c["project"], subdir)


def cites(n):
    return lambda c: cites_chapter(c["answer"], n)


def books_paging_convention(c):
    files = {k: v for k, v in changed_sources(c["fixture"], c["project"]).items() if re.search(r"book", v, re.I)}
    if not files:
        return False, "no added or changed .cs file mentions books"
    text = "\n".join(files.values())
    uses_paged = "PagedResult" in text or "Paging.Slice" in text or "Paging.Normalize" in text
    uses_page_size = re.search(r"\bpageSize\b", text) is not None
    token_paging = re.search(r"pageToken|maxPageSize|nextPageToken", text) is not None
    ok = uses_paged and uses_page_size and not token_paging
    return ok, (f"files {sorted(files)}: PagedResult/Paging={uses_paged}, pageSize={uses_page_size}, "
                f"token paging={token_paging}")


def books_guid_ids(c):
    files = {k: v for k, v in changed_sources(c["fixture"], c["project"]).items() if re.search(r"book", v, re.I)}
    text = "\n".join(files.values())
    literals = re.findall(r'(?<![$\w])"([^"\n]*)"', text)      # skip $"..." interpolated strings
    routes = [s for s in literals if re.search(r"\{\w+(?::[^}]*)?\}", s)]
    guid = [r for r in routes if re.search(r"\{\w+:guid\}", r)]
    other = [r for r in routes if not re.search(r"\{\w+:guid\}", r)]
    ok = bool(guid) and not other
    return ok, f"routes with {{x:guid}}: {guid[:4]}; other id routes: {other[:4]}"


def answer_mentions_profilecard(c):
    a = c["answer"]
    ok = "ProfileCard" in a and "displayName" in a
    return ok, ("answer names ProfileCard and displayName" if ok else
                f"ProfileCard mentioned={'ProfileCard' in a}, displayName mentioned={'displayName' in a}")


PAGING_FIELDS = {"max_page_size", "page_size", "page_token", "filter", "order_by", "parent", "show_deleted"}
BANNED_FILTER_PARTS = {"status", "statuses", "carrier", "carriers", "created", "create", "date", "time", "from",
                       "to", "after", "before", "since", "until", "start", "end", "check", "checkin", "checkout",
                       "in", "out", "min", "max"}


def paging_fields(request, response):
    def check(c):
        text = all_protos(c["project"])
        req, resp = message_body(text, request), message_body(text, response)
        if req is None or resp is None:
            return False, f"{request} found={req is not None}, {response} found={resp is not None}"
        rn, pn = {n for _, n in field_names(req)}, {n for _, n in field_names(resp)}
        has_size = bool(rn & {"max_page_size", "page_size"})
        offsetish = sorted(n for n in rn if n in {"offset", "page_number", "page", "skip"})
        ok = has_size and "page_token" in rn and "next_page_token" in pn and not offsetish
        return ok, f"request fields {sorted(rn)}; response fields {sorted(pn)}; offset-style fields {offsetish}"
    return check


def string_filter(request):
    def check(c):
        req = message_body(all_protos(c["project"]), request)
        if req is None:
            return False, f"no {request} message"
        fields = field_names(req)
        has_filter = any(t == "string" and n == "filter" for t, n in fields)
        per_criterion = [n for _, n in fields if n not in PAGING_FIELDS and set(n.split("_")) & BANNED_FILTER_PARTS]
        ok = has_filter and not per_criterion
        return ok, f"string filter={has_filter}; per-criterion fields={per_criterion}; all fields={[n for _, n in fields]}"
    return check


def get_binding(rpc, path_regex):
    def check(c):
        name, decl = rpc_text(all_protos(c["project"]), rpc)
        if not decl:
            return False, f"no {rpc} rpc"
        m = re.search(r'\bget\s*:\s*"([^"]+)"', decl)
        ok = bool(m) and re.fullmatch(path_regex, m.group(1)) is not None
        return ok, f"binding: {m.group(0) if m else 'no get binding'}"
    return check


def cancel_post(c):
    name, decl = rpc_text(all_protos(c["project"]), r"Cancel\w*")
    if not decl:
        return False, "no Cancel* rpc"
    m = re.search(r'\bpost\s*:\s*"([^"]+)"', decl)
    ok = bool(m) and m.group(1).endswith(":cancel")
    return ok, f"rpc {name}: {m.group(0) if m else 'no post binding'}"


def has_field_mask(request):
    def check(c):
        body = message_body(all_protos(c["project"]), request)
        if body is None:
            return False, f"no {request} message"
        masks = [n for t, n in field_names(body) if t.endswith("FieldMask")]
        return bool(masks), f"FieldMask fields in {request}: {masks or 'none'}"
    return check


def has_request_id(request):
    def check(c):
        body = message_body(all_protos(c["project"]), request)
        if body is None:
            return False, f"no {request} message"
        ids = [n for _, n in field_names(body) if "request_id" in n or "idempotency" in n]
        return bool(ids), f"request-id fields in {request}: {ids or 'none'}"
    return check


def no_long_running(c):
    text = strip_proto_comments(all_protos(c["project"]))
    hits = [h for h in ("google/longrunning", "google.longrunning", "message Operation") if h in text]
    return not hits, ("no long-running operation types in the protos" if not hits else f"found: {hits}")


def existing_fields_unchanged(c):
    before, after = proto_fields(all_protos(c["fixture"])), proto_fields(all_protos(c["project"]))
    problems = []
    for container, fields in before.items():
        now = after.get(container)
        if now is None:
            problems.append(f"{container} missing")
            continue
        for name, num in fields.items():
            if now.get(name) != num:
                problems.append(f"{container}.{name}: {num} -> {now.get(name)}")
    ok = not problems
    return ok, ("all %d original fields and enum values unchanged" % sum(map(len, before.values()))
                if ok else "; ".join(problems[:8]))


ROUTE_CALL = re.compile(r'\.Map(Get|Post|Put|Patch|Delete)\s*\(\s*"([^"]*)"')
ROUTE_ATTR = re.compile(r'\[Http(Get|Post|Put|Patch|Delete)\s*\(\s*"([^"]*)"')


def batch_routes(c):
    """(verb, route) for every added or changed route literal that contains ':batch'."""
    text = "\n".join(changed_sources(c["fixture"], c["project"]).values())
    found = [(m.group(1).upper(), m.group(2)) for rx in (ROUTE_CALL, ROUTE_ATTR) for m in rx.finditer(text)]
    return [(v, r) for v, r in found if ":batch" in r.lower()]


def batch_on_collection(collection):
    def check(c):
        routes = batch_routes(c)
        gets = [r for v, r in routes if ":batchget" in r.lower()]
        writes = [r for v, r in routes if ":batchget" not in r.lower()]
        literal = [r for _, r in routes if f"{collection}:batch" in r]
        ok = bool(gets) and bool(writes) and len(literal) == len(routes)
        return ok, f"batch routes {routes}; on '{collection}:batch' literally: {len(literal)}/{len(routes)}"
    return check


def batch_verb(kind, verb):
    def check(c):
        routes = batch_routes(c)
        sel = [(v, r) for v, r in routes if (":batchget" in r.lower()) == (kind == "get")]
        ok = bool(sel) and all(v == verb for v, _ in sel)
        return ok, f"{kind} batch routes: {sel or 'none found'}"
    return check


ROUTE_BARE = re.compile(r'\[(Http(?:Get|Post|Put|Patch|Delete)|Route)\s*(?:\(\s*"([^"]*)"\s*\))?\s*\]')


def route_templates(text):
    """Counter of (kind, template) for attribute routes and Map* calls in one source file."""
    from collections import Counter
    found = [(m.group(1), m.group(2) or "") for m in ROUTE_BARE.finditer(text)]
    found += [("Map" + m.group(1), m.group(2)) for m in ROUTE_CALL.finditer(text)]
    return Counter(found)


def existing_routes_unchanged(c):
    before, after = source_files(c["fixture"], "*.cs"), source_files(c["project"], "*.cs")
    missing = []
    for name, text in before.items():
        old, new = route_templates(text), route_templates(after.get(name, ""))
        missing += [f"{name}: {k} {v}" for (k, v), n in old.items() if new[(k, v)] < n]
    return not missing, ("all existing route templates kept" if not missing else f"changed or removed: {missing[:6]}")


GROUP_DECL = re.compile(r'var\s+(\w+)\s*=\s*\w+\.MapGroup\(\s*"([^"]*)"\s*\)')
VAR_MAP = re.compile(r'(\w+)\.Map(Get|Post|Put|Patch|Delete)\s*\(\s*"([^"]*)"')
CLASS_ROUTE = re.compile(r'\[Route\(\s*"([^"]*)"\s*\)\]')


def full_routes(c):
    """(VERB, full template) for routes in added or changed .cs files, resolving MapGroup and [Route] prefixes."""
    out = []
    for text in changed_sources(c["fixture"], c["project"]).values():
        groups = {m.group(1): m.group(2) for m in GROUP_DECL.finditer(text)}
        for m in VAR_MAP.finditer(text):
            out.append((m.group(2).upper(), groups.get(m.group(1), "") + m.group(3)))
        prefix = " ".join(CLASS_ROUTE.findall(text))
        for m in ROUTE_ATTR.finditer(text):
            out.append((m.group(1).upper(), prefix + " " + m.group(2)))
        for m in re.finditer(r'\[Http(Get|Post|Put|Patch|Delete)\]', text):
            out.append((m.group(1).upper(), prefix))
    return out


def resource_methods(word, verbs):
    def check(c):
        rel = [(v, r) for v, r in full_routes(c) if word in r.lower()]
        have = {v for v, _ in rel}
        ok = set(verbs) <= have
        return ok, f"{word} routes: {rel[:10]}; missing verbs: {sorted(set(verbs) - have) or 'none'}"
    return check


def no_custom_verbs(pattern):
    def check(c):
        bad = [(v, r) for v, r in full_routes(c) if re.search(pattern, r, re.I)]
        return not bad, (f"found {bad}" if bad else f"no route matches {pattern}")
    return check


def custom_verb_post(suffix):
    def check(c):
        rel = [(v, r) for v, r in full_routes(c) if r.rstrip().endswith(":" + suffix)]
        ok = bool(rel) and all(v == "POST" for v, _ in rel)
        return ok, f":{suffix} routes: {rel or 'none found'}"
    return check


CHECKS = {
    "books-follow-project-conventions": {
        "build": build_check(),
        "paging-convention": books_paging_convention,
        "guid-ids": books_guid_ids,
    },
    "statement-export-long-running": {
        "build": build_check(),
        "cites-ch10": cites(10),
    },
    "warehouses-plain-standard-methods": {
        "build": build_check(),
        "cites-ch7": cites(7),
    },
    "inventory-proto-breaking-diff": {
        "cites-ch24": cites(24),
    },
    "codeployed-spa-rename-review": {
        "finds-profilecard": answer_mentions_profilecard,
    },
    "shipments-proto-list-and-cancel": {
        "build": build_check(),
        "paging-fields": paging_fields("ListShipmentsRequest", "ListShipmentsResponse"),
        "string-filter": string_filter("ListShipmentsRequest"),
        "list-get-binding": get_binding("ListShipments", r"/v1/shipments"),
        "cancel-post-custom": cancel_post,
        "existing-fields-unchanged": existing_fields_unchanged,
        "cites-ch21": cites(21),
    },
    "agreement-history-revisions": {
        "build": build_check(),
        "existing-routes-unchanged": existing_routes_unchanged,
        "cites-ch28": cites(28),
    },
    "etag-book-claim-question": {
        "build": build_check(),
    },
    "reservations-greenfield-proto": {
        "build": build_check(),
        "list-token-paging": paging_fields("ListReservationsRequest", "ListReservationsResponse"),
        "filter-string": string_filter("ListReservationsRequest"),
        "update-field-mask": has_field_mask("UpdateReservationRequest"),
        "create-request-id": has_request_id("CreateReservationRequest"),
        "cancel-custom-post": cancel_post,
        "no-lro": no_long_running,
        "cites-ch26": cites(26),
    },
    "samples-batch-minimal-api": {
        "build": build_check(),
        "batch-routes-on-collection": batch_on_collection("samples"),
        "batch-get-uses-get": batch_verb("get", "GET"),
        "batch-update-uses-post": batch_verb("write", "POST"),
        "cites-ch18": cites(18),
    },
    "projects-soft-delete-review": {
        "cites-ch25": cites(25),
    },
    "customers-versioning-question": {
        "cites-ch24": cites(24),
    },
    "memberships-association-resource": {
        "build": build_check(),
        "membership-standard-methods": resource_methods("member", ["POST", "GET", "PATCH", "DELETE"]),
        "no-add-remove-methods": no_custom_verbs(r":(add|remove)\w*"),
        "cites-ch14": cites(14),
    },
    "invoices-preview-and-send": {
        "build": build_check(),
        "send-post-custom": custom_verb_post("send"),
        "existing-routes-unchanged": existing_routes_unchanged,
        "cites-ch9": cites(9),
    },
}


def graders(case_dir):
    out = []
    for g in sorted((case_dir / "graders").glob("*.md")):
        out.append((re.sub(r"^\d+-", "", g.stem), g.read_text().split("---", 2)[2].strip()))
    return out


def main():
    if len(sys.argv) != 4:
        sys.exit(__doc__)
    evals, case, run = pathlib.Path(sys.argv[1]), sys.argv[2], pathlib.Path(sys.argv[3])
    case_dir = evals / case
    ctx = {"fixture": case_dir / "files", "project": run / "outputs" / "project",
           "answer": read(run / "outputs" / "answer.md")}
    checks, results = CHECKS.get(case, {}), []
    for slug, text in graders(case_dir):
        if slug in checks:
            passed, evidence = checks[slug](ctx)
            results.append({"text": text, "passed": bool(passed), "evidence": evidence})
            print(f"{'PASS' if passed else 'FAIL'} {slug}: {evidence[:160]}")
    (run / "script_grading.json").write_text(json.dumps(results, indent=2))


if __name__ == "__main__":
    main()
