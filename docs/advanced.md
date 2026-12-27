# Skill Forge: advanced notes

The [README](../README.md) covers everyday use. This page covers everything else.

## Why the repo is laid out this way

- **The same layout as Microsoft's [`dotnet/skills`](https://github.com/dotnet/skills).** Each plugin has two
  manifests side by side: `.claude-plugin/plugin.json` for Claude Code and `.codex-plugin/plugin.json` for Codex.
  Both point at the same `skills/` folder, so every skill exists once and both tools read it. Skills follow the
  open [Agent Skills](https://agentskills.io) format, which both tools support.
- **Skill text names no single tool.** Where a skill needs a capability (asking structured questions,
  fetching a web page, reading agent instruction files), it describes the behaviour and mentions tool names
  only as examples, such as `AskUserQuestion` or `request_user_input`.
- **One plugin per category** (`testing`, `prompting`), as `dotnet/skills` does. Category names read well as
  skill prefixes (`testing:khorikov-testing`). In Claude Code, each repo can install only the categories it
  needs. One plugin per skill would double every name (`prompt-forge:prompt-forge`) and add an install
  command per skill.
- **Explicit versions.** Both tools key their plugin cache on `version`, so a change reaches other machines
  only after you bump it. Keep the two manifests of a plugin on the same number.
- **The Codex manifest adds an `interface` block** (display name, short description, icon, brand color). It is
  the only Codex-specific extra, and it is what shows the logo in Codex. Icons live in each plugin's own
  `assets/`, because both tools copy only the plugin folder when they install it.

## Claude Code

### Install scopes

- `--scope project` enables a plugin in the repo's `.claude/settings.json`, which you commit, so everyone
  who works in the repo gets it.
- `--scope local` enables it in `.claude/settings.local.json`, which git ignores, so only you get it.

To remove a plugin from a repo, run this in the repo, with the scope you installed it with:

```bash
claude plugin uninstall testing@skill-forge --scope project
```

### Try a change before you push

From the repo root:

```bash
claude --plugin-dir plugins/<plugin>
```

### Automatic updates

Claude Code doesn't auto-update third-party marketplaces unless you turn it on. In `claude`, open `/plugin`,
go to **Marketplaces**, pick `skill-forge` and enable auto-update. Or set it from the command line:

```bash
f="${CLAUDE_CONFIG_DIR:-$HOME/.claude}/settings.json"; jq -e '.extraKnownMarketplaces["skill-forge"].source' "$f" >/dev/null && jq '.extraKnownMarketplaces["skill-forge"].autoUpdate = true' "$f" > "$f.tmp" && mv "$f.tmp" "$f"
```

## Codex

- **Installs are per user.** `codex plugin add` enables a plugin in `~/.codex/config.toml`, so it applies
  in every project. The Codex docs describe turning a plugin on or off per project with
  `[plugins."testing@skill-forge"] enabled = false` in a trusted repo's `.codex/config.toml`. That hasn't been
  tested here.
- **Updates:** `codex plugin marketplace upgrade skill-forge` pulls the repo and installs any plugin whose
  `version` changed.
- **Uninstall:** `codex plugin remove testing@skill-forge`.
- **Try a change before you push.** From the repo root, install your clone into a throwaway Codex home, so
  your real setup isn't touched:

  ```bash
  export CODEX_HOME="$(mktemp -d)" && codex plugin marketplace add "$PWD" && codex plugin add testing@skill-forge
  ```

### Limit WolverineFx discovery

If Codex opens the WolverineFx skill for general queue questions, give it the scope before it
selects a skill. In a project that mixes frameworks, you can add the following rule to `AGENTS.md`.

> Use the WolverineFx skill only when the request names Wolverine or the affected application depends on it.
> For other tasks, skip the skill and its references. Look for project evidence in application files and
> exclude installed tools and plugin caches from searches.

For a single session, if `codex features list` shows `omit_skill_descriptions`, run
`codex --disable omit_skill_descriptions` to show skill descriptions during selection.

## Add a plugin

1. Create `plugins/<category>/skills/` and put the skill in it, starting from `templates/skill/`.
2. Copy both manifests and the icon from `plugins/testing/`: `.claude-plugin/plugin.json`,
   `.codex-plugin/plugin.json` and `assets/skill-forge-512.png`. Then change `name`, `description` and the
   `interface` texts. Keep `displayName` and `shortDescription` within 30 characters. Start at version `1.0.0`.
3. Add an entry to `.claude-plugin/marketplace.json` (`name`, `source`, `description`, `category`).
4. Add an entry to `.agents/plugins/marketplace.json`. Copy an existing entry: Codex expects `source`,
   `policy` and `category`.
5. Validate, commit and push. Then install the plugin: `claude plugin install <category>@skill-forge --scope project`
   in each repo that needs it, and `codex plugin add <category>@skill-forge` once per Mac.

## GitHub social preview

GitHub doesn't let you set the social preview through its API. Go to the repo's **Settings → General →
Social preview** and upload [`assets/social-preview.png`](../assets/social-preview.png) (1280×640).
