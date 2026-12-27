# Source map

IDs identify narrow principles. PDF ranges count the cover as page 1, inclusive. Search by chapter and heading in another edition. See [scope and qualifications](beyond-the-books.md) before attributing a decision.

- **K** — Vlad Khononov, *Learning Domain-Driven Design*, O’Reilly, first edition, October 2021, first release 2021-10-08 (PDF 5–6). 340 PDF pages, 16 chapters and two appendices. Chapter 1 starts at PDF 29, printed 3.
- **N** — Dmitri Nesteruk, *Design Patterns in .NET 6*, Apress, third edition, 2022 (PDF 2–3). 469 PDF pages and 26 chapters. Chapter 1 starts at PDF 22, printed 3. Some unnumbered leaves are absent, so offsets vary. The contents have damaged extraction characters. The locators use the body pages.

| ID | Ch | Section | PDF | Supported principle | Guide |
|---|---|---|---|---|---|
| K1 | 1 | Types of Subdomains / Subdomains as coherent use cases | 30–34, 38 | Distinguish competitive, generic and supporting work and group related use cases | [Strategy](strategy.md) |
| K2 | 1 | Who Are the Domain Experts? | 43–44 | Locate people with firsthand business knowledge | [Discovery](discovery.md) |
| K3 | 2 | Knowledge Discovery / Scenarios / Consistency / Effective Modeling | 48, 51–54 | Learn collaboratively, express scenarios precisely and model for a purpose | [Discovery](discovery.md) |
| K4 | 12 | The EventStorming Process | 213–220 | Progress from events and timelines to commands, policies and candidate boundaries | [Discovery](discovery.md) |
| K5 | 3 | What Is a Bounded Context? / Bounded Contexts Versus Subdomains / Ownership Boundaries | 61–68 | Choose the scope of a model and assign team ownership separately from identifying business capabilities | [Strategy](strategy.md) |
| K6 | 14 | Domain-Driven Design and Microservices’ Boundaries | 251–253 | A bounded context can be broader than a microservice | [Strategy](strategy.md) |
| K7 | 4 | Cooperation / Customer–Supplier / Separate Ways / Context Map | 76–84 | Map collaboration, direction of dependence and options for conforming or translating | [Strategy](strategy.md) |
| K8 | 10 | Bounded Contexts | 186–187 | Begin wider under uncertainty around core capabilities and refine as knowledge improves | [Strategy](strategy.md) |
| K9 | 5 | Transaction Script / Active Record | 89–98 | Simple procedures still require failure handling. Active Record encapsulates data mapping | [Choices](choices.md) |
| K10 | 10 | Business Logic Implementation Patterns / Architectural Patterns | 187–189 | Compare rule and data complexity. Money, audit and deep analysis favor event sourcing in the author's heuristic | [Choices](choices.md) |
| K11 | 7 | Event Store / Event-Sourced Domain Model / Disadvantages | 133–138 | Append by expected version, derive state from history and plan for evolution and complexity | [Choices](choices.md) |
| K12 | 6 | Value object / Entities | 103–110 | Value semantics and immutable behavior differ from continuity of identity | [Modeling](modeling.md) |
| K13 | 6 | Aggregates / Transaction boundary / The aggregate root | 110–117 | Protect state through commands, check versions and commit one aggregate instance per transaction | [Entry](../SKILL.md), [Modeling](modeling.md), [Consistency](consistency.md) |
| K14 | 6 | Domain services | 118–119 | Stateless business calculations can read across boundaries without relaxing write restrictions | [Modeling](modeling.md) |
| K15 | 8 | Service layer | 147–150 | Coordinate application operations and avoid pass-through layers | [Modeling](modeling.md) |
| K16 | 6 | Domain events | 117–118 | Name significant past facts in the domain language | [Consistency](consistency.md) |
| K17 | 9 | Integrating Aggregates / Outbox | 169–173 | Commit outgoing facts with state, relay and anticipate duplicate delivery | [Consistency](consistency.md) |
| K18 | 9 | Saga / Consistency / Process Manager | 173–180 | Coordinate eventual steps, compensation and explicit process decisions | [Consistency](consistency.md) |
| K19 | 11 | Active Record to Domain Model / Aggregates | 200–201, 208 | Move behavior incrementally and reconsider the smallest consistent unit | [Change](change.md) |
| K20 | 13 | Strategic Analysis / Tactical Modernization | 228–233 | Investigate current design and prioritize painful mismatches | [Change](change.md) |
| K21 | 11 | Generating Past Transitions / Modeling Migration Events | 202–203 | Reconstructed histories have gaps. Model the migration explicitly | [Change](change.md) |
| N1 | 4 | Factory Method | 92–93 | Named construction methods can distinguish similar inputs | [Modeling](modeling.md) |
| N2 | 14 | Two-Dimensional Point / Percentage Value | 265–268 | Typed quantities can carry meaningful behavior and equality | [Modeling](modeling.md) |
| N3 | 23 | State-Driven State Transitions / Enum-Based State Machine | 390–394 | Centralize transitions and consider enums where individual state objects add little | [.NET](stacks/dotnet.md) |
