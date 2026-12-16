namespace Notify.Creators;

public sealed class EmailNotificationCreator : NotificationCreator
{
    protected override NotificationChannel Channel => NotificationChannel.Email;
}
