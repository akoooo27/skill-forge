#!/usr/bin/env python3
"""Check the compiled and evaluated boundaries in the skill's runnable examples.

Run from any directory with Python 3.9+ and the .NET SDK used by the examples:
    python3 boundaries.py [--mutate] [path-to-examples]

Project references come from evaluated MSBuild items. Public API checks use
reflection over freshly built assemblies. The feature namespace rule is a
source-level import/qualified-name check; this small example has no analyzer.
"""

from __future__ import annotations

import json
import argparse
from pathlib import Path
import re
import shutil
import subprocess
import sys
import tempfile


SCRIPT = Path(__file__).resolve()
DEFAULT_EXAMPLES = SCRIPT.parents[1] / "references" / "examples"


def run(args: list[str], cwd: Path | None = None) -> str:
    result = subprocess.run(args, cwd=cwd, text=True, stdout=subprocess.PIPE,
                            stderr=subprocess.STDOUT, check=False)
    if result.returncode:
        raise RuntimeError(f"command failed ({result.returncode}): {' '.join(args)}\n{result.stdout}")
    return result.stdout


def evaluated_references(project: Path) -> list[Path]:
    raw = run(["dotnet", "msbuild", str(project), "-getItem:ProjectReference"])
    data = json.loads(raw)
    return [Path(item["FullPath"]).resolve()
            for item in data.get("Items", {}).get("ProjectReference", [])]


def check_graph(examples: Path) -> list[str]:
    root = examples / "Procurement"
    modules = {name: root / name / f"{name}.csproj" for name in ("Purchasing", "Receiving")}
    edges = {name: evaluated_references(project) for name, project in modules.items()}
    problems: list[str] = []
    for source, targets in edges.items():
        other = "Receiving" if source == "Purchasing" else "Purchasing"
        if modules[other].resolve() in targets:
            problems.append(f"project dependency: {source} must not reference {other}")

    rentals_core = examples / "Rentals" / "Rentals.Core" / "Rentals.Core.csproj"
    rentals_host = examples / "Rentals" / "Rentals.Host" / "Rentals.Host.csproj"
    if rentals_host.resolve() in evaluated_references(rentals_core):
        problems.append("project dependency: Rentals.Core must not reference Rentals.Host")

    # Detect cycles in the evaluated graph of every project in this example.
    projects = {p.resolve() for p in root.rglob("*.csproj")}
    graph = {p: [q for q in evaluated_references(p) if q in projects] for p in projects}
    visiting: list[Path] = []
    visited: set[Path] = set()

    def visit(node: Path) -> None:
        if node in visiting:
            cycle = visiting[visiting.index(node):] + [node]
            problems.append("project dependency cycle: " + " -> ".join(p.parent.name for p in cycle))
            return
        if node in visited:
            return
        visiting.append(node)
        for target in graph[node]:
            visit(target)
        visiting.pop()
        visited.add(node)

    for project in sorted(projects):
        visit(project)
    return problems


def build(examples: Path, project: str) -> Path:
    csproj = examples / project
    run(["dotnet", "build", str(csproj), "--nologo", "-v:q"], cwd=examples)
    name = csproj.stem
    return csproj.parent / "bin" / "Debug" / "net11.0" / f"{name}.dll"


INSPECTOR = r"""
using System.Reflection;
using System.Runtime.Loader;
var a = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new {
    exported = a.GetExportedTypes().Select(t => t.FullName).Order(StringComparer.Ordinal),
    all = a.GetTypes().Select(t => t.FullName).Order(StringComparer.Ordinal)
}));
"""


def assembly_types(assembly: Path) -> tuple[set[str], set[str]]:
    with tempfile.TemporaryDirectory(prefix="architecture-boundary-") as td:
        temp = Path(td)
        (temp / "Inspector.csproj").write_text(
            '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType>'
            '<TargetFramework>net11.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings>'
            '</PropertyGroup></Project>', encoding="utf-8")
        (temp / "Program.cs").write_text(INSPECTOR, encoding="utf-8")
        output = run(["dotnet", "run", "--project", str(temp / "Inspector.csproj"),
                      "--", str(assembly)], cwd=temp)
    data = json.loads(output.strip().splitlines()[-1])
    return set(data["exported"]), set(data["all"])


PURCHASING_PUBLIC = {
    "Procurement.Purchasing.PurchasingModule",
    "Procurement.Purchasing.PlacePurchaseOrder",
    "Procurement.Purchasing.PurchaseOrderLine",
    "Procurement.Purchasing.PurchaseOrderSummary",
    "Procurement.Purchasing.PurchaseOrderPlaced",
    "Procurement.Purchasing.OutboxMessage",
    "Procurement.Purchasing.ChangedRequestException",
}

RECEIVING_PUBLIC = {
    "Procurement.Receiving.ReceivingModule",
    "Procurement.Receiving.ReceiveStatus",
    "Procurement.Receiving.ReceiptSummary",
    "Procurement.Receiving.ReceiveOrderLine",
    "Procurement.Receiving.ReceivePurchaseOrder",
    "Procurement.Receiving.ReceiveResult",
    "Procurement.Receiving.ChangedMessageException",
}

RENTALS_CORE_PUBLIC = {
    "Rentals.Core.EquipmentUnit", "Rentals.Core.RentalPeriod", "Rentals.Core.RentalPrice",
    "Rentals.Core.BookingStatus", "Rentals.Core.RentalBooking", "Rentals.Core.IRentalStore",
    "Rentals.Core.ReservationResult", "Rentals.Core.PaymentResult", "Rentals.Core.IPaymentGateway",
    "Rentals.Core.PaymentUnavailableException", "Rentals.Core.RentalApplication",
    "Rentals.Core.EquipmentUnavailableException", "Rentals.Core.IdempotencyConflictException",
}


def check_public_surface(examples: Path) -> list[str]:
    projects = {
        "Procurement/Purchasing/Purchasing.csproj": PURCHASING_PUBLIC,
        "Procurement/Receiving/Receiving.csproj": RECEIVING_PUBLIC,
        "Rentals/Rentals.Core/Rentals.Core.csproj": RENTALS_CORE_PUBLIC,
    }
    problems: list[str] = []
    for relative, allowed in projects.items():
        assembly = build(examples, relative)
        actual, all_types = assembly_types(assembly)
        unexpected = actual - allowed
        missing = allowed - actual
        label = Path(relative).parent.name
        for name in sorted(unexpected):
            problems.append(f"public surface: {label} exports unauthorized type {name}")
        for name in sorted(missing):
            problems.append(f"public surface: {label} is missing expected contract type {name}")
        if label == "Rentals.Core":
            for name in sorted(all_types):
                if name in {"Rentals.Core.InMemoryRentalStore", "Rentals.Core.SimulatedPaymentGateway",
                            "Rentals.Core.PaymentBehavior"}:
                    problems.append(f"Core provider leak: Rentals.Core contains provider type {name}")
    return problems


def check_feature_dependencies(examples: Path) -> list[str]:
    depot = examples / "Depot" / "Depot"
    problems: list[str] = []
    pattern = re.compile(r"\bDepot\.Features\.(\w+)")
    for source in sorted(depot.rglob("*.cs")):
        own = source.parent.name if source.parent.parent.name == "Features" else None
        for match in pattern.finditer(source.read_text(encoding="utf-8")):
            target = match.group(1)
            if own and target != own:
                problems.append(f"feature dependency: {source.relative_to(examples)} references sibling feature {target}")
    return problems


def check_compiler_denial(examples: Path) -> list[str]:
    purchasing = examples / "Procurement" / "Purchasing" / "Purchasing.csproj"
    with tempfile.TemporaryDirectory(prefix="architecture-compiler-probe-") as td:
        temp = Path(td)
        reference = str(purchasing).replace("&", "&amp;").replace('"', "&quot;")
        (temp / "CompilerProbe.csproj").write_text(
            '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net11.0</TargetFramework>'
            '<ImplicitUsings>enable</ImplicitUsings><TreatWarningsAsErrors>true</TreatWarningsAsErrors>'
            '</PropertyGroup><ItemGroup><ProjectReference Include="' + reference + '" />'
            '</ItemGroup></Project>', encoding="utf-8")
        (temp / "Program.cs").write_text(
            "using Procurement.Purchasing;\n"
            "internal sealed class AccessProbe { private object value = new PurchasingModule.PurchasingStore(); }\n",
            encoding="utf-8")
        result = subprocess.run(["dotnet", "build", str(temp / "CompilerProbe.csproj"), "--nologo", "-v:q"],
                                cwd=temp, text=True, stdout=subprocess.PIPE,
                                stderr=subprocess.STDOUT, check=False)
    if result.returncode == 0 or "CS0122" not in result.stdout or "PurchasingStore" not in result.stdout:
        return ["compiler access guard: expected CS0122 when host code reaches PurchasingModule.PurchasingStore"]
    print("Compiler access probe passed: unauthorized PurchasingStore access failed with CS0122")
    return []


def check_examples(examples: Path) -> list[str]:
    problems = check_graph(examples)
    problems += check_feature_dependencies(examples)
    if problems:
        return problems
    problems += check_public_surface(examples)
    if not problems:
        problems += check_compiler_denial(examples)
    return problems


def mutate_copy(source: Path, edits: list[tuple[str, str, str]]) -> tempfile.TemporaryDirectory:
    temp = tempfile.TemporaryDirectory(prefix="architecture-mutation-")
    target = Path(temp.name) / "examples"
    shutil.copytree(source, target, ignore=shutil.ignore_patterns("bin", "obj"))
    for relative, old, new in edits:
        path = target / relative
        text = path.read_text(encoding="utf-8")
        if old not in text:
            temp.cleanup()
            raise RuntimeError(f"mutation target changed unexpectedly: {relative}")
        path.write_text(text.replace(old, new, 1), encoding="utf-8")
    return temp


def check_mutations(examples: Path) -> list[str]:
    cases = [
        ("forbidden module direction", [
            ("Procurement/Purchasing/Purchasing.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />",
             '<Project Sdk="Microsoft.NET.Sdk"><ItemGroup><ProjectReference Include="../Receiving/Receiving.csproj" />'
             '</ItemGroup></Project>')], "Purchasing must not reference Receiving"),
        ("project cycle", [
            ("Procurement/Purchasing/Purchasing.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />",
             '<Project Sdk="Microsoft.NET.Sdk"><ItemGroup><ProjectReference Include="../Receiving/Receiving.csproj" />'
             '</ItemGroup></Project>'),
            ("Procurement/Receiving/Receiving.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />",
             '<Project Sdk="Microsoft.NET.Sdk"><ItemGroup><ProjectReference Include="../Purchasing/Purchasing.csproj" />'
             '</ItemGroup></Project>')], "project dependency cycle"),
        ("Core to Host reference", [
            ("Rentals/Rentals.Core/Rentals.Core.csproj", "<Project Sdk=\"Microsoft.NET.Sdk\" />",
             '<Project Sdk="Microsoft.NET.Sdk"><ItemGroup><ProjectReference Include="../Rentals.Host/Rentals.Host.csproj" />'
             '</ItemGroup></Project>')], "Rentals.Core must not reference Rentals.Host"),
        ("unexpected compiled export", [
            ("Procurement/Purchasing/PurchasingModule.cs", "namespace Procurement.Purchasing;",
             "namespace Procurement.Purchasing;\npublic sealed class AccidentalStoreExport {}")],
         "exports unauthorized type Procurement.Purchasing.AccidentalStoreExport"),
        ("Core provider leak", [
            ("Rentals/Rentals.Core/RentalApplication.cs", "namespace Rentals.Core;",
             "namespace Rentals.Core;\ninternal sealed class SimulatedPaymentGateway {}")],
         "Core provider leak: Rentals.Core contains provider type Rentals.Core.SimulatedPaymentGateway"),
        ("sibling feature dependency", [
            ("Depot/Depot/Features/FulfillOrder/FulfillOrderHandler.cs", "using Depot.Inventory;",
             "using Depot.Inventory;\nusing Depot.Features.RegisterItem;")],
         "references sibling feature RegisterItem"),
    ]
    failures: list[str] = []
    for label, edits, expected in cases:
        temp = mutate_copy(examples, edits)
        try:
            actual = check_examples(Path(temp.name) / "examples")
            if not any(expected in problem for problem in actual):
                failures.append(f"mutation probe '{label}' did not produce expected diagnostic: {expected}")
            else:
                print(f"Mutation probe passed: {label}")
        finally:
            temp.cleanup()
    return failures


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--mutate", action="store_true",
                        help="run isolated violation copies, then repeat the clean check")
    parser.add_argument("examples", nargs="?", type=Path, default=DEFAULT_EXAMPLES)
    args = parser.parse_args()
    examples = args.examples.resolve()
    if not examples.is_dir():
        print(f"examples directory not found: {examples}", file=sys.stderr)
        return 2
    with tempfile.TemporaryDirectory(prefix="architecture-clean-") as temp:
        clean = Path(temp) / "examples"
        shutil.copytree(examples, clean, ignore=shutil.ignore_patterns("obj", "bin", "TestResults"))
        return verify(clean, args.mutate)


def verify(examples: Path, mutate: bool) -> int:
    try:
        problems = check_examples(examples)
        if problems:
            print("Architecture boundary violations:")
            for problem in problems:
                print(f"- {problem}")
            return 1
        if mutate:
            problems = check_mutations(examples)
            if problems:
                print("Mutation checks failed:")
                for problem in problems:
                    print(f"- {problem}")
                return 1
            print("Repeating clean boundary check after mutation probes...")
            problems = check_examples(examples)
    except (OSError, RuntimeError, json.JSONDecodeError) as exc:
        print(f"boundary check could not complete: {exc}", file=sys.stderr)
        return 2
    if problems:
        print("Architecture boundary violations:")
        for problem in problems:
            print(f"- {problem}")
        return 1
    print("Architecture boundaries passed: evaluated project graph, public contracts, and feature dependencies.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
