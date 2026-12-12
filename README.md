# claude-skills

My personal Agent Skills for Claude Code, packaged as a private Claude Code plugin marketplace.
Install it on any Mac with a few commands, and the CLI and the Code tab of the Claude desktop
app both pick the skills up, since they read the same `~/.claude` settings.

## What's in the repo

| Plugin | Skill | Invoke as | Purpose |
|---|---|---|---|
| `testing` | `khorikov-testing` | `/testing:khorikov-testing` | Plan, write, run and review automated tests the way Khorikov's *Unit Testing* teaches. |
| `prompting` | `prompt-forge` | `/prompting:prompt-forge` | Turn a rough, rambling draft prompt into a structured, ready-to-paste prompt. |

You rarely need to type these commands: Claude picks a skill by its description when a request fits.

```text
.claude-plugin/marketplace.json   the catalog: one entry per plugin (this is also each plugin's manifest)
plugins/<plugin>/skills/<skill>/  SKILL.md plus the skill's references/ and scripts/
templates/skill/SKILL.md          the skeleton to copy for a new skill
scripts/bootstrap.sh              set up or update a Mac in one step
```

### Layout: one plugin per category

Each category is its own plugin (`testing`, `prompting`), the way `dotnet-agent-skills` groups its skills.
I chose this over one plugin for everything because category names read well as skill prefixes
(`/testing:khorikov-testing`) and I can install only the categories a machine needs. I chose it over one
plugin per skill because that doubles every name (`/prompt-forge:prompt-forge`, which also clashes with the
`prompt-forge` plugin claude.ai syncs) and adds an install command for every skill. Adding a skill to an
existing category means adding one folder; a new category adds one entry to `marketplace.json`.

The plugins have no `plugin.json`: the entry in `marketplace.json` is the manifest, and there is no
`version` field anywhere. Claude Code then uses the git commit as the version, so every push is a new
version that `claude plugin update` picks up. Nothing needs bumping.

## Set up a new Mac

Prerequisites, once per Mac: [Homebrew](https://brew.sh) and Claude Code (`claude --version` works).

```bash
brew install gh jq
```

```bash
gh auth login --hostname github.com --git-protocol https --web
```

```bash
gh auth setup-git
```

`gh auth setup-git` lets git (and so Claude Code) clone this private repo over HTTPS without a password
prompt. Claude Code never asks for a password: if git can't authenticate silently, the add fails.

Then add the marketplace and install the plugins:

```bash
claude plugin marketplace add akoooo27/claude-skills
```

```bash
claude plugin install testing@claude-skills
```

```bash
claude plugin install prompting@claude-skills
```

Restart Claude Code and the Claude desktop app. To install only some skills on a machine, skip the
plugins you don't want.

**Or in one step.** Clone the repo (you'll want a clone anyway to edit skills) and run the bootstrap
script. It checks that `gh` is signed in and the repo is reachable, then adds the marketplace and installs
every plugin. It is safe to run again: on a set-up Mac it refreshes the marketplace and updates the plugins.

```bash
gh repo clone akoooo27/claude-skills ~/claude-skills
```

```bash
~/claude-skills/scripts/bootstrap.sh
```

Pass plugin names to install only those, for example `~/claude-skills/scripts/bootstrap.sh testing`.

## Update skills on a machine

```bash
claude plugin marketplace update claude-skills
```

```bash
claude plugin update testing@claude-skills
```

```bash
claude plugin update prompting@claude-skills
```

Then restart Claude Code and the desktop app. Running `~/claude-skills/scripts/bootstrap.sh` does the same
three steps (pull your clone first with `git -C ~/claude-skills pull` if you also edit skills there).

### Automatic updates (optional)

Claude Code doesn't auto-update third-party marketplaces unless you turn it on. To turn it on, run
`claude`, open `/plugin`, go to **Marketplaces**, pick `claude-skills` and enable auto-update. Or run this
command, which sets `autoUpdate` on the entry that `claude plugin marketplace add` wrote to your user settings:

```bash
f="${CLAUDE_CONFIG_DIR:-$HOME/.claude}/settings.json"; jq -e '.extraKnownMarketplaces["claude-skills"].source' "$f" >/dev/null && jq '.extraKnownMarketplaces["claude-skills"].autoUpdate = true' "$f" > "$f.tmp" && mv "$f.tmp" "$f"
```

Claude Code then refreshes the marketplace and updates its plugins in the background after it starts.

**No token in your environment is needed.** The background update clones with git, and git authenticates
through the credential helper that `gh auth setup-git` installed, which reads gh's token from the macOS
keychain. The docs say a `GITHUB_TOKEN` or `GH_TOKEN` variable doesn't authenticate the check by itself;
it only takes effect through a credential helper like gh's.

If gh can't use the keychain on some machine, you can export the token from your shell profile instead:

```bash
echo 'export GH_TOKEN="$(gh auth token)"' >> ~/.zshrc
```

Trade-off: every program started from that shell, including build scripts and package installers, can then
read a token with full `repo` access to all your repositories, and it can end up in logs or crash reports
that dump the environment. In the keychain, only gh can read it. It also only reaches apps started from that
shell, not the desktop app when you open it from the Dock. Prefer the default setup.

## Add a new skill

1. Get the latest version: `git -C ~/claude-skills pull`.
2. Pick the plugin (category) it belongs to. For a **new category**, create `plugins/<category>/skills/` and
   add an entry to `.claude-plugin/marketplace.json` with `name`, `source` (`./plugins/<category>`),
   `description`, `author` and `category`, copying the existing entries. Don't add a `version`.
3. Copy the template: `cp -R templates/skill plugins/<plugin>/skills/<skill-name>`.
4. Edit its `SKILL.md`. Make `name` match the folder name, and write a `description` that says when
   Claude should use the skill. Put long material in `references/` next to it.
5. Add a row to the table under [What's in the repo](#whats-in-the-repo).
6. Validate. Both commands must print `Validation passed` with no warnings:

   ```bash
   claude plugin validate --strict ~/claude-skills
   ```

   ```bash
   claude plugin validate --strict ~/claude-skills/plugins/<plugin>
   ```

7. Commit and push: `git -C ~/claude-skills add -A && git -C ~/claude-skills commit -m "Add <skill-name>" && git -C ~/claude-skills push`.
8. On every Mac, including this one, run the steps in [Update skills on a machine](#update-skills-on-a-machine).
   For a new category, also run `claude plugin install <category>@claude-skills`.

There is no version to bump: without a `version` field, each commit is a new version. If you ever add
`version` to a plugin, you must raise it on every change, or `claude plugin update` will report
"already at the latest version" and ignore your push.

## Edit an existing skill

1. **Edit** the files in `~/claude-skills/plugins/<plugin>/skills/<skill>/`. To try a change before you
   push it, start a session with the plugin loaded from your clone:
   `claude --plugin-dir ~/claude-skills/plugins/<plugin>`.
2. **Validate**: `claude plugin validate --strict ~/claude-skills` and
   `claude plugin validate --strict ~/claude-skills/plugins/<plugin>`.
3. **Commit and push**: `git -C ~/claude-skills commit -am "Describe the change" && git -C ~/claude-skills push`.
4. **Update** every Mac, including the one you edited on (the installed copy lives in Claude Code's plugin
   cache, not in your clone): run the steps in [Update skills on a machine](#update-skills-on-a-machine),
   then restart Claude Code and the desktop app.
