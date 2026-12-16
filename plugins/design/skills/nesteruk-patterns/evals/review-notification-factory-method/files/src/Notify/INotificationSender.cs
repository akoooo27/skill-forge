namespace Notify;

public interface INotificationSender
{
    void Send(Notification notification);
}
