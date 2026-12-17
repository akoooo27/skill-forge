# Clients and conventions

Two judgments shape every output: **who the clients are**, and **whether the project's existing convention overrides the book**.

The book gives the reasoning behind both:
- Change difficulty depends on rigidity and audience (§2.2, pp. 17–18, Table 2.2).
- What counts as breaking depends on users' expectations (§24.2.2, p. 338).
- Predictability comes from repeated patterns (§1.4.4, p. 12).

The book does **not** give a procedure or a weighting table. Everything below is *beyond the book (own rule)*, built on those citations, and is listed in `beyond-the-book.md`. AIP-180 makes the same point: an API with a limited consumer base (your own team, or clients you can force to update) should "carefully consider" its own requirements (https://google.aip.dev/180, *beyond the book*).

## 1. Establish the client class

Look for evidence in this order, and stop at the first clear answer:

1. **The task says so**, e.g. "partner integration", "public API", "only our React app calls this".
2. **The repo says so:**
   - A frontend project in the same solution or repo (`ClientApp/`, `web/`, an SPA proxy, `UseSpa`), deployed from the same pipeline.
   - CORS policies naming one origin.
   - Published OpenAPI documents, client SDK projects, `.proto` files shipped in a NuGet or contracts package, API-key or partner onboarding docs.
   - Versioned routes (`/v1/`), or `Asp.Versioning` packages. Both suggest clients you can't upgrade.
3. **Otherwise, assume** *internal-multi* and say so in the first line of the output. It's the middle option: it neither waves through breaking changes nor overstates them.

| Client class | Meaning | Lifetime question |
|---|---|---|
| **public/partner** | External developers you can't make upgrade | How long is the published deprecation window? |
| **internal-multi** | Several teams or services in your organization, deployed on their own schedules | Can every consumer be coordinated? |
| **co-deployed** | A single client (usually a SPA or a BFF) built and released together with this API | Are there cached clients that outlive a deploy (mobile apps, offline PWAs, long-lived tabs)? |

Mobile apps are never co-deployed, even when built by the same team: old app versions stay installed for months.

## 2. Weighting findings by client class

Severity has three levels: **high** (fix before merge), **medium** (fix soon or decide explicitly), **low** (option or note).

| Finding type | public/partner | internal-multi | co-deployed |
|---|---|---|---|
| Breaking change to shipped surface | high | high (medium if every consumer is named and coordinated) | low: say it's a coordinated change and list the client files to update |
| Missing pagination on a growing list (adding it later is breaking) | high | medium | medium: the cost is load and latency, not compatibility |
| Data loss: replace-style update, truncation, missing-vs-null confusion | high | high | high: data loss doesn't depend on who the client is |
| Duplicated side effects: non-idempotent call with no dedup, retried by clients | high | high | medium to high, depending on whether the client retries (mobile, flaky networks, Polly) |
| Security gap: enumerable private ids, leaky 403/404, authorization missing on an endpoint | high | high | high |
| Lens departures (naming, types, layout) in new surface | medium | medium | low |
| Book-versus-convention difference with no harm | low (option) | low (option) | low (option) |

**Co-deployed rule:** say so in the first line. Rank compatibility findings lower, and say why: the client ships in the same release. Still report data loss, duplicated side effects and security at full weight.

## 3. When the book and the project disagree

**Default: follow the project in new work. Report the book's view as an option.**

The reason comes from the book itself: consistency across the API is what makes it predictable (§1.4.4, p. 12). A new endpoint that follows the book while its neighbors don't is a new inconsistency.

How to spot a convention:
- The same choice appears in **two or more** existing endpoints. One endpoint is an accident, not a convention.
- Typical .NET conventions:
  - `page`/`pageSize` or `skip`/`take` paging.
  - `int`/`Guid` ids.
  - `{id}` route names.
  - `/resource/{id}/action` slash actions.
  - typed query filters.
  - ProblemDetails errors.
  - `PUT` for full updates alongside `PATCH`.
  - enum-as-string JSON.

Override the convention **only** for one of the three harms:
1. **Data loss.** Example: the convention is a PUT-only update, and the new resource gains fields that stale clients will wipe (§8.1.2, pp. 124–125). Fix the new endpoint to be partial. Report the existing ones.
2. **Duplicated side effects.** Example: the convention is plain `POST` creates, and the new endpoint charges money or sends messages (§26.1, pp. 372–373; §7.3.2, p. 108). Add `requestId` (or the project's idempotency-key header, if it has one) to the new endpoint.
3. **Security gap.** Example: sequential integer ids on a resource that must not be enumerable (§6.2.5, p. 90).

How to write it in the output:
- **Design:** "Followed project convention: `page`/`pageSize` (as in `OrdersEndpoints.cs`). Book's view (§21.5, pp. 296–298): token-based `maxPageSize`/`pageToken`, because offsets skip or repeat items under concurrent writes. Option for a future version."
- **Review:** list it under "Convention notes", not as a finding, unless it's one of the three harms.

## 4. When the convention is ambiguous or absent

- If two conventions compete, follow the more recent one, or the one in the area you're extending, and mention the split.
- If there's no convention (a greenfield project, or the first endpoint of its kind), follow the book.
