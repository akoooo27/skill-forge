# Pattern cards: safety and security (ch25–30)

The card format is the same as in `methods.md`. Chapter 24 (versioning) has its own file, `compatibility.md`.

## Contents

- Request deduplication (ch26)
- Request retrial (ch29)
- Request validation (ch27)
- Soft deletion (ch25)
- Resource revisions (ch28)
- Request authentication (ch30)

---

## Request deduplication (ch26, pp. 371–382)

**Applies when:**
- A non-idempotent method (create, send, charge, submit, any POST custom method with an effect) is called over a network where responses get lost.
- The client then can't tell whether the work happened (§26.1, pp. 372–373).
- Retrying would duplicate an order, a payment or an email. This is the "duplicated side effects" case in the convention rule.

**Not when:**
- The method is idempotent: get, update with a field mask, idempotent custom methods (§26.1, p. 372).
- Duplicates are harmless for this API. The book's advice is to start with the sensitive methods and extend from there (§26.4, p. 382).

**Contract** (listing 26.1, p. 374):
```
CreateOrderRequest { resource: Order, requestId?: string }
```
**Rules:**
- The **client chooses** the request id. It is optional, random, and in the same format as resource ids (§26.3.1, p. 374).
- If the id is missing, process the request normally (§26.3.1, p. 375).
- If the id is malformed, return 400 (§26.3.1, p. 375).
- A duplicate returns the **original cached response**, not an "already done" error (§26.2, p. 373; §26.3.2, p. 375).
- The cached response is deliberately stale. Don't refresh it (§26.3.3, p. 378).
- Store a fingerprint of the request. The same id with a different body returns **409** (§26.3.4, pp. 378–379).
- Never derive the id from a hash of the body, because then clients can't choose to send the same request twice (§26.3.1, p. 375).
- Cache entries live about 5 minutes, and the timer resets on each hit (§26.3.5, p. 380).
- Make `requestId` required if duplicates are critical (§26.4, p. 382).

**Review smells:**
- `POST /payments`, `POST /orders`, `POST /orders/{id}:submit` or `POST /emails:send` with no request id, on an API whose clients retry. That includes mobile clients and any client using Polly or `Microsoft.Extensions.Http.Resilience` retry policies.
- An `Idempotency-Key` header that the server ignores.

**Header versus field:**
- The book puts `requestId` in the request body and says nothing about a header version (ch26 Silent).
- If the project already uses an `Idempotency-Key` header, that's the convention: keep it, and check the same rules (client-chosen, cached response, fingerprint).

**Book is silent on:**
- Two identical requests in flight at the same moment.
- Whether error responses are cached.
- What happens when the cache is down (exercise 3, p. 382).

**.NET note:** ASP.NET Core has no built-in request deduplication (stacks/dotnet.md §4). The contract field is the design decision. The cache behind it is implementation, so mention it in one sentence.

---

## Request retrial (ch29, pp. 405–415)

**Applies when:**
- Calls can fail transiently and clients need to know whether to retry, and when (§29.1, p. 406).
- The server knows when a retry would succeed, e.g. under rate limiting (§29.2.2, p. 407).

**Not when:** the book sees no real drawbacks, apart from depending on clients to behave (§29.4, pp. 414–415).

**Contract:**
- **Retriable:** 408, 421, 425, 429, 503 (Table 29.1, p. 408).
- **Not retriable:** 403, 405, 412, 501 (Table 29.2, p. 409).
- **Maybe retriable, only if the retry is safe:** 500, 502, 504 (Table 29.3, p. 409).
- `Retry-After` given in **seconds**, not as a date (§29.3.3, pp. 412–413).

**Rules:**
- Clients back off exponentially: start at 1 s, double each time, cap at 32 s, give up after 10 retries, and add jitter (§29.3.2, pp. 410–412).
- When `Retry-After` is present, wait exactly that long (§29.2.2, pp. 407–408).
- Make "maybe" errors safe to retry with request ids (§29.3.1, p. 409).

**Review smells:**
- Rate limiting that rejects with 503 and no `Retry-After`.
- Rate limiting that sends `Retry-After` as an HTTP date.

**.NET note:**
- The rate limiter rejects with **503** by default. Set `RejectionStatusCode = 429`.
- `Retry-After` is sent only if `OnRejected` copies `MetadataName.RetryAfter` into the header.
- See stacks/dotnet.md §4.

---

## Request validation (ch27, pp. 383–389)

**Applies when:**
- Methods are dangerous and users want a dry run (§27.1, p. 384).
- Methods are expensive, including read-only ones such as heavy queries (§27.3, p. 386).

**Not when:** it is "rarely a hard necessity", more a convenience. It's fine to support it on some methods only (§27.4, p. 389; §27.3, p. 386).

**Contract:** `validateOnly?: boolean` on the request, defaulting to false (§27.2, p. 385).

**Rules:**
- Return the same errors the real call would return (§27.2–27.3, p. 385).
- Make the response as realistic as possible. Leave fields that can't be known, such as generated ids, blank (§27.3, p. 386).
- A validation request must be completely safe and idempotent. Skip external dependencies that have no validation mode of their own (§27.3, p. 386; §27.3.1, p. 387).

---

## Soft deletion (ch25, pp. 357–370)

**Applies when** users or scripts may delete by mistake and need to undo it (§25.1, p. 358).

**Not when:**
- Regulation requires immediate, real deletion (§25.4, p. 369).
- Also note: **adding** soft delete to an API that already hard-deletes may break clients. Treat it as potentially breaking (§25.3.8, p. 368).

**Contract:**
- `deleted: bool` (output only) and `expireTime`.
- Delete now **returns the resource**.
- List excludes deleted resources unless `includeDeleted=true`.
- Get still returns deleted resources.
- `POST /{id}:undelete` returns the resource. `POST /{id}:expunge` returns empty (§25.3.1–25.3.5, pp. 360–366).

**Rules:**
- Deleting an already-deleted resource, or undeleting one that isn't deleted, returns **412** (§25.3.2–25.3.3, p. 364).
- Expunge is its own method, not a `?expunge=true` flag (§25.3.4, p. 365).
- Batch delete inherits soft-delete behavior (§25.3.7, pp. 367–368).

---

## Resource revisions (ch28, pp. 390–404)

**Applies when** users need history and rollback: contracts, legal filings, purchase orders, campaigns (§28.1, p. 391). Also when someone must refer to the exact state they saw, for example the text a customer signed. A revision id pins it (*beyond the book, own reading of §28.1*).

**Not when:** "if resource revisioning can be avoided in an API, it certainly should be" (§28.4, p. 403). An audit log of who changed what, with no rollback, isn't revisions. Neither is an `updateTime` (*own rule*).

**Contract:**
- Two fields on the resource itself: `revisionId` (string) and `revisionCreateTime`. Every create sets them, and a plain get returns the latest revision (§28.2, pp. 391–392; §28.3.2, p. 394).
- Get a specific revision through the standard get, with `@`: `GET /books/1@{revisionId}`. The response `id` equals the requested id, and `revisionId` is always filled (§28.3.3, pp. 397–398).
- `GET /books/1:listRevisions`: a custom list that takes the resource `id` (not `parent`) plus `maxPageSize`/`pageToken`, and returns `results` and `nextPageToken`, newest first (§28.3.4, pp. 398–399).
- `POST /books/1:restoreRevision` with `revisionId` in the body. It returns the new latest revision (§28.3.5, pp. 399–400).
- `DELETE /books/1@{revisionId}:deleteRevision`: the HTTP verb is DELETE, and the path carries the full revision id. Revisions are hard deleted (§28.3.6, p. 401).

**Rules:**
- Revision ids are random and opaque. Don't use counters, because deleting a revision leaves a visible gap that reveals the deletion. Timestamps can collide (§28.3.1, pp. 392–393).
- Pick one creation strategy for all revisable resources. The usual one is implicit: a new revision on every change (§28.3.2, pp. 394–395).
- Restore copies the old revision into a **new** revision, with a new id and the current time. It never rewrites or reorders history. Make it one atomic call rather than leaving clients to do get + update (§28.3.5, p. 400).
- Never overload the standard delete with a revision id; a mix-up deletes the whole resource. Use `:deleteRevision`. Deleting the current revision fails with 412 Precondition Failed or similar (§28.3.6, p. 401).
- Keep revisions to a single resource, not its children (§28.3.7, p. 402).

**Smells:**
- Incrementing version numbers.
- A "revert" that overwrites the current record.
- `DELETE /books/1?revision=3`.
- History kept in a separate `/history` resource that can't be fetched with the normal get.
- A reference meant to be stable (signing, approval) that stores only the resource id.

**Silent:** how long to keep revisions and how to compute diffs between them. The book doesn't address either, so say so.

**.NET:** the `@` form routes as a complex segment in minimal APIs, controllers and gRPC transcoding, and it was built and run (see stacks/dotnet.md §2–3).

---

## Request authentication (ch30, pp. 416–430)

**Applies when** you need proof of origin, integrity **and nonrepudiation**: third parties must be able to verify requests, or the domain is sensitive, e.g. health or finance audits (§30.1, p. 417; §30.4, p. 429).

**Not when:** nonrepudiation is only "nice to have". Then HMAC or OAuth 2.0 tokens over TLS are valid choices (§30.4, p. 429).

**Contract:**
- The client generates an RSA key pair and registers only the public key.
- Each request carries `Digest` (SHA-256 of the body) and `Signature` headers. The signature covers `(request-target)`, `host`, `date` and `digest` (§30.3.1–30.3.5, pp. 419–426).

**For most .NET APIs:** authentication is JWT bearer or cookies, configured in the host. That isn't part of the contract this skill designs, except for which endpoints require authentication. Mention ch30 only when the requirement asks for nonrepudiation.
