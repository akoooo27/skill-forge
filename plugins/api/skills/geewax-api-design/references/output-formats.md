# Output formats

The book doesn't prescribe a report format. These templates are *beyond the book (own rule)*. Keep the headings so outputs are easy to scan and to compare between runs.

## Length

The reader is an engineer who wants the decision and the reason, so size the answer to the change:
- Drop any section that would be empty. Don't write "none" under a heading.
- Write a finding only for a broken rule (book or labeled beyond-the-book), data loss, a duplicated side effect or a security gap. Observations with no rule behind them don't belong in the report.
- "Considered and rejected" covers the patterns a reviewer might expect, such as pagination on a list, an LRO for slow work, or dedup on a payment. It doesn't need to list every chapter.
- "Checked and fine" lists the choices a reader might doubt, one line each, usually five or fewer.
- Give each citation once, where the rule is applied. Don't repeat it in a summary.

## Design output

```markdown
**Clients:** <public/partner | internal-multi | co-deployed> — <evidence or "assumed: …">. **Lifetime:** <…>.

## Contract
<Code in the project's own form: route group / controller / .proto, plus request and response DTOs.
Handlers are stubs or delegate to existing services. No persistence, middleware or hosting changes.>

## Decision record
### Applied
- <Pattern or rule> — trigger: <the requirement that fired it> — (§x.y, p. N)
### Considered and rejected
- <Pattern> — not applied because <the reason, from the card's "not when" or the missing trigger> — (§x.y, p. N | *beyond the book*: …)
### Convention over book
- <What the project does> (seen in <file>). Book's view: <…> (§x.y, p. N). Option for later.
### Beyond the book
- <Rule> — <AIP-nnn URL | own rule> — <why>.
### Open questions
- <Only if something truly can't be inferred. State the assumption you made.>

**Build:** <command run and result, or "not run: <reason>">
```

Notes:
- **Applied** includes plain standard methods when that's all the design needs (§7.4, p. 120). A short "Applied" list is a good outcome.
- **Considered and rejected** is required whenever a heavier pattern was plausible. Typical rejections:
  - LRO for a call that finishes quickly.
  - Pagination for a naturally bounded set.
  - Batch, purge or copy without a stated need.
  - Soft delete without an undo requirement.
  - Dedup for an idempotent method.
- One line per decision. The record is for a reviewer who has seconds, not minutes.

## Review output

```markdown
**Clients:** <class> — <evidence or assumption>. <If co-deployed: "Compatibility findings ranked lower: the client ships in the same release.">

## Findings
### 1. [BREAKING] <short title> — severity: <high|medium|low>
- **Where:** `path/File.cs:42` (or `.proto` message/field)
- **What:** <the defect, in one or two sentences>
- **Rule:** <book rule, paraphrased> — (§x.y, p. N) <or "the book does not address this; AIP-nnn (beyond the book): …">
- **Fix:** <concrete change, e.g. a route, field or DTO edit>
- **Fix is breaking:** <yes/no — why; and the non-breaking alternative if there is one>

### 2. <title> — severity: <…>
…

## Convention notes
- <Project convention that differs from the book but causes no harm> — book's view (§, p.) — option only.

## Checked and fine
- <Correct choices a reader might doubt: e.g. "Delete returns 404 for unknown ids (§7.3.7, p. 116)">
```

Leave out the Convention notes section when no convention differs from the book.

Ordering:
1. Findings tagged `[BREAKING]` (changes to shipped surface) come first, ordered by severity.
2. Then non-breaking findings, by severity: data loss, duplicated side effects and security first, then missing triggered patterns, then lens departures.
3. Number findings in this order.

Severity is set by the client-class table in `clients-and-conventions.md`.

What not to report:
- Style preferences the book doesn't hold.
- Implementation concerns such as EF queries, DI lifetimes or logging. The only exception is when they change the contract, for example an endpoint that leaks entity fields.
- A convention difference, as a finding. Put it under Convention notes.
- Speculative issues with no location.

When there are no findings, say so, keep "Checked and fine", and stop.

## Answering a compatibility question

For "is this breaking?" or "how should we version?":
1. A one-line verdict: breaking / not breaking / depends.
2. The client class, and what the verdict depends on.
3. The book's position, with a citation, or "the book does not address this" followed by the AIP-180 answer.
4. Safe alternatives: additive change, a new field alongside the old one, `[JsonPropertyName]` to keep the wire name, a new version.
