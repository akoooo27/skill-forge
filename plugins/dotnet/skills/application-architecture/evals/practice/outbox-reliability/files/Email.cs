public sealed class Email(HttpClient client) : IEmail
{
    public async Task SendReceipt(string to, long paymentId)
    {
        using var response = await client.PostAsJsonAsync("/messages", new { to, paymentId });
        response.EnsureSuccessStatusCode();
    }
}
