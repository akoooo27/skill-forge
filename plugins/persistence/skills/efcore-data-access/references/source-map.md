# Source map

IDs are stable citation handles. A is Gorman, B is Smith and C is Winand. All ranges below are inclusive **one-based PDF pages** in the supplied editions. See [coverage](source-coverage.md) for publication details, printed numbering, exclusions and conflicts. Section numbers refer to the book. Descriptive topic labels are paraphrased. File stems refer to this directory, except examples which means the [lab guide](../examples/README.md) and its linked implementations. Tests and decision prompts are original applications.

| ID | Chapter and section or topic | PDF | Support and limits | Used in |
|---|---|---|---|---|
| A01 | 1 · Activity 1-1, Task 2 | 49–56 | Separate startup and data projects, check actual target and migration history in the SQL Server exercise. | discovery |
| A02 | 2 · Reverse-engineered solutions and Activity 2-1 | 60–62, 75–81 | Database ownership, selecting schemas and the overwrite risk of forced regeneration. | discovery, migrations |
| A03 | 3 · Migration planning and Activity 3-1, Tasks 2–4 | 95–96, 103–116 | Baseline a verified existing schema, preserve snapshot, review both directions. Initializer versus database default. | migrations, modeling |
| A04 | 4 · Constructing a context and available methods | 140–144 | Configured options and context state, unsafe overlapping use. | discovery, writes |
| A05 | 5 · Size, value and default constraints, keys | 170–179 | Database range check versus application validation, required values, key scope and defaults. | migrations, modeling, writes, examples |
| A06 | 7 · Activities 7-1 to 7-3 | 266–267, 277–280, 285–290, 293–296 | SQL Server routines, matching keyless results and separate view DDL. | migrations, modeling, queries |
| A07 | 8 · Issue 1, prefetching and iteration. 9 · Database projection | 300–307, 334–335 | Navigation round trips, limiting columns in SQL rather than after materialization. | queries, examples |
| A09 | 14 · Named query filters | 504–510 | EF10 selective bypass. Tenant incident motivates it, actual example toggles status filters. | discovery, queries, examples |
| A10 | 14 · Bulk updates/deletes | 510–513 | EF7+ direct commands bypass SaveChanges and its interceptors. Check stale state, transaction participation and relationships. | discovery, writes, examples |
| A11 | 14 · Improved JSON column support | 513–519 | Owned JSON in SQL Server, moving legacy data and querying members. Provider-specific. | modeling |
| A12 | 14 · Raw SQL projection to DTOs | 519–521 | EF8+ unmapped results require matching columns. | discovery, queries |
| A13 | 14 · LINQ enhancements | 525–529 | EF10 outer join syntax can give identical SQL. List translation shown on SQL Server. | queries |
| A14 | 14 · Inheritance mapping | 529–536 | TPH, TPT, TPC trade-offs and key coordination. Disputed TPT chronology. | modeling |
| A15 | Appendix A · Software and tools. Appendix B · Migrations | 538–542, 545–548 | Project inputs and CLI operations, templates subject to project tooling. | discovery, migrations |
| A16 | 4 · Activity 4-1, audit override. 6 · Activity 6-1. 14 · Interceptors | 161–167, 232–238, 247–255, 498–504 | Tracked audit scope, Find and related data, detached default-key insertion, UpdateRange, sync and async hooks. | writes, examples |
| A17 | 11 · Built-in repository through In General, Rely on EF | 398–402 | DbSet and unit of work, full save scope, long transactions, untracked effects. Retry wording disputed. | architecture, conflicts, examples |
| A18 | 13 · Database deployment strategies | 468–472 | Compatible rollout, nullable stage, preserving data, history-aware scripts and drift. Verify actual results. | migrations, examples |
| A19 | 14 · Default constraint naming | 521–525 | EF10 SQL Server global naming may cause broad migration changes. | migrations |
| A20 | 12 · Testing approaches and Activity 12-2 | 428–429, 445–451 | Mock interaction versus migrated container database and isolated tests. | verification |
| B01 | Preface and 1 §§1.3, 1.9–1.10 | 26, 42–43, 51–59 | EF Core 5 scope, EF6 distinctions and model pipeline. | discovery |
| B02 | 2 §§2.3–2.4 | 74–82 | Execution triggers and eager, explicit, projection and lazy loading alternatives. | queries |
| B03 | 2 §§2.5–2.6, 2.8–2.9 | 83–88, 90–96 | Generation-sensitive client evaluation, composable query objects and paging. | architecture, discovery, queries |
| B04 | 3 §§3.1–3.5 | 98–128 | Entity state, connected versus disconnected edits, changing links and deletion. | modeling, writes |
| B05 | 5 §§5.3.3–5.4 | 165–170 | DI scope versus component lifetime and context factory. | conflicts, discovery, writes |
| B06 | 5 §§5.10–5.11 | 187–194 | Async scalability, distinct contexts for independent concurrent operations. | discovery, writes |
| B07 | 6 §§6.1.1–6.1.2 | 196–199 | Fixup, duplicated references and no-tracking identity resolution. | queries |
| B08 | 6 §§6.1.4–6.1.6 | 201–208 | EF5 split loading, sibling multiplication, unloaded data and context-bound filters. Excludes isolation and cross-command consistency. | discovery, queries, examples |
| B09 | 6 §6.1.7 | 208–209 | GroupBy followed by projected aggregate, subject to translation. | queries |
| B10 | 7 §§7.1, 7.3–7.7, 7.16 | 228–229, 232–240, 254–256 | Configuration order, explicit mapping, type, size and optionality. | discovery, migrations, modeling |
| B11 | 7 §§7.8–7.9, 7.11, 7.13–7.15 | 240–244, 245–254 | Conversions, identity, read-only shapes, store naming, provider switches, shadow and backing fields. | architecture, discovery, modeling |
| B12 | 7 §7.10 | 244–245 | Unique and filtered indexes including SQL Server nullable-column convention. | conflicts, migrations, modeling, writes, examples |
| B13 | 8 §§8.1–8.4 | 263–270 | Principal, dependent, navigation pairing, FK discovery and nullability. | discovery, modeling, writes |
| B14 | 8 §§8.6–8.7 | 272–281 | Explicit sides, one-to-one, collections and many-to-many join data. | modeling, examples |
| B15 | 8 §§8.8.1–8.8.3 | 281–287 | Loaded versus store delete actions, required links and alternate principal keys. | discovery, modeling, writes |
| B16 | 8 §§8.9.1–8.9.3 | 288–299 | Owned values, optional materialization, TPH and EF5 TPT example. | modeling |
| B17 | 9 §§9.2–9.4 | 305–315 | Model versus snapshot, migration history, data-loss hazards, seed keys. | discovery, migrations, examples |
| B18 | 9 §§9.5, 9.6.3, 9.7 | 316–322, 327–331 | Rename versus drop/add, custom SQL, provider alternatives, schema checks and scaffolding. | migrations, examples |
| B19 | 9 §§9.8–9.9 | 331–340 | Deployment choice, generated scripts and compatible changes during service. | migrations, examples |
| B20 | 10 §§10.2–10.3, 10.5 | 349–355, 356–359 | Generated defaults and computed values, application-supplied keys and readback. | migrations, modeling |
| B21 | 10 §§10.6.1–10.6.2 | 359–367 | Original-value predicate, zero matches and database-specific row tokens. | conflicts, writes, examples |
| B22 | 10 §§10.6.3–10.6.4 | 367–374 | Three values, deletion, explicit resolution and disconnected OriginalValue. | conflicts, writes, examples |
| B23 | 4 §§4.4.5–4.4.8, 4.7.1–4.7.3 | 142–147, 151–159 | Caller-controlled saving, validation, single-save atomicity and explicit transaction for several stages. No replay receipt design. | architecture, conflicts, migrations, writes, examples |
| B24 | 11 §§11.2–11.3.3 | 377–382 | Snapshot comparison, entry states, add/remove and selective writes. | migrations, writes, examples |
| B25 | 11 §§11.3.4–11.3.5, 11.4.1–11.4.2 | 382–383, 385–392 | Broad Update, Attach assumptions, detection and measured tracking cost. | writes, examples |
| B26 | 11 §§11.3.6–11.3.7 | 383–385 | Explicit state versus traversal of a disconnected graph. | writes |
| B27 | 11 §11.5 | 399–404 | SQL parameter binding, direct execution and stale entities. | conflicts, queries, writes |
| B28 | 11 §§11.8–11.8.1 | 409–411 | SQL Server execution strategy owns transaction replay. Captured mutable state can repeat. No uncertain-commit recovery protocol. | architecture, conflicts, discovery, examples |
| B29 | 12 §§12.3–12.6.1 | 421–423, 430–437 | Domain and integration handler timing, failures and transactional work. | architecture, conflicts |
| B30 | 13 §§13.4–13.5 | 447–464 | Domain behavior, value objects, grouping and access methods. | architecture, modeling |
| B31 | 13 §§13.6–13.8 | 464–472 | Encapsulation overhead, alternatives and architectural trade-offs. | architecture |
| B32 | 14 §§14.1–14.2 | 475–482 | Choose a user-facing bottleneck, identify commands and examine SQL and plans. | discovery, performance, examples |
| B33 | 14 §§14.4–14.6 | 483–494 | Projection, round trips, client work, excess saves and broad updates. | performance, queries, writes |
| B34 | 15 §§15.1–15.6 (selected) | 500–510, 516–518, 524–525 | LINQ, SQL, caching and update contention in a specific workload. | architecture, conflicts, performance, queries |
| B35 | 16 §§16.3–16.4, 16.8 | 531–541, 558–560 | Separate Cosmos read store, synchronization and provider differences. | architecture |
| B36 | 17 §§17.2–17.4, start of §17.5, §17.7 | 566–572, 582–584 | Substitute limits and production-type database choice. | queries, verification |
| B37 | 17 §§17.5–17.6 | 572–582 | Isolation and open SQLite connection for an in-memory relational database. | verification |
| B38 | 17 §§17.9–17.11 | 587–595 | Seeding, tracker interference and command capture. | discovery, queries, verification, writes |
| B39 | Appendix A §§A.2–A.3 | 601–604 | Deferred IQueryable composition and translation. | architecture, queries |
| C01 | 1 · Leaf nodes, search tree and slow indexes I | 12–18 | Traversal, scanned leaves and row fetches in a B-tree. | discovery, performance |
| C02 | 2 · Concatenated indexes and slow indexes II | 22–33 | Leading key order serves different query families differently. | performance |
| C03 | 2 · Parameterized queries and smart logic | 42–48, 82–86 | Bound values, skew, reuse trade-offs and optional search conditions. | discovery, performance, queries |
| C04 | 2 · Greater, less and BETWEEN | 49–54 | Equality prefix and range boundaries versus residual index checks. | performance, examples |
| C05 | 2 · Functions, LIKE filters and obfuscated conditions | 34–38, 55–58, 72–79 | Expression and type matching, prefix limits and half-open dates. | performance |
| C06 | 2 · Partial indexes and date types | 61–62, 72–77 | Subset eligibility, vendor limits and bare-column bounds. | performance |
| C07 | 3 · Volume, load, response time and throughput | 90–100 | Growth and concurrent load can expose work hidden in a small sample. | performance, examples |
| C08 | 4 · Nested loops, hash join, sort merge | 102–119 | Repeated probes, larger inputs, memory and sorting costs. | performance |
| C09 | 5 · Intentional filters and index-only scan | 122–131 | Avoiding table fetches, coverage and projection trade-offs. | performance |
| C11 | 6 · ORDER BY, directions and GROUP BY | 140–151 | Ordered access, mixed directions, nulls and grouping strategies. | performance, queries, examples |
| C12 | 7 · Top-N and paging through results | 153–165 | Early stop, offset cost, deterministic tuples, seek limits and provider variation. | performance, queries, examples |
| C14 | 8 · Insert, delete and update | 169–174 | Index maintenance, redundant structures and changed columns. | performance, writes, examples |
| C15 | Appendix A · Oracle Database | 176–181 | Operation IDs, access and filter details. | discovery, performance |
| C16 | Appendix A · PostgreSQL | 182–189 | Prepared plans, execution with ANALYZE and ambiguous Index Cond. | discovery, performance |
| C17 | Appendix A · SQL Server | 190–197 | Graphical details, seek bounds versus residual predicates. | discovery, performance |
| C18 | Appendix A · MySQL | 198–202 | Access types, Extra and covering versus range access. | discovery, performance |
