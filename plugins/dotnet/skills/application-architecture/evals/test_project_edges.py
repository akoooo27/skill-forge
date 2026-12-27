"""Exercise the same MSBuild invocation available to a reviewer."""
import json
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest

SCRIPT = Path(__file__).resolve().parents[1] / "scripts/project_edges.py"


class Graph(unittest.TestCase):
    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.cwd = Path(tmp.name)
        (self.cwd / "Library").mkdir()
        (self.cwd / "build").mkdir()
        for name in ("Core", "Adapter"):
            (self.cwd / (name + ".csproj")).write_text('<Project Sdk="Microsoft.NET.Sdk"/>')
        (self.cwd / "Directory.Build.props").write_text(
            '<Project><PropertyGroup><TargetFramework>net11.0</TargetFramework></PropertyGroup></Project>')
        (self.cwd / "Library/App.csproj").write_text(
            '<Project Sdk="Microsoft.NET.Sdk"><Import Project="../build/edges.targets"/>'
            '<ItemGroup><ProjectReference Include="../Core.csproj"/></ItemGroup></Project>')
        (self.cwd / "build/edges.targets").write_text(
            """<Project><ItemGroup Condition="'$(Configuration)'=='Debug'">
            <ProjectReference Include="../Adapter.csproj"/></ItemGroup></Project>""")

    def run_graph(self, *args):
        return subprocess.run([sys.executable, str(SCRIPT), *args], cwd=self.cwd,
                              capture_output=True, text=True, timeout=45)

    def test_importer_defining_file_and_evaluated_targets_are_distinct(self):
        result = self.run_graph("Library/App.csproj", "--configuration", "Debug")
        self.assertEqual(result.returncode, 0, result.stderr)
        graph, = json.loads(result.stdout)
        self.assertEqual(graph["project"], "Library/App.csproj")
        self.assertEqual({x["target"]: x["defined_in"] for x in graph["references"]},
                         {"Core.csproj": "Library/App.csproj", "Adapter.csproj": "build/edges.targets"})
        self.assertEqual(graph["imports"], [{"file": "Library/App.csproj", "project": "../build/edges.targets"}])

    def test_inactive_reference_is_absent_even_when_file_is_imported(self):
        result = self.run_graph("Library/App.csproj", "--configuration", "Release")
        self.assertEqual(result.returncode, 0, result.stderr)
        graph, = json.loads(result.stdout)
        self.assertEqual([item["target"] for item in graph["references"]], ["Core.csproj"])
        self.assertEqual(len(graph["imports"]), 1)

    def test_failed_evaluation_never_reports_an_empty_graph(self):
        (self.cwd / "build/edges.targets").unlink()
        result = self.run_graph("Library/App.csproj")
        self.assertNotEqual(result.returncode, 0)
        self.assertEqual(result.stdout, "")
        self.assertIn("edges.targets", result.stderr)
