"""Protect the distinction between a catalog entry, a mention and an injected guide."""
from pathlib import Path
import unittest

from check_catalog import inspect_request


def message(role, text):
    return {"type": "message", "role": role, "content": [{"text": text}]}


class CatalogRequestTests(unittest.TestCase):
    prompt = "Review the rule."
    path = "ddd/1.0.0/skills/domain-modeling/SKILL.md"
    description = "Use to review business rules."
    entry = "- ddd:domain-modeling: (file: r1/" + path + ")"

    def inspect(self, listing, enabled=True, prompt=None, root="/installed", outside=""):
        text = (f"<skills_instructions>\n### Skill roots\n- `r1` = `{root}`\n"
                f"### Available skills\n{listing}\n</skills_instructions>\n{outside}")
        request = [message("developer", text), message("user", prompt or self.prompt)]
        expected = {"ddd:domain-modeling": self.path} if enabled else {}
        return inspect_request(request, prompt or self.prompt, Path("/installed"), expected, self.description)

    def test_reports_description_visibility_separately_from_registration(self):
        self.assertFalse(self.inspect(self.entry))
        self.assertTrue(self.inspect(self.entry.replace("(file:", self.description + " (file:")))

    def test_disabling_ddd_must_keep_every_neighbor_and_ignore_system_skills(self):
        expected = {"api:one": "api/1/skills/one/SKILL.md", "api:two": "api/1/skills/two/SKILL.md"}
        header = ("<skills_instructions>\n### Skill roots\n- `r0` = `/system`\n"
                  "- `r2` = `/installed`\n### Available skills\n"
                  "- builtin: (file: r0/builtin/SKILL.md)\n"
                  "- api:one: (file: r2/api/1/skills/one/SKILL.md)\n")
        second = "- api:two: (file: /installed/api/1/skills/two/SKILL.md)\n"

        def inspect(extra):
            request = [message("developer", header + extra + "</skills_instructions>"), message("user", self.prompt)]
            return inspect_request(request, self.prompt, Path("/installed"), expected, self.description)

        self.assertFalse(inspect(second))
        with self.assertRaises(ValueError):
            inspect("")

    def test_mentions_outside_the_catalog_cannot_supply_an_entry(self):
        with self.assertRaises(ValueError):
            self.inspect("", prompt="What is ddd:domain-modeling?")
        with self.assertRaises(ValueError):
            self.inspect("", outside=self.entry)

    def test_rejects_wrong_cache_or_duplicate(self):
        with self.assertRaises(ValueError):
            self.inspect(self.entry, root="/other/cache")
        for listing in (self.entry.replace("r1/ddd/", "r1/other/"), self.entry + "\n" + self.entry):
            with self.subTest(listing=listing), self.assertRaises(ValueError):
                self.inspect(listing)

    def test_disabled_skill_cannot_leak_under_an_alias(self):
        self.assertFalse(self.inspect("", False, "What is ddd:domain-modeling?"))
        for listing in (self.entry, self.entry.replace("ddd:", ""), self.entry.replace("ddd:domain-modeling", "alias")):
            with self.subTest(listing=listing), self.assertRaises(ValueError):
                self.inspect(listing, False)

    def test_rejects_injection_even_if_the_catalog_matches(self):
        with self.assertRaises(ValueError):
            self.inspect(self.entry, outside="# Domain modeling\nStart with the requested outcome.")
