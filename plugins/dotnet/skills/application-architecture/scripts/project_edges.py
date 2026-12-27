#!/usr/bin/env python3
"""Report evaluated references and literal XML imports for trusted .NET projects."""
import argparse
import json
from pathlib import Path
import subprocess
import sys
import xml.etree.ElementTree as ET


def display(path):
    path = Path(path).resolve()
    try:
        return path.relative_to(Path.cwd()).as_posix()
    except ValueError:
        return path.as_posix()


def imports(path):
    # These are declarations, not proof of the active import chain. MSBuild
    # resolves property expressions, SDK defaults and glob expansion.
    for node in ET.parse(path).iter():
        if node.tag.split("}")[-1] == "Import" and "Project" in node.attrib:
            entry = {"file": display(path), "project": node.attrib["Project"]}
            if "Condition" in node.attrib:
                entry["condition"] = node.attrib["Condition"]
            yield entry


def evaluate(project, options):
    args = ["dotnet", "msbuild", str(project.resolve()), "-nologo", "-getItem:ProjectReference"]
    for name, value in (("Configuration", options.configuration), ("TargetFramework", options.framework)):
        if value:
            args.append(f"-property:{name}={value}")
    result = subprocess.run(args, capture_output=True, text=True, timeout=60)
    if result.returncode:
        raise ValueError(f"{project}: {result.stdout}{result.stderr}")
    if result.stderr:
        print(result.stderr, file=sys.stderr, end="")
    references = json.loads(result.stdout)["Items"]["ProjectReference"]
    return {
        "project": display(project),
        "imports": list(imports(project)),
        "references": [{"target": display(item["FullPath"]),
                        "defined_in": display(item["DefiningProjectFullPath"])}
                       for item in references],
    }


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("projects", nargs="+", type=Path)
    cli.add_argument("--configuration", help="evaluate a specific configuration such as Release")
    cli.add_argument("--framework", help="evaluate one target framework of a multi-targeted project")
    options = cli.parse_args()
    try:
        results = [evaluate(project, options) for project in options.projects]
    except (OSError, ValueError, KeyError, ET.ParseError, subprocess.TimeoutExpired) as error:
        cli.exit(1, f"Could not establish project references: {error}\n")
    print(json.dumps(results, indent=2))


if __name__ == "__main__":
    main()
