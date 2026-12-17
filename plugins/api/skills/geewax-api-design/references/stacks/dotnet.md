# .NET stack notes: ASP.NET Core and gRPC

Nothing in this file is from the book (*beyond the book*). It is how the book's contract ideas look in ASP.NET Core and gRPC.

How the content was checked:
- Every mapping in §2 and §3 was built and called in a scratch project on .NET SDK 11.0.101, with Grpc.AspNetCore 2.85.0 and Microsoft.AspNetCore.Grpc.JsonTranscoding 11.0.1.
- Every platform claim in §4 was checked against Microsoft Learn on 2026-12-17.

Read the project's own `.csproj` and `Program.cs` for its actual versions before relying on version-specific behavior.

## Contents

1. Reading the contract from the project
2. Book URL conventions in ASP.NET Core routing (built)
3. gRPC and JSON transcoding (built)
4. What .NET provides and what it doesn't
5. JSON wire-format facts that affect compatibility

---

## 1. Reading the contract from the project

| Form | Where the contract lives | Conventions to note |
|---|---|---|
| **Controllers** | `[ApiController]` classes: `[Route]` on the class, `[HttpGet("...")]` on actions, action parameters (`[FromQuery]`, `[FromRoute]`, `[FromBody]`), return types (`ActionResult<T>`, `IActionResult`, `Results<...>`) | Route template style, id parameter names, `[ProducesResponseType]` status codes, DTO suffixes (`Request`/`Response`/`Dto`) |
| **Minimal APIs** | `MapGroup(...)` and `MapGet/MapPost/...` calls, often in `*Endpoints.cs` extension methods; handler parameters; `[AsParameters]` records; `TypedResults` / `Results<T1,T2>` return types | Group prefixes, `.WithName()`, `.Produces<>()`, filters, `.RequireAuthorization()` |
| **gRPC** | `.proto` files (`<Protobuf Include=...>` in the csproj): `service`, `rpc`, `message`, field numbers, `option (google.api.http)` if transcoded | Package and version (`library.v1`), request/response message naming, resource-name fields, `google.protobuf.FieldMask`, `Empty` |

Also check:
- **JSON options:** `ConfigureHttpJsonOptions` for minimal APIs, `AddControllers().AddJsonOptions(...)` for MVC. Converters, naming policy and number handling change the wire format.
- **Error format:** ProblemDetails or a custom envelope.
- **OpenAPI:** `AddOpenApi()` / `MapOpenApi()`. A published document is evidence of external clients.
- **Versioning:** `Asp.Versioning.*` packages, `/v{version}` routes.

For **reviewing a diff**, separate what's new from what shipped. Use `git log` or `git diff` against the base branch, release tags, and any checked-in OpenAPI or proto snapshots.

## 2. Book URL conventions in ASP.NET Core routing (built)

| Book form | Minimal API (verified) | Controller (verified) | Notes |
|---|---|---|---|
| Get: `GET /publishers/{p}/books/{b}` | `group.MapGet("/{bookId}", ...)` on `MapGroup("/publishers/{publisherId}/books")` | `[Route("publishers/{publisherId}/books")]` + `[HttpGet("{bookId}")]` | — |
| Custom method on a resource: `POST /books/{b}:archive` | `group.MapPost("/{bookId}:archive", ...)` | `[HttpPost("{bookId}:archive")]` | Complex segment. `POST /books/b1/archive` (slash) does **not** match. |
| Custom method on a collection, e.g. batch update: `POST /publishers/{p}/books:batchUpdate` | `app.MapPost("/publishers/{publisherId}/books:batchUpdate", ...)` (**full literal path**) | `[HttpPost("~/publishers/{publisherId}/books:batchUpdate")]` | `group.MapPost(":batchUpdate")` and `[HttpPost(":batchUpdate")]` under a `.../books` prefix **don't route** where you expect: the prefix adds a `/`, so they answer at `.../books/:batchUpdate`. |
| Batch get (book §18.3.6, p. 261: GET, ids in the query): `GET /publishers/{p}/books:batchGet?ids=b1&ids=b2` | `app.MapGet("/publishers/{publisherId}/books:batchGet", (string publisherId, string[] ids) => ...)` | `[HttpGet("~/publishers/{publisherId}/books:batchGet")]` with `[FromQuery] string[] ids` | Repeated `ids=` binds to the array. Coexists with `GET .../books` and `GET .../books/{bookId}`. |
| Create beside a collection verb | `MapPost("/books")` and `MapPost("/books:batchCreate")` | same | Both coexist (verified). |
| A request whose verb has no colon route falls through to `/{bookId}` | optional: `/books/{bookId:regex(^[A-Za-z0-9-]+$)}` | optional: `{bookId:regex(^[[A-Za-z0-9-]]+$)}` | **When it happens:** only for a verb with no matching colon route. `GET /books/b1:archive`, where `:archive` is POST-only, binds get with `bookId = "b1:archive"`, and that handler answers 404 rather than 405. **When it doesn't:** a colon route for the same verb wins over `/{bookId}` with no constraint at all. `GET /books/b1:listRevisions` reaches `:listRevisions` (verified for minimal APIs and controllers), because a segment with a literal part outranks a bare parameter. So adding a custom method never requires touching the existing id routes. In a design task, leave shipped routes as they are and mention a constraint only as optional hardening. If you do add one: controllers double `[`/`]` in attribute routes, minimal APIs don't; `:` can't appear inside an inline constraint, so `regex(^[^:]+$)` breaks routing; validating the id in the handler also works (book §6.4.4: reject invalid ids). A constraint failure is a 404 (see below). |
| Repeated `fieldMask` query (book §8.3.1) | `[FromQuery] string[]? fieldMask` binds `?fieldMask=a&fieldMask=b` → `["a","b"]` | same | `?fieldMask=a,b` binds to one element, `"a,b"`; it is not split. |
| Pagination query | `[AsParameters] ListBooksRequest(int? MaxPageSize, string? PageToken, string? Filter)` binds `?maxPageSize=5&pageToken=…` | `[FromQuery]` on a request class | `maxPageSize=abc` gets 400 automatically. Negative values need explicit validation (book §21.3.1). |
| Specific revision (book §28.3.3): `GET /books/{b}@{rev}` | `group.MapGet("/{bookId}@{revisionId}", ...)` next to `/{bookId}` and `/{bookId}:listRevisions` | `[HttpGet("{docId}@{revisionId}")]` | Complex segment. `b1@r9x` and `b1%40r9x` both bind `bookId = "b1"`, `revisionId = "r9x"`, and the plain get still matches `b1`. |

**Probing a colon or `@` route yourself.** These mappings were built and run, so a quick local test that disagrees most likely has a broken test, not a broken route. One trap: some shells (zsh, for example) read `$id:archive` as `$id` plus the modifier `:a`, even inside double quotes, so the request goes to a mangled path such as `/books/…/b1rchive`. Write `${id}:archive`. If a colon route still seems to fail, report the exact request and response; don't present it as a contract finding.

**405 versus 404** (book §7.3.1, p. 107: use 405 for an unsupported method, never 404):
- ASP.NET Core returns **405** on its own when a request's path matches an endpoint but its verb doesn't. Verified: POST-only `/books` answers GET with 405; GET-only `/shelves/{id}` answers DELETE with 405.
- Two exceptions were observed:
  1. If a same-verb route matches the path but its **route constraint** rejects the value, the result is **404**. Learn: constraints run after path matching, and a constraint failure produces 404.
  2. In an app that also maps **gRPC services**, two-segment paths returned 404 instead of 405 for unmapped verbs. This was observed, not documented.

  So don't promise 405 in the contract without checking.

## 3. gRPC and JSON transcoding (built)

Setup:
- `AddGrpc().AddJsonTranscoding()`.
- `<IncludeHttpRuleProtos>true</IncludeHttpRuleProtos>`.
- `import "google/api/annotations.proto"`.

| Book form | `.proto` (verified) | Result |
|---|---|---|
| Get by resource name | `get: "/v1/{id=publishers/*/books/*}"` | `id = "publishers/p1/books/b1"` (the whole name, as the book's ids are) |
| List under a parent | `get: "/v1/{parent=publishers/*}/books"`; request fields `max_page_size`, `page_token`, `filter`; response `repeated Book results`, `string next_page_token` | Query params are **camelCase** (`maxPageSize`, `pageToken`) |
| Update with field mask | `patch: "/v1/{resource.id=publishers/*/books/*}" body: "resource"`; `google.protobuf.FieldMask field_mask` | `?fieldMask=title` and `?fieldMask=title,subtitle` work. **`?fieldMask=a&fieldMask=b` gets 400** ("Can't set multiple values onto a non-repeating field"). `FieldMask.Merge(source, target)` copies only masked fields. |
| Book's repeated-param mask | `repeated string field_mask` | `?fieldMask=a&fieldMask=b` works |
| Custom method | `post: "/v1/{id=publishers/*/books/*}:archive" body: "*"` | Works |
| Specific revision (book §28.3.3) | the plain get binding `get: "/v1/{id=publishers/*/books/*}"` | `/v1/publishers/p1/books/b1@r9x` gives `id = "publishers/p1/books/b1@r9x"`. The `*` segment includes `@`, so the service splits off the revision. |
| Delete | `delete: "/v1/{id=...}"` returning `google.protobuf.Empty` | 200 with `{}` |
| Optional scalar with presence | `optional string subtitle = 3;` | Compiles. Presence lets you tell "not sent" from "empty" (book §5.1.1) |

Transcoding limits (Learn: "Configure HTTP and JSON for gRPC JSON transcoding"):
- No route constraints, default values, optional parameters or complex segments in ASP.NET Core's sense. Custom-verb suffixes still work through HttpRule's own `:verb` syntax, as built above.
- Request fields not bound by the route or body become query parameters.
- Only server streaming is supported.

## 4. What .NET provides and what it doesn't

| Concern (book chapter) | Built in? | Facts (Learn, 2026-12-17) |
|---|---|---|
| Pagination (ch21) | **No** | No API pagination primitives. OData has its own paging in a separate package. The book's token contract is yours to define. |
| Filtering (ch22) | **No** | Same as above; OData is the only packaged option. |
| Partial update (ch8) | Partial | `Microsoft.AspNetCore.JsonPatch.SystemTextJson` (`JsonPatchDocument<T>.ApplyTo`, .NET 10+), which Learn says carries security risks. **No JSON Merge Patch.** gRPC has `FieldMask` with `Merge`. System.Text.Json can't tell a missing property from `null` (both become `null`), so implicit masks need extra work; an explicit `fieldMask` parameter is simpler. |
| Request dedup (ch26) | **No** | No built-in idempotency keys. Meanwhile `Microsoft.Extensions.Http.Resilience`'s `AddStandardResilienceHandler()` **retries all HTTP methods by default, POST included** (3 retries on 408/429/5xx, honoring `Retry-After`), unless the client calls `options.Retry.DisableForUnsafeHttpMethods()`. .NET clients of your API may therefore retry creates without anyone deciding to. |
| Retries and `Retry-After` (ch29) | Partial | The rate limiter rejects with **503** by default; set `RejectionStatusCode = 429`. `Retry-After` is sent only if `OnRejected` copies `MetadataName.RetryAfter` into the header. `ConcurrencyLimiter` gives no retry-after. The old `Microsoft.AspNetCore.ConcurrencyLimiter` middleware is removed in .NET 11. |
| Request validation (ch27 is `validateOnly`, different) | Model validation only | Minimal APIs: `builder.Services.AddValidation()` (DataAnnotations; returns 400; async validators in .NET 11; `DisableValidation()` per endpoint). MVC: `[ApiController]` automatic 400. **None of these implement `validateOnly`**, the book's dry-run flag, which is a contract field you add. Unknown JSON properties are ignored unless `UnmappedMemberHandling = Disallow`. |
| Versioning (ch24) | **No** | Not in ASP.NET Core. The separate `Asp.Versioning.Http` (minimal APIs) and `Asp.Versioning.Mvc` packages provide URL, query, header and media-type versioning. The Azure Architecture Center ("Best practices for RESTful web API design") lists URI, query string, header and media-type versioning, plus "no versioning". The book covers policy, not wire form. |
| Request authentication (ch30) | Different model | `AddAuthentication().AddJwtBearer()` + `UseAuthentication`/`UseAuthorization`. Configuring authentication doesn't protect endpoints by itself: use `RequireAuthorization()`, `[Authorize]` or a fallback policy. No built-in HTTP message signatures of the ch30 kind. |
| OpenAPI | Yes | `Microsoft.AspNetCore.OpenApi` (`AddOpenApi`/`MapOpenApi`). .NET 11 defaults to OpenAPI 3.2. Build-time generation via `Microsoft.Extensions.ApiDescription.Server`. |
| Polymorphic DTOs (ch16) | Yes | `[JsonPolymorphic]`/`[JsonDerivedType]`. The default discriminator property is `$type`, configurable with `TypeDiscriminatorPropertyName`. The discriminator name and values are contract. |

## 5. JSON wire-format facts that affect compatibility

All of these were observed in the scratch project unless marked as Learn:

- **Default System.Text.Json web options:**
  - camelCase property names.
  - **enums as integers**: `"color": 1`.
  - **`long` as a JSON number**: `9007199254740993` is emitted as a number, and JavaScript clients lose precision above 2^53 (book §5.3.3, pp. 71–72).
- `JsonStringEnumConverter` + `JsonNumberHandling.WriteAsString` produces `{"color":"Blue","big":"1"}`. Changing either on a shipped API changes the wire format.
- **Renaming a C# DTO property renames the JSON field.** Pin the wire name with `[JsonPropertyName]` when refactoring.
- **Missing versus null** (Learn, "Respect nullable annotations"): .NET has no `undefined`, so `{}` and `{"x":null}` both give `x == null`. Verified with a PATCH body.
- **gRPC transcoding JSON** (Learn): enums as **strings** by default (`WriteEnumsAsIntegers = false`), `int64` as numbers by default (`WriteInt64sAsStrings = false`). `json_name` overrides a field's JSON name.
- **Unknown request properties** are ignored by default (Learn). That matches the book's "ignore irrelevant fields" for polymorphic resources (§16.3.2, p. 232) and for field masks (§8.3.7, p. 137).
