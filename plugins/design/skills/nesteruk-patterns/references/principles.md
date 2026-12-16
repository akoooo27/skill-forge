# Principles

What Nesteruk's *Design Patterns in .NET 6* says about design principles, cost and the functional alternative, with the printed page. Use this file to justify a decision ("which principle does this pattern serve, and is the strain real?") and to name a violation in Refactor or Review mode. Citations: chapter, section, printed page.

## Contents

1. [Cost and over-engineering](#1-cost-and-over-engineering)
2. [Single Responsibility (SRP)](#2-single-responsibility-srp)
3. [Open-Closed (OCP) and the Specification idea](#3-open-closed-ocp-and-the-specification-idea)
4. [Liskov Substitution (LSP)](#4-liskov-substitution-lsp)
5. [Interface Segregation (ISP) and Parameter Object](#5-interface-segregation-isp-and-parameter-object)
6. [Dependency Inversion (DIP)](#6-dependency-inversion-dip)
7. [The functional perspective](#7-the-functional-perspective)
8. [What the book does not cover](#8-what-the-book-does-not-cover)

## 1. Cost and over-engineering

- Comprehensive solutions to a problem "often result in overengineering": structures far more complicated than most scenarios need, often not feasible under time, cost and complexity constraints (Introduction, p. xix).
- The third-edition preface repeats it: over-engineering weighs implementations down and makes them harder to understand and maintain. He asks the reader to "consider carefully how much engineering embedded into patterns you actually need" and to cherry-pick and adjust (Introduction, Preface to the Third Edition, p. xxii).
- Some patterns are "more or less essential and unavoidable", others "more of a scientific curiosity" that the book covers only for completeness (Introduction, p. xix).
- The language has absorbed some patterns: C# builds Observer in through events and the `event` keyword (Introduction, p. xix).
- Patterns usually come in combination, and some code covers several at once (Preface to the Third Edition, pp. xxi–xxii).
- Chapter-level statements of the same idea (details in the pattern files):
  - Builder makes sense only for nontrivial construction. Simple objects use a constructor or DI (ch3 Summary, p. 71).
  - Abstract Factory is rare and "only shows up in complicated systems" (ch4 Abstract Factory, p. 79; Summary, p. 91).
  - The best approach to Bridge is "active avoidance", for example an enum (ch8 Summary, p. 166).
  - Classic State classes are unnecessary unless states have class-specific behavior (ch23 State-Driven State Transitions, p. 386).
  - A type switch is a viable place to stop with Visitor (ch26 Reflective Visitor, p. 422). For simple data, "there's little point in constructing an OOP-heavy solution" (ch26 Visitor Adapter, p. 448).
  - Builder marker interfaces with generic constraints are "overengineered" (ch3 Builder Marker Interfaces, p. 51).

## 2. Single Responsibility (SRP)

- Each class has one responsibility and therefore one reason to change. The journal keeps entries; persistence is a separate concern moved into a `PersistenceManager` (ch1 Single Responsibility Principle, pp. 3–5).
- Separation of Concerns is the general approach of splitting code into classes by functionality (ch1, p. 5).
- An architecture that forces many small changes in many classes for one decision (for example, a change of persistence mechanism) is best avoided. A rename the IDE propagates is fine; reworking an interface is painful (ch1, pp. 4–5).
- The God Object is the extreme violation: one huge class handling as many concerns as possible. It is easy to recognize, for instance by counting members (ch1, pp. 5–6).
- SRP recurs as the force behind patterns: Visitor ("The real problem is the SRP", ch26 Intrusive Visitor, p. 419), Composite Builder (ch3, p. 45), keeping transitions in one place in a state machine (ch23, p. 386), and splitting the filter from the specification (ch1 OCP, p. 8).

## 3. Open-Closed (OCP) and the Specification idea

- A type should be open for extension but closed for modification: extend filtering, perhaps from another assembly, without changing and recompiling code that already works and may have shipped (ch1 Open-Closed Principle, p. 7).
- The smell: a `ProductFilter` that grows a new method for every criterion and every combination (`FilterByColor`, `FilterBySize`, `FilterBySizeAndColor`), which "feels like outright duplication" (ch1, pp. 6–7).
- Why not just a `Predicate<T>`? Some criteria are searched differently (indexes, GPU), and you may want to restrict the criteria clients can filter on to a finite set (ch1, p. 7). So the book's answer is a `ISpecification<T>` (a strongly typed predicate with a finite set of implementations) plus an `IFilter<T>`, and combinators such as `AndSpecification<T>` (ch1, pp. 8–10). Composite Specification extends this in ch9 (pp. 175–178).
- An abstract class instead of an interface allows an `&` operator for combining specifications; an interface allows record structs. "Your choice" (ch1, pp. 8 footnote, 11).
- "This was a lot of code to do something seemingly simple, but the benefits are well worth it" (ch1, p. 10). Read this against §1: it pays off when criteria keep being added; the book's own trigger is the third filter method.
- OCP means you should not need to go back to code you have written and tested and change it (ch1, p. 12).
- OCP conformance is only possible in an object-oriented setting; F# discriminated unions cannot be extended without modifying them (ch1, p. 12; ch2 Functional-Related Language Features, p. 33).

## 4. Liskov Substitution (LSP)

- If an API takes a `Parent`, it should take a `Child` without anything breaking (behavioral subtyping) (ch1 Liskov Substitution Principle, p. 13).
- It cannot be enforced automatically, so treat it as an informal rule rather than dogma (ch1, p. 13).
- The violation: `Square : Rectangle` whose setters change both sides breaks a caller that relies on `Area = Width × Height` (ch1, pp. 13–15).
- Remedies he offers: drop the subclass and treat the special case as a property (`IsSquare`); use named factory methods (`NewRectangle`, `NewSquare`) instead of constructors; replace independent setters with a single `SetSize(width, height)` (ch1, p. 15).
- He calls the rectangle/square problem a question with no single correct answer (ch1, p. 15).
- LSP also shapes Visitor: a subclass inherits its base's `Accept`, so prefer a virtual `Accept` on an abstract base when visitables will be subclassed (ch26 Abstract Classes and Virtual Methods, p. 435).

## 5. Interface Segregation (ISP) and Parameter Object

- Do not force implementors to implement members they do not need. A multifunction `IMachine` with `Print`, `Fax`, `Scan` forces an old printer to throw `NotImplementedException` or leave no-op methods (ch1 Interface Segregation Principle, pp. 15–17).
- Throwing confuses users, who see `Fax()` in the API; empty methods violate the Principle of Least Surprise; `[Obsolete(..., true)]` works at compile time but is "deeply unidiomatic" because the method is unimplemented, not obsolete (ch1, p. 17).
- "There is no correct way of leaving things unimplemented"; that difficulty is itself an indicator of poorly segregated interfaces (ch1, p. 16).
- Remedy: split into `IPrinter`, `IScanner`; a class implements what it supports; a combined `IMultiFunctionDevice : IPrinter, IScanner` can exist, and an implementation can delegate to parts (he calls the delegation "a good illustration of the Decorator pattern") (ch1, pp. 17–19).
- A plugin interface of twenty methods implemented with no-ops and null returns is the typical symptom (ch1, p. 20).
- Parameter Object: ISP at the scale of a parameter list. Group many parameters, with their defaults, into an object whose constructor demands only the required ones (ch1 Parameter Object, pp. 20–21). Principles and patterns work at the scale of single methods too (ch1, p. 21).
- ISP drives Stepwise Builder (ch3, p. 52) and the advice to give optional Template Method steps empty bodies instead of making them abstract (ch25, pp. 412, 416).

## 6. Dependency Inversion (DIP)

- High-level modules should not depend on low-level modules; both depend on abstractions. Abstractions should not depend on details (ch1 Dependency Inversion Principle, pp. 21–22).
- Example: `Research` iterates the tuples stored inside `Relationships`, so it cannot survive a change of storage. Fix: `Relationships` implements `IRelationshipBrowser` and keeps its list private; `Research` depends on the interface (ch1, pp. 22–24).
- Depending on interfaces or base classes supports configurability and testability (ch1, p. 22).
- DIP is not dependency injection. DI helps apply DIP, but they are separate concepts (ch1, p. 24).
- DIP is the remedy for Singleton's testability problem (ch6 Summary, p. 130) and the essence of Bridge (ch8 Dynamic Prototyping Bridge, p. 163).

## 7. The functional perspective

- C# is multi-paradigm; functional features integrate "harmoniously" (ch2, p. 25).
- Functions are stored in delegates; you rarely need to declare your own delegate type because `Action` and `Func` cover "all the realistic needs" (ch2 Storing Functions in C#, pp. 28–30). Since C# 10 lambdas get a natural delegate type, so `var div = (int a, int b) => a / b;` is a `Func<int,int,int>` (ch2, p. 30).
- A delegate captures both the method and the target instance (ch2, p. 28).
- Function composition, currying and the F# pipeline operators (ch2 Composition, pp. 31–33).
- Discriminated unions break OCP; pattern matching is spreading into C# (ch2 Functional-Related Language Features, p. 33).
- Nearly every pattern chapter has a functional form (functional builder, functional factory, functional decorator, functional chain, functional command, functional strategy, functional template method, functional visitor). When the context has a single operation, a function taking functions is the idiomatic form (ch24 Functional Strategy, p. 408), at the cost of a signature that tells the caller little (ch24, p. 409).

## 8. What the book does not cover

Say "the book does not address this" for these, rather than attributing a view to Nesteruk:

- DRY, YAGNI and KISS as named principles. DRY is mentioned in passing (ch5 Prototype Factory, p. 110; ch26 Classic Visitor, p. 432); YAGNI and KISS are not used. The closest statements are the over-engineering remarks in §1.
- Domain-driven design, Clean or Hexagonal architecture, CQRS as an architecture. Command-Query Separation appears only as a method-level idea (ch16 Queries and Command-Query Separation, p. 285).
- Microsoft.Extensions.DependencyInjection. All container examples use Autofac (see `stacks/dotnet.md`).
- Thread safety beyond a few patterns. The book says it covers concurrency "for a few select patterns" only (Introduction, On Code Examples, p. xx).
- Testing, apart from Singleton's testability argument (ch6 The Trouble with Singleton, pp. 117–121).
