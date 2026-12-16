namespace Notify.Creators;

public static class NotificationCreatorProvider
{
    public static NotificationCreator For(NotificationChannel channel) => channel switch
    {
        NotificationChannel.Email => new EmailNotificationCreator(),
        NotificationChannel.Sms => new SmsNotificationCreator(),
        NotificationChannel.Push => new PushNotificationCreator(),
        _ => throw new ArgumentOutOfRangeException(nameof(channel)),
    };
}
