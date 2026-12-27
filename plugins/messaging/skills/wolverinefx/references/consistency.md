# Trace the commit

Identify one business invariant and write down the crash points. The producer transaction can protect the business write and outgoing envelope together. Prove the route, broker acceptance, consumer commit and external effects separately. A shared connection string, EF scope or durable queue by itself cannot join independent writes.

For an existing relay, trace one event ID across creation, claims, callbacks, destinations and effects. A successful `PublishAsync` can have zero routes or leave work in memory. Prove durable acceptance before marking a row complete. Kill the relay before that commit and check that the original owner redelivers. Then kill it after the commit but before acknowledgment and verify duplicate suppression. An exclusive claim alone cannot prevent this duplicate. Check competing workers, abandoned claims and other publishers independently. Enforce uniqueness in the database with the effect. A read-before-write check can race.

## WolverineFx 7.4.3 transactional outbox with EF Core and PostgreSQL

Use this integration when a business write must commit with a message. Ordinary EF Core property mapping and isolated model changes need no Wolverine integration.

An order committed before a separate publish can lose the event. Publishing first can expose rolled-back state. Choose **one** owner to persist the outgoing envelope with the order in the same physical transaction. Reuse a working event log when it already owns that obligation.

For a new producer, the following fragment assumes `OrdersDb` is an EF context, `Shipment` is a public contract, `sql` and `amqp` are validated configuration, and the RabbitMQ topology already exists. Alongside `WolverineFx`, use `WolverineFx.EntityFrameworkCore`, `WolverineFx.Postgresql`, `WolverineFx.RabbitMQ` and a compatible Npgsql EF provider. For an existing host, change only missing dependencies. Check [host setup](integration.md) when starting a new service.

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

- **Inside a handler** inject the EF context and stage the order. For a required route, inject `IMessageContext context` and `await context.SendAsync(new Shipment(id));` inside the transactional handler. Let a routing error propagate and roll back. For optional subscribers, return the event as a cascade without requesting it as the reply. Choose one path. A cascade can commit the order with zero subscribers. Let middleware save and commit. Check the generated code for the transaction, handler, envelope writes and save. A context hidden behind a factory or created independently may escape detection. Scope the policy if this would change unrelated handlers.
- **Already registered EF** inspect existing options, pooling, interceptors, migrations and save hooks. Check `opts.UseEntityFrameworkCoreTransactions()` plus explicit transactional selection or `AutoApplyTransactions()` for the existing registration. Avoid registering a second context by accident. Mapping envelope entities for batching can affect migrations. If multiple contexts are visible, designate one, e.g. `[Transactional(typeof(OrdersDb))]`, and verify the generated chain. Only the chosen context participates. Check database and schema under each tenant.
- **Outside the pipeline** inject the integrated `IDbContextOutbox<OrdersDb>`, stage changes on `outbox.DbContext`, await `outbox.SendAsync(new Shipment(id))` for a required route, then await `outbox.SaveChangesAndFlushMessagesAsync()`. In 7.4.3 this helper commits an active EF current transaction before flushing. Never call it in the middle of a transaction another owner still expects to control. If Identity, middleware or a repository already commits internally, inspect that boundary first. A later flush cannot include an earlier commit retroactively. On 7.4.3 explicit flushes default to `OnlyOnce`. For deliberate batching on one scoped outbox check `MultiFlushMode.AllowMultiples`.
- **Eager vs lightweight**. The default eager middleware begins a transaction before the handler, important for raw SQL and set-based updates. Check `EnableRetryOnFailure()` first. A retrying EF strategy conflicts with Eager and can fail at startup. Lightweight relies on the save boundary. Choose it only for save-bound writes or resolve the conflicting strategy. Check exact release behavior before combining it with early saves, domain events or the outbox.
- **Consumer**. In its own host configure storage and handling, for example `opts.ListenToRabbitQueue("shipments").UseDurableInbox();`. Select transactional middleware for its own writes. Verify the effective [listener mode](delivery.md).

## Duplicate and recovery tests

**Independent destinations.** Trace one operation across submission source, envelope ID, handler attempt, dispatch and destination. Two scans can enqueue the same pending work. A single dispatch can also call two implementations. For a reloadable registry, record generation and instance identity, pin one snapshot per dispatch and test a refresh with identical display names. Use stable logical destination IDs across reloads.

If destinations commit separately, guard each effect at its owner. Insert a unique receipt for the tenant, operation and destination in the same transaction as the write. On conflict skip that effect. A final applied flag alone leaves earlier commits exposed. Race two workers that both saw pending work. Separately commit one destination, fail the next before commit and restart. Verify the first effect remains single, the unfinished one completes and only then is the operation marked applied. Remote calls need their own protection below.

**Routing failures.** In a disposable host remove the Wolverine route. Verify a required send throws before commit and no business data survives. Send can reach multiple destinations, so check the [actual route set](dispatch.md). Separately, keep the route and use a test exchange with no matching binding. [RabbitMQ can confirm an unroutable publish](https://www.rabbitmq.com/docs/confirms). With 7.4.3 channel confirms and tracking enabled, the outbox drained even with an unbound exchange. Add the binding and check queue receipt by ID. Inspect mandatory returns where enabled.

**External effects.** A provider key is safe for retries only within its documented scope, atomicity and lifetime. A local marker written before a provider call can suppress missing work. One written afterward leaves a duplicate window. Use one stable key per tenant and logical effect across retries, including new envelope IDs. Verify provider scope and payload rules. Race two submissions, lose a response after acceptance and retry after key expiry. Count provider effects independently. If acceptance is uncertain and atomic deduplication through the full recovery window is unproven, pause automatic retries and reconcile with the provider's record. Record a confirmed effect locally without repeating it. Retry only after ruling out pending acceptance and competing submissions, or under a verified idempotency contract.

1. Inject a failure after SQL reaches the database, before commit. An in-memory change alone is a weak test. Inspect business data and pending envelopes with a separate connection. Neither should survive rollback. Prove this test detects an early save.
2. Stop the broker. Commit, capture the outgoing ID, kill the producer, restore the broker and restart against the **same** store. Poll for delivery and outgoing cleanup. A quickly disappearing row alone proves little.
3. For Inline or NativeAck crash after the effect before broker settlement. A durable inbox normally acknowledges after insertion, before handling. Test a crash after that acknowledgment and, where separate, between the effect and marking handled. Retry the same envelope and a new envelope with the same business key. Check handler visits and effects separately across two nodes.
4. Inbox suppression depends on stable identity, configured scope, retention and provider. The 7.4.3 handled retention setting defaults to five minutes. Actual cleanup can lag. Check partitioning and upstream ID mapping. Enforce a business uniqueness key with the state change.
5. Stop the database. Verify failure propagates or the intended durable owner retains responsibility. For an uncertain commit reconcile by business key before any retry. Create a fresh scope for a safe retry. Check backlog age, duplicates and graceful drain.

**What executes once?** Separate at-least-once delivery, a database effect guarded by a unique business key in the same transaction, and an external call. Even a perfectly deduplicated database write cannot undo a charge. For an external effect require provider idempotency across the entire retry window or reconcile before resubmitting.

On a mixed rollout, preserve old readers, test in-flight wire contracts, apply compatible schema first and ensure only one path publishes. Capture proof before removing the old owner.

[Evidence and official guides](sources.md#transactions-and-workflows)
