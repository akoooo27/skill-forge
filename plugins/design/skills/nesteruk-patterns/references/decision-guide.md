# Decision guide

The procedure behind steps 1–4 of SKILL.md. The procedure itself (gate → symptom → neighbours → lightest form → cost check) is **the skill's own**. The criteria inside each step come from the book and are cited.

## Contents

1. [The gate: is any pattern warranted?](#1-the-gate-is-any-pattern-warranted)
2. [Symptom index](#2-symptom-index)
3. [SOLID lens](#3-solid-lens)
4. [Lightest form per pattern](#4-lightest-form-per-pattern)
5. [Cost check before you commit](#5-cost-check-before-you-commit)

## 1. The gate: is any pattern warranted?

Run this first, for every request, including "which pattern should I use?". "No pattern" is a complete, valid answer.

Answer each question from the code and the request, not from imagined futures:

| # | Question | If the answer is no |
|---|---|---|
| G1 | Is there a **present, concrete force**: a second variant that exists now, a duplication you can point at, a class that already changes for two reasons, a dependency that already hurts tests? | No pattern. A possible future variant ("marketing may add more later") is not a force. The book warns that comprehensive solutions "often result in overengineering" (Intro, p. xix) and asks you to consider "how much engineering embedded into patterns you actually need" (Intro, p. xxii). The "present force" threshold is the skill's rule built on those statements. |
| G2 | Would the simplest code (a method, a parameter, an `if`, a `switch` expression, a lambda, a record) be **harder** to read or change than the pattern? | No pattern. |
| G3 | Does the language or the BCL already provide it? Events (Observer, Intro p. xix; ch22 p. 353), `IEnumerable`/`yield` (Iterator, ch18 p. 319), `Lazy<T>` (virtual proxy, ch13 p. 237), `Span<T>` (Flyweight, ch12 p. 226), records and `with` (shallow copies only, ch5), a DI container lifetime (Singleton, ch6 p. 127). | Use the built-in. That is "the pattern", in its .NET form. |

If G1 fails, stop: implement the requirement directly, and say why no pattern is used, citing the book's cost statements (see `principles.md` §1). Mention what would change the answer (e.g. "when a third discount type with its own rules appears, extract a strategy").

The book also names patterns that need a stronger force than usual:
- Builder only for nontrivial construction (ch3, p. 71).
- Abstract Factory is rare and "only shows up in complicated systems" (ch4, p. 79).
- Bridge: "active avoidance", often with an enum (ch8, p. 166).
- Classic State classes: "terrible"; use an enum-driven machine (ch23, pp. 386, 387–394).
- Classic Visitor only for stable hierarchies; a type switch is a viable stopping point (ch26, pp. 422, 441).
- Interpreter is "somewhat uncommon"; use existing parsers (ch17, pp. 302–303).
- Flyweight only after measuring (ch12, pp. 221–222).

## 2. Symptom index

Find the row that matches what you see in the code or the request. Then open the card(s) and, if more than one fits, `neighbours.md`.

| Symptom in code or request | Candidates | Card(s) |
|---|---|---|
| Constructor with many optional parameters; callers set different subsets; building a tree or document piecewise | Builder; Parameter Object | `patterns/03-builder.md`, `principles.md` §5 |
| Constructor overloads that differ only by meaning (`double, double` as cartesian or polar); async initialization | Factory methods | `patterns/04-factories.md` |
| A family of matching objects chosen by configuration (theme, provider) | Abstract Factory (container-selected) | `patterns/04-factories.md` |
| Copies of a configured preset; "duplicate this"; aliasing bugs after copying | Prototype (explicit deep copy) | `patterns/05-prototype.md` |
| Global static access to one instance; tests can't replace it; "make it a singleton" | Singleton → DI lifetime, or one instance from the composition root, injected | `patterns/06-singleton.md` |
| Third-party class whose interface does not match the one your code depends on | Adapter | `patterns/07-adapter.md` |
| Classes multiplying as two dimensions combine (`RedCircle`, `BlueSquare`) | Bridge, or an enum | `patterns/08-bridge.md` |
| Single items and groups must be treated the same (totals, rendering, connecting) | Composite | `patterns/09-composite.md` |
| Add logging/retry/caching/auditing around an interface; several stackable enhancements; sealed class to extend | Decorator | `patterns/10-decorator.md` |
| Callers perform the same multi-step sequence over several services | Façade | `patterns/11-facade.md` |
| Huge numbers of similar objects; measured memory pressure | Flyweight | `patterns/12-flyweight.md` |
| Same interface, but access control, lazy creation, remote calls or call recording needed | Proxy | `patterns/13-proxy.md` |
| Primitives with domain meaning (`decimal` percent, money without currency, units) | Value Object | `patterns/14-value-object.md` |
| Ordered handlers or modifiers, any of which may stop processing | Chain of Responsibility (a list) | `patterns/15-chain-of-responsibility.md` |
| Undo, audit log, replay, macros, one action from several UI triggers | Command | `patterns/16-command.md` |
| Text or a mini-language to evaluate | Interpreter (or an existing parser) | `patterns/17-interpreter.md` |
| Custom traversal of a structure | Iterator (`yield return`) | `patterns/18-iterator.md` |
| Peers holding references to each other to coordinate (widgets, chat participants) | Mediator | `patterns/19-mediator.md` |
| "Go back to how it was"; snapshots | Memento | `patterns/20-memento.md` |
| Null checks scattered around an optional dependency; "pass a no-op" | Null Object | `patterns/21-null-object.md` |
| One thing happens, many others must react; UI binding | Observer (events, `INotifyPropertyChanged`) | `patterns/22-observer.md` |
| `switch` on a status enum in many methods; rules about which transitions are allowed | State (enum + transition table / switch expression) | `patterns/23-state.md` |
| `switch` on a format/kind/policy parameter; algorithm chosen by caller or config | Strategy (often a lambda), or just a parameter | `patterns/24-strategy.md` |
| Two classes duplicate an algorithm and differ in a few steps | Template Method | `patterns/25-template-method.md` |
| New operations over a class hierarchy keep being added (print, evaluate, export) | Visitor, or a type switch | `patterns/26-visitor.md` |
| Filter or query methods multiplying per criterion and per combination | Specification (OCP) | `principles.md` §3, `patterns/09-composite.md` |
| Implementations throwing `NotSupportedException`/`NotImplementedException` for members they can't support | ISP split (and LSP) — usually no pattern | `principles.md` §4–5 |

## 3. SOLID lens

Use it in two directions: to **justify** a pattern (which principle it serves, and is that strain present now?) and, in Refactor or Review mode, to **name** the problem before naming a pattern. Often the principle alone is the fix and no pattern is needed.

| Violation you can see | Book's remedy | Patterns it commonly leads to |
|---|---|---|
| Class changes for two unrelated reasons; God Object (SRP, ch1 pp. 3–6) | Move one concern out | Façade over the pieces; Visitor (ch26, p. 419); Decorator for cross-cutting additions |
| Adding a case means editing a class that works (OCP, ch1 pp. 6–12) | Extension through new types | Strategy, Specification, Decorator, Visitor |
| Subtype breaks a caller's expectations; overrides throw (LSP, ch1 pp. 13–15) | Remove the subclass, a property, factory methods, or one setter (p. 15) | Usually none; factory methods |
| Implementers forced to stub members (ISP, ch1 pp. 15–21) | Split interfaces; Parameter Object | Usually none; Decorator to combine parts (p. 18) |
| High-level code depends on concrete low-level types or statics (DIP, ch1 pp. 21–24) | Depend on an abstraction; DI helps (p. 24) | Adapter for third parties; Singleton → DI lifetime (ch6, p. 130); Bridge (ch8, p. 163) |

## 4. Lightest form per pattern

Prefer the lightest form the book endorses that solves the present force; move up only for a concrete reason.

| Pattern | Lightest book-endorsed form | Heavier forms, when |
|---|---|---|
| Builder | Fluent builder (ch3, p. 41) | Faceted, stepwise, functional builders: special needs only (pp. 45–65) |
| Factory | Static named factory methods on the type (ch4, pp. 75–77) | Separate or inner factory class (pp. 77–79); abstract factory selected by the container (pp. 79–82) |
| Prototype | Explicit `DeepCopy()` through an interface such as `IDeepCopyable<T>` (ch5, pp. 97–102) | Serialization round trip for large graphs (pp. 107–108, 111) |
| Singleton | Container singleton lifetime + interface (ch6, pp. 127–130); with no container, one instance created in the composition root and passed to constructors (Summary, p. 130) | `Lazy<T>` static only when no place you control builds the object graph (pp. 115–116) |
| Adapter | A class implementing the target interface over the adaptee (ch7) | Caching adapters for expensive conversions (pp. 136–142) |
| Composite | Interface shared by leaf and group (ch9) | Scalars-as-collections trick for many-to-many operations (pp. 170–173) |
| Decorator | Wrapper implementing the same interface (ch10, pp. 191–193) | Functional decorator for a single operation; avoid static decorators (p. 201) |
| Proxy | Same-interface wrapper; `Lazy<T>` for laziness (ch13, p. 237) | Dynamic proxies, AOP (p. 242) |
| Chain | A `List` of handlers (ch15, p. 271) | Broker chain with events for temporary modifiers (pp. 265–269) |
| Command | Command class with `Call()` (ch16) | Undo with success flag; composite commands (pp. 276–283) |
| Mediator | A hub with a member list, or one shared event (ch19, pp. 321–329) | MediatR, service bus — only if already used or requested |
| Observer | C# `event` (ch22, pp. 353–355) | `IObservable<T>` for Rx; weak events for lifetime problems |
| State | `enum` + switch expression or transition dictionary (ch23, pp. 387–394) | Stateless library for complex machines (pp. 394–398), if the user accepts the dependency |
| Strategy | A `Func<>` parameter when the context has one operation (ch24, p. 408) | Injected interface (pp. 401–404); generic static strategy (pp. 404–405) |
| Template Method | Abstract base class (ch25, pp. 411–413) | Functional template method passing delegates (pp. 415–416) |
| Visitor | Type switch / switch expression (ch26, pp. 419–422) | Classic double dispatch for stable hierarchies (pp. 432–439, 441); acyclic visitor (pp. 441–443) |

## 5. Cost check before you commit

Before implementing, state in one line each:

1. The present force (G1) the pattern answers.
2. The principle it serves (section 3), or "none — this is a convenience".
3. What it costs: new types, indirection, a new package, lost type information (e.g. decorators hide members, ch10 p. 193), thread-safety concerns the book flags.
4. Why a lighter form (section 4) is not enough.

If you cannot fill in item 1, go back to the gate.
