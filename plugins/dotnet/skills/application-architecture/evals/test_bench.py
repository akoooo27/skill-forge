"""Offline checks for trial isolation, evidence inclusion, order and acceptance arithmetic."""
from contextlib import redirect_stdout
import io
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

import bench


class Trials(unittest.TestCase):
    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.root = Path(tmp.name)
        self.group = "development"
        self.cases = bench.cases(self.group)
        for index, case in enumerate(self.cases):
            folder = self.root / self.group / case.name
            names = list(bench.load(case / "checks.json")["rubric"])
            order = list(bench.ARMS)[::(-1 if index % 2 else 1)]
            grades = {}
            for letter, arm in zip("AB", order):
                path = folder / arm
                path.mkdir(parents=True)
                bench.save(path / "usage.json", dict(opened=False, seconds=1, input_tokens=100,
                                                      output_tokens=50, cached_input_tokens=10))
                bench.save(path / "evidence.json", {"changed": {}, "build": True, "behavior": True, "executions": []})
                grades[letter] = dict(scores={n: [1 if arm == "baseline" else 2, "example evidence"]
                                              for n in names}, critical=[], excess=[])
            bench.save(folder / "grades.json", grades)
            bench.save(folder / "order.json", order)

    def result(self):
        with redirect_stdout(io.StringIO()):
            bench.report(self.root, self.group)
        return bench.load(self.root / self.group / "summary.json")

    def test_alternating_assignment_and_dimension_means(self):
        result = self.result()
        self.assertTrue(result["passed"])
        self.assertEqual(result["baseline"]["mean"], 50)
        self.assertEqual(result["treatment"]["dimensions"]["ownership"], 2)
        self.assertEqual(result["treatment"]["totals"]["seconds"], len(self.cases))

    def test_hidden_probe_failure_blocks_perfect_prose(self):
        path = self.root / self.group / "credit/treatment/evidence.json"
        bench.save(path, {"changed": {}, "build": True, "behavior": False})
        self.assertFalse(self.result()["passed"])

    def test_review_edit_blocks_acceptance(self):
        path = self.root / self.group / "pr-review/treatment/evidence.json"
        bench.save(path, {"changed": {"Host/Checkout.cs": "edited"}})
        self.assertFalse(self.result()["passed"])

    def test_serious_or_excess_flags_cannot_be_averaged_away(self):
        path = self.root / self.group / self.cases[0].name / "grades.json"
        for flag in ("critical", "excess"):
            grades = bench.load(path)
            grades["B"][flag] = ["bad change"]
            bench.save(path, grades)
            self.assertFalse(self.result()["passed"])
            grades["B"][flag] = []
            bench.save(path, grades)

    def test_large_loss_blocks_aggregate_gain(self):
        path = self.root / self.group / self.cases[0].name / "grades.json"
        grades = bench.load(path)
        for item in list(grades["B"]["scores"].values())[:3]:
            item[0] = 0
        bench.save(path, grades)
        self.assertEqual(self.result()["differences"][self.cases[0].name], -25)
        self.assertFalse(self.result()["passed"])

    def test_initial_git_metadata_covers_checkout_and_worktree_pointer(self):
        git = self.root / ".git"
        self.assertEqual(bench.workspace_evidence(self.root), {"git_metadata_at_root": False})
        git.mkdir()
        self.assertEqual(bench.workspace_evidence(self.root), {"git_metadata_at_root": True})
        git.rmdir()
        git.write_text("gitdir: ../metadata")
        self.assertEqual(bench.workspace_evidence(self.root), {"git_metadata_at_root": True})

    def test_success_can_still_emit_diagnostics(self):
        trace = [dict(command="python3 check.py", exit_code=0,
                      aggregated_output=f"python3: error: couldn't create cache file '{self.root}/cache'\nOK")]
        self.assertEqual(bench.execution_evidence(trace, self.root),
                         [{"command": "python3 check.py", "exit": 0,
                           "diagnostics": ["python3: error: couldn't create cache file './cache'"]}])

    def test_blind_diagnostics_keep_read_only_tool_failures(self):
        trace = [dict(command="cat .agents/skills/demo/SKILL.md", exit_code=0, aggregated_output="text"),
                 dict(command=f"git -C {self.root} status", exit_code=1,
                      aggregated_output=f"{self.root}: tool missing")]
        self.assertEqual(bench.execution_evidence(trace, self.root),
                         [{"command": "git -C . status", "exit": 1, "diagnostics": [".: tool missing"]}])

    def test_source_read_has_evidence_without_disclosing_install_path(self):
        trace = [dict(command=f"cat {bench.PLUGIN_SKILL}/references/source-map.md", exit_code=0,
                      aggregated_output="# Source map and derivation limits")]
        self.assertEqual(bench.execution_evidence(trace, self.root),
                         [{"command": "read local source-map.md", "exit": 0}])

    def test_header_alone_cannot_attest_a_read_of_the_map(self):
        trace = [dict(command=f"cat {bench.PLUGIN_SKILL}/references/selection.md", exit_code=0,
                      aggregated_output="# Source map and derivation limits")]
        evidence = bench.execution_evidence(trace, self.root)
        self.assertFalse(any("read local source-map.md" in row["command"] for row in evidence))

    def test_judge_gets_matching_relative_locator_and_verified_read(self):
        path = self.root / "submission"
        path.mkdir()
        rel = "references/source-map.md"
        (path / "answer.md").write_text(f"See [notes]({bench.PLUGIN_SKILL}/{rel}#registration-trace)")
        trace = [dict(command=f"cat {bench.PLUGIN_SKILL}/{rel}", exit_code=0,
                      aggregated_output=(bench.SKILL / rel).read_text())]
        bench.save(path / "evidence.json", {"executions": bench.execution_evidence(trace, self.root)})
        record = bench.submission(path)
        self.assertEqual(record["answer"], f"See [notes]({rel}#registration-trace)")
        self.assertEqual(record["verified_local_reads"], [rel])
        self.assertNotIn(str(bench.PLUGIN_SKILL.parent), str(record))

    def test_multiple_complete_reads_survive_unrelated_search_failure(self):
        path = self.root / "submission"
        path.mkdir()
        guides = ["references/source-map.md", "references/workflows.md"]
        trace = [dict(command=" && ".join(f"cat {bench.PLUGIN_SKILL}/{g}" for g in guides) +
                      " && rg --files", exit_code=1,
                      aggregated_output="".join((bench.SKILL / g).read_text() for g in guides))]
        recorded = bench.execution_evidence(trace, self.root)
        self.assertEqual(recorded[0]["exit"], 1)
        (path / "answer.md").write_text("Checked both local guides.")
        bench.save(path / "evidence.json", {"executions": recorded})
        record = bench.submission(path)
        self.assertEqual(record["verified_local_reads"], guides)
        self.assertNotIn(str(bench.PLUGIN_SKILL.parent), str(record))

    def test_failed_command_with_only_a_heading_is_not_a_complete_read(self):
        trace = [dict(command=f"cat {bench.PLUGIN_SKILL}/references/workflows.md", exit_code=1,
                      aggregated_output="# Follow the write to its observable outcome")]
        self.assertFalse(bench.execution_evidence(trace, self.root)[0].get("complete_guides"))

    def test_relative_read_needs_matching_path_and_content(self):
        guide = "references/inventory.md"
        output = (bench.SKILL / guide).read_text()
        def reads(command, text):
            trace = [dict(command=command, exit_code=0, aggregated_output=text)]
            return bench.execution_evidence(trace, self.root)[0].get("complete_guides")
        self.assertEqual(reads("cat " + guide, output), [guide])
        self.assertFalse(reads("cat " + guide, output[:90]))
        self.assertFalse(reads("cat unrelated.md", output))

    def test_failed_read_or_citation_is_not_verification(self):
        path = self.root / "submission"
        path.mkdir()
        (path / "answer.md").write_text("See references/source-map.md")
        for log in ([], [{"command": "read local source-map.md", "exit": 1}]):
            bench.save(path / "evidence.json", {"executions": log})
            self.assertEqual(bench.submission(path)["verified_local_reads"], [])

    def test_judge_receives_the_independently_built_solution_not_an_assumed_name(self):
        path = self.root / "submission"
        path.mkdir()
        (path / "answer.md").write_text("Built the solution.")
        bench.save(path / "evidence.json", {"executions": []})
        bench.save(path / "verification.json", [[["build", "Workshop.slnx"], 0,
                                                 "Build succeeded.", ""]])
        self.assertEqual(bench.submission(path)["independent_checks"],
                         [{"args": ["build", "Workshop.slnx"], "exit": 0}])

    def test_script_failure_names_tool_and_keeps_diagnostic_without_install_path(self):
        trace = [dict(command=f"python3 {bench.PLUGIN_SKILL}/scripts/project_edges.py src/App.csproj",
                      exit_code=1, aggregated_output="xcrun: invalid active developer path")]
        record = bench.execution_evidence(trace, self.root)[0]
        self.assertEqual(record["exit"], 1)
        self.assertIn("project_edges.py", record["command"])
        self.assertIn("xcrun", record["diagnostics"][0])
        self.assertNotIn(str(bench.PLUGIN_SKILL.parent), str(record))

    def test_script_inspection_and_msbuild_evaluation_are_distinct(self):
        script = bench.PLUGIN_SKILL / "scripts/project_edges.py"
        data = [{"project": "X.csproj", "imports": [],
                 "references": [{"target": "Y.csproj", "defined_in": "build.targets"}]}]
        trace = [dict(command=f"cat {script}", exit_code=0, aggregated_output="import json"),
                 dict(command=f"python3 '{script}' X.csproj", exit_code=0,
                      aggregated_output="launcher warning\n" + bench.json.dumps(data, indent=2))]
        read, run = bench.execution_evidence(trace, self.root)
        self.assertIn("cat ", read["command"])
        self.assertNotIn("msbuild_results", read)
        self.assertIn("python3 ", run["command"])
        self.assertNotIn(str(bench.PLUGIN_SKILL), str(run))
        self.assertEqual(run["msbuild_results"], data)

    def test_chapter_inventory_and_sections_are_both_available_for_source_grading(self):
        material = bench.historical_reference(bench.SKILL)
        self.assertIn("18 Choosing the Appropriate Architecture Style", material)
        self.assertIn("Decision Criteria", material)

    def test_source_grading_includes_guide_attribution_without_the_exercises(self):
        material = bench.historical_reference(bench.SKILL)
        self.assertIn("references/slices.md", material)
        self.assertIn("His article supplies no mandated library", material)
        self.assertNotIn("Original shipping examples", material)

    def test_guide_citations_use_the_observed_local_text_separately_from_history(self):
        guides = ["references/slices.md", "references/inventory.md", "../SKILL.md"]
        one = {"verified_local_reads": guides}
        two = {"verified_local_reads": []}
        local = bench.guide_evidence(bench.SKILL, one, two)
        self.assertEqual(local, bench.guide_evidence(bench.SKILL, two, one))
        self.assertEqual(set(local), {"references/slices.md"})
        self.assertIn("importing its validators", local["references/slices.md"])
        self.assertNotIn("importing its validators", bench.historical_reference(bench.SKILL))
        self.assertEqual(bench.guide_evidence(bench.SKILL, two, two), {})

    def test_inline_evidence_is_identical_for_unclaimed_and_verified_instructions(self):
        folder = self.root / self.group / "credit"
        for arm in bench.ARMS:
            (folder / arm / "answer.md").write_text("One defect.")
            (folder / arm / "prompt.txt").write_text("Review this.")
        path = folder / "treatment"
        (path / "prompt.txt").write_text(f"Use ${bench.NAME}.\nReview this.")
        before = bench.instruction_context(folder)
        (path / "answer.md").write_text("I applied the application architecture skill.")
        self.assertEqual(before, bench.instruction_context(folder))
        self.assertIn("if any", before)
        self.assertNotIn("instruction_evidence", bench.submission(path))
        self.assertNotIn(bench.NAME, before)
        (folder / "baseline" / "answer.md").write_text((path / "answer.md").read_text())
        self.assertNotEqual(bench.instruction_context(folder), before)

    def test_missing_or_inconsistent_program_results_cannot_pass(self):
        path = self.root / self.group / "credit/treatment/evidence.json"
        for checks in ({}, {"build": True}, {"build": False, "behavior": True}):
            with self.subTest(checks=checks):
                bench.save(path, {"changed": {}, **checks})
                self.assertFalse(self.result()["passed"])

    def test_normalizes_only_the_authors_own_workspace_in_citations(self):
        path = self.root / "answer"
        path.mkdir()
        bench.save(path / "evidence.json", {"executions": []})
        (path / "workspace.txt").write_text("/isolated/work")
        (path / "answer.md").write_text(
            "[Job](/isolated/work/Job.cs:17), /isolated/other/Job.cs and /isolated/work2/Job.cs")
        self.assertEqual(bench.submission(path)["answer"],
                         "[Job](Job.cs:17), /isolated/other/Job.cs and /isolated/work2/Job.cs")

    def test_offline_and_length_constraints_reach_judge_and_both_subjects(self):
        case = self.cases[0]
        self.assertEqual(bench.task_prompt(case), (case / "prompt.md").read_text() +
                         "\nStay in this project, offline. No follow-ups. Limit the final response to 400 words.")

    @patch.object(bench, "DISCOVERY_PROJECT", True)
    def test_optional_discovery_context_cannot_change_scored_fixtures(self):
        for case in self.cases:
            self.assertEqual(bench.case_files(self.group, case), case / "files")
        for case in bench.cases("discovery"):
            context = bench.case_files("discovery", case)
            self.assertTrue((context / "Store.slnx").is_file())
            self.assertFalse(any(p.name in ("SKILL.md", "checks.json", "bin", "obj")
                                 for p in context.rglob("*")))

    @patch.object(bench, "INSTALLED", False)
    def test_stage_never_exposes_key_or_other_arm(self):
        (self.root / "snapshot").mkdir()
        (self.root / "snapshot/SKILL.md").write_text("runtime")
        for arm in bench.ARMS:
            path = self.root / arm
            path.mkdir()
            bench.stage(path, self.root, arm)
            self.assertEqual(bench.files(path), {} if arm == "baseline" else
                             {".runner/.agents/skills/dotnet/application-architecture/SKILL.md": "runtime"})


if __name__ == "__main__":
    unittest.main()
