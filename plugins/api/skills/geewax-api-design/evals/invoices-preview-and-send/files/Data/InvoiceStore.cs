using System.Collections.Concurrent;
using Billing.Api.Contracts;

namespace Billing.Api.Data;

public sealed class InvoiceStore
{
    public ConcurrentDictionary<string, Invoice> Invoices { get; } = new();
}

public interface IInvoiceMailer
{
    Task SendAsync(Invoice invoice, CancellationToken ct);
}

public sealed class LoggingInvoiceMailer(ILogger<LoggingInvoiceMailer> log) : IInvoiceMailer
{
    public Task SendAsync(Invoice invoice, CancellationToken ct)
    {
        log.LogInformation("Emailing invoice {InvoiceId} to {Email}", invoice.Id, invoice.CustomerEmail);
        return Task.CompletedTask;
    }
}
