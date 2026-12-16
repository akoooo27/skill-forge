namespace Notify;

public sealed class Notification
{
    /// <param name="channel">Where the notification goes.</param>
    /// <param name="target">Email address, phone number (E.164) or device token, depending on the channel.</param>
    /// <param name="title">Email: subject. SMS: sender ID shown on the phone (max 11 characters). Push: title.</param>
    /// <param name="body">The message text.</param>
    /// <param name="flag">Email: send as HTML. SMS: allow splitting into several messages. Push: silent (no sound or banner).</param>
    public Notification(NotificationChannel channel, string target, string title, string body, bool flag)
    {
        Channel = channel;
        Target = target;
        Title = title;
        Body = body;
        Flag = flag;
    }

    public NotificationChannel Channel { get; }

    public string Target { get; }

    public string Title { get; }

    public string Body { get; }

    public bool Flag { get; }
}
