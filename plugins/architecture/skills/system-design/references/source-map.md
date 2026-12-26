# Source map

Each ID maps a paraphrased concept to the supplied copy. Numbers are **one-based PDF pages**, inclusive, counting the cover as page 1. These files have reflowed layouts, no original folios and no PDF page-label dictionaries. A printed-page conversion cannot be verified. Use chapter and heading across editions. IDs are lookup keys, not chapter numbers.

- **BM** — Sam Newman, *Building Microservices: Designing Fine-Grained Systems*, second edition, O’Reilly, August 2021. Title and imprint on PDF 2–3. The 754-page file has a navigable outline and 16 chapters.
- **SI** — Alex Xu, *System Design Interview: An Insider’s Guide*, second edition. Cover, author and contents on PDF 1–3. The 269-page file is named as Volume 2, but the cover specifies Second Edition. This map covers the supplied text only. Chapter 16 is further reading.
- **FA** — Mark Richards and Neal Ford, *Fundamentals of Software Architecture: An Engineering Approach*, O’Reilly, 2020. Cover and contents on PDF 1–2. No numbered edition statement visible. The 265-page file contains chapter bodies 1–18, 20 and 24. Chapters 19 and 21–23 appear in the contents and questions only. PDF 81 and 251 each span two chapters. No template here is attributed to missing material.

See [beyond the books](beyond-the-books.md) for qualifications, corrections and procedures. The mapped concept is narrower than the advice around it.

| ID | Ch | Section or subsection | PDF | Direct support | Used in |
|---|---|---|---|---|---|
| FA1 | 1 | Laws of Software Architecture | 17–18 | Preserve why a structure was chosen | [styles](styles.md) |
| FA2 | 2 | Analyzing Trade-Offs | 26–29 | Compare topics and dedicated queues by how subscribers change | [boundaries](boundaries.md) |
| FA3 | 3 | Cohesion / Connascence Properties | 33–34, 43–44 | Related behavior and locality of dependencies | [boundaries](boundaries.md) |
| FA4 | 4 | Trade-Offs and Least Worst Architecture | 54 | Prioritize competing qualities and allow iteration | [requirements](requirements.md) |
| FA5 | 5 | Extracting Architecture Characteristics from Domain Concerns / Implicit Characteristics | 55–57, 62–63 | Derive unstated structural drivers from the domain | [requirements](requirements.md) |
| FA6 | 6 | Operational Measures / Fitness Functions | 64–65, 68–70 | Explore outliers and objectively check qualities | [operations](operations.md), [requirements](requirements.md) |
| FA7 | 7 | Architectural Quanta and Granularity | 76–77 | Include data and synchronous dependencies in operational scope | [styles](styles.md) |
| FA8 | 8 | Architecture Partitioning / Component Identification Flow | 84–86, 89–91 | Test technical and domain splits against responsibilities | [boundaries](boundaries.md) |
| FA9 | 9 | The Network Is Reliable / Latency Is Zero | 102–103 | Remote hops introduce failure and latency | [styles](styles.md) |
| FA10 | 10 | Layers of Isolation / Other Considerations | 110–113 | Isolation versus pass-through layers | [styles](styles.md) |
| FA11 | 11 | Topology | 116–117 | Filters connected by pipes | [styles](styles.md) |
| FA12 | 12 | Plug-In Components / Contracts | 125–129 | Specialize behavior behind core contracts | [styles](styles.md) |
| FA13 | 13 | Topology / Database Partitioning | 133–135, 139–141 | Coarse services with shared storage and schema dependencies | [boundaries](boundaries.md), [styles](styles.md) |
| FA14 | 14 | Broker Topology / Mediator Topology | 149–154, 163 | Independent reactions versus workflow control | [boundaries](boundaries.md), [styles](styles.md) |
| FA14b | 14 | Preventing Data Loss | 168–170 | Delivery failure points and acknowledgments | [data](data.md) |
| FA15 | 15 | Data Collisions | 188–190 | Delayed replication permits conflicting cache updates | [data](data.md) |
| FA16 | 16 | Reuse…and Coupling | 202–204 | Reuse spreads dependency costs | [styles](styles.md) |
| FA17 | 17 | Granularity / Data Isolation / Transactions and Sagas | 210–211, 220–222 | Revisit boundaries before coordinating transactions | [data](data.md), [styles](styles.md) |
| FA18 | 18 | Decision Criteria / Modular Monolith | 227–230 | Evaluate structure, organizational fit and sync cost together | [boundaries](boundaries.md), [styles](styles.md) |
| FA20 | 20 | Risk Matrix / Risk Storming | 236–237, 239–246 | Assess impact and likelihood, weigh mitigation costs | [resilience](resilience.md), [review](review.md) |
| BM1 | 1 | The Modular Monolith / The Distributed Monolith / Whom They Might Not Work For | 34–37, 52–55 | Modularity, coordinated releases and suitability | [styles](styles.md) |
| BM2 | 1 | Independent Deployability / Owning Their Own State | 21–26 | Release autonomy, domain scope and state | [styles](styles.md) |
| BM3 | 2 | Cohesion / Pass-Through Coupling | 60–62, 66–70 | Change propagation through intermediaries | [boundaries](boundaries.md) |
| BM4 | 2 | Common Coupling / Content Coupling | 70–77 | Shared mutable data obscures rule ownership | [boundaries](boundaries.md), [data](data.md) |
| BM5 | 2 | Aggregate / Bounded Context | 79–86 | Contextual models and rule boundaries | [boundaries](boundaries.md) |
| BM6 | 3 | Have a Goal / What to Split First? | 101–107 | Incremental decomposition against a goal | [migration](migration.md) |
| BM7 | 3 | Code First / Data First / Strangler Fig Pattern / Parallel Run | 108–112 | Sequence extraction and compare old with new | [migration](migration.md) |
| BM8 | 3 | Data Decomposition Concerns / Reporting Database | 112–120 | Account for integrity, transactions and reporting | [migration](migration.md) |
| BM9 | 4 | Synchronous Blocking / Asynchronous Nonblocking / Request-Response Communication | 128–136, 140–145 | Distinguish timing from interaction style | [boundaries](boundaries.md) |
| BM10 | 4 | Communication Through Common Data | 136–140 | Integrate through a published dataset | [boundaries](boundaries.md) |
| BM11 | 4 | Event-Driven Communication | 145–154 | Published facts and payload trade-offs | [boundaries](boundaries.md), [styles](styles.md) |
| BM13 | 5 | Structural Versus Semantic Contract Breakages / Handling Change Between Microservices / Managing Breaking Changes | 183–198 | Protect meaning and support coexistence | [boundaries](boundaries.md) |
| BM15 | 6 | Database Transactions / Saga Failure Modes | 223–231, 233–240 | Local atomicity versus coordination and compensation | [data](data.md) |
| BM16 | 6 | Implementing Sagas | 240–247 | Central control versus distributed workflow visibility | [boundaries](boundaries.md) |
| BM17 | 7 | Mapping Source Code and Builds to Microservices | 260–275 | Build coupling and repository choices | [migration](migration.md) |
| BM19 | 8 | Separating Deployment from Release / Canary Release / Parallel Run | 342–346 | Limit release exposure and compare behavior | [migration](migration.md), [operations](operations.md) |
| BM20 | 9 | Test Scope / Contract Tests and Consumer-Driven Contracts | 352–358, 369–373 | Choose the scope of assurance | [review](review.md) |
| BM21 | 9 | Making Testing in Production Safe / Performance Tests / Robustness Tests | 376–382 | Exercise performance and disruption safely | [resilience](resilience.md) |
| BM22 | 10 | Log Aggregation / Metrics Aggregation / Distributed Tracing | 393–410 | Connect evidence across processes | [operations](operations.md) |
| BM23 | 10 | Are We Doing OK? / Alerting / Semantic Monitoring | 410–419 | Focus monitoring on meaningful outcomes | [operations](operations.md) |
| BM24 | 11 | Principle of Least Privilege / Credentials / Fine-Grained Authorization | 433–435, 441–448, 470–474 | Restrict authority and locate access decisions | [operations](operations.md) |
| BM25 | 12 | Degrading Functionality / Stability Patterns / Idempotency | 489–505 | Contain outages and make retries safe | [data](data.md), [resilience](resilience.md) |
| BM26 | 12 | CAP Theorem / Game Days | 506–515 | Partition choices and rehearsal | [resilience](resilience.md) |
| BM27 | 13 | The Four Axes of Scaling / Start Small | 520–539 | Consider scaling up, duplicating, partitioning and splitting work | [scaling](scaling.md) |
| BM28 | 13 | Where to Cache / Invalidation / Freshness Versus Optimization | 541–555 | Place caches against freshness requirements | [data](data.md) |
| BM29 | 14 | Ownership Models / Page-Based Decomposition | 562–570, 575–577 | Trade UI coordination against ownership | [boundaries](boundaries.md) |
| BM31 | 15 | Strong Versus Collective Ownership | 612–617 | Match responsibilities to teams | [boundaries](boundaries.md) |
| BM32 | 15 | Delivery Bottlenecks / Change Reviews | 624–627, 631–634 | Remove contribution bottlenecks | [boundaries](boundaries.md), [migration](migration.md) |
| BM33 | 16 | Guiding an Evolutionary Architecture | 659–660 | Use fitness evidence to detect drift | [migration](migration.md) |
| SI1 | 1 | Vertical scaling vs horizontal scaling / Stateless web tier | 9–10, 20–22 | Replicate work without binding sessions to hosts | [scaling](scaling.md) |
| SI2 | 1 | Considerations for using cache | 15–16 | Expiration, consistency and cache failure | [data](data.md) |
| SI3 | 1 | Data centers | 23–24 | Routing and synchronization across sites | [resilience](resilience.md) |
| SI4 | 1 | Message queue | 25–26 | Buffer work between producers and consumers | [boundaries](boundaries.md) |
| SI5 | 1 | Database scaling | 28–32 | Sharding, hotspots and resharding | [capacity](capacity.md) |
| SI6 | 2 | Power of two / Estimate Twitter QPS and storage requirements / Tips | 35, 39–40 | Estimate demand and retained bytes with units | [capacity](capacity.md) |
| SI7 | 3 | Understand the problem and establish design scope / Design deep dive | 43–44, 46–49 | Clarify the problem before selecting details | [requirements](requirements.md) |
| SI8 | 4 | Algorithms for rate limiting | 54–62 | Trade bursts against pacing and window behavior | [resilience](resilience.md) |
| SI9 | 4 | Exceeding the rate limit / Rate limiter in a distributed environment | 64–68 | Quota feedback, races and coordination | [resilience](resilience.md) |
| SI10 | 5 | Consistent hashing / Virtual nodes | 75–82 | Restrict key movement and improve distribution | [scaling](scaling.md) |
| SI11 | 6 | Real-world distributed systems / Consistency / Consistency models | 91–92, 95–96 | Partition trade-offs and configurable replica overlap, qualified in data | [data](data.md) |
| SI14 | 7 | Twitter snowflake approach / Timestamp / Sequence number | 114–117 | Sortable identifiers have time and coordination assumptions | [data](data.md) |
| SI15 | 8 | Back of the envelope estimation | 120 | URL volume and retention inputs, corrected separately | [beyond-the-books](beyond-the-books.md) |
| SI17 | 9 | Politeness / Priority | 141–144 | Pace work by destination while scheduling priority | [scaling](scaling.md) |
| SI18 | 10 | Reliability | 160 | Duplicate notifications despite persistence and retry | [data](data.md) |
| SI19 | 11 | Fanout service | 172–174 | Precompute or pull depending on audience and activity | [scaling](scaling.md) |
| SI20 | 12 | Storage / Message synchronization across multiple devices | 186–188, 191–192 | Separate connection and history synchronization concerns | [scaling](scaling.md) |
| SI22 | 13 | Cache top search queries at each node / Data gathering service | 209–212 | Trade precomputed ranking cost against query speed | [scaling](scaling.md) |
| SI23 | 14 | Video uploading flow / Video streaming flow | 223–228 | Separate upload, processing and content delivery | [scaling](scaling.md) |
| SI24 | 14 | Back of the envelope estimation | 221–222 | Calculate delivery volume and cost from viewing | [capacity](capacity.md) |
| SI25 | 15 | High-level design / Block servers / Metadata database | 252–253, 255–257 | Separate content bytes from version metadata | [scaling](scaling.md) |
