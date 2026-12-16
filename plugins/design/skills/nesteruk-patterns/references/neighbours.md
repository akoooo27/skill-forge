# Telling close neighbours apart

Use this file in step 3 of the decision procedure, when two or more candidates fit. Each section first gives what the book says (cited), then the **skill's discriminating question**. Where the book never compares two patterns, the section says so; present the question as the skill's reading, not as Nesteruk's view.

## Contents

1. [Strategy / State / Template Method](#1-strategy--state--template-method)
2. [Bridge / Adapter / Strategy](#2-bridge--adapter--strategy)
3. [Adapter / Façade / Mediator](#3-adapter--façade--mediator)
4. [Factory methods / Abstract Factory / Builder / Prototype](#4-factory-methods--abstract-factory--builder--prototype)
5. [Decorator / Proxy / Adapter / Chain of Responsibility](#5-decorator--proxy--adapter--chain-of-responsibility)
6. [Composite / Decorator](#6-composite--decorator)
7. [Singleton / Flyweight / a DI lifetime](#7-singleton--flyweight--a-di-lifetime)
8. [Visitor / type switch / Interpreter / Iterator](#8-visitor--type-switch--interpreter--iterator)
9. [Observer / Mediator / broker chain](#9-observer--mediator--broker-chain)
10. [Command / Memento](#10-command--memento)
11. [Null Object / nullable reference / Proxy](#11-null-object--nullable-reference--proxy)

## 1. Strategy / State / Template Method

**The book.**
- Strategy and Template Method "do the same thing in different ways" (Part IV introduction, p. 259). Strategy uses composition and comes in dynamic (runtime-replaceable) and static (generic) forms (ch24, p. 401). Template Method uses inheritance and "can only be static" (ch25, pp. 411, 416).
- State: "state controls behavior, state can be changed", and the open question is who triggers the change (ch23, p. 383). States can be classes or enumerations driven by a state machine; the second is "the most common" (p. 383). The classic class-per-state form is "terrible" (p. 386).
- The State chapter never compares itself with Strategy or Template Method.

**Skill's discriminating question** (skill's reading): *who changes the behaviour, and when?*

| If… | Choose | Book's lightest form |
|---|---|---|
| The caller or configuration picks one algorithm and it stays until someone replaces it | Strategy | A `Func<>`/lambda when the context has one operation (ch24, p. 408); an injected interface otherwise (p. 403) |
| The object moves between modes **by itself**, in response to triggers, and what is allowed depends on the current mode | State | `enum` + switch expression or transition table (pp. 387–394); Stateless only for complex machines and only if the user accepts the package (pp. 394–398) |
| The skeleton of the algorithm is fixed and only some steps vary per subclass, known at compile time | Template Method | Abstract base with abstract steps, optional steps as empty virtuals (ch25, pp. 411–412) |

Smell checks: a `switch` on a status enum spread over many methods points to State (centralize the transitions). A `switch` on a "kind" or "format" parameter that the caller passes in points to Strategy or simply a parameter. Two subclasses that duplicate an algorithm and differ in two steps point to Template Method.

## 2. Bridge / Adapter / Strategy

**The book.** Bridge prevents a "Cartesian product" complexity explosion when two dimensions vary (ch8, p. 159); the best approach is often "active avoidance", e.g. an enum (Summary, p. 166). The chapter mentions neither Adapter nor Strategy.

**Skill's discriminating question** (skill's reading): *are there two independent hierarchies that both grow?*
- Two dimensions, both with several implementations, and you are about to write `VectorCircle`, `RasterCircle`, `VectorSquare`… → Bridge (or an enum, if one dimension is a closed list).
- One existing interface does not match the one you need → Adapter (ch7, p. 157).
- One algorithm swapped inside one class → Strategy.

## 3. Adapter / Façade / Mediator

**The book.** An adapter "adapts the interface you have to the interface you need" (ch7, p. 157). A façade puts a simple interface in front of one or more complicated subsystems, keeping the low-level API reachable (ch11, pp. 206, 218). A mediator lets components communicate without knowing each other (ch19, p. 321). No chapter compares any pair of these.

**Skill's discriminating question** (skill's reading):
- *Is there a target interface you must satisfy?* One existing component, one required interface → Adapter.
- *Do you want fewer, simpler entry points into several components?* The subsystems don't talk to each other through it, the client just calls less → Façade.
- *Do components need to talk to each other?* Communication between peers goes through a hub → Mediator.

## 4. Factory methods / Abstract Factory / Builder / Prototype

**The book.**
- Factory: object created in one go (one statement); Builder: piecewise, over several statements or one fluent statement (ch4 Summary, p. 91).
- Builder makes sense only for nontrivial construction (ch3 Summary, p. 71).
- In the book, a "factory method" is a static named creation method, used when constructor overloads can't express intent (ch4, pp. 74–76). The GoF subclass-override Factory Method is not in the book (see `beyond-the-book.md`).
- Abstract Factory is rare and "only shows up in complicated systems" (ch4, p. 79; Summary, p. 91); the IoC container can pick the concrete factory (p. 82).
- Prototype starts from an existing object instead of from scratch (ch5, p. 93); deep copy is the requirement (pp. 93–97).

**Skill's discriminating question** (skill's reading):

| Situation | Choose |
|---|---|
| Several ways to create the same object, constructors overloaded on meaning (`TimeSpan`-like), or async init | Named factory methods (`NewPolar`, `CreateAsync`) on the type or a nested `Factory` |
| Callers set many optional parts in varying combinations, or build a tree piecewise | Builder (fluent) |
| Callers need **families** of related objects that must match, chosen once per configuration | Abstract Factory, ideally selected by the container |
| New objects are mostly copies of a configured preset | Prototype (explicit deep copy) |
| A plain constructor with a few required parameters | None: keep the constructor |

## 5. Decorator / Proxy / Adapter / Chain of Responsibility

**The book.** Proxy is "similar" to Decorator but aims to preserve the original API exactly or as closely as possible (ch13, p. 227); unlike Decorator it does not add members unless it can't be helped (p. 248). Decorator's crucial aspect is composability (ch10, p. 202). Adapter changes the interface (ch7, p. 157), and "a decorator that acts as an adapter" is legitimate (ch10, p. 185). Chain of Responsibility is not compared with Decorator.

**Skill's discriminating question** (skill's reading): *what happens to the interface, and how many wrappers?*

| The wrapper… | Choose |
|---|---|
| Implements a **different** interface than the wrapped object | Adapter |
| Implements the **same** interface and controls access, creation time, location, or records calls | Proxy |
| Implements the same interface (or adds members) and adds behaviour meant to be **stacked** with other wrappers | Decorator |
| Is one of an ordered list of handlers, any of which may stop the processing | Chain of Responsibility (a `List` of handlers is enough, ch15, p. 271) |

A retry wrapper and an audit wrapper over the same gateway interface are decorators; the vendor-SDK wrapper that implements your gateway interface is an adapter.

## 6. Composite / Decorator

**The book.** The book never compares them. Composite gives single objects and groups an identical interface (ch9, pp. 167, 178); Decorator wraps one object to add behaviour (ch10, p. 179).

**Skill's discriminating question** (skill's reading): *how many children does the wrapper hold?* Many children of the same interface, aggregated → Composite. Exactly one wrapped object, behaviour added → Decorator. Both can appear in one design (bundles as composites, gift wrap as a decorator around any item).

## 7. Singleton / Flyweight / a DI lifetime

**The book.** Singleton: one instance of a component, but prefer injecting an interface and letting the container own the lifetime (ch6, pp. 127, 130). Flyweight: a space-saving technique sharing data among very many similar objects (ch12, pp. 219, 226). The book never compares them.

**Skill's discriminating question** (skill's reading): *is the goal one instance, or less memory for many instances?* One shared service → a singleton **lifetime** in the container, consumers depend on an interface. Many small objects with repeated data and a measured memory problem → Flyweight.

## 8. Visitor / type switch / Interpreter / Iterator

**The book.** A type switch (reflective visitor) is a viable place to stop (ch26, p. 422); the classic double-dispatch visitor suits only stable hierarchies (p. 441); for simple data "there's little point in constructing an OOP-heavy solution" (p. 448). Interpreter builds the tree that Visitor walks (Part IV introduction, p. 259; ch26, p. 456). Iterator is not compared with Visitor.

**Skill's discriminating question** (skill's reading):
- *Do you add operations more often than node types?* Yes, and the hierarchy is stable → classic Visitor. New node types still appear → a switch expression over types.
- *Do you need to turn text into a tree first?* → Interpreter (or an existing parser), then walk it.
- *Do you only need to enumerate elements?* → Iterator (`yield return`), no Visitor.

## 9. Observer / Mediator / broker chain

**The book.** Observer lets one component notify others that something happened, built into C# as events (ch22, p. 353). The event-based mediator is "a perfect scenario for the Observer pattern" (ch19, p. 326) and needs "no behaviors" (p. 327). The broker chain "represents the Mediator design pattern" because it is connected to every participant, and it uses Observer because it responds through events (ch15, p. 265). The Observer chapter never mentions Mediator.

**Skill's discriminating question** (skill's reading): *who talks to whom?*
- One source, many listeners, listeners never talk back → Observer (a C# `event`).
- Several peers that both send and react, and today hold references to each other → Mediator (often implemented with an event or a hub method).
- Many handlers modify one query result in turn → broker chain.

## 10. Command / Memento

**The book.** Command records operations and undoes by inverse operations (ch16, pp. 276–279). Memento hands out tokens that restore state (ch20, pp. 335, 341). Use a memento inside a command when the inverse is hard to predict (p. 340). The Command chapter does not mention Memento.

**Skill's discriminating question** (skill's reading): *can you compute the inverse reliably?* Yes → Command with `Undo()`. No, or you need "go back to this point" → Memento (if states are small).

## 11. Null Object / nullable reference / Proxy

**The book.** Pass a no-op implementation when you don't own the consumer (ch21, p. 347); if you own it, a nullable virtual proxy is "the least harmful" change (p. 346). The pattern breaks down when fields or return values are used (p. 351).

**Skill's discriminating question** (skill's reading): *do you own the code that calls the dependency, and does it use return values?* You own it → make the parameter optional (`ILog? log = null`) and wrap it, or use nullable annotations. You don't, and it only calls void methods → Null Object. Return values matter → neither; give the dependency a real, documented default.
