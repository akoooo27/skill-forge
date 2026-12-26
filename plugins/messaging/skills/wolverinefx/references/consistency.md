# Trace the commit

Identify one business invariant and write down the crash points. Separate the business database, outgoing records, broker, incoming records, consumer commit and external effects. A broker transaction, shared connection string, EF scope or durable queue by itself cannot join independent writes.

For an existing relay, trace one event ID across creation, claims, callbacks, destinations and effects. A successful `PublishAsync` can have zero routes or leave work in memory. Prove durable acceptance before marking a row complete. A crash before marking can duplicate a publish even with exclusive claims. Check competing workers, abandoned claims and other publishers independently. Enforce uniqueness in the database with the effect. A read-before-write check can race.

## EF Core and PostgreSQL on 7.4.3

An order committed before a separate publish can lose the event. Publishing first can expose rolled-back state. Choose **one** owner to persist the outgoing envelope with the order in the same physical transaction. Reuse a working event log when it already owns that obligation.

For a new producer, the following fragment assumes `OrdersDb` is an EF context, `Shipment` is a public contract, `sql` and `amqp` are validated configuration, and the RabbitMQ topology already exists. Use `WolverineFx.EntityFrameworkCore`, `WolverineFx.Postgresql`, `WolverineFx.RabbitMQ` and a compatible Npgsql EF provider. For an existing host, change only missing dependencies. Check [host setup](integration.md) when starting a new service.

```csharp
using Microsoft.EntityFrameworkCore;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;

builder.Host.UseWolverine(opts =>
{
    opts.PersistMessagesWithPostgresql(sql);
    opts.Services.AddDbContextWithWolverineIntegration<OrdersDb>(
        options => options.UseNpgsql(sql));
    opts.Policies.AutoApplyTransactions();
    opts.UseRabbitMq(new Uri(amqp)).ConfigureChannelCreation(channel =>
    {
        channel.PublisherConfirmationsEnabled = true;
        channel.PublisherConfirmationTrackingEnabled = true;
    });
    opts.PublishMessage<Shipment>().ToRabbitQueue("shipments").UseDurableOutbox();
});
```

- **Inside a handler** inject the context, stage the order and return the integration event as a cascade. Invoke the command without requesting that event as its reply. Let transactional middleware save and commit. Inspect the generated code for the transaction, handler, save and envelope writes. Auto-application depends on detectable dependencies. A context hidden behind a factory or created independently may escape it. Scope the policy if this would change unrelated handlers.
- **Already registered EF** inspect existing options, pooling, interceptors, migrations and save hooks. Check `opts.UseEntityFrameworkCoreTransactions()` plus explicit transactional selection or `AutoApplyTransactions()` for the existing registration. Avoid registering a second context by accident. Mapping envelope entities for batching can affect migrations. If multiple contexts are visible, designate one, e.g. `[Transactional(typeof(OrdersDb))]`, and verify the generated chain. Only the chosen context participates. Check database and schema under each tenant.
- **Outside the pipeline** inject the integrated `IDbContextOutbox<OrdersDb>`, stage changes on `outbox.DbContext`, await `outbox.PublishAsync(new Shipment(id))`, then await `outbox.SaveChangesAndFlushMessagesAsync()`. In 7.4.3 this helper commits an active EF current transaction before flushing. Never call it in the middle of a transaction another owner still expects to control. Confirm a route exists. If Identity, middleware or a repository already commits internally, inspect that boundary first. A later flush cannot include an earlier commit retroactively. On 7.4.3 explicit flushes default to `OnlyOnce`. For deliberate batching on one scoped outbox check `MultiFlushMode.AllowMultiples`.
- **Eager vs lightweight**. The default eager middleware begins a transaction before the handler, important for raw SQL and set-based updates. Check `EnableRetryOnFailure()` first. A retrying EF strategy conflicts with Eager and can fail at startup. Lightweight relies on the save boundary. Choose it only for save-bound writes or resolve the conflicting strategy. Check exact release behavior before combining it with early saves, domain events or the outbox.
- **Consumer**. In its own host configure storage and handling, for example `opts.ListenToRabbitQueue("shipments").UseDurableInbox();`. Select transactional middleware for its own writes. Verify the effective [listener mode](delivery.md). Publisher confirms and routing to a bound queue are distinct. Check unroutable publishes separately.

## Duplicate and recovery tests

**External effects.** A local marker written before a provider call can suppress missing work. One written afterward leaves a duplicate window. Bind the provider key to one logical effect and verify its scope, payload rules, atomic behavior on concurrent submissions, response after an uncertain acceptance and retention through delayed retries and manual recovery. Test an expired key. If any condition is unknown or coverage lapses, pause the retry and reconcile with the provider's own record. Preserve legitimate repeated operations.

1. Inject a failure after SQL reaches the database, before commit. An in-memory change alone is a weak test. Inspect business data and pending envelopes with a separate connection. Neither should survive rollback. Prove this test detects an early save.
2. Stop the broker. Commit, capture the outgoing ID, kill the producer, restore the broker and restart against the **same** store. Poll for delivery and outgoing cleanup. A quickly disappearing row alone proves little.
3. For Inline or NativeAck crash after the effect before broker settlement. A durable inbox normally acknowledges after insertion, before handling. Test a crash after that acknowledgment and, where separate, between the effect and marking handled. Retry the same envelope and a new envelope with the same business key. Check handler visits and effects separately across two nodes.
4. Inbox suppression depends on stable identity, configured scope, retention and provider. The 7.4.3 handled retention setting defaults to five minutes. Actual cleanup can lag. Check partitioning and upstream ID mapping. Enforce a business uniqueness key with the state change. Use provider idempotency and reconciliation for external calls. A local deduplication row alone leaves a crash window around a payment.
5. Stop the database. Verify failure propagates or the intended durable owner retains responsibility. For an uncertain commit reconcile by business key before any retry. Create a fresh scope for a safe retry. Check backlog age, duplicates and graceful drain.

Do not promise exactly-once outcomes. On a mixed rollout, preserve old readers, test in-flight wire contracts, apply compatible schema first and ensure only one path publishes. Capture proof before removing the old owner.

[Evidence and official guides](sources.md#transactions-and-workflows)
