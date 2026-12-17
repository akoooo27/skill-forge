# Beyond the book

Everything in this file is **not** from Geewax's *API Design Patterns*. When an output uses one of these rules, label it *beyond the book*, and when a question is one the book doesn't settle, say "the book does not address this".

Two kinds of source:
- **aip.dev**: Google's API Improvement Proposals. The book's front matter recommends https://aip.dev for further reading (p. xxxii). Cite the AIP number and URL.
- **Own rule**: reasoning written for this skill, usually built on a book principle that is cited next to it. Cite it as "own rule".

## aip.dev rules used

| Rule | AIP | Where used | Why the book isn't enough |
|---|---|---|---|
| Removing or renaming anything is breaking. So are: changing a field's type (even when wire-compatible), format, serialization or default; moving a field into or out of a `oneof`; moving a message between files; changing resource names; stopping populating a field. New required fields are breaking. Enum additions need caution in responses. | AIP-180, https://google.aip.dev/180 | compatibility.md §3 | ch24 is a decision framework, and is silent on removal, type changes, enums and defaults (exercise 1 asks about defaults and doesn't answer) |
| An API with a limited consumer base (own team, or clients you can force to update) should "carefully consider" its own requirements | AIP-180 | clients-and-conventions.md | The book gives the reasoning (§2.2; §24.2.2) but no procedure |
| `page_size = 0` means the documented default. Adding pagination later is breaking (agrees with §2.4.2) | AIP-158, https://google.aip.dev/158 | collections.md; SKILL.md | The book asks about zero page size and doesn't answer (p. 298) |
| ETags for optimistic concurrency: `etag` field, mismatch rejected (ABORTED/409), delete may carry `etag` | AIP-154, https://google.aip.dev/154 | SKILL.md ("Where the book is silent") | The book mentions freshness checks but gives no design |
| `json_name` should not be used except for backward compatibility | AIP-127, https://google.aip.dev/127 | compatibility.md §4 | The book doesn't cover protobuf or transcoding |

## Own rules

| Rule | Where | Basis |
|---|---|---|
| Establish client class (public/partner, internal-multi, co-deployed) and lifetime before judging | SKILL.md; clients-and-conventions.md §1 | Built on §2.2 (Table 2.2) and §24.2.2 (users' expectations decide) |
| How to find the client class from repo evidence; assume internal-multi when unknown; mobile apps are never co-deployed | clients-and-conventions.md §1 | Own reasoning |
| Severity weighting table by client class; co-deployed ranks compatibility lower but never data loss, duplicate side effects or security | clients-and-conventions.md §2; SKILL.md | Own, from §2.2 and §24.2.2 |
| The existing convention wins in new work; the book's view is reported as an option | SKILL.md; clients-and-conventions.md §3 | Built on §1.4.4 (predictability through repetition) |
| Override a convention only for data loss, duplicated side effects or a security gap | SKILL.md; clients-and-conventions.md §3 | Own; the harms come from §8.1.2, §26.1/§7.3.2, §6.2.5 |
| A convention = the same choice in two or more endpoints; when conventions compete, follow the more recent or nearer one | clients-and-conventions.md §3–4 | Own |
| Review applies the lens only to new or changed surface | lens.md; SKILL.md workflow | Own scoping rule |
| A naturally bounded collection doesn't trigger pagination (say why it's bounded) | collections.md; SKILL.md | Own reading of §21.1 ("too large for one response") |
| Implementation needs (e.g. the dedup cache) get one sentence, not a design | SKILL.md; safety.md | Own scoping rule |
| Design and review output templates, finding fields, ordering (breaking first), "Checked and fine", "Convention notes" | output-formats.md; SKILL.md | Own; the brief's format |
| "Is the fix itself breaking?" table | compatibility.md §5 | Own, applying §2.4.2, §24.2.2, AIP-180 |
| Check whether a change has shipped before calling it breaking | compatibility.md §1 | Own, from §24.2 (compatibility is between versions clients use) |
| Changing the status code of an existing outcome is breaking if clients branch on it | compatibility.md §3 | Own, from the §24.2.2 test |
| Never reuse or renumber protobuf field numbers; `reserved` both number and name when removing | compatibility.md §4; examples/library.proto | Own (protobuf wire identity); the book doesn't cover protobuf |
| Pick status codes the book leaves open (bad checksum, invalid filter, expired token) consistent with the project's error format | SKILL.md | Own |
| Where the version goes on the wire: follow the project; otherwise see the Azure Architecture Center options | SKILL.md; compatibility.md section 6 | The book covers policy only (§24.2, p. 336) |
| If the project already uses an `Idempotency-Key` header, keep it and apply ch26's rules to it | safety.md | Own; ch26 specifies a body field and is silent on headers |
| Revisions also apply when a stable reference must pin the exact state seen (e.g. signing); an audit log or `updateTime` alone is not revisions | patterns/safety.md (ch28 card) | Own reading of §28.1 (contracts, legal filings) |
| Choosing association resource vs add/remove: link data → association; likely future link data → start with association | relationships.md | Own, from §14.1 and §15.2 "applies when" |
| Everything in `stacks/dotnet.md`: routing and transcoding mappings, .NET platform facts, JSON wire-format facts | stacks/dotnet.md; examples/ | Built and run in scratch, or Microsoft Learn (dated there) |
| .NET-specific compatibility traps: C# rename renames JSON; global JSON options; serializer default differences; `RespectNullableAnnotations` | compatibility.md §4 | Microsoft Learn and scratch runs |
| .NET clients using `AddStandardResilienceHandler()` retry POST by default, which raises the weight of missing dedup | stacks/dotnet.md §4; safety.md | Microsoft Learn ("Build resilient HTTP apps") |
| Report format sizing: drop empty sections; findings only for a cited rule, data loss, duplicated side effects or security; short "checked and fine" | output-formats.md; SKILL.md | Own; keeps reviews readable |
| Cite an AIP only if it is listed here or was opened during the task; otherwise label the rule own rule | SKILL.md non-negotiable 4 | Own; AIP numbers recalled from memory are unreliable |
