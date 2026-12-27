# What does a valid row mean?

Write a valid and an invalid example for each relationship. Inspect the actual model and DDL together. Start with conventions that produce the intended result. Use annotations for simple local declarations, Fluent API for overrides, composites, multiple paths or provider detail. In Smith's configuration order, explicit Fluent configuration takes precedence over annotations and conventions. Check the merged result before adding a second rule. [B10]

## Identity, values and enforcement

| Question | Choice and failure probe |
|---|---|
| Who supplies the identifier? | Match existing column names, types and generated-value behavior. Configure a composite key explicitly when identity spans columns. Distinguish client assignment, database default on insert and a computed value on subsequent changes. Inspect insert columns and returned values, including an explicit zero or false and the omitted case. A CLR initializer alone does not demonstrate a database default. [A03, B11, B20] |
| Is this uniqueness or a relationship target? | For duplicate rejection use a unique index over the business scope, e.g. tenant plus external reference. If dependents must reference a different stable unique principal value, map an alternate principal key and matching FK. Inspect nullable and filtered index semantics on the actual engine. Test a duplicate within the scope and reuse outside it. [B12, B15] |
| Can another writer bypass validation? | Match optionality, length and store type. Validate for useful feedback. Enforce required data, uniqueness, referential links and supported range checks in DDL when all writers must obey them. Test invalid input directly against the store. A Range attribute is insufficient evidence of a CHECK. [A05, B10, B12, B15] |
| How is a value represented? | For a single encoded scalar, define conversion in both directions and test stored representation and round trip. For an owner-bound group of properties consider OwnsOne or OwnsMany. Test missing objects and all-null columns. For identity shared by several owners use a relationship. Backing fields can preserve a domain API while EF reads or writes state. Check construction and materialization through that API. [B11, B16, B30] |
| Would JSON help? | A11 maps an owned structure with ToJson in a SQL Server example. Compare typed path queries and flexibility with relational columns for frequent filtering. Verify migrated documents, missing paths and generated SQL on the actual target. The example does not establish universal JSON or modern complex-type behavior. |

## Follow the foreign key

- **One to many.** Identify the dependent holding the FK, its nullability and matching principal key parts in order. For multiple paths between the same types pair navigations explicitly. Inspect shadow properties and unexpected extra FK columns. For tenant-local IDs test that a child cannot reference another tenant's parent. [B13, B15]
- **One to one.** Identify the FK side explicitly when ambiguous, e.g. `HasOne(x => x.Profile).WithOne(x => x.User).HasForeignKey<Profile>(x => x.UserId)`. Verify uniqueness by attempting a second profile. Also test a user without a profile before asserting every user has one. [B13, B14]
- **Many to many.** For pure membership compare EF5's implicit join with an explicit link. If rank, date or other link state matters model the join data, choose identity to express allowed repeats and verify that removing a link preserves both principals. [B14, B04]
- **Removal.** Decide whether to reject, delete dependents or clear a nullable FK. Inspect both EF action and generated database rule. Smith's SQL Server ClientSetNull example changes loaded rows in memory while the database uses NO ACTION. For ClientCascade in the same example the client deletes tracked children while unloaded children still face the store rule. Exercise deletion with children tracked and with a fresh context where they are absent. [B15]

## Inheritance and legacy shapes

TPH uses a discriminator and can leave subtype columns nullable. TPT separates type tables at the price of joins. TPC repeats base columns in concrete tables and must accommodate identifiers across the hierarchy. Compare base and subtype queries, generated SQL, migration repetition and preserved data before switching. The supplied editions disagree on TPT's debut. Verify availability locally. [B16, A14]

For existing tables follow [schema ownership](migrations.md) first. Map names explicitly when CLR and store differ. Consider a keyless read shape for a view without a usable key. Check returned columns, absence of accidental DDL and real key uniqueness before offering writes. [B11, A06]
