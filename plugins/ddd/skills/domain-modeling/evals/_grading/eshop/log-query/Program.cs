using eShop.EventBus.Events;
using eShop.IntegrationEventLogEF;
using eShop.IntegrationEventLogEF.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

using var database = new SqliteConnection("Data Source=:memory:");
database.Open();
var options = new DbContextOptionsBuilder<ProbeContext>().UseSqlite(database).Options;
using (var context = new ProbeContext(options))
    context.Database.EnsureCreated();

var message = new ProbeIntegrationEvent();
var transactionId = await Save(message, commit: true);
var discarded = await Save(new ProbeIntegrationEvent(), commit: false);

await Expect(discarded, null, null);
await Expect(transactionId, EventStateEnum.NotPublished, message.Id);
await Expect(Guid.NewGuid(), EventStateEnum.NotPublished, null);

// Stop at each persisted state, then run the real pending query from a fresh context.
using (var log = new IntegrationEventLogService<ProbeContext>(new ProbeContext(options)))
    await log.MarkEventAsInProgressAsync(message.Id);
await Expect(transactionId, EventStateEnum.InProgress, null);
using (var log = new IntegrationEventLogService<ProbeContext>(new ProbeContext(options)))
    await log.MarkEventAsFailedAsync(message.Id);
await Expect(transactionId, EventStateEnum.PublishedFailed, null);
Console.WriteLine("Integration log checks passed.");

async Task<Guid> Save(IntegrationEvent evt, bool commit)
{
    using var context = new ProbeContext(options);
    using var transaction = await context.Database.BeginTransactionAsync();
    var log = new IntegrationEventLogService<ProbeContext>(context);
    await log.SaveEventAsync(evt, transaction);
    if (commit)
        await transaction.CommitAsync();
    else
        await transaction.RollbackAsync();
    return transaction.TransactionId;
}

async Task Expect(Guid queryId, EventStateEnum? state, Guid? expected)
{
    using var context = new ProbeContext(options);
    var entries = context.Set<IntegrationEventLogEntry>();
    if (state is null)
    {
        if (await entries.AnyAsync(e => e.TransactionId == queryId))
            throw new Exception("An event survived rollback.");
    }
    else if ((await entries.SingleAsync(e => e.EventId == message.Id)).State != state)
        throw new Exception($"Expected stored state {state}.");

    var log = new IntegrationEventLogService<ProbeContext>(context);
    var pending = (await log.RetrieveEventLogsPendingToPublishAsync(queryId)).SingleOrDefault();
    if (pending?.IntegrationEvent?.Id != expected || (pending is null) != (expected is null))
        throw new Exception($"Unexpected pending entry for state {state}.");
    Console.WriteLine($"Stored {state?.ToString() ?? "no entry"}, selected {pending is not null}.");
}

public record ProbeIntegrationEvent : IntegrationEvent;

sealed class ProbeContext(DbContextOptions<ProbeContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.UseIntegrationEventLogs();
}
