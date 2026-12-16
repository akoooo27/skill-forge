namespace Notify.Creators;

public sealed class SmsNotificationCreator : NotificationCreator
{
    protected override NotificationChannel Channel => NotificationChannel.Sms;

    /// <summary>Carriers reject sender IDs longer than 11 characters, so trim the title.</summary>
    public override Notification Create(string target, string title, string body, bool flag) =>
        base.Create(target, title.Length > 11 ? title[..11] : title, body, flag);
}
