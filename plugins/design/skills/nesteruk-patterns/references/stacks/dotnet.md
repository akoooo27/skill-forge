# .NET: applying the book to a real project

The book targets .NET 6 and C# 10 and uses "the latest C# language features" of its time (Introduction, On Code Examples, p. xx). Target projects may be older or newer. This file is mostly **the skill's own** guidance (listed in `beyond-the-book.md`); book facts are cited.

## Contents

1. [Match the project first](#1-match-the-project-first)
2. [The book's simplifications you must not copy](#2-the-books-simplifications-you-must-not-copy)
3. [C# feature availability](#3-c-feature-availability)
4. [Containers: Autofac in the book, whatever the project uses in practice](#4-containers-autofac-in-the-book-whatever-the-project-uses-in-practice)
5. [Third-party libraries the book uses](#5-third-party-libraries-the-book-uses)
6. [APIs that changed since the book](#6-apis-that-changed-since-the-book)
7. [Verifying a change](#7-verifying-a-change)

## 1. Match the project first

Before writing code, read the project file(s) and a few neighbouring source files:

- `TargetFramework` (`net6.0`, `net8.0`, `net11.0`, `netstandard2.0`…) and `LangVersion` if set. A pinned `LangVersion` is a constraint, not a suggestion: don't raise it.
- **Every** project that compiles the files you will touch. Linked sources (`<Compile Include="..\shared\**" />`), shared projects and multi-targeting mean one file can build under several targets; the strictest one decides which APIs and language features you may use. Older targets such as `netstandard2.0` lack many newer BCL helpers and the types some newer syntax depends on, so check the build rather than assume.
- `Nullable`, `ImplicitUsings`, `TreatWarningsAsErrors`, analyzers (`.editorconfig`, `Directory.Build.props`).
- Conventions: file-scoped vs block namespaces, `sealed` by default or not, `record` usage, naming of private fields, async suffixes, test framework.
- Where new files go and how namespaces follow folders. If `Shapes/` files declare `App.Shapes`, then a new `Export/` folder means `namespace App.Export`. When a ticket names a folder, it implies that folder's namespace too. Callers and tests will expect it.
- How dependencies are wired: which container (if any), how registrations are grouped (extension methods, modules).

Write the pattern in the project's dialect. The book's code and this skill's reference snippets are C# 10 with `ImplicitUsings`; adjust `using` directives and syntax to the project.

## 2. The book's simplifications you must not copy

The book states that its examples simplify for readability (Introduction, On Code Examples, p. xx):
- **Public fields** instead of properties: "not a coding recommendation". Use properties and encapsulation.
- **Too much mutability**: missing `readonly`, exposed structures. Prefer `readonly` fields and read-only views (`IReadOnlyList<T>`).
- **No parameter validation or exception handling.** Follow the project's validation conventions.

## 3. C# feature availability

Use a feature only if the project's language version has it. The forms the book shows depend on these (versions are the skill's note):

| Feature | C# version | Used by (book) |
|---|---|---|
| Default interface members | 8 | Mixin template method (ch25), shrink-wrapped scalars (ch9), multiple inheritance via interfaces (ch10), null object singleton in an interface (ch21) |
| Switch expressions, property/tuple patterns | 8 | State with switch expressions (ch23), reflective visitor (ch26) |
| Nullable reference types | 8 | Null Object discussion (ch21, p. 351) |
| Records, `init`, `with` | 9 | Prototype warns `with` is shallow (ch5) |
| `record struct`, natural lambda type | 10 | Value Object (ch14), functional perspective (ch2, p. 30) |
| File-scoped namespaces, global usings | 10 | — (style only) |
| Primary constructors on classes, collection expressions | 12 | Not in the book; avoid when `LangVersion` < 12 |
| `required` members, raw string literals | 11 | Not in the book |

## 4. Containers: Autofac in the book, whatever the project uses in practice

Every container example in the book uses Autofac (ch4 p. 83, ch6 p. 127, ch7 p. 152, ch8 p. 162, ch11 pp. 216–217, ch19 p. 330, ch22 pp. 378–382). The book does not cover Microsoft.Extensions.DependencyInjection. When the project uses MS.DI (most ASP.NET Core and generic-host apps), translate the idea, not the API. Mapping (the skill's own):

| Book (Autofac) | Microsoft.Extensions.DependencyInjection |
|---|---|
| `builder.RegisterType<Foo>().As<IFoo>().SingleInstance()` (ch6 Singleton in DI, p. 127) | `services.AddSingleton<IFoo, Foo>()` |
| Autofac's default instance-per-dependency | `services.AddTransient<IFoo, Foo>()` |
| `InstancePerLifetimeScope()` (ch19, p. 330) | `services.AddScoped<IFoo, Foo>()` (a root-scope registration behaves like a singleton, as the book's comment notes) |
| Delegate factories `Func<…, T>` resolved automatically (ch4 Delegate Factory, pp. 83–84) | Register a `Func<…, T>` explicitly, or inject a small factory class |
| `RegisterAdapter<TFrom, TTo>` to adapt every registered service (ch7 Adapter in DI, pp. 152–155) | Register the adapter explicitly with a factory lambda; for decorators, wrap the inner service in the factory lambda (Scrutor's `Decorate` is a new package) |
| Modules (`Module`) grouping registrations (ch11, pp. 216–217) | An `IServiceCollection` extension method per feature |
| Keyed/named registrations | Keyed services (`AddKeyedSingleton`, .NET 8+) |

If the project has no container at all, don't introduce one to apply a pattern: pass dependencies through constructors.

## 5. Third-party libraries the book uses

The skill never adds a package the user did not ask for and the project does not already reference. Name it as an option and say what it would cost.

| Library | Where in the book | Lighter in-box alternative |
|---|---|---|
| Autofac | Many chapters (see §4) | The project's existing container, or none |
| Stateless | State machines (ch23, pp. 394–398) | `enum` + switch expression or transition table (pp. 387–394) |
| MediatR | Mediator (ch19, pp. 330–332) | A hub class or a shared event (pp. 321–329). Note: MediatR's license changed after the book; check before suggesting it (skill's note). |
| System.Reactive (Rx) | Observer event streams (ch22, p. 361) | C# events; `IObservable<T>` is in the BCL without Rx operators |
| ImpromptuInterface | Dynamic proxy (ch13, p. 244), dynamic null object (ch21, pp. 349–350) | Hand-written proxy or null object |
| JetBrains.Annotations | `[CanBeNull]` hints (ch21, p. 346) | Nullable reference types |
| MoreLINQ | Singleton example (ch6, p. 117) | LINQ |
| PostSharp, Fody | Named as AOP alternatives (ch13, p. 242; ch24, p. 410) | Decorators |

## 6. APIs that changed since the book

- `BinaryFormatter`, used for serialization-based deep copy (ch5, p. 107), is obsolete and removed from current .NET (skill's note). Use the book's other options: explicit `DeepCopy()` methods or another serializer round trip such as `XmlSerializer` (ch5, p. 108) or `System.Text.Json`.
- `WebClient`, the book's façade and communication-proxy example (ch11, p. 206; ch13, pp. 240–242), is obsolete; current code uses `HttpClient` (skill's note).
- `ICloneable` was never a good choice (ch5); nothing changed.

## 7. Verifying a change

After a refactor or implementation: build the solution and run its tests (`dotnet build`, `dotnet test`, or the IDE equivalent). With `TreatWarningsAsErrors`, nullable warnings fail the build: fix them, don't suppress them. Report the commands you ran and their result.
