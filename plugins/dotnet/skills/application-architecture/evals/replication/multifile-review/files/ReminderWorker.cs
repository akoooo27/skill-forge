public sealed class ReminderWorker(IQueue queue, IReminderStore store, IMailer mailer)
{
    public async Task Run(CancellationToken ct)
    {
        var item = await queue.Receive(ct);
        if (item is null) return;
        var reminder = await store.Get(item.ReminderId, ct);
        if (reminder is null || reminder.SentAtUtc is not null) return;
        await mailer.SendAsync(reminder.Id, reminder.Address, reminder.Body, ct);
        await store.MarkSent(reminder.Id, DateTime.Now, ct);
        await queue.Ack(item, ct);
    }
}
