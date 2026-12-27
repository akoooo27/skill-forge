# Edition and coverage inventory

Only the three supplied editions supply technical guidance. The workflows, scenario requirements, C# implementations, test designs and grading rules are original. The [source map](source-map.md) indexes decision evidence. The [provider matrix](../examples/providers.md) records experiments, including engine-specific SQL. No external links or downloadable companion code are needed.

All physical pages were indexed separately, preserving the section hierarchy from PDF outlines. The ranges below are inclusive. No incomplete main chapter was apparent from contents, boundaries and page inspection. Layout extraction flattens plan columns, diagrams and some code, and introduces broken words. Rendered samples were checked. No inference rests on a garbled code token or an unverified diagram cell.

## A · Brian Gorman

*Practical Entity Framework Core 10: Database Access for Enterprise Applications*, third edition, Apress, ©2025. Electronic ISBN 979-8-8688-2123-3. 567 PDF pages. Title and publication data at PDF 1–3, scope at 22. EF10 emphasis, earlier versions distinguished in chapter 14. Primarily SQL Server and Azure SQL. Contents 5–16, author and acknowledgments 17–20, part leaves 21, 136, 328 and 459. Printed pagination skips some blanks. Use the chapter-specific ranges below. Activities, listings, schema diagrams and result screenshots inform the decisions. Setup walkthroughs are excluded.

| Chapter | PDF | Printed | Use or exclusion |
|---|---|---|---|
| 1 Introduction | 22–58 | 3–39 | Project and context selection |
| 2 Existing database | 59–86 | 41–68 | Reverse engineering and overwrite hazards |
| 3 Code first | 87–135 | 69–117 | Ownership, baseline and review |
| 4 Models and context | 137–168 | 121–152 | Lifetime, audit hooks |
| 5 Constraints and relationships | 169–221 | 153–205 | Enforceable invariants |
| 6 CRUD | 222–259 | 207–244 | Find, detached updates, generated keys |
| 7 Procedures, views and functions | 260–297 | 245–282 | Query shape and object deployment |
| 8 Sorting, filtering, paging | 298–327 | 283–312 | Lazy loading and premature materialization |
| 9 Efficient LINQ | 329–347 | 315–333 | Projection versus mapping in memory |
| 10 Encryption | 348–395 | 335–382 | Excluded SQL Server key administration and encryption walkthroughs from this relational workflow |
| 11 Repository and unit of work | 396–425 | 383–412 | Scope, cost and conflicting retry language |
| 12 Testing | 426–458 | 413–445 | Real integration versus mocks |
| 13 Deployment | 460–496 | 449–485 | Compatible schema stages, drift. Cloud provisioning excluded |
| 14 EF7–10 features | 497–537 | 487–527 | Filters, direct writes, JSON, SQL DTOs, naming, joins, inheritance |
| Appendix A | 538–543 | 529–534 | Tooling and project inputs. External resources excluded |
| Appendix B | 544–553 | 535–544 | Migration and scaffold commands. General Git omitted |
| Index | 554–567 | 545–558 | Retrieval only |

## B · Jon P Smith

*Entity Framework Core in Action*, second edition, Manning Publications Co., ©2021. ISBN 9781617298363. 626 PDF pages. Title and imprint 5–6, EF Core 5.0 scope 26. SQL Server, SQLite, Cosmos DB and provider comparisons. For Arabic pagination through the index subtract 36 from PDF page. Front matter 1–36, part introductions 37–38, 225–226 and 415–416, blank 414, promotional back matter 624–626. Figures, command listings, comparison tables and worked application tests illustrate mechanisms. Book-specific libraries and setup exercises are excluded.

| Chapter | PDF | Contribution |
|---|---|---|
| 1 Introduction | 39–62 | EF6 distinctions |
| 2 Queries | 63–96 | Composition, loading and evaluation |
| 3 Changes | 97–129 | State and relationship edits |
| 4 Business logic | 130–160 | Validation and multi-save transactions |
| 5 ASP.NET Core | 161–194 | Scope, parallel tasks and async |
| 6 Reading and writing | 195–224 | Identity, filters and split queries |
| 7 Properties | 227–261 | Conventions, conversions and fields |
| 8 Relationships | 262–303 | Keys, cascades, owned types, inheritance |
| 9 Migrations | 304–341 | Snapshot, rename and staged deployment |
| 10 Advanced configuration | 342–375 | Generated values and conflict resolution |
| 11 DbContext | 376–413 | Graph state, direct SQL and execution strategy |
| 12 Events | 417–440 | Handler timing and failure |
| 13 Domain design | 441–473 | Encapsulation costs |
| 14 Performance | 474–498 | Measurement and round trips |
| 15 Query tuning | 499–527 | Alternatives and stale cached calculations |
| 16 Other stores | 528–560 | CQRS trade-offs. Cosmos operations excluded |
| 17 Testing | 561–596 | Test stores, setup interference and command logs |
| Appendix A LINQ | 597–604 | Query execution and translation |
| Index | 605–623 | Retrieval only |

## C · Markus Winand

*SQL Performance Explained*, English edition, published by Markus Winand, Vienna. Copyright 2012, imprint dated 2014-08-26. No ordinal edition established. ISBN 978-3-9503078-2-5. 207 PDF pages. Front matter 1–10 including imprint 4 and B-tree scope 9. Subtract 10 for printed Arabic pages through the index. The figures, SQL examples, optimizer plans and performance charts are historical, largely Oracle terminology with MySQL, PostgreSQL and SQL Server comparisons. No EF version is established here. Historical support tables and timings are excluded as current product claims.

| Chapter | PDF | Contribution |
|---|---|---|
| 1 Index anatomy | 11–18 | Tree versus leaf and table work |
| 2 WHERE | 19–88 | Key order, expressions, parameters, ranges and filters |
| 3 Scalability | 89–100 | Volume versus load |
| 4 Joins | 101–120 | Repeated lookups and alternatives |
| 5 Clustering | 121–138 | Covering access and residual costs |
| 6 Sorting and grouping | 139–152 | Ordered access and aggregation |
| 7 Partial results | 153–168 | Limits, offset and continuation |
| 8 Data modification | 169–174 | Index maintenance |
| Appendix A Plans | 175–202 | Oracle 176–181, PostgreSQL 182–189, SQL Server 190–197, MySQL 198–202 |
| Index and back matter | 203–207 | Retrieval only, index ends at 205 |

## Cross-book decisions and gaps

- **Conflicts.** A17 (PDF 400) speaks broadly of retries. B21–B22 demonstrate explicit detection and application resolution. B28 treats transient replay separately. Require evidence of a configured strategy and a business rule. The lab's stale writer raised a conflict.
- **Version tension.** B16 (PDF 297) describes TPT in EF5. A14 (PDF 529) dates its return to EF6 in the Core line. Preserve the discrepancy. Do not infer support from the disputed date. Use A for its explicit EF10 examples.
- **Different layers.** A07 and B33 reduce transfer and round trips. C04 and C09 ask how much work remains inside the engine. B03's offset paging and C12's seek method serve different navigation needs. A20's mocks can check service interactions while B36's provider tests address translation and persistence.
- **Boundaries.** The sources do not supply a complete modern complex-type or provider feature matrix, production isolation recipes, a general uncertain-commit protocol, a SQLite plan reference or a full EF10 release inventory. Do not turn historical limits into current restrictions. Verify the project or leave the claim open.
- **Deployment evidence.** A03 (PDF 112) draws a stronger inference from an empty migration than B17 supports. Compare the live schema separately. A18 (PDF 470–472) discusses manual history changes after failure. A recorded step alone establishes neither live schema nor copied values.
- **Direct writes.** A10 (PDF 511) describes a standalone command in broad terms. Distinguish save hooks from command interception (A16, PDF 499–500). Verify transaction enlistment rather than inferring behavior inside an explicit transaction from that example.
- **Graph state.** B25 (PDF 382–383) gives inconsistent descriptions of generated-key relationship states. Avoid a universal graph-state table. Check actual entry states against the key strategy and commands before committing.
- **Replay.** B28 (PDF 411) reuses a context in listing 11.26 but warns about mutable state outside the attempt. The lab's rollback comparison tests tracked state. It does not exercise SQL Server transient retries or establish that listing as safe for every workload.
