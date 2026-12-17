# Pattern cards: collective operations (ch17–23)

The card format is the same as in `methods.md`. Pagination and filtering are the cards this skill uses most often. The rest are heavy patterns, and the book itself warns against adding them without a firm need.

## Contents

- Pagination (ch21)
- Filtering (ch22)
- Batch operations (ch18)
- Criteria-based deletion / purge (ch19)
- Anonymous writes (ch20)
- Copy and move (ch17)
- Import and export (ch23)

---

## Pagination (ch21, pp. 285–298)

**Applies when:**
- A list's result set can grow beyond what one response should carry (§21.1, p. 286).
- A single resource is too big for one response (§21.3.4, p. 294).

Lists that can grow should be paged **from the first release**. Adding paging later breaks existing clients: they take the first page for the whole list (§2.4.2, p. 25). aip.dev agrees (AIP-158, *beyond the book*).

**Not when:**
- The collection is small and naturally bounded, e.g. the five currencies the system supports, or a user's three notification channels. In that case say so explicitly, and say what bounds it. *Beyond the book (own reading of §21.1, p. 286):* the book motivates paging by result sets too large for one response and names no exemption, so don't cite this bullet to the book.
- Clients need to page backwards or jump to page N. The book declines to add either: it says to keep a client-side cache and use filters instead (§21.4, p. 296).

**Contract** (listing 21.1, p. 288):
```
GET /books?maxPageSize=25&pageToken=...
ListBooksRequest  { parent?, maxPageSize?: int, pageToken?: string, filter?: string }
ListBooksResponse { results: Book[], nextPageToken: string }
```

**Rules:**
- `maxPageSize` is a **maximum**, not an exact size. The server may return fewer results, even zero, and still give a next token (§21.3.1, pp. 288–289; §21.3.2, p. 290).
- Document a default page size and keep it the same across the API. The book suggests 10 (§21.3.1, p. 289).
- Reject a negative page size. A very large size may be capped, or rejected above a stated limit (§21.3.1, pp. 289–290).
- **The end of the list is signaled only by an empty `nextPageToken`.** A short or empty page is not the end (§21.3.2, p. 290; Summary p. 298).
- Tokens are opaque strings. Encrypt them rather than just Base64-encoding them: if clients can decode a token, its format becomes part of the API (§21.3.2, p. 291).
- Avoid raw offsets inside tokens. Continue from the last result seen, because offsets skip or repeat items when data changes (§21.3.2, pp. 291–292).
- Tokens expire after a documented lifetime, minutes to an hour (§21.3.2, p. 293).
- No total count by default. If a count is truly needed, name it `totalResults` (§21.3.3, p. 293). The book's ch7 alternative is `resultCountEstimate` (§7.3.4, p. 110).
- **Anti-pattern: `offset`/`limit`** (§21.5, pp. 296–298). It leaks the storage model, gets slow at large offsets, and repeats or skips items under concurrent writes.

**Review smells:**
- `Task<List<T>>` / `IEnumerable<T>` / `repeated T` returned from a list endpoint with no paging, on a collection that can grow.
- `skip`/`take` or `page`/`pageSize` paging. If this is the project's convention it's an option to report, not a defect (see clients-and-conventions.md).
- `hasMore` computed from `results.Count < pageSize`.
- A token that is a plain integer offset.

**Book is silent on:** what `maxPageSize = 0` means (exercise only, p. 298). AIP-158 answers it: 0 means the default (*beyond the book*). Also silent on error codes for a bad size or an expired token.

**Fix-is-breaking note:** adding pagination to a list that has shipped is itself breaking (§2.4.2, p. 25). Say so in the finding. For a co-deployed frontend that changes in the same release, it is a coordinated change.

---

## Filtering (ch22, pp. 299–312)

**Applies when:**
- Clients need a subset of a list, and the collection may reach hundreds or thousands of items (§22.1, p. 300; §22.4, p. 311).

**Not when:**
- Filtering would need joins across resources or calls to external systems. The book rules these out (§22.3.2, pp. 306–307).
- The extra server cost buys little. The book says the benefit "almost certainly" outweighs the cost, but allows that some lists don't need filtering (§22.4, p. 311).

**Contract:**
- `filter: string` on the list request, next to the pagination fields (listing 22.8, pp. 310–311).

**Rules:**
- Use one string syntax across every list method that supports filtering (§22.3, p. 301; §22.3.1, p. 304).
- A filter is evaluated against a single resource. It must not fetch related resources (§22.3.2, pp. 306–307).
- No array indexes. Test membership instead (`"new" in tags`) (§22.3.2, pp. 307–308).
- Be strict. An unknown field or a type mismatch is an error naming the position. It must not silently match nothing (§22.3.2, pp. 308–309).
- Add capabilities through documented functions, such as `endsWith(title, "x")`, not wildcard syntax (§22.3.2, p. 310).
- The book doesn't mandate a language. It names CEL, JSONQuery, RQL and AIP-160 as examples (§22.3.2, p. 305).

**Review smells:**
- A growing set of typed query parameters (`?status=&authorId=&from=&to=`). This is common in .NET and a convention when it's already there. The book's option is a single `filter` string.
- A filter that silently ignores unknown fields.

**Book is silent on:** status codes for invalid filters, and ordering.

---

## Batch operations (ch18, pp. 254–269)

**Applies when** clients must act on several **known** resources in one call, with all-or-nothing semantics (§18.1, p. 255).

**Not when:**
- Looser guarantees are acceptable. List with a filter on ids is an alternative to batch get (§18.3.6, p. 262).
- Partial success is wanted. The book has no partial-success design (§18.4, p. 269).

**Contract:**
- `GET /{parent=..}/books:batchGet?ids=..` → `{ resources }`, in request order.
- `POST /books:batchCreate { requests: CreateBookRequest[] }` → `{ resources }`, in order.
- `POST /books:batchUpdate { requests: UpdateBookRequest[] }`.
- `POST /books:batchDelete { ids }` → empty (§18.3.6–18.3.9, pp. 261–266).
- Use `-` as the parent wildcard across parents (§18.3.5, p. 260).

**Rules:**
- **Atomic**: one failure fails the whole batch (§18.3.1, p. 257).
- Results come back in the same order as the requests (§18.3.3, p. 258).
- The URL targets the collection with `:batch<Method>` (§18.3.2, p. 257).
- A hoisted field (`parent`, `fieldMask`) that conflicts with a per-item value is an error, not an override (§18.3.4, p. 259).
- No batch list. No pagination. Document a size limit (§18.3, p. 256; §18.3.6, p. 262).
- Batch update uses POST, never PATCH (§18.3.9, p. 266).

**Review smells:** a batch endpoint returning per-item `{ success, error }` arrays.

---

## Criteria-based deletion / purge (ch19, pp. 270–277)

**Applies when** deleting by condition is an **absolute necessity**, and doing it as list plus batch delete is too slow or not atomic enough (§19.1, p. 271; §19.4, p. 277).

**Not when:** almost always. The book calls it "a dangerous method" (Summary, p. 277).

**Contract:**
- `POST /{parent=..}/books:purge { filter, force? }`.
- Without `force`: a preview, returning `purgeCount` (may be an estimate) and `purgeSample` ids.
- With `force: true`: deletes, and returns the exact `purgeCount` (§19.3, pp. 272–277).

**Rules:**
- The default is preview only. The flag is called `force`, not `validateOnly`, so that forgetting it is safe (§19.3.2, p. 274).
- The filter has the same semantics as list. An empty filter matches everything (§19.3.1, pp. 272–274).

---

## Anonymous writes (ch20, pp. 278–284)

**Applies when** you're ingesting analytical data points, such as metrics or events, that will never be fetched, updated or deleted one at a time (§20.2, p. 279).

**Not when:** the data is transactional, which most API data is (§20.4, p. 283).

**Contract:**
- `POST /{parent=..}/statEntries:write { entry }`, returning empty.
- Optional `:batchWrite` (§20.3, pp. 280–283).
- The response may be `202 Accepted` (§20.3.1, p. 283).

**Rules:**
- Return no resource and no LRO (§20.3.1, p. 282).
- Eventual visibility is fine (§20.3.1, p. 282).
- Use request deduplication if duplicates matter (§20.3.1, p. 283).

---

## Copy and move (ch17, pp. 239–253)

**Applies when** users must duplicate a resource, or move it to another parent, and standard methods can't do it (§17.1, p. 240).

**Not when:**
- "Avoid whenever possible": the pattern is hard to get right and risks losing data (§17.4, p. 252).
- A need for move usually signals a layout mistake, such as hierarchy where a reference belonged (§17.4, p. 253).

**Contract:**
- `POST /{id=..}:copy { destinationParent?, destinationId? }`.
- `POST /{id=..}:move { destinationId }`.
- Both return the new resource (§17.3.1, pp. 242–243).

**Rules:**
- Children move or copy with the resource (§17.3.2, p. 244).
- Copy follows create's rules on ids (§17.3.1, p. 242).
- An id collision returns 409. Never fall back silently to a generated id (§17.3.1, p. 242).
- The operation is atomic, or as atomic as storage allows (§17.3.6, p. 250).

---

## Import and export (ch23, pp. 313–331)

**Applies when** data has to move between the API and external storage, such as S3 or a file share, without being routed through a client (§23.1, pp. 314–315).

**Not when:**
- You need backup and restore. The book stresses that import/export is not that (§23.3.4, p. 322).
- Several resource types or parent/child trees are involved (§23.4, p. 330).

**Contract:**
- `POST /{parent=..}/messages:export { outputConfig, dataDestination, filter }` → LRO.
- `POST /{parent=..}/messages:import { inputConfig, dataSource }` → LRO (§23.3.1, p. 317; §23.3.9, pp. 328–330).

**Rules:**
- Keep transport config (source/destination) separate from transformation config (format/compression) (§23.2, p. 316).
- Use one subtype per storage system, never shared fields (§23.3.2, p. 318).
- Export supports `filter`. Import doesn't (§23.3.8, pp. 327–328).
- Per-record `importRequestId` makes import retries safe (§23.3.7, p. 326).
