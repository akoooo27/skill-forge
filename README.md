<p align="center">
  <img src="assets/skill-forge-512.png" width="160" alt="Skill Forge logo: a hexagon of folded ribbons around a glowing star">
</p>

<h1 align="center">Skill Forge</h1>

<p align="center">My personal Agent Skills, written once and installed in both Claude Code and Codex.</p>

## Skills

| Plugin | Skill | Purpose | Claude Code | Codex |
|---|---|---|---|---|
| `testing` | `khorikov-testing` | Plan, write, run and review tests the way Khorikov's *Unit Testing* teaches. | `/testing:khorikov-testing` | `$testing:khorikov-testing` |
| `prompting` | `prompt-forge` | Turn a rough idea dump into a structured, ready-to-paste prompt. | `/prompting:prompt-forge` | `$prompting:prompt-forge` |

You rarely type these. Both tools pick a skill on their own when a request matches its description.

## Quick start

Once per Mac, sign in `gh` and let git use it, so both tools can clone this private repo without a password prompt:

```bash
gh auth login --hostname github.com --git-protocol https --web && gh auth setup-git
```

Then set up every installed tool in one step:

```bash
gh repo clone akoooo27/skill-forge ~/skill-forge && ~/skill-forge/scripts/bootstrap.sh
```

Or do it by hand.

**Claude Code** installs per repo. Add the marketplace once, then run the installs inside each repo and commit `.claude/settings.json`:

```bash
claude plugin marketplace add akoooo27/skill-forge
claude plugin install testing@skill-forge --scope project
claude plugin install prompting@skill-forge --scope project
```

**Codex** installs once for your user:

```bash
codex plugin marketplace add akoooo27/skill-forge
codex plugin add testing@skill-forge
codex plugin add prompting@skill-forge
```

Restart the tool afterwards. For local scope, uninstalling and automatic updates, see [docs/advanced.md](docs/advanced.md).

## Update

```bash
~/skill-forge/scripts/bootstrap.sh --update-all
```

By hand:

- **Claude Code:** run `claude plugin marketplace update skill-forge` once, then `claude plugin update <plugin>@skill-forge --scope project` in each repo.
- **Codex:** run `codex plugin marketplace upgrade skill-forge`. It installs new versions by itself.

## Add or edit a skill

1. Run `git -C ~/skill-forge pull`, then edit `plugins/<plugin>/skills/<skill>/`. For a new skill, copy `templates/skill/` there and make `name` match the folder name. For a new plugin, see [docs/advanced.md](docs/advanced.md#add-a-plugin).
2. Bump `version` in **both** `plugins/<plugin>/.claude-plugin/plugin.json` and `plugins/<plugin>/.codex-plugin/plugin.json`, using the same number. Without a bump, neither tool picks up the change.
3. Validate with `claude plugin validate --strict ~/skill-forge && claude plugin validate --strict ~/skill-forge/plugins/<plugin>`.
4. If you added a skill, add a row to the table above.
5. Commit and push.
6. On every Mac, including this one, run `~/skill-forge/scripts/bootstrap.sh --update-all`.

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
scripts/bootstrap.sh                set up or update a Mac
docs/advanced.md                    scopes, auto-update, new plugins, design notes
```
