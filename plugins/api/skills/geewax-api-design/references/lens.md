# The lens: what every contract is checked against

Use this on every design and every review. It distills §1.4, chapter 2 and chapters 3–5, the parts of the book that apply to all APIs whatever patterns they use. Page numbers are the printed ones.

In a review, apply the lens only to surface that is new or changed in the diff. Old surface the diff doesn't touch is out of scope unless it causes data loss, duplicate side effects or a security gap.

## Contents

1. What makes an API good (§1.4)
2. Why start with the pattern (ch2)
3. Names (ch3)
4. Resource layout (ch4)
5. Data types and defaults (ch5)

---

## 1. What makes an API good (§1.4, pp. 8–13)

Four qualities, in the book's order of importance:

| Quality | Check | Citation |
|---|---|---|
| **Operational** | It does what users need, within non-functional limits such as latency and accuracy. | §1.4.1, p. 9 |
| **Expressive** | Users can say what they want directly. If clients have to work around the API to get something it can already do (the book's example is guessing the language by calling translate repeatedly), the API is missing a method. | §1.4.2, pp. 9–10 |
| **Simple** | Fewer methods doesn't mean simpler. One `ExecuteAction()` moves the complexity into configuration. "Make the common case awesome and the advanced case possible": keep advanced options optional, so the common call stays short. | §1.4.3, pp. 10–12 |
| **Predictable** | The same concept gets the same name and behavior everywhere. If one request calls the field `text`, another must not call it `inputText`. Users guess from what they've already learned. | §1.4.4, p. 12 |

Predictability is the basis of the "existing convention wins" rule in SKILL.md.

## 2. Why start with the pattern (ch2)

- APIs are rigid: renaming a field breaks code written against the old name. Public APIs are the worst case for change (§2.2, pp. 17–18, Table 2.2).
- Adding pagination to a list that already shipped breaks existing clients. They think the first page is everything and silently miss the rest. So if a list can grow, page it from the first release (§2.4.2, p. 25). The book's cross-reference there says "chapter 26", but pagination is chapter 21.
- Each pattern has a Motivation section and a Trade-offs section (§2.3.2 and §2.3.5, pp. 19–21). Every card in `patterns/` takes its "applies when" and "not when" from those sections.

## 3. Names (ch3, pp. 33–46)

| Rule | Citation |
|---|---|
| Good names are expressive, simple and predictable. Avoid both vague names and needlessly long ones. | §3.2, pp. 34–36 |
| Use American English for names, even if documentation is in another language. | §3.3.1, p. 37 |
| Methods are imperative verb phrases: `ArchiveBook`, `ListBooks`. A question-style name such as `isValid()` hides that it's a remote call and leaves the response shape unclear. | §3.3.2, p. 38 |
| Prepositions in names (`with`, `for`, `by`) are a smell. They often mean the design is missing a parameter or a resource. | §3.3.2, pp. 38–39; Summary p. 46 |
| Collections are plural (`books`). Don't derive plurals mechanically, and handle irregular ones. | §3.3.2, pp. 39–40 |
| Pick one case convention per kind of name and stick to it. In JSON field names that is typically camelCase. | §3.3.3, p. 40 |
| Context shapes meaning. A name that's clear in one resource can mislead in another. | §3.4, p. 41 |
| Put units in primitive field names (`sizeBytes`, `durationSeconds`), or use a richer type that carries the unit. | §3.5, pp. 41–43; Summary p. 46 |
| Small name choices have big effects. The book prefers `maxPageSize` to `pageSize` because the first tells clients they may get fewer results. | §3.6, p. 44 |

## 4. Resource layout (ch4, pp. 47–64)

| Rule | Citation |
|---|---|
| Store a relationship only if it gives the API important functionality. Don't connect everything. | §4.2.1, pp. 54–55; Summary p. 64 |
| Reference versus in-line data is a judgment call: optimize for the common case without blocking the advanced one. Consider how big the related data is now and how big it may grow. | §4.2.2, pp. 55–57 |
| Use hierarchy (parent/child) when the parent's actions should cascade to the child (deleting a chat room deletes its messages) and access to the parent implies access to the child. | §4.2.3, pp. 57–58 |
| A child has exactly one parent. If something must belong to many, it isn't a child. | §4.2.3, p. 58 |
| Anti-pattern: making a resource of every concept. A concept you never act on independently can be a field type in-line. | §4.3.1, pp. 59–61; Summary p. 64 |
| Anti-pattern: deep hierarchies. They're hard to understand and manage. | §4.3.2, pp. 61–63 |
| Anti-pattern: in-lining everything, i.e. denormalizing shared data such as authors into every resource that uses it. | §4.3.3, pp. 63–64 |

The rules for ids and hierarchy (what goes in the URL, and when nesting is wrong) are in `patterns/methods.md`, under Identifiers (ch6).

## 5. Data types and defaults (ch5, pp. 65–83)

| Rule | Citation |
|---|---|
| Every field can be missing or explicitly null, and the two may mean different things. Decide, and document it. This matters for partial updates (ch8), and in .NET both deserialize to `null` by default (see `stacks/dotnet.md`). | §5.1.1, p. 67; Summary p. 83 |
| Boolean flags are named for the positive case: `enableFeature`, not `disableFeature`. | §5.2, pp. 68–69; Summary p. 83 |
| Use a number only where arithmetic means something. Values that merely look like numbers behave like tokens, so they are strings. The book's main example is numeric identifiers: adding ids together is meaningless. | §5.3, pp. 69–70; Summary p. 83 |
| Set numeric bounds with room to grow. 64 bits is safe for most things. | §5.3.1, pp. 70–71 |
| Large integers above 32 or 64 bits, and decimals that need precision, are serialized as strings for clients that can't represent them natively. JavaScript loses precision above 2^53. | §5.3.3, pp. 71–72; Summary p. 83 |
| Strings have bounds. Reject input over the limit; don't truncate it, because truncation misleads. | §5.4.1, pp. 73–74 |
| Strings are UTF-8. Strings used as identifiers are normalized to NFC, and the API may reject non-NFC input. | §5.4.3, p. 75; Summary p. 83 |
| Avoid enumerations in web APIs. Use a string validated on the server; when a standard exists, use its values, e.g. media types. Integer enum values are opaque in logs, and new values confuse old clients. | §5.5, pp. 76–77; Summary p. 83 |
| Lists are atomic: update them by replacing the whole list, never by index. Bound their length and reject overflow. | §5.6.1–5.6.2, pp. 77–78; Summary p. 83 |
| Maps bound the item count and also key and value sizes. | §5.7.1, p. 82; Summary p. 83 |
| Defaults should "do the right thing" when a field is left out. Changing a default later is a compatibility question (see compatibility.md). | §5.3.2, p. 71; §5.4.2, p. 74; §5.6.3, p. 79 |

### Quick review checklist (new or changed surface only)

- [ ] Names: American English, imperative methods, plural collections, no prepositions, consistent case, units on primitives.
- [ ] The same concept has the same name as elsewhere in this API.
- [ ] Ids are strings. Integers only when the project already uses them (see the convention rule).
- [ ] Large numbers and money are serialized safely. Enums are strings, not integers (check the JSON options).
- [ ] String, list and map fields have bounds, and overflow is rejected.
- [ ] Missing versus null is defined wherever it matters, especially on update.
- [ ] Relationships exist only where needed. Hierarchy only where cascade and access inheritance hold.
- [ ] Every list that can grow is paged from day one (ch2 p. 25; ch21).
