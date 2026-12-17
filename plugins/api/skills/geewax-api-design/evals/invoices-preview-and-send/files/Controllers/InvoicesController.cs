using System.Security.Cryptography;
using System.Text;
using Billing.Api.Contracts;
using Billing.Api.Data;
using Microsoft.AspNetCore.Mvc;

namespace Billing.Api.Controllers;

[ApiController]
[Route("v1/invoices")]
public sealed class InvoicesController(InvoiceStore store) : ControllerBase
{
    [HttpGet]
    public ActionResult<ListInvoicesResponse> List(int? maxPageSize, string? pageToken)
    {
        var size = Math.Clamp(maxPageSize is null or 0 ? 25 : maxPageSize.Value, 1, 200);
        var after = string.IsNullOrEmpty(pageToken) ? null : Encoding.UTF8.GetString(Convert.FromBase64String(pageToken));
        var page = store.Invoices.Values
            .Where(i => after is null || string.CompareOrdinal(i.Id, after) > 0)
            .OrderBy(i => i.Id, StringComparer.Ordinal).Take(size + 1).ToList();
        var results = page.Take(size).ToList();
        var next = page.Count > size ? Convert.ToBase64String(Encoding.UTF8.GetBytes(results[^1].Id)) : "";
        return new ListInvoicesResponse(results, next);
    }

    [HttpGet("{invoiceId}")]
    public ActionResult<Invoice> Get(string invoiceId) =>
        store.Invoices.TryGetValue(invoiceId, out var i) ? i : Problem("Invoice not found.", statusCode: 404);

    [HttpPost]
    public ActionResult<Invoice> Create(CreateInvoiceRequest request)
    {
        var now = DateTimeOffset.UtcNow;
        var id = "inv_" + string.Concat(RandomNumberGenerator.GetBytes(10).Select(b => "abcdefghjkmnpqrstuvwxyz23456789"[b % 31]));
        var invoice = new Invoice(id, request.CustomerId, request.CustomerEmail, request.Currency, request.Lines, "draft", now, now);
        store.Invoices[id] = invoice;
        return CreatedAtAction(nameof(Get), new { invoiceId = id }, invoice);
    }

    [HttpPatch("{invoiceId}")]
    public ActionResult<Invoice> Update(string invoiceId, UpdateInvoiceRequest request)
    {
        if (!store.Invoices.TryGetValue(invoiceId, out var i)) return Problem("Invoice not found.", statusCode: 404);
        var updated = i with
        {
            CustomerEmail = request.CustomerEmail ?? i.CustomerEmail,
            Lines = request.Lines ?? i.Lines,
            UpdateTime = DateTimeOffset.UtcNow,
        };
        store.Invoices[invoiceId] = updated;
        return updated;
    }
}
