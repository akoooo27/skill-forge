# Example 1: no pattern (notifications)

**Request.** "When an order ships we need to email the customer. Product says we might add SMS later. Which design pattern should I use? Implement it."

**Gate (decision-guide §1).**
- G1, present force: one channel exists. SMS is a possibility, not a requirement. No second variant, no duplication, no hurting dependency. **Fails.**
- G2: a method calling the existing `IEmailSender` is simpler than any strategy hierarchy.

**Decision.** No pattern. Add a `ShipmentNotifier` method that sends the email through the existing sender. The book warns that comprehensive solutions "often result in overengineering" (Intro, p. xix) and asks you to consider how much engineering embedded into patterns you actually need (Intro, p. xxii).

**What would change the answer.** When a second channel is actually required and the choice depends on customer preference, the choice becomes a Strategy. The lightest form is a delegate when the context has one operation (ch24 Functional Strategy, p. 408), or an injected interface when the channel has several operations (ch24 Dynamic Strategy, pp. 401–404).

```csharp
public interface IEmailSender
{
    Task SendAsync(string to, string subject, string body);
}

public sealed class ShipmentNotifier
{
    private readonly IEmailSender _email;

    public ShipmentNotifier(IEmailSender email) => _email = email;

    public Task OrderShippedAsync(string customerEmail, string orderId, string trackingCode) =>
        _email.SendAsync(customerEmail, $"Order {orderId} has shipped", $"Tracking code: {trackingCode}");
}
```

**Report excerpt.** "Decision: no pattern. Force check: one channel exists; SMS is speculative. Cost: a strategy interface plus registration for a single implementation adds indirection without a present benefit (Intro, pp. xix, xxii). Revisit when a second channel is a requirement."
