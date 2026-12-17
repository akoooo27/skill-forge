namespace Orders.Api.Services;

public interface IPaymentGateway
{
    Task<string> ChargeAsync(string paymentToken, decimal amount, CancellationToken ct);
}

public interface IEmailSender
{
    Task SendOrderConfirmationAsync(string to, string orderId, CancellationToken ct);
}

public sealed class FakePaymentGateway : IPaymentGateway
{
    public Task<string> ChargeAsync(string paymentToken, decimal amount, CancellationToken ct) =>
        Task.FromResult("ch_" + Guid.NewGuid().ToString("N"));
}

public sealed class FakeEmailSender : IEmailSender
{
    public Task SendOrderConfirmationAsync(string to, string orderId, CancellationToken ct) => Task.CompletedTask;
}
