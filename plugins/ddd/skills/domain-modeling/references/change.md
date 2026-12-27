# Review and change an existing model

Trace one real command in each relevant path. Start with callers and the actual committed or externally visible outcome. Private setters and class names are weak evidence. [K19] [K20]

## Review

Separate an implementation hazard from a policy decision. When a cutoff or status is ambiguous, show how each interpretation changes the guard. Avoid claiming one is required from its name alone.

Rank demonstrated business harm before a possible policy gap, then maintainability. For each material finding connect a location and observed behavior to a counterexample, impact, smallest correction and test. State uncertainty when a caller, transaction or requirement is missing. If no defect is established, say what holds and what remains unchecked. Avoid edits on a review request.

Try the public constructor, deserializer, retained child reference, import, old writer and worker retry. Look for a rejected command that already changed a field, queued an event or dirtied a tracked object. A database rollback alone may leave a mutated object in use. Check identity and vocabulary across boundaries before merging “duplicate” classes.

## Change one observable behavior at a time

1. Read project instructions, build settings and contracts. Run existing checks. Capture representative old inputs and observable outputs including refusal reasons, exception types, boundary values, order of checks, rounding, time, stored data and emitted effects.
2. Find the repeated decision. Move a calculation to a value, or one transition behind a root [K19]. Keep loading, clock acquisition, saving and external calls in the existing coordinator. When separating evaluation from persistence, feed both the same inputs. For example, let the clock cross a cutoff between deciding and storing. Can you reproduce that result from the stored time? Keep a simple transaction script when there is no interacting rule. Remove a pass-through layer only after checking caller and transaction semantics.
3. Compute and validate proposed state before publishing any mutation. Route **all** writers through the change. Keep old signatures and wire/storage shapes via translation during migration. Test well-formed, malformed and historical inputs. Surface preexisting defects separately instead of silently “fixing” them during a refactor.
4. For a split, prove the invariant survives independently timed commits. For consolidation, find conflicting records and establish one authority before moving callers. Expand compatible storage, backfill idempotently, compare decisions without duplicate effects, fence old writes and switch reads. Retire the old contract after consumers migrate. Define when to pause, restore or repair forward. A snapshot can seed a migration fact, never prove missing intermediate events [K21].
5. Build, run relevant old and new checks and inspect the diff. Use fresh sessions for persisted state and [race tests](consistency.md). Report observed outcomes and residual gaps. Check the edit actually landed, especially when an edit and a build shared one command. If a test cannot run, trace the changed values through a complete caller, including the failure return and persistence parameters. Distinguish inferred behavior from observations.
