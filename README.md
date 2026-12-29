<p align="center">
  <img src="assets/skill-forge-512.png" width="180" alt="Skill Forge logo: a hexagon of folded ribbons around a glowing star">
</p>

<h1 align="center">Skill Forge</h1>

<p align="center">
  <strong>Agent Skills for software architecture and .NET development.</strong><br>
  Written once, installed in both Claude Code and Codex.
</p>

<p align="center">
  <a href="#claude-code"><img src="https://img.shields.io/badge/Claude_Code-plugin-FF8544?style=flat-square&logo=claude&logoColor=white" alt="Claude Code plugin"></a>
  <a href="#codex"><img src="https://img.shields.io/badge/Codex-plugin-6C5CE7?style=flat-square" alt="Codex plugin"></a>
  <img src="https://img.shields.io/badge/.NET-11-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt="Tested on .NET 11">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-personal_use-8A7F72?style=flat-square" alt="Personal use license"></a>
</p>

<p align="center">
  <a href="#skills">Skills</a> ·
  <a href="#install">Install</a> ·
  <a href="#update">Update</a> ·
  <a href="#add-or-edit-a-skill">Add a skill</a> ·
  <a href="#layout">Layout</a> ·
  <a href="docs/advanced.md">Advanced notes</a>
</p>

---

## Skills

| | Plugin | What it does | Based on |
|:-:|---|---|---|
| 🧪 | **[testing](plugins/testing/skills/khorikov-testing/SKILL.md)** | Plan, write, run and review tests. | Khorikov, *Unit Testing* |
| 🧩 | **[design](plugins/design/skills/nesteruk-patterns/SKILL.md)** | Choose a design pattern, or decide that none is needed, and refactor C# code toward it. | Nesteruk, *Design Patterns in .NET 6* |
| 🔌 | **[api](plugins/api/skills/geewax-api-design/SKILL.md)** | Design endpoints, DTOs and `.proto` services, or review an API diff with breaking changes first. | Geewax, *API Design Patterns* |
| 🏗️ | **[architecture](plugins/architecture/skills/system-design/SKILL.md)** | Design a system, review production risks or plan a migration against workload, cost and team constraints. | Newman, *Building Microservices* · Xu, *System Design Interview* · Richards & Ford, *Fundamentals of Software Architecture* |
| 🧱 | **[dotnet](plugins/dotnet/skills/application-architecture/SKILL.md)** | Design, scaffold, implement, review and evolve the internal architecture of .NET applications. | Xu, *System Design Interview*, 2nd ed. · Newman, *Building Microservices*, 2nd ed. · Richards & Ford, *Fundamentals of Software Architecture* · [Bogard, Vertical Slice Architecture](https://www.jimmybogard.com/vertical-slice-architecture/) · [Grzybek, Modular Monolith with DDD](https://github.com/kgrzybek/modular-monolith-with-ddd) |
| ⚡ | **[performance](plugins/performance/skills/dotnet-performance/SKILL.md)** | Write efficient C#, diagnose CPU, memory and latency problems, and check performance claims. | Watson, *Writing High-Performance .NET Code* · Akinshin, *Pro .NET Benchmarking* · Kokosa, Nasarre & Gosse, *Pro .NET Memory Management* · [.NET 9–11 evidence](plugins/performance/skills/dotnet-performance/references/source-map.md) |
| 🔀 | **[concurrency](plugins/concurrency/skills/dotnet-concurrency/SKILL.md)** | Find races, coordinate tasks and design bounded .NET workers that stop safely. | Duffy, *Concurrent Programming on Windows* · Cleary, *Concurrency in C# Cookbook* · Dobovizki, *C# Concurrency* · [API and runtime evidence](plugins/concurrency/skills/dotnet-concurrency/references/source-map.md) |
| 🛡️ | **[resilience](plugins/resilience/skills/dotnet-http-resilience/SKILL.md)** | Design, implement, troubleshoot and review outbound .NET HTTP clients, including lost payment replies and safe retries. | Nygard, *Release It!* · Newman, *Building Resilient Distributed Systems* · Geewax, *API Design Patterns* · Microsoft and Polly |
| 📨 | **[messaging](plugins/messaging/skills/wolverinefx/SKILL.md)** | Add Wolverine to .NET, diagnose delivery failures and plan safe recovery. | [Wolverine documentation](https://wolverinefx.net/) · [NuGet packages](https://www.nuget.org/packages/WolverineFx) |
| 🗄️ | **[persistence](plugins/persistence/skills/efcore-data-access/SKILL.md)** | Map models, inspect EF Core queries, verify competing writes and review schema changes. | Gorman, *Practical Entity Framework Core 10* · Smith, *Entity Framework Core in Action* · Winand, *SQL Performance Explained* |
| 🧭 | **[ddd](plugins/ddd/skills/domain-modeling/SKILL.md)** | Discover business rules, choose a model and protect it against invalid or concurrent changes. | Khononov, *Learning Domain-Driven Design* · Nesteruk, *Design Patterns in .NET 6* |
| ✍️ | **[prompting](plugins/prompting/skills/prompt-forge/SKILL.md)** | Turn a rough idea dump into a structured, ready-to-paste prompt. | [promptingguide.ai](https://www.promptingguide.ai) |

Each of the twelve plugins holds one skill. Ten draw on books and include source maps. Persistence separates book guidance from measured provider behavior. The testing, design, API, messaging, performance, concurrency, resilience and .NET application architecture skills target .NET and C# projects and were tested on .NET 11. The WolverineFx [source map](plugins/messaging/skills/wolverinefx/references/sources.md) connects the guidance to documentation, release code and runtime checks. Architecture and DDD work across stacks and include optional .NET guidance.

Choose `dotnet` to organize projects, workflows and dependencies **inside** a .NET application or service. Choose `architecture` for stack-independent decisions about topology, sizing, deployment and cross-service risks. For example, deciding whether to split a service is system design. Keeping a payment provider’s SDK out of its domain assembly is application architecture.

The [.NET source map](plugins/dotnet/skills/application-architecture/references/source-map.md) separates direct evidence from derived guidance. The supplied Xu file is the second edition, and the supplied *Fundamentals* copy lacks several chapter bodies. The [runnable examples](plugins/dotnet/skills/application-architecture/references/examples/Guide.md) use SDK 11. Existing applications can keep their current target.

Choose [performance](plugins/performance/skills/dotnet-performance/SKILL.md) for how code does its work, from a routine parser to a hot production path. The [performance lab](plugins/performance/skills/dotnet-performance/examples/README.md) and [agent evaluation](docs/performance-evaluation.md) are optional. The installed skill works offline and respects the application’s existing target.

Choose [concurrency](plugins/concurrency/skills/dotnet-concurrency/SKILL.md) when overlapping work can change the result or prevent progress. It covers task ownership, cancellation, shared state, bounded pipelines and shutdown inside one .NET process. Use performance for profiling, persistence for database conflicts and messaging for durable recovery.

Choose `resilience` for what an outbound HTTP consumer can safely repeat after a timeout. Use `api` to define the provider contract and `messaging` to handle durable delivery. The [HTTP source map](plugins/resilience/skills/dotnet-http-resilience/references/source-map.md) separates protocol rules, book guidance and measured package behavior.

### Use a skill

Describe the task in your own words. Both tools can select a relevant skill automatically. Call it by name when you need to be sure it loads.

> *"Review this PR's API changes. Will anything break our partners?"*
>
> *"This switch on order status keeps growing. Which pattern fits, if any?"*
>
> *"Implement a CSV import in C# that totals shipments by supplier in first-seen order."*
>
> *"Review this .NET worker’s rising memory use. What would distinguish temporary allocations from retained batches?"*
>
> *"Our .NET channel fills up after a consumer fails. Show why shutdown hangs and fix the worker."*
>
> *"Write tests for the discount calculation."*
>
> *"Our .NET payment client timed out. The provider may already have charged the card. Review our retry handler and show how to test a lost reply."*
>
> *"Our Wolverine handler failed after charging the customer. Where did the message go, and is it safe to replay?"*
>
> *"Our queue grows during the nightly import. Can we catch up before opening time?"*
>
> *"Can two agents confirm the last room? Show where that decision belongs."*
>
> *"Review this .NET monolith and propose the smallest useful module boundaries for the order and inventory workflows."*
>
> *"Scaffold a vertical slice for approving a refund, following this repository's existing conventions and keeping the business invariant inside the application boundary."*
>
> *"Review this .NET worker. Before ranking findings, list each exit after it receives a queue item, who owns the remaining work and whether the delivery contract permits that outcome."*
>
> *"Review the project graph before we split deployments. Use `dotnet msbuild -getItem:ProjectReference` for each project, identify the defining files and cite the XML imports. Leave the code unchanged."*

To call one by name:

| Plugin | Claude Code | Codex |
|---|---|---|
| `testing` | `/testing:khorikov-testing` | `$testing:khorikov-testing` |
| `design` | `/design:nesteruk-patterns` | `$design:nesteruk-patterns` |
| `api` | `/api:geewax-api-design` | `$api:geewax-api-design` |
| `architecture` | `/architecture:system-design` | `$architecture:system-design` |
| `dotnet` | `/dotnet:application-architecture` | `$dotnet:application-architecture` |
| `performance` | `/performance:dotnet-performance` | `$performance:dotnet-performance` |
| `concurrency` | `/concurrency:dotnet-concurrency` | `$concurrency:dotnet-concurrency` |
| `resilience` | `/resilience:dotnet-http-resilience` | `$resilience:dotnet-http-resilience` |
| `messaging` | `/messaging:wolverinefx` | `$messaging:wolverinefx` |
| `persistence` | `/persistence:efcore-data-access` | `$persistence:efcore-data-access` |
| `ddd` | `/ddd:domain-modeling` | `$ddd:domain-modeling` |
| `prompting` | `/prompting:prompt-forge` | `$prompting:prompt-forge` |

For a Wolverine review that forbids commands, start your Codex request with `$messaging:wolverinefx` and include the relevant code and configuration. This lets Codex include the entry guidance without opening files through the shell. For projects that mix frameworks, see [how to limit WolverineFx discovery](docs/advanced.md#limit-wolverinefx-discovery).

## Install

Pick the plugins you want.

### Claude Code

Claude Code installs per repo. Add the marketplace once:

```bash
claude plugin marketplace add akoooo27/skill-forge
```

Then run the installs inside each repo and commit `.claude/settings.json`:

```bash
claude plugin install testing@skill-forge --scope project
claude plugin install design@skill-forge --scope project
claude plugin install api@skill-forge --scope project
claude plugin install architecture@skill-forge --scope project
claude plugin install dotnet@skill-forge --scope project
claude plugin install performance@skill-forge --scope project
claude plugin install concurrency@skill-forge --scope project
claude plugin install resilience@skill-forge --scope project
claude plugin install messaging@skill-forge --scope project
claude plugin install persistence@skill-forge --scope project
claude plugin install ddd@skill-forge --scope project
claude plugin install prompting@skill-forge --scope project
```

### Codex

Codex installs once for your user:

```bash
codex plugin marketplace add akoooo27/skill-forge
codex plugin add testing@skill-forge
codex plugin add design@skill-forge
codex plugin add api@skill-forge
codex plugin add architecture@skill-forge
codex plugin add dotnet@skill-forge
codex plugin add performance@skill-forge
codex plugin add concurrency@skill-forge
codex plugin add resilience@skill-forge
codex plugin add messaging@skill-forge
codex plugin add persistence@skill-forge
codex plugin add ddd@skill-forge
codex plugin add prompting@skill-forge
```

> [!NOTE]
> Restart the tool after installing. The `testing` skill also needs `python3` on your PATH: it runs a small script to check that new tests catch bugs.

The concurrency skill works offline on the project's existing target. The optional [correctness lab](plugins/concurrency/skills/dotnet-concurrency/examples/README.md) uses SDK 11 with no external packages. The [evaluation guide](plugins/concurrency/skills/dotnet-concurrency/evals/_grading/README.md) separates local checks, agent comparisons and automatic selection.

The resilience skill works without the books or a running service. Its [HTTP failure lab](plugins/resilience/skills/dotnet-http-resilience/references/examples/Guide.md) uses the .NET 11 SDK and NuGet. Optional [integration drills](plugins/resilience/skills/dotnet-http-resilience/references/examples/Drills.md) exercise payment recovery across application upgrades, cross-process retry limits, Azure SDK retries, live configuration changes, interrupted transfers, HTTP/2 saturation, Aspire service defaults, OpenTelemetry and Dev Proxy. The compatibility probe also runs on .NET 8 and 10. The [evaluation tools](plugins/resilience/skills/dotnet-http-resilience/evals/_grading/README.md) use Python 3.9+.

The persistence skill works without the books or a database. Its optional [relational examples](plugins/persistence/skills/efcore-data-access/examples/README.md) use the .NET 11 SDK, NuGet, Bash and SQLite. The PostgreSQL run also needs Docker and OpenSSL. The [range checker](plugins/persistence/skills/efcore-data-access/references/check_ranges.py), [migration checker](plugins/persistence/skills/efcore-data-access/references/check_stage.py) and [evaluation tools](plugins/persistence/skills/efcore-data-access/evals/_grading/README.md) use Python 3.9+. Blind comparisons also need Git and an authenticated Codex CLI.

For reliable explicit selection use `$resilience:dotnet-http-resilience` in Codex. [Automatic selection checks](plugins/resilience/skills/dotnet-http-resilience/evals/_grading/README.md#automatic-selection) varied by model and project instructions. The [HTTP resilience workflow](.github/workflows/resilience.yml) runs the local regression suite on relevant pushes and pull requests without live model calls.

Codex can [select domain modeling automatically](docs/advanced.md#automatic-selection-in-codex) from the skill catalog. Use `$ddd:domain-modeling` to request it explicitly.

For local scope, uninstalling and automatic updates, see [docs/advanced.md](docs/advanced.md).

## Update

| Tool | Command |
|---|---|
| **Claude Code** | `claude plugin marketplace update skill-forge` once, then `claude plugin update <plugin>@skill-forge --scope project` in each repo |
| **Codex** | `codex plugin marketplace upgrade skill-forge`, which installs new versions by itself |

To skip the Claude Code steps, turn on [automatic updates](docs/advanced.md#automatic-updates).

## Add or edit a skill

1. **Edit.** Pull the latest `main`, then edit `plugins/<plugin>/skills/<skill>/`. For a new skill, copy `templates/skill/` there and make `name` match the folder name. For a new plugin, see [docs/advanced.md](docs/advanced.md#add-a-plugin).
2. **Bump the version** in both `plugins/<plugin>/.claude-plugin/plugin.json` and `plugins/<plugin>/.codex-plugin/plugin.json`, using the same number.
3. **Validate** from the repo root:

   ```bash
   claude plugin validate --strict . && claude plugin validate --strict plugins/<plugin>
   ```

4. **List it.** If you added a skill, add it to both tables under [Skills](#skills). If you added a plugin, add its [install](#install) lines too.
5. **Commit and push**, then update both tools as described in [Update](#update).

> [!IMPORTANT]
> Without a version bump, neither tool picks up the change.

## Layout

```text
.claude-plugin/marketplace.json     Claude Code catalog
.agents/plugins/marketplace.json    Codex catalog
plugins/<plugin>/
  .claude-plugin/plugin.json        Claude Code manifest  ┐ same name, version
  .codex-plugin/plugin.json         Codex manifest        ┘ and description
  skills/<skill>/SKILL.md           one copy, read by both tools
  skills/<skill>/evals/             evaluation cases and checks, where available
  assets/                           plugin icon
templates/skill/                    skeleton for a new skill
docs/advanced.md                    scopes, auto-update, new plugins, design notes
LICENSE                             terms of use
```

The [WolverineFx evaluation guide](plugins/messaging/skills/wolverinefx/evals/_grading/README.md) explains how to run the checks and keep grading criteria out of test projects.

## License

Free to install and use, personally or at work, and to change your own copy for your own use. Do not share, publish, re-host or sell the skills, changed or unchanged. Others install them from this repository. Anything you produce with the skills is yours. See [LICENSE](LICENSE) for the full terms.
