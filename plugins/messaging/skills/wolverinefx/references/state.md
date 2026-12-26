# State, tenancy and time

## Choose a persistence owner

Reuse the application's storage model. Check which features the exact [package](packages.md) and version support separately for entity access, saga state, message storage, transactional middleware, queue transport, scheduled delivery and dead-letter administration.

- [Marten](https://wolverinefx.net/guide/durability/marten/) uses PostgreSQL, [Polecat](https://wolverinefx.net/guide/durability/polecat/) SQL Server and [Fisher](https://wolverinefx.net/guide/durability/fisher/) SQLite. Review the store's `IntegrateWithWolverine()` configuration and actual session injected into the handler. Check envelope mappings, ownership of save, ancillary stores and which transaction the outbox joins. For event sourcing, verify expected stream version, append, projection lag, read-your-writes and asynchronous daemon ownership. Choose one forwarding path. Rebuilding projections must not repeat external effects.
- For [EF Core](consistency.md) trace the actual context. For PostgreSQL, SQL Server, MySQL, SQLite or Oracle check provider-specific schema, migrations, locking and queue support. Do not port SQL or administrative features between providers by analogy.
- For [Cosmos DB](https://wolverinefx.net/guide/durability/cosmosdb) check partition and container boundaries, serialization and batch limitations. For [RavenDB](https://wolverinefx.net/guide/durability/ravendb) verify the document session, concurrency and commit path. [Redis persistence](https://wolverinefx.net/guide/durability/redis) can manage entities and saga state. It does not make Redis the transactional message store. Verify persistence and eviction settings before entrusting workflow state to a cache.

For every tenant, derive identity from trusted context. Check propagation through nested calls, remote envelopes, schedules and dead letters. Verify database or row isolation on read and write. Test identical IDs in two tenants, missing identity, a forged header and a retry on another node. Shared database names do not establish a shared transaction or authorization boundary.

For stale projections, compare the stored revision with a cache bypass before changing dispatch. Follow the tenant through strategy selection, storage keys and cache keys. Treat cross-tenant cache hits as possible disclosure. For out-of-order updates, use the source's ordering contract. Test concurrent writers, duplicate revisions, delayed cache fills and rebuild parity. Check affected rows to distinguish a rejected stale write from a missing projection.

## Stateful work

Use a saga when a process needs persisted state across messages. A chain of immediate local calls rarely needs one. Start with a transition table including correlation key, input, prior state, write, emitted message, timeout and duplicate behavior.

- A stateful `Wolverine.Saga` needs a supported store and identity. Check how `Start`, follow-up `Handle` methods and completion via `MarkCompleted()` correlate. Decide what should happen on missing state, duplicate start, simultaneous replies, a stale timeout and a message received after completion. Validate the concurrency mechanism with two workers.
- Persist state and outgoing work consistently. Make compensating actions idempotent and auditable. Compensation is new business work and may itself fail. Check existing compensation and child state before replaying a parent. Plan schema and message evolution for running instances.
- For [actors](https://wolverinefx.net/guide/durability/actors) verify identity, placement, persistence and recovery under ownership changes. For [event-sourced sagas](https://wolverinefx.net/guide/durability/event-sourced-sagas) check replay determinism and stream history separately from emitted effects.

## Scheduled, recurring and delayed work

A relative delay such as `await bus.ScheduleAsync(reminder, TimeSpan.FromMinutes(15));` and an absolute UTC due time express when work becomes eligible. They do not guarantee punctual execution. Determine whether a broker, a persistent scheduler or process memory holds it. Inspect support for cancellation, replacement and expiry. Cancellation racing execution still needs a state guard.

For [recurring work](https://wolverinefx.net/guide/messaging/recurring) identify schedule identity, leader, timezone, daylight-saving transitions, overlap and missed runs. Test early, due, late, cancelled, duplicated and restarted operation. Use the application's clock abstraction where supported. Observe the persisted schedule and actual effect before declaring success.

[Evidence and official guides](sources.md#transactions-and-workflows)
