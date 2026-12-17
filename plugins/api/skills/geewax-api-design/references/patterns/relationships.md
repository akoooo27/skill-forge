# Pattern cards: resource relationships (ch12–16)

The card format is the same as in `methods.md`. Check §4.2 in `lens.md` first: store a relationship only if it gives the API important functionality.

## Contents

- Singleton sub-resources (ch12)
- Cross references (ch13)
- Association resources (ch14)
- Add and remove custom methods (ch15)
- Polymorphism (ch16)
- Choosing between ch14 and ch15

---

## Singleton sub-resources (ch12, pp. 189–199)

**Applies when** part of a resource is impractical as an ordinary property because it is:
- **too large**, e.g. a big ACL or binary data;
- **secured differently**, e.g. compensation data;
- **written far more often** than the rest, e.g. a driver's location (§12.1, pp. 190–191).

It also needs exactly one instance per parent, and a lifecycle that matches the parent's.

**Not when:**
- Deleting the parent and losing the singleton with it would surprise clients (§12.3.1, p. 195).
- You need to create the parent and the singleton's data atomically. That's impossible by design (§12.4.1, p. 198).

**Contract:**
- `GET /{id=drivers/*/location}`.
- `PATCH /{resource.id=drivers/*/location}` with a field mask.
- Optional `POST /drivers/1/location:reset`.
- No create, no delete, no list (§12.3, Table 12.1, p. 192; §12.3.4, pp. 196–197).

**Rules:**
- The singleton exists as soon as its parent does, with sensible defaults (§12.3.1, pp. 193–194).
- It is deleted with its parent (§12.3.1, p. 194).
- It always has a parent, never sits at the API root, and is never a child of another singleton (§12.3.3, p. 196).

**Review smells:** a `location` property on `Driver` that's updated every few seconds and causes write conflicts on the whole driver.

---

## Cross references (ch13, pp. 200–206)

**Applies when** one resource points to another, in the same API, another API, or an external URI (§13.1–13.2, pp. 200–201).

**Not when:** embedding a copy of the other resource is usually the wrong choice (§13.3.3, p. 205).

**Contract:**
- A string field ending in `Id` that holds the target's id, e.g. `authorId`.
- For a reference whose type varies, use `targetId` plus `targetType` (§13.3.1, p. 202; Summary p. 206).

**Rules:**
- The field name, not the id's contents, tells clients the target type (§13.3.1, p. 202).
- Don't block deleting a resource that others reference (§13.3.2, pp. 203–204).
- Don't null out the references when the target is deleted (§13.3.2, pp. 203–204).
- Clients must expect references to be stale (§13.3.2, p. 204).
- Prefer references over in-line copies. If you in-line, say how the copy stays fresh (§13.3.3, p. 205).

**Review smells:**
- `author: AuthorDto` embedded in every `BookDto` that a client can also update through the book.
- A delete that cascades nulls across referrers.

---

## Association resources (ch14, pp. 207–217)

**Applies when:**
- The relationship is many-to-many **and** has data of its own, such as a role or a join date (§14.1, p. 208).
- Clients need to address a single relationship (§14.2, p. 209).
- The related list may be too long to in-line (§14.4.2, p. 216).

**Not when:**
- Only the link's existence matters. Use add/remove (ch15) instead.
- The cost is more surface for clients to learn: an extra resource and up to seven methods (§14.4.1, p. 216).

**Contract:**
- `Membership { id, groupId, userId, role, expireTime }` with the standard methods at `/memberships`.
- Optional aliases: `GET /groups/{g}/users` and `GET /users/{u}/groups` (§14.3.7, pp. 214–216).

**Rules:**
- Create means "join" and delete means "leave". List is required. Get and update only if the link carries data (§14.3.2, Table 14.1, p. 211).
- One association per pair. A duplicate gets **409** (§14.3.3, p. 211).
- The two reference fields never change, and are ignored on update (§14.3.4, pp. 211–212).
- When deleting a resource that still has links, either restrict it (**412**) or leave a dangling reference. Not cascade, not null-out (§14.3.6, pp. 213–214).
- Don't in-line member lists on either side. A count such as `userCount` is fine (§14.3.7, p. 214).

---

## Add and remove custom methods (ch15, pp. 218–224)

**Applies when:**
- The relationship is many-to-many and has **no** data of its own (§15.2, p. 219; Summary p. 224).
- One side can clearly be the managing side (§15.2, pp. 219–220).

**Not when:**
- You need to store data about the link. It isn't possible here (§15.4.2, pp. 223–224).
- The relationship is non-reciprocal by design, and picking the managing side may feel arbitrary (§15.4.1, p. 223).

**Contract:**
- `POST /groups/1/users:add {userId}` and `POST /groups/1/users:remove {userId}`, returning empty.
- Lists in both directions: `GET /groups/1/users`, `GET /users/1/groups`, with pagination and filtering (§15.3–15.3.3, pp. 220–223).

**Rules:**
- Send only the associated resource's id, never the whole resource (§15.3, p. 220).
- Adding a duplicate gets **409**. Removing a link that doesn't exist gets **412** (§15.3.2, p. 221).
- Don't in-line the list on the managing resource (§15.3.3, p. 222).

---

## Polymorphism (ch16, pp. 225–236)

**Applies when:**
- Users reasonably expect to list several subtypes together, e.g. all messages in a room, whatever their kind (§16.3.1, p. 228; Summary p. 235).
- The standard methods behave the same across the subtypes (§16.3.1, p. 227).

**Not when:**
- The types only look alike but behave differently. The book's example is `Broadcast` versus `ChatRoom` (§16.3.1, p. 228).
- The design locks resources into one representation that is hard to undo without breaking clients (§16.4, p. 235).

**Contract:**
- One resource with a string `type` field validated on the server, not an enum.
- Type-specific data goes in optional fields, or in one field whose type varies by subtype (§16.3.2, pp. 228–231).
- Filter by type on list (§16.3.2, p. 229).

**Rules:**
- Avoid changing `type` after creation (§16.3.2, p. 229).
- Ignore fields that don't apply to the type. Reject content that is invalid for the type (§16.3.2, pp. 231–232).
- Avoid **polymorphic methods** that act across several resource types, such as `DELETE /{id=*/*}` (§16.3.4, pp. 233–234).
- Add or remove allowed type values carefully (Summary, p. 236).

**.NET note:** `[JsonPolymorphic]`/`[JsonDerivedType]` uses a discriminator property, `$type` by default. If the project uses it, the discriminator is the type field, and its name and values are part of the contract.

---

## Choosing between ch14 and ch15 (beyond the book: decision aid)

The book gives no direct comparison (ch14 Silent). This decision aid follows from each chapter's "applies when":
- Data on the link → association resource.
- No data on the link and an obvious managing side → add/remove.
- If link data is likely to be needed later, start with the association resource. Moving from add/remove to an association resource later adds a new resource and methods, which is compatible. But the old add/remove methods would have to stay.
