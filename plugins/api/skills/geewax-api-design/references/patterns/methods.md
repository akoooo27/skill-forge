# Pattern cards: resources and methods (ch6–11)

Each card has the same parts:
- **Applies when**: from the book's Motivation section.
- **Not when**: from Trade-offs.
- **Contract**: the shape the book prints.
- **Rules**: with § and printed page.
- **Review smells.**
- **Book is silent on.**

Contract shapes use the book's field names. When the project already has its own names for the same idea, keep the project's names (SKILL.md, non-negotiable 2) and mention the book's names as an option.

## Contents

- Identifiers (ch6)
- Standard methods (ch7)
- Partial updates and retrievals (ch8)
- Custom methods (ch9)
- Long-running operations (ch10)
- Rerunnable jobs (ch11)

---

## Identifiers (ch6, pp. 87–103)

**Applies when:** almost every resource needs one (§6.2, p. 88).

**Not when:** the chapter has no Trade-offs section. Its only alternative is UUIDs, which are "perfectly fine if you need them" but large, low-density and have no checksum (§6.5, pp. 101–102).

**Contract:**
- A string id, server generated, prefixed with its collection: `books/AHM6A83HENMP~`, used directly as `GET /books/AHM6A83HENMP~` (§6.3.1, p. 91; §6.3.5, p. 94).
- Children include the parent: `publishers/1/books/2` (§6.3.6, pp. 94–95).

**Rules:**
- Ids are unique within a chosen scope, permanent, never reused even after deletion, fast to generate, unpredictable, readable, and dense (§6.2.2–6.2.7, pp. 88–91).
- Avoid sequential or auto-increment integers: they're easy to enumerate (§6.2.5, p. 90).
- Use a string type, ASCII only, Crockford Base32. Decoders accept lowercase and ignore hyphens (§6.3.1–6.3.3, pp. 91–93).
- Add a checksum character so a mistyped id ("can never exist") is distinguishable from a valid id that isn't found (§6.2.6, p. 90; §6.3.4, p. 93; Summary p. 103).
- Use hierarchy only for true ownership with cascading delete and security. Don't nest for mere association; use a reference field such as `shelfId` (§6.3.6, p. 94).
- Don't nest a resource that can move between parents: moving would change its id (§6.3.6, p. 94).
- Fix the id size: about 13 characters for per-type uniqueness, 25 for global (§6.4.1, pp. 95–96).
- Don't let users choose ids. The book calls it "very dangerous": collisions with retired ids, personal data leaking into ids, predictable ids (§6.4.2, pp. 96–97).
- Store the id without the checksum, and compute the checksum on the way in and out (§6.4.5, p. 100). This is a storage note, so mention it only if asked.

**Review smells:**
- `int id` in a route of a public API, on a resource that should stay private.
- An association modeled as nesting (`/shelves/{s}/books/{b}` where books move between shelves).
- Client-supplied ids on create without a reason.

**Book is silent on:** the status code for an id with a bad checksum (it only says "reject as invalid", p. 100), and the JSON field naming of ids.

**.NET note:** many projects already use `int` or `Guid` ids. That is a convention (non-negotiable 2). Flag it only where enumeration is a real security gap, and give the book's string-id form as an option.

---

## Standard methods (ch7, pp. 104–121)

**Applies when:** any resource-oriented API. The book says standard methods get "90% of the way there" (§7.4, p. 120).

**Not when:**
- Something doesn't fit, such as a state transition or an action with side effects: use a custom method (§7.4, p. 120).
- Create can't be strongly consistent: use an import method or an LRO (§7.3.5, pp. 113–114).

**Contract** (from §7.3.3–7.3.8, pp. 108–118):

| Method | HTTP | Request | Response |
|---|---|---|---|
| Get | `GET /{id=books/*}` | `id` | the resource |
| List | `GET /books` or `GET /{parent=publishers/*}/books` | `parent` (child collections), `filter`, plus pagination | `results` (+ `nextPageToken`) |
| Create | `POST /books` or `/{parent=...}/books` | `resource` (+ `parent`) | the new resource |
| Update | `PATCH /{resource.id=books/*}` | `resource` + field mask (ch8) | the updated resource |
| Delete | `DELETE /{id=books/*}` | `id` | empty |
| Replace (semi-standard) | `PUT /{resource.id=books/*}` | `resource` | the stored resource |

**Rules:**
- Standard methods behave identically across all resources (chapter intro, p. 104).
- Each resource supports each standard method unless there's a documented good reason (§7.3.1, p. 107).
- Status codes for missing methods (§7.3.1, p. 107):
  - Method doesn't apply to this resource type: **405**.
  - Method is not allowed on this particular instance (write-protected, immutable): **403**.
  - Never omit a route and answer **404**, because 404 means the resource doesn't exist.
- **No side effects in standard methods.** Saving the record is fine. Sending email, calling third parties, or triggering work that can partly fail is not (§7.3.2, pp. 107–108).
- Get takes only the id and is idempotent (§7.3.3, pp. 108–109).
- List shows only what the caller may see (§7.3.4, p. 110).
- No total count on list. If one is unavoidable, call it an estimate, e.g. `resultCountEstimate` (§7.3.4, pp. 110–111).
- No sorting on list, because it scales badly (§7.3.4, p. 111).
- Filtering is encouraged, as a string (§7.3.4, pp. 111–112).
- Create returns the new resource (§7.3.5, p. 112).
- Prefer server-generated ids (§7.3.5, p. 112).
- Create must be strongly consistent: once created, the resource shows up in get, list, update and delete (§7.3.5, p. 113).
- Update changes only the fields asked for (§7.3.6, p. 114).
- State transitions (archive, publish) are better as custom methods than as setting `status` through update (§7.3.6, p. 114).
- Delete returns empty. It is **not idempotent**: deleting something that doesn't exist returns 404 (§7.3.7, pp. 115–116).
- Replace (PUT) stores exactly what was sent, so omitted fields are removed (§7.3.8, p. 117). It doesn't replace create (§7.3.8, p. 118).

**Review smells:**
- `POST /orders` that also charges a card, sends email, or calls a webhook (side effect, §7.3.2). Fix: create the draft, then a custom method `:submit`/`:send` (§9.3.1, p. 147). Add dedup when the action can't safely repeat (ch26).
- `PUT` used for routine edits (ch8).
- List returning `totalCount` (§7.3.4).
- `?sortBy=` on list (§7.3.4; the convention rule may keep it).
- Delete that returns 200 for an id that doesn't exist (§7.3.7).
- `PATCH { "status": "archived" }` as the only way to archive (§7.3.6).

**Book is silent on:**
- The exact 403-versus-404 choice for callers who aren't authorized. The book raises the leak (p. 106) but prescribes nothing.
- The error body format.
- Whether replace returns 404 when the resource is absent.

**.NET note:** ASP.NET Core returns 405 automatically when the path matches but the verb doesn't, with exceptions. See `stacks/dotnet.md` §2.

---

## Partial updates and retrievals (ch8, pp. 122–140)

**Applies when:**
- The API has an update method. Partial update is then *required*, or the method is really a replace (§8.4.1, p. 139).
- Two clients edit different fields of the same resource (§8.1.2, p. 124).
- Fields get added over time, so stale clients would erase them with a replace (§8.1.2, pp. 124–125).
- For partial retrieval: resources are large or clients are constrained, such as IoT (§8.1.1, p. 123).

**Not when:**
- Partial retrieval is optional, and not every API needs it. If you offer it, offer it on every resource (§8.4.1, p. 139).
- Don't use field masks as a query or join language (§8.4, p. 138).

**Contract:**
- `fieldMask` is a list of field paths, sent as a **query parameter** and repeated once per path: `PATCH /books/1?fieldMask=title&fieldMask=description`. The PATCH body is the resource itself (§8.3.1, pp. 128–129).
- Both `GetBookRequest` and `UpdateBookRequest` gain `fieldMask` (§8.3.1, p. 129).

**Rules:**
- Don't put the mask in the body (§8.3.1, p. 128).
- Prefer the repeated-parameter form to commas (§8.3.1, p. 129).
- Paths use dots. `*` means all fields. Backtick-quote unusual keys (§8.3.2, pp. 130–131).
- Never address a list item by index. If items need addressing, use a map or sub-resources (§8.3.3, p. 132).
- On get, no mask means all fields. `"*"` also means all fields (§8.3.4, p. 134).
- On update, no mask means **infer the mask from the fields present in the body**. An explicit `null` is present and sets null. An omitted field is left unchanged (§8.3.5, pp. 135–136).
- An unknown field in a mask is not an error. Treat it as undefined (§8.3.7, p. 137).
- The book prefers field masks to JSON Patch and JSON Merge Patch. Merge Patch can't tell explicit null from removal (§8.4.2, p. 139).

**Review smells:**
- `PUT /books/{id}` (or `PATCH` that copies every DTO property) when partial update is intended. Stale or other clients then wipe fields (§8.1.2, pp. 124–125; §8.4.1, p. 139). This is in the **data-loss** class, so it is reportable even when it is the project's convention.
- An update DTO with non-nullable value types such as `int Quantity`. With these, "absent" becomes 0 (§5.1.1, p. 67; §8.3.5).

**Book is silent on:** an error code for malformed mask syntax, and field masks on list.

**.NET note:**
- System.Text.Json can't tell missing from null by default. Implicit masks need extra work, so an explicit `fieldMask` query parameter is the simpler contract.
- gRPC has `google.protobuf.FieldMask` with `FieldMask.Merge`.
- Under JSON transcoding, a `FieldMask` field accepts only the comma form, not the repeated form. See `stacks/dotnet.md` §3.

---

## Custom methods (ch9, pp. 141–153)

**Applies when:**
- A state transition, e.g. send, archive, publish (§9.1.1, pp. 142–144).
- Work with side effects: external systems, several resources (§9.3.1, p. 147).
- Collection-wide actions such as export (§9.3.2, p. 148).
- Stateless computation, e.g. translate or validate an address (§9.3.3, p. 149).

**Not when:**
- It would be "duct tape" over a wrong resource layout. If a standard method on the right resource would do the job, use that (§9.4, p. 152).
- Be careful with purely stateless methods: state tends to become necessary later (§9.3.3, pp. 150–151).

**Contract:**
- `POST /{id=books/*}:archive`: a colon, not a slash. Named verb + noun, e.g. `ArchiveBook` (§9.3, pp. 146–147).
- On a collection: `POST /{parent=users/*}/emails:export`.
- Across parents: `POST /users/-/emails:archive`, with the ids in the body (§9.3.2, pp. 148–149).

**Rules:**
- Almost always POST. Never PATCH. GET only if the method is safe and idempotent (Summary, p. 153).
- Use a colon to avoid ambiguity with child resources (§9.3, p. 146).
- No prepositions in names. Custom methods aren't a way to parameterize standard ones (§9.3, p. 147).
- Side effects are allowed, but use them sparingly and document them (§9.3.1, p. 147; Summary p. 153).
- The state change happens only after the action succeeds, e.g. `sent` only after the SMTP send works (§9.3.1, p. 147).
- Inverse operations (`:unsend`, `:undelete`) are custom methods too (§9.3.4, p. 151).

**Review smells:**
- `POST /books/{id}/archive`: slash form. Under the convention rule, keep it if the project already uses it, and report the colon form as the book's option.
- `PATCH` for actions.
- `CreateOrderAndNotify`-style names.
- `?action=` query switches.

**Book is silent on:** idempotency of POST custom methods (use ch26 when retries matter), and error codes.

**.NET note:** `{id}:archive` routes work in minimal APIs and controllers. Collection verbs need the full literal path, not a group prefix. A request whose verb has no colon route falls through to the plain get (`GET …/b1:archive` reaches get with id `b1:archive`). That is a 404-versus-405 detail, not a reason to change shipped id routes. See `stacks/dotnet.md` §2.

---

## Long-running operations (ch10, pp. 154–174)

**Applies when:**
- A call would take far longer than a normal request: external services, large data (chapter intro, p. 154).
- Clients need progress, cancellation, or a way to resume tracking (§10.1, pp. 155–156).

**Not when:**
- The simplest alternative is a synchronous call that takes as long as it needs. That's fine when it is quick enough and the deployment isn't distributed (§10.4, p. 173).
- LROs are complex, so don't add one for a call that usually finishes in a few hundred milliseconds.

**Contract** (listing 10.4 p. 159; 10.17 p. 172):
```
Operation<ResultT, MetadataT> { id, done, result?: ResultT | OperationError, metadata?: MetadataT, expireTime }
OperationError { code (machine-readable), message, details? }
GET /{id=operations/*}            GetOperation
GET /operations                   ListOperations (filter)
GET /{id=operations/*}:wait       WaitOperation
POST /{id=operations/*}:cancel    CancelOperation (optional)
POST /{id=operations/*}:pause|:resume  (optional; requires metadata.paused)
```
The method that starts the work returns the Operation. Figure 10.1 shows `202 Accepted` (p. 157).

**Rules:**
- Operations are real resources with ids, in a **top-level** `/operations` collection, not nested under the resource (§10.3.2, p. 160).
- `done` is separate from `result`. It's named `done`, not `complete`, because it doesn't imply success (§10.3.1, p. 159).
- GetOperation returns an HTTP error only if fetching the Operation itself failed. A failure of the work goes in `result` as an OperationError (§10.3.4, p. 164).
- Error `code` is for machines, so clients don't parse messages (§10.3.4, p. 165).
- Progress goes in metadata, in real terms (e.g. records processed), not necessarily a percentage (§10.3.5, p. 165).
- Wait is its own method, not a boolean flag on get (§10.3.3, p. 163).
- Cancel blocks until done and cleans up, or lists what was left behind (§10.3.6, pp. 167–168).
- Pause is never expressed through `done` (§10.3.7, p. 168).
- List operations with filtering (§10.3.8, pp. 169–170).
- Retention: keep operations, or expire them on a rolling window (about 30 days after completion) with the same period for every type (§10.3.9, p. 171; Summary p. 174).

**Review smells:**
- `POST /reports` that blocks for minutes.
- `202` with only a `Location` header and no operation resource to poll.
- Operations nested as `/reports/{id}/status`.
- An operation failure returned as a 500 from the status endpoint.

**Book is silent on:** callbacks and webhooks, the status code for cancelling a finished operation, and authorization over operations.

---

## Rerunnable jobs (ch11, pp. 175–186)

**Applies when:**
- Async work has large configuration that should live in the API rather than in clients (§11.1, p. 176).
- Different people configure it and run it (§11.1, p. 176).
- It should run on a schedule (§11.2, p. 178).

**Not when:** the alternatives are a finer permission system that inspects parameters, or simply keeping Operation resources forever instead of using executions (§11.4, p. 186).

**Contract:**
- The `XJob` resource holds the configuration and has the standard methods.
- `POST /{id=xJobs/*}:run` takes only `id` and returns an LRO (§11.3.1–11.3.2, pp. 178–181).
- Optional `executions` child resources, which support get and list only (§11.3.3, pp. 181–184).

**Rules:**
- The run method accepts nothing but the id. All configuration is stored on the job (§11.3.2, pp. 180–181).
- Executions are created only by the system and are read-only (§11.3.3, pp. 182–183).

**Review smells:** a run endpoint that takes configuration parameters on every call.
