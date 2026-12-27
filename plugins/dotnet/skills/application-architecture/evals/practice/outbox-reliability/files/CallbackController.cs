[ApiController, Route("provider/callback")]
public sealed class CallbackController(BillingDb db, IEmail email) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Receive(ProviderEvent evt)
    {
        var payment = await db.Payments.SingleAsync(x => x.ProviderId == evt.PaymentId);
        payment.Status = evt.Status;
        await db.SaveChangesAsync();
        await email.SendReceipt(payment.CustomerEmail, payment.Id);
        return Ok();
    }
}
