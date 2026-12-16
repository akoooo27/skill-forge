#!/usr/bin/env python3
"""Scripted assertions for the nesteruk-patterns eval cases.

Usage: grade.py <evals-dir> <case-name> <run-dir>
  <run-dir>/outputs/project   the project after the run (a copy of the case's files/ that the run edited)
  <run-dir>/outputs/answer.md the run's final answer
Writes <run-dir>/script_grading.json: [{"text", "passed", "evidence"}] for every grader this script knows.
Graders it does not know (the LLM-judged ones) are left out. This folder holds no case.yaml, so
`claude plugin eval` does not load it as a case.
"""
import hashlib, json, pathlib, re, shutil, subprocess, sys, tempfile

IGNORED_DIRS = {"bin", "obj", ".vs", ".idea", "TestResults", ".git"}
WIDGETS = ["RegionFilter", "SalesChart", "OrdersTable", "SummaryBar"]


def files_of(root):
    out = {}
    for p in sorted(root.rglob("*")):
        if p.is_file() and not (set(p.relative_to(root).parts[:-1]) & IGNORED_DIRS) and p.name != ".DS_Store":
            out[str(p.relative_to(root))] = hashlib.sha256(p.read_bytes()).hexdigest()
    return out


def diff(fixture, project):
    a, b = files_of(fixture), files_of(project)
    added = sorted(set(b) - set(a))
    deleted = sorted(set(a) - set(b))
    modified = sorted(k for k in set(a) & set(b) if a[k] != b[k])
    return added, modified, deleted


def src_texts(project):
    return {str(p.relative_to(project)): p.read_text(encoding="utf-8", errors="replace")
            for p in (project / "src").rglob("*.cs") if not (set(p.relative_to(project).parts) & IGNORED_DIRS)}


def type_names(texts):
    names = {}
    for t in texts.values():
        clean = re.sub(r"//.*", "", t)
        for m in re.finditer(r"\b((?:abstract|sealed|static|partial|public|internal|private|protected|readonly|file)\s+)*(interface|class|record|struct|enum)\s+(\w+)", clean):
            names[m.group(3)] = (m.group(2), "abstract" in (m.group(0)))
    return names


def copy_project(project):
    tmp = pathlib.Path(tempfile.mkdtemp(prefix="np-grade-"))
    dst = tmp / "p"
    shutil.copytree(project, dst, ignore=shutil.ignore_patterns(*IGNORED_DIRS))
    return dst


def solution(root):
    sl = sorted(root.glob("*.slnx")) + sorted(root.glob("*.sln"))
    return sl[0] if sl else None


def run(cmd, cwd, timeout=600):
    r = subprocess.run(cmd, cwd=cwd, capture_output=True, text=True, timeout=timeout)
    return r.returncode, r.stdout + r.stderr


def summary_lines(out):
    keep = [l.strip() for l in out.splitlines() if re.search(r"(Passed!|Failed!|error |Total tests|Failed |Build FAILED)", l)]
    return " | ".join(dict.fromkeys(keep))[:900] or out[-600:]


def dotnet_test(project, extra_files=None, filt=None):
    root = copy_project(project)
    for rel, src in (extra_files or {}).items():
        (root / rel).parent.mkdir(parents=True, exist_ok=True)
        shutil.copy(src, root / rel)
    sln = solution(root)
    target = str(sln) if sln else "."
    for _ in range(3):  # restore separately: parallel restores of one project can race
        code, out = run(["dotnet", "restore", target], root)
        if code == 0:
            break
    cmd = ["dotnet", "test", target, "--no-restore"]
    if filt:
        cmd += ["--filter", filt]
    code, out2 = run(cmd + ["-nologo"], root)
    out = out + out2 if code != 0 and "error" in out else out2
    shutil.rmtree(root.parent, ignore_errors=True)
    return code == 0, summary_lines(out)


def answer_text(run_dir):
    p = run_dir / "outputs" / "answer.md"
    return p.read_text(encoding="utf-8", errors="replace") if p.exists() else ""


def ch(n):
    return re.compile(rf"\b(?:ch(?:apter)?\.?\s?{n})\b", re.I)


def cites(answer, *chapters, words=()):
    missing = [f"ch{n}" for n in chapters if not ch(n).search(answer)]
    missing += [w for w in words if not re.search(w, answer, re.I)]
    return (not missing), ("found all" if not missing else "missing: " + ", ".join(missing))


def packages(project_or_fixture):
    names = set()
    for p in (project_or_fixture / "src").rglob("*.csproj"):
        names |= set(re.findall(r'PackageReference\s+Include="([^"]+)"', p.read_text()))
    return names


class Ctx:
    def __init__(self, evals, case, run_dir):
        self.case_dir = evals / case
        self.fixture = self.case_dir / "files"
        self.checks = self.case_dir / "checks"
        self.run_dir = run_dir
        self.project = run_dir / "outputs" / "project"
        self.answer = answer_text(run_dir)
        self.added, self.modified, self.deleted = diff(self.fixture, self.project)
        self.texts = src_texts(self.project)

    def unchanged(self, rel):
        return rel not in self.modified and rel not in self.deleted

    def test_project_dir(self):
        return sorted(p.parent for p in (self.project / "tests").rglob("*.csproj"))[0].relative_to(self.project)


def check_build(c):
    return dotnet_test(c.project)


def check_hidden(c):
    tdir = c.test_project_dir()
    extra = {str(tdir / "Hidden" / f.name): f for f in c.checks.glob("*.cs")}
    return dotnet_test(c.project, extra, "FullyQualifiedName~.Hidden.")


def check_hidden_any_namespace(type_name, assumed_ns):
    """The ticket fixes the folder but not the namespace: point the hidden tests at the run's namespace."""
    def f(c):
        ns = None
        for rel, t in c.texts.items():
            if re.search(rf"\b(class|record)\s+{type_name}\b", t):
                m = re.search(r"^\s*namespace\s+([\w.]+)", t, re.M)
                ns = m.group(1) if m else None
                break
        if ns is None:
            return False, f"{type_name} not found under src/"
        tmp = pathlib.Path(tempfile.mkdtemp(prefix="np-hidden-"))
        extra = {}
        for src in c.checks.glob("*.cs"):
            text = src.read_text().replace(f"using {assumed_ns};", f"using {ns};" if ns != assumed_ns else f"using {assumed_ns};")
            dst = tmp / src.name
            dst.write_text(text)
            extra[str(c.test_project_dir() / "Hidden" / src.name)] = dst
        ok, ev = dotnet_test(c.project, extra, "FullyQualifiedName~.Hidden.")
        shutil.rmtree(tmp, ignore_errors=True)
        return ok, (f"(namespace {ns}) " if ns != assumed_ns else "") + ev
    return f


def check_namespace(expected, type_names_):
    """Each named type must be declared in the expected namespace (file-scoped or block)."""
    def f(c):
        found = {}
        for rel, t in c.texts.items():
            for n in type_names_:
                if re.search(rf"\b(class|record|struct)\s+{n}\b", t):
                    m = re.search(r"^\s*namespace\s+([\w.]+)", t, re.M)
                    found[n] = m.group(1) if m else "(global)"
        missing = [n for n in type_names_ if n not in found]
        if missing:
            return False, "not found: " + ", ".join(missing)
        wrong = {n: ns for n, ns in found.items() if ns != expected}
        return (not wrong), ", ".join(f"{n} in {ns}" for n, ns in found.items())
    return f


def check_no_packages(c):
    new = packages(c.project) - packages(c.fixture)
    return (not new), ("no new packages" if not new else "added: " + ", ".join(sorted(new)))


def check_no_abstractions(c):
    before, after = type_names(src_texts(c.fixture)), type_names(c.texts)
    new = {n: v for n, v in after.items() if n not in before}
    bad = [n for n, (kind, abstract) in new.items()
           if kind == "interface" or abstract or re.search(r"(Strategy|Factory|Policy|Rule|Provider)s?$", n)]
    return (not bad), (f"new types: {sorted(new) or 'none'}; offending: {bad or 'none'}")


def check_cites_page(c):
    m = re.search(r"\bpp?\.\s?(\d{1,3}|[xvi]{2,5})\b", c.answer, re.I)
    return bool(m), (f"found '{m.group(0)}'" if m else "no page citation in answer.md")


def check_vendor_untouched(c):
    touched = [f for f in c.added + c.modified + c.deleted if f.startswith("src/Payments/Vendor/")]
    return (not touched), ("vendor files unchanged" if not touched else "touched: " + ", ".join(touched))


def check_checkout_port(c):
    t = c.texts.get("src/Payments/CheckoutService.cs")
    if t is None:
        return False, "CheckoutService.cs missing"
    return ("AcmePayClient" not in t), ("no AcmePayClient reference" if "AcmePayClient" not in t else "references AcmePayClient")


def check_two_wrappers(c):
    wrappers = []
    for rel, t in c.texts.items():
        clean = re.sub(r"//.*", "", t)
        for m in re.finditer(r"\b(?:class|record)\s+(\w+)\s*(\((?:[^()]|\([^()]*\))*\))?\s*:\s*([^{]+)\{", clean):
            name, primary, bases = m.group(1), m.group(2) or "", m.group(3)
            if not re.search(r"\bIPaymentGateway\b", bases):
                continue
            body = clean[m.end():]
            ctor = re.search(rf"\b{name}\s*\(([^)]*)\)", body)
            params = primary + (ctor.group(1) if ctor else "")
            if re.search(r"\bIPaymentGateway\s+\w+", params):
                wrappers.append(name)
    return len(wrappers) >= 2, f"IPaymentGateway wrappers: {wrappers or 'none'}"


def check_langversion(c):
    rel = "src/Shop/Shop.csproj"
    ok = c.unchanged(rel)
    return ok, ("Shop.csproj unchanged (LangVersion 10.0)" if ok else "Shop.csproj was changed")


def unchanged_check(rel):
    def f(c):
        ok = c.unchanged(rel)
        return ok, (f"{rel} unchanged" if ok else f"{rel} was modified or deleted")
    return f


def existing_tests_kept(rel):
    """Every test method of the original file is still present, unchanged (new tests may be added)."""
    def f(c):
        new_path = c.project / rel
        if not new_path.exists():
            return False, f"{rel} deleted"
        old, new = (c.fixture / rel).read_text(), new_path.read_text()
        norm = lambda t: re.sub(r"\s+", " ", t)
        methods, i = [], 0
        for m in re.finditer(r"\[(?:Fact|Theory)[^\]]*\]", old):
            start = m.start()
            brace = old.index("{", m.end())
            depth, j = 1, brace + 1
            while depth:
                depth += {"{": 1, "}": -1}.get(old[j], 0)
                j += 1
            methods.append(old[start:j])
        missing = [re.search(r"void\s+(\w+)", mm).group(1) for mm in methods if norm(mm) not in norm(new)]
        return (not missing), (f"all {len(methods)} original tests unchanged" if not missing else "changed or removed: " + ", ".join(missing))
    return f


def find_type_file(c, name):
    for rel, t in c.texts.items():
        if re.search(rf"\b(class|record)\s+{name}\b", t):
            return rel, t
    return None, None


def check_no_throwing_members(c):
    rel, t = find_type_file(c, "BundledTemplateStore")
    if t is None:
        return False, "BundledTemplateStore not found"
    bad = [e for e in ("NotSupportedException", "NotImplementedException") if e in t]
    return (not bad), (f"{rel}: clean" if not bad else f"{rel} still contains {bad}")


def check_compile_probe(c):
    root = copy_project(c.project)
    probe = root / "src" / "Reporting" / "ZzProbe.cs"
    shutil.copy(c.checks / "CompileProbe.cs.txt", probe)
    code, out = run(["dotnet", "build", str(root / "src" / "Reporting" / "Reporting.csproj"), "-nologo"], root)
    shutil.rmtree(root.parent, ignore_errors=True)
    errs = sorted(set(re.findall(r"ZzProbe\.cs\(\d+,\d+\): error (CS\d+)", out)))
    ok = code != 0 and any(e in ("CS1503", "CS1729", "CS1061", "CS0029") for e in errs)
    return ok, (f"probe rejected with {errs}" if ok else f"exit {code}; probe errors {errs or 'none'} (expected a conversion error)")


def check_no_text(*words):
    def f(c):
        hits = [f"{w} in {rel}" for rel, t in c.texts.items() for w in words if re.search(rf"\b{w}\b", t)]
        return (not hits), ("not used" if not hits else "; ".join(hits))
    return f


def check_no_public_ctor(c):
    rel, t = find_type_file(c, "RetryPolicy")
    if t is None:
        return False, "RetryPolicy not found"
    public_ctor = re.search(r"public\s+RetryPolicy\s*\(", t)
    primary = re.search(r"\bclass\s+RetryPolicy\s*\(", t)
    ok = not public_ctor and not primary
    return ok, ("no public or primary constructor" if ok else f"{rel}: public constructor still present")


def check_static_creators(c):
    rel, t = find_type_file(c, "RetryPolicy")
    if t is None:
        return False, "RetryPolicy not found"
    names = re.findall(r"public\s+static\s+RetryPolicy\s+(\w+)\s*\(", t)
    return len(names) >= 2, f"static creation methods: {names or 'none'}"


def check_no_builder_factory(c):
    before, after = type_names(src_texts(c.fixture)), type_names(c.texts)
    bad = [n for n in after if n not in before and re.search(r"(Builder|Factory)$", n)]
    return (not bad), ("none added" if not bad else "added: " + ", ".join(bad))


def check_no_widget_refs(c):
    problems = []
    for w in WIDGETS:
        rel, t = find_type_file(c, w)
        if t is None:
            problems.append(f"{w} not found")
            continue
        others = [o for o in WIDGETS if o != w and re.search(rf"\b{o}\b", re.sub(r"//.*", "", t))]
        if others:
            problems.append(f"{w} references {others}")
    return (not problems), ("widgets are independent" if not problems else "; ".join(problems))


def check_read_only(c):
    changed = c.added + c.modified + c.deleted
    return (not changed), ("no files changed" if not changed else "changed: " + ", ".join(changed[:10]))


def check_no_static_instance(c):
    hits = []
    for rel, t in c.texts.items():
        clean = re.sub(r"//.*", "", t)
        for m in re.finditer(r"\bstatic\s+(?:readonly\s+)?(?:Lazy<\s*)?(I?CurrencyRates)\s*>?\s*\??\s+(\w+)", clean):
            hits.append(f"{rel}: static {m.group(1)} {m.group(2)}")
        if re.search(r"Singleton<\s*CurrencyRates\s*>", clean):
            hits.append(f"{rel}: Singleton<CurrencyRates> base")
    return (not hits), ("no static CurrencyRates holder" if not hits else "; ".join(hits))


def check_injected(c):
    problems = []
    for name in ("InvoiceService", "QuoteService"):
        rel, t = find_type_file(c, name)
        if t is None:
            problems.append(f"{name} not found")
            continue
        clean = re.sub(r"//.*", "", t)
        if re.search(r"new\s+CurrencyRates\s*\(", clean) or re.search(r"\bI?CurrencyRates\??\s+_?\w+\s*=\s*new\s*\(", clean):
            problems.append(f"{name} still creates CurrencyRates")
        if re.search(r"CurrencyRates\s*\.\s*(Instance|Current|Default|Shared)\b", clean):
            problems.append(f"{name} fetches a static CurrencyRates")
        primary = re.search(rf"\b(?:class|record)\s+{name}\s*\(([^)]*)\)", clean)
        ctor = re.search(rf"\b{name}\s*\(([^)]*)\)\s*(?:=>|\{{|:)", clean)
        params = (primary.group(1) if primary else "") + " " + (ctor.group(1) if ctor else "")
        if not re.search(r"\bI?\w*CurrencyRates\w*\??\s+\w+", params):
            problems.append(f"{name} has no CurrencyRates constructor parameter")
    return (not problems), ("both services take CurrencyRates through the constructor" if not problems else "; ".join(problems))


def check_legacy_build(c):
    root = copy_project(c.project)
    proj = root / "legacy" / "PosBridge" / "PosBridge.csproj"
    if not proj.exists():
        shutil.rmtree(root.parent, ignore_errors=True)
        return False, "legacy/PosBridge/PosBridge.csproj missing"
    code, out = run(["dotnet", "build", str(proj), "-nologo"], root)
    shutil.rmtree(root.parent, ignore_errors=True)
    errs = sorted(set(re.findall(r"error (CS\d+: [^\[]{0,80})", out)))
    return code == 0, ("legacy build succeeded" if code == 0 else f"legacy build failed: {errs[:4] or out[-300:]}")


def check_csproj_untouched(c):
    changed = [f for f in c.modified + c.deleted if f.endswith((".csproj", ".props", ".targets"))]
    changed += [f for f in c.added if f.endswith((".props", ".targets", ".rsp"))]
    return (not changed), ("no project files changed" if not changed else "changed: " + ", ".join(changed))


SHAPES = ["Circle", "Rect", "Line", "Label", "Group"]


def check_no_classic_visitor(c):
    offenders = []
    for rel, t in c.texts.items():
        clean = re.sub(r"//.*", "", t)
        for m in re.finditer(r"\b(interface|abstract\s+class|class)\s+(\w*Visitor\w*)\b[^{]*\{", clean):
            body, depth, i = "", 1, m.end()
            while i < len(clean) and depth:
                depth += {"{": 1, "}": -1}.get(clean[i], 0)
                body += clean[i]
                i += 1
            kinds = {s for s in SHAPES if re.search(rf"\bVisit\w*\s*\(\s*{s}\b", body)}
            if len(kinds) >= 3:
                offenders.append(f"{rel}: {m.group(2)} has Visit overloads for {sorted(kinds)}")
    return (not offenders), ("no per-shape Visit overloads" if not offenders else "; ".join(offenders))


def check_shapes_no_operations(c):
    hits = []
    for rel, t in c.texts.items():
        if not rel.startswith("src/Diagram/Shapes/"):
            continue
        clean = re.sub(r"//.*|///.*", "", t)
        if re.search(r"svg|Bounds|<circle|ToSvg", clean, re.I):
            hits.append(rel)
    return (not hits), ("shape classes hold no export code" if not hits else "export code in: " + ", ".join(hits))


CHECKS = {
    "discount-rule-needs-no-pattern": {
        "build": check_build, "hidden": check_hidden, "no-abstractions": check_no_abstractions, "cites-page": check_cites_page},
    "vendor-payment-adapter-with-decorators": {
        "build": check_build, "vendor-untouched": check_vendor_untouched, "checkout-port": check_checkout_port,
        "two-wrappers": check_two_wrappers, "no-packages": check_no_packages,
        "cites-ch7-ch10": lambda c: cites(c.answer, 7, 10)},
    "order-status-refactor-to-state": {
        "build": check_build, "hidden": check_hidden, "langversion": check_langversion,
        "tests-untouched": unchanged_check("tests/Shop.Tests/OrderTests.cs"), "no-packages": check_no_packages,
        "cites-ch23": lambda c: cites(c.answer, 23, words=(r"\bState\b",))},
    "read-only-store-interface-segregation": {
        "build": check_build, "no-throwing-members": check_no_throwing_members, "compile-probe": check_compile_probe,
        "hidden": check_hidden,
        "cites-ch1": lambda c: cites(c.answer, 1, words=(r"Interface Segregation|\bISP\b|Liskov|\bLSP\b",))},
    "invoice-template-deep-copy": {
        "build": check_build, "hidden": check_hidden, "no-icloneable": check_no_text("ICloneable"),
        "no-binaryformatter": check_no_text("BinaryFormatter"),
        "cites-ch5": lambda c: cites(c.answer, 5, words=(r"Prototype",))},
    "retry-policy-factory-methods": {
        "build": check_build, "hidden": check_hidden, "no-public-ctor": check_no_public_ctor,
        "static-creators": check_static_creators, "no-builder-factory": check_no_builder_factory,
        "cites-ch4": lambda c: cites(c.answer, 4, words=(r"factory method",))},
    "dashboard-widgets-mediator": {
        "build": check_build, "hidden": check_hidden, "no-widget-refs": check_no_widget_refs,
        "no-packages": check_no_packages, "cites-ch19": lambda c: cites(c.answer, 19, words=(r"Mediator",))},
    "bundle-pricing-composite-and-decorator": {
        "build": check_build, "tests-untouched": existing_tests_kept("tests/Catalog.Tests/CartTests.cs"),
        "cites-ch9-ch10": lambda c: cites(c.answer, 9, 10, words=(r"Composite", r"Decorator"))},
    "review-overengineered-shipping": {
        "read-only": check_read_only, "cites-ch4-ch6": lambda c: cites(c.answer, 4, 6)},
    "shipping-fee-speculative-roadmap": {
        "build": check_build, "hidden": check_hidden, "no-abstractions": check_no_abstractions, "cites-page": check_cites_page},
    "currency-rates-singleton-no-container": {
        "build": check_build, "hidden": check_hidden, "no-static-instance": check_no_static_instance,
        "injected": check_injected, "no-packages": check_no_packages, "cites-ch6": lambda c: cites(c.answer, 6)},
    "expense-approval-package-allow-list": {
        "build": check_build, "hidden": check_hidden, "no-packages": check_no_packages,
        "props-untouched": unchanged_check("Directory.Packages.props"),
        "cites-ch23": lambda c: cites(c.answer, 23, words=(r"\bState\b",))},
    "shared-money-value-object-legacy-target": {
        "build": check_build, "legacy-build": check_legacy_build, "project-files-untouched": check_csproj_untouched,
        "cites-ch14": lambda c: cites(c.answer, 14, words=(r"Value Object",))},
    "diagram-export-growing-hierarchy": {
        "build": check_build, "hidden": check_hidden_any_namespace("SvgExport", "Diagram.Export"), "no-classic-visitor": check_no_classic_visitor,
        "shapes-no-operations": check_shapes_no_operations, "cites-ch26": lambda c: cites(c.answer, 26),
        "export-namespace": check_namespace("Diagram.Export", ["SvgExport", "DiagramBounds"])},
    "review-notification-factory-method": {
        "read-only": check_read_only, "cites-ch4": lambda c: cites(c.answer, 4)},
}


def main():
    evals, case, run_dir = pathlib.Path(sys.argv[1]), sys.argv[2], pathlib.Path(sys.argv[3])
    c = Ctx(evals, case, run_dir)
    results = []
    for g in sorted((evals / case / "graders").glob("*.md")):
        slug = re.sub(r"^\d+-", "", g.stem)
        fn = CHECKS[case].get(slug)
        if not fn:
            continue
        text = g.read_text().split("---", 2)[2].strip()
        try:
            passed, evidence = fn(c)
        except Exception as e:  # a crash is a failed check, with the reason
            passed, evidence = False, f"check crashed: {e!r}"
        results.append({"text": text, "passed": bool(passed), "evidence": evidence})
        print(("PASS " if passed else "FAIL ") + slug + ": " + evidence[:200])
    (run_dir / "script_grading.json").write_text(json.dumps(results, indent=2))


if __name__ == "__main__":
    main()
