namespace Notify.Creators;

public sealed class PushNotificationCreator : NotificationCreator
{
    protected override NotificationChannel Channel => NotificationChannel.Push;
}
