# Beyond the book

Every place where this skill goes past Nesteruk's *Design Patterns in .NET 6* (3rd ed.). When an answer rests on one of these, say so ("this is the skill's procedure / reading, not the book's"). When a question falls outside both the book and this list, say "the book does not address this".

## 1. The skill's own procedure and formats

| Extrapolation | Where | Basis |
|---|---|---|
| The decision procedure: gate → symptom → neighbours → lightest form → cost check | SK, DG | Organizes the book's criteria; the book has no decision procedure (behavioral patterns "do not follow a central theme", p. 259) |
| The "present, concrete force" threshold (G1) and the G2/G3 questions | DG §1, SK non-negotiable 2 | Built on Intro pp. xix, xxii and the chapter-level cost remarks in PR §1 |
| Modes Decide / Refactor / Review; Review edits nothing | SK | The user's two jobs plus review; the book has no modes |
| Report formats (short and full), the reading budget (load only the references a decision needs), and closing the loop on the user's stated problem or question | SK | Skill's own |
| Match the project's folder-to-namespace convention for new files; a ticket that names a folder implies its namespace | ST §1 | Skill's own; the book never discusses folders or namespace layout |
| Build and test every project that compiles a changed file (linked or shared sources, multi-targeting) | SK step 7, ST §1 | Skill's own; the book has one project per example |
| Refactor scoping: touched files only, preserve public API and behaviour, build and tests green, list follow-ups | SK, EX3 | Skill's own; echoes SRP's "avoid many small changes in many classes" (ch1, pp. 4–5) only loosely |
| Never add a package the user did not ask for and the project does not reference | SK, ST §5, P13, P19, P21, P23 | Skill's own; the book uses Autofac, Stateless, MediatR, Rx, ImpromptuInterface freely |
| Symptom index as a lookup table | DG §2 | Each row points to cited cards; the table itself is the skill's |
| Cost check (four lines before committing) | DG §5 | Skill's own; uses book facts such as lost type information (ch10, p. 193) |
| "Lightest form" ordering per pattern | DG §4 | Book verdicts per form, arranged by the skill |
| Worked examples: domains, code, wording | EX1–EX5 | Skill's own; criteria cited inside each |

## 2. Comparisons the book does not make

Each is presented as "the skill's discriminating question" in `neighbours.md`.

| Extrapolation | Where | Basis |
|---|---|---|
| Strategy vs State: "who changes the behaviour, and when?" | NB §1, P23, P24, EX2 | State definition (ch23, p. 383); Strategy as replaceable composition (ch24, p. 401). The State chapter never compares them |
| Bridge vs Adapter vs Strategy | NB §2, P08 | Ch8 mentions neither |
| Adapter vs Façade vs Mediator | NB §3, P07, P11, P19 | No chapter compares them |
| Chain of Responsibility vs Decorator | NB §5, P15 | Not compared |
| Decorator vs Proxy for caching wrappers with two stackable enhancements | EX4 | Book criterion is the API surface (ch13, pp. 227, 248); the stacking tie-break is the skill's |
| Composite vs Decorator: "how many children?" | NB §6, P09, P10 | Never compared |
| Singleton vs Flyweight | NB §7, P06, P12 | Never compared |
| Visitor vs Iterator | NB §8, P18 | Never compared |
| Observer vs Mediator: "who talks to whom?" | NB §9, P22 | Ch19 and ch15 relate them (pp. 265, 326, 333); ch22 never mentions Mediator; the question is the skill's |
| Command vs Memento chooser: "can you compute the inverse reliably?" | NB §10 | Built on ch20, p. 340 |
| Null Object chooser | NB §11 | Built on ch21, pp. 346–347, 351 |
| Visitor upgrade conditions (stable hierarchy, multiplying operations, compile-time completeness) | EX5 | Built on ch26, pp. 421–422, 441 |

## 3. "When not to" statements the book does not make

| Extrapolation | Where | Basis |
|---|---|---|
| A plain constructor is enough when construction is unambiguous | P04, NB §4 | Book argues only from constructor limits (p. 75) |
| A single fixed enhancement doesn't need a decorator | P10 | Composability as "crucial aspect" (p. 202) |
| A one-off group without uniform treatment doesn't need Composite | P09 | Chapter states no such case |
| No Flyweight without a measured memory problem | P12, DG §1 | Book measures (pp. 221–222) but states no rule |
| Keep the primitive when no value object is needed | P14 | Chapter states no such case |
| A direct reference or plain event suffices for one-way talk | P19, NB §9 | Chapter states no such case |
| A single variant does not justify a strategy interface | P24, EX1 | Chapter makes no over-engineering remark |
| ISP/LSP split without a pattern for throwing implementations | DG §2–3 | Ch1 remedies (pp. 15–19) applied as "no pattern needed" |

## 4. Implementation choices that differ from the book's listings

| Extrapolation | Where | Basis |
|---|---|---|
| Leaves carry no child storage | P09 | Book's own flaw note (p. 170) |
| Service-interface decorator (`IQuoteSource`) | P10 | Dynamic decorator structure (pp. 191–193) applied to a service |
| Functional decorator translated from F# to C#; logs instead of timing | P10 | Ch10, pp. 201–202 |
| Protection proxy receives the real object instead of creating it | P13 | Enables container composition (p. 229) |
| Virtual proxy uses `Lazy<T>` instead of a null check | P13 | Book's footnote on thread safety (p. 239) |
| Parser folds `+`/`-` chains left to right and reports missing brackets | P17 | Book's demo handles one operation per level and calls nesting "a must" (p. 295) |
| Undo/redo drops the redo history when a new change follows an undo | P20 | The book's listing does not; not discussed |
| Range flyweight uses invariant upper-casing | P12 | Culture handling not in the book |
| Null object singleton uses a static readonly field instead of `Lazy<T>` | P21 | Equivalent for a stateless object; book uses `Lazy` (p. 348) |
| "One instance from the composition root" form and its `ReportingModule` example | P06, DG §4 | The book's Summary says to inject from "a single location" (p. 130) but shows only the container; the no-container shape is the skill's |
| `SetValue` returns `bool` and uses `EqualityComparer<T>.Default` | P22 | Book's helper idea (p. 372) |
| All snippets use properties, `readonly` and validation where it matters | all cards | The book's examples deliberately skip these (Intro, p. xx) |
| Façade example uses an ordering domain (inventory, payment, shipping) instead of Magic Squares | P11 | Same structure as ch11 Magic Squares (pp. 206–209) |
| Strategy is injected into the context instead of being picked from an enum inside it | P24 | The book's context picks from an enum (p. 404); same composition |
| State example: the book's treasure chest becomes a door, and disallowed transitions return `null` instead of the unchanged state | P23 | Encoding Transitions with Switch Expressions (pp. 392–394) |

## 5. Implementations informed by RefactoringGuru

The book lacks a basic implementation of these forms. The code is this skill's own, written after reading the RefactoringGuru example; nothing was copied (the repository is CC BY-NC-ND 4.0).

| Form | Where | RefactoringGuru folder |
|---|---|---|
| GoF Factory Method (subclass overrides a creation step) | P04 "Beyond the book" | [FactoryMethod.Conceptual](https://github.com/RefactoringGuru/design-patterns-csharp/tree/main/FactoryMethod.Conceptual) |
| GoF Abstract Factory with one creation method per product type | P04 "Beyond the book" | [AbstractFactory.Conceptual](https://github.com/RefactoringGuru/design-patterns-csharp/tree/main/AbstractFactory.Conceptual) |
| Classic object adapter over a client-owned service interface | P07 | [Adapter.Conceptual](https://github.com/RefactoringGuru/design-patterns-csharp/tree/main/Adapter.Conceptual) |

## 6. .NET facts newer than the book or outside it

| Extrapolation | Where | Basis |
|---|---|---|
| Match `TargetFramework`, `LangVersion`, `Nullable`, conventions; never raise a pinned `LangVersion` | SK non-negotiable 4, ST §1 | The book targets .NET 6 / C# 10 (Intro, p. xx) |
| C# feature/version table | ST §3 | Language history, not the book |
| Autofac → Microsoft.Extensions.DependencyInjection mapping, incl. keyed services (.NET 8) | ST §4, P06, EX3 | The book uses Autofac only |
| MediatR licensing changed after the book | ST §5 | Not in the book; check before suggesting |
| `BinaryFormatter` obsolete and removed | ST §6, P05 | The book uses it (p. 107) |
| `WebClient` obsolete; `HttpClient` replaces it | ST §6, P11 | The book uses `WebClient` (pp. 206, 240–242) |
| C# object initializers, `init`, `required`, `with` as builder alternatives | P03 | The book does not address them |
| `IAsyncEnumerable<T>` | P18 | The book explicitly skips it (p. 306) |
