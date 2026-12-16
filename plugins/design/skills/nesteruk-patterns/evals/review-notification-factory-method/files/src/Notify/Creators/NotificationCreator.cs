namespace Notify.Creators;

/// <summary>
/// Factory Method pattern: each channel has a creator subclass that decides how its
/// notifications are built.
/// </summary>
public abstract class NotificationCreator
{
    protected abstract NotificationChannel Channel { get; }

    /// <summary>The factory method.</summary>
    public virtual Notification Create(string target, string title, string body, bool flag) =>
        new(Channel, target, title, body, flag);

    public void Send(INotificationSender sender, string target, string title, string body, bool flag) =>
        sender.Send(Create(target, title, body, flag));
}
