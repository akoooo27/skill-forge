using Notify;

namespace Notify.Tests;

public class OrderNotificationsTests
{
    private sealed class Recorder : INotificationSender
    {
        public List<Notification> Sent { get; } = new();

        public void Send(Notification notification) => Sent.Add(notification);
    }

    [Fact]
    public void Sms_shipping_notice_uses_the_brand_sender_id()
    {
        var sender = new Recorder();
        new OrderNotifications(sender).Shipped(new Customer("Ana", "ana@example.com", "+15550100", null, NotificationChannel.Sms), "A-1");
        Notification n = Assert.Single(sender.Sent);
        Assert.Equal(NotificationChannel.Sms, n.Channel);
        Assert.Equal("ACME", n.Title);
    }

    [Fact]
    public void Payment_failure_goes_by_html_email()
    {
        var sender = new Recorder();
        new OrderNotifications(sender).PaymentFailed(new Customer("Ana", "ana@example.com", "+15550100", "tok", NotificationChannel.Push), "A-2");
        Notification n = Assert.Single(sender.Sent);
        Assert.Equal(NotificationChannel.Email, n.Channel);
        Assert.True(n.Flag);
    }
}
