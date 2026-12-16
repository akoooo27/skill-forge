namespace Notify;

/// <summary>Not touched by this PR.</summary>
public sealed class MarketingCampaigns
{
    private readonly INotificationSender _sender;

    public MarketingCampaigns(INotificationSender sender) => _sender = sender;

    public void Announce(Customer customer, string headline, string text)
    {
        if (customer.DeviceToken is not null)
        {
            _sender.Send(new Notification(NotificationChannel.Push, customer.DeviceToken, headline, text, true));
        }
    }
}
