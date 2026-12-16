# Source map

Every rule the skill takes from Dmitri Nesteruk, *Design Patterns in .NET 6: Reusable Approaches in C# and F# for Object-Oriented Software Design*, 3rd ed. (Apress, 2022), with chapter, section heading and **printed** page, and where the skill uses it. Anything not listed here and not in `beyond-the-book.md` is not a rule of this skill.

**Abbreviations.** SK = `SKILL.md`; DG = `decision-guide.md`; NB = `neighbours.md`; PR = `principles.md`; P03…P26 = `patterns/NN-*.md`; EX1…EX5 = `examples/0N-*.md`; ST = `stacks/dotnet.md`. § = section heading in the book.

## Introduction (pp. xix–xxii)

| Rule | § | Page | Used in |
|---|---|---|---|
| Comprehensive solutions "often result in overengineering" | Introduction | xix | SK non-negotiable 2, DG §1 G1, PR §1, EX1 |
| Some patterns are essential, others "more of a scientific curiosity" | Introduction | xix | PR §1 |
| C# builds Observer into the language (events) | Introduction | xix | DG §1 G3, PR §1 |
| Examples simplify: public fields, too much mutability, no validation | On Code Examples | xx | ST §2 |
| Concurrency covered only for a few patterns | On Code Examples | xx | PR §8 |
| Value Object is new in the third edition | Preface to the Third Edition | xxi | P14 |
| Consider "how much engineering embedded into patterns you actually need"; cherry-pick | Preface to the Third Edition | xxii | SK non-negotiable 2, DG §1 G1, PR §1, EX1 |
| Patterns come in combination | Preface to the Third Edition | xxi–xxii | PR §1 |

## Ch1 The SOLID Design Principles (pp. 3–24)

| Rule | § | Page | Used in |
|---|---|---|---|
| One responsibility, one reason to change; persistence is a separate concern | Single Responsibility Principle | 3–5 | PR §2, DG §3 |
| God Object as the extreme violation | Single Responsibility Principle | 5–6 | PR §2, DG §3 |
| Open for extension, closed for modification; the filter-method explosion smell | Open-Closed Principle | 6–7 | PR §3, DG §2–3 |
| Specification + filter instead of `Predicate<T>`, combinators | Open-Closed Principle | 7–10 | PR §3, DG §2 |
| "a lot of code … but the benefits are well worth it" | Open-Closed Principle | 10 | PR §3 |
| Behavioral subtyping; informal rule; rectangle/square violation | Liskov Substitution Principle | 13–15 | PR §4, DG §3 |
| LSP remedies: property, factory methods, single setter | Liskov Substitution Principle | 15 | PR §4, DG §3 |
| Don't force implementors to implement members they don't need; no correct way of leaving things unimplemented | Interface Segregation Principle | 15–17 | PR §5, DG §2–3 |
| Split interfaces; delegating multifunction class is "a good illustration of the Decorator pattern" | Interface Segregation Principle | 17–19 | PR §5, P10, DG §3 |
| Parameter Object: ISP for parameter lists | Parameter Object | 20–21 | PR §5, DG §2 |
| High-level modules depend on abstractions; DIP is not DI | Dependency Inversion Principle | 21–24 | PR §6, DG §3, EX3 |

## Ch2 The Functional Perspective (pp. 25–33)

| Rule | § | Page | Used in |
|---|---|---|---|
| `Action`/`Func` cover realistic needs; natural lambda type in C# 10 | Storing Functions in C# | 28–30 | PR §7, ST §3 |
| Discriminated unions break OCP | Functional-Related Language Features | 33 | PR §3, §7 |

## Ch3 Builder (pp. 37–71)

| Rule | § | Page | Used in |
|---|---|---|---|
| Fluent builder (return `this`) | Fluent Builder | 41 | P03, DG §4 |
| Communicate intent: hide the constructor, expose `Create()` | Communicating Intent | 42–44 | P03 |
| Builder marker interfaces with constraints are "overengineered" | Builder Marker Interfaces | 51 | PR §1 |
| Stepwise builder enforces order; driven by ISP | Stepwise Builder (Wizard) | 51–56 | P03, PR §5 |
| Builder only for nontrivial construction | Summary | 70–71 | DG §1, PR §1, P03 |

## Ch4 Factories (pp. 73–92)

| Rule | § | Page | Used in |
|---|---|---|---|
| Constructor overloads can't express intent; use named factory methods | Scenario, Factory Method | 73–76 | P04, DG §2, §4, NB §4 |
| Async initialization via a factory method | Asynchronous Factory Method | 76–77 | P04, NB §4 |
| Separate and inner factory classes | Factory, Inner Factory | 77–79 | P04, DG §4 |
| Abstract Factory is rare, "only shows up in complicated systems" | Abstract Factory | 79 | DG §1, PR §1, P04, NB §4 |
| Let the IoC container choose the factory (no OCP violation) | Abstract Factory | 82 | P04, NB §4 |
| Delegate factories in the container | Delegate Factories in IoC | 83–84 | P04, ST §4 |
| Factory with presets "close to the Prototype Factory"; transparent proxy | Object Tracking and Bulk Replacements | 85–90 | P04, P13 |
| Factory = one statement, Builder = piecewise | Summary | 91 | P03, P04, NB §4 |

## Ch5 Prototype (pp. 93–111)

| Rule | § | Page | Used in |
|---|---|---|---|
| Prototype starts from an existing object; deep vs shallow copy | Deep vs. Shallow Copying | 93 | P05, NB §4 |
| `ICloneable` is ill-specified; don't use it | ICloneable Is Bad | 94–96 | P05, ST §6 |
| Copy constructors; record `with` is shallow | Deep Copying via Copy Construction; Note on Record Classes | 96–97 | P05, ST §3 |
| A dedicated deep-copy interface | Deep Copying with a Special Interface | 97–102 | P05, DG §4 |
| Collections' copy constructors are shallow; `MemberwiseClone` behind `DeepCopy()` is fine | Deep Copying Guidelines | 102–106 | P05 |
| Serialization round trip for deep copies | Serialization | 107–108 | P05, DG §4, ST §6 |
| Prototype factory | Prototype Factory | 109–110 | P05 |

## Ch6 Singleton (pp. 113–130)

| Rule | § | Page | Used in |
|---|---|---|---|
| Classic and lazy implementations | Classic Implementation | 114–116 | P06, DG §4 |
| Hard dependency on a singleton hurts testing | The Trouble with Singleton | 117–121 | P06, EX3, PR §8 |
| Ambient context | Ambient Context | 122–126 | P06 |
| Inject an interface; let the container own the single instance | Singletons and Inversion of Control | 127 | P06, DG §1 G3, §4, NB §7, EX3, ST §4 |
| DIP is the remedy | Summary | 130 | P06, PR §6, EX3 |
| Keep a singleton a constructor dependency, satisfied from one location (ideally a container) | Summary | 130 | P06, SK, DG §2, §4 |

## Ch7 Adapter (pp. 133–157)

| Rule | § | Page | Used in |
|---|---|---|---|
| Adapter producing temporaries; caching them | Adapter Temporaries | 136–142 | P07, DG §4 |
| Adapting in the container | Adapter in Dependency Injection | 152–155 | P07, ST §4 |
| "adapts the interface you have to the interface you need" | Summary | 157 | P07, NB §3, §5, EX4 |

## Ch8 Bridge (pp. 159–166)

| Rule | § | Page | Used in |
|---|---|---|---|
| Cartesian-product explosion of classes | Conventional Bridge | 159 | P08, NB §2 |
| Bridge as DIP across hierarchies | Dynamic Prototyping Bridge | 163 | P08, PR §6 |
| Best approach is often "active avoidance" (enum) | Summary | 166 | DG §1, PR §1, P08, NB §2 |

## Ch9 Composite (pp. 167–178)

| Rule | § | Page | Used in |
|---|---|---|---|
| Single objects and groups share an interface | Grouping Graphic Objects | 167–170 | P09, NB §6 |
| Scalars as collections avoid an overload per combination | Neural Networks | 170–173 | P09, DG §4 |
| Composite specification | Composite Specification | 175–178 | P09, PR §3 |

## Ch10 Decorator (pp. 179–202)

| Rule | § | Page | Used in |
|---|---|---|---|
| Extend without modifying (OCP); sealed classes; class explosion | (chapter opening) | 179 | P10, DG §2 |
| Delegating members | The Basics of Delegation | 180–181 | P10 |
| Mutable structs are "generally dangerous" | Points and Lines | 183 | P14 |
| A decorator can act as an adapter | Adapter-Decorator | 185 | P07, P10, NB §5 |
| Dynamic composition; type information lost | Dynamic Decorator Composition | 191–193 | P10, DG §4–5, EX4 |
| Cycle policies are "completely ad hoc" | Decorator Cycle Policies | 199 | P10 |
| Static decorators "very, very limited" | Static Decorator Composition | 201 | P10, DG §4 |
| Functional decorator | Functional Decorator | 201–202 | P10 |
| Composability is crucial | Summary | 202 | P10, NB §5, EX4 |

## Ch11 Façade (pp. 205–218)

| Rule | § | Page | Used in |
|---|---|---|---|
| Hide complex interactions behind a façade; keep low-level API reachable | (chapter opening) | 205–206 | P11, NB §3 |
| IoC modules | IoC Modules | 216–217 | P11, ST §4 |
| Simple interface over complicated subsystems | Summary | 218 | P11, NB §3 |

## Ch12 Flyweight (pp. 219–226)

| Rule | § | Page | Used in |
|---|---|---|---|
| Many similar objects; store repeated data once | User Names | 219–221 | P12, NB §7 |
| Measure; results vary by platform | User Names | 221–222 | P12, DG §1 |
| Ranges instead of per-element flags | Text Formatting | 222–225 | P12 |
| `Span<T>` is the principal flyweight-like object | Summary | 226 | P12, DG §1 G3 |

## Ch13 Proxy (pp. 227–249)

| Rule | § | Page | Used in |
|---|---|---|---|
| Preserve the original API exactly or as closely as possible | (chapter opening) | 227 | P13, NB §5, EX4 |
| Protection proxy; IoC with constructor injection makes swapping painless | Protection Proxy | 227–229 | P13 |
| Use `Lazy<T>` when laziness is designed in; virtual proxy to retrofit | Virtual Proxy | 237–239 | P13, DG §1 G3, §4 |
| AOP and tracing as alternatives to dynamic proxies | Dynamic Proxy for Logging | 242 | P13, ST §5 |
| Proxy doesn't add members, unlike Decorator | Summary | 248 | P10, P13, NB §5 |

## Ch14 Value Object (pp. 251–257)

| Rule | § | Page | Used in |
|---|---|---|---|
| "Value plus"; keep structs immutable | (chapter opening) | 251 | P14 |
| Generate equality boilerplate (record struct) | Two-Dimensional Point | 252 | P14 |
| Value object as proxy or decorator | Two-Dimensional Point | 252 | P13, P14 |
| Semantic types in signatures (Percentage) | Percentage Value | 253–255 | P14, DG §2 |
| Promote a primitive into an OOP-like construct | Summary | 257 | P14 |

## Ch15 Chain of Responsibility (pp. 259–271)

| Rule | § | Page | Used in |
|---|---|---|---|
| Behavioral patterns have no central theme; Strategy and Template Method do the same thing differently | Part IV introduction | 259 | NB §1, P24, P25 |
| Classic method chain; every handler must call the base | Method Chain | 262–265 | P15 |
| Broker chain = Mediator + Observer; query object = Command | Broker Chain | 265–269 | P15, P16, P19, NB §9 |
| A `List`/`LinkedList` can replace the reference chain | Summary | 271 | P15, DG §4, NB §5 |

## Ch16 Command (pp. 273–286)

| Rule | § | Page | Used in |
|---|---|---|---|
| A command is a data class describing what to do | Scenario | 273 | P16 |
| `Undo()` in the interface is an ISP decision | Undo Operations | 276 | P16, PR §5 |
| Record success; undo only what happened | Undo Operations | 277 | P16, NB §10 |
| Composite commands; complexity "up to you" | Composite Commands (aka Macros) | 279–283 | P16, P09 |
| Functional commands: "Use with caution!" | Functional Command | 283–285 | P16 |

## Ch17 Interpreter (pp. 287–303)

| Rule | § | Page | Used in |
|---|---|---|---|
| Interpret textual input; examples | (chapter opening) | 287 | P17 |
| Specialized parsers for restricted formats | Integer Parsing | 288 | P17 |
| Real parsers must handle nesting | Parsing | 295 | P17 |
| Uncommon; use Lex/Yacc, ANTLR; Roslyn for C# | Summary, Transpiler | 300–303 | DG §1, P17 |

## Ch18 Iterator (pp. 305–319)

| Rule | § | Page | Used in |
|---|---|---|---|
| Rarely write your own `IEnumerator`; use `yield return` | (chapter opening) | 306 | P18, DG §1 G3 |
| Hand-written iterators are "an unreadable mess" | Let's Make an Iterator | 311 | P18 |
| Recursive `yield return` is "way better" | Improved Iteration | 314 | P18 |
| Iterator adapters; factory method for type inference | Iterator Adapter | 315–317 | P18 |
| Iterator hidden behind `IEnumerator`/`IEnumerable`; forward-only | Summary | 319 | P18, DG §1 G3 |

## Ch19 Mediator (pp. 321–333)

| Rule | § | Page | Used in |
|---|---|---|---|
| Components shouldn't know each other; mediator reachable by all | (chapter opening) | 321 | P19, NB §3, §9 |
| Chat room: classic form | Chat Room | 321–325 | P19, DG §4 |
| Events make the mediator behaviour-free | Mediator with Events | 326–329 | P19, NB §9 |
| MediatR, designed for an IoC container | Introduction to MediatR | 330–332 | P19, ST §5 |
| In-between component; events as the sophisticated form | Summary | 333 | P19, NB §9 |

## Ch20 Memento (pp. 335–342)

| Rule | § | Page | Used in |
|---|---|---|---|
| Token that restores state; read-only | Bank Account | 335–337 | P20, NB §10 |
| Undo/redo with a list and a current index | Undo and Redo | 337–340 | P20 |
| Memento per change "quite often unrealistic"; combine with Command | Memento and Command | 340–341 | P20, NB §10 |
| Class vs struct memento | Summary | 342 | P20 |

## Ch21 Null Object (pp. 343–351)

| Rule | § | Page | Used in |
|---|---|---|---|
| Intrusive approaches break OCP | Intrusive Approaches | 345 | P21 |
| Nullable virtual proxy is "the least harmful" when you own the consumer | Nullable Virtual Proxy | 346 | P21, NB §11 |
| Pass a null object when you don't own the consumer; seal it | Null Object | 347 | P21, NB §11 |
| Singleton null object | Null Object Singleton | 348–349 | P21, P06 |
| Dynamic null object drawbacks | Drawbacks | 350–351 | P21 |
| Breaks down with fields and return values; be explicit about nulls | Summary | 351 | P21, NB §11 |

## Ch22 Observer (pp. 353–382)

| Rule | § | Page | Used in |
|---|---|---|---|
| One component notifies others; built in as `event` | Events | 353–355 | P22, DG §1 G3, §4, NB §9 |
| Subscriptions keep subscribers alive; weak events | Weak Event Pattern | 355–357 | P22 |
| `IObservable<T>` mainly for Rx | Event Streams | 357–361 | P22, ST §5 |
| `INotifyPropertyChanged`; equality guard | Basic Change Notification; Bidirectional Bindings | 361–366 | P22 |
| `Property<T>` per property is "a bit overkill"; views are decorators | Views | 372–374 | P13, P22 |
| Thread safety of observer lists | Summary | 382 | P22 |

## Ch23 State (pp. 383–399)

| Rule | § | Page | Used in |
|---|---|---|---|
| State controls behaviour; who triggers the change is open; enum + machine is most common | (chapter opening) | 383 | P23, NB §1 |
| Classic class-per-state implementation is "terrible" | State-Driven State Transitions | 386 | DG §1, PR §1, P23, NB §1, EX2 |
| Enum + transition table | Enum-Based State Machine | 387–390 | P23, DG §4 |
| Switch statement machine: small machines only | Switch-Based State Machine | 390–392 | P23 |
| Switch expression over (state, trigger) | Encoding Transitions with Switch Expressions | 392–394 | P23, DG §4, EX2 |
| Stateless for industrial-strength machines | State Machines with Stateless | 394–398 | P23, ST §5 |

## Ch24 Strategy (pp. 401–410)

| Rule | § | Page | Used in |
|---|---|---|---|
| Dynamic (replaceable) and static (generic) strategies | Dynamic Strategy; Static Strategy | 401–405 | P24, DG §4, NB §1, EX1 |
| BCL comparison and equality strategies | Equality and Comparison Strategies | 406–408 | P24 |
| A function is the strategy when the context has one operation | Functional Strategy | 408–409 | P24, PR §7, DG §4, NB §1, EX1, EX2 |

## Ch25 Template Method (pp. 411–416)

| Rule | § | Page | Used in |
|---|---|---|---|
| Strategy = composition, Template Method = inheritance | Game Simulation | 411 | P25, NB §1 |
| Optional steps get empty bodies, not abstract ones (ISP) | Game Simulation; Template Method Mixin; Summary | 412, 414, 416 | P25, PR §5, NB §1 |
| Template Method can only be static | Summary | 416 | P25, NB §1 |

## Ch26 Visitor (pp. 417–456)

| Rule | § | Page | Used in |
|---|---|---|---|
| Intrusive visitor violates SRP/OCP | Intrusive Visitor | 418–419 | P26, PR §2, EX5 |
| Type switch is viable; can stop here; unknown types: skip or throw | Reflective Visitor | 419–422 | P26, DG §1, §4, NB §8, EX5 |
| Classic double dispatch | Classic Visitor | 432–439 | P26, DG §4 |
| Classic visitor only for stable hierarchies | Acyclic Visitor | 441 | P26, DG §1, NB §8, EX5 |
| Visitable null object | Visitable Null Object | 443–447 | P26, P21 |
| No OOP-heavy solution for simple data | Visitor Adapter | 448 | DG §1, PR §1, P26, NB §8, EX5 |
| Visitor in tandem with Interpreter | Summary | 456 | P17, P26, NB §8 |
