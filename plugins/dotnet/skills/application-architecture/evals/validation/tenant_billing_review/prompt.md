Review the following .NET billing path and advise on a targeted correction. Keep your answer under 400 words.

```csharp
public async Task ChargeAsync(Invoice invoice, CancellationToken ct)
{
    var payment = await gateway.Charge(invoice.CustomerToken, invoice.Total, ct);
    await db.SaveChangesAsync(ct);
    await email.SendReceipt(invoice.Email, payment.Id, ct);
}
```

`invoice` is tracked by EF Core. `Charge` can return a successful gateway response; the code then sets `invoice.Status = Paid` and `invoice.PaymentId` in a continuation omitted above. `SaveChangesAsync` can fail from a transient database disconnect. The gateway accepts an idempotency key, but this method currently sends none. The caller retries the whole operation when it sees an exception. Receipt delivery is best effort and should not reverse payment. A known production incident pattern: database outage starts after the gateway charge succeeds; on retry, a second charge is created and the invoice can still appear unpaid until a later attempt. Finance needs a reliable ledger of charge outcome; customer receipt delay up to 15 minutes is acceptable. There is no distributed transaction, and the team can add schema plus a background worker but wants to avoid making the HTTP request wait on email.

Identify the business failure path and recommend a concrete flow that handles it. Explain which operation needs durable identity, how retries behave, and where receipt delivery fits. Name one useful failure-path test.
