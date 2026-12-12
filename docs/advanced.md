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

- `--scope project` enables a plugin in the repo's `.claude/settings.json`, which you commit. Use it in your
  own repos.
- `--scope local` enables it in `.claude/settings.local.json`, which git ignores. Use it in repos you share,
  so other people don't get a reference to a private marketplace they can't reach.

The script does the same: `bootstrap.sh --repo` installs every plugin in the repo you're in,
`--repo testing` installs only the plugins you name, and `--repo --local testing` uses local scope.

To remove a plugin from a repo, run this in the repo, with the scope you installed it with:

```bash
claude plugin uninstall testing@skill-forge --scope project
```

### Try a change before you push

```bash
claude --plugin-dir ~/skill-forge/plugins/<plugin>
```

### Automatic updates

Claude Code doesn't auto-update third-party marketplaces unless you turn it on. In `claude`, open `/plugin`,
go to **Marketplaces**, pick `skill-forge` and enable auto-update. Or set it from the command line:

```bash
f="${CLAUDE_CONFIG_DIR:-$HOME/.claude}/settings.json"; jq -e '.extraKnownMarketplaces["skill-forge"].source' "$f" >/dev/null && jq '.extraKnownMarketplaces["skill-forge"].autoUpdate = true' "$f" > "$f.tmp" && mv "$f.tmp" "$f"
```

**You don't need a token in your environment.** Git authenticates through the credential helper that
`gh auth setup-git` installed, and that helper reads gh's token from the macOS keychain. If gh can't use
the keychain on some machine, you can export the token from your shell profile instead
(`echo 'export GH_TOKEN="$(gh auth token)"' >> ~/.zshrc`). The trade-off: every program started from that
shell can then read a token with full `repo` access, and the token can end up in logs that dump the
environment. Prefer the keychain.

## Codex

- **Installs are per user.** `codex plugin add` enables a plugin in `~/.codex/config.toml`, so it applies
  in every project. The Codex docs describe turning a plugin on or off per project with
  `[plugins."testing@skill-forge"] enabled = false` in a trusted repo's `.codex/config.toml`. That hasn't been
  tested here.
- **Updates:** `codex plugin marketplace upgrade skill-forge` pulls the repo and installs any plugin whose
  `version` changed.
- **Uninstall:** `codex plugin remove testing@skill-forge`.
- **Try a change before you push.** Install from your clone into a throwaway Codex home, so your real
  setup isn't touched:

  ```bash
  export CODEX_HOME="$(mktemp -d)" && codex plugin marketplace add ~/skill-forge && codex plugin add testing@skill-forge
  ```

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
