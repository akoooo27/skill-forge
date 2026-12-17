---
name: geewax-api-design
description: Design and review web API contracts the way JJ Geewax's "API Design Patterns" (Manning, 2021) teaches. Covers resource names and hierarchy, identifiers, standard and custom methods, field types, partial updates, pagination, filtering, long-running operations, versioning and backward compatibility, request deduplication and retries, with every rule cited to chapter and page. Use it whenever someone adds or changes an endpoint, route, controller action, minimal-API route group, request/response DTO, or .proto service or message in an ASP.NET Core or gRPC project. Also use it to review an API pull request or diff, or to answer whether a change is breaking or how to version an API, even if nobody says "API design". It produces either a contract plus a short decision record, or review findings ranked with breaking changes first. It covers the contract only, not implementation internals such as persistence, EF Core, middleware, hosting or performance.
---

# Geewax API design

The source is JJ Geewax's *API Design Patterns* (Manning, 2021). This skill uses it for two jobs on a web API's **contract**, meaning what a client can see and depend on:

- **Design**: from requirements and the existing API, produce new or changed endpoints in the project's own form.
- **Review**: read a contract or a diff and report what breaks clients or departs from the book.

**What counts as the book's view, and what doesn't.**

- **Geewax's:** §1.4 (what makes an API good), the naming, layout and data-type chapters (3–5), and the pattern chapters (6–30). Each pattern comes with its stated motivation, its trade-offs, and the exact field and method shapes the book prints.
- **Not Geewax's, so label it:**
  - aip.dev rules.
  - How to weight findings by who the clients are.
  - The report format.
  - Everything in the .NET stack notes.
  - Any extrapolation.

  [references/beyond-the-book.md](references/beyond-the-book.md) lists all of these.
- **Gaps in the book:** when the book is silent on a question, say "the book does not address this". Then give the beyond-the-book answer with its label.

Implementation is out of scope, even when it is the obvious next step: storage, EF Core, caching, middleware, hosting, performance tuning. A requirement that needs one of these to work (such as a dedup cache for `requestId`) gets one sentence naming the need, not a design.

## Non-negotiables

**1. Establish the clients and the lifetime before judging anything.**
- Who calls this API? The options are external or partner developers, several internal teams, or one frontend deployed together with it.
- How long must existing clients keep working?

*Why:* the book shows that change is hardest for interfaces that are both rigid and public (§2.2, pp. 17–18, Table 2.2). It also says whether a change counts as breaking depends on what the API's users expect (§24.2.2, p. 338).
- A renamed field in a public partner API breaks clients you can't fix.
- The same rename in an API whose only client ships in the same deploy is a coordinated edit.

So find the answer in the repo first: README, deploy files, a `ClientApp/` folder, CORS origins, OpenAPI publishing, versioned routes. If it isn't there, state your assumption at the top of the output. When the only client is co-deployed, say so and rank compatibility findings lower. [references/clients-and-conventions.md](references/clients-and-conventions.md) has the weighting table.

**2. The project's existing convention wins in new work.**
- If the project already pages with `page`/`pageSize`, names ids `{bookId}`, or puts actions behind `/archive`, new endpoints follow suit.
- Report the book's alternative as an option. Don't restyle the project.
- Flag a convention as a defect only when it causes data loss, duplicated side effects, or a security gap. Examples: a replace-style update that wipes fields stale clients don't send; a non-idempotent create with no way to retry safely; ids that can be enumerated on resources that must stay private.

*Why:* predictability is the book's top usability goal. Field names and behavior should repeat across the API so users can guess what they haven't learned yet (§1.4.4, p. 12). One endpoint that is "more correct" than its neighbors makes the API less predictable.

**3. Add a pattern only when its trigger fires.**
- Every pattern card says when it applies and when it doesn't, taken from the book's Motivation and Trade-offs sections.
- Plain standard methods are a complete, valid design. The book says they get an API "90% of the way there" (§7.4, p. 120).
- In the decision record, list each pattern you considered and rejected, with the reason the trigger did not fire.

*Why:* every pattern adds surface the clients must learn, and many are hard to remove later. The book calls copy/move, purge, revisions and polymorphism things to avoid unless truly needed (pp. 252, 277, 403, 235).

**4. Cite or say "the book does not address this".**
- Every rule you apply gets chapter, section and printed page, for example "(§21.3.2, p. 290)".
- A rule from aip.dev gets its AIP number and URL plus the label *beyond the book*. Cite only AIPs listed in [references/beyond-the-book.md](references/beyond-the-book.md), or ones you actually opened during this task. AIP numbers recalled from memory are often wrong, so label such a rule *own rule* instead.
- A rule you reasoned out yourself gets *beyond the book (own rule)*.
- Never cite the book for something it doesn't say. [references/source-map.md](references/source-map.md) is the lookup.

**5. Contract only.** Work in routes, verbs, request and response shapes, field names and types, status codes, and documented semantics. Leave existing code alone unless the task needs it changed: a design task adds endpoints, it doesn't tidy the neighbors. *Why:* unrequested edits make the change harder to review, and they aren't contract decisions.

## Pick the mode

| Signal | Mode |
|---|---|
| "add an endpoint", "design an API for", new feature that needs routes, DTOs or RPCs | **Design** |
| a diff, a PR, "review this controller / .proto", "is this breaking?" | **Review** |
| "how should we version", "can I rename this field" | **Review**, of the proposed change, scoped to compatibility |

If a design task includes existing endpoints that are clearly broken, design the new work, then add a short review section for the existing problems.

## Workflow

| Step | What you do | Load |
|---|---|---|
| 1. Read the contract | Find the contract form (controllers, minimal APIs, `.proto` with or without HTTP transcoding). Note the conventions: route shape, id parameter names, pagination fields, error format, JSON options, versioning scheme. | [stacks/dotnet.md](references/stacks/dotnet.md) §1 |
| 2. Clients and lifetime | Infer from the repo, or state an assumption. Record the client class: **public/partner**, **internal-multi**, **co-deployed**. | [clients-and-conventions.md](references/clients-and-conventions.md) |
| 3. (Review) Compatibility first | For each changed element that already shipped, decide breaking or not and whether the fix itself is breaking. | [compatibility.md](references/compatibility.md) |
| 4. Lens pass | Check names, layout and field types against §1.4 and chapters 3–5. In design, apply them. In review, check new or changed surface only. | [lens.md](references/lens.md) |
| 5. Methods | Use standard methods first (get, list, create, update, delete). Anything else needs a reason. | [patterns/methods.md](references/patterns/methods.md) |
| 6. Triggers | Walk the trigger table below. Add a pattern only when a row matches. In review, flag a missing pattern whose trigger fires, and a present pattern whose trigger doesn't. | the card the row names |
| 7. Map to .NET | Write the contract in the project's form, using the verified route and transcoding mappings. | [stacks/dotnet.md](references/stacks/dotnet.md) §2–4, [examples/](references/examples/README.md) |
| 8. Output | Design: contract plus decision record. Review: ranked findings. Run the project's build if you can, and say whether it passed. | [output-formats.md](references/output-formats.md) |

## Trigger table

Find the requirement or symptom, then read the card. Each card has "applies when", "not when", the contract shape, the rules with pages, and review smells.

| Requirement or symptom in the task or diff | Pattern (chapter, pages) | Card |
|---|---|---|
| Any new resource: naming, URL shape, id format | Identifiers (ch6, pp. 87–103); naming and layout lens | methods.md, lens.md |
| CRUD on a resource | Standard methods (ch7, pp. 104–121) | methods.md |
| Update endpoint; clients edit different fields; resource gains fields over time; PUT used as update | Partial updates and field masks (ch8, pp. 122–140) | methods.md |
| Large resources or constrained clients want only some fields | Partial retrieval (ch8, pp. 122–140) | methods.md |
| Action that isn't CRUD: state transition (archive, publish, send), side effect (email, payment), stateless compute | Custom methods (ch9, pp. 141–153) | methods.md |
| Work takes longer than a request should: export, report generation, provisioning, external calls | Long-running operations (ch10, pp. 154–174) | methods.md |
| Async work whose configuration should be stored, scheduled, or run by people who can't change it | Rerunnable jobs (ch11, pp. 175–186) | methods.md |
| Part of a resource is huge, differently secured, or written far more often | Singleton sub-resource (ch12, pp. 189–199) | relationships.md |
| One resource points to another | Cross references (ch13, pp. 200–206) | relationships.md |
| Many-to-many relationship with data about the link (role, joined date) | Association resource (ch14, pp. 207–217) | relationships.md |
| Many-to-many where only the link's existence matters | Add/remove custom methods (ch15, pp. 218–224) | relationships.md |
| Several subtypes users expect to list together | Polymorphism (ch16, pp. 225–236) | relationships.md |
| Duplicate a resource, or move it to another parent | Copy and move (ch17, pp. 239–253) | collections.md |
| Act on many known resources in one call, all-or-nothing | Batch operations (ch18, pp. 254–269) | collections.md |
| Delete everything matching a condition | Criteria-based deletion / purge (ch19, pp. 270–277) | collections.md |
| High-volume data points nobody will address individually (metrics, events, logs) | Anonymous writes (ch20, pp. 278–284) | collections.md |
| A list endpoint whose result set can grow; a list returns an unbounded array; a single huge resource | Pagination (ch21, pp. 285–298) | collections.md |
| Clients need a subset of a list | Filtering (ch22, pp. 299–312) | collections.md |
| Move data directly between the API and external storage | Import and export (ch23, pp. 313–331) | collections.md |
| Renaming, removing or retyping anything that shipped; version labels; deprecation | Versioning and compatibility (ch24, pp. 335–356) | compatibility.md |
| Users need to recover deleted resources | Soft deletion (ch25, pp. 357–370) | safety.md |
| A non-idempotent call (create, send, charge, custom action) that clients retry over unreliable networks | Request deduplication (ch26, pp. 371–382) | safety.md |
| Dangerous or expensive call users want to dry-run | Request validation / `validateOnly` (ch27, pp. 383–389) | safety.md |
| Users need history or rollback of a resource | Resource revisions (ch28, pp. 390–404) | safety.md |
| Clients need to know which errors to retry and when; rate limiting | Request retrial / `Retry-After` (ch29, pp. 405–415) | safety.md |
| Origin, integrity and nonrepudiation of requests | Request authentication (ch30, pp. 416–430) | safety.md |

The triggers are signals, not proofs. A list of the five fixed currencies doesn't need pagination. Say so, give the reason from the card's "not when" with the citation or *beyond the book* label printed next to that bullet, and move on. Cards are this skill's files; the user sees only the reason and the book or AIP citation.

## Where the book is silent

Several questions come up often and the book doesn't settle them. For these:
- Say "the book does not address this".
- If an aip.dev answer is available, give it with the label.
- Otherwise give your own reasoning, also labeled.

| Topic | What to use instead |
|---|---|
| Field removal, field type changes, enum value additions, default changes, moving a field into or out of a `oneof` | AIP-180, in compatibility.md |
| Protobuf field numbers and `reserved` | Own rule, in compatibility.md |
| ETags, `If-Match` and optimistic concurrency. The book names ETags once, in passing (§5.6.1, p. 78), and mentions freshness checks, but gives no design and doesn't require them | AIP-154 |
| Where the version goes on the wire (`/v1/`, header, media type); the book covers policy only (§24.2, p. 336) | Follow the project's convention; Azure Architecture Center lists the options (stacks/dotnet.md §4) |
| What `maxPageSize = 0` means (the book asks, p. 298, and doesn't answer) | AIP-158: 0 means the documented default |
| Status codes the book leaves open: bad checksum id, invalid filter, expired page token | Pick one consistent with the project's error format and label it as your own rule |

## Output, in brief

[output-formats.md](references/output-formats.md) has the full templates.

**Scale the answer to the change.** A one-field rename or a five-endpoint CRUD feature needs a short answer. A partner API about to ship may need a long one.
- Leave out any template section that would be empty.
- Report a finding only when it breaks a cited rule, or causes data loss, duplicated side effects or a security gap. Remarks with no rule behind them ("naming note: probably fine") cost the reader time and add nothing.
- The decision record lists the decisions a reviewer could question, one line each. It isn't a tour of every chapter that doesn't apply.

**Design output:**
1. One line naming the client class and lifetime, inferred or assumed.
2. The contract, in the project's form, as code that builds.
3. **Decision record:**
   - Patterns applied, each with its trigger and citation.
   - Patterns considered and rejected, each with the reason.
   - Places where you followed the project's convention over the book, with the book's view as an option.
   - Anything beyond the book.

**Review output:**
1. One line naming the client class.
2. Findings, ordered breaking first, then by severity. Each finding gives:
   - location (`file:line`);
   - what is wrong;
   - the book rule and its citation;
   - the suggested fix;
   - **whether the fix is itself breaking**;
   - severity.
3. "Checked and fine": the correct choices you checked, so the author knows they were looked at.

Don't invent findings to fill space. A short review of a clean diff is a good review.

## Reference map

| Read this | When |
|---|---|
| [references/lens.md](references/lens.md) | Every task: what makes an API good, naming, resource layout, data types (§1.4, ch2–5) |
| [references/patterns/methods.md](references/patterns/methods.md) | Identifiers, standard methods, partial update and retrieval, custom methods, LROs, rerunnable jobs (ch6–11) |
| [references/patterns/relationships.md](references/patterns/relationships.md) | Singletons, references, association resources, add/remove, polymorphism (ch12–16) |
| [references/patterns/collections.md](references/patterns/collections.md) | Copy/move, batch, purge, anonymous writes, pagination, filtering, import/export (ch17–23) |
| [references/patterns/safety.md](references/patterns/safety.md) | Soft deletion, dedup, validation, revisions, retries, request authentication (ch25–30) |
| [references/compatibility.md](references/compatibility.md) | Anything that changes a shipped contract; versioning strategy (ch24, ch2, AIP-180) |
| [references/clients-and-conventions.md](references/clients-and-conventions.md) | Step 2, and whenever book and project disagree |
| [references/output-formats.md](references/output-formats.md) | Writing the final answer |
| [references/stacks/dotnet.md](references/stacks/dotnet.md) | Reading ASP.NET Core and gRPC contracts; route and transcoding mappings that were built and run; what .NET does and doesn't provide |
| [references/examples/README.md](references/examples/README.md) | Compiled contract examples: minimal API, controllers, `.proto` |
| [references/source-map.md](references/source-map.md) | Checking a citation |
| [references/beyond-the-book.md](references/beyond-the-book.md) | Every rule here that isn't from the book, with its basis |
