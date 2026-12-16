---
name: nesteruk-patterns
description: Use when choosing, applying or reviewing a design pattern or SOLID principle in C#/.NET code, or deciding that no pattern is needed - "which pattern should I use?", "is this over-engineered?", "how should I structure this feature?", refactoring switch/if chains, status transitions, retry/logging/caching wrappers, wrapping a vendor SDK, replacing a static singleton, deep copies, telescoping constructors, objects that reference each other, undo, notifications, interfaces whose implementers throw NotSupportedException. Use it even when no pattern is named. Grounded in Nesteruk's Design Patterns in .NET 6, every decision cited to chapter and page. Not for architecture-level choices (microservices, CQRS, DDD, Clean Architecture), writing tests, performance tuning, API how-to questions, or non-.NET code unless the user asks for this book's view.
---

# Nesteruk-style design patterns

Choose a design pattern for C#/.NET code, or decide that none is needed, then apply it in the project's own dialect, the way Dmitri Nesteruk's *Design Patterns in .NET 6* (3rd ed., Apress 2022) teaches.

**What is Nesteruk's and what is not.** The criteria, trade-offs, variants and verdicts are the book's and are cited in `references/` (chapter, section, printed page; full list in `references/source-map.md`). The procedure around them is this skill's own: the gate, the symptom index, the discriminating questions for patterns the book never compares, the modes, the report format, the scoping rules. All of that is listed in `references/beyond-the-book.md`. When something is in neither file, say "the book does not address this".

**The idea everything else follows from.** A pattern is a cost you pay for a force you already have. The book warns that comprehensive solutions "often result in overengineering" (Introduction, p. xix) and asks you to consider "how much engineering embedded into patterns you actually need" (Preface to the Third Edition, p. xxii). C# has absorbed several patterns: events are Observer, `yield return` is Iterator, `Lazy<T>` is a virtual proxy, a container lifetime is a Singleton. So the usual right answer is the **lightest .NET form** of the pattern, and quite often no pattern at all.

## Non-negotiables

These hold in every mode.

1. **Cite every design claim, or say the book is silent.** Format: chapter, section heading, printed page, e.g. "(ch23 State-Driven State Transitions, p. 386)". When the claim rests on this skill's procedure, label it as the skill's reading. *Why: the user needs to know which part is Nesteruk and which part is the agent.*
2. **"No pattern" is a first-class outcome.** A pattern needs a **present, concrete force**: a second variant that exists now, duplication you can point at, a class already changing for two reasons, a dependency already hurting tests. "We might add more later" is not a force. When you say no, implement the requirement plainly and name what would change the answer. *Why: the book's cost warnings (Intro, pp. xix, xxii); speculative structure is paid for now and maybe never used.*
3. **Pick the lightest form the book endorses.** A lambda before a strategy interface (ch24, p. 408). An enum and a switch expression before state classes, which the book calls "terrible" (ch23, p. 386). A type switch before a classic visitor (ch26, p. 422). A container lifetime before a hand-written singleton (ch6, p. 127). *Why: every heavier form costs types and indirection.*
4. **Match the project, not the book.** Read `TargetFramework`, `LangVersion`, `Nullable`, analyzers and neighbouring code first. Never raise a pinned `LangVersion`. Use the project's container (the book's Autofac examples map to whatever the project uses). Add **no package** the user did not ask for and the project does not already reference (Stateless, MediatR, Rx, Autofac, Scrutor…): name it as an option instead. Don't copy the book's public fields or missing validation (Intro, p. xx). *Why: the book targets .NET 6/C# 10 and simplifies for print.*
5. **Refactor inside the boundary.** Change only the files the task is about. Preserve observable behaviour and the public API unless the user asked to change them. Never edit files marked as vendor, generated or "do not edit". Build and run the existing tests before you finish. *Why: a pattern refactor that breaks callers or behaviour is a regression with extra types.*
6. **Review means read-only.** In Review mode, edit nothing unless asked; give findings with a concrete fix. *Why: the user asked for judgment, not a rewrite.*

**Thoughts that mean stop:**

| Thought | What to do instead |
|---|---|
| "They asked which pattern, so I must name one." | Run the gate. "No pattern, here is why, here is when that changes" fully answers the question. |
| "Marketing says more types are coming, so I'll make it extensible now." | A future variant is not a present force. Implement plainly; name the trigger for refactoring. |
| "Classic GoF State/Visitor/Factory Method is the textbook answer." | Check the card's forms table: the book often prefers a lighter .NET form, and the GoF Factory Method isn't in the book at all. |
| "Stateless/MediatR would make this neat." | Not without the user's agreement. Use the in-box form; mention the library. |
| "While I'm here I'll clean up the neighbouring classes." | Out of scope. List it under *Revisit when*. |
| "The book probably agrees with this." | Find the page or label it the skill's reading. |

## Modes

- **Decide**: a new feature or a "which pattern?" question. Choose a pattern or no pattern; implement it if asked.
- **Refactor**: move a bounded piece of existing code toward a pattern, or away from one. Same procedure, plus non-negotiable 5.
- **Review**: judge an existing design or PR ("is this over-engineered?", "is this the right pattern?"). Same procedure on the existing code, findings only (non-negotiable 6). Flag both missing patterns and unjustified ones, and say which existing patterns are justified.
- A plain question ("what's the difference between Proxy and Decorator?") needs no mode: answer from `references/neighbours.md` and the cards, with citations.

## Workflow

| # | Step | Artifact | Load only if needed |
|---|---|---|---|
| 1 | Read the request and the code, including every project file that compiles the code you will touch. List the forces: what varies, what duplicates, what hurts. Mark each **present** or **speculative**. | Forces list | — |
| 2 | Gate. **G1** Is there a present force (non-negotiable 2)? **G2** Would the simplest code (a method, an `if`, a `switch` expression, a lambda, a record) be harder to change than the pattern? **G3** Does C# or the BCL already provide it? If G1 or G2 says no: no pattern, go to step 6. If G3 says yes: use the built-in. | Pass, or "no pattern" with reasons | `references/decision-guide.md` §1 for the patterns that need a stronger force |
| 3 | Find candidates from symptoms; name any SOLID violation. | 1–3 candidates | `references/decision-guide.md` §2–3; `references/principles.md` for the violated principle |
| 4 | Separate close neighbours, only if two candidates still fit. | One choice and why the others lost | The matching section of `references/neighbours.md` |
| 5 | Read the chosen card; pick the lightest form that answers the present force; run the cost check. | Form + cost lines | `references/patterns/NN-*.md` |
| 6 | Read the project's conventions; implement (Decide/Refactor). | Code | `references/stacks/dotnet.md` §1–3; an example only if you are unsure of the shape |
| 7 | Verify: build and test **every** project that compiles a file you changed, and check you stayed inside the files you meant to touch. | Commands and results | `references/stacks/dotnet.md` §7 |
| 8 | Report. | The report below | — |

**Read as little as the decision needs.** Each reference costs the user time and tokens. Typical reads:
- No pattern: nothing beyond this file; the cost citations are above.
- One obvious candidate (the symptom points at a single card and no neighbour fits): the card and `stacks/dotnet.md` §1–3.
- Two close candidates: add the one matching section of `neighbours.md`.
- Review: the cards for the patterns present in the code.

Files with a contents list can be read by section.

## Report format

Pick the form by the size of the decision. Write for the user, not for a grader: no restating the request, no section with nothing to say.

Close the loop on why they asked. If the user named a pain ("every new widget means editing all the others") or asked a direct question, answer it in plain words using their own example: what adding the next variant now involves, which call sites still work, why not the pattern someone suggested. Citations justify the pattern, but the user judges the change by whether their problem went away, and a file note they have to open doesn't tell them.

**Short form**: for no-pattern decisions, plain questions, and changes to one or two files with a single obvious pattern. Aim for well under 250 words.

```markdown
**Decision:** <Pattern — form> | No pattern. <One or two sentences on why, cited.>
**Considered:** <the neighbour or heavier form you rejected, one line each, cited or "skill's reading">
**Changes:** <files touched; build and test results; how the user's stated problem looks now, if they named one>
**Revisit when:** <the concrete event that would change this>
**Beyond the book:** <one line, or "nothing">
```

**Full form**: for multi-file refactors, reviews, and decisions between close candidates. Use these headings, in this order, and leave out sections that don't apply to the mode. Keep each finding to a few lines.

```markdown
## Decision
<Pattern and form, e.g. "State — enum + switch expression"> | No pattern
Mode: Decide | Refactor | Review

## Forces
- Present: <force> → <book criterion> (chN Section, p. X)
- Speculative (not acted on): <force>

## Alternatives considered
- <Neighbour>: rejected because <reason> (citation, or "skill's reading")

## Cost
<New types, indirection, packages (none added), lost type information, threading notes>

## Changes            (Decide / Refactor)
<Files changed; commands run (build, test) and their results. If the user named a problem, what it looks like now, e.g. the steps to add the next variant>

## Findings           (Review)
<Per finding, a few lines: what, where, principle/pattern, citation, concrete fix. Then what is justified and why.>

## Beyond the book
<Every point that rests on the skill's procedure, or "the book does not address this">

## Revisit when
<The concrete event that would change this decision>
```

## Book vocabulary that trips agents

- **Factory Method** in the book means static named creation methods (`Point.NewPolarPoint`) used when constructors can't express intent (ch4, pp. 75–76). The GoF subclass-override form isn't in the book; `references/patterns/04-factories.md` has it as beyond-the-book material.
- **Abstract Factory** is rare and "only shows up in complicated systems" (ch4, p. 79); let the container pick the concrete factory (p. 82).
- **Prototype** means explicit deep copy. `ICloneable` is bad, and records with `with` copy only shallowly (ch5, pp. 94–97).
- **Singleton**: one instance created in one place (ideally the container) and passed in as a constructor argument; consumers never call `X.Instance` (ch6, pp. 127, 130). With no container, create it once in the composition root.
- **Proxy vs Decorator** turns on the API: Proxy keeps it, Decorator may extend it and is meant to be stacked (ch13, pp. 227, 248; ch10, p. 202).

## Pattern index

| Pattern | Card | Book's stance in one line |
|---|---|---|
| Builder | `patterns/03-builder.md` | Only for nontrivial construction (p. 71) |
| Factories | `patterns/04-factories.md` | Named factory methods first; Abstract Factory is rare |
| Prototype | `patterns/05-prototype.md` | Explicit deep copy; no `ICloneable` |
| Singleton | `patterns/06-singleton.md` | One instance from the composition root or container, injected |
| Adapter | `patterns/07-adapter.md` | The interface you have → the interface you need (p. 157) |
| Bridge | `patterns/08-bridge.md` | Often "active avoidance" with an enum (p. 166) |
| Composite | `patterns/09-composite.md` | One interface for items and groups |
| Decorator | `patterns/10-decorator.md` | Stackable additions without modification (p. 202) |
| Façade | `patterns/11-facade.md` | Simple entry point, low-level API still reachable |
| Flyweight | `patterns/12-flyweight.md` | Space saving; measure; `Span<T>` |
| Proxy | `patterns/13-proxy.md` | Same API, internal enhancement; `Lazy<T>` |
| Value Object | `patterns/14-value-object.md` | Promote a primitive; `readonly record struct` |
| Chain of Responsibility | `patterns/15-chain-of-responsibility.md` | A list of handlers; broker chain for temporary modifiers |
| Command | `patterns/16-command.md` | Operations as objects for undo, audit, macros |
| Interpreter | `patterns/17-interpreter.md` | Uncommon; use existing parsers |
| Iterator | `patterns/18-iterator.md` | `yield return`; hand-written iterators are a mess |
| Mediator | `patterns/19-mediator.md` | A hub or a shared event between peers |
| Memento | `patterns/20-memento.md` | Immutable state tokens; combine with Command |
| Null Object | `patterns/21-null-object.md` | No-op implementation when you can't change the consumer |
| Observer | `patterns/22-observer.md` | C# events; `INotifyPropertyChanged` |
| State | `patterns/23-state.md` | Enum + switch expression or transition table, not state classes |
| Strategy | `patterns/24-strategy.md` | Composition; a lambda when there's one operation |
| Template Method | `patterns/25-template-method.md` | Inheritance; static only |
| Visitor | `patterns/26-visitor.md` | A type switch is a valid stopping point |

## Reference map

| File | Read it when |
|---|---|
| `references/decision-guide.md` | Steps 2–3: patterns that need a stronger force, symptom index, SOLID lens, lightest forms, cost check |
| `references/principles.md` | Naming a SOLID violation; the book's cost statements; what the book doesn't cover |
| `references/neighbours.md` | Two or more candidates still fit after step 3 (read the matching section only) |
| `references/patterns/NN-*.md` | You have a candidate: forms, pitfalls, minimal C# |
| `references/stacks/dotnet.md` | Before writing code: project matching, C# versions, Autofac → MS.DI, packages, obsolete APIs |
| `references/examples/` | Five worked decisions, including a no-pattern one |
| `references/source-map.md` | Checking a citation |
| `references/beyond-the-book.md` | Checking whether a rule is the book's or the skill's |
