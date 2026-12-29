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
- **Plugins group skills by installation purpose.** Each plugin currently ships one skill. API design,
  system design and .NET application architecture can be installed separately. Category names read well
  as skill prefixes (`testing:khorikov-testing`). In Claude Code, each repo can install only the plugins
  it needs.
- **Explicit versions.** Both tools key their plugin cache on `version`, so a change reaches other machines
  only after you bump it. Keep the two manifests of a plugin on the same number.
- **The Codex manifest adds an `interface` block** (display name, short description, icon, brand color).
  Icons live in each plugin's own `assets/`, because both tools copy only the plugin folder at install time.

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

## Application architecture and system design

Install `dotnet` when the task is about the internal structure of a .NET application, including a
microservice's use cases, modules, dependencies, business workflows or architectural refactoring. Its
invocations are `/dotnet:application-architecture` in Claude Code and `$dotnet:application-architecture`
in Codex.

Use `architecture` for system-wide topology, capacity planning, deployment structure, production failure
analysis, cross-service data placement and decisions about splitting a system into services. A request can
touch both scopes. For example, decide whether a service should exist with system design, then use the
.NET application architecture skill to organize its internals.

For a narrower question, choose `ddd` for business rules and invariants, `persistence` for EF Core
data access, or `messaging` for Wolverine configuration and delivery behavior.

Install the .NET plugin with `claude plugin install dotnet@skill-forge --scope project` or
`codex plugin add dotnet@skill-forge` after adding the Skill Forge marketplace.

The [.NET evaluation report](dotnet-evaluation.md) covers executable checks, matched comparisons,
installation isolation and how skill descriptions affect automatic discovery.

## .NET performance

Install with `claude plugin install performance@skill-forge --scope project` or
`codex plugin add performance@skill-forge` after adding the marketplace. Try
`/performance:dotnet-performance` or `$performance:dotnet-performance` followed by “Implement a forward-only import that preserves first spelling and order” or “Review this endpoint for avoidable calls and tell me what to measure.”

Use [performance](../plugins/performance/skills/dotnet-performance/SKILL.md) for implementation cost,
resource ownership, profiling and benchmarking. Use application architecture for project boundaries,
persistence for EF mapping and provider behavior, messaging for delivery and recovery, and testing
for test design. Each works independently. The performance guide needs no local books, benchmark
package or diagnostic tools for ordinary development.

**Automatic selection in Codex.** With both plugins installed, `dotnet` 1.0.1 directs agents that open
the architecture guide to consult performance before implementing C# data processing or I/O.
Architecture-only decisions skip that step. In the [earlier installed-plugin check](performance-evaluation.md#selection-and-installation),
Codex CLI 0.180.0 opened the guide for an allocation investigation and skipped three everyday C# tasks
when descriptions were hidden. For one session, `codex --disable omit_skill_descriptions` made the descriptions
visible and all three tasks opened the guide. Use `$performance:dotnet-performance` when you need the guide
on a particular task. Neither approach changes saved settings.

The [source map](../plugins/performance/skills/dotnet-performance/references/source-map.md) distinguishes
book evidence, API contracts and release implementations. The [lab](../plugins/performance/skills/dotnet-performance/examples/README.md)
uses SDK 11 and a pinned preview of BenchmarkDotNet. The [agent evaluation](performance-evaluation.md)
covers discovery, paired tasks, limitations and links to the reproduction steps.

## .NET concurrency

After adding the marketplace, use `claude plugin install concurrency@skill-forge --scope project` or
`codex plugin add concurrency@skill-forge`. Restart and try `/concurrency:dotnet-concurrency` or
`$concurrency:dotnet-concurrency` followed by “Review this C# worker for lost tasks and show which
schedule can strand a writer. Leave files unchanged.”

Use [concurrency](../plugins/concurrency/skills/dotnet-concurrency/SKILL.md) to reason about progress,
capacity and shared state inside one process. For example, identify who owns a timed-out write here.
Decide whether the HTTP request may be replayed with resilience. Both skills work independently.
The [source map](../plugins/concurrency/skills/dotnet-concurrency/references/source-map.md) distinguishes
language guarantees from release-specific hosting and threading behavior.

The [.NET 11 lab](../plugins/concurrency/skills/dotnet-concurrency/examples/README.md) runs in a scratch
copy. The [evaluation guide](../plugins/concurrency/skills/dotnet-concurrency/evals/_grading/README.md)
covers competing skills, names-only discovery and independent tests for submitted repairs. The
[adversarial results](../plugins/concurrency/skills/dotnet-concurrency/evals/_grading/adversarial.md)
show which schedules exposed lost failures and what the revised checks still cannot prove.
The [concurrency workflow](../.github/workflows/concurrency.yml) runs the packaging, lab and grading
checks on relevant changes without calling a model.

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

## Domain modeling

Use [domain-modeling](../plugins/ddd/skills/domain-modeling/SKILL.md) for ownership of business decisions, transitions and invariants. Use [system-design](../plugins/architecture/skills/system-design/SKILL.md) for deployment, capacity and operational trade-offs. Both can inform a boundary change. The [evaluation guide](../plugins/ddd/skills/domain-modeling/evals/_grading/README.md) covers isolated comparisons and executable checks. The skill runs without the evaluation tools or source PDFs.

### Automatic selection in Codex

Install and enable `ddd`, then start a fresh Codex session. The [skill metadata](../plugins/ddd/skills/domain-modeling/agents/openai.yaml) allows implicit invocation without a prompt hook, Python or project instructions. Try asking “A paid invoice still allows a caller to edit quantities through its line objects. How do we make the business rule impossible to bypass?” Check the activity log for a read of `domain-modeling/SKILL.md`.

**On Luna at low effort, use `$ddd:domain-modeling` to load the guide.** In an installed-plugin check with Codex CLI 0.180.0, Luna skipped the guide on all four relevant [core prompts](../plugins/ddd/skills/domain-modeling/evals/_grading/activation.json). Astra (the CLI default in this check) and Sol at medium effort each opened it on all four. All three skipped it on the four controls.

Codex CLI [lists skill names and paths by default](https://learn.chatgpt.com/docs/build-skills#skill-descriptions-in-codex-cli) starting with 0.176.0. To include descriptions for one session without changing saved settings, run `codex --disable omit_skill_descriptions`. Luna still skipped the guide on all four relevant prompts with descriptions visible.

To check registration from a repository checkout without calling a model, follow the [installed catalog check](../plugins/ddd/skills/domain-modeling/evals/_grading/README.md#installed-catalog-check). To load the skill explicitly in Claude Code, use `/ddd:domain-modeling`.
