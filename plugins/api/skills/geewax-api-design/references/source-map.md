# Source map

Every rule this skill attributes to JJ Geewax, *API Design Patterns* (Manning, 2021), with chapter, section and **printed** page.

Pages were read from the book's own page labels. In the body of the book, printed page = PDF page − 35.

The rules are paraphrased. The repo is public, so no long passages are quoted.

Abbreviations in "Used in":
- **L** lens.md
- **M** patterns/methods.md
- **R** patterns/relationships.md
- **C** patterns/collections.md
- **S** patterns/safety.md
- **X** compatibility.md
- **K** clients-and-conventions.md
- **O** output-formats.md
- **D** stacks/dotnet.md
- **E** examples
- **SK** SKILL.md

## Part 1 — Introduction (ch1–2)

| Principle | § | Page | Used in |
|---|---|---|---|
| A good API is operational: it does what users need, within non-functional limits | 1.4.1 | 9 | L |
| A good API is expressive; workarounds signal a missing method | 1.4.2 | 9–10 | L |
| Simple ≠ fewer methods; "common case awesome, advanced case possible" | 1.4.3 | 10–12 | L |
| Predictable: repeated patterns and names; users guess from what they know | 1.4.4 | 12 | L, K, SK |
| APIs are rigid; public plus rigid is the hardest to change (Table 2.2) | 2.2 | 17–18 | L, X, K, SK |
| Renaming a field breaks code written before the change | 2.2 | 17 | X |
| Pattern anatomy: Motivation and Trade-offs sections | 2.3.2, 2.3.5 | 19–21 | L |
| Adding pagination later breaks clients; start with the pattern (book's cross-reference says ch26, actually ch21) | 2.4.2 | 25 | L, C, X, K |

## Part 2 — Design principles (ch3–5)

| Principle | § | Page | Used in |
|---|---|---|---|
| Names should be expressive, simple, predictable | 3.2 | 34–36 | L |
| Use American English | 3.3.1 | 37 | L |
| Methods use the imperative mood; question-style names mislead | 3.3.2 | 38 | L |
| Prepositions in names are a smell | 3.3.2; Summary | 38–39; 46 | L |
| Collections are plural; don't derive plurals mechanically | 3.3.2 | 39–40 | L |
| Pick one case convention and stick to it | 3.3.3 | 40 | L |
| Context shapes a name's meaning | 3.4 | 41 | L |
| Put units in primitive names or use richer types | 3.5; Summary | 41–43; 46 | L |
| `maxPageSize` vs `pageSize` case study | 3.6 | 44 | L |
| Store relationships only when they give important functionality | 4.2.1; Summary | 54–55; 64 | L |
| Reference vs in-line is a judgment call: optimize for the common case | 4.2.2 | 55–57 | L |
| Hierarchy when actions cascade and access is inherited | 4.2.3 | 57–58 | L |
| A child has a single parent | 4.2.3 | 58 | L |
| Anti-pattern: resources for everything | 4.3.1 | 59–61 | L |
| Anti-pattern: deep hierarchies | 4.3.2 | 61–63 | L |
| Anti-pattern: in-line everything | 4.3.3 | 63–64 | L |
| Missing vs null may differ; decide | 5.1.1; Summary | 67; 83 | L, M, E |
| Boolean flags named for the positive case | 5.2; Summary | 68–69; 83 | L |
| Numbers only for arithmetic meaning; numeric ids should be strings | 5.3; Summary | 69–70; 83 | L |
| Numeric bounds with room to grow | 5.3.1 | 70–71 | L |
| Defaults should do the right thing | 5.3.2, 5.4.2, 5.6.3 | 71, 74, 79 | L |
| Serialize large numbers and precise decimals as strings | 5.3.3; Summary | 71–72; 83 | L, D |
| Reject over-long strings; don't truncate | 5.4.1 | 73–74 | L |
| UTF-8; NFC for identifiers | 5.4.3; Summary | 75; 83 | L |
| Avoid enumerations; use validated strings or standard values | 5.5; Summary | 76–77; 83 | L, R, X |
| Lists are atomic; never update by index; bound them | 5.6.1–5.6.2 | 77–78 | L |
| ETags named only in passing, as one transaction-isolation mechanism; no design given (the basis for treating ETags as beyond the book) | 5.6.1 | 78 | SK |
| Maps bound item count and key/value sizes | 5.7.1 | 82 | L |

## Part 3 — Fundamentals (ch6–11)

| Principle | § | Page | Used in |
|---|---|---|---|
| Almost every resource needs an identifier | 6.2 | 88 | M |
| Id qualities: unique, permanent, single-use, fast, unpredictable, readable, dense | 6.2.2–6.2.7 | 88–91 | M |
| Sequential ids are enumerable | 6.2.5 | 90 | M, K |
| Checksum separates "not found" from "never valid" | 6.2.6; 6.3.4; Summary | 90; 93; 103 | M |
| String type, ASCII, Crockford Base32 | 6.3.1–6.3.3 | 91–93 | M |
| `books/{id}` collection prefix | 6.3.5 | 94 | M, E |
| Hierarchy only for ownership; nest neither associations nor movable resources | 6.3.6 | 94–95 | M, E |
| Fixed id sizes | 6.4.1 | 95–96 | M |
| Don't let users choose ids | 6.4.2 | 96–97 | M |
| Reject ids whose checksum fails | 6.4.4 | 99–100 | D |
| Store ids without the checksum | 6.4.5 | 100 | M |
| UUIDs acceptable but costly | 6.5 | 101–102 | M |
| Standard methods consistent across resources | 7 intro | 104 | M |
| Each resource supports each standard method unless documented | 7.3.1 | 107 | M |
| 405 for an unsupported method type, 403 for a forbidden instance, never 404 | 7.3.1 | 107 | M, D |
| Standard methods have no side effects | 7.3.2 | 107–108 | M, K |
| Get: id only, idempotent | 7.3.3 | 108–109 | M |
| List: only visible resources; no total count (or an estimate); no sorting; string filter | 7.3.4 | 110–112 | M, C |
| Create returns the resource; server ids; strongly consistent | 7.3.5 | 112–114 | M |
| Update changes only requested fields; state transitions via custom methods | 7.3.6 | 114 | M, E |
| Delete returns empty; non-idempotent (404 when missing) | 7.3.7 | 115–116 | M, E, O |
| Replace stores exactly what was sent; it is not create | 7.3.8 | 117–118 | M |
| Standard methods get "90% of the way" | 7.4 | 120 | M, SK, O |
| Replace-only updates cause lost updates and stale-client erasure | 8.1.2 | 124–125 | M, K |
| Partial retrieval for large resources or constrained clients | 8.1.1 | 123 | M |
| Field mask as a repeated query parameter, not in the body | 8.3.1 | 128–129 | M, D, E |
| Field-path syntax | 8.3.2 | 130–131 | M |
| No index addressing in repeated fields | 8.3.3 | 132 | M |
| Get with no mask = all fields; `*` = all | 8.3.4 | 134 | M |
| Update with no mask = inferred from present fields; null counts as present | 8.3.5 | 135–136 | M, E |
| Unknown mask fields are not errors | 8.3.7 | 137 | M, D, E |
| Don't use field masks as a query language | 8.4 | 138 | M |
| Update must support partial update or it is a replace; partial retrieval optional but API-wide | 8.4.1 | 139 | M |
| Field masks preferred to JSON Patch / Merge Patch | 8.4.2 | 139 | M |
| State changes are transitions, not field updates | 9.1.1 | 142–144 | M |
| Custom methods: POST, colon, verb+noun, no prepositions | 9.3 | 146–147 | M, E |
| Side effects allowed in custom methods; create draft, then act; state changes after success | 9.3.1 | 147 | M |
| Collection-targeted and cross-parent custom methods | 9.3.2 | 148–149 | M, E |
| Stateless methods: use cautiously | 9.3.3 | 149–151 | M |
| Inverse operations are custom methods | 9.3.4 | 151 | M |
| Custom methods can be duct tape over a bad layout | 9.4 | 152 | M |
| POST almost always; never PATCH; GET only if safe | Summary | 153 | M |
| Slow calls lack progress, cancellation, recovery | 10.1 | 155–156 | M |
| LRO shape: id, done, result/error, metadata | 10.3.1 | 159 | M, E |
| Top-level operations collection | 10.3.2 | 160 | M, E |
| Wait is its own GET method | 10.3.3 | 163 | M, E |
| GetOperation errors only for retrieval failure; work failure in result | 10.3.4 | 164 | M, E |
| Machine-readable error codes; parsed messages become API | 10.3.4 | 165 | M, X, E |
| Progress in metadata, real terms | 10.3.5 | 165 | M, E |
| Cancel blocks and cleans up | 10.3.6 | 167–168 | M, E |
| Pause never via `done`; `paused` in metadata | 10.3.7 | 168 | M |
| List operations with filtering | 10.3.8 | 169–170 | M |
| Retention: keep, or expire uniformly (~30 days) | 10.3.9; Summary | 171; 174 | M, E |
| Synchronous alternative; LRO complexity | 10.4 | 173–174 | M |
| Rerunnable jobs: motivation | 11.1, 11.2 | 176, 178 | M |
| Job resource, run takes only id, returns LRO | 11.3.1–11.3.2 | 178–181 | M |
| Executions are read-only, system-created | 11.3.3 | 181–184 | M |
| Alternatives to jobs | 11.4 | 186 | M |

## Part 4 — Resource relationships (ch12–16)

| Principle | § | Page | Used in |
|---|---|---|---|
| Singletons for size, security, volatility | 12.1 | 190–191 | R |
| Singleton methods: get and update only (Table 12.1) | 12.3 | 192 | R |
| Exists with its parent, deleted with its parent; avoid if cascade surprises | 12.3.1 | 193–195 | R |
| Never at root; never a child of a singleton | 12.3.3 | 196 | R |
| Singleton id derived from the parent (`drivers/1/location`); final definition | 12.3.4 | 196–197 | R |
| No atomic parent+singleton create | 12.4.1 | 198 | R |
| References span same API, other APIs, external URIs | 13.1, 13.2 | 200–201 | R |
| References: string `…Id` fields; `targetId`/`targetType` | 13.3.1; Summary | 202; 206 | R |
| Allow deleting referenced resources; don't null out; expect staleness | 13.3.2 | 203–204 | R |
| Prefer references to in-line copies | 13.3.3 | 205 | R |
| Association resource: when the link has data | 14.1, 14.2 | 208–209 | R |
| Methods required on associations (Table 14.1) | 14.3.2 | 211 | R |
| One association per pair; 409 | 14.3.3 | 211 | R |
| Reference fields immutable | 14.3.4 | 211–212 | R |
| Restrict (412) or dangle; no cascade or set-null | 14.3.6 | 213–214 | R |
| No in-lined member lists | 14.3.7 | 214 | R |
| Association cost | 14.4.1–14.4.2 | 216 | R |
| Add/remove: when the link has no data | 15.2; Summary | 219–220; 224 | R |
| Add/remove contract; 409 duplicate, 412 missing | 15.3–15.3.3 | 220–223 | R |
| Add/remove limits: non-reciprocal, no metadata | 15.4.1–15.4.2 | 223–224 | R |
| Polymorphism: list together; behavior alike | 16.3.1; Summary | 227–228; 235 | R |
| String `type` field; filter by type; don't change type; ignore irrelevant fields | 16.3.2 | 228–232 | R, D |
| Avoid polymorphic methods | 16.3.4 | 233–234 | R |
| Lock-in risk | 16.4 | 235 | R, SK |

## Part 5 — Collective operations (ch17–23)

| Principle | § | Page | Used in |
|---|---|---|---|
| Copy/move motivation | 17.1 | 240 | C |
| Copy/move contract; 409 on collision | 17.3.1 | 242–243 | C |
| Children move/copy too | 17.3.2 | 244 | C |
| Atomic as possible | 17.3.6 | 250 | C |
| Avoid whenever possible; move signals layout mistakes | 17.4 | 252–253 | C, SK |
| Batch: atomic, ordered, collection-targeted | 18.1; 18.3.1–18.3.3 | 255; 257–258 | C |
| Hoisted-field conflicts are errors | 18.3.4 | 259 | C |
| `-` wildcard parent | 18.3.5 | 260 | C |
| Batch get via GET; no pagination; limit; wildcard removal is breaking | 18.3.6 | 261–262 | C, D, X |
| Batch method contracts | 18.3.6–18.3.9 | 261–266 | C |
| No batch list | 18.3 | 256 | C |
| Atomicity over convenience | 18.4 | 269 | C |
| Purge: preview by default (`force`), filter like list | 19.1; 19.3–19.3.2 | 271; 272–274 | C |
| Purge is dangerous; only if necessary | 19.4; Summary | 277 | C, SK |
| Anonymous writes: analytics data | 20.2 | 279 | C |
| Write contract; 202; no LRO; eventual visibility; dedup | 20.3–20.3.1 | 280–283 | C |
| Mostly analytical | 20.4 | 283 | C |
| Pagination motivation | 21.1 | 286 | C |
| Pagination contract (listing 21.1) | 21.3 | 287–288 | C, E |
| Max not exact; default; bounds | 21.3.1 | 288–290 | C, D, E |
| End only on empty token; empty pages valid; opaque, encrypted; no offsets; lifetime | 21.3.2 | 290–293 | C, X, E |
| No total by default; `totalResults` | 21.3.3 | 293 | C |
| Paging inside a resource | 21.3.4 | 294 | C |
| No backward paging or page jumps | 21.4 | 296 | C |
| Offset/limit anti-pattern | 21.5 | 296–298 | C, K |
| Zero page size: exercise only | 21.6 | 298 | C, SK |
| Filtering motivation | 22.1 | 300 | C |
| One string syntax | 22.3; 22.3.1 | 301; 304 | C, E |
| Single-resource, hermetic evaluation; no array indexes; strict errors; functions; languages named | 22.3.2 | 305–310 | C |
| Filtering worth its cost for most lists | 22.4 | 311 | C |
| Import/export motivation | 23.1 | 314–315 | C |
| Transport vs transformation config | 23.2 | 316 | C |
| Import/export contracts; one type per storage system | 23.3.1–23.3.2; 23.3.9 | 317–318; 328–330 | C |
| Not backup/restore | 23.3.4 | 322 | C |
| `importRequestId` | 23.3.7 | 326 | C |
| Filter on export, not import | 23.3.8 | 327–328 | C |
| Single resource type | 23.4 | 330 | C |

## Part 6 — Safety and security (ch24–30)

| Principle | § | Page | Used in |
|---|---|---|---|
| "Users will deal with it" unacceptable; never-change impossible | 24.1 | 336 | X |
| Versioning levels exist; wire form not covered | 24.2 | 336 | X, SK |
| Compatibility: swapping server versions unnoticed | 24.2 | 337 | X |
| Breaking test: existing client code breaks | 24.2.2 | 338 | X, SK |
| Definition depends on users; publish a policy | 24.2.2; Summary | 338–339; 356 | X, K, SK |
| New field may affect constrained clients; new resource/method unlikely to break | 24.2.2 | 339 | X |
| Bug fixes: 500 fix safe; newly failing calls risky | 24.2.2 | 340 | X |
| Result changes, latency changes | 24.2.2 | 340–342 | X |
| Semantic changes: weigh effects | 24.2.2 | 343–344 | X |
| Someone can always prove breakage; reasonable expectation | 24.2.2 | 344 | X |
| Deprecation policy needed | 24.3 | 344 | X |
| Perpetual stability | 24.3.1 | 345–346 | X |
| Agile instability | 24.3.2 | 346–349 | X |
| SemVer; rename = major; new field = minor if policy allows | 24.3.3 | 349–351 | X |
| Changing a default: exercise only | 24.5 | 355 | X |
| Soft delete motivation | 25.1 | 358 | S |
| Soft delete contract | 25.3.1–25.3.5 | 360–366 | S |
| 412 on repeat delete / undelete of live | 25.3.2–25.3.3 | 364 | S |
| Expunge as its own method | 25.3.4 | 365 | S |
| Batch delete inherits | 25.3.7 | 367–368 | S |
| Adding soft delete may be breaking | 25.3.8 | 368 | S, X |
| Regulation trade-off | 25.4 | 369 | S |
| Dedup motivation: lost responses, non-idempotent retries | 26.1 | 372–373 | S, K |
| Return the cached original response | 26.2 | 373 | S |
| Client-chosen optional `requestId`; missing → normal; malformed → 400; no body-hash ids | 26.3.1 | 374–375 | S, E |
| Cache full responses | 26.3.2 | 375 | S |
| Stale on purpose | 26.3.3 | 378 | S |
| Fingerprint; 409 on mismatch | 26.3.4 | 378–379 | S, E |
| ~5-minute expiry, reset on hit | 26.3.5 | 380 | S |
| Start with sensitive methods; may require it | 26.4 | 382 | S |
| Validation motivation | 27.1 | 384 | S |
| `validateOnly`, default false; same errors | 27.2–27.3 | 385 | S |
| Realistic response; safe and idempotent; optional per method | 27.3; 27.3.1 | 386–387 | S |
| Rarely a necessity | 27.4 | 389 | S |
| Revisions motivation | 28.1 | 391 | S |
| Revision fields `revisionId`, `revisionCreateTime` | 28.2 | 391–392 | S |
| Random revision ids, not counters or timestamps | 28.3.1 | 392–393 | S |
| Creating revisions: implicit or explicit, one strategy across the API, `revisionId` set on create; implicit per-change is commonest | 28.3.2 | 394–396 | S |
| Get a revision with `@`; list revisions custom method | 28.3.3, 28.3.4 | 397–399 | S |
| Restore creates a new revision | 28.3.5 | 399–400 | S |
| Delete revision as its own method; 412 for the current one | 28.3.6 | 400–401 | S |
| Keep revisions to one resource, not its child hierarchy | 28.3.7 | 402 | S |
| Avoid revisions if possible | 28.4 | 403 | S, SK |
| Retry motivation: some errors repeat, others are transient; status ranges are only a guide | 29.1 | 406 | S |
| Retry: retriable / not / maybe tables | 29.3.1 | 408–409 | S |
| Back-off parameters; jitter | 29.3.2 | 410–412 | S |
| `Retry-After` in seconds; obey it | 29.2.2; 29.3.3 | 407–408; 412–413 | S |
| Few drawbacks | 29.4 | 414–415 | S |
| Origin, integrity, nonrepudiation | 30.1 | 417 | S |
| Signature contract | 30.3.1–30.3.5 | 419–426 | S |
| When it's overkill | 30.4 | 429 | S |

## Front matter

| Fact | Page | Used in |
|---|---|---|
| The book points readers to https://aip.dev for further reading ("Other online resources") | xxxii | beyond-the-book.md |
