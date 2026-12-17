namespace Billing.Api.Contracts;

// Status values: "draft", "sent", "paid", "void". Strings, so new values don't break clients.
public sealed record Invoice(
    string Id,                       // "inv_" + 10 random chars
    string CustomerId,
    string CustomerEmail,
    string Currency,                 // ISO 4217, e.g. "EUR"
    IReadOnlyList<InvoiceLine> Lines,
    string Status,
    DateTimeOffset CreateTime,
    DateTimeOffset UpdateTime);

public sealed record InvoiceLine(string Description, int Quantity, long UnitAmountMinor, decimal TaxRate);

public sealed record ListInvoicesResponse(IReadOnlyList<Invoice> Results, string NextPageToken);

public sealed record CreateInvoiceRequest(string CustomerId, string CustomerEmail, string Currency, IReadOnlyList<InvoiceLine> Lines);

// PATCH body: a null property means "leave unchanged".
public sealed record UpdateInvoiceRequest(string? CustomerEmail, IReadOnlyList<InvoiceLine>? Lines);
