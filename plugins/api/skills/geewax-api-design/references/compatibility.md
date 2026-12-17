# Compatibility and versioning

Use this file whenever a change touches a contract that has already shipped. In a review it runs **first**, because breaking changes lead the report.

Chapter 24 is a decision framework, not a catalog. It says outright that what counts as breaking depends on the API's users. It classifies only a few changes, and it is silent on removing fields, changing types and adding enum values. So this file keeps two columns:
- **Book:** what Geewax says, cited.
- **Beyond the book:** AIP-180 (https://google.aip.dev/180), or an own rule, labeled as such.

## Contents

1. First questions
2. The book's framework
3. Change table
4. .NET- and protobuf-specific traps
5. Is the fix itself breaking?
6. Versioning strategies (when the question is "how do we version")

---

## 1. First questions

1. **Has it shipped?** A field added and renamed within the same unmerged PR breaks nobody. Look at the base branch, the release tags, and any published OpenAPI or proto file.
2. **Who's affected?** Use the client class from `clients-and-conventions.md`. The book's starting test is whether existing client code would break (§24.2.2, p. 338), and whose code that is matters.
3. **Is there a stated compatibility policy?** If so, apply it. The book asks every API to publish one (§24.2.2, pp. 338–339).

## 2. The book's framework (ch24, pp. 335–356; ch2)

- **Basic test:** a change is backward incompatible if existing client code stops working (§24.2.2, p. 338).
  - Two server versions are compatible if swapping one for the other goes unnoticed by existing clients (§24.2, p. 337).
- **But the answer depends on the users:** a data warehouse and an IoT fleet need different policies (§24.2.2, p. 338; Summary p. 356).
- **Rigidity times audience:** a public API is the worst case for change. A private one leaves more room to change (§2.2, pp. 17–18, Table 2.2).
- **Some user can always prove a change breaks them.** Ask whether that user could reasonably expect the behavior to be supported (§24.2.2, p. 344).
- "Users will deal with it" is not acceptable. "Never change anything" isn't possible either (§24.1, p. 336).

Changes the book does classify:

| Change | Book's position | Citation |
|---|---|---|
| Rename a field | "Almost always" backward incompatible: needs a major version | §24.3.3, p. 349; §2.2, p. 17 |
| Add a field | Can affect strict or constrained clients, so it depends on the users. Under a policy that calls it compatible, it's a minor version | §24.2.2, p. 339; §24.3.3, p. 349 |
| Add a resource or method | Unlikely to break code, but can still matter (e.g. a backup tool missing the new resource) | §24.2.2, p. 339 |
| Add a resource that constrains existing ones (blocks a delete) | "Could be a bad choice" | §24.2.2, p. 339 |
| Add pagination to an existing list | Breaking: old clients miss later pages | §2.4.2, p. 25 |
| Add soft deletion where delete was hard | Assume possibly breaking; a major version is acceptable | §25.3.8, p. 368 |
| Fix a bug that returned 500 | Usually compatible | §24.2.2, p. 340 |
| Fix a bug so a call newly fails (a 200 that should have been a 400) | Someone probably depends on it. Making calls newly fail is "probably not a great idea" for stability-focused users | §24.2.2, p. 340 |
| Change computed results (precision, ML model) | Depends; treat as breaking if users need stable results | §24.2.2, pp. 340–342 |
| Big latency change (100 ms to 10 s) | May be breaking | §24.2.2, p. 342 |
| Semantic changes (permissions, ordering, rate-limit policy) | No blanket rule: weigh the effect on users | §24.2.2, pp. 343–344 |
| Change a default value | Asked as exercise 1, never answered | §24.5, p. 355 (silent) |
| Remove a wildcard capability (e.g. cross-parent batch get) | Breaking | §18.3.6, p. 262 |
| Change a page-token format that clients could decode | Breaking, which is why tokens must be opaque | §21.3.2, p. 291 |
| Change an error message that clients parse | Breaking, which is why errors need machine codes | §10.3.4, p. 165 |

## 3. Change table

Verdicts are for a **public/partner or internal-multi** API. For **co-deployed** clients, see section 5 and `clients-and-conventions.md`.

| Change | Verdict | Source |
|---|---|---|
| Rename a JSON field or C# DTO property; rename a proto field (JSON name changes) | Breaking | Book §24.3.3, p. 349 |
| Remove a field, method, route or enum value | Breaking. The book is silent | AIP-180 (beyond the book) |
| Change a field's type (`int`→`string`, `int32`→`int64`, `string`→object), even when wire-compatible | Breaking. The book is silent | AIP-180 (beyond the book) |
| Change a field's format or serialization (enum int→string, number→string, date format) | Breaking. The book is silent | AIP-180 (beyond the book) |
| Add an **optional** request field whose default keeps old behavior | Compatible | Book §24.3.3, p. 349 (policy-dependent); AIP-180 |
| Add a **required** request field, or start rejecting what was accepted (new validation, tighter bounds) | Breaking | Book §24.2.2, p. 340 (newly failing calls); AIP-180 (no new required fields) |
| Add a response field | Usually compatible; check for constrained clients | Book §24.2.2, p. 339 |
| Add an enum value to a response field | Risky: old clients may not handle the new value. The book prefers strings for this reason (§5.5, p. 76) | AIP-180 ("with caution") |
| Change a default, or behavior when a field is omitted | Breaking. The book asks but doesn't answer | AIP-180 (beyond the book) |
| Change a route, a verb, or a resource-name pattern | Breaking | Book §24.2.2 test; AIP-180 (resource names) |
| Move a field into or out of a proto `oneof` | Breaking | AIP-180 (beyond the book) |
| Move a message to another proto file or package | Breaking for generated code | AIP-180 (beyond the book) |
| Change a status code for an existing outcome | Breaking if clients branch on it. The book is silent on status codes as contract | Own rule, from the §24.2.2 test |
| Add a new method, route or resource | Compatible | Book §24.2.2, p. 339 |
| Stop populating a response field that used to be populated | Breaking | AIP-180 (beyond the book) |

## 4. .NET- and protobuf-specific traps (beyond the book)

These were verified in a scratch project; see `stacks/dotnet.md`.

- **Renaming a C# property renames the JSON field** under the default camelCase policy. A refactoring rename is an API break. If the C# rename is needed, pin the old wire name with `[JsonPropertyName("oldName")]`.
- **Changing `JsonSerializerOptions` globally** breaks every endpoint at once. Examples: adding `JsonStringEnumConverter`, changing the naming policy, `NumberHandling`.
- **Proto field numbers (own rule):**
  - Never change or reuse a field number.
  - When removing a field, add `reserved <number>;` and `reserved "<name>";`, so the number and name can't be reused.
  - On the binary wire a field is its number. In JSON (transcoding) it is its name, so a proto rename breaks JSON clients and generated code even though binary clients are fine.
  - AIP-127 says `json_name` should not be used except for compatibility, which is what this case is.
- **Serializer defaults differ between stacks.**
  - gRPC JSON transcoding writes enums as **strings** by default (`GrpcJsonSettings.WriteEnumsAsIntegers = false`), while System.Text.Json writes C# enums as **integers**.
  - Both write 64-bit integers as JSON numbers by default (`WriteInt64sAsStrings = false`; STJ has no string handling unless `NumberHandling` is set).
  - So moving an endpoint between controllers and transcoding, or flipping either setting, changes the wire format.
- **Nullable reference annotations:** with `RespectNullableAnnotations` enabled, making a request property non-nullable makes explicit `null` fail. That is a new validation failure, so it's breaking.

## 5. Is the fix itself breaking?

Every review finding states this, because the fix may cost more than the defect. Common cases:

| Defect | Fix | Fix is breaking? |
|---|---|---|
| Shipped list with no pagination | Add `maxPageSize`/`pageToken`/`nextPageToken` | **Yes** (§2.4.2, p. 25). Options: a new paginated method or version; or, for co-deployed clients, change client and server together |
| Shipped PUT used as an update | Add PATCH with a field mask, keep PUT | No (adds a method) |
| Shipped PUT used as an update | Change PUT's semantics to partial | Yes (semantic change, §24.2.2) |
| Shipped create with no `requestId` | Add optional `requestId` | No (optional field, default unchanged) |
| Field renamed in this PR, before release | Revert the rename | No |
| Field renamed in this PR, already shipped | Revert, or add the new name and keep the old one | No for the revert. Adding while keeping the old name is also compatible |
| Integer enum serialization | Switch to strings | **Yes**, unless done in a new version |
| Integer ids on a shipped API | Switch to string ids | **Yes**. Usually report as an option only (convention rule) |

## 6. Versioning strategies (ch24.3, pp. 344–351)

The book names three popular strategies and doesn't pick one (§24.3.3, p. 351):

| Strategy | Shape | Fits | Citation |
|---|---|---|---|
| Perpetual stability | v1, v2…; compatible changes go into the current version, breaking ones wait for the next | Most users; a stable API that still ships features | §24.3.1, pp. 345–346 |
| Agile instability | Preview → Current → Deprecated → Deleted, with exactly one Current and one Preview; a declared deprecation window | Active users who upgrade often | §24.3.2, pp. 346–349 |
| Semantic versioning | major.minor.patch | Many audiences; costly to run many versions | §24.3.3, pp. 349–351 |

- Every version that won't live forever needs a published deprecation policy (§24.3, p. 344).
- **Where the version goes on the wire** (path, header, query, media type) isn't covered by the book (§24.2, p. 336). Use the project's existing scheme. If there's none, see `stacks/dotnet.md` §4: the `Asp.Versioning` packages, and the Azure Architecture Center's list of options.
