using Notify.Creators;

namespace Notify;

public sealed class OrderNotifications
{
    private readonly INotificationSender _sender;

    public OrderNotifications(INotificationSender sender) => _sender = sender;

    public void Shipped(Customer customer, string orderId)
    {
        switch (customer.Preferred)
        {
            case NotificationChannel.Email:
                NotificationCreatorProvider.For(NotificationChannel.Email)
                    .Send(_sender, customer.Email, $"Your order {orderId} has shipped", $"<p>Hi {customer.Name}, order {orderId} is on its way.</p>", true);
                break;
            case NotificationChannel.Sms:
                NotificationCreatorProvider.For(NotificationChannel.Sms)
                    .Send(_sender, customer.Phone, "ACME", $"Order {orderId} has shipped.", false);
                break;
            case NotificationChannel.Push when customer.DeviceToken is not null:
                NotificationCreatorProvider.For(NotificationChannel.Push)
                    .Send(_sender, customer.DeviceToken, "Order shipped", $"Order {orderId} is on its way.", false);
                break;
        }
    }

    public void PaymentFailed(Customer customer, string orderId)
    {
        // Payment problems always go by email.
        _sender.Send(new EmailNotificationCreator().Create(
            customer.Email, $"Payment failed for order {orderId}", $"<p>We couldn't charge your card for order {orderId}.</p>", true));
    }
}
