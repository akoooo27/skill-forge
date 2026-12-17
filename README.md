<p align="center">
  <img src="assets/skill-forge-512.png" width="160" alt="Skill Forge logo: a hexagon of folded ribbons around a glowing star">
</p>

<h1 align="center">Skill Forge</h1>

<p align="center">Agent Skills for .NET and C# development, written once and installed in both Claude Code and Codex.</p>

## Skills

The skills are written for .NET and C# projects and tested on .NET 11.

| Plugin | Skill | Purpose | Claude Code | Codex |
|---|---|---|---|---|
| `testing` | `khorikov-testing` | Plan, write, run and review tests the way Khorikov's *Unit Testing* teaches. | `/testing:khorikov-testing` | `$testing:khorikov-testing` |
| `prompting` | `prompt-forge` | Turn a rough idea dump into a structured, ready-to-paste prompt. | `/prompting:prompt-forge` | `$prompting:prompt-forge` |
| `design` | `nesteruk-patterns` | Choose a design pattern, or decide that none is needed, and refactor C# code toward it the way Nesteruk's *Design Patterns in .NET 6* teaches. | `/design:nesteruk-patterns` | `$design:nesteruk-patterns` |
| `api` | `geewax-api-design` | Design new endpoints, DTOs and `.proto` services, or review an API diff, the way Geewax's *API Design Patterns* teaches, with breaking changes first. | `/api:geewax-api-design` | `$api:geewax-api-design` |

You rarely type these. Both tools pick a skill on their own when a request matches its description.

The `testing` skill runs a small Python script to check that new tests catch bugs, so it needs `python3` on your PATH.

## Install

**Claude Code** installs per repo. Add the marketplace once, then run the installs inside each repo and commit `.claude/settings.json`:

```bash
claude plugin marketplace add akoooo27/skill-forge
claude plugin install testing@skill-forge --scope project
claude plugin install prompting@skill-forge --scope project
claude plugin install design@skill-forge --scope project
claude plugin install api@skill-forge --scope project
```

**Codex** installs once for your user:

```bash
codex plugin marketplace add akoooo27/skill-forge
codex plugin add testing@skill-forge
codex plugin add prompting@skill-forge
codex plugin add design@skill-forge
codex plugin add api@skill-forge
```

Restart the tool afterwards. For local scope, uninstalling and automatic updates, see [docs/advanced.md](docs/advanced.md).

## Update

- **Claude Code:** run `claude plugin marketplace update skill-forge` once, then `claude plugin update <plugin>@skill-forge --scope project` in each repo. To skip this, turn on [automatic updates](docs/advanced.md#automatic-updates).
- **Codex:** run `codex plugin marketplace upgrade skill-forge`. It installs new versions by itself.

## Add or edit a skill

1. Pull the latest `main`, then edit `plugins/<plugin>/skills/<skill>/`. For a new skill, copy `templates/skill/` there and make `name` match the folder name. For a new plugin, see [docs/advanced.md](docs/advanced.md#add-a-plugin).
2. Bump `version` in **both** `plugins/<plugin>/.claude-plugin/plugin.json` and `plugins/<plugin>/.codex-plugin/plugin.json`, using the same number. Without a bump, neither tool picks up the change.
3. From the repo root, validate with `claude plugin validate --strict . && claude plugin validate --strict plugins/<plugin>`.
4. If you added a skill, add a row to the table above.
5. Commit and push.
6. Update both tools as described in [Update](#update).

## Layout

```text
.claude-plugin/marketplace.json     Claude Code catalog
.agents/plugins/marketplace.json    Codex catalog
plugins/<plugin>/
  .claude-plugin/plugin.json        Claude Code manifest  ┐ same name, version
  .codex-plugin/plugin.json         Codex manifest        ┘ and description
  skills/<skill>/SKILL.md           one copy, read by both tools
  assets/                           plugin icon
templates/skill/                    skeleton for a new skill
docs/advanced.md                    scopes, auto-update, new plugins, design notes
LICENSE                             terms of use
```

## License

Free to install and use, personally or at work, and to change your own copy for your own use. Do not share, publish, re-host or sell the skills, changed or unchanged. Others install them from this repository. Anything you produce with the skills is yours. See [LICENSE](LICENSE) for the full terms.
